using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace TubeAudioStudio;

/// <summary>
/// Renders high-DPI interactive vector schematics for all 20 SpiceSharpParser vacuum-tube circuits,
/// showing real-time knob component values, Variac B+ voltage, Bright/CK switches, Speaker Cab voicing,
/// live .OP DC bias/SOA telemetry badges, and audio-reactive signal pulses &amp; tube electron streams!
/// </summary>
public static class CircuitVisualizer
{
    private static readonly Brush WireBrush = Freeze(new SolidColorBrush(Color.FromRgb(166, 192, 214)));
    private static readonly Brush RailBrush = Freeze(new SolidColorBrush(Color.FromRgb(232, 139, 62)));
    private static readonly Brush GroundBrush = Freeze(new SolidColorBrush(Color.FromRgb(110, 138, 162)));
    private static readonly Brush TealBrush = Freeze(new SolidColorBrush(Color.FromRgb(36, 180, 184)));
    private static readonly Brush AmberBrush = Freeze(new SolidColorBrush(Color.FromRgb(232, 139, 62)));
    private static readonly Brush SafeBrush = Freeze(new SolidColorBrush(Color.FromRgb(55, 184, 121)));
    private static readonly Brush DangerBrush = Freeze(new SolidColorBrush(Color.FromRgb(224, 82, 82)));
    private static readonly Brush DimBrush = Freeze(new SolidColorBrush(Color.FromRgb(76, 92, 108)));
    private static readonly Brush InkPrimary = Freeze(new SolidColorBrush(Color.FromRgb(238, 244, 250)));
    private static readonly Brush InkMuted = Freeze(new SolidColorBrush(Color.FromRgb(142, 164, 184)));
    private static readonly Brush NodeBg = Freeze(new SolidColorBrush(Color.FromRgb(20, 29, 40)));
    private static readonly Brush TubeGlassBg = Freeze(new SolidColorBrush(Color.FromArgb(40, 180, 215, 245)));
    private static readonly Brush VuSegOffBrush = Freeze(new SolidColorBrush(Color.FromRgb(32, 42, 54)));
    private static readonly FontFamily ConsolasFont = new("Consolas");

    private static T Freeze<T>(T f) where T : Freezable
    {
        if (f.CanFreeze) f.Freeze();
        return f;
    }

    /// <summary>
    /// Draws the active vacuum-tube amplifier schematic scaled cleanly to the canvas size,
    /// animating signal-path electrons, input/output VU meters, and tube glow from live audio levels.
    /// </summary>
    public static void Draw(
        Canvas canvas,
        StudioSettings settings,
        StudioSimulationResult? result,
        double dryLevel,
        double tubeLevel,
        double animPhase,
        bool isPlaying)
    {
        canvas.Children.Clear();
        double cw = canvas.ActualWidth;
        double ch = canvas.ActualHeight;
        if (cw < 200 || ch < 140) return;

        // Design in crisp logical 960 x 430 coordinates, uniformly scaled & centered on the canvas!
        const double lw = 960.0;
        const double lh = 430.0;
        double scale = Math.Min((cw - 16) / lw, (ch - 12) / lh);
        double ox = (cw - (lw * scale)) / 2.0;
        double oy = (ch - (lh * scale)) / 2.0;

        var root = new Canvas { Width = lw, Height = lh };
        root.RenderTransform = new TransformGroup
        {
            Children =
            {
                new ScaleTransform(scale, scale),
                new TranslateTransform(ox, oy),
            },
        };
        canvas.Children.Add(root);

        // Only attach simulation telemetry if it matches the currently displayed voice!
        StudioSimulationResult? matchingResult = result != null && result.Settings.Voice == settings.Voice ? result : null;

        double dLvl = Math.Clamp(dryLevel, 0.0, 1.0);
        double tLvl = Math.Clamp(tubeLevel, 0.0, 1.0);
        double soaRatio = (matchingResult != null && matchingResult.PlateMaxWatts > 0)
            ? matchingResult.PlateWatts / matchingResult.PlateMaxWatts
            : 0.25;

        // Subtle blueprint grid background
        DrawBlueprintGrid(root, lw, lh);

        // Dispatch to the exact topology for the selected SpiceSharpParser voice
        switch (settings.Voice)
        {
            case TubeVoiceKind.Ecc83GuitarCrunch:
                DrawGuitarCrunch(root, settings, matchingResult, dLvl, tLvl, soaRatio, animPhase, isPlaying);
                break;
            case TubeVoiceKind.TweedChamp6V6:
                DrawTweedChamp6V6(root, settings, matchingResult, dLvl, tLvl, soaRatio, animPhase, isPlaying);
                break;
            case TubeVoiceKind.VoxAc30El84Chime:
                DrawVoxAc30El84Chime(root, settings, matchingResult, dLvl, tLvl, soaRatio, animPhase, isPlaying);
                break;
            case TubeVoiceKind.Blackface6L6Clean:
                DrawBlackface6L6Clean(root, settings, matchingResult, dLvl, tLvl, soaRatio, animPhase, isPlaying);
                break;
            case TubeVoiceKind.HighGainSloMetal:
                DrawHighGainSloMetal(root, settings, matchingResult, dLvl, tLvl, soaRatio, animPhase, isPlaying);
                break;
            case TubeVoiceKind.TweedBassman5F6A:
                DrawTweedBassman5F6A(root, settings, matchingResult, dLvl, tLvl, soaRatio, animPhase, isPlaying);
                break;
            case TubeVoiceKind.BritishJtm45El34:
                DrawBritishJtm45El34(root, settings, matchingResult, dLvl, tLvl, soaRatio, animPhase, isPlaying);
                break;
            case TubeVoiceKind.DumbleOverdriveSpecial:
                DrawDumbleOverdriveSpecial(root, settings, matchingResult, dLvl, tLvl, soaRatio, animPhase, isPlaying);
                break;
            case TubeVoiceKind.StarvedPlateTubeFuzz:
                DrawStarvedPlateTubeFuzz(root, settings, matchingResult, dLvl, tLvl, soaRatio, animPhase, isPlaying);
                break;
            case TubeVoiceKind.AmpegSvtBassTube:
                DrawAmpegSvtBassTube(root, settings, matchingResult, dLvl, tLvl, soaRatio, animPhase, isPlaying);
                break;
            case TubeVoiceKind.Ecc83CleanPreamp:
                DrawCleanEcc83(root, settings, matchingResult, dLvl, tLvl, soaRatio, animPhase, isPlaying);
                break;
            case TubeVoiceKind.Ecc82StudioConsole:
                DrawEcc82StudioConsole(root, settings, matchingResult, dLvl, tLvl, soaRatio, animPhase, isPlaying);
                break;
            case TubeVoiceKind.PultecTubeProgramEq:
                DrawPultecTubeProgramEq(root, settings, matchingResult, dLvl, tLvl, soaRatio, animPhase, isPlaying);
                break;
            case TubeVoiceKind.Octal6Sn7MicPreamp:
                DrawOctal6Sn7MicPreamp(root, settings, matchingResult, dLvl, tLvl, soaRatio, animPhase, isPlaying);
                break;
            case TubeVoiceKind.Ecc88SrppHeadphone:
                DrawEcc88SrppHeadphone(root, settings, matchingResult, dLvl, tLvl, soaRatio, animPhase, isPlaying);
                break;
            case TubeVoiceKind.Triode300BSet:
                Draw300BSet(root, settings, matchingResult, dLvl, tLvl, soaRatio, animPhase, isPlaying);
                break;
            case TubeVoiceKind.TriodeEl84SingleEndedHifi:
                DrawTriodeEl84SingleEndedHifi(root, settings, matchingResult, dLvl, tLvl, soaRatio, animPhase, isPlaying);
                break;
            case TubeVoiceKind.PentodeEl34PushPull:
                DrawEl34PushPull(root, settings, matchingResult, dLvl, tLvl, soaRatio, animPhase, isPlaying);
                break;
            case TubeVoiceKind.Kt88UltralinearHifi:
                DrawKt88UltralinearHifi(root, settings, matchingResult, dLvl, tLvl, soaRatio, animPhase, isPlaying);
                break;
            case TubeVoiceKind.Ecc83RiaaPhono:
                DrawRiaaPhono(root, settings, matchingResult, dLvl, tLvl, soaRatio, animPhase, isPlaying);
                break;
        }

        // Compact live modifier badge (Variac, Bright, Presence, Cab Voicing, Reverb) placed clear of GND symbol!
        string modText = $"Variac {settings.VariacPercent:F0}% · Pres {settings.PresencePercent:F0}% · {TubeAudioEngine.GetCabVoicingShortTag(settings.EffectiveCabVoicing)}" +
            (settings.BrightCapEnabled ? " · BRT" : string.Empty) +
            (settings.ReverbMixPercent > 0.5 ? $" · Rev {settings.ReverbMixPercent:F0}%" : string.Empty);
        DrawBadge(g: root, cx: 295, cy: 406, text: modText, accent: settings.VariacPercent < 95 ? AmberBrush : TealBrush);

        // Input & Output live audio VU meters pinned cleanly to left & right ports!
        DrawVuMeter(root, 18, 282, "IN (DRY)", dLvl, TealBrush);
        DrawVuMeter(root, 888, 282, "OUT (TUBE)", tLvl, AmberBrush);
    }

