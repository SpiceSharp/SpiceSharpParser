using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace TubeAudioStudio;

public enum LiveCaptureChannelMode
{
    MonoSum = 0,
    LeftChannel1 = 1,
    RightChannel2 = 2,
}

public enum LiveInputKind
{
    StudioTrack,
    CaptureDevice,
    Loopback,
}

public sealed record AudioEndpointInfo(string Id, string Name, bool IsRender, bool IsDefault);

public sealed record LiveInputChoice(LiveInputKind Kind, string? DeviceId, string Label)
{
    public override string ToString() => Label;
}

/// <param name="BufferMs">0 = lowest-latency IAudioClient3 shared-mode engine period; otherwise the requested buffer in ms.</param>
public sealed record LiveEngineOptions(
    LiveInputChoice Input,
    string? OutputDeviceId,
    int BufferMs,
    float[]? StudioTrack,
    int StudioTrackSampleRate);

/// <summary>
/// Event-driven WASAPI shared-mode real-time engine. A dedicated MMCSS "Pro Audio" thread owns all
/// COM objects, drains the capture (or loopback) client into a drift-compensating ring buffer,
/// runs <see cref="RealtimeTubeProcessor"/>, and writes float samples to the render client.
/// </summary>
public sealed class WasapiRealtimeEngine : IDisposable
{
    private const int RingSize = 1 << 17;

    private readonly float[] ring = new float[RingSize];
    private long ringWrite;
    private double ringReadPos;

    private Thread? thread;
    private volatile bool stopRequested;
    private AutoResetEvent? stopEvent;
    private TaskCompletionSource<bool>? startTcs;
    private double baseRoundTripNoDspMs;
    private volatile int captureChannelMode;

    // Non-blocking background live stereo WAV recorder (L = Dry Input, R = Tube Output)
    private volatile bool recordingActive;
    private ConcurrentQueue<byte[]>? recQueue;
    private AutoResetEvent? recSignal;
    private Thread? recThread;
    private long recordedFrames;
    private string? recordingPath;

    private float[]? track;
    private double trackPos;
    private double trackStep = 1.0;

    public RealtimeTubeProcessor Processor { get; } = new();

    public bool IsRunning { get; private set; }

    public int SampleRate { get; private set; }

    public int OutputChannels { get; private set; }

    public int RenderBufferFrames { get; private set; }

    public int RenderPeriodFrames { get; private set; }

    public int CapturePeriodFrames { get; private set; }

    public bool LowLatencyActive { get; private set; }

    public bool CaptureLowLatencyActive { get; private set; }

    public double OutputLatencyMs { get; private set; }

    public double RoundTripLatencyMs
    {
        get
        {
            int sr = Math.Max(8000, SampleRate);
            double dspDelayMs = Processor.ActiveMode == LiveDspMode.FastKorenFir && Processor.Oversampling > 1
                ? 48.0 * 1000.0 / sr
                : 0.0;
            return baseRoundTripNoDspMs + dspDelayMs;
        }
    }

    public string InputLabel { get; private set; } = string.Empty;

    public string OutputLabel { get; private set; } = string.Empty;

    public long Underruns => Interlocked.Read(ref underruns);

    public long Overruns => Interlocked.Read(ref overruns);

    public long FramesRendered => Interlocked.Read(ref framesRendered);

    public double CpuLoadPercent { get; private set; }

    public double PeakCpuLoadPercent { get; private set; }

    public string? FaultMessage { get; private set; }

    public LiveCaptureChannelMode CaptureChannelMode
    {
        get => (LiveCaptureChannelMode)captureChannelMode;
        set => captureChannelMode = (int)value;
    }

    public bool IsRecording => recordingActive;

    public double RecordedSeconds => SampleRate > 0 ? (double)Interlocked.Read(ref recordedFrames) / SampleRate : 0.0;

    public string? RecordingPath => recordingPath;

    /// <summary>Starts lock-free background recording of Live Stereo WAV (L = Dry Input, R = Tube Output).</summary>
    public void StartRecording(string wavPath)
    {
        if (!IsRunning) throw new InvalidOperationException("Start the live engine before recording.");
        if (recordingActive) return;

        int sr = Math.Max(8000, SampleRate);
        recordingPath = wavPath;
        Interlocked.Exchange(ref recordedFrames, 0);
        recQueue = new ConcurrentQueue<byte[]>();
        recSignal = new AutoResetEvent(false);
        recordingActive = true;

        recThread = new Thread(() => RecordWriterMain(wavPath, sr))
        {
            IsBackground = true,
            Name = "TubeStudio Live WAV Recorder",
        };
        recThread.Start();
    }

