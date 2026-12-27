using System.IO;
using System.Runtime.InteropServices;

namespace TubeAudioStudio;

/// <summary>
/// Zero-dependency Windows Media Foundation audio decoder (IMFSourceReader).
/// Decodes MP3 (CBR/VBR), M4A/AAC, WMA, FLAC, and any WAV bit-depth (8/16/24/32-bit/float)
/// directly to mono float[] at the requested sample rate, capped safely at maxDurationSeconds.
/// </summary>
internal static class MediaFoundationAudioDecoder
{
    private const uint MfVersion = 0x00020070;
    private const uint MfStartupNoSocket = 1;
    private const uint MfSourceReaderFirstAudioStream = 0xFFFFFFFD;
    private const uint MfSourceReaderMediaSource = 0xFFFFFFFF;
    private const uint MfSourceReaderFlagEndOfStream = 0x00000002;
    private const ushort VtUi8 = 21;

    private static readonly Guid MfMtMajorType = new("48eba18e-f8c9-4687-bf11-0a74c9f96a8f");
    private static readonly Guid MfMtSubtype = new("f7e34c9a-42e8-4714-b74b-cb29d72c35e5");
    private static readonly Guid MfMediaTypeAudio = new("73647561-0000-0010-8000-00aa00389b71");
    private static readonly Guid MfAudioFormatFloat = new("00000003-0000-0010-8000-00aa00389b71");
    private static readonly Guid MfMtAudioNumChannels = new("37e48bf5-645e-4c5b-89de-ada9e29b696a");
    private static readonly Guid MfMtAudioSamplesPerSecond = new("5faeeae7-0290-4c31-9e8a-c534f68d9dba");
    private static readonly Guid MfPdDuration = new("6c990d33-bb8e-477a-8598-0d5d96fcd88a");

    private static readonly object InitLock = new();
    private static bool mfInitialized;

    private static void EnsureStarted()
    {
        if (mfInitialized) return;
        lock (InitLock)
        {
            if (mfInitialized) return;
            int hr = MFStartup(MfVersion, MfStartupNoSocket);
            if (hr < 0)
            {
                Marshal.ThrowExceptionForHR(hr);
            }

            mfInitialized = true;
        }
    }

    public static double? TryGetDurationSeconds(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return null;
        EnsureStarted();

        IMFSourceReader? reader = null;
        try
        {
            int hr = MFCreateSourceReaderFromURL(path, IntPtr.Zero, out reader);
            if (hr < 0 || reader == null) return null;

            Guid durKey = MfPdDuration;
            hr = reader.GetPresentationAttribute(MfSourceReaderMediaSource, ref durKey, out PropVariant pv);
            if (hr >= 0)
            {
                try
                {
                    if (pv.vt == VtUi8 && pv.ulongVal > 0)
                    {
                        return pv.ulongVal / 10_000_000.0;
                    }
                }
                finally
                {
                    PropVariantClear(ref pv);
                }
            }
        }
        catch
        {
            return null;
        }
        finally
        {
            if (reader != null) Marshal.ReleaseComObject(reader);
        }

        return null;
    }