    // -------------------------------------------------------------------------
    // 1. ECC83 Guitar Crunch + Direct-Coupled 12BH7A Follower + FMV Tone Stack
    // -------------------------------------------------------------------------
    private static void DrawGuitarCrunch(
        Canvas g, StudioSettings s, StudioSimulationResult? res,
        double dLvl, double tLvl, double soa, double phase, bool playing)
    {
        double vScale = Math.Clamp(s.VariacPercent / 100.0, 0.50, 1.15);
        string bPlus = $"+{280.0 * vScale:F0} V B+";
        DrawHeaderBanner(g, "ECC83 Guitar Overdrive + 12BH7A Cathode Follower + FMV Passive Tone Stack", bPlus);

        double yB = 64, yGnd = 376, ySig = 205;
        DrawRail(g, 195, 860, yB, bPlus);
        DrawGroundRail(g, 52, 875, yGnd);

        // Input -> RS -> RG1 -> X1
        DrawInputPort(g, 52, ySig, $"{s.DriveMv:F0} mV");
        DrawResistorH(g, 70, 128, ySig, "RS", "10k", WireBrush);
        DrawWire(g, 128, ySig, 175, ySig, WireBrush);
        DrawJunction(g, 146, ySig);
        DrawResistorV(g, 146, ySig, yGnd, "RG1", "1M", WireBrush);

        // Stage 1: ECC83
        DrawTriode(g, 206, ySig, "X1", "ECC83", dLvl, 0.15, phase, playing);
        DrawResistorV(g, 206, yB, 175, "RP1", "100k", WireBrush);
        DrawResistorV(g, 206, 235, yGnd, "RK1", "1.5k", WireBrush);
        DrawWire(g, 206, 252, 256, 252, TealBrush);
        DrawJunction(g, 206, 252);
        DrawCapV(g, 256, 252, yGnd, "CK1", "2.2µF", TealBrush, polarized: true);

        // Interstage: CC1 + live Gain Pot (RGAIN1/RGAIN2) + RSTOP2
        double gainA = Math.Clamp(s.GainPercent / 100.0, 0.06, 0.92);
        double rg1k = Math.Max(10, (1.0 - gainA) * 500);
        double rg2k = Math.Max(10, gainA * 500);
        DrawWire(g, 206, 175, 252, 175, WireBrush);
        DrawJunction(g, 206, 175);
        DrawCapH(g, 252, 294, 175, "CC1", "22n", WireBrush);
        DrawResistorH(g, 294, 348, 175, "RGAIN1", $"{rg1k:F0}k", AmberBrush);
        DrawJunction(g, 356, 175);
        DrawResistorV(g, 356, 175, yGnd, "RGAIN2", $"{rg2k:F0}k", AmberBrush);
        DrawResistorH(g, 356, 412, 175, "RSTOP2", "68k", AmberBrush);
        DrawWire(g, 412, 175, 422, 175, WireBrush);
        DrawWire(g, 422, 175, 422, ySig, WireBrush);
        DrawWire(g, 422, ySig, 434, ySig, WireBrush);

        // Stage 2: ECC83 Overdrive + Live CK2 Switch!
        DrawTriode(g, 464, ySig, "X2", "ECC83 OD", tLvl, soa, phase, playing);
        DrawResistorV(g, 464, yB, 175, "RP2", "100k", WireBrush);
        DrawResistorV(g, 464, 235, yGnd, "RK2", "1.5k", WireBrush);
        Brush ck2Brush = s.CathodeBypassEnabled ? TealBrush : DimBrush;
        DrawWire(g, 464, 252, 514, 252, ck2Brush, dashed: !s.CathodeBypassEnabled);
        DrawJunction(g, 464, 252);
        DrawCapV(g, 514, 252, yGnd, "CK2", s.CathodeBypassEnabled ? "22µF ON" : "OFF", ck2Brush, polarized: true, dashed: !s.CathodeBypassEnabled);

        // Stage 3: Direct-Coupled 12BH7A Cathode Follower
        DrawWire(g, 464, 175, 542, 175, TealBrush);
        DrawJunction(g, 464, 175);
        DrawTriode(g, 572, 175, "", "", tLvl, 0.12, phase, playing);
        AddText(g, "X3", 582, 118, InkPrimary, 11, bold: true);
        AddText(g, "12BH7A", 582, 131, AmberBrush, 9.5, bold: true);
        DrawWire(g, 572, yB, 572, 145, RailBrush);
        DrawJunction(g, 572, yB);
        DrawResistorV(g, 572, 205, yGnd, "RK3", "100k", WireBrush);

        // Orange Passive FMV Tone Stack (Live Bass/Mid/Treble values!)
        double rBassK = Math.Max(5, Math.Clamp(s.BassPercent / 100.0, 0.02, 1.0) * 1000);
        double rMidK = Math.Max(0.5, Math.Clamp(s.MidPercent / 100.0, 0.02, 1.0) * 25);
        double trebA = Math.Clamp(s.TreblePercent / 100.0, 0.05, 0.95);
        double rt1K = Math.Max(5, (1.0 - trebA) * 250);
        double rt2K = Math.Max(5, trebA * 250);

        DrawWire(g, 572, 224, 622, 224, AmberBrush);
        DrawJunction(g, 572, 224);
        DrawJunction(g, 622, 224);
        DrawWire(g, 622, 224, 622, 142, AmberBrush);
        DrawCapH(g, 622, 700, 142, "CT", "470p", AmberBrush);
        DrawWire(g, 700, 142, 766, 142, AmberBrush);

        DrawResistorH(g, 622, 682, 224, "RSLOPE", "33k", AmberBrush);
        DrawJunction(g, 682, 224);
        DrawCapH(g, 682, 740, 224, "CB", "22n", AmberBrush);
        DrawWire(g, 740, 224, 766, 224, AmberBrush);
        DrawJunction(g, 740, 224);

        DrawCapV(g, 682, 224, 306, "CM", "22n", AmberBrush);
        DrawResistorV(g, 740, 224, 306, "RBASS", $"{rBassK:F0}k", AmberBrush);
        DrawWire(g, 682, 306, 740, 306, AmberBrush);
        DrawJunction(g, 711, 306);
        DrawResistorV(g, 711, 306, yGnd, "RMID", $"{rMidK:F1}k", AmberBrush);

        DrawResistorV(g, 766, 142, 183, "RT1", $"{rt1K:F0}k", AmberBrush, labelLeft: true);
        DrawResistorV(g, 766, 183, 224, "RT2", $"{rt2K:F0}k", AmberBrush, labelLeft: true);
        DrawJunction(g, 766, 183);

        // Live Speaker Cab Voicing Filter -> Output
        bool cabOn = s.EffectiveCabVoicing != SpeakerCabVoicing.BypassFlat;
        Brush cabBrush = cabOn ? TealBrush : DimBrush;
        DrawResistorH(g, 766, 836, 183, "CAB", TubeAudioEngine.GetCabVoicingShortTag(s.EffectiveCabVoicing), cabBrush);
        DrawJunction(g, 846, 183);
        DrawCapV(g, 846, 183, yGnd, "CCAB", cabOn ? "ON" : "OFF", cabBrush, dashed: !cabOn, labelLeft: true);
        DrawWire(g, 836, 183, 892, 183, WireBrush);
        DrawOutputPort(g, 896, 183, "CAB OUT");

        // Live .OP DC telemetry badges (positioned cleanly in open spaces clear of RP1/RP2)
        if (res != null)
        {
            DrawBadge(g, 336, 102, $"Vp2 = {res.PlateVolts:F0} V · {res.PlateCurrentMa:F2} mA", TealBrush);
            DrawBadge(g, 675, 404, $"FMV Scoop: Mid {s.MidPercent:F0}% · THD {res.ThdPercent:F1}%", AmberBrush);
        }

        // Animated glowing signal dots along external audio wires (electrons animate inside each bulb)
        double sigLvl = playing ? Math.Max(0.25, tLvl) : 0.18;
        DrawAnimatedSignalPath(g, new[] { new Point(58, ySig), new Point(176, ySig) }, phase, playing ? Math.Max(0.25, dLvl) : 0.18, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(206, 175), new Point(422, 175), new Point(422, ySig), new Point(434, ySig) }, phase, sigLvl, AmberBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(464, 175), new Point(542, 175) }, phase, sigLvl, TealBrush);
        DrawAnimatedSignalPath(g, new[]
        {
            new Point(572, 208), new Point(572, 224), new Point(622, 224), new Point(622, 142),
            new Point(766, 142), new Point(766, 183), new Point(890, 183),
        }, phase, sigLvl, AmberBrush);
    }

    // -------------------------------------------------------------------------
    // 2. ECC83 Clean Studio Preamp (Interactive CK Local NFB Lab)
    // -------------------------------------------------------------------------
    private static void DrawCleanEcc83(
        Canvas g, StudioSettings s, StudioSimulationResult? res,
        double dLvl, double tLvl, double soa, double phase, bool playing)
    {
        double vScale = Math.Clamp(s.VariacPercent / 100.0, 0.50, 1.15);
        string bPlus = $"+{250.0 * vScale:F0} V B+";
        DrawHeaderBanner(g, "Self-Biased ECC83 Clean Studio Preamp — Toggle CK to Hear Local Negative Feedback!", bPlus);

        double yB = 72, yGnd = 368, ySig = 220;
        DrawRail(g, 430, 740, yB, bPlus);
        DrawGroundRail(g, 110, 780, yGnd);

        double gainA = Math.Clamp(s.GainPercent / 100.0, 0.10, 1.0);
        double rg1k = Math.Max(1, (1.0 - gainA) * 100);
        double rg2k = Math.Max(5, gainA * 100);

        DrawInputPort(g, 110, ySig, $"{s.DriveMv:F0} mV");
        DrawResistorH(g, 130, 260, ySig, "RGAIN1", $"{rg1k:F0}k", AmberBrush);
        DrawJunction(g, 285, ySig);
        DrawResistorV(g, 285, ySig, yGnd, "RGAIN2", $"{rg2k:F0}k", AmberBrush);
        DrawWire(g, 260, ySig, 430, ySig, WireBrush);

        DrawTriode(g, 465, ySig, "X1", "ECC83", tLvl, soa, phase, playing);
        DrawResistorV(g, 465, yB, 186, "RP1", "100k", WireBrush);
        DrawResistorV(g, 465, 254, yGnd, "RK1", "1.5k", WireBrush);

        Brush ckBrush = s.CathodeBypassEnabled ? TealBrush : DimBrush;
        DrawWire(g, 465, 272, 545, 272, ckBrush, dashed: !s.CathodeBypassEnabled);
        DrawJunction(g, 465, 272);
        DrawCapV(g, 545, 272, yGnd, "CK1", s.CathodeBypassEnabled ? "47 µF (Full Gain)" : "OPEN (Local NFB!)", ckBrush, polarized: true, dashed: !s.CathodeBypassEnabled);

        DrawWire(g, 465, 186, 560, 186, WireBrush);
        DrawJunction(g, 465, 186);
        DrawCapH(g, 560, 645, 186, "CC1", "220 nF", TealBrush);
        DrawWire(g, 645, 186, 780, 186, WireBrush);
        DrawJunction(g, 715, 186);
        DrawResistorV(g, 715, 186, yGnd, "RLOAD", "470k", WireBrush);
        DrawOutputPort(g, 785, 186, "LINE OUT");

        if (res != null)
        {
            DrawBadge(g, 265, 114, $"Vp = {res.PlateVolts:F1} V · Ia = {res.PlateCurrentMa:F2} mA · {res.PlateWatts:F2} W", TealBrush);
            string nfbNote = s.CathodeBypassEnabled ? "CK ON: Max ~60× Gain (Warm H2)" : "CK OFF: Local NFB (~30× Gain)";
            DrawBadge(g, 690, 406, nfbNote, s.CathodeBypassEnabled ? AmberBrush : SafeBrush);
        }

        double sigLvl = playing ? Math.Max(0.25, tLvl) : 0.18;
        DrawAnimatedSignalPath(g, new[] { new Point(118, ySig), new Point(435, ySig) }, phase, playing ? Math.Max(0.25, dLvl) : 0.18, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(465, 186), new Point(778, 186) }, phase, sigLvl, AmberBrush);
    }

    // -------------------------------------------------------------------------
    // 3. 300B Single-Ended Triode (SET) HiFi Class A Power Stage
    // -------------------------------------------------------------------------
    private static void Draw300BSet(
        Canvas g, StudioSettings s, StudioSimulationResult? res,
        double dLvl, double tLvl, double soa, double phase, bool playing)
    {
        double vScale = Math.Clamp(s.VariacPercent / 100.0, 0.50, 1.15);
        string bPlus = $"+{365.0 * vScale:F0} V B+";
        DrawHeaderBanner(g, "Single-Ended 300B Direct-Heated Triode (SET) Class A — Zero-Feedback Warm H2 Glow", bPlus);

        double yB = 72, yGnd = 368, ySig = 225;
        DrawRail(g, 460, 740, yB, bPlus);
        DrawGroundRail(g, 110, 785, yGnd);

        double drvGain = 180.0 * Math.Clamp(s.GainPercent / 100.0, 0.15, 1.0);
        DrawInputPort(g, 110, ySig, $"{s.DriveMv:F0} mV");
        DrawWire(g, 130, ySig, 215, ySig, WireBrush);
        DrawBlock(g, 215, ySig - 28, 135, 56, "DRIVER STAGE", $"Gain {drvGain:F0}×", TealBrush);
        DrawWire(g, 350, ySig, 430, ySig, WireBrush);

        // Big 300B Power Triode + Parafeed Choke LCH
        DrawTriode(g, 468, ySig, "X1", "300B SET", tLvl, soa, phase, playing, bigPowerTube: true);
        DrawInductorV(g, 468, yB + 42, 186, "LCH", "20 H", AmberBrush);
        DrawResistorV(g, 468, yB, yB + 42, "RCH", "40 Ω", WireBrush);

        DrawResistorV(g, 468, 264, yGnd, "RK1", "1.0 kΩ", WireBrush);
        Brush ckBrush = s.CathodeBypassEnabled ? TealBrush : DimBrush;
        DrawWire(g, 468, 282, 552, 282, ckBrush, dashed: !s.CathodeBypassEnabled);
        DrawJunction(g, 468, 282);
        DrawCapV(g, 552, 282, yGnd, "CK1", s.CathodeBypassEnabled ? "470 µF" : "OFF", ckBrush, polarized: true, dashed: !s.CathodeBypassEnabled);

        // Parafeed AC output into 3.5 kOhm reflected load
        DrawWire(g, 468, 186, 575, 186, AmberBrush);
        DrawJunction(g, 468, 186);
        DrawCapH(g, 575, 655, 186, "CC1", "22 µF", AmberBrush);
        DrawWire(g, 655, 186, 785, 186, AmberBrush);
        DrawJunction(g, 720, 186);
        DrawResistorV(g, 720, 186, yGnd, "Z_PRI", "3.5 kΩ", AmberBrush);
        DrawOutputPort(g, 790, 186, "SET OUT");

        if (res != null)
        {
            double h2 = res.Harmonics.FirstOrDefault(b => b.Number == 2)?.Percent ?? 0;
            DrawBadge(g, 675, 406, $"300B: {res.PlateVolts:F0} V · {res.PlateCurrentMa:F1} mA · {res.PlateWatts:F1} W · H2 {h2:F2}%", AmberBrush);
        }

        double sigLvl = playing ? Math.Max(0.25, tLvl) : 0.18;
        DrawAnimatedSignalPath(g, new[] { new Point(118, ySig), new Point(215, ySig) }, phase, playing ? Math.Max(0.25, dLvl) : 0.18, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(350, ySig), new Point(432, ySig) }, phase, sigLvl, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(468, 186), new Point(783, 186) }, phase, sigLvl, AmberBrush);
    }

    // -------------------------------------------------------------------------
    // 4. EL34 Balanced Push-Pull Class AB1 (H2 & H4 Even-Harmonic Cancellation!)
    // -------------------------------------------------------------------------
    private static void DrawEl34PushPull(
        Canvas g, StudioSettings s, StudioSimulationResult? res,
        double dLvl, double tLvl, double soa, double phase, bool playing)
    {
        double vScale = Math.Clamp(s.VariacPercent / 100.0, 0.50, 1.15);
        string bPlus = $"+{360.0 * vScale:F0} V B+";
        DrawHeaderBanner(g, "Matched Pair EL34 Push-Pull Output Stage — Opposite Phases Cancel Even Harmonics (H2, H4)!", bPlus);

        double yB = 64, yGnd = 382, yTop = 158, yBot = 282;
        DrawRail(g, 420, 740, yB, bPlus);
        DrawGroundRail(g, 90, 815, yGnd);

        // Input -> Phase Splitter (+ and -)
        DrawInputPort(g, 90, 220, $"{s.DriveMv:F0} mV");
        DrawWire(g, 110, 220, 185, 220, WireBrush);
        DrawBlock(g, 185, 182, 128, 76, "PHASE SPLITTER", "+ Out A  /  − Out B", TealBrush);

        // Upper phase (+) -> X1 EL34 Pentode (G1 sits at yTop + 4)
        DrawWire(g, 313, 198, 352, 198, TealBrush);
        DrawWire(g, 352, 198, 352, yTop + 4, TealBrush);
        DrawWire(g, 352, yTop + 4, 428, yTop + 4, TealBrush);
        AddText(g, "+ Phase", 358, yTop - 14, TealBrush, 10, bold: true);

        // Lower phase (-) -> X2 EL34 Pentode (G1 sits at yBot + 4)
        DrawWire(g, 313, 242, 352, 242, AmberBrush);
        DrawWire(g, 352, 242, 352, yBot + 4, AmberBrush);
        DrawWire(g, 352, yBot + 4, 428, yBot + 4, AmberBrush);
        AddText(g, "− Phase", 358, yBot + 12, AmberBrush, 10, bold: true);

        // Matched EL34 Pentodes (with Screen Grid G2 = +265 V!)
        DrawPentode(g, 462, yTop, "X1", "EL34 (Top)", tLvl, soa, phase, playing);
        DrawPentode(g, 462, yBot, "X2", "EL34 (Bot)", tLvl, soa, phase + 0.5, playing);

        // Screen rail (+265 V) linking both G2 terminals
        DrawWire(g, 496, yTop - 6, 526, yTop - 6, SafeBrush);
        DrawWire(g, 496, yBot - 6, 526, yBot - 6, SafeBrush);
        DrawWire(g, 526, yTop - 6, 526, yBot - 6, SafeBrush);
        DrawBadge(g, 526, 220, $"G2 +{265.0 * vScale:F0} V", SafeBrush);

        // Shared Cathode bias RKOUT / CKOUT
        DrawWire(g, 462, yTop + 34, 412, yTop + 34, WireBrush);
        DrawWire(g, 412, yTop + 34, 412, yBot + 34, WireBrush);
        DrawWire(g, 412, yBot + 34, 462, yBot + 34, WireBrush);
        DrawJunction(g, 462, yBot + 34);
        DrawResistorV(g, 462, yBot + 34, yGnd, "RKOUT", "100 Ω", WireBrush);
        DrawWire(g, 462, 326, 514, 326, TealBrush);
        DrawJunction(g, 462, 326);
        DrawCapV(g, 514, 326, yGnd, "CKOUT", "470 µF", TealBrush, polarized: true);

        // Parafeed Chokes & Differential Output Combiner (IA - IB)
        DrawInductorV(g, 462, yB, yTop - 34, "LCH1", "20 H", WireBrush);
        DrawWire(g, 462, yTop - 34, 610, yTop - 34, TealBrush);
        DrawJunction(g, 462, yTop - 34);
        DrawCapH(g, 610, 668, yTop - 34, "CC1", "22µ", TealBrush);

        DrawWire(g, 462, yBot - 34, 610, yBot - 34, AmberBrush);
        DrawCapH(g, 610, 668, yBot - 34, "CC2", "22µ", AmberBrush);

        DrawWire(g, 668, yTop - 34, 688, yTop - 34, TealBrush);
        DrawWire(g, 688, yTop - 34, 688, 194, TealBrush);
        DrawWire(g, 668, yBot - 34, 688, yBot - 34, AmberBrush);
        DrawWire(g, 688, yBot - 34, 688, 246, AmberBrush);

        DrawBlock(g, 688, 182, 128, 76, "PUSH-PULL SUM", "IA − IB  (H2 → 0%!)", AmberBrush);
        DrawWire(g, 816, 220, 868, 220, WireBrush);
        DrawOutputPort(g, 874, 220, "HIFI OUT");

        if (res != null)
        {
            double h2 = res.Harmonics.FirstOrDefault(b => b.Number == 2)?.Percent ?? 0;
            DrawBadge(g, 680, 406, $"EL34: {res.PlateVolts:F0} V · {res.PlateCurrentMa:F1} mA · {res.PlateWatts:F1} W · H2 {h2:F3}%", TealBrush);
        }

        double sigLvl = playing ? Math.Max(0.25, tLvl) : 0.18;
        DrawAnimatedSignalPath(g, new[] { new Point(98, 220), new Point(185, 220) }, phase, playing ? Math.Max(0.25, dLvl) : 0.18, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(313, 198), new Point(352, 198), new Point(352, yTop + 4), new Point(428, yTop + 4) }, phase, sigLvl, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(462, yTop - 34), new Point(688, yTop - 34), new Point(688, 194) }, phase, sigLvl, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(313, 242), new Point(352, 242), new Point(352, yBot + 4), new Point(428, yBot + 4) }, phase + 0.5, sigLvl, AmberBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(462, yBot - 34), new Point(688, yBot - 34), new Point(688, 246) }, phase + 0.5, sigLvl, AmberBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(816, 220), new Point(866, 220) }, phase, sigLvl, AmberBrush);
    }

    // -------------------------------------------------------------------------
    // 5. Dual-ECC83 Passive RIAA Vinyl Phono Preamp (3180 / 318 / 75 us)
    // -------------------------------------------------------------------------
    private static void DrawRiaaPhono(
        Canvas g, StudioSettings s, StudioSimulationResult? res,
        double dLvl, double tLvl, double soa, double phase, bool playing)
    {
        double vScale = Math.Clamp(s.VariacPercent / 100.0, 0.50, 1.15);
        string bPlus = $"+{270.0 * vScale:F0} V B+";
        DrawHeaderBanner(g, "Dual-ECC83 Passive RIAA Vinyl Phono Preamp — 3180 / 318 / 75 µs (±0.19 dB Accuracy!)", bPlus);

        double yB = 68, yGnd = 374, ySig = 212;
        DrawRail(g, 235, 760, yB, bPlus);
        DrawGroundRail(g, 62, 855, yGnd);

        // MM Cartridge 47k load -> X1 ECC83
        DrawInputPort(g, 62, ySig, $"{s.DriveMv:F0} mV MM");
        DrawResistorH(g, 80, 140, ySig, "RS", "1k", WireBrush);
        DrawWire(g, 140, ySig, 204, ySig, WireBrush);
        DrawJunction(g, 162, ySig);
        DrawResistorV(g, 162, ySig, yGnd, "RIN", "47k", TealBrush);

        DrawTriode(g, 236, ySig, "X1", "ECC83 #1", dLvl, soa, phase, playing);
        DrawResistorV(g, 236, yB, 180, "RP1", "100k", WireBrush);
        DrawResistorV(g, 236, 244, yGnd, "RK1", "1.5k", WireBrush);
        DrawWire(g, 236, 260, 282, 260, TealBrush);
        DrawJunction(g, 236, 260);
        DrawCapV(g, 282, 260, yGnd, "CK1", "100 µF", TealBrush, polarized: true);

        // Precision 4-Part Passive RIAA Network (Teal Highlight!)
        DrawWire(g, 236, 180, 310, 180, WireBrush);
        DrawJunction(g, 236, 180);
        DrawCapH(g, 310, 368, 180, "CC1", "1 µF", WireBrush);
        DrawResistorH(g, 368, 465, 180, "R1", "249k", TealBrush);
        DrawWire(g, 465, 180, 610, 180, TealBrush);
        DrawWire(g, 610, 180, 610, ySig, TealBrush);
        DrawWire(g, 610, ySig, 636, ySig, TealBrush);

        DrawJunction(g, 480, 180);
        DrawResistorV(g, 480, 180, 276, "R2", "31.6k", TealBrush);
        DrawCapV(g, 480, 276, yGnd, "C1", "10 nF", TealBrush);

        DrawJunction(g, 534, 180);
        DrawCapV(g, 534, 180, yGnd, "C2", "3.3 nF", TealBrush);

        DrawJunction(g, 594, 180);
        DrawResistorV(g, 594, 180, yGnd, "RG2", "1 MΩ", WireBrush);

        // Stage 2: ECC83 Recovery + Live CK2 Switch!
        DrawTriode(g, 668, ySig, "X2", "ECC83 #2", tLvl, soa, phase, playing);
        DrawResistorV(g, 668, yB, 180, "RP2", "100k", WireBrush);
        DrawResistorV(g, 668, 244, yGnd, "RK2", "1.5k", WireBrush);
        Brush ck2Brush = s.CathodeBypassEnabled ? TealBrush : DimBrush;
        DrawWire(g, 668, 260, 718, 260, ck2Brush, dashed: !s.CathodeBypassEnabled);
        DrawJunction(g, 668, 260);
        DrawCapV(g, 718, 260, yGnd, "CK2", s.CathodeBypassEnabled ? "100µF" : "Unbyp.", ck2Brush, polarized: true, dashed: !s.CathodeBypassEnabled);

        // Output Coupling
        DrawWire(g, 668, 180, 748, 180, WireBrush);
        DrawJunction(g, 668, 180);
        DrawCapH(g, 748, 808, 180, "CC2", "1 µF", WireBrush);
        DrawWire(g, 808, 180, 882, 180, WireBrush);
        DrawJunction(g, 838, 180);
        DrawResistorV(g, 838, 180, yGnd, "RLOAD", "100k", WireBrush);
        DrawOutputPort(g, 888, 180, "RIAA OUT");

        DrawBadge(g, 680, 406, "Passive RIAA: 50 Hz (+17 dB) · 2122 Hz (−3 dB)", TealBrush);
        if (res != null)
        {
            DrawBadge(g, 456, 110, $"Vp = {res.PlateVolts:F1} V · {res.PlateCurrentMa:F2} mA · THD {res.ThdPercent:F3}%", AmberBrush);
        }

        double sigLvl = playing ? Math.Max(0.25, tLvl) : 0.18;
        DrawAnimatedSignalPath(g, new[] { new Point(68, ySig), new Point(206, ySig) }, phase, playing ? Math.Max(0.25, dLvl) : 0.18, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(236, 180), new Point(610, 180), new Point(610, ySig), new Point(638, ySig) }, phase, sigLvl, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(668, 180), new Point(880, 180) }, phase, sigLvl, AmberBrush);
    }

    // -------------------------------------------------------------------------
    // 6. 5F1 Tweed Champ Single-Ended Combo (ECC83 -> 6V6GT Class A Power Breakup)
    // -------------------------------------------------------------------------
    private static void DrawTweedChamp6V6(
        Canvas g, StudioSettings s, StudioSimulationResult? res,
        double dLvl, double tLvl, double soa, double phase, bool playing)
    {
        double vScale = Math.Clamp(s.VariacPercent / 100.0, 0.50, 1.15);
        string bPlus = $"+{315.0 * vScale:F0} V B+";
        DrawHeaderBanner(g, "5F1 Tweed Champ Single-Ended Combo — ECC83 Preamp → 6V6GT Class A Breakup", bPlus);

        double yB = 66, yGnd = 374, ySig = 212;
        DrawRail(g, 210, 620, yB, bPlus);
        DrawGroundRail(g, 62, 868, yGnd);

        // Input -> RS 68k -> RG1 1M -> X1 ECC83
        DrawInputPort(g, 62, ySig, $"{s.DriveMv:F0} mV");
        DrawResistorH(g, 80, 146, ySig, "RS", "68k", WireBrush);
        DrawWire(g, 146, ySig, 194, ySig, WireBrush);
        DrawJunction(g, 162, ySig);
        DrawResistorV(g, 162, ySig, yGnd, "RG1", "1M", WireBrush);

        DrawTriode(g, 224, ySig, "X1", "ECC83", dLvl, 0.14, phase, playing);
        DrawResistorV(g, 224, yB, 182, "RP1", "100k", WireBrush);
        DrawResistorV(g, 224, 242, yGnd, "RK1", "1.5k", WireBrush);
        Brush ck1Brush = s.CathodeBypassEnabled ? TealBrush : DimBrush;
        DrawWire(g, 224, 260, 276, 260, ck1Brush, dashed: !s.CathodeBypassEnabled);
        DrawJunction(g, 224, 260);
        DrawCapV(g, 276, 260, yGnd, "CK1", s.CathodeBypassEnabled ? "25 µF ON" : "OFF", ck1Brush, polarized: true, dashed: !s.CathodeBypassEnabled);

        // Interstage: CC1 + Volume Pot (RVOL1 / RVOL2) -> 6V6GT G1 (y = ySig + 4)
        double gainA = Math.Clamp(s.GainPercent / 100.0, 0.08, 0.95);
        double rv1k = Math.Max(10, (1.0 - gainA) * 1000);
        double rv2k = Math.Max(10, gainA * 1000);
        DrawWire(g, 224, 182, 294, 182, WireBrush);
        DrawJunction(g, 224, 182);
        DrawCapH(g, 294, 348, 182, "CC1", "22n", WireBrush);
        DrawResistorH(g, 348, 428, 182, "RVOL1", $"{rv1k:F0}k", AmberBrush);
        DrawJunction(g, 434, 182);
        DrawResistorV(g, 434, 182, yGnd, "RVOL2", $"{rv2k:F0}k", AmberBrush);
        DrawWire(g, 428, 182, 476, 182, AmberBrush);
        DrawWire(g, 476, 182, 476, ySig + 4, AmberBrush);
        DrawWire(g, 476, ySig + 4, 506, ySig + 4, AmberBrush);

        // X2 6V6GT Single-Ended Beam Power Tetrode
        DrawPentode(g, 540, ySig, "X2", "6V6GT SE", tLvl, soa, phase, playing);
        DrawResistorV(g, 540, yB, yB + 44, "RCH", "150 Ω", WireBrush);
        DrawInductorV(g, 540, yB + 44, ySig - 34, "LCH", "20 H", AmberBrush);
        DrawWire(g, 574, ySig - 6, 650, ySig - 6, SafeBrush);
        DrawWire(g, 650, ySig - 6, 650, ySig + 32, SafeBrush);
        DrawBadge(g, 650, ySig + 38, $"G2 +{270.0 * vScale:F0} V", SafeBrush);

        DrawResistorV(g, 540, ySig + 34, yGnd, "RK2", "470 Ω", WireBrush);
        DrawWire(g, 540, 270, 604, 270, TealBrush);
        DrawJunction(g, 540, 270);
        DrawCapV(g, 604, 270, yGnd, "CK2", "25 µF", TealBrush, polarized: true);

        // Output Coupling + Reflected 5k OT Primary + 8" Speaker Cab Filter
        DrawWire(g, 540, ySig - 34, 646, ySig - 34, AmberBrush);
        DrawJunction(g, 540, ySig - 34);
        DrawCapH(g, 646, 704, ySig - 34, "CC2", "22 µF", AmberBrush);
        DrawWire(g, 704, ySig - 34, 742, ySig - 34, AmberBrush);
        DrawJunction(g, 742, ySig - 34);
        DrawResistorV(g, 742, ySig - 34, yGnd, "RPRI", "5.0k", AmberBrush);

        bool cabOn = s.EffectiveCabVoicing != SpeakerCabVoicing.BypassFlat;
        Brush cabBrush = cabOn ? TealBrush : DimBrush;
        DrawResistorH(g, 742, 824, ySig - 34, "CAB", TubeAudioEngine.GetCabVoicingShortTag(s.EffectiveCabVoicing), cabBrush);
        DrawJunction(g, 842, ySig - 34);
        DrawCapV(g, 842, ySig - 34, yGnd, "CCAB", cabOn ? "ON" : "OFF", cabBrush, dashed: !cabOn, labelLeft: true);
        DrawWire(g, 824, ySig - 34, 888, ySig - 34, WireBrush);
        DrawOutputPort(g, 894, ySig - 34, "CHAMP OUT");

        if (res != null)
        {
            DrawBadge(g, 382, 108, $"6V6GT: {res.PlateVolts:F0} V · {res.PlateCurrentMa:F1} mA · {res.PlateWatts:F1} W / 12 W", AmberBrush);
            DrawBadge(g, 690, 406, $"Class A Tweed · THD {res.ThdPercent:F1}% · {TubeAudioEngine.GetCabVoicingShortTag(s.EffectiveCabVoicing)}", TealBrush);
        }

        double sigLvl = playing ? Math.Max(0.25, tLvl) : 0.18;
        DrawAnimatedSignalPath(g, new[] { new Point(68, ySig), new Point(194, ySig) }, phase, playing ? Math.Max(0.25, dLvl) : 0.18, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(224, 182), new Point(476, 182), new Point(476, ySig + 4), new Point(506, ySig + 4) }, phase, sigLvl, AmberBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(540, ySig - 34), new Point(886, ySig - 34) }, phase, sigLvl, AmberBrush);
    }

    // -------------------------------------------------------------------------
    // 7. British Class A EL84 Top-Boost Chime (ECC83 -> 12BH7A CF -> Top-Boost -> EL84)
    // -------------------------------------------------------------------------
    private static void DrawVoxAc30El84Chime(
        Canvas g, StudioSettings s, StudioSimulationResult? res,
        double dLvl, double tLvl, double soa, double phase, bool playing)
    {
        double vScale = Math.Clamp(s.VariacPercent / 100.0, 0.50, 1.15);
        string bPlus = $"+{285.0 * vScale:F0} V B+";
        DrawHeaderBanner(g, "British Class A EL84 Top-Boost Chime — 100k / 50p Sparkle EQ → EL84 Pentode", bPlus);

        double yB = 64, yGnd = 376, ySig = 208;
        DrawRail(g, 165, 690, yB, bPlus);
        DrawGroundRail(g, 54, 872, yGnd);

        // Input -> X1 ECC83
        DrawInputPort(g, 54, ySig, $"{s.DriveMv:F0} mV");
        DrawResistorH(g, 72, 126, ySig, "RS", "68k", WireBrush);
        DrawWire(g, 126, ySig, 150, ySig, WireBrush);
        DrawJunction(g, 134, ySig);
        DrawResistorV(g, 134, ySig, yGnd, "RG1", "1M", WireBrush);

        DrawTriode(g, 180, ySig, "X1", "ECC83", dLvl, 0.14, phase, playing);
        DrawResistorV(g, 180, yB, 178, "RP1", "100k", WireBrush);
        DrawResistorV(g, 180, 238, yGnd, "RK1", "1.5k", WireBrush);
        Brush ck1Brush = s.CathodeBypassEnabled ? TealBrush : DimBrush;
        DrawWire(g, 180, 256, 224, 256, ck1Brush, dashed: !s.CathodeBypassEnabled);
        DrawJunction(g, 180, 256);
        DrawCapV(g, 224, 256, yGnd, "CK1", s.CathodeBypassEnabled ? "22µ" : "OFF", ck1Brush, polarized: true, dashed: !s.CathodeBypassEnabled);

        // Direct-coupled 12BH7A Cathode Follower
        DrawWire(g, 180, 178, 258, 178, TealBrush);
        DrawJunction(g, 180, 178);
        DrawTriode(g, 288, 178, "", "", dLvl, 0.12, phase, playing);
        AddText(g, "XCF", 298, 122, InkPrimary, 10.5, bold: true);
        AddText(g, "12BH7A", 298, 135, AmberBrush, 9.5, bold: true);
        DrawWire(g, 288, yB, 288, 148, RailBrush);
        DrawJunction(g, 288, yB);
        DrawResistorV(g, 288, 208, yGnd, "RKCF", "56k", WireBrush);

        // Top-Boost Tone Stack Block + Master Gain Pot
        DrawWire(g, 288, 220, 344, 220, AmberBrush);
        DrawJunction(g, 288, 220);
        DrawBlock(g, 344, 184, 140, 72, "TOP-BOOST EQ", $"50p·100k  T{s.TreblePercent:F0} B{s.BassPercent:F0}", AmberBrush);
        AddText(g, $"Mid/Cut: {s.MidPercent:F0}%", 354, 232, InkMuted, 9.2, bold: true);

        double gainA = Math.Clamp(s.GainPercent / 100.0, 0.08, 0.95);
        double rg1k = Math.Max(10, (1.0 - gainA) * 500);
        double rg2k = Math.Max(10, gainA * 500);
        DrawWire(g, 484, 212, 502, 212, AmberBrush);
        DrawCapH(g, 502, 538, 212, "CC2", "22n", WireBrush);
        DrawResistorH(g, 538, 594, 212, "VOL", $"{rg1k:F0}k", AmberBrush);
        DrawJunction(g, 594, 212);
        DrawResistorV(g, 594, 212, yGnd, "RG2", $"{rg2k:F0}k", AmberBrush);
        DrawWire(g, 594, 212, 612, 212, AmberBrush);

        // X2 EL84 Class A Power Pentode
        DrawPentode(g, 646, ySig, "X2", "EL84", tLvl, soa, phase, playing);
        DrawResistorV(g, 646, yB, yB + 42, "RCH", "100 Ω", WireBrush);
        DrawInductorV(g, 646, yB + 42, ySig - 34, "LCH", "20 H", AmberBrush);
        DrawWire(g, 680, ySig - 6, 720, ySig - 6, SafeBrush);
        DrawWire(g, 720, ySig - 6, 720, ySig + 42, SafeBrush);
        DrawBadge(g, 720, ySig + 48, $"G2 +{245.0 * vScale:F0} V", SafeBrush);

        DrawResistorV(g, 646, ySig + 34, yGnd, "RK2", "160 Ω", WireBrush);
        DrawWire(g, 646, 276, 710, 276, TealBrush);
        DrawJunction(g, 646, 276);
        DrawCapV(g, 710, 276, yGnd, "CK2", "47 µF", TealBrush, polarized: true);

        // Output Coupling + 5.2k Load + Cab Filter
        DrawWire(g, 646, ySig - 34, 706, ySig - 34, AmberBrush);
        DrawJunction(g, 646, ySig - 34);
        DrawCapH(g, 706, 750, ySig - 34, "CC3", "22µ", AmberBrush);
        DrawJunction(g, 766, ySig - 34);
        DrawWire(g, 750, ySig - 34, 774, ySig - 34, AmberBrush);
        DrawResistorV(g, 766, ySig - 34, yGnd, "RPRI", "5.2k", AmberBrush);

        bool cabOn = s.EffectiveCabVoicing != SpeakerCabVoicing.BypassFlat;
        Brush cabBrush = cabOn ? TealBrush : DimBrush;
        DrawResistorH(g, 766, 846, ySig - 34, "CAB", TubeAudioEngine.GetCabVoicingShortTag(s.EffectiveCabVoicing), cabBrush);
        DrawJunction(g, 858, ySig - 34);
        DrawCapV(g, 858, ySig - 34, yGnd, "CCAB", cabOn ? "ON" : "OFF", cabBrush, dashed: !cabOn, labelLeft: true);
        DrawWire(g, 846, ySig - 34, 888, ySig - 34, WireBrush);
        DrawOutputPort(g, 894, ySig - 34, "VOX OUT");

        if (res != null)
        {
            DrawBadge(g, 466, 106, $"EL84 Class A: {res.PlateVolts:F0} V · {res.PlateCurrentMa:F1} mA · {res.PlateWatts:F1} W / 12 W", AmberBrush);
            DrawBadge(g, 690, 406, $"Top-Boost · T{s.TreblePercent:F0} B{s.BassPercent:F0} · THD {res.ThdPercent:F1}%", TealBrush);
        }

        double sigLvl = playing ? Math.Max(0.25, tLvl) : 0.18;
        DrawAnimatedSignalPath(g, new[] { new Point(60, ySig), new Point(150, ySig) }, phase, playing ? Math.Max(0.25, dLvl) : 0.18, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(180, 178), new Point(258, 178) }, phase, sigLvl, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(288, 210), new Point(288, 220), new Point(344, 220) }, phase, sigLvl, AmberBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(484, 212), new Point(612, 212) }, phase, sigLvl, AmberBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(646, ySig - 34), new Point(886, ySig - 34) }, phase, sigLvl, AmberBrush);
    }

    // -------------------------------------------------------------------------
    // 8. American Blackface 6L6GC Clean / Blues Push-Pull (ECC83 -> Scoop EQ -> ECC81 LTP -> 6L6GC PP)
    // -------------------------------------------------------------------------
    private static void DrawBlackface6L6Clean(
        Canvas g, StudioSettings s, StudioSimulationResult? res,
        double dLvl, double tLvl, double soa, double phase, bool playing)
    {
        double vScale = Math.Clamp(s.VariacPercent / 100.0, 0.50, 1.15);
        string bPlus = $"+{410.0 * vScale:F0} V B+";
        DrawHeaderBanner(g, "American Blackface 6L6GC Clean / Blues — ECC83 → Scoop EQ → ECC81 LTP → 6L6GC PP", bPlus);

        double yB = 64, yGnd = 382, yTop = 158, yBot = 282;
        DrawRail(g, 146, 750, yB, bPlus);
        DrawGroundRail(g, 54, 868, yGnd);

        // X1 ECC83 Input Stage
        DrawInputPort(g, 54, 220, $"{s.DriveMv:F0} mV");
        DrawResistorH(g, 72, 126, 220, "RS", "34k", WireBrush);
        DrawWire(g, 126, 220, 134, 220, WireBrush);
        DrawTriode(g, 164, 220, "X1", "ECC83", dLvl, 0.14, phase, playing);
        DrawResistorV(g, 164, yB, 190, "RP1", "100k", WireBrush);
        DrawResistorV(g, 164, 250, yGnd, "RK1", "1.5k", WireBrush);
        Brush ck1Brush = s.CathodeBypassEnabled ? TealBrush : DimBrush;
        DrawWire(g, 164, 268, 208, 268, ck1Brush, dashed: !s.CathodeBypassEnabled);
        DrawJunction(g, 164, 268);
        DrawCapV(g, 208, 268, yGnd, "CK1", s.CathodeBypassEnabled ? "25µ" : "OFF", ck1Brush, polarized: true, dashed: !s.CathodeBypassEnabled);

        // Blackface Scoop EQ -> ECC81 Long-Tailed Pair Phase Inverter
        DrawWire(g, 164, 190, 232, 190, AmberBrush);
        DrawJunction(g, 164, 190);
        DrawWire(g, 232, 190, 232, 220, AmberBrush);
        DrawBlock(g, 232, 184, 118, 72, "BLACKFACE EQ", $"B{s.BassPercent:F0} M{s.MidPercent:F0} T{s.TreblePercent:F0}", AmberBrush);
        AddText(g, "250p/100n/47n", 242, 232, InkMuted, 9.0, bold: true);

        DrawWire(g, 350, 220, 372, 220, TealBrush);
        DrawBlock(g, 372, 182, 112, 76, "ECC81 LTP", "+A  /  −B", TealBrush);
        AddText(g, $"Vol: {s.GainPercent:F0}%", 382, 234, AmberBrush, 9.4, bold: true);

        // Phase drive lines into matched 6L6GC Push-Pull pair
        DrawWire(g, 484, 198, 514, 198, TealBrush);
        DrawWire(g, 514, 198, 514, yTop + 4, TealBrush);
        DrawWire(g, 514, yTop + 4, 540, yTop + 4, TealBrush);

        DrawWire(g, 484, 242, 514, 242, AmberBrush);
        DrawWire(g, 514, 242, 514, yBot + 4, AmberBrush);
        DrawWire(g, 514, yBot + 4, 540, yBot + 4, AmberBrush);

        // Matched 6L6GC Push-Pull Beam Tetrodes
        DrawPentode(g, 574, yTop, "X3", "6L6GC (A)", tLvl, soa, phase, playing);
        DrawPentode(g, 574, yBot, "X4", "6L6GC (B)", tLvl, soa, phase + 0.5, playing);

        // Screen Grid G2 +370 V (centered cleanly between X3/X4 labels and CC1/CC2!)
        DrawWire(g, 608, yTop - 6, 666, yTop - 6, SafeBrush);
        DrawWire(g, 608, yBot - 6, 666, yBot - 6, SafeBrush);
        DrawWire(g, 666, yTop - 6, 666, yBot - 6, SafeBrush);
        DrawBadge(g, 666, 204, $"G2 +{370.0 * vScale:F0} V", SafeBrush);

        // Shared Cathode Bias RKOUT / CKOUT
        DrawWire(g, 574, yTop + 34, 528, yTop + 34, WireBrush);
        DrawWire(g, 528, yTop + 34, 528, yBot + 34, WireBrush);
        DrawWire(g, 528, yBot + 34, 574, yBot + 34, WireBrush);
        DrawJunction(g, 574, yBot + 34);
        DrawResistorV(g, 574, yBot + 34, yGnd, "RKOUT", "260 Ω", WireBrush);
        DrawWire(g, 574, 330, 626, 330, TealBrush);
        DrawJunction(g, 574, 330);
        DrawCapV(g, 626, 330, yGnd, "CKOUT", "470 µF", TealBrush, polarized: true);

        // Choke + Coupling Caps -> Output Transformer & Cab
        DrawInductorV(g, 574, yB, yTop - 34, "LCH1", "20 H", WireBrush);
        DrawWire(g, 574, yTop - 34, 686, yTop - 34, TealBrush);
        DrawJunction(g, 574, yTop - 34);
        DrawCapH(g, 686, 728, yTop - 34, "CC1", "22µ", TealBrush);
        DrawWire(g, 728, yTop - 34, 738, yTop - 34, TealBrush);
        DrawWire(g, 738, yTop - 34, 738, 194, TealBrush);

        DrawWire(g, 574, yBot - 34, 686, yBot - 34, AmberBrush);
        DrawCapH(g, 686, 728, yBot - 34, "CC2", "22µ", AmberBrush);
        DrawWire(g, 728, yBot - 34, 738, yBot - 34, AmberBrush);
        DrawWire(g, 738, yBot - 34, 738, 246, AmberBrush);

        DrawBlock(g, 738, 182, 110, 76, "PP OT + CAB", TubeAudioEngine.GetCabVoicingShortTag(s.EffectiveCabVoicing), AmberBrush);
        DrawWire(g, 848, 220, 886, 220, WireBrush);
        DrawOutputPort(g, 892, 220, "TWIN OUT");

        if (res != null)
        {
            DrawBadge(g, 355, 110, $"6L6GC Each: {res.PlateVolts:F0} V · {res.PlateCurrentMa:F1} mA · {res.PlateWatts:F1} W", TealBrush);
            DrawBadge(g, 690, 406, $"American Push-Pull · THD {res.ThdPercent:F2}%", AmberBrush);
        }

        double sigLvl = playing ? Math.Max(0.25, tLvl) : 0.18;
        DrawAnimatedSignalPath(g, new[] { new Point(62, 220), new Point(134, 220) }, phase, playing ? Math.Max(0.25, dLvl) : 0.18, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(164, 190), new Point(232, 190) }, phase, sigLvl, AmberBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(484, 198), new Point(514, 198), new Point(514, yTop + 4), new Point(540, yTop + 4) }, phase, sigLvl, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(574, yTop - 34), new Point(738, yTop - 34), new Point(738, 194) }, phase, sigLvl, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(484, 242), new Point(514, 242), new Point(514, yBot + 4), new Point(540, yBot + 4) }, phase + 0.5, sigLvl, AmberBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(574, yBot - 34), new Point(738, yBot - 34), new Point(738, 246) }, phase + 0.5, sigLvl, AmberBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(848, 220), new Point(884, 220) }, phase, sigLvl, AmberBrush);
    }

    // -------------------------------------------------------------------------
    // 9. ECC82 (12AU7) Studio Mastering Console Warmer + Passive Baxandall EQ
    // -------------------------------------------------------------------------
    private static void DrawEcc82StudioConsole(
        Canvas g, StudioSettings s, StudioSimulationResult? res,
        double dLvl, double tLvl, double soa, double phase, bool playing)
    {
        double vScale = Math.Clamp(s.VariacPercent / 100.0, 0.50, 1.15);
        string bPlus = $"+{260.0 * vScale:F0} V B+";
        DrawHeaderBanner(g, "ECC82 (12AU7) Studio Mastering Console Warmer — Passive Baxandall Bass / Treble EQ", bPlus);

        double yB = 68, yGnd = 374, ySig = 212;
        DrawRail(g, 232, 745, yB, bPlus);
        DrawGroundRail(g, 62, 862, yGnd);

        // Input Gain Divider -> X1 ECC82 #1
        double gainA = Math.Clamp(s.GainPercent / 100.0, 0.10, 0.95);
        double rg1k = Math.Max(2, (1.0 - gainA) * 100);
        double rg2k = Math.Max(5, gainA * 100);
        DrawInputPort(g, 62, ySig, $"{s.DriveMv:F0} mV");
        DrawResistorH(g, 80, 146, ySig, "RGAIN1", $"{rg1k:F0}k", AmberBrush);
        DrawWire(g, 146, ySig, 206, ySig, WireBrush);
        DrawJunction(g, 162, ySig);
        DrawResistorV(g, 162, ySig, yGnd, "RGAIN2", $"{rg2k:F0}k", AmberBrush);

        DrawTriode(g, 236, ySig, "X1", "ECC82 #1", dLvl, soa, phase, playing);
        DrawResistorV(g, 236, yB, 180, "RP1", "22k", WireBrush);
        DrawResistorV(g, 236, 244, yGnd, "RK1", "820 Ω", WireBrush);
        Brush ck1Brush = s.CathodeBypassEnabled ? TealBrush : DimBrush;
        DrawWire(g, 236, 260, 300, 260, ck1Brush, dashed: !s.CathodeBypassEnabled);
        DrawJunction(g, 236, 260);
        DrawCapV(g, 300, 260, yGnd, "CK1", s.CathodeBypassEnabled ? "100µF" : "NFB", ck1Brush, polarized: true, dashed: !s.CathodeBypassEnabled);

        // Passive Baxandall Dual-Branch Bass/Treble Shelving EQ
        DrawWire(g, 236, 180, 312, 180, WireBrush);
        DrawJunction(g, 236, 180);
        DrawCapH(g, 312, 366, 180, "CC1", "1 µF", WireBrush);
        DrawWire(g, 366, 180, 384, 180, TealBrush);
        DrawJunction(g, 384, 180);

        // Top Branch: Bass Shelf (47n + 100k pot)
        DrawWire(g, 384, 180, 384, 146, AmberBrush);
        DrawBlock(g, 384, 126, 168, 42, "BASS SHELF (47n)", $"Level: {s.BassPercent:F0}% (±12 dB)", AmberBrush);
        DrawWire(g, 552, 146, 588, 146, AmberBrush);
        DrawWire(g, 588, 146, 588, 180, AmberBrush);

        // Bottom Branch: Treble Shelf (1n + 100k pot)
        DrawWire(g, 384, 180, 384, 232, TealBrush);
        DrawBlock(g, 384, 212, 168, 42, "TREBLE SHELF (1n)", $"Level: {s.TreblePercent:F0}% (±12 dB)", TealBrush);
        DrawWire(g, 552, 232, 588, 232, TealBrush);
        DrawWire(g, 588, 232, 588, 180, TealBrush);

        // Sum into X2 ECC82 #2 Makeup Stage
        DrawJunction(g, 588, 180);
        DrawWire(g, 588, 180, 616, 180, WireBrush);
        DrawWire(g, 616, 180, 616, ySig, WireBrush);
        DrawWire(g, 616, ySig, 638, ySig, WireBrush);
        DrawJunction(g, 602, 180);
        DrawResistorV(g, 602, 180, yGnd, "RG2", "1 MΩ", WireBrush);

        DrawTriode(g, 668, ySig, "X2", "ECC82 #2", tLvl, soa, phase, playing);
        DrawResistorV(g, 668, yB, 180, "RP2", "22k", WireBrush);
        DrawResistorV(g, 668, 244, yGnd, "RK2", "820 Ω", WireBrush);
        DrawWire(g, 668, 260, 732, 260, TealBrush);
        DrawJunction(g, 668, 260);
        DrawCapV(g, 732, 260, yGnd, "CK2", "100µF", TealBrush, polarized: true);

        // Console Output
        DrawWire(g, 668, 180, 748, 180, WireBrush);
        DrawJunction(g, 668, 180);
        DrawCapH(g, 748, 804, 180, "CC2", "2.2 µF", AmberBrush);
        DrawWire(g, 804, 180, 882, 180, WireBrush);
        DrawJunction(g, 836, 180);
        DrawResistorV(g, 836, 180, yGnd, "RLOAD", "100k", WireBrush);
        DrawOutputPort(g, 888, 180, "BUS OUT");

        DrawBadge(g, 690, 406, "Baxandall Console EQ · Warm Low-µ ECC82 H2", TealBrush);
        if (res != null)
        {
            DrawBadge(g, 466, 94, $"ECC82: {res.PlateVolts:F0} V · {res.PlateCurrentMa:F1} mA · {res.PlateWatts:F2} W · THD {res.ThdPercent:F2}%", AmberBrush);
        }

        double sigLvl = playing ? Math.Max(0.25, tLvl) : 0.18;
        DrawAnimatedSignalPath(g, new[] { new Point(68, ySig), new Point(206, ySig) }, phase, playing ? Math.Max(0.25, dLvl) : 0.18, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(236, 180), new Point(384, 180) }, phase, sigLvl, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(588, 180), new Point(616, 180), new Point(616, ySig), new Point(638, ySig) }, phase, sigLvl, AmberBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(668, 180), new Point(880, 180) }, phase, sigLvl, AmberBrush);
    }

    // -------------------------------------------------------------------------
    // 10. ECC88 (6DJ8) SRPP Totem-Pole OTL Audiophile Headphone Stage (300 Ohm)
    // -------------------------------------------------------------------------
    private static void DrawEcc88SrppHeadphone(
        Canvas g, StudioSettings s, StudioSimulationResult? res,
        double dLvl, double tLvl, double soa, double phase, bool playing)
    {
        double vScale = Math.Clamp(s.VariacPercent / 100.0, 0.50, 1.15);
        string bPlus = $"+{200.0 * vScale:F0} V B+";
        DrawHeaderBanner(g, "ECC88 (6DJ8) SRPP Totem-Pole OTL Headphone Amp — Direct 300 Ω Class A Drive!", bPlus);

        double yB = 64, yGnd = 376, yBot = 282, yTop = 148;
        DrawRail(g, 410, 740, yB, bPlus);
        DrawGroundRail(g, 100, 795, yGnd);

        // Input Gain Pot -> Lower X1 ECC88 Grid
        double gainA = Math.Clamp(s.GainPercent / 100.0, 0.10, 1.0);
        double rg1k = Math.Max(1, (1.0 - gainA) * 50);
        double rg2k = Math.Max(5, gainA * 50);
        DrawInputPort(g, 100, yBot, $"{s.DriveMv:F0} mV");
        DrawResistorH(g, 120, 232, yBot, "RGAIN1", $"{rg1k:F0}k", AmberBrush);
        DrawJunction(g, 260, yBot);
        DrawResistorV(g, 260, yBot, yGnd, "RGAIN2", $"{rg2k:F0}k", AmberBrush);
        DrawWire(g, 232, yBot, 418, yBot, WireBrush);

        // Stacked Totem-Pole Dual ECC88!
        DrawWire(g, 450, yB, 450, yTop - 30, RailBrush);
        DrawJunction(g, 450, yB);
        DrawTriode(g, 450, yTop, "X2", "ECC88 (Top)", tLvl, soa, phase + 0.5, playing);
        DrawResistorV(g, 450, yTop + 30, yBot - 30, "RK2", "220 Ω", TealBrush);
        DrawTriode(g, 450, yBot, "X1", "ECC88 (Bot)", tLvl, soa, phase, playing);

        // Active SRPP Current-Sensing Loop: X1 Plate (p1) feeds X2 Grid (g2)!
        double yP1 = yBot - 32;
        DrawJunction(g, 450, yP1);
        DrawWire(g, 450, yP1, 384, yP1, TealBrush);
        DrawWire(g, 384, yP1, 384, yTop, TealBrush);
        DrawWire(g, 384, yTop, 420, yTop, TealBrush);
        AddText(g, "SRPP Sense", 308, 198, TealBrush, 9.5, bold: true);

        // Lower Cathode Bias RK1 + toggleable CK1
        DrawResistorV(g, 450, yBot + 30, yGnd, "RK1", "220 Ω", WireBrush);
        Brush ck1Brush = s.CathodeBypassEnabled ? TealBrush : DimBrush;
        DrawWire(g, 450, 326, 524, 326, ck1Brush, dashed: !s.CathodeBypassEnabled);
        DrawJunction(g, 450, 326);
        DrawCapV(g, 524, 326, yGnd, "CK1", s.CathodeBypassEnabled ? "100 µF" : "OPEN (NFB)", ck1Brush, polarized: true, dashed: !s.CathodeBypassEnabled);

        // Low-Impedance OTL Output from Top Cathode k2 -> 100 uF -> 300 Ohm Headphones!
        double yOut = yTop + 36;
        DrawJunction(g, 450, yOut);
        DrawWire(g, 450, yOut, 578, yOut, AmberBrush);
        DrawCapH(g, 578, 650, yOut, "COUT", "100 µF", AmberBrush);
        DrawWire(g, 650, yOut, 786, yOut, AmberBrush);
        DrawJunction(g, 718, yOut);
        DrawResistorV(g, 718, yOut, yGnd, "HP LOAD", "300 Ω", AmberBrush);
        DrawOutputPort(g, 792, yOut, "PHONES OUT");

        if (res != null)
        {
            DrawBadge(g, 240, 118, $"ECC88 Each: {res.PlateVolts:F0} V · {res.PlateCurrentMa:F1} mA · {res.PlateWatts:F2} W", TealBrush);
            DrawBadge(g, 690, 406, $"OTL SRPP · 300 Ω Direct · THD {res.ThdPercent:F3}%", AmberBrush);
        }

        double sigLvl = playing ? Math.Max(0.25, tLvl) : 0.18;
        DrawAnimatedSignalPath(g, new[] { new Point(108, yBot), new Point(418, yBot) }, phase, playing ? Math.Max(0.25, dLvl) : 0.18, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(450, yP1), new Point(384, yP1), new Point(384, yTop), new Point(418, yTop) }, phase, sigLvl, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(450, yOut), new Point(784, yOut) }, phase, sigLvl, AmberBrush);
    }

    // -------------------------------------------------------------------------
    // 11. KT88 43% Ultra-Linear HiFi Power Amp (6SN7GT -> Matched KT88 UL Push-Pull)
    // -------------------------------------------------------------------------
    private static void DrawKt88UltralinearHifi(
        Canvas g, StudioSettings s, StudioSimulationResult? res,
        double dLvl, double tLvl, double soa, double phase, bool playing)
    {
        double vScale = Math.Clamp(s.VariacPercent / 100.0, 0.50, 1.15);
        string bPlus = $"+{430.0 * vScale:F0} V B+";
        DrawHeaderBanner(g, "6SN7GT Driver + Matched KT88 43% Ultra-Linear Push-Pull — Triode Warmth + Pentode Power!", bPlus);

        double yB = 64, yGnd = 382, yTop = 158, yBot = 282;
        DrawRail(g, 148, 760, yB, bPlus);
        DrawGroundRail(g, 54, 868, yGnd);

        // X0 Octal 6SN7GT Input / Driver Stage
        DrawInputPort(g, 54, 220, $"{s.DriveMv:F0} mV");
        DrawResistorH(g, 72, 128, 220, "RS", "10k", WireBrush);
        DrawTriode(g, 162, 220, "X0", "6SN7GT", dLvl, 0.20, phase, playing);
        DrawResistorV(g, 162, yB, 190, "RP0", "47k", WireBrush);
        DrawResistorV(g, 162, 250, yGnd, "RK0", "1.2k", WireBrush);
        Brush ck0Brush = s.CathodeBypassEnabled ? TealBrush : DimBrush;
        DrawWire(g, 162, 268, 210, 268, ck0Brush, dashed: !s.CathodeBypassEnabled);
        DrawJunction(g, 162, 268);
        DrawCapV(g, 210, 268, yGnd, "CK0", s.CathodeBypassEnabled ? "47µ" : "OFF", ck0Brush, polarized: true, dashed: !s.CathodeBypassEnabled);

        // Coupling Cap -> Phase Splitter
        DrawWire(g, 162, 190, 240, 190, WireBrush);
        DrawJunction(g, 162, 190);
        DrawCapH(g, 240, 286, 190, "CC0", "470n", WireBrush);
        DrawWire(g, 286, 190, 298, 190, WireBrush);
        DrawWire(g, 298, 190, 298, 220, WireBrush);
        DrawBlock(g, 298, 184, 114, 72, "PHASE SPLIT", "+A  /  −B", TealBrush);
        AddText(g, $"Drive: {s.GainPercent:F0}%", 308, 232, AmberBrush, 9.4, bold: true);

        // Phase drive wires to matched KT88 pair
        DrawWire(g, 412, 198, 444, 198, TealBrush);
        DrawWire(g, 444, 198, 444, yTop + 4, TealBrush);
        DrawWire(g, 444, yTop + 4, 478, yTop + 4, TealBrush);

        DrawWire(g, 412, 242, 444, 242, AmberBrush);
        DrawWire(g, 444, 242, 444, yBot + 4, AmberBrush);
        DrawWire(g, 444, yBot + 4, 478, yBot + 4, AmberBrush);

        // Matched KT88 Power Tetrodes with 43% Ultra-Linear Screen Feedback Taps!
        DrawPentode(g, 512, yTop, "X1", "KT88 (Top)", tLvl, soa, phase, playing);
        DrawPentode(g, 512, yBot, "X2", "KT88 (Bot)", tLvl, soa, phase + 0.5, playing);

        // 43% Ultra-Linear Screen Tap Feedback Loops (Plate AC -> 43% -> Screen G2!)
        DrawWire(g, 546, yTop - 6, 588, yTop - 6, SafeBrush);
        DrawWire(g, 588, yTop - 6, 588, yTop - 34, SafeBrush, dashed: true);
        DrawJunction(g, 588, yTop - 34);

        DrawWire(g, 546, yBot - 6, 588, yBot - 6, SafeBrush);
        DrawWire(g, 588, yBot - 6, 588, yBot - 34, SafeBrush, dashed: true);
        DrawJunction(g, 588, yBot - 34);
        DrawBadge(g, 588, 220, "43% UL TAP", SafeBrush);

        // Shared Cathode Bias RKOUT / CKOUT
        DrawWire(g, 512, yTop + 34, 464, yTop + 34, WireBrush);
        DrawWire(g, 464, yTop + 34, 464, yBot + 34, WireBrush);
        DrawWire(g, 464, yBot + 34, 512, yBot + 34, WireBrush);
        DrawJunction(g, 512, yBot + 34);
        DrawResistorV(g, 512, yBot + 34, yGnd, "RKOUT", "390 Ω", WireBrush);
        DrawWire(g, 512, 330, 566, 330, TealBrush);
        DrawJunction(g, 512, 330);
        DrawCapV(g, 566, 330, yGnd, "CKOUT", "470 µF", TealBrush, polarized: true);

        // Parafeed Choke + Coupling -> UL Push-Pull Output Transformer
        DrawInductorV(g, 512, yB, yTop - 34, "LCH1", "20 H", WireBrush);
        DrawWire(g, 512, yTop - 34, 650, yTop - 34, TealBrush);
        DrawJunction(g, 512, yTop - 34);
        DrawCapH(g, 650, 700, yTop - 34, "CC1", "22µ", TealBrush);
        DrawWire(g, 700, yTop - 34, 720, yTop - 34, TealBrush);
        DrawWire(g, 720, yTop - 34, 720, 194, TealBrush);

        DrawWire(g, 512, yBot - 34, 650, yBot - 34, AmberBrush);
        DrawCapH(g, 650, 700, yBot - 34, "CC2", "22µ", AmberBrush);
        DrawWire(g, 700, yBot - 34, 720, yBot - 34, AmberBrush);
        DrawWire(g, 720, yBot - 34, 720, 246, AmberBrush);

        DrawBlock(g, 720, 182, 122, 76, "UL PUSH-PULL", "IA − IB  (43% UL)", AmberBrush);
        DrawWire(g, 842, 220, 884, 220, WireBrush);
        DrawOutputPort(g, 890, 220, "HIFI OUT");

        if (res != null)
        {
            double h2 = res.Harmonics.FirstOrDefault(b => b.Number == 2)?.Percent ?? 0;
            DrawBadge(g, 340, 108, $"KT88 UL Each: {res.PlateVolts:F0} V · {res.PlateCurrentMa:F1} mA · {res.PlateWatts:F1} W", TealBrush);
            DrawBadge(g, 690, 406, $"43% UL Feedback · THD {res.ThdPercent:F2}% · H2 {h2:F3}%", SafeBrush);
        }

        double sigLvl = playing ? Math.Max(0.25, tLvl) : 0.18;
        DrawAnimatedSignalPath(g, new[] { new Point(62, 220), new Point(132, 220) }, phase, playing ? Math.Max(0.25, dLvl) : 0.18, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(162, 190), new Point(298, 190) }, phase, sigLvl, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(412, 198), new Point(444, 198), new Point(444, yTop + 4), new Point(478, yTop + 4) }, phase, sigLvl, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(512, yTop - 34), new Point(720, yTop - 34), new Point(720, 194) }, phase, sigLvl, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(412, 242), new Point(444, 242), new Point(444, yBot + 4), new Point(478, yBot + 4) }, phase + 0.5, sigLvl, AmberBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(512, yBot - 34), new Point(720, yBot - 34), new Point(720, 246) }, phase + 0.5, sigLvl, AmberBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(842, 220), new Point(882, 220) }, phase, sigLvl, AmberBrush);
    }

    // -------------------------------------------------------------------------
    // 12. SLO 4-Stage Cascaded ECC83 High-Gain Metal (39k Cold Clipper + 12BH7A CF)
    // -------------------------------------------------------------------------
    private static void DrawHighGainSloMetal(
        Canvas g, StudioSettings s, StudioSimulationResult? res,
        double dLvl, double tLvl, double soa, double phase, bool playing)
    {
        double vB = 300.0 * Math.Clamp(s.VariacPercent / 100.0, 0.50, 1.15);
        DrawHeaderBanner(g, "SLO 4-Stage Cascaded High-Gain Metal — 39 kΩ Cold Clipper + 12BH7A Follower + FMV", $"+{vB:F0} V B+");

        double yB = 64, yGnd = 376, ySig = 205;
        DrawRail(g, 148, 845, yB, $"+{vB:F0} V B+");
        DrawGroundRail(g, 52, 872, yGnd);

        // Input -> X1 ECC83
        DrawInputPort(g, 52, ySig, $"{s.DriveMv:F0} mV");
        DrawResistorH(g, 68, 120, ySig, "RS", "10k", WireBrush);
        DrawWire(g, 120, ySig, 134, ySig, WireBrush);
        DrawTriode(g, 164, ySig, "X1", "ECC83", dLvl, 0.14, phase, playing);
        DrawResistorV(g, 164, yB, 175, "RP1", "100k", WireBrush);
        DrawResistorV(g, 164, 235, yGnd, "RK1", "1.5k", WireBrush);

        // Gain Pot + Bright Cap -> X2 ECC83
        DrawWire(g, 164, 175, 224, 175, AmberBrush);
        DrawJunction(g, 164, 175);
        DrawBlock(g, 224, 152, 96, 46, "GAIN + BRT", $"{s.GainPercent:F0}%{(s.BrightCapEnabled ? " · 470p" : "")}", AmberBrush);
        DrawWire(g, 320, 175, 330, 175, AmberBrush);
        DrawWire(g, 330, 175, 330, ySig, AmberBrush);
        DrawWire(g, 330, ySig, 342, ySig, AmberBrush);

        DrawTriode(g, 372, ySig, "X2", "ECC83 OD", tLvl, soa, phase, playing);
        DrawResistorV(g, 372, yB, 175, "RP2", "100k", WireBrush);
        DrawResistorV(g, 372, 235, yGnd, "RK2", s.CathodeBypassEnabled ? "1.8k/1µ" : "1.8k", s.CathodeBypassEnabled ? TealBrush : WireBrush);

        // Stage 3: Iconic 39 kOhm Cold-Clipper ECC83!
        DrawWire(g, 372, 175, 434, 175, WireBrush);
        DrawJunction(g, 372, 175);
        DrawCapH(g, 434, 480, 175, "CC2", "22n", WireBrush);
        DrawWire(g, 480, 175, 496, 175, WireBrush);
        DrawWire(g, 496, 175, 496, ySig, WireBrush);
        DrawWire(g, 496, ySig, 506, ySig, WireBrush);

        DrawTriode(g, 536, ySig, "X3", "COLD CLIP", tLvl, 0.08, phase, playing);
        DrawResistorV(g, 536, yB, 175, "RP3", "100k", WireBrush);
        DrawResistorV(g, 536, 235, yGnd, "RK3", "39 kΩ!", DangerBrush);

        // Stage 4: Direct-Coupled 12BH7A CF -> FMV Tone Stack -> Cab
        DrawWire(g, 536, 175, 620, 175, TealBrush);
        DrawJunction(g, 536, 175);
        DrawTriode(g, 650, 175, "", "", tLvl, 0.14, phase, playing);
        AddText(g, "X4 12BH7A", 656, 118, AmberBrush, 9.5, bold: true);
        DrawWire(g, 650, yB, 650, 145, RailBrush);
        DrawJunction(g, 650, yB);
        DrawResistorV(g, 650, 205, yGnd, "RK4", "100k", WireBrush);

        DrawWire(g, 650, 218, 702, 218, AmberBrush);
        DrawJunction(g, 650, 218);
        DrawBlock(g, 702, 174, 146, 86, "FMV + CAB", $"B{s.BassPercent:F0} M{s.MidPercent:F0} T{s.TreblePercent:F0}", AmberBrush);
        AddText(g, TubeAudioEngine.GetCabVoicingShortTag(s.EffectiveCabVoicing), 712, 224, TealBrush, 9.5, bold: true);
        DrawWire(g, 848, 212, 886, 212, WireBrush);
        DrawOutputPort(g, 892, 212, "METAL OUT");

        if (res != null)
        {
            DrawBadge(g, 692, 406, $"4-Stage Cold-Clip · Vp2={res.PlateVolts:F0} V · THD {res.ThdPercent:F1}%", DangerBrush);
        }

        double sigLvl = playing ? Math.Max(0.25, tLvl) : 0.18;
        DrawAnimatedSignalPath(g, new[] { new Point(60, ySig), new Point(134, ySig) }, phase, playing ? Math.Max(0.25, dLvl) : 0.18, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(164, 175), new Point(224, 175) }, phase, sigLvl, AmberBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(372, 175), new Point(496, 175), new Point(496, ySig), new Point(506, ySig) }, phase, sigLvl, DangerBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(536, 175), new Point(620, 175) }, phase, sigLvl, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(650, 218), new Point(702, 218) }, phase, sigLvl, AmberBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(848, 212), new Point(884, 212) }, phase, sigLvl, AmberBrush);
    }

    // -------------------------------------------------------------------------
    // 13. 5F6-A Tweed Bassman (ECC83 -> 12BH7A CF -> Tweed 56k Stack -> 6L6GC PP)
    // -------------------------------------------------------------------------
    private static void DrawTweedBassman5F6A(
        Canvas g, StudioSettings s, StudioSimulationResult? res,
        double dLvl, double tLvl, double soa, double phase, bool playing)
    {
        double vB = 410.0 * Math.Clamp(s.VariacPercent / 100.0, 0.50, 1.15);
        DrawHeaderBanner(g, "5F6-A Tweed Bassman — Dual ECC83 → 12BH7A CF → Tweed 56k Stack → Matched 6L6GC PP", $"+{vB:F0} V B+");

        double yB = 64, yGnd = 382, yTop = 158, yBot = 282;
        DrawRail(g, 146, 750, yB, $"+{vB:F0} V B+");
        DrawGroundRail(g, 54, 868, yGnd);

        DrawInputPort(g, 54, 220, $"{s.DriveMv:F0} mV");
        DrawResistorH(g, 72, 126, 220, "RS", "34k", WireBrush);
        DrawTriode(g, 162, 220, "X1/X2", "2×ECC83", dLvl, 0.16, phase, playing);
        DrawResistorV(g, 162, yB, 190, "RP1/2", "100k", WireBrush);
        DrawResistorV(g, 162, 250, yGnd, "RK1", s.CathodeBypassEnabled ? "820/25µ" : "820 Ω", s.CathodeBypassEnabled ? TealBrush : WireBrush);

        DrawWire(g, 162, 190, 232, 190, AmberBrush);
        DrawJunction(g, 162, 190);
        DrawWire(g, 232, 190, 232, 220, AmberBrush);
        DrawBlock(g, 232, 182, 124, 76, "CF + 5F6A EQ", $"B{s.BassPercent:F0} M{s.MidPercent:F0} T{s.TreblePercent:F0}", AmberBrush);
        AddText(g, $"56k/250p · V{s.GainPercent:F0}%", 240, 234, InkMuted, 9.0, bold: true);

        DrawWire(g, 356, 220, 382, 220, TealBrush);
        DrawBlock(g, 382, 184, 102, 72, "PHASE SPLIT", "+A  /  −B", TealBrush);

        DrawWire(g, 484, 198, 514, 198, TealBrush);
        DrawWire(g, 514, 198, 514, yTop + 4, TealBrush);
        DrawWire(g, 514, yTop + 4, 540, yTop + 4, TealBrush);
        DrawWire(g, 484, 242, 514, 242, AmberBrush);
        DrawWire(g, 514, 242, 514, yBot + 4, AmberBrush);
        DrawWire(g, 514, yBot + 4, 540, yBot + 4, AmberBrush);

        DrawPentode(g, 574, yTop, "X3", "6L6GC (A)", tLvl, soa, phase, playing);
        DrawPentode(g, 574, yBot, "X4", "6L6GC (B)", tLvl, soa, phase + 0.5, playing);
        DrawInductorV(g, 574, yB, yTop - 34, "LCH1", "20 H", WireBrush);
        DrawResistorV(g, 574, yBot + 34, yGnd, "RKOUT", "260 Ω", WireBrush);

        DrawWire(g, 574, yTop - 34, 738, yTop - 34, TealBrush);
        DrawWire(g, 738, yTop - 34, 738, 194, TealBrush);
        DrawWire(g, 574, yBot - 34, 738, yBot - 34, AmberBrush);
        DrawWire(g, 738, yBot - 34, 738, 246, AmberBrush);

        DrawBlock(g, 738, 182, 110, 76, "TWEED OT", TubeAudioEngine.GetCabVoicingShortTag(s.EffectiveCabVoicing), AmberBrush);
        DrawWire(g, 848, 220, 886, 220, WireBrush);
        DrawOutputPort(g, 892, 220, "5F6A OUT");

        if (res != null)
        {
            DrawBadge(g, 690, 406, $"6L6GC Tweed PP: {res.PlateVolts:F0} V · {res.PlateWatts:F1} W · THD {res.ThdPercent:F1}%", AmberBrush);
        }

        double sigLvl = playing ? Math.Max(0.25, tLvl) : 0.18;
        DrawAnimatedSignalPath(g, new[] { new Point(62, 220), new Point(132, 220) }, phase, playing ? Math.Max(0.25, dLvl) : 0.18, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(574, yTop - 34), new Point(738, yTop - 34), new Point(738, 194) }, phase, sigLvl, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(574, yBot - 34), new Point(738, yBot - 34), new Point(738, 246) }, phase + 0.5, sigLvl, AmberBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(848, 220), new Point(884, 220) }, phase, sigLvl, AmberBrush);
    }

    // -------------------------------------------------------------------------
    // 14. JTM45 / Plexi 50W Full Power Head (Dual ECC83 -> FMV -> Matched EL34 PP)
    // -------------------------------------------------------------------------
    private static void DrawBritishJtm45El34(
        Canvas g, StudioSettings s, StudioSimulationResult? res,
        double dLvl, double tLvl, double soa, double phase, bool playing)
    {
        double vB = 390.0 * Math.Clamp(s.VariacPercent / 100.0, 0.50, 1.15);
        DrawHeaderBanner(g, "JTM45 / Plexi 50W Full Power Head — Dual ECC83 → FMV Stack → Matched EL34 Push-Pull", $"+{vB:F0} V B+");

        double yB = 64, yGnd = 382, yTop = 158, yBot = 282;
        DrawRail(g, 146, 750, yB, $"+{vB:F0} V B+");
        DrawGroundRail(g, 54, 868, yGnd);

        DrawInputPort(g, 54, 220, $"{s.DriveMv:F0} mV");
        DrawResistorH(g, 72, 126, 220, "RS", "34k", WireBrush);
        DrawTriode(g, 162, 220, "X1/X2", "2×ECC83", dLvl, 0.16, phase, playing);
        DrawResistorV(g, 162, yB, 190, "RP1/2", "100k", WireBrush);
        DrawResistorV(g, 162, 250, yGnd, "RK1", s.CathodeBypassEnabled ? "820/22µ" : "820 Ω", s.CathodeBypassEnabled ? TealBrush : WireBrush);

        DrawWire(g, 162, 190, 232, 190, AmberBrush);
        DrawJunction(g, 162, 190);
        DrawWire(g, 232, 190, 232, 220, AmberBrush);
        DrawBlock(g, 232, 182, 124, 76, "BRITISH FMV", $"B{s.BassPercent:F0} M{s.MidPercent:F0} T{s.TreblePercent:F0}", AmberBrush);
        AddText(g, $"Gain {s.GainPercent:F0}%{(s.BrightCapEnabled ? " BRT" : "")}", 240, 234, TealBrush, 9.2, bold: true);

        DrawWire(g, 356, 220, 382, 220, TealBrush);
        DrawBlock(g, 382, 184, 102, 72, "PHASE SPLIT", "+A  /  −B", TealBrush);

        DrawWire(g, 484, 198, 514, 198, TealBrush);
        DrawWire(g, 514, 198, 514, yTop + 4, TealBrush);
        DrawWire(g, 514, yTop + 4, 540, yTop + 4, TealBrush);
        DrawWire(g, 484, 242, 514, 242, AmberBrush);
        DrawWire(g, 514, 242, 514, yBot + 4, AmberBrush);
        DrawWire(g, 514, yBot + 4, 540, yBot + 4, AmberBrush);

        DrawPentode(g, 574, yTop, "X3", "EL34 (A)", tLvl, soa, phase, playing);
        DrawPentode(g, 574, yBot, "X4", "EL34 (B)", tLvl, soa, phase + 0.5, playing);
        DrawInductorV(g, 574, yB, yTop - 34, "LCH1", "20 H", WireBrush);
        DrawResistorV(g, 574, yBot + 34, yGnd, "RKOUT", "140 Ω", WireBrush);

        DrawWire(g, 574, yTop - 34, 738, yTop - 34, TealBrush);
        DrawWire(g, 738, yTop - 34, 738, 194, TealBrush);
        DrawWire(g, 574, yBot - 34, 738, yBot - 34, AmberBrush);
        DrawWire(g, 738, yBot - 34, 738, 246, AmberBrush);

        DrawBlock(g, 738, 182, 110, 76, "50W EL34 OT", TubeAudioEngine.GetCabVoicingShortTag(s.EffectiveCabVoicing), AmberBrush);
        DrawWire(g, 848, 220, 886, 220, WireBrush);
        DrawOutputPort(g, 892, 220, "PLEXI OUT");

        if (res != null)
        {
            DrawBadge(g, 690, 406, $"EL34 50W PP: {res.PlateVolts:F0} V · {res.PlateWatts:F1} W · THD {res.ThdPercent:F1}%", AmberBrush);
        }

        double sigLvl = playing ? Math.Max(0.25, tLvl) : 0.18;
        DrawAnimatedSignalPath(g, new[] { new Point(62, 220), new Point(132, 220) }, phase, playing ? Math.Max(0.25, dLvl) : 0.18, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(574, yTop - 34), new Point(738, yTop - 34), new Point(738, 194) }, phase, sigLvl, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(574, yBot - 34), new Point(738, yBot - 34), new Point(738, 246) }, phase + 0.5, sigLvl, AmberBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(848, 220), new Point(884, 220) }, phase, sigLvl, AmberBrush);
    }

    // -------------------------------------------------------------------------
    // 15. Boutique Pre-EQ Fusion Lead (ECC83 -> Pre-EQ -> Snubbed OD -> 6L6GC SE)
    // -------------------------------------------------------------------------
    private static void DrawDumbleOverdriveSpecial(
        Canvas g, StudioSettings s, StudioSimulationResult? res,
        double dLvl, double tLvl, double soa, double phase, bool playing)
    {
        double vB = 360.0 * Math.Clamp(s.VariacPercent / 100.0, 0.50, 1.15);
        DrawHeaderBanner(g, "Boutique Pre-EQ Fusion Lead — Pre-Distortion Tone Stack → 180 pF Snubbed ECC83 → 6L6GC SE", $"+{vB:F0} V B+");

        double yB = 66, yGnd = 374, ySig = 212;
        DrawRail(g, 165, 720, yB, $"+{vB:F0} V B+");
        DrawGroundRail(g, 54, 872, yGnd);

        DrawInputPort(g, 54, ySig, $"{s.DriveMv:F0} mV");
        DrawResistorH(g, 72, 128, ySig, "RS", "22k", WireBrush);
        DrawTriode(g, 162, ySig, "X1", "ECC83", dLvl, 0.14, phase, playing);
        DrawResistorV(g, 162, yB, 182, "RP1", "100k", WireBrush);
        DrawResistorV(g, 162, 242, yGnd, "RK1", "1.5k/5µ", WireBrush);

        // Pre-Distortion Tone Stack!
        DrawWire(g, 162, 182, 232, 182, TealBrush);
        DrawJunction(g, 162, 182);
        DrawBlock(g, 232, 152, 140, 68, "PRE-DISTORT EQ", $"B{s.BassPercent:F0} M{s.MidPercent:F0} T{s.TreblePercent:F0}", TealBrush);
        AddText(g, $"OD Drive: {s.GainPercent:F0}%", 242, 198, AmberBrush, 9.4, bold: true);

        // Stage 2: Snubbed ECC83 Overdrive (180p plate-to-grid snubber!)
        DrawWire(g, 372, 186, 404, 186, AmberBrush);
        DrawWire(g, 404, 186, 404, ySig, AmberBrush);
        DrawWire(g, 404, ySig, 424, ySig, AmberBrush);
        DrawTriode(g, 456, ySig, "X2", "ECC83 OD", tLvl, 0.16, phase, playing);
        DrawResistorV(g, 456, yB, 182, "RP2", "100k", WireBrush);
        DrawResistorV(g, 456, 242, yGnd, "RK2", s.CathodeBypassEnabled ? "1.5k/5µ" : "1.5k", s.CathodeBypassEnabled ? TealBrush : WireBrush);
        DrawBadge(g, 562, 136, "CSNUB 180p (P↔G)", SafeBrush);

        // Stage 3: Single-Ended 6L6GC Class A
        DrawWire(g, 456, 182, 540, 182, WireBrush);
        DrawJunction(g, 456, 182);
        DrawCapH(g, 540, 588, 182, "CC2", "47n", WireBrush);
        DrawWire(g, 588, 182, 606, 182, WireBrush);
        DrawWire(g, 606, 182, 606, ySig + 4, WireBrush);
        DrawWire(g, 606, ySig + 4, 634, ySig + 4, WireBrush);

        DrawPentode(g, 668, ySig, "X3", "6L6GC SE", tLvl, soa, phase, playing);
        DrawInductorV(g, 668, yB, ySig - 34, "LCH", "20 H", AmberBrush);
        DrawResistorV(g, 668, ySig + 34, yGnd, "RK3", "470 Ω", WireBrush);

        DrawWire(g, 668, ySig - 34, 756, ySig - 34, AmberBrush);
        DrawJunction(g, 668, ySig - 34);
        DrawBlock(g, 756, 152, 104, 58, "SE OT + CAB", TubeAudioEngine.GetCabVoicingShortTag(s.EffectiveCabVoicing), AmberBrush);
        DrawWire(g, 860, 180, 888, 180, WireBrush);
        DrawOutputPort(g, 894, 180, "LEAD OUT");

        if (res != null)
        {
            DrawBadge(g, 690, 406, $"6L6GC SE: {res.PlateVolts:F0} V · {res.PlateWatts:F1} W · THD {res.ThdPercent:F1}%", AmberBrush);
        }

        double sigLvl = playing ? Math.Max(0.25, tLvl) : 0.18;
        DrawAnimatedSignalPath(g, new[] { new Point(60, ySig), new Point(132, ySig) }, phase, playing ? Math.Max(0.25, dLvl) : 0.18, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(162, 182), new Point(232, 182) }, phase, sigLvl, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(372, 186), new Point(404, 186), new Point(404, ySig), new Point(424, ySig) }, phase, sigLvl, AmberBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(456, 182), new Point(606, 182), new Point(606, ySig + 4), new Point(634, ySig + 4) }, phase, sigLvl, AmberBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(668, ySig - 34), new Point(756, ySig - 34) }, phase, sigLvl, AmberBrush);
    }

    // -------------------------------------------------------------------------
    // 16. 42V Starved-Plate Dual-ECC83 Velcro Tube Fuzz + Tilt/Scoop EQ
    // -------------------------------------------------------------------------
    private static void DrawStarvedPlateTubeFuzz(
        Canvas g, StudioSettings s, StudioSimulationResult? res,
        double dLvl, double tLvl, double soa, double phase, bool playing)
    {
        double vB = 42.0 * Math.Clamp(s.VariacPercent / 100.0, 0.50, 1.15);
        DrawHeaderBanner(g, "Starved-Plate Dual-ECC83 Tube Fuzz — Ultra-Low B+ Velcro Sputter + Tilt/Scoop Stack", $"+{vB:F1} V LOW-B+");

        double yB = 68, yGnd = 374, ySig = 212;
        DrawRail(g, 195, 760, yB, $"+{vB:F1} V STARVED");
        DrawGroundRail(g, 62, 862, yGnd);

        DrawInputPort(g, 62, ySig, $"{s.DriveMv:F0} mV");
        DrawResistorH(g, 80, 146, ySig, "RS", "10k", WireBrush);
        DrawWire(g, 146, ySig, 198, ySig, WireBrush);

        DrawTriode(g, 230, ySig, "X1", "ECC83 (42V)", dLvl, 0.08, phase, playing);
        DrawResistorV(g, 230, yB, 182, "RP1", "100k", DangerBrush);
        DrawResistorV(g, 230, 242, yGnd, "RK1", s.CathodeBypassEnabled ? "1k/22µ" : "1k", s.CathodeBypassEnabled ? TealBrush : WireBrush);

        // Heavy 100k Grid Blocking Fuzz Interstage
        DrawWire(g, 230, 182, 294, 182, AmberBrush);
        DrawJunction(g, 230, 182);
        DrawCapH(g, 294, 344, 182, "CC1", "47n", AmberBrush);
        DrawResistorH(g, 344, 434, 182, "RSTOP2", "100k BLK", DangerBrush);
        DrawWire(g, 434, 182, 448, 182, AmberBrush);
        DrawWire(g, 448, 182, 448, ySig, AmberBrush);
        DrawWire(g, 448, ySig, 466, ySig, AmberBrush);

        DrawTriode(g, 498, ySig, "X2", "ECC83 FUZZ", tLvl, 0.12, phase, playing);
        DrawResistorV(g, 498, yB, 182, "RP2", "100k", DangerBrush);
        DrawResistorV(g, 498, 242, yGnd, "RK2", "820/22µ", WireBrush);

        // Passive Tilt / Big-Muff Scoop Tone Stack
        DrawWire(g, 498, 182, 578, 182, AmberBrush);
        DrawJunction(g, 498, 182);
        DrawCapH(g, 578, 628, 182, "CC2", "47n", WireBrush);
        DrawBlock(g, 628, 148, 196, 86, "FUZZ TILT / SCOOP", $"B{s.BassPercent:F0} M{s.MidPercent:F0} T{s.TreblePercent:F0}", DangerBrush);
        AddText(g, $"Fuzz {s.GainPercent:F0}% · {TubeAudioEngine.GetCabVoicingShortTag(s.EffectiveCabVoicing)}", 638, 204, AmberBrush, 9.4, bold: true);
        DrawWire(g, 824, 190, 880, 190, WireBrush);
        DrawOutputPort(g, 886, 190, "FUZZ OUT");

        if (res != null)
        {
            DrawBadge(g, 690, 406, $"Starved Vp={res.PlateVolts:F1} V · {res.PlateCurrentMa:F2} mA · THD {res.ThdPercent:F1}%", DangerBrush);
        }

        double sigLvl = playing ? Math.Max(0.25, tLvl) : 0.18;
        DrawAnimatedSignalPath(g, new[] { new Point(68, ySig), new Point(198, ySig) }, phase, playing ? Math.Max(0.25, dLvl) : 0.18, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(230, 182), new Point(448, 182), new Point(448, ySig), new Point(466, ySig) }, phase, sigLvl, DangerBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(498, 182), new Point(628, 182) }, phase, sigLvl, AmberBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(824, 190), new Point(878, 190) }, phase, sigLvl, DangerBrush);
    }

    // -------------------------------------------------------------------------
    // 17. SVT All-Tube Bass Rig (ECC83 -> Deep Bass EQ -> ECC82 -> KT88/6550 PP)
    // -------------------------------------------------------------------------
    private static void DrawAmpegSvtBassTube(
        Canvas g, StudioSettings s, StudioSimulationResult? res,
        double dLvl, double tLvl, double soa, double phase, bool playing)
    {
        double vB = 430.0 * Math.Clamp(s.VariacPercent / 100.0, 0.50, 1.15);
        DrawHeaderBanner(g, "SVT All-Tube Bass Rig — ECC83 → Deep Baxandall + Mid Contour → ECC82 → KT88/6550 PP", $"+{vB:F0} V B+");

        double yB = 64, yGnd = 382, yTop = 158, yBot = 282;
        DrawRail(g, 146, 750, yB, $"+{vB:F0} V B+");
        DrawGroundRail(g, 54, 868, yGnd);

        DrawInputPort(g, 54, 220, $"{s.DriveMv:F0} mV");
        DrawResistorH(g, 72, 126, 220, "RS", "10k", WireBrush);
        DrawTriode(g, 162, 220, "X1", "ECC83", dLvl, 0.14, phase, playing);
        DrawResistorV(g, 162, yB, 190, "RP1", "100k", WireBrush);
        DrawResistorV(g, 162, 250, yGnd, "RK1", s.CathodeBypassEnabled ? "1.5k/47µ" : "1.5k", s.CathodeBypassEnabled ? TealBrush : WireBrush);

        DrawWire(g, 162, 190, 232, 190, TealBrush);
        DrawJunction(g, 162, 190);
        DrawWire(g, 232, 190, 232, 220, TealBrush);
        DrawBlock(g, 232, 180, 128, 80, "BASS EQ + MID", $"B{s.BassPercent:F0} M{s.MidPercent:F0} T{s.TreblePercent:F0}", TealBrush);
        AddText(g, "100n Deep Shelf", 242, 236, AmberBrush, 9.2, bold: true);

        DrawWire(g, 360, 220, 382, 220, AmberBrush);
        DrawBlock(g, 382, 184, 102, 72, "ECC82 DRV", $"Gain {s.GainPercent:F0}%", AmberBrush);

        DrawWire(g, 484, 198, 514, 198, TealBrush);
        DrawWire(g, 514, 198, 514, yTop + 4, TealBrush);
        DrawWire(g, 514, yTop + 4, 540, yTop + 4, TealBrush);
        DrawWire(g, 484, 242, 514, 242, AmberBrush);
        DrawWire(g, 514, 242, 514, yBot + 4, AmberBrush);
        DrawWire(g, 514, yBot + 4, 540, yBot + 4, AmberBrush);

        DrawPentode(g, 574, yTop, "X3", "KT88 (A)", tLvl, soa, phase, playing);
        DrawPentode(g, 574, yBot, "X4", "KT88 (B)", tLvl, soa, phase + 0.5, playing);
        DrawInductorV(g, 574, yB, yTop - 34, "LCH1", "20 H", WireBrush);
        DrawResistorV(g, 574, yBot + 34, yGnd, "RKOUT", "390 Ω", WireBrush);

        DrawWire(g, 574, yTop - 34, 738, yTop - 34, TealBrush);
        DrawWire(g, 738, yTop - 34, 738, 194, TealBrush);
        DrawWire(g, 574, yBot - 34, 738, yBot - 34, AmberBrush);
        DrawWire(g, 738, yBot - 34, 738, 246, AmberBrush);

        DrawBlock(g, 738, 182, 110, 76, "BASS OT", TubeAudioEngine.GetCabVoicingShortTag(s.EffectiveCabVoicing), TealBrush);
        DrawWire(g, 848, 220, 886, 220, WireBrush);
        DrawOutputPort(g, 892, 220, "BASS OUT");

        if (res != null)
        {
            DrawBadge(g, 690, 406, $"KT88 Bass PP: {res.PlateVolts:F0} V · {res.PlateWatts:F1} W · THD {res.ThdPercent:F1}%", TealBrush);
        }

        double sigLvl = playing ? Math.Max(0.25, tLvl) : 0.18;
        DrawAnimatedSignalPath(g, new[] { new Point(62, 220), new Point(132, 220) }, phase, playing ? Math.Max(0.25, dLvl) : 0.18, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(574, yTop - 34), new Point(738, yTop - 34), new Point(738, 194) }, phase, sigLvl, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(574, yBot - 34), new Point(738, yBot - 34), new Point(738, 246) }, phase + 0.5, sigLvl, AmberBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(848, 220), new Point(884, 220) }, phase, sigLvl, TealBrush);
    }

    // -------------------------------------------------------------------------
    // 18. Pultec Passive LC Program EQ + 6SN7GT & 12BH7A Makeup Stage
    // -------------------------------------------------------------------------
    private static void DrawPultecTubeProgramEq(
        Canvas g, StudioSettings s, StudioSimulationResult? res,
        double dLvl, double tLvl, double soa, double phase, bool playing)
    {
        double vB = 280.0 * Math.Clamp(s.VariacPercent / 100.0, 0.50, 1.15);
        DrawHeaderBanner(g, "Pultec Passive LC Program EQ (80 Hz Shelf · 600 Hz Dip · 8 kHz Inductor Peak) + 6SN7GT", $"+{vB:F0} V B+");

        double yB = 66, yGnd = 374, ySig = 212;
        DrawRail(g, 520, 820, yB, $"+{vB:F0} V B+");
        DrawGroundRail(g, 62, 868, yGnd);

        DrawInputPort(g, 62, ySig, $"{s.DriveMv:F0} mV");
        DrawResistorH(g, 80, 152, ySig, "GAIN", $"{s.GainPercent:F0}%", AmberBrush);
        DrawWire(g, 152, ySig, 184, ySig, TealBrush);
        DrawJunction(g, 184, ySig);

        // Passive LC Pultec 3-Band Network
        DrawWire(g, 184, ySig, 184, 134, AmberBrush);
        DrawBlock(g, 184, 112, 212, 44, "LOW SHELF (80 Hz · 100n)", $"Bass: {s.BassPercent:F0}%", AmberBrush);
        DrawWire(g, 396, 134, 434, 134, AmberBrush);
        DrawWire(g, 434, 134, 434, ySig, AmberBrush);

        DrawBlock(g, 184, 188, 212, 46, "HIGH PEAK (8 kHz · 0.22 H LC)", $"Treble Air: {s.TreblePercent:F0}%", TealBrush);
        DrawWire(g, 396, ySig, 434, ySig, TealBrush);

        DrawWire(g, 184, ySig, 184, 290, SafeBrush);
        DrawBlock(g, 184, 268, 212, 44, "MID DIP (600 Hz · 4.7 H RLC)", $"Mid: {s.MidPercent:F0}%", SafeBrush);
        DrawWire(g, 396, 290, 434, 290, SafeBrush);
        DrawWire(g, 434, 290, 434, ySig, SafeBrush);
        DrawJunction(g, 434, ySig);

        // Octal 6SN7GT Makeup Stage -> Direct-Coupled 12BH7A Output Follower
        DrawWire(g, 434, ySig, 520, ySig, WireBrush);
        DrawTriode(g, 552, ySig, "X1", "6SN7GT", tLvl, soa, phase, playing);
        DrawResistorV(g, 552, yB, 182, "RP1", "47k", WireBrush);
        DrawResistorV(g, 552, 242, yGnd, "RK1", s.CathodeBypassEnabled ? "1.2k/100µ" : "1.2k", s.CathodeBypassEnabled ? TealBrush : WireBrush);

        DrawWire(g, 552, 182, 668, 182, TealBrush);
        DrawJunction(g, 552, 182);
        DrawTriode(g, 700, 182, "X2", "12BH7A CF", tLvl, 0.18, phase, playing);
        DrawWire(g, 700, yB, 700, 152, RailBrush);
        DrawJunction(g, 700, yB);
        DrawResistorV(g, 700, 212, yGnd, "RK2", "22k", WireBrush);

        DrawWire(g, 700, 224, 774, 224, AmberBrush);
        DrawJunction(g, 700, 224);
        DrawCapH(g, 774, 834, 224, "COUT", "4.7 µF", AmberBrush);
        DrawWire(g, 834, 224, 882, 224, AmberBrush);
        DrawOutputPort(g, 888, 224, "EQ OUT");

        if (res != null)
        {
            DrawBadge(g, 690, 406, $"6SN7GT Makeup: {res.PlateVolts:F0} V · {res.PlateCurrentMa:F1} mA · THD {res.ThdPercent:F2}%", TealBrush);
        }

        double sigLvl = playing ? Math.Max(0.25, tLvl) : 0.18;
        DrawAnimatedSignalPath(g, new[] { new Point(68, ySig), new Point(184, ySig) }, phase, playing ? Math.Max(0.25, dLvl) : 0.18, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(434, ySig), new Point(520, ySig) }, phase, sigLvl, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(552, 182), new Point(668, 182) }, phase, sigLvl, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(700, 224), new Point(880, 224) }, phase, sigLvl, AmberBrush);
    }

    // -------------------------------------------------------------------------
    // 19. 1950s Broadcast Mic Preamp (6SN7GT -> Contour -> 12BH7A Parafeed OT)
    // -------------------------------------------------------------------------
    private static void DrawOctal6Sn7MicPreamp(
        Canvas g, StudioSettings s, StudioSimulationResult? res,
        double dLvl, double tLvl, double soa, double phase, bool playing)
    {
        double vB = 300.0 * Math.Clamp(s.VariacPercent / 100.0, 0.50, 1.15);
        DrawHeaderBanner(g, "1950s Broadcast Mic Preamp — Octal 6SN7GT → Baxandall Contour → 12BH7A Parafeed OT", $"+{vB:F0} V B+");

        double yB = 68, yGnd = 374, ySig = 212;
        DrawRail(g, 210, 745, yB, $"+{vB:F0} V B+");
        DrawGroundRail(g, 62, 862, yGnd);

        DrawInputPort(g, 62, ySig, $"{s.DriveMv:F0} mV");
        DrawResistorH(g, 80, 170, ySig, "GAIN", $"{s.GainPercent:F0}%", AmberBrush);
        DrawWire(g, 170, ySig, 206, ySig, WireBrush);

        DrawTriode(g, 236, ySig, "X1", "6SN7GT", dLvl, 0.22, phase, playing);
        DrawResistorV(g, 236, yB, 182, "RP1", "47k", WireBrush);
        DrawResistorV(g, 236, 242, yGnd, "RK1", s.CathodeBypassEnabled ? "1.2k/100µ" : "1.2k", s.CathodeBypassEnabled ? TealBrush : WireBrush);

        DrawWire(g, 236, 182, 342, 182, TealBrush);
        DrawJunction(g, 236, 182);
        DrawBlock(g, 342, 146, 198, 76, "BROADCAST CONTOUR", $"Bass {s.BassPercent:F0}% · Treble {s.TreblePercent:F0}%", TealBrush);
        AddText(g, "50% / 50% = Studio Flat", 352, 200, InkMuted, 9.2, bold: true);

        DrawWire(g, 540, 184, 594, 184, AmberBrush);
        DrawWire(g, 594, 184, 594, ySig, AmberBrush);
        DrawWire(g, 594, ySig, 624, ySig, AmberBrush);

        DrawTriode(g, 656, ySig, "X2", "12BH7A OT", tLvl, soa, phase, playing);
        DrawInductorV(g, 656, yB, 182, "LCH", "15 H OT", AmberBrush);
        DrawResistorV(g, 656, 242, yGnd, "RK2", "1.2k/100µ", WireBrush);

        DrawWire(g, 656, 182, 742, 182, AmberBrush);
        DrawJunction(g, 656, 182);
        DrawCapH(g, 742, 804, 182, "CC2", "10 µF", AmberBrush);
        DrawWire(g, 804, 182, 882, 182, AmberBrush);
        DrawJunction(g, 836, 182);
        DrawResistorV(g, 836, 182, yGnd, "RPRI", "10k", WireBrush);
        DrawOutputPort(g, 888, 182, "MIC OUT");

        if (res != null)
        {
            DrawBadge(g, 690, 406, $"12BH7A Parafeed: {res.PlateVolts:F0} V · {res.PlateCurrentMa:F1} mA · THD {res.ThdPercent:F2}%", AmberBrush);
        }

        double sigLvl = playing ? Math.Max(0.25, tLvl) : 0.18;
        DrawAnimatedSignalPath(g, new[] { new Point(68, ySig), new Point(206, ySig) }, phase, playing ? Math.Max(0.25, dLvl) : 0.18, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(236, 182), new Point(342, 182) }, phase, sigLvl, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(540, 184), new Point(594, 184), new Point(594, ySig), new Point(624, ySig) }, phase, sigLvl, AmberBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(656, 182), new Point(880, 182) }, phase, sigLvl, AmberBrush);
    }

    // -------------------------------------------------------------------------
    // 20. Triode-Strapped EL84 Micro-SET HiFi (ECC81 -> EL84 G2 Tied to Plate!)
    // -------------------------------------------------------------------------
    private static void DrawTriodeEl84SingleEndedHifi(
        Canvas g, StudioSettings s, StudioSimulationResult? res,
        double dLvl, double tLvl, double soa, double phase, bool playing)
    {
        double vB = 275.0 * Math.Clamp(s.VariacPercent / 100.0, 0.50, 1.15);
        DrawHeaderBanner(g, "Triode-Strapped EL84 Micro-SET HiFi — ECC81 Driver → EL84 Triode Mode (G2 Tied to Plate!)", $"+{vB:F0} V B+");

        double yB = 68, yGnd = 374, ySig = 216;
        DrawRail(g, 210, 660, yB, $"+{vB:F0} V B+");
        DrawGroundRail(g, 74, 858, yGnd);

        DrawInputPort(g, 74, ySig, $"{s.DriveMv:F0} mV");
        DrawResistorH(g, 92, 186, ySig, "GAIN", $"{s.GainPercent:F0}%", AmberBrush);
        DrawWire(g, 186, ySig, 224, ySig, WireBrush);

        DrawTriode(g, 256, ySig, "X1", "ECC81", dLvl, 0.16, phase, playing);
        DrawResistorV(g, 256, yB, 186, "RP1", "47k", WireBrush);
        DrawResistorV(g, 256, 246, yGnd, "RK1", s.CathodeBypassEnabled ? "680/47µ" : "680 Ω", s.CathodeBypassEnabled ? TealBrush : WireBrush);

        DrawWire(g, 256, 186, 360, 186, WireBrush);
        DrawJunction(g, 256, 186);
        DrawCapH(g, 360, 424, 186, "CC1", "220n", TealBrush);
        DrawWire(g, 424, 186, 466, 186, WireBrush);
        DrawWire(g, 466, 186, 466, ySig + 4, WireBrush);
        DrawWire(g, 466, ySig + 4, 514, ySig + 4, WireBrush);

        // Triode-Strapped EL84 (G2 connected directly to Plate via 100 Ohm RG2S!)
        DrawPentode(g, 548, ySig, "X2", "EL84 TRIODE", tLvl, soa, phase, playing);
        DrawResistorV(g, 548, yB, yB + 40, "RCH", "80 Ω", WireBrush);
        DrawInductorV(g, 548, yB + 40, ySig - 34, "LCH", "20 H", AmberBrush);
        DrawResistorV(g, 548, ySig + 34, yGnd, "RK2", "220/220µ", WireBrush);

        // Triode Strap Link: G2 (582, ySig-6) -> 100 Ohm -> Plate (642, ySig-34)!
        DrawWire(g, 582, ySig - 6, 646, ySig - 6, SafeBrush);
        DrawWire(g, 646, ySig - 6, 646, ySig - 34, SafeBrush);
        DrawJunction(g, 646, ySig - 34);
        DrawBadge(g, 696, ySig + 52, "G2↔P 100Ω TRIODE STRAP", SafeBrush);

        DrawWire(g, 548, ySig - 34, 710, ySig - 34, AmberBrush);
        DrawJunction(g, 548, ySig - 34);
        DrawCapH(g, 710, 772, ySig - 34, "CC2", "22 µF", AmberBrush);
        DrawWire(g, 772, ySig - 34, 868, ySig - 34, AmberBrush);
        DrawJunction(g, 810, ySig - 34);
        DrawResistorV(g, 810, ySig - 34, yGnd, "Z_PRI", "3.5k", AmberBrush);
        DrawOutputPort(g, 874, ySig - 34, "SET OUT");

        if (res != null)
        {
            double h2 = res.Harmonics.FirstOrDefault(b => b.Number == 2)?.Percent ?? 0;
            DrawBadge(g, 690, 406, $"EL84 Triode SET: {res.PlateVolts:F0} V · {res.PlateWatts:F1} W · H2={h2:F2}%", SafeBrush);
        }

        double sigLvl = playing ? Math.Max(0.25, tLvl) : 0.18;
        DrawAnimatedSignalPath(g, new[] { new Point(80, ySig), new Point(224, ySig) }, phase, playing ? Math.Max(0.25, dLvl) : 0.18, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(256, 186), new Point(466, 186), new Point(466, ySig + 4), new Point(514, ySig + 4) }, phase, sigLvl, TealBrush);
        DrawAnimatedSignalPath(g, new[] { new Point(548, ySig - 34), new Point(866, ySig - 34) }, phase, sigLvl, AmberBrush);
    }

    // -------------------------------------------------------------------------
    // Vector Schematic Primitives
    // -------------------------------------------------------------------------
    private static void DrawBlueprintGrid(Canvas g, double w, double h)
    {
        var grid = Freeze(new SolidColorBrush(Color.FromArgb(26, 120, 155, 188)));
        for (double x = 40; x < w; x += 40)
            g.Children.Add(new Line { X1 = x, Y1 = 0, X2 = x, Y2 = h, Stroke = grid, StrokeThickness = 0.8 });
        for (double y = 40; y < h; y += 40)
            g.Children.Add(new Line { X1 = 0, Y1 = y, X2 = w, Y2 = y, Stroke = grid, StrokeThickness = 0.8 });
    }

    private static void DrawHeaderBanner(Canvas g, string title, string rail)
    {
        AddText(g, title, 18, 12, InkPrimary, 13.5, bold: true);
        DrawBadge(g, 878, 22, rail, RailBrush);
    }

    private static void DrawRail(Canvas g, double x1, double x2, double y, string label)
    {
        g.Children.Add(new Line { X1 = x1, Y1 = y, X2 = x2, Y2 = y, Stroke = RailBrush, StrokeThickness = 2.2 });
        AddText(g, label, x2 - 72, y - 18, RailBrush, 10.5, bold: true);
    }

    private static void DrawGroundRail(Canvas g, double x1, double x2, double y)
    {
        g.Children.Add(new Line { X1 = x1, Y1 = y, X2 = x2, Y2 = y, Stroke = GroundBrush, StrokeThickness = 1.8 });
        // Ground symbol at center-left
        double gx = x1 + 20;
        g.Children.Add(new Line { X1 = gx, Y1 = y, X2 = gx, Y2 = y + 10, Stroke = GroundBrush, StrokeThickness = 1.8 });
        g.Children.Add(new Line { X1 = gx - 12, Y1 = y + 10, X2 = gx + 12, Y2 = y + 10, Stroke = GroundBrush, StrokeThickness = 2.0 });
        g.Children.Add(new Line { X1 = gx - 7, Y1 = y + 15, X2 = gx + 7, Y2 = y + 15, Stroke = GroundBrush, StrokeThickness = 1.8 });
        g.Children.Add(new Line { X1 = gx - 3, Y1 = y + 20, X2 = gx + 3, Y2 = y + 20, Stroke = GroundBrush, StrokeThickness = 1.6 });
    }

    private static void DrawWire(Canvas g, double x1, double y1, double x2, double y2, Brush brush, bool dashed = false)
    {
        var line = new Line { X1 = x1, Y1 = y1, X2 = x2, Y2 = y2, Stroke = brush, StrokeThickness = 1.8 };
        if (dashed) line.StrokeDashArray = new DoubleCollection { 4, 3 };
        g.Children.Add(line);
    }

    private static void DrawJunction(Canvas g, double x, double y)
    {
        var dot = new Ellipse { Width = 6, Height = 6, Fill = InkPrimary };
        Canvas.SetLeft(dot, x - 3);
        Canvas.SetTop(dot, y - 3);
        g.Children.Add(dot);
    }

    private static void DrawTriode(
        Canvas g, double cx, double cy, string id, string model,
        double audioLvl, double soaRatio, double phase, bool playing, bool bigPowerTube = false)
    {
        double r = bigPowerTube ? 36 : 30;
        DrawTubeEnvelopeAndGlow(g, cx, cy, r, audioLvl, soaRatio, phase, playing);

        // Plate (top bar + lead)
        Brush plateCol = soaRatio > 1.0 ? DangerBrush : (soaRatio > 0.78 ? AmberBrush : InkPrimary);
        g.Children.Add(new Line { X1 = cx - 15, Y1 = cy - (r * 0.42), X2 = cx + 15, Y2 = cy - (r * 0.42), Stroke = plateCol, StrokeThickness = 3.0 });
        g.Children.Add(new Line { X1 = cx, Y1 = cy - r - 2, X2 = cx, Y2 = cy - (r * 0.42), Stroke = WireBrush, StrokeThickness = 1.8 });

        // Control Grid G (dashed center line + left lead)
        g.Children.Add(new Line { X1 = cx - r - 2, Y1 = cy, X2 = cx - 15, Y2 = cy, Stroke = TealBrush, StrokeThickness = 1.8 });
        g.Children.Add(new Line
        {
            X1 = cx - 15, Y1 = cy, X2 = cx + 15, Y2 = cy,
            Stroke = TealBrush, StrokeThickness = 2.0, StrokeDashArray = new DoubleCollection { 3, 2.5 },
        });

        // Cathode K (bottom hood + lead)
        double ky = cy + (r * 0.44);
        var kPath = new Polyline
        {
            Points = new PointCollection { new(cx - 12, ky + 4), new(cx - 10, ky), new(cx + 10, ky), new(cx + 12, ky + 4) },
            Stroke = AmberBrush,
            StrokeThickness = 2.2,
        };
        g.Children.Add(kPath);
        g.Children.Add(new Line { X1 = cx, Y1 = ky, X2 = cx, Y2 = cy + r + 2, Stroke = WireBrush, StrokeThickness = 1.8 });

        AddText(g, id, cx + r + 6, cy - 16, InkPrimary, 11.5, bold: true);
        AddText(g, model, cx + r + 6, cy - 1, AmberBrush, 10, bold: true);
    }

    private static void DrawPentode(
        Canvas g, double cx, double cy, string id, string model,
        double audioLvl, double soaRatio, double phase, bool playing)
    {
        double r = 34;
        DrawTubeEnvelopeAndGlow(g, cx, cy, r, audioLvl, soaRatio, phase, playing);

        // Plate
        Brush plateCol = soaRatio > 1.0 ? DangerBrush : (soaRatio > 0.78 ? AmberBrush : InkPrimary);
        g.Children.Add(new Line { X1 = cx - 15, Y1 = cy - 16, X2 = cx + 15, Y2 = cy - 16, Stroke = plateCol, StrokeThickness = 3.0 });
        g.Children.Add(new Line { X1 = cx, Y1 = cy - r, X2 = cx, Y2 = cy - 16, Stroke = WireBrush, StrokeThickness = 1.8 });

        // Screen Grid G2 (right lead!)
        g.Children.Add(new Line { X1 = cx + 15, Y1 = cy - 6, X2 = cx + r, Y2 = cy - 6, Stroke = SafeBrush, StrokeThickness = 1.8 });
        g.Children.Add(new Line
        {
            X1 = cx - 14, Y1 = cy - 6, X2 = cx + 14, Y2 = cy - 6,
            Stroke = SafeBrush, StrokeThickness = 1.8, StrokeDashArray = new DoubleCollection { 2.5, 2.5 },
        });

        // Control Grid G1 (left lead!)
        g.Children.Add(new Line { X1 = cx - r, Y1 = cy + 4, X2 = cx - 15, Y2 = cy + 4, Stroke = TealBrush, StrokeThickness = 1.8 });
        g.Children.Add(new Line
        {
            X1 = cx - 14, Y1 = cy + 4, X2 = cx + 14, Y2 = cy + 4,
            Stroke = TealBrush, StrokeThickness = 2.0, StrokeDashArray = new DoubleCollection { 3, 2.5 },
        });

        // Cathode K
        double ky = cy + 16;
        g.Children.Add(new Line { X1 = cx - 12, Y1 = ky, X2 = cx + 12, Y2 = ky, Stroke = AmberBrush, StrokeThickness = 2.2 });
        g.Children.Add(new Line { X1 = cx, Y1 = ky, X2 = cx, Y2 = cy + r, Stroke = WireBrush, StrokeThickness = 1.8 });

        AddText(g, id, cx + r + 8, cy + 4, InkPrimary, 11, bold: true);
        AddText(g, model, cx + r + 8, cy + 18, AmberBrush, 9.5, bold: true);
    }

    private static void DrawTubeEnvelopeAndGlow(
        Canvas g, double cx, double cy, double r,
        double audioLvl, double soaRatio, double phase, bool playing)
    {
        // Warm filament / audio-reactive glow inside the glass bulb!
        double glowAlpha = Math.Clamp(0.18 + (audioLvl * 0.42) + (soaRatio * 0.12), 0.14, 0.72);
        Color glowColor = soaRatio > 1.0 ? Color.FromRgb(235, 65, 65) : Color.FromRgb(245, 145, 58);
        var radial = new RadialGradientBrush(
            Color.FromArgb((byte)(glowAlpha * 255), glowColor.R, glowColor.G, glowColor.B),
            Color.FromArgb(0, glowColor.R, glowColor.G, glowColor.B));
        var glow = new Ellipse { Width = r * 2.15, Height = r * 2.15, Fill = radial };
        Canvas.SetLeft(glow, cx - (r * 1.075));
        Canvas.SetTop(glow, cy - (r * 1.075));
        g.Children.Add(glow);

        // Glass bulb outline
        var bulb = new Ellipse
        {
            Width = r * 2,
            Height = r * 2,
            Fill = TubeGlassBg,
            Stroke = InkPrimary,
            StrokeThickness = 2.0,
        };
        Canvas.SetLeft(bulb, cx - r);
        Canvas.SetTop(bulb, cy - r);
        g.Children.Add(bulb);

        // Animated rising electron stream from cathode to plate!
        int eCount = playing ? 5 : 3;
        for (int i = 0; i < eCount; i++)
        {
            double frac = (phase * (1.2 + (audioLvl * 2.2)) + ((double)i / eCount)) % 1.0;
            double ey = (cy + (r * 0.36)) - (frac * r * 0.76);
            double ex = cx + (Math.Sin((frac * 6.0) + (i * 2.1)) * (4.0 + (audioLvl * 5.0)));
            var eDot = new Ellipse
            {
                Width = 3.2 + (audioLvl * 1.8),
                Height = 3.2 + (audioLvl * 1.8),
                Fill = TealBrush,
                Opacity = Math.Sin(frac * Math.PI) * (0.45 + (audioLvl * 0.55)),
            };
            Canvas.SetLeft(eDot, ex - (eDot.Width / 2));
            Canvas.SetTop(eDot, ey - (eDot.Height / 2));
            g.Children.Add(eDot);
        }
    }

    private static void DrawResistorH(Canvas g, double x1, double x2, double y, string name, string val, Brush brush)
    {
        double mid = (x1 + x2) / 2.0;
        double span = Math.Min(36, (x2 - x1) * 0.65);
        double sx = mid - (span / 2.0);
        double ex = mid + (span / 2.0);

        DrawWire(g, x1, y, sx, y, brush);
        DrawWire(g, ex, y, x2, y, brush);

        var pts = new PointCollection { new(sx, y) };
        int teeth = 6;
        for (int i = 0; i < teeth; i++)
        {
            double px = sx + ((i + 0.5) * span / teeth);
            double py = y + ((i % 2 == 0) ? -6 : 6);
            pts.Add(new Point(px, py));
        }

        pts.Add(new Point(ex, y));
        g.Children.Add(new Polyline { Points = pts, Stroke = brush, StrokeThickness = 1.9, StrokeLineJoin = PenLineJoin.Round });

        AddText(g, name, mid - 18, y - 22, InkMuted, 9.5, bold: true);
        AddText(g, val, mid - 18, y + 8, brush, 9.5, bold: true);
    }

    private static void DrawResistorV(Canvas g, double x, double y1, double y2, string name, string val, Brush brush, bool labelLeft = false)
    {
        double top = Math.Min(y1, y2);
        double bot = Math.Max(y1, y2);
        double mid = (top + bot) / 2.0;
        double span = Math.Min(36, (bot - top) * 0.58);
        double sy = mid - (span / 2.0);
        double ey = mid + (span / 2.0);

        DrawWire(g, x, top, x, sy, brush);
        DrawWire(g, x, ey, x, bot, brush);

        var pts = new PointCollection { new(x, sy) };
        int teeth = 6;
        for (int i = 0; i < teeth; i++)
        {
            double py = sy + ((i + 0.5) * span / teeth);
            double px = x + ((i % 2 == 0) ? -6 : 6);
            pts.Add(new Point(px, py));
        }

        pts.Add(new Point(x, ey));
        g.Children.Add(new Polyline { Points = pts, Stroke = brush, StrokeThickness = 1.9, StrokeLineJoin = PenLineJoin.Round });

        double lx = labelLeft ? x - 38 : x + 9;
        AddText(g, name, lx, mid - 13, InkMuted, 9.5, bold: true);
        AddText(g, val, lx, mid - 1, brush, 9.5, bold: true);
    }

    private static void DrawCapH(Canvas g, double x1, double x2, double y, string name, string val, Brush brush)
    {
        double mid = (x1 + x2) / 2.0;
        DrawWire(g, x1, y, mid - 4, y, brush);
        DrawWire(g, mid + 4, y, x2, y, brush);
        g.Children.Add(new Line { X1 = mid - 4, Y1 = y - 11, X2 = mid - 4, Y2 = y + 11, Stroke = brush, StrokeThickness = 2.4 });
        g.Children.Add(new Line { X1 = mid + 4, Y1 = y - 11, X2 = mid + 4, Y2 = y + 11, Stroke = brush, StrokeThickness = 2.4 });
        AddText(g, name, mid - 14, y - 26, InkMuted, 9.5, bold: true);
        AddText(g, val, mid - 14, y + 12, brush, 9.5, bold: true);
    }

    private static void DrawCapV(
        Canvas g, double x, double y1, double y2, string name, string val,
        Brush brush, bool polarized = false, bool dashed = false, bool labelLeft = false)
    {
        double top = Math.Min(y1, y2);
        double bot = Math.Max(y1, y2);
        double mid = (top + bot) / 2.0;
        DrawWire(g, x, top, x, mid - 4, brush, dashed);
        DrawWire(g, x, mid + 4, x, bot, brush, dashed);
        g.Children.Add(new Line { X1 = x - 11, Y1 = mid - 4, X2 = x + 11, Y2 = mid - 4, Stroke = brush, StrokeThickness = 2.4 });
        g.Children.Add(new Line { X1 = x - 11, Y1 = mid + 4, X2 = x + 11, Y2 = mid + 4, Stroke = brush, StrokeThickness = 2.4 });
        if (polarized)
        {
            AddText(g, "+", x - 16, mid - 17, brush, 10.5, bold: true);
        }

        double lx = labelLeft ? x - 44 : x + 13;
        AddText(g, name, lx, mid - 12, InkMuted, 9.5, bold: true);
        AddText(g, val, lx, mid, brush, 9.2, bold: true);
    }

    private static void DrawInductorV(Canvas g, double x, double y1, double y2, string name, string val, Brush brush)
    {
        double top = Math.Min(y1, y2);
        double bot = Math.Max(y1, y2);
        double mid = (top + bot) / 2.0;
        double span = Math.Min(40, (bot - top) * 0.68);
        double sy = mid - (span / 2.0);
        double ey = mid + (span / 2.0);

        DrawWire(g, x, top, x, sy, brush);
        DrawWire(g, x, ey, x, bot, brush);

        int coils = 4;
        double r = span / (coils * 2.0);
        for (int i = 0; i < coils; i++)
        {
            double cy = sy + r + (i * 2.0 * r);
            var arc = new Path
            {
                Stroke = brush,
                StrokeThickness = 2.0,
                Data = Geometry.Parse(string.Create(
                    CultureInfo.InvariantCulture,
                    $"M {x:F1},{cy - r:F1} A {r:F1},{r:F1} 0 1 1 {x:F1},{cy + r:F1}")),
            };
            g.Children.Add(arc);
        }

        AddText(g, name, x + 11, mid - 12, InkMuted, 9.5, bold: true);
        AddText(g, val, x + 11, mid, brush, 9.5, bold: true);
    }

    private static void DrawBlock(Canvas g, double x, double y, double w, double h, string title, string subtitle, Brush accent)
    {
        var rect = new Rectangle
        {
            Width = w,
            Height = h,
            RadiusX = 7,
            RadiusY = 7,
            Fill = NodeBg,
            Stroke = accent,
            StrokeThickness = 1.8,
        };
        Canvas.SetLeft(rect, x);
        Canvas.SetTop(rect, y);
        g.Children.Add(rect);

        AddText(g, title, x + 10, y + 12, InkPrimary, 10.5, bold: true);
        AddText(g, subtitle, x + 10, y + 30, accent, 9.8, bold: true);
    }

    private static void DrawInputPort(Canvas g, double x, double y, string label)
    {
        var circ = new Ellipse { Width = 14, Height = 14, Fill = NodeBg, Stroke = TealBrush, StrokeThickness = 2.2 };
        Canvas.SetLeft(circ, x - 7);
        Canvas.SetTop(circ, y - 7);
        g.Children.Add(circ);
        AddText(g, "IN", x - 8, y - 25, TealBrush, 10.5, bold: true);
        AddText(g, label, x - 18, y + 12, InkMuted, 9.5, bold: true);
    }

    private static void DrawOutputPort(Canvas g, double x, double y, string label)
    {
        var circ = new Ellipse { Width = 14, Height = 14, Fill = NodeBg, Stroke = AmberBrush, StrokeThickness = 2.2 };
        Canvas.SetLeft(circ, x - 7);
        Canvas.SetTop(circ, y - 7);
        g.Children.Add(circ);
        AddText(g, label, x - 28, y - 24, AmberBrush, 10, bold: true);
    }

    private static void DrawBadge(Canvas g, double cx, double cy, string text, Brush accent)
    {
        double w = Math.Max(78, (text.Length * 6.4) + 18);
        var bd = new Border
        {
            Width = w,
            Height = 22,
            CornerRadius = new CornerRadius(11),
            Background = NodeBg,
            BorderBrush = accent,
            BorderThickness = new Thickness(1.2),
            Child = new TextBlock
            {
                Text = text,
                Foreground = accent,
                FontFamily = ConsolasFont,
                FontSize = 10,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            },
        };
        Canvas.SetLeft(bd, cx - (w / 2));
        Canvas.SetTop(bd, cy - 11);
        g.Children.Add(bd);
    }

    private static void DrawVuMeter(Canvas g, double x, double y, string label, double level, Brush accent)
    {
        double bw = 54, bh = 84;
        var frame = new Rectangle
        {
            Width = bw, Height = bh, RadiusX = 6, RadiusY = 6,
            Fill = NodeBg, Stroke = DimBrush, StrokeThickness = 1,
        };
        Canvas.SetLeft(frame, x);
        Canvas.SetTop(frame, y);
        g.Children.Add(frame);

        int segs = 8;
        int lit = (int)Math.Round(Math.Clamp(level, 0, 1) * segs);
        for (int i = 0; i < segs; i++)
        {
            bool on = i < lit;
            Brush segCol = !on ? VuSegOffBrush
                : (i >= 6 ? AmberBrush : accent);
            var seg = new Rectangle { Width = bw - 14, Height = 5.5, RadiusX = 2, RadiusY = 2, Fill = segCol };
            Canvas.SetLeft(seg, x + 7);
            Canvas.SetTop(seg, y + bh - 12 - (i * 8.2));
            g.Children.Add(seg);
        }

        AddText(g, label, x + 3, y - 16, InkMuted, 9.2, bold: true);
    }

    private static void DrawAnimatedSignalPath(Canvas g, Point[] pts, double phase, double intensity, Brush color)
    {
        if (pts.Length < 2) return;
        double totalLen = 0;
        var segLens = new double[pts.Length - 1];
        for (int i = 0; i < segLens.Length; i++)
        {
            double dx = pts[i + 1].X - pts[i].X;
            double dy = pts[i + 1].Y - pts[i].Y;
            segLens[i] = Math.Sqrt((dx * dx) + (dy * dy));
            totalLen += segLens[i];
        }

        if (totalLen < 1) return;

        // Uniform physical spacing & speed regardless of segment length (no crowding on short wires!)
        const double spacing = 74.0;
        double offset = ((phase * 3.0) % 1.0) * spacing;
        if (offset < 0) offset += spacing;
        for (double dist = offset; dist < totalLen; dist += spacing)
        {
            double acc = 0;
            for (int i = 0; i < segLens.Length; i++)
            {
                if (dist <= acc + segLens[i] || i == segLens.Length - 1)
                {
                    double frac = segLens[i] > 1e-6 ? (dist - acc) / segLens[i] : 0;
                    double px = pts[i].X + (frac * (pts[i + 1].X - pts[i].X));
                    double py = pts[i].Y + (frac * (pts[i + 1].Y - pts[i].Y));
                    double sz = 4.2 + (intensity * 3.8);
                    var pulse = new Ellipse
                    {
                        Width = sz,
                        Height = sz,
                        Fill = color,
                        Opacity = 0.35 + (intensity * 0.65),
                    };
                    Canvas.SetLeft(pulse, px - (sz / 2));
                    Canvas.SetTop(pulse, py - (sz / 2));
                    g.Children.Add(pulse);
                    break;
                }

                acc += segLens[i];
            }
        }
    }

    private static void AddText(Canvas g, string text, double left, double top, Brush fg, double size, bool bold = false)
    {
        var tb = new TextBlock
        {
            Text = text,
            Foreground = fg,
            FontSize = size,
            FontFamily = ConsolasFont,
            FontWeight = bold ? FontWeights.Bold : FontWeights.Normal,
        };
        Canvas.SetLeft(tb, left);
        Canvas.SetTop(tb, top);
        g.Children.Add(tb);
    }
}