    /// <summary>Stops live recording and finalizes the WAV header cleanly on disk.</summary>
    public string? StopRecording()
    {
        if (!recordingActive && recThread == null) return recordingPath;
        recordingActive = false;
        try { recSignal?.Set(); } catch { }
        var rt = recThread;
        if (rt != null && rt.IsAlive && rt != Thread.CurrentThread)
        {
            rt.Join(3000);
        }

        recThread = null;
        recSignal?.Dispose();
        recSignal = null;
        recQueue = null;
        return recordingPath;
    }

    private void RecordWriterMain(string path, int sr)
    {
        try
        {
            using var fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.Read, 65536);
            using var bw = new BinaryWriter(fs, Encoding.ASCII);
            // Placeholder 44-byte stereo 16-bit PCM WAV header
            bw.Write(Encoding.ASCII.GetBytes("RIFF"));
            bw.Write(36);
            bw.Write(Encoding.ASCII.GetBytes("WAVE"));
            bw.Write(Encoding.ASCII.GetBytes("fmt "));
            bw.Write(16);
            bw.Write((short)1);
            bw.Write((short)2);
            bw.Write(sr);
            bw.Write(sr * 4);
            bw.Write((short)4);
            bw.Write((short)16);
            bw.Write(Encoding.ASCII.GetBytes("data"));
            bw.Write(0);

            long totalBytes = 0;
            var q = recQueue;
            var sig = recSignal;
            while (recordingActive || (q != null && !q.IsEmpty))
            {
                bool drained = false;
                while (q != null && q.TryDequeue(out byte[]? chunk))
                {
                    fs.Write(chunk, 0, chunk.Length);
                    totalBytes += chunk.Length;
                    drained = true;
                }

                if (!drained && recordingActive)
                {
                    sig?.WaitOne(100);
                }
            }

            int clampedBytes = (int)Math.Min(totalBytes, int.MaxValue - 44);
            fs.Seek(4, SeekOrigin.Begin);
            bw.Write(36 + clampedBytes);
            fs.Seek(40, SeekOrigin.Begin);
            bw.Write(clampedBytes);
        }
        catch
        {
            recordingActive = false;
        }
    }

    private void EnqueueRecordingBlock(ReadOnlySpan<float> dryIn, ReadOnlySpan<float> tubeOut)
    {
        if (!recordingActive) return;
        var q = recQueue;
        if (q == null || q.Count > 512) return; // bounded memory guard
        int n = Math.Min(dryIn.Length, tubeOut.Length);
        if (n <= 0) return;

        byte[] pcm = new byte[n * 4];
        for (int i = 0; i < n; i++)
        {
            short l = (short)Math.Round(Math.Clamp(dryIn[i], -0.999f, 0.999f) * 32767f);
            short r = (short)Math.Round(Math.Clamp(tubeOut[i], -0.999f, 0.999f) * 32767f);
            int off = i * 4;
            pcm[off] = (byte)(l & 0xFF);
            pcm[off + 1] = (byte)((l >> 8) & 0xFF);
            pcm[off + 2] = (byte)(r & 0xFF);
            pcm[off + 3] = (byte)((r >> 8) & 0xFF);
        }

        q.Enqueue(pcm);
        Interlocked.Add(ref recordedFrames, n);
        try { recSignal?.Set(); } catch { }
    }

    private long underruns;
    private long overruns;
    private long framesRendered;

    /// <summary>Lists active render and capture endpoints. Must run on an MTA thread (e.g. Task.Run).</summary>
    public static IReadOnlyList<AudioEndpointInfo> EnumerateEndpoints()
    {
        var list = new List<AudioEndpointInfo>();
        var enumerator = (IMMDeviceEnumerator)new MMDeviceEnumeratorComObject();
        try
        {
            foreach (var flow in new[] { EDataFlow.Render, EDataFlow.Capture })
            {
                string? defaultId = null;
                if (enumerator.GetDefaultAudioEndpoint(flow, ERole.Multimedia, out var def) >= 0 && def != null)
                {
                    def.GetId(out defaultId);
                    Marshal.ReleaseComObject(def);
                }

                if (enumerator.EnumAudioEndpoints(flow, WasapiNative.DeviceStateActive, out var coll) < 0 || coll == null)
                {
                    continue;
                }

                coll.GetCount(out uint count);
                for (uint i = 0; i < count; i++)
                {
                    if (coll.Item(i, out var dev) < 0 || dev == null) continue;
                    try
                    {
                        dev.GetId(out string id);
                        list.Add(new AudioEndpointInfo(id, ReadFriendlyName(dev) ?? id, flow == EDataFlow.Render, id == defaultId));
                    }
                    finally
                    {
                        Marshal.ReleaseComObject(dev);
                    }
                }

                Marshal.ReleaseComObject(coll);
            }
        }
        finally
        {
            Marshal.ReleaseComObject(enumerator);
        }

        return list;
    }

    /// <summary>Opens the devices on a dedicated audio thread and starts streaming. Throws on device errors.</summary>
    public Task StartAsync(LiveEngineOptions options)
    {
        if (IsRunning) throw new InvalidOperationException("The live engine is already running.");
        stopRequested = false;
        FaultMessage = null;
        underruns = overruns = framesRendered = 0;
        CpuLoadPercent = PeakCpuLoadPercent = 0;
        ringReadPos = ringWrite = 0;
        track = options.StudioTrack;
        trackPos = 0;

        startTcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        thread = new Thread(AudioThreadMain)
        {
            IsBackground = true,
            Name = "SpiceSharp WASAPI Pro Audio",
            Priority = ThreadPriority.Highest,
        };
        thread.SetApartmentState(ApartmentState.MTA);
        thread.Start(options);
        return startTcs.Task;
    }

    public void Stop()
    {
        StopRecording();
        stopRequested = true;
        try { stopEvent?.Set(); } catch { }
        var t = thread;
        if (t != null && t.IsAlive && t != Thread.CurrentThread)
        {
            t.Join(1500);
        }

        thread = null;
        if (!IsRunning)
        {
            Processor.ResetForNewStream(Processor.Oversampling);
        }
    }

    public void Dispose() => Stop();

    private void AudioThreadMain(object? state)
    {
        var options = (LiveEngineOptions)state!;
        IMMDeviceEnumerator? enumerator = null;
        IMMDevice? renderDevice = null;
        IMMDevice? captureDevice = null;
        IAudioClient3? renderAudio = null;
        IAudioClient3? captureAudio = null;
        IAudioRenderClient? render = null;
        IAudioCaptureClient? capture = null;
        IntPtr renderFormat = IntPtr.Zero;
        IntPtr captureFormat = IntPtr.Zero;
        IntPtr mmcss = IntPtr.Zero;
        bool started = false;
        using var bufferEvent = new AutoResetEvent(false);
        using var localStopEvent = new AutoResetEvent(false);
        stopEvent = localStopEvent;
        WaitHandle[] waitHandles = { bufferEvent, localStopEvent };

        try
        {
            enumerator = (IMMDeviceEnumerator)new MMDeviceEnumeratorComObject();

            // ---------------- Render (output) client ----------------
            renderDevice = OpenDevice(enumerator, options.OutputDeviceId, EDataFlow.Render);
            OutputLabel = ReadFriendlyName(renderDevice) ?? "Default Output";
            renderAudio = Activate(renderDevice);
            WasapiNative.Check(renderAudio.GetMixFormat(out IntPtr mix), "Output GetMixFormat");
            var mixInfo = ParseFormat(mix);
            int rate = mixInfo.SampleRate;
            bool renderUsesMix = mixInfo.IsFloat32;
            if (renderUsesMix)
            {
                renderFormat = mix;
                OutputChannels = mixInfo.Channels;
            }
            else
            {
                Marshal.FreeCoTaskMem(mix);
                renderFormat = AllocFloatFormat(rate, 2);
                OutputChannels = 2;
            }

            LowLatencyActive = false;
            if (options.BufferMs <= 0 && renderUsesMix &&
                renderAudio.GetSharedModeEnginePeriod(renderFormat, out _, out _, out uint minPeriod, out _) >= 0 && minPeriod > 0)
            {
                if (renderAudio.InitializeSharedAudioStream(WasapiNative.StreamFlagsEventCallback, minPeriod, renderFormat, IntPtr.Zero) >= 0)
                {
                    LowLatencyActive = true;
                    RenderPeriodFrames = (int)minPeriod;
                }
                else
                {
                    Marshal.ReleaseComObject(renderAudio);
                    renderAudio = Activate(renderDevice);
                }
            }

            if (!LowLatencyActive)
            {
                long hns = Math.Max(3, options.BufferMs <= 0 ? 10 : options.BufferMs) * 10_000L;
                uint flags = WasapiNative.StreamFlagsEventCallback |
                    (renderUsesMix ? 0u : WasapiNative.StreamFlagsAutoConvertPcm | WasapiNative.StreamFlagsSrcDefaultQuality);
                WasapiNative.Check(renderAudio.Initialize(WasapiNative.ShareModeShared, flags, hns, 0, renderFormat, IntPtr.Zero), "Output Initialize");
                renderAudio.GetDevicePeriod(out long defaultPeriod, out _);
                RenderPeriodFrames = (int)Math.Max(1, defaultPeriod * rate / 10_000_000L);
            }

            WasapiNative.Check(renderAudio.SetEventHandle(bufferEvent.SafeWaitHandle.DangerousGetHandle()), "Output SetEventHandle");
            WasapiNative.Check(renderAudio.GetBufferSize(out uint bufferFrames), "Output GetBufferSize");
            render = (IAudioRenderClient)GetService(renderAudio, WasapiNative.IidAudioRenderClient, "Output GetService");
            renderAudio.GetStreamLatency(out long renderLatencyHns);
            SampleRate = rate;
            RenderBufferFrames = (int)bufferFrames;

            // ---------------- Capture / loopback (input) client ----------------
            long captureLatencyHns = 0;
            int captureChannels = 0;
            CapturePeriodFrames = 0;
            CaptureLowLatencyActive = false;
            if (options.Input.Kind is LiveInputKind.CaptureDevice or LiveInputKind.Loopback)
            {
                bool loopback = options.Input.Kind == LiveInputKind.Loopback;
                captureDevice = OpenDevice(enumerator, options.Input.DeviceId, loopback ? EDataFlow.Render : EDataFlow.Capture);
                InputLabel = (loopback ? "Loopback: " : string.Empty) + (ReadFriendlyName(captureDevice) ?? "Input");
                captureAudio = Activate(captureDevice);
                WasapiNative.Check(captureAudio.GetMixFormat(out IntPtr cmix), "Input GetMixFormat");
                var cInfo = ParseFormat(cmix);
                bool captureUsesMix = cInfo.IsFloat32 && cInfo.SampleRate == rate;
                if (captureUsesMix)
                {
                    captureFormat = cmix;
                    captureChannels = cInfo.Channels;
                }
                else
                {
                    Marshal.FreeCoTaskMem(cmix);
                    captureFormat = AllocFloatFormat(rate, 2);
                    captureChannels = 2;
                }

                if (LowLatencyActive && !loopback && captureUsesMix &&
                    captureAudio.GetSharedModeEnginePeriod(captureFormat, out _, out _, out uint cMin, out _) >= 0 && cMin > 0)
                {
                    if (captureAudio.InitializeSharedAudioStream(0, cMin, captureFormat, IntPtr.Zero) >= 0)
                    {
                        CaptureLowLatencyActive = true;
                        CapturePeriodFrames = (int)cMin;
                    }
                    else
                    {
                        Marshal.ReleaseComObject(captureAudio);
                        captureAudio = Activate(captureDevice);
                    }
                }

                if (!CaptureLowLatencyActive)
                {
                    uint cflags = (loopback ? WasapiNative.StreamFlagsLoopback : 0u) |
                        (captureUsesMix ? 0u : WasapiNative.StreamFlagsAutoConvertPcm | WasapiNative.StreamFlagsSrcDefaultQuality);
                    WasapiNative.Check(captureAudio.Initialize(WasapiNative.ShareModeShared, cflags, 1_000_000, 0, captureFormat, IntPtr.Zero), "Input Initialize");
                    captureAudio.GetDevicePeriod(out long cPeriod, out _);
                    CapturePeriodFrames = (int)Math.Max(1, cPeriod * rate / 10_000_000L);
                }

                capture = (IAudioCaptureClient)GetService(captureAudio, WasapiNative.IidAudioCaptureClient, "Input GetService");
                captureAudio.GetStreamLatency(out captureLatencyHns);
            }
            else
            {
                InputLabel = "Studio Track Loop";
                trackStep = options.StudioTrack != null && options.StudioTrackSampleRate > 0
                    ? (double)options.StudioTrackSampleRate / rate
                    : 1.0;
            }

            int ringTarget = capture != null ? CapturePeriodFrames + RenderPeriodFrames : 0;
            OutputLatencyMs = ((bufferFrames * 1000.0) / rate) + (renderLatencyHns / 10_000.0);
            baseRoundTripNoDspMs = OutputLatencyMs +
                (capture != null ? ((CapturePeriodFrames + ringTarget) * 1000.0 / rate) + (captureLatencyHns / 10_000.0) : 0.0);

            // Prime the output buffer with silence, then start streaming.
            WasapiNative.Check(render.GetBuffer(bufferFrames, out _), "Output GetBuffer");
            WasapiNative.Check(render.ReleaseBuffer(bufferFrames, WasapiNative.BufferFlagsSilent), "Output ReleaseBuffer");
            if (captureAudio != null) WasapiNative.Check(captureAudio.Start(), "Input Start");
            WasapiNative.Check(renderAudio.Start(), "Output Start");

            uint taskIndex = 0;
            mmcss = WasapiNative.AvSetMmThreadCharacteristicsW("Pro Audio", ref taskIndex);

            IsRunning = true;
            started = true;
            startTcs?.TrySetResult(true);

            var inBlock = new float[bufferFrames];
            var outBlockL = new float[bufferFrames];
            var outBlockR = new float[bufferFrames];
            bool primed = capture == null;
            double tickToSec = 1.0 / Stopwatch.Frequency;

            while (!stopRequested)
            {
                int signaled = WaitHandle.WaitAny(waitHandles, 500);
                if (signaled == 1 || stopRequested)
                {
                    break;
                }

                if (signaled == WaitHandle.WaitTimeout)
                {
                    continue;
                }

                if (capture != null)
                {
                    DrainCapture(capture, captureChannels);
                }

                WasapiNative.Check(renderAudio.GetCurrentPadding(out uint padding), "Output GetCurrentPadding");
                int avail = (int)(bufferFrames - padding);
                if (avail <= 0) continue;

                long t0 = Stopwatch.GetTimestamp();
                var inSpan = inBlock.AsSpan(0, avail);
                if (capture != null)
                {
                    FillFromRing(inSpan, ringTarget, ref primed);
                }
                else
                {
                    FillFromTrack(inSpan);
                }

                Processor.ProcessStereo(inSpan, outBlockL.AsSpan(0, avail), outBlockR.AsSpan(0, avail));
                if (recordingActive)
                {
                    EnqueueRecordingBlock(inSpan, outBlockL.AsSpan(0, avail));
                }

                WasapiNative.Check(render.GetBuffer((uint)avail, out IntPtr dst), "Output GetBuffer");
                WriteInterleavedStereo(dst, outBlockL, outBlockR, avail, OutputChannels);
                WasapiNative.Check(render.ReleaseBuffer((uint)avail, 0), "Output ReleaseBuffer");

                double load = (Stopwatch.GetTimestamp() - t0) * tickToSec / ((double)avail / rate) * 100.0;
                CpuLoadPercent = (CpuLoadPercent * 0.92) + (load * 0.08);
                if (load > PeakCpuLoadPercent) PeakCpuLoadPercent = load;
                Interlocked.Add(ref framesRendered, avail);
            }
        }
        catch (Exception ex)
        {
            if (!started)
            {
                startTcs?.TrySetException(ex);
            }
            else
            {
                FaultMessage = ex.Message;
            }
        }
        finally
        {
            stopEvent = null;
            IsRunning = false;
            try { renderAudio?.Stop(); } catch { }
            try { captureAudio?.Stop(); } catch { }
            if (mmcss != IntPtr.Zero) WasapiNative.AvRevertMmThreadCharacteristics(mmcss);
            Release(capture);
            Release(render);
            Release(captureAudio);
            Release(renderAudio);
            Release(captureDevice);
            Release(renderDevice);
            Release(enumerator);
            if (renderFormat != IntPtr.Zero) Marshal.FreeCoTaskMem(renderFormat);
            if (captureFormat != IntPtr.Zero) Marshal.FreeCoTaskMem(captureFormat);
            startTcs?.TrySetResult(false);
        }
    }

    private unsafe void DrainCapture(IAudioCaptureClient capture, int channels)
    {
        while (true)
        {
            WasapiNative.Check(capture.GetNextPacketSize(out uint next), "Input GetNextPacketSize");
            if (next == 0) break;
            WasapiNative.Check(capture.GetBuffer(out IntPtr data, out uint frames, out uint flags, out _, out _), "Input GetBuffer");
            bool silent = (flags & WasapiNative.BufferFlagsSilent) != 0;
            float* src = (float*)data;
            float invCh = 1f / Math.Max(1, channels);
            var chMode = (LiveCaptureChannelMode)captureChannelMode;
            for (int i = 0; i < frames; i++)
            {
                float v = 0f;
                if (!silent)
                {
                    int b = i * channels;
                    if (chMode == LiveCaptureChannelMode.LeftChannel1 || channels == 1)
                    {
                        v = src[b];
                    }
                    else if (chMode == LiveCaptureChannelMode.RightChannel2 && channels >= 2)
                    {
                        v = src[b + 1];
                    }
                    else
                    {
                        for (int c = 0; c < channels; c++) v += src[b + c];
                        v *= invCh;
                    }
                }

                ring[ringWrite & (RingSize - 1)] = v;
                ringWrite++;
            }

            if (ringWrite - (long)ringReadPos > RingSize - 4)
            {
                ringReadPos = ringWrite - (RingSize - 4);
                Interlocked.Increment(ref overruns);
            }

            WasapiNative.Check(capture.ReleaseBuffer(frames), "Input ReleaseBuffer");
        }
    }

    private void FillFromRing(Span<float> dst, int target, ref bool primed)
    {
        double available = ringWrite - ringReadPos;
        if (!primed)
        {
            if (available >= target + dst.Length)
            {
                primed = true;
            }
            else
            {
                dst.Clear();
                return;
            }
        }

        // Extreme runaway guard (> 6 periods overflow): hard recenter
        double hardCeiling = target + dst.Length + (6.0 * Math.Max(CapturePeriodFrames, dst.Length));
        if (available > hardCeiling)
        {
            ringReadPos = ringWrite - (target + dst.Length);
            available = ringWrite - ringReadPos;
            Interlocked.Increment(ref overruns);
        }

        if (available < dst.Length + 2)
        {
            int take = (int)Math.Max(0, Math.Min((long)available, dst.Length));
            for (int i = 0; i < take; i++)
            {
                long idx = (long)ringReadPos;
                dst[i] = ring[idx & (RingSize - 1)];
                ringReadPos += 1.0;
            }

            if (take < dst.Length)
            {
                dst[take..].Clear();
                Interlocked.Increment(ref underruns);
                primed = false;
            }

            return;
        }

        // Smooth pitch-inaudible clock-drift servo (±0.25% micro-resampling) prevents hard-drop clicks!
        double error = available - (target + dst.Length);
        double rateAdjust = Math.Clamp(error * 0.00008, -0.0025, 0.0025);
        double step = 1.0 + rateAdjust;

        for (int i = 0; i < dst.Length; i++)
        {
            long idx = (long)ringReadPos;
            float frac = (float)(ringReadPos - idx);
            float s0 = ring[idx & (RingSize - 1)];
            float s1 = ring[(idx + 1) & (RingSize - 1)];
            dst[i] = s0 + (frac * (s1 - s0));
            ringReadPos += step;
        }
    }

    private void FillFromTrack(Span<float> dst)
    {
        var t = track;
        if (t == null || t.Length < 2)
        {
            dst.Clear();
            return;
        }

        for (int i = 0; i < dst.Length; i++)
        {
            int idx = (int)trackPos;
            float frac = (float)(trackPos - idx);
            int next = idx + 1 < t.Length ? idx + 1 : 0;
            dst[i] = t[idx] + (frac * (t[next] - t[idx]));
            trackPos += trackStep;
            if (trackPos >= t.Length) trackPos -= t.Length;
        }
    }

    private static unsafe void WriteInterleavedStereo(IntPtr dst, float[] left, float[] right, int frames, int channels)
    {
        float* d = (float*)dst;
        for (int i = 0; i < frames; i++)
        {
            int b = i * channels;
            d[b] = left[i];
            if (channels > 1) d[b + 1] = right[i];
            for (int c = 2; c < channels; c++) d[b + c] = 0f;
        }
    }

    private static IMMDevice OpenDevice(IMMDeviceEnumerator enumerator, string? id, EDataFlow flow)
    {
        IMMDevice device;
        if (string.IsNullOrEmpty(id))
        {
            WasapiNative.Check(enumerator.GetDefaultAudioEndpoint(flow, ERole.Multimedia, out device),
                flow == EDataFlow.Render ? "Open default output device" : "Open default input device");
        }
        else
        {
            WasapiNative.Check(enumerator.GetDevice(id, out device), "Open audio device");
        }

        return device;
    }

    private static IAudioClient3 Activate(IMMDevice device)
    {
        Guid iid = WasapiNative.IidAudioClient3;
        WasapiNative.Check(device.Activate(ref iid, WasapiNative.ClsCtxAll, IntPtr.Zero, out object obj), "Activate IAudioClient3 (Windows 10+)");
        return (IAudioClient3)obj;
    }

    private static object GetService(IAudioClient3 client, Guid iid, string operation)
    {
        WasapiNative.Check(client.GetService(ref iid, out object svc), operation);
        return svc;
    }

    private static string? ReadFriendlyName(IMMDevice device)
    {
        if (device.OpenPropertyStore(0 /* STGM_READ */, out var store) < 0 || store == null) return null;
        try
        {
            var key = WasapiNative.FriendlyNameKey;
            if (store.GetValue(ref key, out var pv) < 0) return null;
            try
            {
                return pv.ValueType == 31 /* VT_LPWSTR */ ? Marshal.PtrToStringUni(pv.PointerValue) : null;
            }
            finally
            {
                WasapiNative.PropVariantClear(ref pv);
            }
        }
        finally
        {
            Marshal.ReleaseComObject(store);
        }
    }

    private static void Release(object? com)
    {
        if (com != null && Marshal.IsComObject(com))
        {
            try { Marshal.ReleaseComObject(com); } catch { }
        }
    }

    private readonly record struct WaveFormatInfo(int SampleRate, int Channels, int BitsPerSample, bool IsFloat)
    {
        public bool IsFloat32 => IsFloat && BitsPerSample == 32;
    }

    private static WaveFormatInfo ParseFormat(IntPtr p)
    {
        ushort tag = (ushort)Marshal.ReadInt16(p, 0);
        int channels = Marshal.ReadInt16(p, 2);
        int rate = Marshal.ReadInt32(p, 4);
        int bits = Marshal.ReadInt16(p, 14);
        bool isFloat = tag == 3;
        if (tag == 0xFFFE)
        {
            Guid sub = Marshal.PtrToStructure<Guid>(p + 24);
            isFloat = sub == WasapiNative.SubtypeIeeeFloat;
        }

        return new WaveFormatInfo(rate, channels, bits, isFloat);
    }

    private static IntPtr AllocFloatFormat(int sampleRate, int channels)
    {
        IntPtr p = Marshal.AllocCoTaskMem(40);
        Marshal.WriteInt16(p, 0, unchecked((short)0xFFFE));     // WAVE_FORMAT_EXTENSIBLE
        Marshal.WriteInt16(p, 2, (short)channels);
        Marshal.WriteInt32(p, 4, sampleRate);
        Marshal.WriteInt32(p, 8, sampleRate * channels * 4);
        Marshal.WriteInt16(p, 12, (short)(channels * 4));
        Marshal.WriteInt16(p, 14, 32);
        Marshal.WriteInt16(p, 16, 22);
        Marshal.WriteInt16(p, 18, 32);
        Marshal.WriteInt32(p, 20, channels == 1 ? 0x4 : 0x3);
        Marshal.StructureToPtr(WasapiNative.SubtypeIeeeFloat, p + 24, false);
        return p;
    }
}
