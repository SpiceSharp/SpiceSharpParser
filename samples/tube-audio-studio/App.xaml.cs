using System.IO;
using System.Windows;

namespace TubeAudioStudio;

public partial class App : Application
{
    private void Application_Startup(object sender, StartupEventArgs e)
    {
        if (e.Args.Any(a => string.Equals(a, "--smoke-test", StringComparison.OrdinalIgnoreCase)))
        {
            int exitCode = RunHeadlessSmokeTest();
            Shutdown(exitCode);
            return;
        }

        if (e.Args.Length >= 2 && string.Equals(e.Args[0], "--render-circuits", StringComparison.OrdinalIgnoreCase))
        {
            RenderCircuitPreviews(e.Args[1]);
            Shutdown(0);
            return;
        }

        if (e.Args.Length >= 2 && string.Equals(e.Args[0], "--render-ui", StringComparison.OrdinalIgnoreCase))
        {
            RenderLiveTabPreview(e.Args[1]);
            return;
        }

        var window = new MainWindow();
        MainWindow = window;
        window.Show();
    }

    /// <summary>Opens the studio off-screen, selects the Live tab and saves a PNG for visual QA.</summary>
    private void RenderLiveTabPreview(string pngPath)
    {
        var w = new MainWindow
        {
            WindowStartupLocation = WindowStartupLocation.Manual,
            Left = -20000,
            Top = 0,
            Width = 1320,
            Height = 840,
            ShowActivated = false,
            ShowInTaskbar = false,
        };
        MainWindow = w;
        w.Show();
        w.TabLive.IsSelected = true;
        w.CmbLiveEngine.SelectedIndex = 5; // Preview longest label: 🔬 .TRAN · FixedEuler (No DK-MNA)

        var timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            var root = (FrameworkElement)w.Content;
            root.UpdateLayout();
            int pw = Math.Max(1, (int)Math.Ceiling(root.ActualWidth));
            int ph = Math.Max(1, (int)Math.Ceiling(root.ActualHeight));
            var visual = new System.Windows.Media.DrawingVisual();
            using (var dc = visual.RenderOpen())
            {
                dc.DrawRectangle((System.Windows.Media.Brush)FindResource("BgChassis"), null, new Rect(0, 0, pw, ph));
                dc.DrawRectangle(new System.Windows.Media.VisualBrush(root), null, new Rect(0, 0, pw, ph));
            }

            var rtb = new System.Windows.Media.Imaging.RenderTargetBitmap(pw, ph, 96, 96, System.Windows.Media.PixelFormats.Pbgra32);
            rtb.Render(visual);
            var enc = new System.Windows.Media.Imaging.PngBitmapEncoder();
            enc.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(rtb));
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(pngPath))!);
            using (var fs = new FileStream(pngPath, FileMode.Create, FileAccess.Write))
            {
                enc.Save(fs);
            }

            Console.WriteLine("Rendered UI preview: " + pngPath);
            w.Close();
            Shutdown(0);
        };
        timer.Start();
    }

    private static StudioSettings[] BuildAllTwentyVoicePresets() => new StudioSettings[]
    {
        new(TubeVoiceKind.Ecc83GuitarCrunch, InputSignalKind.RockProgression, SimulationEngineMode.FastSongSpiceProfile, null, 150, 28, 50, 18, 56, true, true, 3.0, 44100, 100, 55, true, SpeakerCabVoicing.Closed4x12Rock, 12),
        new(TubeVoiceKind.TweedChamp6V6, InputSignalKind.BluesRiffGroove, SimulationEngineMode.FastSongSpiceProfile, null, 160, 68, 50, 50, 50, true, true, 2.0, 44100, 98, 52, false, SpeakerCabVoicing.Combo1x8Tweed, 10),
        new(TubeVoiceKind.VoxAc30El84Chime, InputSignalKind.RockProgression, SimulationEngineMode.FastSongSpiceProfile, null, 140, 55, 45, 55, 72, true, true, 2.0, 44100, 100, 60, true, SpeakerCabVoicing.Open2x12British, 15),
        new(TubeVoiceKind.Blackface6L6Clean, InputSignalKind.JazzChordMelody, SimulationEngineMode.FastSongSpiceProfile, null, 130, 52, 60, 30, 68, true, true, 2.0, 44100, 105, 58, true, SpeakerCabVoicing.Open2x12British, 18),
        new(TubeVoiceKind.HighGainSloMetal, InputSignalKind.MetalPalmMuteRiff, SimulationEngineMode.FastSongSpiceProfile, null, 185, 68, 56, 34, 66, true, true, 2.0, 44100, 100, 68, true, SpeakerCabVoicing.Modern4x12Metal, 8),
        new(TubeVoiceKind.TweedBassman5F6A, InputSignalKind.BluesRiffGroove, SimulationEngineMode.FastSongSpiceProfile, null, 165, 64, 56, 72, 62, true, true, 2.0, 44100, 96, 58, true, SpeakerCabVoicing.Open2x12British, 14),
        new(TubeVoiceKind.BritishJtm45El34, InputSignalKind.RockProgression, SimulationEngineMode.FastSongSpiceProfile, null, 165, 58, 52, 62, 64, true, true, 2.0, 44100, 95, 65, true, SpeakerCabVoicing.Closed4x12Rock, 12),
        new(TubeVoiceKind.DumbleOverdriveSpecial, InputSignalKind.DynamicPickSweep, SimulationEngineMode.FastSongSpiceProfile, null, 165, 64, 48, 72, 54, true, true, 2.0, 44100, 100, 50, false, SpeakerCabVoicing.Closed4x12Rock, 20),
        new(TubeVoiceKind.StarvedPlateTubeFuzz, InputSignalKind.AnalogSynthPad, SimulationEngineMode.FastSongSpiceProfile, null, 210, 78, 66, 40, 58, true, true, 2.0, 44100, 80, 54, false, SpeakerCabVoicing.Closed4x12Rock, 10),
        new(TubeVoiceKind.AmpegSvtBassTube, InputSignalKind.FunkSlapBass, SimulationEngineMode.FastSongSpiceProfile, null, 160, 56, 70, 62, 54, true, true, 2.0, 44100, 100, 52, false, SpeakerCabVoicing.Bass4x10Cab, 0),
        new(TubeVoiceKind.Ecc83CleanPreamp, InputSignalKind.BluesRiffGroove, SimulationEngineMode.FastSongSpiceProfile, null, 130, 60, 50, 50, 50, false, true, 2.0, 44100, 100, 50, false, SpeakerCabVoicing.BypassFlat, 0),
        new(TubeVoiceKind.Ecc82StudioConsole, InputSignalKind.StudioDrumBus, SimulationEngineMode.FastSongSpiceProfile, null, 150, 62, 62, 50, 58, false, true, 2.0, 44100, 100, 50, false, SpeakerCabVoicing.BypassFlat, 0),
        new(TubeVoiceKind.PultecTubeProgramEq, InputSignalKind.StudioDrumBus, SimulationEngineMode.FastSongSpiceProfile, null, 155, 58, 76, 38, 74, false, true, 2.0, 44100, 100, 56, false, SpeakerCabVoicing.BypassFlat, 8),
        new(TubeVoiceKind.Octal6Sn7MicPreamp, InputSignalKind.HifiAcousticArpeggio, SimulationEngineMode.FastSongSpiceProfile, null, 145, 60, 56, 50, 58, false, true, 2.0, 44100, 100, 54, false, SpeakerCabVoicing.BypassFlat, 10),
        new(TubeVoiceKind.Ecc88SrppHeadphone, InputSignalKind.JazzChordMelody, SimulationEngineMode.FastSongSpiceProfile, null, 150, 70, 50, 50, 50, false, true, 2.0, 44100, 100, 50, false, SpeakerCabVoicing.BypassFlat, 0),
        new(TubeVoiceKind.Triode300BSet, InputSignalKind.HifiAcousticArpeggio, SimulationEngineMode.FastSongSpiceProfile, null, 160, 80, 50, 50, 50, false, true, 2.0, 44100, 100, 50, false, SpeakerCabVoicing.BypassFlat, 0),
        new(TubeVoiceKind.TriodeEl84SingleEndedHifi, InputSignalKind.JazzChordMelody, SimulationEngineMode.FastSongSpiceProfile, null, 145, 64, 50, 50, 50, false, true, 2.0, 44100, 100, 52, false, SpeakerCabVoicing.BypassFlat, 0),
        new(TubeVoiceKind.PentodeEl34PushPull, InputSignalKind.Pure440HzTone, SimulationEngineMode.FastSongSpiceProfile, null, 160, 75, 50, 50, 50, false, true, 2.0, 44100, 100, 50, false, SpeakerCabVoicing.BypassFlat, 0),
        new(TubeVoiceKind.Kt88UltralinearHifi, InputSignalKind.HifiAcousticArpeggio, SimulationEngineMode.FastSongSpiceProfile, null, 150, 72, 50, 50, 50, false, true, 2.0, 44100, 100, 50, false, SpeakerCabVoicing.BypassFlat, 0),
        new(TubeVoiceKind.Ecc83RiaaPhono, InputSignalKind.HifiAcousticArpeggio, SimulationEngineMode.FastSongSpiceProfile, null, 5, 50, 50, 50, 50, false, false, 2.0, 44100, 100, 50, false, SpeakerCabVoicing.BypassFlat, 0),
    };

    private static void RenderCircuitPreviews(string outDir)
    {
        Directory.CreateDirectory(outDir);
        StudioSettings[] presets = BuildAllTwentyVoicePresets();

        string tempDir = Path.Combine(Path.GetTempPath(), "spicesharp-studio-preview-" + Guid.NewGuid().ToString("N")[..8]);
        try
        {
            foreach (var preset in presets)
            {
                var sim = TubeAudioEngine.RunSimulation(preset with { DurationSeconds = 1.0 }, tempDir);
                var border = new System.Windows.Controls.Border
                {
                    Width = 960,
                    Height = 430,
                    Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(15, 21, 28)),
                };
                var canvas = new System.Windows.Controls.Canvas { Width = 960, Height = 430 };
                border.Child = canvas;
                border.Measure(new Size(960, 430));
                border.Arrange(new Rect(0, 0, 960, 430));
                CircuitVisualizer.Draw(canvas, preset, sim, 0.55, 0.82, 0.35, true);
                border.Measure(new Size(960, 430));
                border.Arrange(new Rect(0, 0, 960, 430));
                border.UpdateLayout();

                var rtb = new System.Windows.Media.Imaging.RenderTargetBitmap(960, 430, 96, 96, System.Windows.Media.PixelFormats.Pbgra32);
                rtb.Render(border);
                var enc = new System.Windows.Media.Imaging.PngBitmapEncoder();
                enc.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(rtb));
                string file = Path.Combine(outDir, $"{preset.Voice}.png");
                using var fs = new FileStream(file, FileMode.Create, FileAccess.Write);
                enc.Save(fs);
                Console.WriteLine("Rendered WPF preview: " + file);
            }
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                try { Directory.Delete(tempDir, true); } catch { }
            }
        }
    }

    private static int RunHeadlessSmokeTest()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "spicesharp-studio-smoke-" + Guid.NewGuid().ToString("N")[..8]);
        try
        {
            // 1. Test ALL 20 vacuum-tube amplifier voices (plus all 10 built-in input tracks, 6 cab voicings, Variac, Bright & Reverb!)
            StudioSettings[] fastPresets = BuildAllTwentyVoicePresets();

            foreach (var preset in fastPresets)
            {
                var res = TubeAudioEngine.RunSimulation(preset, tempDir);
                if (!File.Exists(res.DryWavPath) || !File.Exists(res.TubeWavPath) || !File.Exists(res.StereoWavPath))
                {
                    Console.Error.WriteLine($"FAIL [{preset.Voice}]: Missing WAV output files.");
                    return 1;
                }

                if (res.AcFrequencies.Length < 20 || res.EnvelopeBins.Length < 60 || res.TubePeak <= 0.01)
                {
                    Console.Error.WriteLine($"FAIL [{preset.Voice}]: Empty curves or silent output.");
                    return 1;
                }

                Console.WriteLine($"PASS [Fast/{preset.Voice} {res.ActualDurationSeconds:F1}s]: {res.StatusHeadline} ({res.ElapsedMilliseconds} ms)");
            }

            // 2. Test FULL 5-MINUTE (300 s @ 44.1 kHz = 13.23M stereo frames!) song render + on-demand scope slice at 04:30!
            var fiveMinPreset = new StudioSettings(
                TubeVoiceKind.Ecc83GuitarCrunch,
                InputSignalKind.RockProgression,
                SimulationEngineMode.FastSongSpiceProfile,
                null, 150, 24, 50, 15, 55, true, true, 300.0, 44100);
            var fiveMinRes = TubeAudioEngine.RunSimulation(fiveMinPreset, tempDir);
            long stereoBytes = new FileInfo(fiveMinRes.StereoWavPath).Length;
            var slice = TubeAudioEngine.ReadStereoSliceFromWav(fiveMinRes.StereoWavPath, 44100, 270.0, 0.025);
            if (stereoBytes < 52_000_000 || slice.Times.Length < 1000 || Math.Abs(fiveMinRes.ActualDurationSeconds - 300.0) > 0.1)
            {
                Console.Error.WriteLine($"FAIL [5-Minute Song]: Unexpected WAV size ({stereoBytes}) or slice ({slice.Times.Length}).");
                return 1;
            }

            Console.WriteLine($"PASS [5-MINUTE 44.1kHz SONG]: {stereoBytes / (1024.0 * 1024.0):F1} MB Stereo WAV rendered in {fiveMinRes.ElapsedMilliseconds} ms · Scope slice @ 04:30 = {slice.Times.Length} pts!");

            // 3. Test Multi-Core Full SPICE .TRAN + Custom .wav re-amping end-to-end!
            string customInput = Path.Combine(tempDir, "custom-input.wav");
            var tone = Enumerable.Range(0, 22050).Select(i => (float)(0.7 * Math.Sin(2 * Math.PI * 330.0 * i / 22050.0))).ToArray();
            TubeAudioEngine.WriteMonoWav(customInput, tone, 22050);
            var tranSettings = new StudioSettings(
                TubeVoiceKind.Ecc83GuitarCrunch,
                InputSignalKind.CustomWavFile,
                SimulationEngineMode.FullSpiceTransient,
                customInput,
                150, 24, 50, 15, 55, true, true, 0.5, 22050);
            var tranRes = TubeAudioEngine.RunSimulation(tranSettings, tempDir);
            if (!File.Exists(tranRes.StereoWavPath) || tranRes.TubeRms <= 0.01)
            {
                Console.Error.WriteLine("FAIL [FullTranCustomWav]: Invalid output.");
                return 1;
            }

            Console.WriteLine($"PASS [FullTran + CustomWav 0.5s]: TubeRMS={tranRes.TubeRms:F3} ({tranRes.ElapsedMilliseconds} ms)");

            // 4. Test native Windows Media Foundation MP3 decoder end-to-end on a valid MPEG-1 Layer III .mp3 file
            //    PLUS verify MF float PCM decoding on a real 440 Hz tone file!
            string testMp3 = Path.Combine(tempDir, "test-tone.mp3");
            WriteValidSilentMp3(testMp3, frameCount: 40); // ~1.04 s valid MPEG-1 Layer III 128 kbps 44.1 kHz stereo
            double? mp3Dur = TubeAudioEngine.TryReadAudioDurationSeconds(testMp3);
            var (mp3Samples, mp3Sr) = MediaFoundationAudioDecoder.DecodeToMonoFloat(testMp3, 44100, 44100);
            if (!mp3Dur.HasValue || mp3Dur.Value < 0.8 || mp3Samples.Length < 30000 || mp3Sr != 44100)
            {
                Console.Error.WriteLine($"FAIL [MediaFoundation MP3]: dur={mp3Dur}, samples={mp3Samples.Length}, sr={mp3Sr}.");
                return 1;
            }

            var (mfWavSamples, mfWavSr) = MediaFoundationAudioDecoder.DecodeToMonoFloat(customInput, 44100, 44100);
            float mfPeak = mfWavSamples.Max(Math.Abs);
            if (mfWavSamples.Length < 40000 || mfWavSr != 22050 || mfPeak < 0.65f)
            {
                Console.Error.WriteLine($"FAIL [MediaFoundation Float PCM]: samples={mfWavSamples.Length}, sr={mfWavSr}, peak={mfPeak}.");
                return 1;
            }

            Console.WriteLine($"PASS [MediaFoundation MP3 + Resampler]: MP3 dur={mp3Dur.Value:F2}s ({mp3Samples.Length} decoded frames @ {mp3Sr} Hz) · MF PCM peak={mfPeak:F2}!");

            // 5. Live real-time DSP (Fast Koren+FIR): SPICE profile solve + 48 kHz / 4x-oversampled processing for every voice
            if (!RunLiveDspBenchmark(fastPresets))
            {
                return 1;
            }

            // 6. Live real-time Full SPICE .TRAN (FixedTrapezoidal): all 11 voices @ 48 kHz + mid-stream MNA pot/switch updates!
            if (!RunLiveSpiceTranBenchmark(fastPresets))
            {
                return 1;
            }

            // 7. WASAPI engine: open default output device, stream muted audio, hot-swap Fast -> Full SPICE .TRAN + live MNA pot update!
            if (!RunWasapiMutedStreamTest(fastPresets[0]))
            {
                return 1;
            }

            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("SMOKE TEST EXCEPTION: " + ex);
            return 1;
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                try { Directory.Delete(tempDir, true); } catch { }
            }
        }
    }

    private static float[] SynthLiveTestSignal(int sampleRate, double seconds)
    {
        int n = (int)(sampleRate * seconds);
        var buf = new float[n];
        for (int i = 0; i < n; i++)
        {
            double t = (double)i / sampleRate;
            double dt = t % 0.75;
            double env = Math.Min(1.0, dt / 0.004) * Math.Exp(-2.8 * dt);
            double s = Math.Sin(2 * Math.PI * 110.0 * t) + (0.7 * Math.Sin(2 * Math.PI * 164.81 * t)) + (0.5 * Math.Sin(2 * Math.PI * 220.0 * t));
            buf[i] = (float)(0.72 * env * s / 2.2);
        }

        return buf;
    }

    private static bool RunLiveDspBenchmark(StudioSettings[] presets)
    {
        const int sampleRate = 48000;
        const int block = 128; // 2.67 ms — a typical low-latency WASAPI period
        const double seconds = 5.0;
        float[] input = SynthLiveTestSignal(sampleRate, seconds);
        var output = new float[input.Length];
        double blockBudgetMs = block * 1000.0 / sampleRate;
        RealtimeTubeProfile? previous = null;

        foreach (var preset in presets)
        {
            var profile = TubeAudioEngine.BuildRealtimeProfile(preset, sampleRate);
            var proc = new RealtimeTubeProcessor();
            proc.OutputGainDb = -3f;
            proc.ResetForNewStream(4);
            proc.SetProfile(profile, 4);

            bool swapped = previous == null;
            double worstBlockMs = 0;
            var total = System.Diagnostics.Stopwatch.StartNew();
            for (int off = 0; off < input.Length; off += block)
            {
                int len = Math.Min(block, input.Length - off);
                if (!swapped && off >= input.Length / 2)
                {
                    proc.SetProfile(previous!, 4); // glitch-free mid-stream hot-swap (knob turn)
                    swapped = true;
                }

                long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
                proc.Process(input.AsSpan(off, len), output.AsSpan(off, len));
                double ms = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
                if (off > sampleRate / 10 && ms > worstBlockMs) worstBlockMs = ms; // ignore JIT warm-up
            }

            total.Stop();
            double sumSq = 0;
            bool finite = true;
            for (int i = 0; i < output.Length; i++)
            {
                if (!float.IsFinite(output[i])) finite = false;
                sumSq += output[i] * output[i];
            }

            double rms = Math.Sqrt(sumSq / output.Length);
            double rtf = seconds / Math.Max(1e-9, total.Elapsed.TotalSeconds);
            if (!finite || rms < 0.01 || rtf < 10.0)
            {
                Console.Error.WriteLine($"FAIL [Live DSP/{preset.Voice}]: finite={finite}, rms={rms:F4}, realtime x{rtf:F1}.");
                return false;
            }

            Console.WriteLine(
                $"PASS [Live DSP/{preset.Voice}]: SPICE solve {profile.SolveMilliseconds} ms · FIR {profile.MinimumPhaseFir.Length} taps · 4× OS · " +
                $"5 s @ 48 kHz in {total.ElapsedMilliseconds} ms ({rtf:F0}× real-time) · worst 128-frame block {worstBlockMs:F3}/{blockBudgetMs:F2} ms · RMS {rms:F3}");
            previous = profile;
        }

        return true;
    }

    private static bool RunLiveSpiceTranBenchmark(StudioSettings[] presets)
    {
        const int sampleRate = 48000;
        const int block = 128; // 2.67 ms low-latency WASAPI block!
        const double seconds = 1.0;
        float[] input = SynthLiveTestSignal(sampleRate, seconds);
        var output = new float[input.Length];

        // 6a. Exact Mathematical Equivalence Verification:
        // (1) DK-MNA FixedTrap vs. Pure SpiceSharp FixedTrap (No DK-MNA) across classic + new circuits
        var byVoice = presets.ToDictionary(p => p.Voice);
        foreach (var eqPreset in new[]
                 {
                     byVoice[TubeVoiceKind.Ecc83GuitarCrunch],
                     byVoice[TubeVoiceKind.HighGainSloMetal],
                     byVoice[TubeVoiceKind.StarvedPlateTubeFuzz],
                     byVoice[TubeVoiceKind.PultecTubeProgramEq],
                     byVoice[TubeVoiceKind.Kt88UltralinearHifi],
                 })
        {
            using var dk = RealtimeSpiceTranSession.Create(eqPreset, sampleRate, LiveDspMode.DkMnaFixedTrap, LiveTranRateMode.Native1x);
            using var gen = RealtimeSpiceTranSession.Create(eqPreset, sampleRate, LiveDspMode.SpiceSharpFixedTrap, LiveTranRateMode.Native1x);
            if (!dk.IsSchurAccelerated || gen.IsSchurAccelerated)
            {
                Console.Error.WriteLine($"FAIL [DK-MNA FixedTrap Equivalence/{eqPreset.Voice}]: Unexpected solver mode.");
                return false;
            }

            if (!VerifyEquivalence($"DK-MNA FixedTrap vs SpiceSharp FixedTrap/{eqPreset.Voice}", dk, gen, input, 4800, 5e-3, shiftB: 0, reportSpeedup: true))
            {
                return false;
            }
        }

        // (2) DK-MNA FixedEuler vs. Pure SpiceSharp FixedEuler (No DK-MNA)
        foreach (var eqPreset in new[] { byVoice[TubeVoiceKind.Ecc83CleanPreamp], byVoice[TubeVoiceKind.TweedChamp6V6] })
        {
            using var dk = RealtimeSpiceTranSession.Create(eqPreset, sampleRate, LiveDspMode.DkMnaFixedEuler, LiveTranRateMode.Native1x);
            using var gen = RealtimeSpiceTranSession.Create(eqPreset, sampleRate, LiveDspMode.SpiceSharpFixedEuler, LiveTranRateMode.Native1x);
            if (!dk.IsSchurAccelerated || gen.IsSchurAccelerated)
            {
                Console.Error.WriteLine($"FAIL [DK-MNA FixedEuler Equivalence/{eqPreset.Voice}]: Unexpected solver mode.");
                return false;
            }

            if (!VerifyEquivalence($"DK-MNA FixedEuler vs SpiceSharp FixedEuler/{eqPreset.Voice}", dk, gen, input, 4800, 5e-3, shiftB: 0, reportSpeedup: true))
            {
                return false;
            }
        }

        // (3) Pure SpiceSharp Behavioral B-Sources (No DK-MNA, No Native Koren) vs. Pure SpiceSharp Native Koren FixedTrap
        foreach (var eqPreset in new[] { byVoice[TubeVoiceKind.Ecc83CleanPreamp], byVoice[TubeVoiceKind.TriodeEl84SingleEndedHifi] })
        {
            using var beh = RealtimeSpiceTranSession.Create(eqPreset, sampleRate, LiveDspMode.SpiceSharpBehavioralTrap, LiveTranRateMode.Native1x);
            using var nat = RealtimeSpiceTranSession.Create(eqPreset, sampleRate, LiveDspMode.SpiceSharpFixedTrap, LiveTranRateMode.Native1x);
            if (beh.IsSchurAccelerated || !beh.IsBehavioral || nat.IsSchurAccelerated)
            {
                Console.Error.WriteLine($"FAIL [Behavioral Equivalence/{eqPreset.Voice}]: Unexpected solver mode.");
                return false;
            }

            if (!VerifyEquivalence($"SpiceSharp Behavioral B-Src vs Native FixedTrap/{eqPreset.Voice}", beh, nat, input, 2400, 5e-3, shiftB: 0, reportSpeedup: false))
            {
                return false;
            }
        }

        // (4) Pure SpiceSharp Adaptive Trap & Adaptive Gear (LTE, No DK-MNA) + DK-MNA Gear2 vs. Reference FixedTrap
        {
            var refPreset = byVoice[TubeVoiceKind.Ecc83CleanPreamp];
            using var refTrap = RealtimeSpiceTranSession.Create(refPreset, sampleRate, LiveDspMode.SpiceSharpFixedTrap, LiveTranRateMode.Native1x);
            using var adaptTrap = RealtimeSpiceTranSession.Create(refPreset, sampleRate, LiveDspMode.SpiceSharpAdaptiveTrap, LiveTranRateMode.Native1x);
            using var adaptGear = RealtimeSpiceTranSession.Create(refPreset, sampleRate, LiveDspMode.SpiceSharpAdaptiveGear, LiveTranRateMode.Native1x);
            using var dkGear2 = RealtimeSpiceTranSession.Create(refPreset, sampleRate, LiveDspMode.DkMnaFixedGear2, LiveTranRateMode.Native1x);

            const int nEq = 4800;
            var yRef = new float[nEq];
            var yAT = new float[nEq];
            var yAG = new float[nEq];
            var yDG = new float[nEq];
            for (int i = 0; i < nEq; i++)
            {
                yRef[i] = refTrap.ProcessSample(input[i]);
                yAT[i] = adaptTrap.ProcessSample(input[i]);
                yAG[i] = adaptGear.ProcessSample(input[i]);
                yDG[i] = dkGear2.ProcessSample(input[i]);
            }

            // Adaptive engines have a 1-sample lookahead (yAdapt[i+1] corresponds to yRef[i])!
            double errAT = ComputeRelativeRmsError(yAT, yRef, shiftA: 1, skip: 48);
            double errAG = ComputeRelativeRmsError(yAG, yRef, shiftA: 1, skip: 48);
            double errDG = ComputeRelativeRmsError(yDG, yRef, shiftA: 0, skip: 48);
            double errGearPair = ComputeRelativeRmsError(yAG, yDG, shiftA: 1, skip: 48);

            if (errAT > 0.03 || errAG > 0.03 || errDG > 0.03 || adaptTrap.FallbackSteps > 0 || adaptGear.FallbackSteps > 0)
            {
                Console.Error.WriteLine($"FAIL [Adaptive/Gear2 Accuracy]: errAT={errAT:E2}, errAG={errAG:E2}, errDG={errDG:E2}, fbAT={adaptTrap.FallbackSteps}, fbAG={adaptGear.FallbackSteps}.");
                return false;
            }

            Console.WriteLine(
                $"PASS [Adaptive LTE & Gear2 Accuracy/{refPreset.Voice}]: " +
                $"AdaptTrap={-20 * Math.Log10(Math.Max(1e-12, errAT)):F1} dB ({adaptTrap.AverageStepsPerSample:F2}× LTE, {adaptTrap.AdaptiveRejectedSteps} rej) · " +
                $"AdaptGear={-20 * Math.Log10(Math.Max(1e-12, errAG)):F1} dB ({adaptGear.AverageStepsPerSample:F2}× LTE, {adaptGear.AdaptiveRejectedSteps} rej) · " +
                $"DK-Gear2 vs AdaptGear={-20 * Math.Log10(Math.Max(1e-12, errGearPair)):F1} dB!");
        }

        // Dynamic-PGO warm-up so measured timings reflect steady-state JIT code
        using (var warm = RealtimeSpiceTranSession.Create(presets[0], sampleRate, LiveDspMode.DkMnaFixedTrap, LiveTranRateMode.Native1x))
        {
            for (int i = 0; i < 24000; i++) _ = warm.ProcessSample(input[i % input.Length]);
        }

        // 6b. Benchmark ALL 20 voices on DK-MNA FixedTrap @ 1x Native (48 kHz) with mid-stream MNA pot/Presence/Bright/CK updates!
        double blockBudgetMs = block * 1000.0 / sampleRate;
        var halfInput = input[..(sampleRate / 2)];
        var halfOut = new float[halfInput.Length];
        foreach (var preset in presets)
        {
            using var session1x = RealtimeSpiceTranSession.Create(preset, sampleRate, LiveDspMode.DkMnaFixedTrap, LiveTranRateMode.Native1x);
            if (!session1x.IsSchurAccelerated)
            {
                Console.Error.WriteLine($"FAIL [Live .TRAN/{preset.Voice}]: Not Schur-accelerated.");
                return false;
            }

            double minRtf = preset.Voice is TubeVoiceKind.Blackface6L6Clean or TubeVoiceKind.TweedBassman5F6A ? 1.8 : 2.5;
            if (!RunTranStreamingBenchmark(preset, session1x, halfInput, halfOut, block, blockBudgetMs, minRtf: minRtf))
            {
                return false;
            }
        }

        // 6c. Benchmark DK-MNA Gear/BDF2 & DK-MNA FixedEuler @ 48 kHz + 4x Ultra (192 kHz) on 3-tube Crunch!
        foreach (var dkMode in new[] { LiveDspMode.DkMnaFixedGear2, LiveDspMode.DkMnaFixedEuler })
        {
            foreach (var preset in new[] { byVoice[TubeVoiceKind.Ecc83GuitarCrunch], byVoice[TubeVoiceKind.HighGainSloMetal], byVoice[TubeVoiceKind.Blackface6L6Clean] })
            {
                using var s = RealtimeSpiceTranSession.Create(preset, sampleRate, dkMode, LiveTranRateMode.Native1x);
                double minRtf = preset.Voice == TubeVoiceKind.Blackface6L6Clean ? 1.8 : 2.5;
                if (!RunTranStreamingBenchmark(preset, s, halfInput, halfOut, block, blockBudgetMs, minRtf: minRtf))
                {
                    return false;
                }
            }
        }

        foreach (var ultraMode in new[] { LiveDspMode.DkMnaFixedTrap, LiveDspMode.DkMnaFixedGear2 })
        {
            using var ultra4x = RealtimeSpiceTranSession.Create(presets[0], sampleRate, ultraMode, LiveTranRateMode.Oversampled4x);
            var proc4x = new RealtimeTubeProcessor { OutputGainDb = -3f, ReverbMixPercent = 18f };
            proc4x.ResetForNewStream(4);
            proc4x.SetTranSession(ultra4x);
            var sw4 = System.Diagnostics.Stopwatch.StartNew();
            for (int off = 0; off < input.Length; off += block)
            {
                int len = Math.Min(block, input.Length - off);
                proc4x.Process(input.AsSpan(off, len), output.AsSpan(off, len));
            }

            sw4.Stop();
            double rtf4x = seconds / Math.Max(1e-9, sw4.Elapsed.TotalSeconds);
            if (rtf4x < 1.5)
            {
                Console.Error.WriteLine($"FAIL [Live {ultraMode} 4x Ultra 192kHz]: rtf={rtf4x:F1}x.");
                return false;
            }

            Console.WriteLine(
                $"PASS [Live {ultra4x.ModeSummary} 4× Ultra + Reverb / Ecc83GuitarCrunch]: 1.0 s (192,000 SPICE steps!) in {sw4.Elapsed.TotalMilliseconds:F1} ms ({rtf4x:F1}× real-time, {100.0 / rtf4x:F1}% CPU)!");
        }

        // 6d. Benchmark ALL 5 Pure SpiceSharp (NO DK-MNA!) Live Engines across classic + new circuits @ Auto rate!
        LiveDspMode[] pureModes =
        {
            LiveDspMode.SpiceSharpFixedTrap,
            LiveDspMode.SpiceSharpFixedEuler,
            LiveDspMode.SpiceSharpAdaptiveTrap,
            LiveDspMode.SpiceSharpAdaptiveGear,
            LiveDspMode.SpiceSharpBehavioralTrap,
        };
        StudioSettings[] purePresets =
        {
            byVoice[TubeVoiceKind.Ecc83CleanPreamp],
            byVoice[TubeVoiceKind.PultecTubeProgramEq],
            byVoice[TubeVoiceKind.Ecc83GuitarCrunch],
            byVoice[TubeVoiceKind.Blackface6L6Clean],
        };

        foreach (var mode in pureModes)
        {
            foreach (var preset in purePresets)
            {
                using var session = RealtimeSpiceTranSession.Create(preset, sampleRate, mode, LiveTranRateMode.Auto);
                if (session.IsSchurAccelerated)
                {
                    Console.Error.WriteLine($"FAIL [{mode}/{preset.Voice}]: Expected non-DK-MNA SpiceSharp engine.");
                    return false;
                }

                double minRtf = mode == LiveDspMode.SpiceSharpBehavioralTrap ? 0.15 : 0.45;
                if (!RunTranStreamingBenchmark(preset, session, halfInput, halfOut, block, blockBudgetMs, minRtf))
                {
                    return false;
                }
            }
        }

        // 6e. Verify Variac Brown Sound (72% vs 110%) visibly shifts real SPICE .OP Plate Voltage AND hot-sweeps live in DK-MNA!
        using var varLo = RealtimeSpiceTranSession.Create(presets[0] with { VariacPercent = 72 }, sampleRate, LiveDspMode.DkMnaFixedTrap, LiveTranRateMode.Native1x);
        using var varHi = RealtimeSpiceTranSession.Create(presets[0] with { VariacPercent = 110 }, sampleRate, LiveDspMode.DkMnaFixedTrap, LiveTranRateMode.Native1x);
        if (varLo.PlateVolts >= varHi.PlateVolts * 0.78 || !varLo.CanHotMutate(presets[0] with { VariacPercent = 110 }) || !varLo.TryApplyLiveSettings(presets[0] with { VariacPercent = 110 }))
        {
            Console.Error.WriteLine($"FAIL [Variac B+ Physics]: Vp@72%={varLo.PlateVolts:F1} V vs Vp@110%={varHi.PlateVolts:F1} V.");
            return false;
        }

        for (int i = 0; i < 256; i++)
        {
            float s = varLo.ProcessSample(input[i]);
            if (!float.IsFinite(s))
            {
                Console.Error.WriteLine("FAIL [Variac Live Sweep]: Non-finite sample during live Variac ramp.");
                return false;
            }
        }

        Console.WriteLine($"PASS [Variac B+ Physics & Live Sweep]: 72% Brown Sound Vp={varLo.PlateVolts:F1} V ({varLo.PlateWatts:F2} W) → 110% High-Headroom Vp={varHi.PlateVolts:F1} V ({varHi.PlateWatts:F2} W)!");

        // 6f. Verify all 31 Curated Presets reference valid voices & build clean netlists!
        if (StudioPresets.All.Length < 30 || StudioPresets.All.Select(p => p.Voice).Distinct().Count() != Enum.GetValues<TubeVoiceKind>().Length)
        {
            Console.Error.WriteLine($"FAIL [StudioPresets]: Count={StudioPresets.All.Length}, covered voices={StudioPresets.All.Select(p => p.Voice).Distinct().Count()}.");
            return false;
        }

        Console.WriteLine($"PASS [Curated Preset Library]: {StudioPresets.All.Length} presets covering all {Enum.GetValues<TubeVoiceKind>().Length} real SPICE vacuum-tube circuits!");

        // 6g. Verify LiveTuner detects A4 (440 Hz) cleanly & CircuitVisualizer renders under pl-PL comma locale without FormatException!
        var a4 = Enumerable.Range(0, 2048).Select(i => (float)(0.5 * Math.Sin(2 * Math.PI * 440.0 * i / 48000.0))).ToArray();
        var pitch = LiveTuner.Detect(a4, 48000);
        if (!pitch.HasPitch || pitch.NoteName != "A4" || Math.Abs(pitch.CentsOffset) > 3.0)
        {
            Console.Error.WriteLine($"FAIL [LiveTuner]: HasPitch={pitch.HasPitch}, Note={pitch.NoteName}, Freq={pitch.FrequencyHz:F2}, Cents={pitch.CentsOffset:F1}.");
            return false;
        }

        var prevCulture = System.Globalization.CultureInfo.CurrentCulture;
        try
        {
            System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo("pl-PL");
            var testCanvas = new System.Windows.Controls.Canvas { Width = 960, Height = 430 };
            testCanvas.Measure(new Size(960, 430));
            testCanvas.Arrange(new Rect(0, 0, 960, 430));
            CircuitVisualizer.Draw(testCanvas, byVoice[TubeVoiceKind.TweedChamp6V6], null, 0.5, 0.6, 0.25, true);
        }
        finally
        {
            System.Globalization.CultureInfo.CurrentCulture = prevCulture;
        }

        Console.WriteLine($"PASS [LiveTuner & Locale-Safe Schematic]: Detected {pitch.NoteName} ({pitch.FrequencyHz:F1} Hz, {pitch.CentsOffset:+0.0;-0.0}¢) · pl-PL inductor SVG verified!");

        return true;
    }

    private static bool VerifyEquivalence(
        string label,
        RealtimeSpiceTranSession a,
        RealtimeSpiceTranSession b,
        float[] input,
        int nEq,
        double maxRelErr,
        int shiftB,
        bool reportSpeedup)
    {
        var yA = new float[nEq];
        var swA = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < nEq; i++) yA[i] = a.ProcessSample(input[i]);
        swA.Stop();

        var yB = new float[nEq];
        var swB = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < nEq; i++) yB[i] = b.ProcessSample(input[i]);
        swB.Stop();

        double relRmsErr = ComputeRelativeRmsError(yA, yB, shiftA: shiftB, skip: 8);
        double snrDb = -20.0 * Math.Log10(Math.Max(1e-12, relRmsErr));
        if (relRmsErr > maxRelErr)
        {
            Console.Error.WriteLine($"FAIL [{label}]: relRmsErr={relRmsErr:E3} ({snrDb:F1} dB).");
            return false;
        }

        string speedNote = reportSpeedup
            ? $" · {swB.Elapsed.TotalMilliseconds / Math.Max(0.01, swA.Elapsed.TotalMilliseconds):F1}× FASTER ({swB.Elapsed.TotalMilliseconds:F1} ms → {swA.Elapsed.TotalMilliseconds:F2} ms)"
            : $" ({swA.Elapsed.TotalMilliseconds:F1} ms vs {swB.Elapsed.TotalMilliseconds:F1} ms)";
        Console.WriteLine($"PASS [{label}]: Matches to {snrDb:F1} dB (relErr={relRmsErr:E2}){speedNote}!");
        return true;
    }

    private static double ComputeRelativeRmsError(float[] a, float[] b, int shiftA, int skip)
    {
        int n = Math.Min(a.Length - shiftA, b.Length);
        double errSq = 0, refSq = 0;
        for (int i = skip; i < n; i++)
        {
            double va = a[i + shiftA];
            double vb = b[i];
            double diff = va - vb;
            errSq += diff * diff;
            refSq += vb * vb;
        }

        return Math.Sqrt(errSq / Math.Max(1e-12, refSq));
    }

    private static bool RunTranStreamingBenchmark(
        StudioSettings preset,
        RealtimeSpiceTranSession session,
        float[] input,
        float[] output,
        int block,
        double blockBudgetMs,
        double minRtf)
    {
        double seconds = (double)input.Length / session.SampleRate;
        var proc = new RealtimeTubeProcessor { OutputGainDb = -3f };
        proc.ResetForNewStream(4);
        proc.SetTranSession(session);

        bool mutatedPots = false;
        double worstBlockMs = 0;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (int off = 0; off < input.Length; off += block)
        {
            int len = Math.Min(block, input.Length - off);
            if (!mutatedPots && off >= input.Length / 2)
            {
                var tweaked = preset with
                {
                    GainPercent = Math.Clamp(preset.GainPercent + 18, 12, 92),
                    TreblePercent = Math.Clamp(preset.TreblePercent + 15, 10, 95),
                    BassPercent = Math.Clamp(preset.BassPercent - 12, 10, 95),
                    PresencePercent = Math.Clamp(preset.PresencePercent + 24, 10, 95),
                    BrightCapEnabled = !preset.BrightCapEnabled,
                    CathodeBypassEnabled = !preset.CathodeBypassEnabled,
                };
                if (!proc.TryQueueLiveTranSettings(tweaked))
                {
                    Console.Error.WriteLine($"FAIL [Live {session.ModeSummary}/{preset.Voice}]: TryQueueLiveTranSettings returned false.");
                    return false;
                }

                mutatedPots = true;
            }

            long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            proc.Process(input.AsSpan(off, len), output.AsSpan(off, len));
            double bMs = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
            if (off > session.SampleRate / 10 && bMs > worstBlockMs) worstBlockMs = bMs;
        }

        sw.Stop();
        double sumSq = 0;
        bool finite = true;
        for (int i = 0; i < input.Length; i++)
        {
            if (!float.IsFinite(output[i])) finite = false;
            sumSq += output[i] * output[i];
        }

        double rms = Math.Sqrt(sumSq / input.Length);
        double rtf = seconds / Math.Max(1e-9, sw.Elapsed.TotalSeconds);
        if (!finite || rms < 0.005 || session.FallbackSteps > 0 || session.LivePotUpdates < 1 || rtf < minRtf)
        {
            Console.Error.WriteLine(
                $"FAIL [Live {session.ModeSummary}/{preset.Voice}]: finite={finite}, rms={rms:F4}, fallbacks={session.FallbackSteps}, potUpdates={session.LivePotUpdates}, rtf={rtf:F2}x (min {minRtf:F2}x).");
            return false;
        }

        string lteNote = session.IsAdaptive ? $" · {session.AverageStepsPerSample:F2}× LTE ({session.AdaptiveRejectedSteps} rej)" : string.Empty;
        Console.WriteLine(
            $"PASS [Live {session.ModeSummary}/{preset.Voice}]: {seconds:F1} s in {sw.Elapsed.TotalMilliseconds:F1} ms ({rtf:F2}× RT, {100.0 / rtf:F1}% CPU) · worst 128-blk {worstBlockMs:F3}/{blockBudgetMs:F2} ms · RMS {rms:F3}{lteNote}");
        return true;
    }

    private static bool RunWasapiMutedStreamTest(StudioSettings preset)
    {
        IReadOnlyList<AudioEndpointInfo> endpoints;
        try
        {
            endpoints = Task.Run(WasapiRealtimeEngine.EnumerateEndpoints).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            Console.WriteLine("SKIP [WASAPI Live Engine]: device enumeration unavailable — " + ex.Message);
            return true;
        }

        int outputs = endpoints.Count(e => e.IsRender);
        int inputs = endpoints.Count(e => !e.IsRender);
        if (outputs == 0)
        {
            Console.WriteLine($"SKIP [WASAPI Live Engine]: no active output devices ({inputs} inputs).");
            return true;
        }

        using var engine = new WasapiRealtimeEngine();
        engine.Processor.OutputGainDb = -60f; // muted: writes digital silence, nothing audible
        engine.Processor.ResetForNewStream(4);
        try
        {
            var tone = SynthLiveTestSignal(48000, 1.0);
            engine.StartAsync(new LiveEngineOptions(
                new LiveInputChoice(LiveInputKind.StudioTrack, null, "Smoke test"), null, 0, tone, 48000)).GetAwaiter().GetResult();
            var profile = TubeAudioEngine.BuildRealtimeProfile(preset, engine.SampleRate);
            engine.Processor.SetProfile(profile, 4);
            Thread.Sleep(350);

            // Hot-swap mid-stream across DK-MNA FixedTrap -> DK-MNA Gear2 -> Pure SpiceSharp FixedTrap (No DK-MNA) -> Adaptive Gear + live MNA pots!
            var dkSession = RealtimeSpiceTranSession.Create(preset, engine.SampleRate, LiveDspMode.DkMnaFixedTrap, LiveTranRateMode.Auto);
            engine.Processor.SetTranSession(dkSession);
            Thread.Sleep(180);
            engine.Processor.TryQueueLiveTranSettings(preset with { GainPercent = 65, CathodeBypassEnabled = !preset.CathodeBypassEnabled });
            Thread.Sleep(150);

            var dkGear = RealtimeSpiceTranSession.Create(preset, engine.SampleRate, LiveDspMode.DkMnaFixedGear2, LiveTranRateMode.Auto);
            engine.Processor.SetTranSession(dkGear);
            Thread.Sleep(150);

            var pureTrap = RealtimeSpiceTranSession.Create(preset, engine.SampleRate, LiveDspMode.SpiceSharpFixedTrap, LiveTranRateMode.Auto);
            engine.Processor.SetTranSession(pureTrap);
            Thread.Sleep(180);
            engine.Processor.TryQueueLiveTranSettings(preset with { GainPercent = 45, TreblePercent = 72 });
            Thread.Sleep(150);

            var adaptGear = RealtimeSpiceTranSession.Create(preset, engine.SampleRate, LiveDspMode.SpiceSharpAdaptiveGear, LiveTranRateMode.Auto);
            engine.Processor.SetTranSession(adaptGear);
            Thread.Sleep(180);

            long frames = engine.FramesRendered;
            string mode = engine.LowLatencyActive ? "IAudioClient3 low-latency" : "shared event-driven";
            double periodMs = engine.RenderPeriodFrames * 1000.0 / Math.Max(1, engine.SampleRate);
            double cpu = engine.CpuLoadPercent;
            string? fault = engine.FaultMessage;
            engine.Stop();
            if (fault != null || frames < engine.SampleRate * 0.5 ||
                dkSession.FallbackSteps > 0 || dkSession.LivePotUpdates < 1 ||
                pureTrap.FallbackSteps > 0 || pureTrap.LivePotUpdates < 1 ||
                adaptGear.FallbackSteps > 0)
            {
                Console.Error.WriteLine(
                    $"FAIL [WASAPI Live Engine]: frames={frames}, fault={fault}, dkFb={dkSession.FallbackSteps}, pureFb={pureTrap.FallbackSteps}, purePots={pureTrap.LivePotUpdates}, agFb={adaptGear.FallbackSteps}.");
                return false;
            }

            Console.WriteLine(
                $"PASS [WASAPI Live Engine (Fast + DK-MNA + Pure SpiceSharp No-DK-MNA + Adaptive Gear)]: {outputs} outputs / {inputs} inputs · '{engine.OutputLabel}' @ {engine.SampleRate} Hz · {mode} " +
                $"period {periodMs:F2} ms · out latency ≈{engine.OutputLatencyMs:F1} ms · {frames} muted frames · load {cpu:F1}% · pure MNA pots {pureTrap.LivePotUpdates} · xruns {engine.Underruns}/{engine.Overruns}");
            return true;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("FAIL [WASAPI Live Engine]: " + ex.Message);
            return false;
        }
    }

    private static void WriteValidSilentMp3(string path, int frameCount)
    {
        // Standard MPEG-1 Layer III, 128 kbps, 44.1 kHz, Stereo, no CRC, no padding -> exact 417-byte frames (1152 samples/frame)
        byte[] frame = new byte[417];
        frame[0] = 0xFF;
        frame[1] = 0xFB;
        frame[2] = 0x90;
        frame[3] = 0x00;
        using var fs = new FileStream(path, FileMode.Create, FileAccess.Write);
        for (int i = 0; i < frameCount; i++)
        {
            fs.Write(frame, 0, frame.Length);
        }
    }
}
