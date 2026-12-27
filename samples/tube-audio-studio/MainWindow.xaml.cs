using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using Microsoft.Win32;

namespace TubeAudioStudio;

public partial class MainWindow : Window
{
    private enum MonitorChannel { Dry, Tube, Stereo }

    private readonly string sessionTempDir;
    private readonly MediaPlayer player = new();
    private readonly DispatcherTimer playTimer;
    private readonly DispatcherTimer circuitAnimTimer;
    private readonly DispatcherTimer resizeDebounceTimer;
    private readonly DispatcherTimer netlistPreviewTimer;
    private CancellationTokenSource? simCts;
    private int simGeneration;
    private StudioSimulationResult? currentResult;
    private StudioSimulationResult? snapshotAResult;
    private StudioSimulationResult? snapshotBResult;
    private readonly List<StudioPreset> userPresets = new();
    private readonly List<StudioPreset> allPresets = new();
    private string? customWavPath;
    private bool isInitializing = true;

    private MonitorChannel activeChannel = MonitorChannel.Tube;
    private bool isPlaying;
    private bool isPaused;
    private bool isDraggingSeek;
    private bool suppressSeekChange;
    private TimeSpan? pendingSeekAfterOpen;
    private double stoppedSeekSeconds;
    private Line? envelopePlayhead;
    private double circuitAnimPhase;
    private double smoothDryVu;
    private double smoothTubeVu;
    private bool circuitNeedsIdleDraw = true;

    // Bode hover crosshair state
    private double bodePadL, bodePw, bodePadT, bodePh, bodeYMin, bodeYMax;
    private Line? bodeCrossV;
    private Line? bodeCrossH;

    // Live WASAPI real-time engine state
    private readonly WasapiRealtimeEngine liveEngine = new();
    private readonly DispatcherTimer liveUiTimer;
    private readonly DispatcherTimer liveResolveDebounce;
    private readonly float[] liveScopeIn = new float[4096];
    private readonly float[] liveScopeOut = new float[4096];
    private int tunerTickDivider;
    private int liveSolveVersion;
    private long liveSolveCount;
    private bool liveStarting;
    private string? liveDefaultRenderId;
    private double liveInLevel;
    private double liveOutLevel;
    private double liveInHold;
    private double liveOutHold;
    private StudioSettings? snapshotA;
    private StudioSettings? snapshotB;
    private bool activeSnapshotIsB;
    private readonly Random presetRng = new();

    public MainWindow()
    {
        playTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(35) };
        playTimer.Tick += PlayTimer_Tick;
        player.MediaEnded += Player_MediaEnded;
        player.MediaOpened += Player_MediaOpened;
        player.MediaFailed += Player_MediaFailed;

        circuitAnimTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
        circuitAnimTimer.Tick += CircuitAnimTimer_Tick;

        resizeDebounceTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(60) };
        resizeDebounceTimer.Tick += (_, _) =>
        {
            resizeDebounceTimer.Stop();
            RedrawAllPlots();
        };

        netlistPreviewTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(120) };
        netlistPreviewTimer.Tick += (_, _) =>
        {
            netlistPreviewTimer.Stop();
            RefreshLiveNetlistPreview();
        };

        liveUiTimer = new DispatcherTimer(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(33) };
        liveUiTimer.Tick += LiveUiTimer_Tick;
        liveResolveDebounce = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(140) };
        liveResolveDebounce.Tick += async (_, _) =>
        {
            liveResolveDebounce.Stop();
            await RunLiveResolveAsync();
        };

        InitializeComponent();

        sessionTempDir = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            "SpiceSharpTubeAudioStudio-" + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(sessionTempDir);

        PopulateComboBoxes();
        PopulateLiveComboBoxes();
        isInitializing = false;
        ApplyPresetObject(StudioPresets.All[4], triggerRun: false); // Default: British Plexi ECC83 Classic Crunch
        snapshotA = GatherSettings();
        snapshotB = BuildSettingsFromPreset(StudioPresets.All[10]); // Default B: SLO 4-Stage Modern Metal!
        UpdateSnapshotButtons();
        UpdateMonitorButtonStyles();
        ApplyLiveGains();

        circuitAnimTimer.Start();

        Loaded += async (_, _) => await RunSimulationAsync();
        Loaded += async (_, _) => await RefreshLiveDevicesAsync();
    }

    private void PopulateComboBoxes()
    {
        userPresets.Clear();
        userPresets.AddRange(UserPresetStore.Load());
        RebuildPresetList(selectIndex: 4);

        CmbScopeWindow.ItemsSource = new[]
        {
            new ComboItem<double>(0.005, "5 ms"),
            new ComboItem<double>(0.015, "15 ms"),
            new ComboItem<double>(0.025, "25 ms"),
            new ComboItem<double>(0.060, "60 ms"),
        };
        CmbScopeWindow.SelectedIndex = 2; // 25 ms default

        CmbVoice.ItemsSource = new[]
        {
            new ComboItem<TubeVoiceKind>(TubeVoiceKind.Ecc83GuitarCrunch, "[Guitar] ECC83 Crunch + 12BH7A + FMV Stack"),
            new ComboItem<TubeVoiceKind>(TubeVoiceKind.TweedChamp6V6, "[Guitar] 5F1 Tweed Champ SE (ECC83 → 6V6GT)"),
            new ComboItem<TubeVoiceKind>(TubeVoiceKind.VoxAc30El84Chime, "[Guitar] British Class A EL84 Top-Boost Chime"),
            new ComboItem<TubeVoiceKind>(TubeVoiceKind.Blackface6L6Clean, "[Guitar] American Blackface 6L6GC Clean/Blues PP"),
            new ComboItem<TubeVoiceKind>(TubeVoiceKind.HighGainSloMetal, "[Metal] SLO 4-Stage Cascaded ECC83 (39k Cold Clip)"),
            new ComboItem<TubeVoiceKind>(TubeVoiceKind.TweedBassman5F6A, "[Guitar] 5F6-A Tweed Bassman (56k Stack → 6L6GC PP)"),
            new ComboItem<TubeVoiceKind>(TubeVoiceKind.BritishJtm45El34, "[Guitar] JTM45 / Plexi 50W Head (Dual ECC83 → EL34 PP)"),
            new ComboItem<TubeVoiceKind>(TubeVoiceKind.DumbleOverdriveSpecial, "[Boutique] Pre-EQ Fusion Lead (Snubbed OD → 6L6GC SE)"),
            new ComboItem<TubeVoiceKind>(TubeVoiceKind.StarvedPlateTubeFuzz, "[Fuzz] 42V Starved-Plate Dual-ECC83 Velcro Fuzz"),
            new ComboItem<TubeVoiceKind>(TubeVoiceKind.AmpegSvtBassTube, "[Bass] SVT All-Tube Bass Rig (KT88/6550 PP + Mid EQ)"),
            new ComboItem<TubeVoiceKind>(TubeVoiceKind.Ecc83CleanPreamp, "[Studio] ECC83 Clean Preamp (CK Local NFB)"),
            new ComboItem<TubeVoiceKind>(TubeVoiceKind.Ecc82StudioConsole, "[Studio] ECC82 (12AU7) Mastering Console + Baxandall EQ"),
            new ComboItem<TubeVoiceKind>(TubeVoiceKind.PultecTubeProgramEq, "[Studio] Pultec Passive LC Program EQ + 6SN7GT"),
            new ComboItem<TubeVoiceKind>(TubeVoiceKind.Octal6Sn7MicPreamp, "[Studio] 1950s Broadcast Mic Preamp (6SN7GT → 12BH7A)"),
            new ComboItem<TubeVoiceKind>(TubeVoiceKind.Ecc88SrppHeadphone, "[Headphone] ECC88 (6DJ8) SRPP Totem-Pole 300 Ω OTL"),
            new ComboItem<TubeVoiceKind>(TubeVoiceKind.Triode300BSet, "[HiFi] 300B Single-Ended Triode Class A (Warm H2)"),
            new ComboItem<TubeVoiceKind>(TubeVoiceKind.TriodeEl84SingleEndedHifi, "[HiFi] Triode-Strapped EL84 Micro-SET (ECC81 → EL84)"),
            new ComboItem<TubeVoiceKind>(TubeVoiceKind.PentodeEl34PushPull, "[HiFi] EL34 Balanced Push-Pull (H2 Cancelled)"),
            new ComboItem<TubeVoiceKind>(TubeVoiceKind.Kt88UltralinearHifi, "[HiFi] KT88 43% Ultra-Linear PP (6SN7GT → KT88)"),
            new ComboItem<TubeVoiceKind>(TubeVoiceKind.Ecc83RiaaPhono, "[Phono] Dual-ECC83 Passive RIAA Vinyl Preamp"),
        };
        CmbVoice.SelectedIndex = 0;

        CmbInput.ItemsSource = new[]
        {
            new ComboItem<InputSignalKind>(InputSignalKind.RockProgression, "Rock Chord Progression (A5 → G5 → D5 → E5)"),
            new ComboItem<InputSignalKind>(InputSignalKind.BluesRiffGroove, "A-Minor Blues Riff Groove (8-Note + Bass)"),
            new ComboItem<InputSignalKind>(InputSignalKind.MetalPalmMuteRiff, "Metal Palm-Mute Chug & Power Riff (Drop-D)"),
            new ComboItem<InputSignalKind>(InputSignalKind.FunkSlapBass, "Funky Fingered & Slap Bass Groove (E1 41 Hz)"),
            new ComboItem<InputSignalKind>(InputSignalKind.JazzChordMelody, "Warm Jazz Chord Melody (Cmaj7 → Am7 → Dm9 → G13)"),
            new ComboItem<InputSignalKind>(InputSignalKind.HifiAcousticArpeggio, "Warm HiFi Acoustic Arpeggio (Am → F → C → G)"),
            new ComboItem<InputSignalKind>(InputSignalKind.StudioDrumBus, "Punchy Studio Drum Bus (Kick + Snare + Hat)"),
            new ComboItem<InputSignalKind>(InputSignalKind.AnalogSynthPad, "Rich Analog Poly-Synth Pad (Detuned Saw)"),
            new ComboItem<InputSignalKind>(InputSignalKind.DynamicPickSweep, "Dynamic Touch Sweep (Whisper → Full Slam!)"),
            new ComboItem<InputSignalKind>(InputSignalKind.Pure440HzTone, "Sustained 440 Hz Tone (Hear H2 vs. H3!)"),
            new ComboItem<InputSignalKind>(InputSignalKind.CustomWavFile, "Custom Audio (.mp3 / .wav · Up to 5 Min!)"),
        };
        CmbInput.SelectedIndex = 0;

        CmbCabVoicing.ItemsSource = new[]
        {
            new ComboItem<SpeakerCabVoicing>(SpeakerCabVoicing.BypassFlat, "Bypass (Direct / HiFi Flat)"),
            new ComboItem<SpeakerCabVoicing>(SpeakerCabVoicing.Combo1x8Tweed, "1×8\" Vintage Tweed Combo (3.4 kHz)"),
            new ComboItem<SpeakerCabVoicing>(SpeakerCabVoicing.Open2x12British, "2×12\" British Open-Back (2.9 kHz Chime)"),
            new ComboItem<SpeakerCabVoicing>(SpeakerCabVoicing.Closed4x12Rock, "4×12\" Classic Rock Cab (4.5 kHz)"),
            new ComboItem<SpeakerCabVoicing>(SpeakerCabVoicing.Modern4x12Metal, "4×12\" Modern Metal Tight (3.4 kHz Bite)"),
            new ComboItem<SpeakerCabVoicing>(SpeakerCabVoicing.Bass4x10Cab, "4×10\" Deep Bass Rig (2.2 kHz)"),
        };
        CmbCabVoicing.SelectedIndex = 3;

        CmbEngine.ItemsSource = new[]
        {
            new ComboItem<SimulationEngineMode>(SimulationEngineMode.FastSongSpiceProfile, "⚡ Fast Song Mode (SPICE .DC/.AC + FFT · 5 min!)"),
            new ComboItem<SimulationEngineMode>(SimulationEngineMode.FullSpiceTransient, "🔬 Full SPICE .TRAN (Multi-Core Solver)"),
        };
        CmbEngine.SelectedIndex = 0;

        ResetDurationItems(customWavDuration: null);

        CmbSampleRate.ItemsSource = new[]
        {
            new ComboItem<int>(22050, "22.05 kHz (Fast)"),
            new ComboItem<int>(44100, "44.1 kHz (CD HiFi)"),
        };
        CmbSampleRate.SelectedIndex = 1; // 44.1 kHz CD HiFi default!
    }

    private void ResetDurationItems(double? customWavDuration)
    {
        var items = new List<ComboItem<double>>
        {
            new(3.0,   "0:03 (4-Bar Riff)"),
            new(10.0,  "0:10 (Short Clip)"),
            new(30.0,  "0:30 (Verse)"),
            new(60.0,  "1:00 (1 Minute)"),
            new(180.0, "3:00 (3 Minutes)"),
            new(300.0, "5:00 (5 Minutes Max)"),
        };

        int selectIdx = 1; // 10 s default for built-in tracks!
        if (customWavDuration.HasValue && customWavDuration.Value > 0.1)
        {
            double clamped = Math.Min(customWavDuration.Value, TubeAudioEngine.MaxDurationSeconds);
            string tag = customWavDuration.Value > TubeAudioEngine.MaxDurationSeconds
                ? "Full Audio (5:00 cap)"
                : $"Full Audio ({FormatShortTime(clamped)})";
            items.Insert(0, new ComboItem<double>(clamped, tag));
            selectIdx = 0;
        }

        CmbDuration.ItemsSource = items;
        CmbDuration.SelectedIndex = selectIdx;
    }

    private StudioSettings GatherSettings()
    {
        var voice = ((ComboItem<TubeVoiceKind>)CmbVoice.SelectedItem).Value;
        var input = ((ComboItem<InputSignalKind>)CmbInput.SelectedItem).Value;
        var engine = ((ComboItem<SimulationEngineMode>)CmbEngine.SelectedItem).Value;
        var dur = ((ComboItem<double>)CmbDuration.SelectedItem).Value;
        var sr = ((ComboItem<int>)CmbSampleRate.SelectedItem).Value;
        var cab = (CmbCabVoicing.SelectedItem as ComboItem<SpeakerCabVoicing>)?.Value ?? SpeakerCabVoicing.Closed4x12Rock;

        return new StudioSettings(
            Voice: voice,
            InputKind: input,
            EngineMode: engine,
            CustomWavPath: customWavPath,
            DriveMv: SlDrive.Value,
            GainPercent: SlGain.Value,
            BassPercent: SlBass.Value,
            MidPercent: SlMid.Value,
            TreblePercent: SlTreble.Value,
            CabFilterEnabled: cab != SpeakerCabVoicing.BypassFlat,
            CathodeBypassEnabled: ChkCathodeBypass.IsChecked == true,
            DurationSeconds: dur,
            SampleRateHz: sr,
            VariacPercent: SlVariac.Value,
            PresencePercent: SlPresence.Value,
            BrightCapEnabled: ChkBrightCap.IsChecked == true,
            CabVoicing: cab,
            ReverbMixPercent: SlReverb.Value);
    }

    private async Task RunSimulationAsync()
    {
        if (liveEngine.IsRunning)
        {
            StopLiveEngine("Stopped live engine for offline simulation.");
        }

        StopPlayback();
        int myGen = ++simGeneration;
        var prevCts = simCts;
        simCts = new CancellationTokenSource();
        if (prevCts != null)
        {
            try { prevCts.Cancel(); } catch { }
            prevCts.Dispose();
        }

        var ct = simCts.Token;

        var settings = GatherSettings();
        if (settings.InputKind == InputSignalKind.CustomWavFile &&
            (string.IsNullOrWhiteSpace(settings.CustomWavPath) || !File.Exists(settings.CustomWavPath)))
        {
            TxtStatus.Text = "Select or drag-and-drop an .mp3 or .wav file (up to 5:00) first…";
            return;
        }

        if (settings.EngineMode == SimulationEngineMode.FullSpiceTransient && settings.DurationSeconds > 30.0)
        {
            var confirm = MessageBox.Show(
                this,
                $"Full SPICE .TRAN for {FormatShortTime(settings.DurationSeconds)} @ {settings.SampleRateHz / 1000.0:F1} kHz will run millions of cycle-by-cycle Newton-Raphson steps.\n\nContinue anyway? (Use ⚡ Fast Song Mode for instant 5-minute renders.)",
                "Long Full .TRAN Render",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes)
            {
                TxtStatus.Text = "Cancelled long Full .TRAN render.";
                return;
            }
        }

        string durLabel = FormatShortTime(settings.DurationSeconds);
        SetBusy(true, $"Processing {durLabel} through {TubeAudioEngine.GetVoiceDisplayName(settings.Voice)}…");
        SimProgress.Value = 3;

        var progress = new Progress<double>(p =>
        {
            if (myGen != simGeneration) return;
            double pct = Math.Clamp(p * 100.0, 0, 100);
            SimProgress.Value = pct;
            if (pct < 99.5)
            {
                TxtStatus.Text = $"Processing {durLabel} ({TubeAudioEngine.GetVoiceDisplayName(settings.Voice)}) — {pct:F0}%…";
            }
        });

        try
        {
            var result = await Task.Run(() => TubeAudioEngine.RunSimulation(settings, sessionTempDir, progress, ct), ct);
            if (myGen != simGeneration)
            {
                TryDeleteResultFiles(result);
                return;
            }

            var oldResult = currentResult;
            currentResult = result;
            if (!activeSnapshotIsB) snapshotAResult = result;
            else snapshotBResult = result;
            stoppedSeekSeconds = 0;
            ApplyResultToUi(result);
            if (oldResult != null)
            {
                TryDeleteResultFiles(oldResult);
            }
        }
        catch (OperationCanceledException)
        {
            if (myGen == simGeneration)
            {
                TxtStatus.Text = "Simulation cancelled.";
            }
        }
        catch (Exception ex)
        {
            if (myGen == simGeneration)
            {
                TxtStatus.Text = "Error: " + ex.Message;
                MessageBox.Show(this, ex.Message, "SPICE Simulation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        finally
        {
            if (myGen == simGeneration)
            {
                SetBusy(false, currentResult?.StatusHeadline ?? TxtStatus.Text);
            }
        }
    }

    private static void TryDeleteResultFiles(StudioSimulationResult res)
    {
        foreach (string path in new[] { res.DryWavPath, res.TubeWavPath, res.StereoWavPath })
        {
            try
            {
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch
            {
                // Ignore if MediaPlayer still holds a handle briefly
            }
        }
    }

    private void SetBusy(bool busy, string message)
    {
        BtnSimulate.IsEnabled = !busy;
        BtnCancelSim.Visibility = busy ? Visibility.Visible : Visibility.Collapsed;
        SimProgress.Visibility = busy ? Visibility.Visible : Visibility.Collapsed;
        TxtStatus.Text = message;

        bool hasAudio = !busy && currentResult != null;
        BtnPlayPause.IsEnabled = hasAudio;
        BtnStop.IsEnabled = hasAudio;
        BtnModeDry.IsEnabled = hasAudio;
        BtnModeTube.IsEnabled = hasAudio;
        BtnModeStereo.IsEnabled = hasAudio;
        SlSeek.IsEnabled = hasAudio;
        BtnExportWav.IsEnabled = hasAudio;
    }

    private void ApplyResultToUi(StudioSimulationResult res)
    {
        double h2 = res.Harmonics.FirstOrDefault(b => b.Number == 2)?.Percent ?? 0;
        double h3 = res.Harmonics.FirstOrDefault(b => b.Number == 3)?.Percent ?? 0;
        KpiThd.Text = $"{res.ThdPercent:F2}%";
        KpiH2H3.Text = $"H2 {h2:F2}% · H3 {h3:F2}%";

        double sustainDb = 20.0 * Math.Log10(Math.Max(res.TubeRms, 1e-6) / Math.Max(res.DryRms, 1e-6));
        KpiSustain.Text = $"{sustainDb:+0.0;-0.0} dB";
        KpiRmsDetail.Text = $"Dry {res.DryRms:F2} → Tube {res.TubeRms:F2} RMS";

        double pct = res.PlateMaxWatts > 0 ? res.PlateWatts / res.PlateMaxWatts * 100.0 : 0;
        KpiSoa.Text = $"{res.PlateWatts:F2} W ({pct:F0}%)";
        KpiBias.Text = $"{res.TubeLabel}: {res.PlateVolts:F0} V · {res.PlateCurrentMa:F1} mA";
        if (pct > 100.0)
        {
            KpiSoa.Foreground = (Brush)FindResource("AccentDanger");
            FilamentDot.Fill = (Brush)FindResource("AccentDanger");
        }
        else if (pct > 75.0)
        {
            KpiSoa.Foreground = (Brush)FindResource("AccentAmber");
            FilamentDot.Fill = (Brush)FindResource("AccentAmber");
        }
        else
        {
            KpiSoa.Foreground = (Brush)FindResource("AccentSafe");
            FilamentDot.Fill = (Brush)FindResource("AccentAmber");
        }

        KpiElapsed.Text = $"{res.ElapsedMilliseconds / 1000.0:F2} s";
        KpiAudioInfo.Text = $"{FormatShortTime(res.ActualDurationSeconds)} · {res.SampleRateHz / 1000.0:F1} kHz 16-bit";

        TxtNetlist.Text = res.GeneratedNetlist;
        TxtPlayCur.Text = "00:00.0";
        TxtPlayTotal.Text = FormatTime(res.ActualDurationSeconds);
        SetSeekSliderSilently(0);
        TxtPlayMode.Text = $"Ready ({GetChannelLabel(activeChannel)}) — press ▶ Play";

        RedrawAllPlots();
    }

    private string? GetActiveWavPath()
    {
        if (currentResult == null) return null;
        return activeChannel switch
        {
            MonitorChannel.Dry => currentResult.DryWavPath,
            MonitorChannel.Tube => currentResult.TubeWavPath,
            MonitorChannel.Stereo => currentResult.StereoWavPath,
            _ => currentResult.TubeWavPath,
        };
    }

    private static string GetChannelLabel(MonitorChannel ch) => ch switch
    {
        MonitorChannel.Dry => "Dry Clean",
        MonitorChannel.Tube => "Tube Amp",
        MonitorChannel.Stereo => "Stereo A/B (L=Dry, R=Tube)",
        _ => "Tube Amp",
    };

    private void StartOrResumePlayback(TimeSpan? startAt = null)
    {
        string? path = GetActiveWavPath();
        if (path == null || !File.Exists(path)) return;

        if (liveEngine.IsRunning)
        {
            StopLiveEngine("Stopped live engine for offline playback.");
        }

        if (isPaused && startAt == null)
        {
            player.Volume = SlVolume.Value / 100.0;
            player.Play();
            isPlaying = true;
            isPaused = false;
            BtnPlayPause.Content = "⏸ Pause";
            TxtPlayMode.Text = "Playing: " + GetChannelLabel(activeChannel);
            playTimer.Start();
            return;
        }

        TimeSpan effectiveStart = startAt ?? TimeSpan.FromSeconds(Math.Max(0.0, stoppedSeekSeconds));
        pendingSeekAfterOpen = effectiveStart > TimeSpan.Zero ? effectiveStart : null;

        player.Stop();
        player.Close();
        player.Open(new Uri(path, UriKind.Absolute));
        player.Volume = SlVolume.Value / 100.0;
        if (effectiveStart > TimeSpan.Zero)
        {
            player.Position = effectiveStart;
        }

        player.Play();
        isPlaying = true;
        isPaused = false;
        BtnPlayPause.Content = "⏸ Pause";
        TxtPlayMode.Text = "Playing: " + GetChannelLabel(activeChannel);
        playTimer.Start();
    }

    private void Player_MediaOpened(object? sender, EventArgs e)
    {
        if (pendingSeekAfterOpen.HasValue)
        {
            TimeSpan seek = pendingSeekAfterOpen.Value;
            pendingSeekAfterOpen = null;
            if (player.NaturalDuration.HasTimeSpan && seek > player.NaturalDuration.TimeSpan)
            {
                seek = TimeSpan.Zero;
            }

            player.Position = seek;
        }
    }

    private void Player_MediaFailed(object? sender, ExceptionEventArgs e)
    {
        pendingSeekAfterOpen = null;
        StopPlayback();
        string msg = e.ErrorException?.Message ?? "Media playback failed.";
        TxtPlayMode.Text = "Playback error";
        TxtStatus.Text = "Playback error: " + msg;
    }

    private void SwitchMonitorChannel(MonitorChannel newChannel)
    {
        bool changed = activeChannel != newChannel;
        activeChannel = newChannel;
        UpdateMonitorButtonStyles();

        if (currentResult == null) return;

        if (isPlaying)
        {
            if (changed)
            {
                TimeSpan pos = player.Position;
                StartOrResumePlayback(pos);
            }
        }
        else if (isPaused)
        {
            stoppedSeekSeconds = player.Position.TotalSeconds;
            player.Stop();
            player.Close();
            isPaused = false;
            TxtPlayMode.Text = $"Paused ({GetChannelLabel(activeChannel)})";
        }
        else
        {
            TxtPlayMode.Text = $"Ready ({GetChannelLabel(activeChannel)}) — press ▶ Play";
        }
    }

    private void UpdateMonitorButtonStyles()
    {
        var baseStyle = (Style)FindResource("StudioButton");
        var primaryStyle = (Style)FindResource("PrimaryButton");
        var tealStyle = (Style)FindResource("TealButton");

        BtnModeDry.Style = activeChannel == MonitorChannel.Dry ? tealStyle : baseStyle;
        BtnModeTube.Style = activeChannel == MonitorChannel.Tube ? primaryStyle : baseStyle;
        BtnModeStereo.Style = activeChannel == MonitorChannel.Stereo ? tealStyle : baseStyle;
    }

    private void StopPlayback()
    {
        playTimer.Stop();
        pendingSeekAfterOpen = null;
        player.Stop();
        player.Close();
        isPlaying = false;
        isPaused = false;
        stoppedSeekSeconds = 0;
        BtnPlayPause.Content = "▶ Play";
        SetSeekSliderSilently(0);
        TxtPlayCur.Text = "00:00.0";
        UpdateEnvelopePlayhead(0);
    }

    private void Player_MediaEnded(object? sender, EventArgs e)
    {
        if (ChkLoop.IsChecked == true && currentResult != null)
        {
            player.Position = TimeSpan.Zero;
            player.Play();
            SetSeekSliderSilently(0);
            TxtPlayCur.Text = "00:00.0";
            UpdateEnvelopePlayhead(0);
            return;
        }

        playTimer.Stop();
        isPlaying = false;
        isPaused = false;
        BtnPlayPause.Content = "▶ Play";
        SetSeekSliderSilently(100);
        if (currentResult != null)
        {
            TxtPlayCur.Text = FormatTime(currentResult.ActualDurationSeconds);
        }

        TxtPlayMode.Text = "Finished";
    }

    private void PlayTimer_Tick(object? sender, EventArgs e)
    {
        if (currentResult == null) return;
        double total = player.NaturalDuration.HasTimeSpan
            ? Math.Max(0.01, player.NaturalDuration.TimeSpan.TotalSeconds)
            : currentResult.ActualDurationSeconds;
        double cur = Math.Clamp(player.Position.TotalSeconds, 0, total);
        double frac = cur / total;

        TxtPlayCur.Text = FormatTime(cur);
        TxtPlayTotal.Text = FormatTime(total);
        if (!isDraggingSeek)
        {
            SetSeekSliderSilently(frac * 100.0);
        }

        UpdateEnvelopePlayhead(frac);
    }

    private void SetSeekSliderSilently(double value)
    {
        suppressSeekChange = true;
        SlSeek.Value = Math.Clamp(value, 0, 100);
        suppressSeekChange = false;
    }

    private static string FormatTime(double seconds)
    {
        if (seconds < 0 || !double.IsFinite(seconds)) seconds = 0;
        int mins = (int)(seconds / 60.0);
        double rem = seconds - (mins * 60.0);
        return $"{mins:D2}:{rem:00.0}";
    }

    private static string FormatShortTime(double seconds)
    {
        if (seconds < 0 || !double.IsFinite(seconds)) seconds = 0;
        int mins = (int)(seconds / 60.0);
        int secs = (int)Math.Round(seconds - (mins * 60.0));
        if (secs == 60) { mins++; secs = 0; }
        return $"{mins}:{secs:D2}";
    }

    private void RedrawAllPlots()
    {
        DrawCircuit();
        if (currentResult == null) return;
        DrawScope(currentResult);
        DrawBode(currentResult);
        DrawHarmonics(currentResult);
        DrawTransferCurve(currentResult);
        DrawEnvelope(currentResult);
    }

    private void DrawCircuit()
    {
        if (isInitializing || CmbVoice.SelectedItem == null || CvCircuit.ActualWidth < 100) return;
        CircuitVisualizer.Draw(
            CvCircuit,
            GatherSettings(),
            currentResult,
            smoothDryVu,
            smoothTubeVu,
            circuitAnimPhase,
            isPlaying || liveEngine.IsRunning);
        circuitNeedsIdleDraw = false;
    }

    private void CircuitAnimTimer_Tick(object? sender, EventArgs e)
    {
        bool live = liveEngine.IsRunning;
        bool activeAudio = live || isPlaying;

        // Cut idle CPU/GC to 0%: when stopped and VU meters have decayed to baseline, skip redrawing!
        if (!activeAudio && smoothDryVu <= 0.085 && smoothTubeVu <= 0.085)
        {
            if (circuitNeedsIdleDraw && TabCircuit.IsSelected)
            {
                DrawCircuit();
            }

            return;
        }

        double targetDry = 0.08;
        double targetTube = 0.08;

        if (live)
        {
            targetDry = Math.Clamp(liveInLevel * 1.15, 0.05, 1.0);
            targetTube = Math.Clamp(liveOutLevel * 1.15, 0.05, 1.0);
        }
        else if (isPlaying && currentResult != null && currentResult.EnvelopeBins.Length > 0)
        {
            double total = player.NaturalDuration.HasTimeSpan
                ? Math.Max(0.01, player.NaturalDuration.TimeSpan.TotalSeconds)
                : currentResult.ActualDurationSeconds;
            double frac = Math.Clamp(player.Position.TotalSeconds / total, 0.0, 0.9999);
            int idx = (int)(frac * currentResult.EnvelopeBins.Length);
            var bin = currentResult.EnvelopeBins[idx];
            targetDry = Math.Clamp(Math.Max(Math.Abs(bin.DryMax), Math.Abs(bin.DryMin)) * 1.15, 0.05, 1.0);
            targetTube = Math.Clamp(Math.Max(Math.Abs(bin.TubeMax), Math.Abs(bin.TubeMin)) * 1.15, 0.05, 1.0);
        }

        // Fast attack, smooth studio VU meter decay
        smoothDryVu = targetDry > smoothDryVu ? (smoothDryVu * 0.35) + (targetDry * 0.65) : (smoothDryVu * 0.80) + (targetDry * 0.20);
        smoothTubeVu = targetTube > smoothTubeVu ? (smoothTubeVu * 0.35) + (targetTube * 0.65) : (smoothTubeVu * 0.80) + (targetTube * 0.20);
        circuitAnimPhase = (circuitAnimPhase + (activeAudio ? 0.018 + (smoothTubeVu * 0.022) : 0.007)) % 1.0;

        if (TabCircuit.IsSelected)
        {
            DrawCircuit();
        }
    }

    private void DrawScope(StudioSimulationResult res)
    {
        CvScope.Children.Clear();
        double w = CvScope.ActualWidth;
        double h = CvScope.ActualHeight;
        if (w < 60 || h < 50 || res.ActualDurationSeconds <= 0.005) return;

        double padL = 42, padR = 14, padT = 10, padB = 24;
        double pw = w - padL - padR;
        double ph = h - padT - padB;
        if (pw < 20 || ph < 20) return;

        double totalDur = res.ActualDurationSeconds;
        double selectedWin = (CmbScopeWindow.SelectedItem as ComboItem<double>)?.Value ?? 0.025;
        double window = Math.Min(selectedWin, totalDur);
        double maxStart = Math.Max(0.0, totalDur - window);
        double t0 = (SlZoomOffset.Value / 100.0) * maxStart;
        double t1 = t0 + window;
        LblZoomWindow.Text = totalDur >= 10.0 ? FormatTime(t0) : $"{t0 * 1000:F0}–{t1 * 1000:F0} ms";

        // Read ONLY the requested 25 ms slice directly from disk (works instantly on 5-minute WAVs!)
        var (times, dry, tube) = TubeAudioEngine.ReadStereoSliceFromWav(res.StereoWavPath, res.SampleRateHz, t0, window);
        if (times.Length < 2) return;

        double Fx(double t) => padL + ((t - t0) / Math.Max(1e-9, t1 - t0)) * pw;
        double Fy(double v) => padT + ((1.0 - Math.Clamp(v, -1.0, 1.0)) / 2.0) * ph;

        var gridBrush = new SolidColorBrush(Color.FromRgb(36, 48, 62));
        var axisBrush = new SolidColorBrush(Color.FromRgb(74, 96, 118));
        var textBrush = (Brush)FindResource("InkMuted");

        foreach (double vv in new[] { -1.0, -0.5, 0.0, 0.5, 1.0 })
        {
            double y = Fy(vv);
            CvScope.Children.Add(new Line
            {
                X1 = padL, Y1 = y, X2 = padL + pw, Y2 = y,
                Stroke = vv == 0 ? axisBrush : gridBrush,
                StrokeThickness = vv == 0 ? 1.2 : 1,
            });
            AddLabel(CvScope, $"{vv:+0.0;-0.0;0.0}", 2, y - 7, textBrush, 10, rightAlignWidth: padL - 6);
        }

        for (int k = 0; k <= 5; k++)
        {
            double tm = t0 + (k * window / 5.0);
            double x = Fx(tm);
            CvScope.Children.Add(new Line { X1 = x, Y1 = padT, X2 = x, Y2 = padT + ph, Stroke = gridBrush, StrokeThickness = 1 });
            string tickLbl = totalDur >= 10.0 ? $"+{k * window * 1000 / 5.0:F0} ms" : $"{tm * 1000:F1} ms";
            AddLabel(CvScope, tickLbl, x - 20, padT + ph + 4, textBrush, 10);
        }

        int stride = Math.Max(1, times.Length / 900);
        var dryPts = new PointCollection();
        var tubePts = new PointCollection();
        for (int i = 0; i < times.Length; i += stride)
        {
            double x = Fx(times[i]);
            dryPts.Add(new Point(x, Fy(dry[i])));
            tubePts.Add(new Point(x, Fy(tube[i])));
        }

        CvScope.Children.Add(new Polyline
        {
            Points = dryPts,
            Stroke = new SolidColorBrush(Color.FromRgb(126, 160, 186)),
            StrokeThickness = 1.6,
            StrokeDashArray = new DoubleCollection { 4, 3 },
        });
        CvScope.Children.Add(new Polyline
        {
            Points = tubePts,
            Stroke = (Brush)FindResource("AccentAmber"),
            StrokeThickness = 2.2,
            StrokeLineJoin = PenLineJoin.Round,
        });
    }

    private void DrawBode(StudioSimulationResult res)
    {
        CvBode.Children.Clear();
        bodeCrossV = null;
        bodeCrossH = null;
        double w = CvBode.ActualWidth;
        double h = CvBode.ActualHeight;
        if (w < 60 || h < 50 || res.AcFrequencies.Length < 2) return;

        double padL = 46, padR = 14, padT = 10, padB = 24;
        double pw = w - padL - padR;
        double ph = h - padT - padB;
        if (pw < 20 || ph < 20) return;

        // Include alternate snapshot A/B result in range if present for seamless visual overlay!
        var altRes = activeSnapshotIsB ? snapshotAResult : snapshotBResult;
        if (altRes == res) altRes = null;

        double minDb = res.AcGainDb.Min();
        double maxDb = res.AcGainDb.Max();
        if (altRes != null && altRes.AcGainDb.Length > 1)
        {
            minDb = Math.Min(minDb, altRes.AcGainDb.Min());
            maxDb = Math.Max(maxDb, altRes.AcGainDb.Max());
        }

        double span = Math.Max(12.0, maxDb - minDb);
        double yMin = Math.Floor((minDb - (span * 0.12)) / 5.0) * 5.0;
        double yMax = Math.Ceiling((maxDb + (span * 0.12)) / 5.0) * 5.0;
        double lfMin = Math.Log10(20.0);
        double lfMax = Math.Log10(25000.0);

        bodePadL = padL;
        bodePw = pw;
        bodePadT = padT;
        bodePh = ph;
        bodeYMin = yMin;
        bodeYMax = yMax;

        double Fx(double f) => padL + ((Math.Log10(Math.Max(f, 20.0)) - lfMin) / (lfMax - lfMin)) * pw;
        double Fy(double d) => padT + ((yMax - d) / Math.Max(1.0, yMax - yMin)) * ph;

        var gridBrush = new SolidColorBrush(Color.FromRgb(36, 48, 62));
        var textBrush = (Brush)FindResource("InkMuted");

        for (int k = 0; k <= 4; k++)
        {
            double dv = yMin + (k * (yMax - yMin) / 4.0);
            double y = Fy(dv);
            CvBode.Children.Add(new Line { X1 = padL, Y1 = y, X2 = padL + pw, Y2 = y, Stroke = gridBrush, StrokeThickness = 1 });
            AddLabel(CvBode, $"{dv:F0} dB", 2, y - 7, textBrush, 10, rightAlignWidth: padL - 6);
        }

        foreach (var (fv, lbl) in new[] { (20.0, "20"), (100.0, "100"), (500.0, "500"), (1000.0, "1k"), (4000.0, "4k"), (20000.0, "20k") })
        {
            double x = Fx(fv);
            CvBode.Children.Add(new Line { X1 = x, Y1 = padT, X2 = x, Y2 = padT + ph, Stroke = gridBrush, StrokeThickness = 1 });
            AddLabel(CvBode, lbl, x - 12, padT + ph + 4, textBrush, 10);
        }

        // Snapshot A/B dashed comparison overlay
        if (altRes != null && altRes.AcFrequencies.Length > 1)
        {
            var altPts = new PointCollection();
            for (int i = 0; i < altRes.AcFrequencies.Length; i++)
            {
                double f = altRes.AcFrequencies[i];
                if (f >= 20.0 && f <= 25000.0)
                {
                    altPts.Add(new Point(Fx(f), Fy(altRes.AcGainDb[i])));
                }
            }

            CvBode.Children.Add(new Polyline
            {
                Points = altPts,
                Stroke = (Brush)FindResource("AccentAmber"),
                StrokeThickness = 1.6,
                StrokeDashArray = new DoubleCollection { 4, 3 },
                Opacity = 0.7,
            });
        }

        var pts = new PointCollection();
        for (int i = 0; i < res.AcFrequencies.Length; i++)
        {
            double f = res.AcFrequencies[i];
            if (f >= 20.0 && f <= 25000.0)
            {
                pts.Add(new Point(Fx(f), Fy(res.AcGainDb[i])));
            }
        }

        CvBode.Children.Add(new Polyline
        {
            Points = pts,
            Stroke = (Brush)FindResource("AccentTeal"),
            StrokeThickness = 2.4,
            StrokeLineJoin = PenLineJoin.Round,
        });

        var crossBrush = new SolidColorBrush(Color.FromArgb(140, 232, 139, 62));
        bodeCrossV = new Line { X1 = padL, X2 = padL, Y1 = padT, Y2 = padT + ph, Stroke = crossBrush, StrokeThickness = 1, StrokeDashArray = new DoubleCollection { 2, 2 }, Visibility = Visibility.Collapsed };
        bodeCrossH = new Line { X1 = padL, X2 = padL + pw, Y1 = padT, Y2 = padT, Stroke = crossBrush, StrokeThickness = 1, StrokeDashArray = new DoubleCollection { 2, 2 }, Visibility = Visibility.Collapsed };
        CvBode.Children.Add(bodeCrossV);
        CvBode.Children.Add(bodeCrossH);
    }

    private void CvBode_MouseMove(object sender, MouseEventArgs e)
    {
        if (currentResult == null || bodePw < 20 || bodeCrossV == null || bodeCrossH == null) return;
        Point p = e.GetPosition(CvBode);
        if (p.X < bodePadL || p.X > bodePadL + bodePw || p.Y < bodePadT || p.Y > bodePadT + bodePh)
        {
            bodeCrossV.Visibility = Visibility.Collapsed;
            bodeCrossH.Visibility = Visibility.Collapsed;
            return;
        }

        double fracX = (p.X - bodePadL) / bodePw;
        double lfMin = Math.Log10(20.0);
        double lfMax = Math.Log10(25000.0);
        double freq = Math.Pow(10.0, lfMin + (fracX * (lfMax - lfMin)));
        double db = TubeAudioEngine.InterpolateLogFreq(currentResult.AcFrequencies, currentResult.AcGainDb, freq);
        double yCurve = bodePadT + ((bodeYMax - db) / Math.Max(1.0, bodeYMax - bodeYMin) * bodePh);

        bodeCrossV.X1 = bodeCrossV.X2 = p.X;
        bodeCrossH.Y1 = bodeCrossH.Y2 = Math.Clamp(yCurve, bodePadT, bodePadT + bodePh);
        bodeCrossV.Visibility = Visibility.Visible;
        bodeCrossH.Visibility = Visibility.Visible;

        string freqTxt = freq >= 1000.0 ? $"{freq / 1000.0:F2} kHz" : $"{freq:F0} Hz";
        TxtBodeCursor.Text = $"{freqTxt} · {db:+0.0;-0.0} dB";
    }

    private void CvBode_MouseLeave(object sender, MouseEventArgs e)
    {
        if (bodeCrossV != null) bodeCrossV.Visibility = Visibility.Collapsed;
        if (bodeCrossH != null) bodeCrossH.Visibility = Visibility.Collapsed;
        TxtBodeCursor.Text = "Hover to inspect";
    }

    private void DrawTransferCurve(StudioSimulationResult res)
    {
        CvTransfer.Children.Clear();
        double w = CvTransfer.ActualWidth;
        double h = CvTransfer.ActualHeight;
        double[]? y = res.TransferCurveY;
        if (w < 60 || h < 50 || y == null || y.Length < 4) return;

        double padL = 30, padR = 10, padT = 10, padB = 22;
        double pw = w - padL - padR;
        double ph = h - padT - padB;
        if (pw < 20 || ph < 20) return;

        double Fx(double vin) => padL + ((vin + 1.0) * 0.5 * pw);
        double Fy(double vout) => padT + ((1.0 - Math.Clamp(vout, -1.0, 1.0)) * 0.5 * ph);

        var gridBrush = new SolidColorBrush(Color.FromRgb(36, 48, 62));
        var axisBrush = new SolidColorBrush(Color.FromRgb(74, 96, 118));
        var textBrush = (Brush)FindResource("InkMuted");

        foreach (double v in new[] { -1.0, 0.0, 1.0 })
        {
            double gy = Fy(v);
            CvTransfer.Children.Add(new Line { X1 = padL, Y1 = gy, X2 = padL + pw, Y2 = gy, Stroke = v == 0 ? axisBrush : gridBrush, StrokeThickness = v == 0 ? 1.2 : 1 });
            double gx = Fx(v);
            CvTransfer.Children.Add(new Line { X1 = gx, Y1 = padT, X2 = gx, Y2 = padT + ph, Stroke = v == 0 ? axisBrush : gridBrush, StrokeThickness = v == 0 ? 1.2 : 1 });
        }

        // Linear unity reference diagonal
        CvTransfer.Children.Add(new Line
        {
            X1 = Fx(-1), Y1 = Fy(-0.88), X2 = Fx(1), Y2 = Fy(0.88),
            Stroke = new SolidColorBrush(Color.FromRgb(90, 114, 136)),
            StrokeThickness = 1.2,
            StrokeDashArray = new DoubleCollection { 4, 3 },
        });

        var pts = new PointCollection();
        int step = Math.Max(1, y.Length / 200);
        for (int i = 0; i < y.Length; i += step)
        {
            double vin = -1.0 + (2.0 * i / (y.Length - 1));
            pts.Add(new Point(Fx(vin), Fy(y[i])));
        }

        CvTransfer.Children.Add(new Polyline
        {
            Points = pts,
            Stroke = (Brush)FindResource("AccentAmber"),
            StrokeThickness = 2.2,
            StrokeLineJoin = PenLineJoin.Round,
        });

        AddLabel(CvTransfer, "-1", padL - 2, padT + ph + 4, textBrush, 9.5);
        AddLabel(CvTransfer, "Vin", padL + (pw / 2) - 10, padT + ph + 4, textBrush, 9.5);
        AddLabel(CvTransfer, "+1", padL + pw - 14, padT + ph + 4, textBrush, 9.5);
        AddLabel(CvTransfer, "+1", 2, padT - 4, textBrush, 9.5, rightAlignWidth: padL - 6);
        AddLabel(CvTransfer, "-1", 2, padT + ph - 10, textBrush, 9.5, rightAlignWidth: padL - 6);
    }

    private void DrawHarmonics(StudioSimulationResult res)
    {
        CvHarmonics.Children.Clear();
        double w = CvHarmonics.ActualWidth;
        double h = CvHarmonics.ActualHeight;
        if (w < 60 || h < 50) return;

        double padL = 38, padR = 12, padT = 16, padB = 24;
        double pw = w - padL - padR;
        double ph = h - padT - padB;
        if (pw < 20 || ph < 20) return;

        double maxPct = Math.Max(5.0, res.Harmonics.Select(b => b.Percent).DefaultIfEmpty(0).Max() * 1.2);
        var gridBrush = new SolidColorBrush(Color.FromRgb(36, 48, 62));
        var textBrush = (Brush)FindResource("InkMuted");

        for (int k = 0; k <= 3; k++)
        {
            double pv = k * maxPct / 3.0;
            double y = padT + ph - ((pv / maxPct) * ph);
            CvHarmonics.Children.Add(new Line { X1 = padL, Y1 = y, X2 = padL + pw, Y2 = y, Stroke = gridBrush, StrokeThickness = 1 });
            AddLabel(CvHarmonics, $"{pv:F0}%", 2, y - 7, textBrush, 10, rightAlignWidth: padL - 6);
        }

        int nBars = 6;
        double slot = pw / nBars;
        double barW = Math.Clamp(slot * 0.52, 14, 34);
        for (int idx = 0; idx < nBars; idx++)
        {
            int hn = idx + 2;
            double val = res.Harmonics.FirstOrDefault(b => b.Number == hn)?.Percent ?? 0.0;
            double bh = Math.Max(2.0, (val / maxPct) * ph);
            double cx = padL + (slot * (idx + 0.5));
            var brush = (Brush)FindResource(hn % 2 == 0 ? "AccentTeal" : "AccentAmber");

            var rect = new Rectangle
            {
                Width = barW,
                Height = bh,
                RadiusX = 3,
                RadiusY = 3,
                Fill = brush,
            };
            Canvas.SetLeft(rect, cx - (barW / 2.0));
            Canvas.SetTop(rect, padT + ph - bh);
            CvHarmonics.Children.Add(rect);

            AddLabel(CvHarmonics, val >= 1.0 ? $"{val:F1}%" : $"{val:F2}%", cx - 18, padT + ph - bh - 15, brush, 9.5);
            AddLabel(CvHarmonics, $"H{hn}", cx - 9, padT + ph + 4, (Brush)FindResource("InkPrimary"), 10.5);
        }
    }

    private void DrawEnvelope(StudioSimulationResult res)
    {
        CvEnvelope.Children.Clear();
        envelopePlayhead = null;
        double w = CvEnvelope.ActualWidth;
        double h = CvEnvelope.ActualHeight;
        if (w < 80 || h < 80 || res.EnvelopeBins.Length < 4) return;

        double padL = 56, padR = 16, padT = 14, padB = 26;
        double pw = w - padL - padR;
        double halfH = (h - padT - padB - 20) / 2.0;
        if (pw < 30 || halfH < 25) return;

        DrawEnvelopeBand(res.EnvelopeBins, isTube: false, padL, padT, pw, halfH, new SolidColorBrush(Color.FromRgb(115, 160, 190)), "DRY");
        DrawEnvelopeBand(res.EnvelopeBins, isTube: true, padL, padT + halfH + 20, pw, halfH, (Brush)FindResource("AccentAmber"), "TUBE");

        double totalSec = res.ActualDurationSeconds;
        var textBrush = (Brush)FindResource("InkMuted");
        for (int k = 0; k <= 6; k++)
        {
            double x = padL + (k * pw / 6.0);
            AddLabel(CvEnvelope, FormatShortTime(k * totalSec / 6.0), x - 14, h - 18, textBrush, 10.5);
        }

        envelopePlayhead = new Line
        {
            X1 = padL, X2 = padL, Y1 = padT, Y2 = h - padB,
            Stroke = (Brush)FindResource("AccentTeal"),
            StrokeThickness = 2.0,
            Opacity = 0.85,
        };
        CvEnvelope.Children.Add(envelopePlayhead);
        UpdateEnvelopePlayhead(SlSeek.Value / 100.0);
    }

    private void DrawEnvelopeBand(EnvelopeBin[] bins, bool isTube, double x0, double y0, double pw, double bh, Brush stroke, string label)
    {
        double midY = y0 + (bh / 2.0);
        CvEnvelope.Children.Add(new Line
        {
            X1 = x0, Y1 = midY, X2 = x0 + pw, Y2 = midY,
            Stroke = new SolidColorBrush(Color.FromRgb(45, 60, 76)),
            StrokeThickness = 1,
        });
        AddLabel(CvEnvelope, label, 8, midY - 8, stroke, 11.5);

        int drawCols = Math.Max(40, (int)(pw / 2.0));
        for (int c = 0; c < drawCols; c++)
        {
            int b0 = (int)((double)c / drawCols * bins.Length);
            int b1 = Math.Min(bins.Length, Math.Max(b0 + 1, (int)((double)(c + 1) / drawCols * bins.Length)));
            float mn = 0, mx = 0;
            for (int i = b0; i < b1; i++)
            {
                float lo = isTube ? bins[i].TubeMin : bins[i].DryMin;
                float hi = isTube ? bins[i].TubeMax : bins[i].DryMax;
                if (lo < mn) mn = lo;
                if (hi > mx) mx = hi;
            }

            double x = x0 + ((double)c / drawCols * pw);
            double yTop = midY - (Math.Clamp(mx, -1, 1) * bh * 0.48);
            double yBot = midY - (Math.Clamp(mn, -1, 1) * bh * 0.48);
            CvEnvelope.Children.Add(new Line
            {
                X1 = x, Y1 = yTop, X2 = x, Y2 = Math.Max(yTop + 1, yBot),
                Stroke = stroke,
                StrokeThickness = 1.6,
            });
        }
    }

    private void UpdateEnvelopePlayhead(double frac)
    {
        if (envelopePlayhead == null) return;
        double w = CvEnvelope.ActualWidth;
        if (w < 80) return;
        double padL = 56, padR = 16;
        double x = padL + (Math.Clamp(frac, 0, 1) * (w - padL - padR));
        envelopePlayhead.X1 = x;
        envelopePlayhead.X2 = x;
    }

    private void CvEnvelope_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (currentResult == null) return;
        double w = CvEnvelope.ActualWidth;
        double padL = 56, padR = 16;
        double pw = Math.Max(1, w - padL - padR);
        double frac = Math.Clamp((e.GetPosition(CvEnvelope).X - padL) / pw, 0.0, 1.0);
        SetSeekSliderSilently(frac * 100.0);
        TxtPlayCur.Text = FormatTime(frac * currentResult.ActualDurationSeconds);
        UpdateEnvelopePlayhead(frac);
        SeekToSlider();
        // Also jump the Scope zoom right to where the user clicked!
        SlZoomOffset.Value = frac * 100.0;
    }

    private static void AddLabel(Canvas canvas, string text, double left, double top, Brush fg, double size, double rightAlignWidth = 0)
    {
        var tb = new TextBlock
        {
            Text = text,
            Foreground = fg,
            FontSize = size,
            FontFamily = new FontFamily("Consolas"),
        };
        if (rightAlignWidth > 0)
        {
            tb.Width = rightAlignWidth;
            tb.TextAlignment = TextAlignment.Right;
        }

        Canvas.SetLeft(tb, left);
        Canvas.SetTop(tb, top);
        canvas.Children.Add(tb);
    }

    private void UpdateControlStateForVoice()
    {
        if (isInitializing || CmbVoice.SelectedItem == null) return;

        var voice = ((ComboItem<TubeVoiceKind>)CmbVoice.SelectedItem).Value;
        bool hasToneStack = voice is TubeVoiceKind.Ecc83GuitarCrunch
            or TubeVoiceKind.HighGainSloMetal
            or TubeVoiceKind.TweedBassman5F6A
            or TubeVoiceKind.BritishJtm45El34
            or TubeVoiceKind.DumbleOverdriveSpecial
            or TubeVoiceKind.StarvedPlateTubeFuzz
            or TubeVoiceKind.AmpegSvtBassTube
            or TubeVoiceKind.VoxAc30El84Chime
            or TubeVoiceKind.Blackface6L6Clean
            or TubeVoiceKind.Ecc82StudioConsole
            or TubeVoiceKind.PultecTubeProgramEq
            or TubeVoiceKind.Octal6Sn7MicPreamp;
        bool hasMidSlider = voice is not (TubeVoiceKind.Ecc82StudioConsole or TubeVoiceKind.Octal6Sn7MicPreamp);
        bool hasBrightCap = voice is not (TubeVoiceKind.Triode300BSet
            or TubeVoiceKind.PentodeEl34PushPull
            or TubeVoiceKind.Kt88UltralinearHifi
            or TubeVoiceKind.Ecc83RiaaPhono);

        PanelToneStack.Visibility = hasToneStack ? Visibility.Visible : Visibility.Collapsed;
        PanelMidSlider.Visibility = hasMidSlider ? Visibility.Visible : Visibility.Collapsed;
        LblToneStackTitle.Text = voice switch
        {
            TubeVoiceKind.HighGainSloMetal => "SLO HIGH-GAIN FMV TONE STACK",
            TubeVoiceKind.TweedBassman5F6A => "5F6-A TWEED MID-FORWARD STACK (56k)",
            TubeVoiceKind.BritishJtm45El34 => "BRITISH JTM45 / PLEXI FMV STACK",
            TubeVoiceKind.DumbleOverdriveSpecial => "PRE-DISTORTION BOUTIQUE EQ (SHAPES OD!)",
            TubeVoiceKind.StarvedPlateTubeFuzz => "BIG-MUFF TILT & MID-SCOOP FUZZ EQ",
            TubeVoiceKind.AmpegSvtBassTube => "SVT DEEP BASS BAXANDALL + MID CONTOUR",
            TubeVoiceKind.VoxAc30El84Chime => "VOX TOP-BOOST TONE STACK (50p CHIME)",
            TubeVoiceKind.Blackface6L6Clean => "FENDER BLACKFACE SCOOP EQ (250p/100n)",
            TubeVoiceKind.Ecc82StudioConsole => "PASSIVE BAXANDALL CONSOLE EQ (±12 dB)",
            TubeVoiceKind.PultecTubeProgramEq => "PULTEC LC EQ (80 Hz · 600 Hz DIP · 8 kHz L)",
            TubeVoiceKind.Octal6Sn7MicPreamp => "1950s BROADCAST BASS / TREBLE CONTOUR",
            _ => "FMV PASSIVE TONE STACK (GUITAR)",
        };
        ChkCathodeBypass.IsEnabled = voice != TubeVoiceKind.PentodeEl34PushPull;
        ChkBrightCap.IsEnabled = hasBrightCap;
        SlGain.IsEnabled = voice != TubeVoiceKind.Ecc83RiaaPhono;

        TxtVoiceHint.Text = voice switch
        {
            TubeVoiceKind.Ecc83GuitarCrunch => "Dual ECC83 British crunch + 12BH7A follower + passive FMV tone stack.",
            TubeVoiceKind.TweedChamp6V6 => "Classic 1950s 5F1 Tweed Champ: ECC83 driving single-ended Class A 6V6GT breakup!",
            TubeVoiceKind.VoxAc30El84Chime => "Sparkly British Class A jangle: ECC83 → 12BH7A CF → 50p Top-Boost EQ → EL84 pentode!",
            TubeVoiceKind.Blackface6L6Clean => "American bell-like clean & blues: ECC83 → Blackface scoop → ECC81 LTP → 6L6GC PP!",
            TubeVoiceKind.HighGainSloMetal => "4-stage cascaded ECC83 modern metal with iconic 39 kΩ asymmetric cold-clipper & tight lows!",
            TubeVoiceKind.TweedBassman5F6A => "Woody, punchy 5F6-A Tweed Bassman: dual ECC83 → 12BH7A CF → 56k Tweed EQ → 6L6GC PP!",
            TubeVoiceKind.BritishJtm45El34 => "Full 50W British head: dual ECC83 preamp pushing matched EL34 push-pull power tubes into roar!",
            TubeVoiceKind.DumbleOverdriveSpecial => "Pre-distortion tone stack + 180 pF Miller snubber on ECC83 OD → 6L6GC SE for vocal fusion sustain!",
            TubeVoiceKind.StarvedPlateTubeFuzz => "Experimental 42 V starved-plate dual ECC83 + 100 kΩ grid blocking — woolly, sputtery tube fuzz!",
            TubeVoiceKind.AmpegSvtBassTube => "All-tube SVT bass monster: ECC83 → deep 100n Baxandall/Mid EQ → ECC82 → matched KT88/6550 PP!",
            TubeVoiceKind.Ecc83CleanPreamp => "Single ECC83 stage. Toggle Cathode Bypass (CK) to hear local NFB live!",
            TubeVoiceKind.Ecc82StudioConsole => "Mastering bus warmer: dual low-µ ECC82 triodes + dead-flat-at-50% Baxandall shelving EQ!",
            TubeVoiceKind.PultecTubeProgramEq => "Passive LC studio program EQ (real 0.22 H 8 kHz air inductor + 600 Hz dip) + 6SN7GT/12BH7A!",
            TubeVoiceKind.Octal6Sn7MicPreamp => "1950s octal broadcast mic preamp: 6SN7GT → Baxandall contour → 15 H parafeed 12BH7A output!",
            TubeVoiceKind.Ecc88SrppHeadphone => "Stacked totem-pole ECC88 (6DJ8) SRPP OTL stage driving 300 Ω audiophile headphones directly!",
            TubeVoiceKind.Triode300BSet => "Zero-feedback 300B Class A directly-heated triode for warm golden H2 audiophile glow!",
            TubeVoiceKind.TriodeEl84SingleEndedHifi => "ECC81 driving a triode-strapped EL84 (G2 tied to plate via 100 Ω) — sweet intimate Class A SET!",
            TubeVoiceKind.PentodeEl34PushPull => "Matched EL34 push-pull pair. Even harmonics (H2, H4) cancel cleanly to near 0.00%!",
            TubeVoiceKind.Kt88UltralinearHifi => "Octal 6SN7GT driver + matched KT88 pair with 43% Ultra-Linear screen-tap local feedback!",
            TubeVoiceKind.Ecc83RiaaPhono => "Dual-ECC83 passive RIAA equalizer (3180/318/75 µs) for full vinyl equalization!",
            _ => string.Empty,
        };
    }

    private void Knob_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (isInitializing) return;
        UpdateKnobLabels();
        circuitNeedsIdleDraw = true;
        if (TabCircuit.IsSelected) DrawCircuit();
        ScheduleNetlistPreview();
        ScheduleLiveResolve();
    }

    private void Slider_ResetDefault(object sender, MouseButtonEventArgs e)
    {
        if (sender is Slider sl && sl.Tag is string s &&
            double.TryParse(s, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double defVal))
        {
            sl.Value = Math.Clamp(defVal, sl.Minimum, sl.Maximum);
        }
    }

    private void ScheduleNetlistPreview()
    {
        netlistPreviewTimer.Stop();
        netlistPreviewTimer.Start();
    }

    private void RefreshLiveNetlistPreview()
    {
        if (isInitializing || CmbVoice.SelectedItem == null) return;
        try
        {
            TxtNetlist.Text = TubeAudioEngine.BuildPreviewNetlist(GatherSettings());
        }
        catch
        {
            // Ignore transient preview errors
        }
    }

    private void UpdateKnobLabels()
    {
        LblDrive.Text = $"{SlDrive.Value:F0} mVpk";
        LblGain.Text = $"{SlGain.Value:F0}%";
        LblBass.Text = $"{SlBass.Value:F0}%";
        LblMid.Text = $"{SlMid.Value:F0}%";
        LblTreble.Text = $"{SlTreble.Value:F0}%";
        LblVariac.Text = $"{SlVariac.Value:F0}% B+";
        LblPresence.Text = $"{SlPresence.Value:F0}%";
        LblReverb.Text = SlReverb.Value <= 0.5 ? "0% Dry" : $"{SlReverb.Value:F0}% Room";
    }

    private void Reverb_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (isInitializing) return;
        UpdateKnobLabels();
        liveEngine.Processor.ReverbMixPercent = (float)SlReverb.Value;
        if (TabCircuit.IsSelected) DrawCircuit();
    }

    private void CmbCabVoicing_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (isInitializing) return;
        circuitNeedsIdleDraw = true;
        if (TabCircuit.IsSelected) DrawCircuit();
        ScheduleNetlistPreview();
        ScheduleLiveResolve();
    }

    private void Switch_Changed(object sender, RoutedEventArgs e)
    {
        if (isInitializing) return;
        circuitNeedsIdleDraw = true;
        if (TabCircuit.IsSelected) DrawCircuit();
        ScheduleNetlistPreview();
        ScheduleLiveResolve();
    }

    private void CmbVoice_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        UpdateControlStateForVoice();
        if (isInitializing) return;
        circuitNeedsIdleDraw = true;
        if (TabCircuit.IsSelected) DrawCircuit();
        ScheduleNetlistPreview();
        ScheduleLiveResolve();
    }

    private void CmbInput_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (isInitializing || CmbInput.SelectedItem == null) return;
        var kind = ((ComboItem<InputSignalKind>)CmbInput.SelectedItem).Value;
        PanelCustomWav.Visibility = kind == InputSignalKind.CustomWavFile ? Visibility.Visible : Visibility.Collapsed;
        if (kind != InputSignalKind.CustomWavFile)
        {
            ResetDurationItems(null);
        }
    }

    private void BtnBrowseWav_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog
        {
            Title = "Select Audio Song (.mp3, .wav, .m4a, .flac, .wma · Up to 5 Minutes)",
            Filter = "Audio Files (*.mp3;*.wav;*.m4a;*.flac;*.wma)|*.mp3;*.wav;*.m4a;*.flac;*.wma|MP3 Audio (*.mp3)|*.mp3|WAV Audio (*.wav)|*.wav|All Files (*.*)|*.*",
        };
        if (dlg.ShowDialog(this) == true)
        {
            SelectCustomAudioFile(dlg.FileName);
        }
    }

    private static readonly HashSet<string> SupportedAudioExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".mp3", ".wav", ".m4a", ".flac", ".wma",
    };

    private void Window_DragOver(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop) &&
            e.Data.GetData(DataFormats.FileDrop) is string[] files &&
            files.Any(f => File.Exists(f) && SupportedAudioExtensions.Contains(System.IO.Path.GetExtension(f))))
        {
            e.Effects = DragDropEffects.Copy;
        }
        else
        {
            e.Effects = DragDropEffects.None;
        }

        e.Handled = true;
    }

    private void Window_Drop(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            string[]? files = e.Data.GetData(DataFormats.FileDrop) as string[];
            string? first = files?.FirstOrDefault(f => File.Exists(f) && SupportedAudioExtensions.Contains(System.IO.Path.GetExtension(f)));
            if (!string.IsNullOrEmpty(first))
            {
                isInitializing = true;
                CmbInput.SelectedItem = CmbInput.Items.Cast<ComboItem<InputSignalKind>>()
                    .First(x => x.Value == InputSignalKind.CustomWavFile);
                PanelCustomWav.Visibility = Visibility.Visible;
                isInitializing = false;
                SelectCustomAudioFile(first);
                TxtStatus.Text = $"Loaded {System.IO.Path.GetFileName(first)} — click ⚡ Simulate & Render Music!";
            }
            else
            {
                TxtStatus.Text = "Drop an audio file (.mp3, .wav, .m4a, .flac, or .wma).";
            }
        }
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (Keyboard.FocusedElement is TextBox) return;

        if (e.Key == Key.Space)
        {
            if (BtnPlayPause.IsEnabled)
            {
                BtnPlayPause_Click(this, new RoutedEventArgs());
                e.Handled = true;
            }
        }
        else if (e.Key == Key.S && Keyboard.Modifiers == ModifierKeys.None)
        {
            if (BtnStop.IsEnabled)
            {
                BtnStop_Click(this, new RoutedEventArgs());
                e.Handled = true;
            }
        }
        else if (e.Key == Key.B && Keyboard.Modifiers == ModifierKeys.None)
        {
            if (liveEngine.IsRunning)
            {
                ChkLiveBypass.IsChecked = !(ChkLiveBypass.IsChecked == true);
                e.Handled = true;
            }
            else if (currentResult != null)
            {
                SwitchMonitorChannel(activeChannel == MonitorChannel.Dry ? MonitorChannel.Tube : MonitorChannel.Dry);
                e.Handled = true;
            }
        }
        else if (e.Key == Key.A && Keyboard.Modifiers == ModifierKeys.None)
        {
            BtnToggleAB_Click(this, new RoutedEventArgs());
            e.Handled = true;
        }
        else if (e.Key == Key.F5 || (e.Key == Key.R && Keyboard.Modifiers == ModifierKeys.Control))
        {
            if (BtnSimulate.IsEnabled)
            {
                _ = RunSimulationAsync();
                e.Handled = true;
            }
        }
    }

    private void SelectCustomAudioFile(string path)
    {
        customWavPath = path;
        double? dur = TubeAudioEngine.TryReadAudioDurationSeconds(customWavPath);
        string name = System.IO.Path.GetFileName(customWavPath);
        TxtWavPath.Text = dur.HasValue ? $"{name} ({FormatShortTime(dur.Value)})" : name;
        TxtWavPath.ToolTip = customWavPath;
        ResetDurationItems(dur);
    }

    private async void BtnSimulate_Click(object sender, RoutedEventArgs e) => await RunSimulationAsync();

    private void BtnCancelSim_Click(object sender, RoutedEventArgs e) => simCts?.Cancel();

    private void BtnPlayPause_Click(object sender, RoutedEventArgs e)
    {
        if (currentResult == null) return;
        if (isPlaying)
        {
            player.Pause();
            playTimer.Stop();
            isPlaying = false;
            isPaused = true;
            BtnPlayPause.Content = "▶ Play";
            TxtPlayMode.Text = "Paused (" + GetChannelLabel(activeChannel) + ")";
        }
        else
        {
            StartOrResumePlayback();
        }
    }

    private void BtnStop_Click(object sender, RoutedEventArgs e)
    {
        StopPlayback();
        TxtPlayMode.Text = "Stopped";
    }

    private void BtnModeDry_Click(object sender, RoutedEventArgs e) => SwitchMonitorChannel(MonitorChannel.Dry);

    private void BtnModeTube_Click(object sender, RoutedEventArgs e) => SwitchMonitorChannel(MonitorChannel.Tube);

    private void BtnModeStereo_Click(object sender, RoutedEventArgs e) => SwitchMonitorChannel(MonitorChannel.Stereo);

    private void SlVolume_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (!isInitializing)
        {
            player.Volume = SlVolume.Value / 100.0;
        }
    }

    private void SlSeek_DragStarted(object sender, System.Windows.Controls.Primitives.DragStartedEventArgs e) => isDraggingSeek = true;

    private void SlSeek_DragCompleted(object sender, System.Windows.Controls.Primitives.DragCompletedEventArgs e)
    {
        isDraggingSeek = false;
        SeekToSlider();
    }

    private void SlSeek_MouseDown(object sender, MouseButtonEventArgs e) => isDraggingSeek = true;

    private void SlSeek_MouseUp(object sender, MouseButtonEventArgs e)
    {
        isDraggingSeek = false;
        SeekToSlider();
    }

    private void SlSeek_LostMouseCapture(object sender, MouseEventArgs e)
    {
        if (isDraggingSeek)
        {
            isDraggingSeek = false;
            SeekToSlider();
        }
    }

    private void SlSeek_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (suppressSeekChange || currentResult == null) return;
        double frac = SlSeek.Value / 100.0;
        TxtPlayCur.Text = FormatTime(frac * currentResult.ActualDurationSeconds);
        UpdateEnvelopePlayhead(frac);
        if (!isDraggingSeek)
        {
            SeekToSlider();
        }
    }

    private void SeekToSlider()
    {
        if (currentResult == null) return;
        double total = player.NaturalDuration.HasTimeSpan
            ? player.NaturalDuration.TimeSpan.TotalSeconds
            : currentResult.ActualDurationSeconds;
        double targetSec = Math.Clamp((SlSeek.Value / 100.0) * total, 0.0, total);
        stoppedSeekSeconds = targetSec;
        var target = TimeSpan.FromSeconds(targetSec);
        if (isPlaying || isPaused)
        {
            player.Position = target;
        }
    }

    private void BtnExportWav_Click(object sender, RoutedEventArgs e)
    {
        if (currentResult == null) return;
        string voiceSlug = currentResult.Settings.Voice.ToString().ToLowerInvariant();
        string defaultName = activeChannel switch
        {
            MonitorChannel.Tube => $"{voiceSlug}-tube-mono.wav",
            MonitorChannel.Dry => $"{voiceSlug}-dry-mono.wav",
            _ => $"{voiceSlug}-stereo-ab.wav",
        };
        var dlg = new SaveFileDialog
        {
            Title = "Export Simulated Tube Audio WAV",
            FileName = defaultName,
            FilterIndex = activeChannel switch
            {
                MonitorChannel.Tube => 2,
                MonitorChannel.Dry => 3,
                _ => 1,
            },
            Filter = "Stereo A/B (L=Dry, R=Tube) (*.wav)|*.wav|Tube Processed Mono (*.wav)|*.wav|Dry Clean Mono (*.wav)|*.wav",
        };
        if (dlg.ShowDialog(this) == true)
        {
            try
            {
                string src = dlg.FilterIndex switch
                {
                    2 => currentResult.TubeWavPath,
                    3 => currentResult.DryWavPath,
                    _ => currentResult.StereoWavPath,
                };
                File.Copy(src, dlg.FileName, overwrite: true);
                TxtStatus.Text = "Exported WAV to " + dlg.FileName;
            }
            catch (Exception ex)
            {
                TxtStatus.Text = "WAV export failed: " + ex.Message;
                MessageBox.Show(this, ex.Message, "Export WAV Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }

    private void BtnCopyNetlist_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrEmpty(TxtNetlist.Text))
        {
            try
            {
                Clipboard.SetText(TxtNetlist.Text);
                TxtStatus.Text = "Copied generated SPICE netlist to clipboard.";
            }
            catch (Exception ex)
            {
                TxtStatus.Text = "Clipboard unavailable: " + ex.Message;
            }
        }
    }

    private void BtnSaveCir_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(TxtNetlist.Text)) return;
        var dlg = new SaveFileDialog
        {
            Title = "Save Generated SPICE Netlist",
            FileName = "tube-studio-patch.cir",
            Filter = "SPICE Netlist (*.cir)|*.cir|All Files (*.*)|*.*",
        };
        if (dlg.ShowDialog(this) == true)
        {
            try
            {
                File.WriteAllText(dlg.FileName, TxtNetlist.Text);
                TxtStatus.Text = "Saved netlist to " + dlg.FileName;
            }
            catch (Exception ex)
            {
                TxtStatus.Text = "Save netlist failed: " + ex.Message;
                MessageBox.Show(this, ex.Message, "Save Netlist Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }

    private void SlZoomOffset_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (currentResult != null) DrawScope(currentResult);
    }

    private void CmbScopeWindow_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!isInitializing && currentResult != null) DrawScope(currentResult);
    }

    private void PlotCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        resizeDebounceTimer.Stop();
        resizeDebounceTimer.Start();
    }

    private void RebuildPresetList(int selectIndex = -1, string? selectName = null)
    {
        allPresets.Clear();
        allPresets.AddRange(StudioPresets.All);
        allPresets.AddRange(userPresets);

        bool prevInit = isInitializing;
        isInitializing = true;
        CmbPreset.ItemsSource = null;
        CmbPreset.ItemsSource = allPresets;
        if (!string.IsNullOrEmpty(selectName))
        {
            int idx = allPresets.FindIndex(p => string.Equals(p.Name, selectName, StringComparison.OrdinalIgnoreCase));
            CmbPreset.SelectedIndex = idx >= 0 ? idx : 0;
        }
        else if (selectIndex >= 0 && selectIndex < allPresets.Count)
        {
            CmbPreset.SelectedIndex = selectIndex;
        }
        else if (allPresets.Count > 0)
        {
            CmbPreset.SelectedIndex = 0;
        }

        isInitializing = prevInit;
        UpdateDeleteUserPresetButton();
    }

    private void UpdateDeleteUserPresetButton()
    {
        BtnDeleteUserPreset.IsEnabled = CmbPreset.SelectedItem is StudioPreset p &&
            string.Equals(p.Category, "User", StringComparison.OrdinalIgnoreCase);
    }

    private void BtnSaveUserPreset_Click(object sender, RoutedEventArgs e)
    {
        var s = GatherSettings();
        string defaultName = $"{TubeAudioEngine.GetVoiceDisplayName(s.Voice).Split(' ')[0]} Custom #{userPresets.Count + 1}";
        string? name = PromptPresetName(defaultName);
        if (string.IsNullOrWhiteSpace(name)) return;

        name = name.Trim();
        var preset = new StudioPreset(
            Category: "User",
            Name: name,
            Description: $"Custom {TubeAudioEngine.GetVoiceDisplayName(s.Voice)} · Variac {s.VariacPercent:F0}% · Gain {s.GainPercent:F0}%",
            Voice: s.Voice,
            InputKind: s.InputKind == InputSignalKind.CustomWavFile ? InputSignalKind.RockProgression : s.InputKind,
            DriveMv: s.DriveMv,
            GainPercent: s.GainPercent,
            BassPercent: s.BassPercent,
            MidPercent: s.MidPercent,
            TreblePercent: s.TreblePercent,
            CathodeBypassEnabled: s.CathodeBypassEnabled,
            CabVoicing: s.EffectiveCabVoicing,
            VariacPercent: s.VariacPercent,
            PresencePercent: s.PresencePercent,
            BrightCapEnabled: s.BrightCapEnabled,
            ReverbMixPercent: s.ReverbMixPercent);

        userPresets.RemoveAll(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
        userPresets.Add(preset);
        try
        {
            UserPresetStore.Save(userPresets);
            RebuildPresetList(selectName: name);
            TxtStatus.Text = $"Saved custom user preset '[User] {name}'!";
        }
        catch (Exception ex)
        {
            TxtStatus.Text = "Could not save preset: " + ex.Message;
        }
    }

    private void BtnDeleteUserPreset_Click(object sender, RoutedEventArgs e)
    {
        if (CmbPreset.SelectedItem is not StudioPreset p ||
            !string.Equals(p.Category, "User", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        userPresets.RemoveAll(u => string.Equals(u.Name, p.Name, StringComparison.OrdinalIgnoreCase));
        try { UserPresetStore.Save(userPresets); } catch { }
        RebuildPresetList(selectIndex: 4);
        TxtStatus.Text = $"Deleted user preset '{p.Name}'.";
    }

    private string? PromptPresetName(string initialName)
    {
        var dlg = new Window
        {
            Title = "Save User Tube Rig Preset",
            Width = 380,
            Height = 148,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ResizeMode = ResizeMode.NoResize,
            Background = (Brush)FindResource("BgPanel"),
            Owner = this,
        };
        var panel = new StackPanel { Margin = new Thickness(14) };
        panel.Children.Add(new TextBlock { Text = "Preset name:", Foreground = (Brush)FindResource("InkPrimary"), Margin = new Thickness(0, 0, 0, 6) });
        var tb = new TextBox
        {
            Text = initialName,
            Height = 28,
            VerticalContentAlignment = VerticalAlignment.Center,
            Background = new SolidColorBrush(Color.FromRgb(20, 27, 35)),
            Foreground = (Brush)FindResource("InkPrimary"),
            BorderBrush = (Brush)FindResource("BorderSubtle"),
            Padding = new Thickness(6, 0, 6, 0),
        };
        tb.SelectAll();
        panel.Children.Add(tb);

        var btns = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0) };
        var ok = new Button { Content = "Save", Width = 78, IsDefault = true, Style = (Style)FindResource("PrimaryButton"), Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Width = 78, IsCancel = true, Style = (Style)FindResource("StudioButton") };
        ok.Click += (_, _) => { dlg.DialogResult = true; dlg.Close(); };
        btns.Children.Add(ok);
        btns.Children.Add(cancel);
        panel.Children.Add(btns);
        dlg.Content = panel;
        dlg.Loaded += (_, _) => tb.Focus();

        return dlg.ShowDialog() == true ? tb.Text : null;
    }

    private async void CmbPreset_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        UpdateDeleteUserPresetButton();
        if (isInitializing || CmbPreset.SelectedItem is not StudioPreset preset) return;
        ApplyPresetObject(preset, triggerRun: !liveEngine.IsRunning);
        if (!liveEngine.IsRunning)
        {
            await RunSimulationAsync();
        }
    }

    private async void BtnPrevPreset_Click(object sender, RoutedEventArgs e)
    {
        int idx = CmbPreset.SelectedIndex;
        CmbPreset.SelectedIndex = idx <= 0 ? allPresets.Count - 1 : idx - 1;
        await Task.CompletedTask;
    }

    private async void BtnNextPreset_Click(object sender, RoutedEventArgs e)
    {
        int idx = CmbPreset.SelectedIndex;
        CmbPreset.SelectedIndex = (idx + 1) % Math.Max(1, allPresets.Count);
        await Task.CompletedTask;
    }

    private void BtnRandomPreset_Click(object sender, RoutedEventArgs e)
    {
        int cur = CmbPreset.SelectedIndex;
        int next = cur;
        for (int tries = 0; tries < 8 && next == cur; tries++)
        {
            next = presetRng.Next(Math.Max(1, allPresets.Count));
        }

        CmbPreset.SelectedIndex = next;
    }

    private void QuickPreset_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string name)
        {
            int idx = allPresets.FindIndex(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
            if (idx >= 0)
            {
                if (CmbPreset.SelectedIndex == idx)
                {
                    ApplyPresetObject(allPresets[idx], triggerRun: false);
                    if (!liveEngine.IsRunning) _ = RunSimulationAsync();
                }
                else
                {
                    CmbPreset.SelectedIndex = idx;
                }
            }
        }
    }

    private void BtnSaveSnapA_Click(object sender, RoutedEventArgs e)
    {
        snapshotA = GatherSettings();
        if (currentResult != null && currentResult.Settings.Voice == snapshotA.Voice) snapshotAResult = currentResult;
        activeSnapshotIsB = false;
        UpdateSnapshotButtons();
        TxtStatus.Text = $"Saved Snapshot A: {TubeAudioEngine.GetVoiceDisplayName(snapshotA.Voice)} (Variac {snapshotA.VariacPercent:F0}%, Gain {snapshotA.GainPercent:F0}%).";
    }

    private void BtnSaveSnapB_Click(object sender, RoutedEventArgs e)
    {
        snapshotB = GatherSettings();
        if (currentResult != null && currentResult.Settings.Voice == snapshotB.Voice) snapshotBResult = currentResult;
        activeSnapshotIsB = true;
        UpdateSnapshotButtons();
        TxtStatus.Text = $"Saved Snapshot B: {TubeAudioEngine.GetVoiceDisplayName(snapshotB.Voice)} (Variac {snapshotB.VariacPercent:F0}%, Gain {snapshotB.GainPercent:F0}%).";
    }

    private async void BtnToggleAB_Click(object sender, RoutedEventArgs e)
    {
        snapshotA ??= GatherSettings();
        snapshotB ??= GatherSettings();
        activeSnapshotIsB = !activeSnapshotIsB;
        var target = activeSnapshotIsB ? snapshotB : snapshotA;
        ApplySettingsToUi(target);
        UpdateSnapshotButtons();
        TxtStatus.Text = $"Switched to Snapshot {(activeSnapshotIsB ? "B" : "A")}: {TubeAudioEngine.GetVoiceDisplayName(target.Voice)}!";
        if (!liveEngine.IsRunning)
        {
            await RunSimulationAsync();
        }
    }

    private void UpdateSnapshotButtons()
    {
        BtnToggleAB.Content = activeSnapshotIsB ? "B ↔ A (B)" : "A ↔ B (A)";
        if (snapshotA != null) BtnSaveA.ToolTip = $"Snapshot A: {TubeAudioEngine.GetVoiceDisplayName(snapshotA.Voice)} · Gain {snapshotA.GainPercent:F0}% · Variac {snapshotA.VariacPercent:F0}%";
        if (snapshotB != null) BtnSaveB.ToolTip = $"Snapshot B: {TubeAudioEngine.GetVoiceDisplayName(snapshotB.Voice)} · Gain {snapshotB.GainPercent:F0}% · Variac {snapshotB.VariacPercent:F0}%";
    }

    private StudioSettings BuildSettingsFromPreset(StudioPreset p) => GatherSettings() with
    {
        Voice = p.Voice,
        InputKind = p.InputKind,
        DriveMv = p.DriveMv,
        GainPercent = p.GainPercent,
        BassPercent = p.BassPercent,
        MidPercent = p.MidPercent,
        TreblePercent = p.TreblePercent,
        CabFilterEnabled = p.CabVoicing != SpeakerCabVoicing.BypassFlat,
        CathodeBypassEnabled = p.CathodeBypassEnabled,
        VariacPercent = p.VariacPercent,
        PresencePercent = p.PresencePercent,
        BrightCapEnabled = p.BrightCapEnabled,
        CabVoicing = p.CabVoicing,
        ReverbMixPercent = p.ReverbMixPercent,
    };

    private void ApplyPresetObject(StudioPreset p, bool triggerRun)
    {
        ApplySettingsToUi(BuildSettingsFromPreset(p), honorInputLock: true);
        TxtStatus.Text = $"Loaded preset '{p.Name}': {p.Description}";
        _ = triggerRun;
    }

    private void ApplySettingsToUi(StudioSettings s, bool honorInputLock = false)
    {
        var prevInput = (CmbInput.SelectedItem as ComboItem<InputSignalKind>)?.Value;
        bool keepInput = honorInputLock && ChkLockInput.IsChecked == true;
        isInitializing = true;
        CmbVoice.SelectedItem = CmbVoice.Items.Cast<ComboItem<TubeVoiceKind>>().First(x => x.Value == s.Voice);
        if (!liveEngine.IsRunning && !keepInput)
        {
            if (s.InputKind == InputSignalKind.CustomWavFile && !string.IsNullOrWhiteSpace(s.CustomWavPath) && File.Exists(s.CustomWavPath))
            {
                CmbInput.SelectedItem = CmbInput.Items.Cast<ComboItem<InputSignalKind>>().First(x => x.Value == InputSignalKind.CustomWavFile);
                PanelCustomWav.Visibility = Visibility.Visible;
                SelectCustomAudioFile(s.CustomWavPath);
            }
            else if (s.InputKind != InputSignalKind.CustomWavFile)
            {
                CmbInput.SelectedItem = CmbInput.Items.Cast<ComboItem<InputSignalKind>>().First(x => x.Value == s.InputKind);
                PanelCustomWav.Visibility = Visibility.Collapsed;
                if (prevInput == InputSignalKind.CustomWavFile)
                {
                    ResetDurationItems(null);
                }
            }
        }

        CmbCabVoicing.SelectedItem = CmbCabVoicing.Items.Cast<ComboItem<SpeakerCabVoicing>>().First(x => x.Value == s.EffectiveCabVoicing);
        SlDrive.Value = Math.Clamp(s.DriveMv, SlDrive.Minimum, SlDrive.Maximum);
        SlGain.Value = Math.Clamp(s.GainPercent, SlGain.Minimum, SlGain.Maximum);
        SlBass.Value = Math.Clamp(s.BassPercent, SlBass.Minimum, SlBass.Maximum);
        SlMid.Value = Math.Clamp(s.MidPercent, SlMid.Minimum, SlMid.Maximum);
        SlTreble.Value = Math.Clamp(s.TreblePercent, SlTreble.Minimum, SlTreble.Maximum);
        SlVariac.Value = Math.Clamp(s.VariacPercent, SlVariac.Minimum, SlVariac.Maximum);
        SlPresence.Value = Math.Clamp(s.PresencePercent, SlPresence.Minimum, SlPresence.Maximum);
        SlReverb.Value = Math.Clamp(s.ReverbMixPercent, SlReverb.Minimum, SlReverb.Maximum);
        ChkCathodeBypass.IsChecked = s.CathodeBypassEnabled;
        ChkBrightCap.IsChecked = s.BrightCapEnabled;
        isInitializing = false;

        UpdateKnobLabels();
        UpdateControlStateForVoice();
        liveEngine.Processor.ReverbMixPercent = (float)SlReverb.Value;
        circuitNeedsIdleDraw = true;
        if (TabCircuit.IsSelected) DrawCircuit();
        ScheduleNetlistPreview();
        ScheduleLiveResolve();
    }

    private void Window_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        circuitAnimTimer.Stop();
        resizeDebounceTimer.Stop();
        netlistPreviewTimer.Stop();
        liveUiTimer.Stop();
        liveResolveDebounce.Stop();
        Interlocked.Increment(ref liveSolveVersion);
        liveEngine.Dispose();
        StopPlayback();
        if (simCts != null)
        {
            try { simCts.Cancel(); } catch { }
            simCts.Dispose();
            simCts = null;
        }

        try
        {
            if (Directory.Exists(sessionTempDir))
            {
                Directory.Delete(sessionTempDir, true);
            }
        }
        catch
        {
            // Ignore locked temp files on exit
        }
    }

    // =====================================================================
    // Live WASAPI Real-Time Engine
    // =====================================================================
    private static readonly LiveInputChoice StudioTrackChoice =
        new(LiveInputKind.StudioTrack, null, "🎵 Studio Track Loop (last dry render)");

    private void PopulateLiveComboBoxes()
    {
        CmbLiveInput.ItemsSource = new[] { StudioTrackChoice };
        CmbLiveInput.SelectedIndex = 0;
        CmbLiveInputChannel.ItemsSource = new[]
        {
            new ComboItem<LiveCaptureChannelMode>(LiveCaptureChannelMode.MonoSum, "Mono Sum (All Ch)"),
            new ComboItem<LiveCaptureChannelMode>(LiveCaptureChannelMode.LeftChannel1, "Left · Ch 1 (Guitar DI)"),
            new ComboItem<LiveCaptureChannelMode>(LiveCaptureChannelMode.RightChannel2, "Right · Ch 2"),
        };
        CmbLiveInputChannel.SelectedIndex = 0;
        CmbLiveOutput.ItemsSource = new[] { new ComboItem<string?>(null, "🔊 Default Output Device") };
        CmbLiveOutput.SelectedIndex = 0;

        CmbLiveEngine.ItemsSource = new[]
        {
            new ComboItem<LiveDspMode>(LiveDspMode.FastKorenFir, "⚡ Fast Koren LUT + Min-Phase FIR"),
            new ComboItem<LiveDspMode>(LiveDspMode.DkMnaFixedTrap, "🚀 DK-MNA .TRAN · FixedTrap"),
            new ComboItem<LiveDspMode>(LiveDspMode.DkMnaFixedGear2, "🚀 DK-MNA .TRAN · Gear / BDF2"),
            new ComboItem<LiveDspMode>(LiveDspMode.DkMnaFixedEuler, "🚀 DK-MNA .TRAN · FixedEuler"),
            new ComboItem<LiveDspMode>(LiveDspMode.SpiceSharpFixedTrap, "🔬 .TRAN · FixedTrap (No DK-MNA)"),
            new ComboItem<LiveDspMode>(LiveDspMode.SpiceSharpFixedEuler, "🔬 .TRAN · FixedEuler (No DK-MNA)"),
            new ComboItem<LiveDspMode>(LiveDspMode.SpiceSharpAdaptiveTrap, "🔬 .TRAN · Adaptive Trap (LTE)"),
            new ComboItem<LiveDspMode>(LiveDspMode.SpiceSharpAdaptiveGear, "🔬 .TRAN · Adaptive Gear (LTE)"),
            new ComboItem<LiveDspMode>(LiveDspMode.SpiceSharpBehavioralTrap, "🧪 .TRAN · Behavioral B-Sources"),
        };
        CmbLiveEngine.SelectedIndex = 0;

        CmbLiveBuffer.ItemsSource = new[]
        {
            new ComboItem<int>(0, "⚡ Lowest"),
            new ComboItem<int>(3, "3 ms"),
            new ComboItem<int>(5, "5 ms"),
            new ComboItem<int>(10, "10 ms"),
            new ComboItem<int>(20, "20 ms"),
            new ComboItem<int>(40, "40 ms (safe)"),
        };
        CmbLiveBuffer.SelectedIndex = 0;

        CmbLiveOversampling.ItemsSource = new[]
        {
            new ComboItem<int>(1, "1× (lowest CPU)"),
            new ComboItem<int>(2, "2×"),
            new ComboItem<int>(4, "4× (anti-alias)"),
            new ComboItem<int>(8, "8× (pristine)"),
        };
        CmbLiveOversampling.SelectedIndex = 2;

        CmbLiveTranRate.ItemsSource = new[]
        {
            new ComboItem<LiveTranRateMode>(LiveTranRateMode.Auto, "⚡ Auto"),
            new ComboItem<LiveTranRateMode>(LiveTranRateMode.QuarterRate, "¼× Eco"),
            new ComboItem<LiveTranRateMode>(LiveTranRateMode.HalfRate, "½× Safe"),
            new ComboItem<LiveTranRateMode>(LiveTranRateMode.Native1x, "1× Native"),
            new ComboItem<LiveTranRateMode>(LiveTranRateMode.Oversampled2x, "2× Hi-Res"),
            new ComboItem<LiveTranRateMode>(LiveTranRateMode.Oversampled4x, "4× Ultra"),
        };
        CmbLiveTranRate.SelectedIndex = 0;

        UpdateLiveRateControls();
        UpdateLiveInputHint();
    }

    private LiveDspMode SelectedLiveDspMode =>
        (CmbLiveEngine.SelectedItem as ComboItem<LiveDspMode>)?.Value ?? LiveDspMode.FastKorenFir;

    private LiveTranRateMode SelectedLiveTranRate =>
        (CmbLiveTranRate.SelectedItem as ComboItem<LiveTranRateMode>)?.Value ?? LiveTranRateMode.Auto;

    private int SelectedLiveOversampling =>
        (CmbLiveOversampling.SelectedItem as ComboItem<int>)?.Value ?? 4;

    private void UpdateLiveRateControls()
    {
        bool isTran = SelectedLiveDspMode != LiveDspMode.FastKorenFir;
        LblLiveRateMode.Text = isTran ? "SPICE .TRAN Rate" : "Oversampling";
        CmbLiveOversampling.Visibility = isTran ? Visibility.Collapsed : Visibility.Visible;
        CmbLiveTranRate.Visibility = isTran ? Visibility.Visible : Visibility.Collapsed;
    }

    private async Task RefreshLiveDevicesAsync()
    {
        try
        {
            var endpoints = await Task.Run(WasapiRealtimeEngine.EnumerateEndpoints);
            var prevIn = CmbLiveInput.SelectedItem as LiveInputChoice;
            string? prevOut = (CmbLiveOutput.SelectedItem as ComboItem<string?>)?.Value;
            liveDefaultRenderId = endpoints.FirstOrDefault(ep => ep.IsRender && ep.IsDefault)?.Id;

            var inputs = new List<LiveInputChoice> { StudioTrackChoice };
            inputs.AddRange(endpoints.Where(ep => !ep.IsRender).Select(ep =>
                new LiveInputChoice(LiveInputKind.CaptureDevice, ep.Id, $"🎤 {ep.Name}{(ep.IsDefault ? " (default)" : string.Empty)}")));
            inputs.AddRange(endpoints.Where(ep => ep.IsRender).Select(ep =>
                new LiveInputChoice(LiveInputKind.Loopback, ep.Id, $"🔁 Loopback: {ep.Name}")));

            var outputs = new List<ComboItem<string?>> { new(null, "🔊 Default Output Device") };
            outputs.AddRange(endpoints.Where(ep => ep.IsRender).Select(ep =>
                new ComboItem<string?>(ep.Id, $"🔊 {ep.Name}{(ep.IsDefault ? " (default)" : string.Empty)}")));

            CmbLiveInput.ItemsSource = inputs;
            CmbLiveInput.SelectedItem = inputs.FirstOrDefault(i => prevIn != null && i.Kind == prevIn.Kind && i.DeviceId == prevIn.DeviceId) ?? inputs[0];
            CmbLiveOutput.ItemsSource = outputs;
            CmbLiveOutput.SelectedItem = outputs.FirstOrDefault(o => o.Value == prevOut) ?? outputs[0];
            UpdateLiveInputHint();
        }
        catch (Exception ex)
        {
            TxtLiveHint.Text = "Could not enumerate WASAPI audio devices: " + ex.Message;
        }
    }

    private void UpdateLiveInputHint()
    {
        if (CmbLiveInput.SelectedItem is not LiveInputChoice choice) return;
        string engineNote = SelectedLiveDspMode switch
        {
            LiveDspMode.FastKorenFir =>
                "⚡ Fast Koren+FIR re-solves SPICE (.OP/.AC/.DC) in the background on knob turns and crossfades in over 20 ms.",
            LiveDspMode.DkMnaFixedTrap =>
                "🚀 DK-MNA FixedTrap reduces linear MNA to tube ports (exact 2nd-order FixedTrapezoidal, 0 damping); knob moves re-project in ~6 µs.",
            LiveDspMode.DkMnaFixedGear2 =>
                "🚀 DK-MNA Gear/BDF2 runs 2nd-order L-stable Schur MNA (damps choke/edge trap ringing while keeping crisp treble); ~6 µs knob updates.",
            LiveDspMode.DkMnaFixedEuler =>
                "🚀 DK-MNA FixedEuler runs 1st-order Backward Euler Schur MNA — A/B against FixedTrap to hear Euler's HF/Q damping live!",
            LiveDspMode.SpiceSharpFixedTrap =>
                "🔬 Pure SpiceSharp FixedTrapezoidal (NO DK-MNA): full sparse MNA LU every Newton step with native C# Koren tubes & 0 ms live pot mutation.",
            LiveDspMode.SpiceSharpFixedEuler =>
                "🔬 Pure SpiceSharp FixedEuler (NO DK-MNA): unmodified SpiceSharp METHOD=EULER sparse MNA solver with 0 ms live pot mutation.",
            LiveDspMode.SpiceSharpAdaptiveTrap =>
                "🔬 Pure SpiceSharp Adaptive Trapezoidal (NO DK-MNA): real LTE variable-timestep METHOD=TRAP with rollbacks & 1-sample lookahead.",
            LiveDspMode.SpiceSharpAdaptiveGear =>
                "🔬 Pure SpiceSharp Adaptive Gear (NO DK-MNA): real LTE 2nd-order BDF METHOD=GEAR variable-timestep solver with 1-sample lookahead.",
            LiveDspMode.SpiceSharpBehavioralTrap =>
                "🧪 Pure SpiceSharp Behavioral B-Sources (NO DK-MNA, NO native C# tubes): runs standard-analog.lib B-source autodiff equations directly!",
            _ => string.Empty,
        };
        TxtLiveHint.Text = choice.Kind switch
        {
            LiveInputKind.CaptureDevice => "Plug a guitar / mic / line source into this input and use HEADPHONES. Set Input Trim so IN peaks near −6 dBFS. " + engineNote,
            LiveInputKind.Loopback => "Re-amps everything Windows plays on this device (Spotify, YouTube, DAW…). Pick a DIFFERENT output device (e.g. headphones) to prevent feedback. " + engineNote,
            _ => "Loops the dry track from the last ⚡ Simulate render through the live engine. " + engineNote,
        };
    }

    private void CvLiveMeters_SizeChanged(object sender, SizeChangedEventArgs e) => DrawLiveMeters(liveInLevel, liveOutLevel);

    private void CmbLiveInput_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!isInitializing) UpdateLiveInputHint();
    }

    private async void CmbLiveEngine_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (isInitializing) return;
        UpdateLiveRateControls();
        UpdateLiveInputHint();
        if (liveEngine.IsRunning)
        {
            await RunLiveResolveAsync();
        }
    }

    private async void CmbLiveTranRate_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (isInitializing || !liveEngine.IsRunning || SelectedLiveDspMode == LiveDspMode.FastKorenFir) return;
        await RunLiveResolveAsync();
    }

    private void CmbLiveOversampling_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (isInitializing || !liveEngine.IsRunning) return;
        liveEngine.Processor.SetOversampling(SelectedLiveOversampling);
        TxtStatus.Text = $"Live oversampling switched to {SelectedLiveOversampling}× (crossfaded).";
    }

    private void LiveGain_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (!isInitializing) ApplyLiveGains();
    }

    private void ChkLiveBypass_Changed(object sender, RoutedEventArgs e)
    {
        if (!isInitializing) ApplyLiveGains();
    }

    private void CmbLiveInputChannel_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (isInitializing || CmbLiveInputChannel.SelectedItem is not ComboItem<LiveCaptureChannelMode> item) return;
        liveEngine.CaptureChannelMode = item.Value;
    }

    private void ApplyLiveGains()
    {
        LblLiveTrim.Text = $"{SlLiveTrim.Value:+0.0;-0.0;0.0} dB";
        LblLiveOut.Text = SlLiveOut.Value <= -59.5 ? "Muted" : $"{SlLiveOut.Value:+0.0;-0.0;0.0} dB";
        LblLiveGate.Text = SlLiveGate.Value <= -79.5 ? "Off" : $"{SlLiveGate.Value:F0} dBFS";
        LblLiveMix.Text = $"{SlLiveMix.Value:F0}% Wet";
        liveEngine.Processor.InputGainDb = (float)SlLiveTrim.Value;
        liveEngine.Processor.OutputGainDb = (float)SlLiveOut.Value;
        liveEngine.Processor.NoiseGateThresholdDb = (float)SlLiveGate.Value;
        liveEngine.Processor.DryWetMixPercent = (float)SlLiveMix.Value;
        liveEngine.Processor.Bypass = ChkLiveBypass.IsChecked == true;
        liveEngine.Processor.ReverbMixPercent = (float)SlReverb.Value;
    }

    private void BtnLiveRecord_Click(object sender, RoutedEventArgs e)
    {
        if (!liveEngine.IsRunning) return;
        if (liveEngine.IsRecording)
        {
            string? saved = liveEngine.StopRecording();
            BtnLiveRecord.Content = "⏺ Rec";
            BtnLiveRecord.Style = (Style)FindResource("StudioButton");
            if (!string.IsNullOrEmpty(saved))
            {
                TxtStatus.Text = "Saved live stereo recording (L=Dry DI, R=Tube Amp) to " + saved;
            }

            return;
        }

        string stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
        var dlg = new SaveFileDialog
        {
            Title = "Record Live Stereo WAV (Left = Dry Input, Right = Tube Output)",
            FileName = $"tube-live-{stamp}.wav",
            Filter = "Stereo 16-bit WAV (L=Dry, R=Tube) (*.wav)|*.wav",
        };
        if (dlg.ShowDialog(this) == true)
        {
            try
            {
                liveEngine.StartRecording(dlg.FileName);
                BtnLiveRecord.Content = "■ 00:00";
                BtnLiveRecord.Style = (Style)FindResource("PrimaryButton");
                TxtStatus.Text = "Recording live stereo session to " + dlg.FileName + "…";
            }
            catch (Exception ex)
            {
                TxtStatus.Text = "Live record failed: " + ex.Message;
            }
        }
    }

    private async void BtnLiveRefresh_Click(object sender, RoutedEventArgs e) => await RefreshLiveDevicesAsync();

    private async void BtnLiveStart_Click(object sender, RoutedEventArgs e)
    {
        if (liveEngine.IsRunning)
        {
            StopLiveEngine("Live engine stopped.");
            return;
        }

        if (liveStarting) return;
        var input = CmbLiveInput.SelectedItem as LiveInputChoice ?? StudioTrackChoice;
        string? outputId = (CmbLiveOutput.SelectedItem as ComboItem<string?>)?.Value;
        int bufferMs = (CmbLiveBuffer.SelectedItem as ComboItem<int>)?.Value ?? 10;

        if (input.Kind == LiveInputKind.Loopback)
        {
            // Refresh default render endpoint synchronously off-UI if unknown so feedback guard cannot be bypassed
            string? resolvedDefault = liveDefaultRenderId;
            if (string.IsNullOrEmpty(outputId) && string.IsNullOrEmpty(resolvedDefault))
            {
                try
                {
                    var eps = await Task.Run(WasapiRealtimeEngine.EnumerateEndpoints);
                    resolvedDefault = eps.FirstOrDefault(ep => ep.IsRender && ep.IsDefault)?.Id;
                    liveDefaultRenderId = resolvedDefault;
                }
                catch { }
            }

            string? effectiveOut = outputId ?? resolvedDefault;
            if (string.IsNullOrEmpty(effectiveOut) || string.Equals(input.DeviceId, effectiveOut, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(this,
                    "Loopback re-amping captures everything played on the selected device.\n\nPick a DIFFERENT explicit output device (for example your headphones), otherwise the processed audio feeds back into itself.",
                    "Feedback Loop Protection", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
        }

        liveStarting = true;
        BtnLiveStart.IsEnabled = false;
        BtnLiveStart.Content = "Starting…";
        try
        {
            float[]? track = null;
            int trackRate = 0;
            if (input.Kind == LiveInputKind.StudioTrack)
            {
                var curSettings = GatherSettings();
                if (curSettings.InputKind == InputSignalKind.CustomWavFile &&
                    !string.IsNullOrWhiteSpace(curSettings.CustomWavPath) &&
                    File.Exists(curSettings.CustomWavPath) &&
                    !string.Equals(currentResult?.Settings.CustomWavPath, curSettings.CustomWavPath, StringComparison.OrdinalIgnoreCase))
                {
                    int targetSr = 48000;
                    int maxFrames = (int)(Math.Clamp(curSettings.DurationSeconds, 1.0, TubeAudioEngine.MaxDurationSeconds) * targetSr);
                    (track, _) = await Task.Run(() => MediaFoundationAudioDecoder.DecodeToMonoFloat(curSettings.CustomWavPath, targetSr, maxFrames));
                    trackRate = targetSr;
                }
                else
                {
                    string? dryPath = currentResult?.DryWavPath;
                    if (dryPath == null || !File.Exists(dryPath))
                    {
                        throw new InvalidOperationException("Render a track first with ⚡ Simulate & Render Music, or pick a microphone / loopback input.");
                    }

                    (track, trackRate) = await Task.Run(() => TubeAudioEngine.ReadWavAsMonoFloat(dryPath));
                }
            }

            StopPlayback();
            liveEngine.Processor.ResetForNewStream(SelectedLiveOversampling);
            ApplyLiveGains();
            await liveEngine.StartAsync(new LiveEngineOptions(input, outputId, bufferMs, track, trackRate));
            CmbLiveInput.IsEnabled = false;
            CmbLiveOutput.IsEnabled = false;
            CmbLiveBuffer.IsEnabled = false;
            BtnLiveRecord.IsEnabled = true;
            liveUiTimer.Start();
            BtnLiveStart.Content = "■ Stop Live";
            TxtStatus.Text = $"Live: {liveEngine.InputLabel} → {liveEngine.OutputLabel} @ {liveEngine.SampleRate / 1000.0:F1} kHz — solving SPICE model…";
            await RunLiveResolveAsync();
        }
        catch (Exception ex)
        {
            liveEngine.Stop();
            liveUiTimer.Stop();
            CmbLiveInput.IsEnabled = true;
            CmbLiveOutput.IsEnabled = true;
            CmbLiveBuffer.IsEnabled = true;
            TxtStatus.Text = "Live engine error: " + ex.Message;
            MessageBox.Show(this, ex.Message, "WASAPI Live Engine", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            liveStarting = false;
            BtnLiveStart.IsEnabled = true;
            if (!liveEngine.IsRunning)
            {
                BtnLiveStart.Content = "▶ Start Live";
                BtnLiveRecord.IsEnabled = false;
            }
        }
    }

    private void StopLiveEngine(string? message)
    {
        Interlocked.Increment(ref liveSolveVersion);
        liveResolveDebounce.Stop();
        liveEngine.Stop();
        liveUiTimer.Stop();
        CmbLiveInput.IsEnabled = true;
        CmbLiveOutput.IsEnabled = true;
        CmbLiveBuffer.IsEnabled = true;
        BtnLiveRecord.IsEnabled = false;
        BtnLiveRecord.Content = "⏺ Rec";
        BtnLiveRecord.Style = (Style)FindResource("StudioButton");
        liveInLevel = liveOutLevel = liveInHold = liveOutHold = 0;
        BtnLiveStart.Content = "▶ Start Live";
        TxtTunerNote.Text = "—";
        TxtTunerDetail.Text = "Play a single note";
        CvLiveTuner.Children.Clear();
        TxtLiveEngine.Text = "Stopped";
        TxtLiveEngineSub.Text = "WASAPI shared mode (idle)";
        TxtLiveCpu.Text = "—";
        TxtLiveCpuSub.Text = "Xruns: 0 under · 0 over";
        TxtLiveLatency.Text = "—";
        TxtLiveLatencySub.Text = "Engine period + buffer";
        TxtLiveModel.Text = "—";
        TxtLiveModelSub.Text = "Re-solves on every knob turn";
        DrawLiveMeters(0, 0);
        CvLiveScope.Children.Clear();
        if (message != null) TxtStatus.Text = message;
    }

    private void ScheduleLiveResolve()
    {
        if (!liveEngine.IsRunning || isInitializing || CmbVoice.SelectedItem == null) return;

        // In any Live Full SPICE .TRAN mode, same-topology knob & switch moves mutate MNA conductances directly (0 ms, no recompile)!
        if (SelectedLiveDspMode != LiveDspMode.FastKorenFir &&
            liveEngine.Processor.ActiveMode == SelectedLiveDspMode &&
            liveEngine.Processor.TryQueueLiveTranSettings(GatherSettings()))
        {
            var tran = liveEngine.Processor.CurrentTranSession;
            if (tran != null)
            {
                double pct = tran.PlateMaxWatts > 0 ? tran.PlateWatts / tran.PlateMaxWatts * 100.0 : 0;
                TxtLiveModelSub.Text = $"{tran.ModeSummary} · MNA pot #{tran.LivePotUpdates + 1} (0 ms) · {tran.PlateVolts:F0} V ({pct:F0}% SOA)";
                TxtStatus.Text = $"Live {tran.ModeSummary}: updated MNA pots/switches directly in running SPICE solver (0 ms, capacitor state preserved).";
            }

            return;
        }

        liveResolveDebounce.Stop();
        liveResolveDebounce.Start();
    }

    private async Task RunLiveResolveAsync()
    {
        if (!liveEngine.IsRunning || isInitializing || CmbVoice.SelectedItem == null) return;
        int version = Interlocked.Increment(ref liveSolveVersion);
        var settings = GatherSettings();
        int sampleRate = liveEngine.SampleRate;
        var dspMode = SelectedLiveDspMode;
        int oversampling = SelectedLiveOversampling;
        var tranRate = SelectedLiveTranRate;
        TxtLiveModelSub.Text = dspMode != LiveDspMode.FastKorenFir
            ? $"Compiling live {RealtimeSpiceTranSession.GetShortTag(dspMode)} .TRAN…"
            : "Re-solving SPICE model…";
        try
        {
            if (dspMode != LiveDspMode.FastKorenFir)
            {
                var session = await Task.Run(() => RealtimeSpiceTranSession.Create(settings, sampleRate, dspMode, tranRate));
                if (version != liveSolveVersion || !liveEngine.IsRunning)
                {
                    session.Dispose();
                    return;
                }

                liveEngine.Processor.SetTranSession(session);
                liveSolveCount++;
                double pct = session.PlateMaxWatts > 0 ? session.PlateWatts / session.PlateMaxWatts * 100.0 : 0;
                TxtLiveModel.Text = $"{session.TubeLabel} ({session.ShortTag})";
                TxtLiveModel.ToolTip = $"{session.VoiceName} — {session.ModeSummary}";
                TxtLiveModelSub.Text = $"{session.ModeSummary} · Init {session.CompileMilliseconds} ms · {session.PlateVolts:F0} V · {session.PlateWatts:F2} W ({pct:F0}% SOA)";
                UpdateLiveKpiBias(session.TubeLabel, session.PlateVolts, session.PlateCurrentMa, session.PlateWatts, session.PlateMaxWatts);
                TxtStatus.Text = $"Live {session.ModeSummary}: {session.VoiceName} active!";
            }
            else
            {
                var profile = await Task.Run(() => TubeAudioEngine.BuildRealtimeProfile(settings, sampleRate));
                if (version != liveSolveVersion || !liveEngine.IsRunning) return;
                liveEngine.Processor.SetProfile(profile, oversampling);
                liveSolveCount++;
                double pct = profile.PlateMaxWatts > 0 ? profile.PlateWatts / profile.PlateMaxWatts * 100.0 : 0;
                TxtLiveModel.Text = profile.TubeLabel;
                TxtLiveModel.ToolTip = profile.VoiceName;
                TxtLiveModelSub.Text = $"Solve {profile.SolveMilliseconds} ms · #{liveSolveCount} · {profile.PlateVolts:F0} V · {profile.PlateWatts:F2} W ({pct:F0}% SOA)";
                UpdateLiveKpiBias(profile.TubeLabel, profile.PlateVolts, profile.PlateCurrentMa, profile.PlateWatts, profile.PlateMaxWatts);
                TxtStatus.Text = $"Live: {profile.VoiceName} re-solved by SpiceSharpParser in {profile.SolveMilliseconds} ms and crossfaded in.";
            }
        }
        catch (Exception ex)
        {
            if (version == liveSolveVersion) TxtLiveModelSub.Text = "SPICE error: " + ex.Message;
        }
    }

    private void LiveUiTimer_Tick(object? sender, EventArgs e)
    {
        if (!liveEngine.IsRunning)
        {
            if (!liveStarting)
            {
                string? fault = liveEngine.FaultMessage;
                StopLiveEngine(fault != null ? "Live engine stopped: " + fault : "Live engine stopped.");
            }

            return;
        }

        var (pin, pout) = liveEngine.Processor.TakePeaks();
        liveInLevel = Math.Max(pin, liveInLevel * 0.86);
        liveOutLevel = Math.Max(pout, liveOutLevel * 0.86);
        liveInHold = Math.Max(pin, liveInHold * 0.985);
        liveOutHold = Math.Max(pout, liveOutHold * 0.985);
        if (TabLive.IsSelected)
        {
            DrawLiveMeters(liveInLevel, liveOutLevel);
            DrawLiveScope();
            if (++tunerTickDivider >= 3)
            {
                tunerTickDivider = 0;
                UpdateLiveTuner();
            }
        }

        if (liveEngine.IsRecording)
        {
            BtnLiveRecord.Content = $"■ {FormatShortTime(liveEngine.RecordedSeconds)}";
        }

        if (SlLiveGate.Value > -79.5)
        {
            LblLiveGate.Text = liveEngine.Processor.IsGateClosed
                ? $"{SlLiveGate.Value:F0} dB (CLOSED)"
                : $"{SlLiveGate.Value:F0} dB (OPEN)";
        }

        int sr = Math.Max(1, liveEngine.SampleRate);
        TxtLiveEngine.Text = $"{sr / 1000.0:F1} kHz · {liveEngine.RenderPeriodFrames * 1000.0 / sr:F2} ms";
        TxtLiveEngineSub.Text = $"{(liveEngine.LowLatencyActive ? "IAudioClient3 low-latency" : "Shared event-driven")} · {liveEngine.RenderBufferFrames} fr · {liveEngine.OutputChannels} ch";
        bool hasInput = liveEngine.CapturePeriodFrames > 0;
        TxtLiveLatency.Text = $"≈{(hasInput ? liveEngine.RoundTripLatencyMs : liveEngine.OutputLatencyMs):F1} ms";
        TxtLiveLatencySub.Text = hasInput
            ? $"in→out · out buffer {liveEngine.OutputLatencyMs:F1} ms"
            : "output buffer (studio track)";
        double cpu = liveEngine.CpuLoadPercent;
        TxtLiveCpu.Text = $"{cpu:F1}%  ({liveEngine.Processor.ActiveRateTag})";
        TxtLiveCpu.Foreground = (Brush)FindResource(cpu > 80 ? "AccentDanger" : cpu > 50 ? "AccentAmber" : "AccentSafe");
        var tranSess = liveEngine.Processor.CurrentTranSession;
        string extra = string.Empty;
        if (tranSess != null)
        {
            if (tranSess.IsAdaptive)
            {
                extra += $" · {tranSess.AverageStepsPerSample:F2}× LTE ({tranSess.AdaptiveRejectedSteps} rej)";
            }

            if (tranSess.FallbackSteps > 0)
            {
                extra += $" · {tranSess.FallbackSteps} recov";
            }

            if (tranSess.NeedsRecovery)
            {
                _ = RunLiveResolveAsync();
            }
        }

        TxtLiveCpuSub.Text = $"peak {liveEngine.PeakCpuLoadPercent:F0}% · Xruns {liveEngine.Underruns} under / {liveEngine.Overruns} over{extra}";
    }

    private void DrawLiveMeters(double inLevel, double outLevel)
    {
        CvLiveMeters.Children.Clear();
        double w = CvLiveMeters.ActualWidth;
        if (w < 160) return;
        const double labelW = 40, valueW = 86, minDb = -60;
        double x0 = labelW, x1 = w - valueW, bw = x1 - x0;
        var textBrush = (Brush)FindResource("InkMuted");
        var trackBrush = new SolidColorBrush(Color.FromRgb(32, 42, 54));

        double Fx(double db) => x0 + (Math.Clamp((db - minDb) / -minDb, 0, 1) * bw);
        static double ToDb(double lin) => lin <= 1e-6 ? -120 : 20.0 * Math.Log10(lin);

        void Bar(double y, string label, double lvl, double hold, Brush accent)
        {
            AddLabel(CvLiveMeters, label, 0, y - 1, accent, 11);
            var track = new Rectangle { Width = bw, Height = 14, RadiusX = 3, RadiusY = 3, Fill = trackBrush };
            Canvas.SetLeft(track, x0);
            Canvas.SetTop(track, y);
            CvLiveMeters.Children.Add(track);

            double db = ToDb(lvl);
            double fill = Fx(db) - x0;
            if (fill > 0.5)
            {
                var bar = new Rectangle
                {
                    Width = fill, Height = 14, RadiusX = 3, RadiusY = 3,
                    Fill = db > -1.0 ? (Brush)FindResource("AccentDanger") : accent,
                };
                Canvas.SetLeft(bar, x0);
                Canvas.SetTop(bar, y);
                CvLiveMeters.Children.Add(bar);
            }

            double hx = Fx(ToDb(hold));
            if (hold > 1e-4)
            {
                CvLiveMeters.Children.Add(new Line { X1 = hx, X2 = hx, Y1 = y, Y2 = y + 14, Stroke = Brushes.White, StrokeThickness = 1.5 });
            }

            AddLabel(CvLiveMeters, db <= -119 ? "  -∞ dBFS" : $"{db,6:F1} dBFS", x1 + 6, y - 1, db > -1.0 ? (Brush)FindResource("AccentDanger") : InkOrMuted(), 11);
        }

        Brush InkOrMuted() => (Brush)FindResource("InkPrimary");

        Bar(2, "IN", inLevel, liveInHold, (Brush)FindResource("AccentTeal"));
        Bar(38, "OUT", outLevel, liveOutHold, (Brush)FindResource("AccentAmber"));

        foreach (double db in new[] { -48.0, -36.0, -24.0, -12.0, -6.0, 0.0 })
        {
            double x = Fx(db);
            CvLiveMeters.Children.Add(new Line { X1 = x, X2 = x, Y1 = 17, Y2 = 21, Stroke = textBrush, StrokeThickness = 1 });
            AddLabel(CvLiveMeters, db == 0 ? "0" : $"{db:F0}", x - 8, 21, textBrush, 9);
        }
    }

    private void DrawLiveScope()
    {
        CvLiveScope.Children.Clear();
        double w = CvLiveScope.ActualWidth;
        double h = CvLiveScope.ActualHeight;
        if (w < 60 || h < 40) return;

        int sr = Math.Max(8000, liveEngine.SampleRate);
        int view = Math.Clamp((int)(sr * 0.021), 128, liveScopeIn.Length / 2);
        double actualMs = view * 1000.0 / sr;
        LblLiveScopeHeader.Text = $"LIVE SCOPE (≈{actualMs:F1} ms · Dashed Slate = Input after trim · Amber = Tube Output)";
        liveEngine.Processor.CopyScope(liveScopeIn, liveScopeOut, view * 2);

        // Rising zero-crossing trigger on the output keeps periodic waveforms steady.
        int start = 0;
        for (int i = 1; i < view; i++)
        {
            if (liveScopeOut[i - 1] < 0f && liveScopeOut[i] >= 0f)
            {
                start = i;
                break;
            }
        }

        double padL = 36, padR = 8, padT = 6, padB = 6;
        double pw = w - padL - padR, ph = h - padT - padB;
        double Fy(double v) => padT + ((1.0 - Math.Clamp(v, -1.0, 1.0)) / 2.0 * ph);
        var grid = new SolidColorBrush(Color.FromRgb(36, 48, 62));
        var textBrush = (Brush)FindResource("InkMuted");
        foreach (double v in new[] { -1.0, -0.5, 0.0, 0.5, 1.0 })
        {
            double y = Fy(v);
            CvLiveScope.Children.Add(new Line { X1 = padL, X2 = padL + pw, Y1 = y, Y2 = y, Stroke = grid, StrokeThickness = v == 0 ? 1.4 : 1 });
            AddLabel(CvLiveScope, $"{v:+0.0;-0.0;0.0}", 0, y - 7, textBrush, 10, rightAlignWidth: padL - 6);
        }

        int stride = Math.Max(1, view / 700);
        var inPts = new PointCollection();
        var outPts = new PointCollection();
        for (int i = 0; i < view; i += stride)
        {
            double x = padL + ((double)i / Math.Max(1, view - 1) * pw);
            inPts.Add(new Point(x, Fy(liveScopeIn[start + i])));
            outPts.Add(new Point(x, Fy(liveScopeOut[start + i])));
        }

        CvLiveScope.Children.Add(new Polyline
        {
            Points = inPts,
            Stroke = new SolidColorBrush(Color.FromRgb(126, 160, 186)),
            StrokeThickness = 1.4,
            StrokeDashArray = new DoubleCollection { 4, 3 },
        });
        CvLiveScope.Children.Add(new Polyline
        {
            Points = outPts,
            Stroke = (Brush)FindResource("AccentAmber"),
            StrokeThickness = 2.0,
            StrokeLineJoin = PenLineJoin.Round,
        });
    }

    private void UpdateLiveKpiBias(string tubeLabel, double vp, double iaMa, double watts, double maxW)
    {
        double pct = maxW > 0 ? watts / maxW * 100.0 : 0;
        KpiSoa.Text = $"{watts:F2} W ({pct:F0}%)";
        KpiBias.Text = $"{tubeLabel}: {vp:F0} V · {iaMa:F1} mA";
        KpiSoa.Foreground = (Brush)FindResource(pct > 100.0 ? "AccentDanger" : pct > 75.0 ? "AccentAmber" : "AccentSafe");
    }

    private void UpdateLiveTuner()
    {
        int sr = Math.Max(8000, liveEngine.SampleRate);
        int count = Math.Min(2048, liveScopeIn.Length);
        liveEngine.Processor.CopyScope(liveScopeIn, liveScopeOut, count);
        var reading = LiveTuner.Detect(liveScopeIn.AsSpan(0, count), sr);

        CvLiveTuner.Children.Clear();
        double w = CvLiveTuner.ActualWidth;
        double h = CvLiveTuner.ActualHeight;
        if (w < 40 || h < 10) return;

        double mid = w / 2.0;
        var track = new Rectangle
        {
            Width = w,
            Height = 6,
            RadiusX = 3,
            RadiusY = 3,
            Fill = new SolidColorBrush(Color.FromRgb(32, 42, 54)),
        };
        Canvas.SetTop(track, (h - 6) / 2.0);
        CvLiveTuner.Children.Add(track);
        CvLiveTuner.Children.Add(new Line { X1 = mid, X2 = mid, Y1 = 2, Y2 = h - 2, Stroke = (Brush)FindResource("AccentSafe"), StrokeThickness = 1.6 });

        if (!reading.HasPitch)
        {
            TxtTunerNote.Text = "—";
            TxtTunerNote.Foreground = (Brush)FindResource("InkMuted");
            TxtTunerDetail.Text = "Play a single note";
            return;
        }

        bool inTune = Math.Abs(reading.CentsOffset) <= 4.0;
        Brush col = (Brush)FindResource(inTune ? "AccentSafe" : "AccentAmber");
        TxtTunerNote.Text = reading.NoteName;
        TxtTunerNote.Foreground = col;
        TxtTunerDetail.Text = $"{reading.FrequencyHz:F1} Hz ({reading.CentsOffset:+0;-0;0}¢)";

        double frac = Math.Clamp(reading.CentsOffset / 50.0, -1.0, 1.0);
        double nx = mid + (frac * (w * 0.46));
        var dot = new Ellipse { Width = 10, Height = 10, Fill = col };
        Canvas.SetLeft(dot, nx - 5);
        Canvas.SetTop(dot, (h - 10) / 2.0);
        CvLiveTuner.Children.Add(dot);
    }

    private sealed record ComboItem<T>(T Value, string Label)
    {
        public override string ToString() => Label;
    }
}