    public static (float[] MonoSamples, int SourceSampleRate) DecodeToMonoFloat(
        string path,
        int targetSampleRate,
        int maxTargetFrames,
        CancellationToken ct = default)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("Audio file not found.", path);
        }

        EnsureStarted();

        IMFSourceReader? reader = null;
        IMFMediaType? partialType = null;
        IMFMediaType? currentType = null;

        try
        {
            int hr = MFCreateSourceReaderFromURL(path, IntPtr.Zero, out reader);
            if (hr < 0 || reader == null)
            {
                throw new InvalidDataException($"Windows Media Foundation could not open '{Path.GetFileName(path)}' (HRESULT 0x{hr:X8}).");
            }

            // Select only the primary audio stream
            reader.SetStreamSelection(0xFFFFFFFE, false); // MF_SOURCE_READER_ALL_STREAMS
            hr = reader.SetStreamSelection(MfSourceReaderFirstAudioStream, true);
            if (hr < 0)
            {
                throw new InvalidDataException($"No audio stream found in '{Path.GetFileName(path)}'.");
            }

            // Request decoded 32-bit IEEE float PCM (preserves native sample rate & channel count for widest codec support)
            hr = MFCreateMediaType(out partialType);
            Marshal.ThrowExceptionForHR(hr);
            Guid gMajor = MfMtMajorType, gAudio = MfMediaTypeAudio;
            Guid gSub = MfMtSubtype, gFloat = MfAudioFormatFloat;
            Marshal.ThrowExceptionForHR(partialType.SetGUID(ref gMajor, ref gAudio));
            Marshal.ThrowExceptionForHR(partialType.SetGUID(ref gSub, ref gFloat));

            hr = reader.SetCurrentMediaType(MfSourceReaderFirstAudioStream, IntPtr.Zero, partialType);
            if (hr < 0)
            {
                throw new InvalidDataException($"Failed to configure float PCM decoder for '{Path.GetFileName(path)}' (HRESULT 0x{hr:X8}).");
            }

            hr = reader.GetCurrentMediaType(MfSourceReaderFirstAudioStream, out currentType);
            Marshal.ThrowExceptionForHR(hr);

            Guid gCh = MfMtAudioNumChannels, gSr = MfMtAudioSamplesPerSecond;
            Marshal.ThrowExceptionForHR(currentType.GetUINT32(ref gCh, out uint channels));
            Marshal.ThrowExceptionForHR(currentType.GetUINT32(ref gSr, out uint srcSampleRate));
            int chCount = Math.Max(1, (int)channels);
            int srcSr = Math.Max(8000, (int)srcSampleRate);

            long rawMaxSrc = (long)Math.Ceiling((double)maxTargetFrames * srcSr / targetSampleRate) + 32;
            int maxSrcFrames = (int)Math.Clamp(rawMaxSrc, 32, int.MaxValue / 2);
            var monoList = new List<float>(Math.Min(maxSrcFrames, srcSr * 30));

            while (monoList.Count < maxSrcFrames)
            {
                ct.ThrowIfCancellationRequested();
                hr = reader.ReadSample(
                    MfSourceReaderFirstAudioStream,
                    0,
                    out _,
                    out uint flags,
                    out _,
                    out IMFSample? sample);
                if (hr < 0) break;

                if (sample != null)
                {
                    IMFMediaBuffer? buffer = null;
                    try
                    {
                        hr = sample.ConvertToContiguousBuffer(out buffer);
                        if (hr >= 0 && buffer != null)
                        {
                            hr = buffer.Lock(out IntPtr ptr, out _, out uint curLen);
                            if (hr >= 0 && curLen >= 4)
                            {
                                try
                                {
                                    int floatCount = (int)(curLen / 4);
                                    int frameCount = floatCount / chCount;
                                    unsafe
                                    {
                                        float* p = (float*)ptr;
                                        for (int f = 0; f < frameCount && monoList.Count < maxSrcFrames; f++)
                                        {
                                            float sum = 0f;
                                            int baseIdx = f * chCount;
                                            for (int c = 0; c < chCount; c++)
                                            {
                                                sum += p[baseIdx + c];
                                            }

                                            monoList.Add(sum / chCount);
                                        }
                                    }
                                }
                                finally
                                {
                                    buffer.Unlock();
                                }
                            }
                        }
                    }
                    finally
                    {
                        if (buffer != null) Marshal.ReleaseComObject(buffer);
                        Marshal.ReleaseComObject(sample);
                    }
                }

                if ((flags & MfSourceReaderFlagEndOfStream) != 0)
                {
                    break;
                }
            }

            if (monoList.Count == 0)
            {
                throw new InvalidDataException($"Decoded 0 audio samples from '{Path.GetFileName(path)}'.");
            }

            // Resample cleanly to targetSampleRate
            int outFrames = Math.Min(maxTargetFrames, (int)Math.Round((double)monoList.Count * targetSampleRate / srcSr));
            outFrames = Math.Max(1, outFrames);
            var dst = new float[outFrames];

            if (srcSr == targetSampleRate)
            {
                monoList.CopyTo(0, dst, 0, Math.Min(monoList.Count, outFrames));
            }
            else if (srcSr > targetSampleRate)
            {
                // Anti-aliased windowed-sinc downsampling (prevents HF foldback on 48/96 kHz -> 22.05/44.1 kHz)
                double ratio = (double)srcSr / targetSampleRate;
                double cutoff = 0.45 / ratio;
                const int halfWidth = 8;
                int srcCount = monoList.Count;
                for (int i = 0; i < outFrames; i++)
                {
                    double center = i * ratio;
                    int ic = (int)Math.Floor(center);
                    int lo = Math.Max(0, ic - halfWidth + 1);
                    int hi = Math.Min(srcCount - 1, ic + halfWidth);
                    double acc = 0.0, wSum = 0.0;
                    for (int k = lo; k <= hi; k++)
                    {
                        double d = k - center;
                        double ad = Math.Abs(d);
                        double sinc = ad < 1e-9 ? 2.0 * cutoff : Math.Sin(2.0 * Math.PI * cutoff * d) / (Math.PI * d);
                        double u = (d + halfWidth) / (2.0 * halfWidth);
                        double win = 0.42 - (0.5 * Math.Cos(2.0 * Math.PI * u)) + (0.08 * Math.Cos(4.0 * Math.PI * u));
                        double w = sinc * win;
                        acc += monoList[k] * w;
                        wSum += w;
                    }

                    dst[i] = wSum > 1e-12 ? (float)(acc / wSum) : 0f;
                }
            }
            else
            {
                double ratio = (double)srcSr / targetSampleRate;
                for (int i = 0; i < outFrames; i++)
                {
                    double pos = i * ratio;
                    int idx = (int)pos;
                    if (idx >= monoList.Count - 1)
                    {
                        dst[i] = monoList[^1];
                    }
                    else
                    {
                        double frac = pos - idx;
                        dst[i] = (float)(monoList[idx] + (frac * (monoList[idx + 1] - monoList[idx])));
                    }
                }
            }

            // Normalize dry reference cleanly to ~0.72 peak so Dry & Tube compare fairly
            float peak = 0f;
            for (int i = 0; i < dst.Length; i++) peak = Math.Max(peak, Math.Abs(dst[i]));
            if (peak > 1e-4f)
            {
                float scale = 0.72f / peak;
                for (int i = 0; i < dst.Length; i++) dst[i] *= scale;
            }

            return (dst, srcSr);
        }
        finally
        {
            if (currentType != null) Marshal.ReleaseComObject(currentType);
            if (partialType != null) Marshal.ReleaseComObject(partialType);
            if (reader != null) Marshal.ReleaseComObject(reader);
        }
    }

    [DllImport("mfplat.dll", ExactSpelling = true)]
    private static extern int MFStartup(uint version, uint dwFlags);

    [DllImport("mfplat.dll", ExactSpelling = true)]
    private static extern int MFCreateMediaType(out IMFMediaType ppMFType);

    [DllImport("mfreadwrite.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
    private static extern int MFCreateSourceReaderFromURL(string pwszURL, IntPtr pAttributes, out IMFSourceReader ppSourceReader);

    [DllImport("ole32.dll", ExactSpelling = true)]
    private static extern int PropVariantClear(ref PropVariant pvar);

    [StructLayout(LayoutKind.Explicit, Size = 24)]
    private struct PropVariant
    {
        [FieldOffset(0)] public ushort vt;
        [FieldOffset(8)] public ulong ulongVal;
    }

    [ComImport]
    [Guid("70ae66f2-c809-4e4f-8915-bdcb406b7993")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMFSourceReader
    {
        [PreserveSig] int GetStreamSelection(uint dwStreamIndex, [MarshalAs(UnmanagedType.Bool)] out bool pfSelected);
        [PreserveSig] int SetStreamSelection(uint dwStreamIndex, [MarshalAs(UnmanagedType.Bool)] bool fSelected);
        [PreserveSig] int GetNativeMediaType(uint dwStreamIndex, uint dwMediaTypeIndex, out IMFMediaType ppMediaType);
        [PreserveSig] int GetCurrentMediaType(uint dwStreamIndex, out IMFMediaType ppMediaType);
        [PreserveSig] int SetCurrentMediaType(uint dwStreamIndex, IntPtr pdwReserved, IMFMediaType pMediaType);
        [PreserveSig] int SetCurrentPosition(ref Guid guidTimeFormat, ref PropVariant varPosition);
        [PreserveSig] int ReadSample(uint dwStreamIndex, uint dwControlFlags, out uint pdwActualStreamIndex, out uint pdwStreamFlags, out long pllTimestamp, out IMFSample? ppSample);
        [PreserveSig] int Flush(uint dwStreamIndex);
        [PreserveSig] int GetServiceForStream(uint dwStreamIndex, ref Guid guidService, ref Guid riid, out IntPtr ppvObject);
        [PreserveSig] int GetPresentationAttribute(uint dwStreamIndex, ref Guid guidAttribute, out PropVariant pvarAttribute);
    }

    [ComImport]
    [Guid("44ae0fa8-ea31-4109-8d2e-4cae4997c555")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMFMediaType
    {
        // IMFAttributes vtable slots 3..32 (must be declared in exact COM order)
        [PreserveSig] int GetItem(ref Guid guidKey, IntPtr pValue);
        [PreserveSig] int GetItemType(ref Guid guidKey, out int pType);
        [PreserveSig] int CompareItem(ref Guid guidKey, IntPtr value, [MarshalAs(UnmanagedType.Bool)] out bool pbResult);
        [PreserveSig] int Compare(IntPtr pTheirs, int matchType, [MarshalAs(UnmanagedType.Bool)] out bool pbResult);
        [PreserveSig] int GetUINT32(ref Guid guidKey, out uint punValue);
        [PreserveSig] int GetUINT64(ref Guid guidKey, out ulong punValue);
        [PreserveSig] int GetDouble(ref Guid guidKey, out double pfValue);
        [PreserveSig] int GetGUID(ref Guid guidKey, out Guid pguidValue);
        [PreserveSig] int GetStringLength(ref Guid guidKey, out uint pcchLength);
        [PreserveSig] int GetString(ref Guid guidKey, IntPtr pwszValue, uint cchBufSize, out uint pcchLength);
        [PreserveSig] int GetAllocatedString(ref Guid guidKey, out IntPtr ppwszValue, out uint pcchLength);
        [PreserveSig] int GetBlobSize(ref Guid guidKey, out uint pcbBlobSize);
        [PreserveSig] int GetBlob(ref Guid guidKey, IntPtr pBuf, uint cbBufSize, out uint pcbBlobSize);
        [PreserveSig] int GetAllocatedBlob(ref Guid guidKey, out IntPtr ppBuf, out uint pcbSize);
        [PreserveSig] int GetUnknown(ref Guid guidKey, ref Guid riid, out IntPtr ppv);
        [PreserveSig] int SetItem(ref Guid guidKey, IntPtr value);
        [PreserveSig] int DeleteItem(ref Guid guidKey);
        [PreserveSig] int DeleteAllItems();
        [PreserveSig] int SetUINT32(ref Guid guidKey, uint unValue);
        [PreserveSig] int SetUINT64(ref Guid guidKey, ulong unValue);
        [PreserveSig] int SetDouble(ref Guid guidKey, double fValue);
        [PreserveSig] int SetGUID(ref Guid guidKey, ref Guid guidValue);
        [PreserveSig] int SetString(ref Guid guidKey, [MarshalAs(UnmanagedType.LPWStr)] string wszValue);
        [PreserveSig] int SetBlob(ref Guid guidKey, IntPtr pBuf, uint cbBufSize);
        [PreserveSig] int SetUnknown(ref Guid guidKey, [MarshalAs(UnmanagedType.IUnknown)] object pUnknown);
        [PreserveSig] int LockStore();
        [PreserveSig] int UnlockStore();
        [PreserveSig] int GetCount(out uint pcItems);
        [PreserveSig] int GetItemByIndex(uint unIndex, out Guid pguidKey, IntPtr pValue);
        [PreserveSig] int CopyAllItems(IntPtr pDest);
        // IMFMediaType vtable slots 33..36
        [PreserveSig] int GetMajorType(out Guid pguidMajorType);
        [PreserveSig] int IsCompressedFormat([MarshalAs(UnmanagedType.Bool)] out bool pfCompressed);
        [PreserveSig] int IsEqual(IMFMediaType pIMediaType, out uint pdwFlags);
        [PreserveSig] int GetRepresentation(Guid guidRepresentation, out IntPtr ppvRepresentation);
        [PreserveSig] int FreeRepresentation(Guid guidRepresentation, IntPtr pvRepresentation);
    }

    [ComImport]
    [Guid("c40a00f2-b93a-4d80-ae8c-5a1c634f58e4")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMFSample
    {
        // IMFAttributes vtable slots 3..32
        [PreserveSig] int GetItem(ref Guid guidKey, IntPtr pValue);
        [PreserveSig] int GetItemType(ref Guid guidKey, out int pType);
        [PreserveSig] int CompareItem(ref Guid guidKey, IntPtr value, [MarshalAs(UnmanagedType.Bool)] out bool pbResult);
        [PreserveSig] int Compare(IntPtr pTheirs, int matchType, [MarshalAs(UnmanagedType.Bool)] out bool pbResult);
        [PreserveSig] int GetUINT32(ref Guid guidKey, out uint punValue);
        [PreserveSig] int GetUINT64(ref Guid guidKey, out ulong punValue);
        [PreserveSig] int GetDouble(ref Guid guidKey, out double pfValue);
        [PreserveSig] int GetGUID(ref Guid guidKey, out Guid pguidValue);
        [PreserveSig] int GetStringLength(ref Guid guidKey, out uint pcchLength);
        [PreserveSig] int GetString(ref Guid guidKey, IntPtr pwszValue, uint cchBufSize, out uint pcchLength);
        [PreserveSig] int GetAllocatedString(ref Guid guidKey, out IntPtr ppwszValue, out uint pcchLength);
        [PreserveSig] int GetBlobSize(ref Guid guidKey, out uint pcbBlobSize);
        [PreserveSig] int GetBlob(ref Guid guidKey, IntPtr pBuf, uint cbBufSize, out uint pcbBlobSize);
        [PreserveSig] int GetAllocatedBlob(ref Guid guidKey, out IntPtr ppBuf, out uint pcbSize);
        [PreserveSig] int GetUnknown(ref Guid guidKey, ref Guid riid, out IntPtr ppv);
        [PreserveSig] int SetItem(ref Guid guidKey, IntPtr value);
        [PreserveSig] int DeleteItem(ref Guid guidKey);
        [PreserveSig] int DeleteAllItems();
        [PreserveSig] int SetUINT32(ref Guid guidKey, uint unValue);
        [PreserveSig] int SetUINT64(ref Guid guidKey, ulong unValue);
        [PreserveSig] int SetDouble(ref Guid guidKey, double fValue);
        [PreserveSig] int SetGUID(ref Guid guidKey, ref Guid guidValue);
        [PreserveSig] int SetString(ref Guid guidKey, [MarshalAs(UnmanagedType.LPWStr)] string wszValue);
        [PreserveSig] int SetBlob(ref Guid guidKey, IntPtr pBuf, uint cbBufSize);
        [PreserveSig] int SetUnknown(ref Guid guidKey, [MarshalAs(UnmanagedType.IUnknown)] object pUnknown);
        [PreserveSig] int LockStore();
        [PreserveSig] int UnlockStore();
        [PreserveSig] int GetCount(out uint pcItems);
        [PreserveSig] int GetItemByIndex(uint unIndex, out Guid pguidKey, IntPtr pValue);
        [PreserveSig] int CopyAllItems(IntPtr pDest);
        // IMFSample vtable slots 33..41
        [PreserveSig] int GetSampleFlags(out uint pdwSampleFlags);
        [PreserveSig] int SetSampleFlags(uint dwSampleFlags);
        [PreserveSig] int GetSampleTime(out long phnsSampleTime);
        [PreserveSig] int SetSampleTime(long hnsSampleTime);
        [PreserveSig] int GetSampleDuration(out long phnsSampleDuration);
        [PreserveSig] int SetSampleDuration(long hnsSampleDuration);
        [PreserveSig] int GetBufferCount(out uint pdwBufferCount);
        [PreserveSig] int GetBufferByIndex(uint dwIndex, out IMFMediaBuffer ppBuffer);
        [PreserveSig] int ConvertToContiguousBuffer(out IMFMediaBuffer ppBuffer);
    }

    [ComImport]
    [Guid("045fa593-8799-42b8-bc8d-8968c6453507")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMFMediaBuffer
    {
        [PreserveSig] int Lock(out IntPtr ppbBuffer, out uint pcbMaxLength, out uint pcbCurrentLength);
        [PreserveSig] int Unlock();
        [PreserveSig] int GetCurrentLength(out uint pcbCurrentLength);
        [PreserveSig] int SetCurrentLength(uint cbCurrentLength);
        [PreserveSig] int GetMaxLength(out uint pcbMaxLength);
    }
}
