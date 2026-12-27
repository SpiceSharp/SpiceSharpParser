namespace TubeAudioStudio;

public sealed record StudioPreset(
    string Category,
    string Name,
    string Description,
    TubeVoiceKind Voice,
    InputSignalKind InputKind,
    double DriveMv,
    double GainPercent,
    double BassPercent,
    double MidPercent,
    double TreblePercent,
    bool CathodeBypassEnabled,
    SpeakerCabVoicing CabVoicing,
    double VariacPercent = 100.0,
    double PresencePercent = 50.0,
    bool BrightCapEnabled = false,
    double ReverbMixPercent = 0.0)
{
    public string DisplayLabel => $"[{Category}] {Name}";

    public override string ToString() => DisplayLabel;
}

/// <summary>
/// Curated library of 30 signature presets spanning all 20 real SPICE vacuum-tube amplifier circuits,
/// showcasing Variac brown sound, Bright Cap chime, 6 real SPICE speaker cabs, cold-clipper metal,
/// starved-plate fuzz, KT88 bass rig, Pultec LC studio EQ, and Class A HiFi topologies.
/// </summary>
public static class StudioPresets
{
    public static readonly StudioPreset[] All =
    {
        // --- Guitar: Clean & Edge of Breakup ---
        new("Guitar · Clean", "Blackface Twin Bell Clean",
            "Glassy American 6L6GC headroom with scooped mids, bright sparkle & lush room tail.",
            TubeVoiceKind.Blackface6L6Clean, InputSignalKind.JazzChordMelody,
            DriveMv: 110, GainPercent: 38, BassPercent: 58, MidPercent: 32, TreblePercent: 68,
            CathodeBypassEnabled: true, CabVoicing: SpeakerCabVoicing.Open2x12British,
            VariacPercent: 105, PresencePercent: 58, BrightCapEnabled: true, ReverbMixPercent: 22),

        new("Guitar · Clean", "5F1 Tweed Champ Edge-of-Breakup",
            "Touch-sensitive single-ended 6V6GT combo — clean when soft, sweet tweed growl when dug in!",
            TubeVoiceKind.TweedChamp6V6, InputSignalKind.DynamicPickSweep,
            DriveMv: 150, GainPercent: 58, BassPercent: 50, MidPercent: 50, TreblePercent: 50,
            CathodeBypassEnabled: true, CabVoicing: SpeakerCabVoicing.Combo1x8Tweed,
            VariacPercent: 98, PresencePercent: 52, BrightCapEnabled: false, ReverbMixPercent: 16),

        new("Guitar · Clean", "Vox AC30 Top-Boost Sparkling Jangle",
            "Class A EL84 chime with 50 pF Top-Boost treble sparkle and 2×12\" open-back air.",
            TubeVoiceKind.VoxAc30El84Chime, InputSignalKind.HifiAcousticArpeggio,
            DriveMv: 125, GainPercent: 46, BassPercent: 45, MidPercent: 52, TreblePercent: 74,
            CathodeBypassEnabled: true, CabVoicing: SpeakerCabVoicing.Open2x12British,
            VariacPercent: 100, PresencePercent: 62, BrightCapEnabled: true, ReverbMixPercent: 20),

        new("Guitar · Clean", "Warm Jazz Archtop (Neck Pickup)",
            "Smoky, rolled-off clean Tweed Bassman with dark presence and thick woody lower-mids.",
            TubeVoiceKind.TweedBassman5F6A, InputSignalKind.JazzChordMelody,
            DriveMv: 95, GainPercent: 32, BassPercent: 62, MidPercent: 68, TreblePercent: 36,
            CathodeBypassEnabled: false, CabVoicing: SpeakerCabVoicing.Combo1x8Tweed,
            VariacPercent: 105, PresencePercent: 28, BrightCapEnabled: false, ReverbMixPercent: 24),

        // --- Guitar: Classic Rock & Blues Crunch ---
        new("Guitar · Crunch", "British Plexi ECC83 Classic Crunch",
            "Iconic dual-ECC83 + 12BH7A cathode follower driving a passive FMV stack into a 4×12\".",
            TubeVoiceKind.Ecc83GuitarCrunch, InputSignalKind.RockProgression,
            DriveMv: 150, GainPercent: 28, BassPercent: 50, MidPercent: 18, TreblePercent: 56,
            CathodeBypassEnabled: true, CabVoicing: SpeakerCabVoicing.Closed4x12Rock,
            VariacPercent: 100, PresencePercent: 55, BrightCapEnabled: true, ReverbMixPercent: 14),

        new("Guitar · Crunch", "Brown Sound Variac 72% (Sag & Chew!)",
            "Starved B+ Variac (72%) on cranked Plexi — spongy, singing compression & sweet harmonic bloom.",
            TubeVoiceKind.Ecc83GuitarCrunch, InputSignalKind.RockProgression,
            DriveMv: 185, GainPercent: 54, BassPercent: 54, MidPercent: 42, TreblePercent: 64,
            CathodeBypassEnabled: true, CabVoicing: SpeakerCabVoicing.Closed4x12Rock,
            VariacPercent: 72, PresencePercent: 64, BrightCapEnabled: true, ReverbMixPercent: 18),

        new("Guitar · Crunch", "JTM45 / Plexi 50W Cranked EL34 Roar",
            "Full-head ECC83 preamp pushing matched EL34 push-pull power tubes into roaring British grind.",
            TubeVoiceKind.BritishJtm45El34, InputSignalKind.RockProgression,
            DriveMv: 165, GainPercent: 58, BassPercent: 52, MidPercent: 62, TreblePercent: 64,
            CathodeBypassEnabled: true, CabVoicing: SpeakerCabVoicing.Closed4x12Rock,
            VariacPercent: 95, PresencePercent: 65, BrightCapEnabled: true, ReverbMixPercent: 15),

        new("Guitar · Crunch", "5F6-A Tweed Bassman Texas Blues",
            "Thick, punchy mid-forward Tweed Bassman 6L6GC push-pull grind for gritty blues grooves.",
            TubeVoiceKind.TweedBassman5F6A, InputSignalKind.BluesRiffGroove,
            DriveMv: 165, GainPercent: 64, BassPercent: 56, MidPercent: 72, TreblePercent: 62,
            CathodeBypassEnabled: true, CabVoicing: SpeakerCabVoicing.Open2x12British,
            VariacPercent: 96, PresencePercent: 58, BrightCapEnabled: true, ReverbMixPercent: 16),

        new("Guitar · Crunch", "Cranked Tweed Champ 6V6GT Fuzz-Blues",
            "Dimed 5F1 Champ pushing the single-ended 6V6GT past saturation — raw garage blues grit!",
            TubeVoiceKind.TweedChamp6V6, InputSignalKind.BluesRiffGroove,
            DriveMv: 210, GainPercent: 86, BassPercent: 50, MidPercent: 50, TreblePercent: 50,
            CathodeBypassEnabled: true, CabVoicing: SpeakerCabVoicing.Combo1x8Tweed,
            VariacPercent: 88, PresencePercent: 55, BrightCapEnabled: true, ReverbMixPercent: 12),

        new("Guitar · Crunch", "Vox AC30 Dimed Brian Lead",
            "Singing Class A EL84 lead saturation with upper-mid presence bite and bright clarity.",
            TubeVoiceKind.VoxAc30El84Chime, InputSignalKind.BluesRiffGroove,
            DriveMv: 180, GainPercent: 78, BassPercent: 42, MidPercent: 68, TreblePercent: 76,
            CathodeBypassEnabled: true, CabVoicing: SpeakerCabVoicing.Open2x12British,
            VariacPercent: 95, PresencePercent: 68, BrightCapEnabled: true, ReverbMixPercent: 18),

        // --- Guitar: High-Gain Metal & Boutique Lead ---
        new("Guitar · High Gain", "SLO 4-Stage Modern Metal Tight Chug",
            "4-stage cascaded ECC83 with 39 kΩ cold-clipper & tight modern 4×12\" cab — fierce palm-mute clarity!",
            TubeVoiceKind.HighGainSloMetal, InputSignalKind.MetalPalmMuteRiff,
            DriveMv: 185, GainPercent: 68, BassPercent: 56, MidPercent: 34, TreblePercent: 66,
            CathodeBypassEnabled: true, CabVoicing: SpeakerCabVoicing.Modern4x12Metal,
            VariacPercent: 100, PresencePercent: 68, BrightCapEnabled: true, ReverbMixPercent: 8),

        new("Guitar · High Gain", "Scooped Thrash Razor Stack",
            "Deep mid-scoop 4-stage SLO cold-clipper at 108% stiff Variac for relentless rhythmic snap.",
            TubeVoiceKind.HighGainSloMetal, InputSignalKind.MetalPalmMuteRiff,
            DriveMv: 210, GainPercent: 78, BassPercent: 68, MidPercent: 12, TreblePercent: 76,
            CathodeBypassEnabled: true, CabVoicing: SpeakerCabVoicing.Modern4x12Metal,
            VariacPercent: 108, PresencePercent: 74, BrightCapEnabled: true, ReverbMixPercent: 6),

        new("Guitar · High Gain", "Dumble Smooth Fusion Violin Lead",
            "Pre-distortion tone shaping + 180 pF Miller snubber into 6L6GC SE — vocal, singing fusion sustain.",
            TubeVoiceKind.DumbleOverdriveSpecial, InputSignalKind.BluesRiffGroove,
            DriveMv: 165, GainPercent: 66, BassPercent: 48, MidPercent: 74, TreblePercent: 54,
            CathodeBypassEnabled: true, CabVoicing: SpeakerCabVoicing.Closed4x12Rock,
            VariacPercent: 100, PresencePercent: 48, BrightCapEnabled: false, ReverbMixPercent: 24),

        new("Guitar · High Gain", "Dumble Warm Robben Blues Clean-OD",
            "Creamy mid-humped boutique overdrive that blooms smoothly with pick dynamics.",
            TubeVoiceKind.DumbleOverdriveSpecial, InputSignalKind.DynamicPickSweep,
            DriveMv: 155, GainPercent: 48, BassPercent: 52, MidPercent: 68, TreblePercent: 58,
            CathodeBypassEnabled: false, CabVoicing: SpeakerCabVoicing.Open2x12British,
            VariacPercent: 98, PresencePercent: 54, BrightCapEnabled: true, ReverbMixPercent: 20),

        // --- Fuzz & Lo-Fi Experimental ---
        new("Fuzz & FX", "42V Starved-Plate Velcro Fuzz",
            "Dual ECC83 running on just 42 V B+ with 100 kΩ grid blocking — woolly, gated tube fuzz!",
            TubeVoiceKind.StarvedPlateTubeFuzz, InputSignalKind.RockProgression,
            DriveMv: 210, GainPercent: 78, BassPercent: 66, MidPercent: 40, TreblePercent: 58,
            CathodeBypassEnabled: true, CabVoicing: SpeakerCabVoicing.Closed4x12Rock,
            VariacPercent: 100, PresencePercent: 52, BrightCapEnabled: false, ReverbMixPercent: 10),

        new("Fuzz & FX", "Dying-Battery 25V Sputter Fuzz",
            "Starved-Plate Fuzz dropped to 60% Variac (~25 V B+) for extreme octave sputter & synth-like crush!",
            TubeVoiceKind.StarvedPlateTubeFuzz, InputSignalKind.AnalogSynthPad,
            DriveMv: 240, GainPercent: 88, BassPercent: 72, MidPercent: 30, TreblePercent: 64,
            CathodeBypassEnabled: true, CabVoicing: SpeakerCabVoicing.Combo1x8Tweed,
            VariacPercent: 60, PresencePercent: 58, BrightCapEnabled: true, ReverbMixPercent: 14),

        new("Fuzz & FX", "Lo-Fi Vintage 1940s Radio Box",
            "Heavily band-limited small-cone speaker with dark presence & warm low-B+ saturation.",
            TubeVoiceKind.Ecc83CleanPreamp, InputSignalKind.JazzChordMelody,
            DriveMv: 200, GainPercent: 72, BassPercent: 50, MidPercent: 50, TreblePercent: 50,
            CathodeBypassEnabled: true, CabVoicing: SpeakerCabVoicing.Combo1x8Tweed,
            VariacPercent: 68, PresencePercent: 15, BrightCapEnabled: false, ReverbMixPercent: 12),

        // --- Bass Guitar Rigs ---
        new("Bass", "SVT KT88 Motown Warm Deep Bass",
            "Massive KT88/6550 push-pull tube bass foundation with lifted 80 Hz lows & 4×10\" bass cab.",
            TubeVoiceKind.AmpegSvtBassTube, InputSignalKind.FunkSlapBass,
            DriveMv: 145, GainPercent: 44, BassPercent: 72, MidPercent: 58, TreblePercent: 44,
            CathodeBypassEnabled: true, CabVoicing: SpeakerCabVoicing.Bass4x10Cab,
            VariacPercent: 100, PresencePercent: 45, BrightCapEnabled: false, ReverbMixPercent: 0),

        new("Bass", "SVT KT88 Growling Rock Pick Bass",
            "Driven ECC83 + KT88 bass overdrive with snappy mid-bark and bright clank.",
            TubeVoiceKind.AmpegSvtBassTube, InputSignalKind.FunkSlapBass,
            DriveMv: 210, GainPercent: 76, BassPercent: 64, MidPercent: 74, TreblePercent: 68,
            CathodeBypassEnabled: true, CabVoicing: SpeakerCabVoicing.Bass4x10Cab,
            VariacPercent: 92, PresencePercent: 66, BrightCapEnabled: true, ReverbMixPercent: 0),

        // --- Studio Mastering, EQ & Mic Preamps ---
        new("Studio", "Pultec 60 Hz Sub-Punch + 8 kHz Air",
            "Real passive LC inductor Pultec-style EQ + lush octal 6SN7GT/12BH7A makeup on drum bus!",
            TubeVoiceKind.PultecTubeProgramEq, InputSignalKind.StudioDrumBus,
            DriveMv: 155, GainPercent: 58, BassPercent: 76, MidPercent: 38, TreblePercent: 74,
            CathodeBypassEnabled: true, CabVoicing: SpeakerCabVoicing.BypassFlat,
            VariacPercent: 100, PresencePercent: 56, BrightCapEnabled: false, ReverbMixPercent: 8),

        new("Studio", "Pultec Silky Mastering Polish",
            "Gentle low-end warmth + 8 kHz inductive sheen through Class A 6SN7GT for full songs.",
            TubeVoiceKind.PultecTubeProgramEq, InputSignalKind.HifiAcousticArpeggio,
            DriveMv: 130, GainPercent: 50, BassPercent: 62, MidPercent: 50, TreblePercent: 64,
            CathodeBypassEnabled: false, CabVoicing: SpeakerCabVoicing.BypassFlat,
            VariacPercent: 105, PresencePercent: 54, BrightCapEnabled: false, ReverbMixPercent: 0),

        new("Studio", "ECC82 Console Flat Mastering Glue",
            "Dead-flat Baxandall (50%/50%) low-µ ECC82 triode warmth for subtle mix-bus cohesion.",
            TubeVoiceKind.Ecc82StudioConsole, InputSignalKind.StudioDrumBus,
            DriveMv: 150, GainPercent: 56, BassPercent: 50, MidPercent: 50, TreblePercent: 50,
            CathodeBypassEnabled: true, CabVoicing: SpeakerCabVoicing.BypassFlat,
            VariacPercent: 100, PresencePercent: 50, BrightCapEnabled: false, ReverbMixPercent: 0),

        new("Studio", "ECC82 Console Warm Smile EQ (+6 dB)",
            "Rich Baxandall bass & treble lift with juicy ECC82 even-harmonic saturation.",
            TubeVoiceKind.Ecc82StudioConsole, InputSignalKind.AnalogSynthPad,
            DriveMv: 175, GainPercent: 72, BassPercent: 72, MidPercent: 50, TreblePercent: 68,
            CathodeBypassEnabled: true, CabVoicing: SpeakerCabVoicing.BypassFlat,
            VariacPercent: 95, PresencePercent: 54, BrightCapEnabled: false, ReverbMixPercent: 10),

        new("Studio", "6SN7GT 1950s Broadcast Vocal Silk",
            "Octal 6SN7GT → 12BH7A parafeed transformer preamp — rich analog weight & silky top end.",
            TubeVoiceKind.Octal6Sn7MicPreamp, InputSignalKind.HifiAcousticArpeggio,
            DriveMv: 145, GainPercent: 60, BassPercent: 56, MidPercent: 50, TreblePercent: 58,
            CathodeBypassEnabled: true, CabVoicing: SpeakerCabVoicing.BypassFlat,
            VariacPercent: 100, PresencePercent: 54, BrightCapEnabled: false, ReverbMixPercent: 12),

        new("Studio", "ECC83 Preamp Local NFB (Ultra-Clean)",
            "Single ECC83 with CK unbypassed — hear Lab 1's clean local cathode negative feedback!",
            TubeVoiceKind.Ecc83CleanPreamp, InputSignalKind.Pure440HzTone,
            DriveMv: 120, GainPercent: 55, BassPercent: 50, MidPercent: 50, TreblePercent: 50,
            CathodeBypassEnabled: false, CabVoicing: SpeakerCabVoicing.BypassFlat,
            VariacPercent: 100, PresencePercent: 50, BrightCapEnabled: false, ReverbMixPercent: 0),

        // --- Audiophile HiFi, Headphone OTL & Vinyl Phono ---
        new("HiFi", "300B SET Golden H2 Audiophile",
            "Zero-feedback 300B Class A directly-heated triode — liquid midrange & pure warm H2 glow.",
            TubeVoiceKind.Triode300BSet, InputSignalKind.HifiAcousticArpeggio,
            DriveMv: 160, GainPercent: 78, BassPercent: 50, MidPercent: 50, TreblePercent: 50,
            CathodeBypassEnabled: true, CabVoicing: SpeakerCabVoicing.BypassFlat,
            VariacPercent: 100, PresencePercent: 50, BrightCapEnabled: false, ReverbMixPercent: 0),

        new("HiFi", "Triode-Strapped EL84 Micro-SET",
            "ECC81 driving a triode-connected EL84 (G2 tied to Plate) — intimate, sweet Class A sparkle.",
            TubeVoiceKind.TriodeEl84SingleEndedHifi, InputSignalKind.JazzChordMelody,
            DriveMv: 145, GainPercent: 64, BassPercent: 50, MidPercent: 50, TreblePercent: 50,
            CathodeBypassEnabled: true, CabVoicing: SpeakerCabVoicing.BypassFlat,
            VariacPercent: 100, PresencePercent: 52, BrightCapEnabled: false, ReverbMixPercent: 0),

        new("HiFi", "EL34 Balanced Push-Pull (H2 Cancelled)",
            "Matched EL34 Class AB1 pair cancelling even harmonics (H2/H4 → 0%) — crisp audiophile clarity.",
            TubeVoiceKind.PentodeEl34PushPull, InputSignalKind.Pure440HzTone,
            DriveMv: 160, GainPercent: 74, BassPercent: 50, MidPercent: 50, TreblePercent: 50,
            CathodeBypassEnabled: true, CabVoicing: SpeakerCabVoicing.BypassFlat,
            VariacPercent: 100, PresencePercent: 50, BrightCapEnabled: false, ReverbMixPercent: 0),

        new("HiFi", "KT88 43% Ultra-Linear Flagship",
            "Octal 6SN7GT driver + matched KT88 pair with 43% screen-tap feedback — triode grace + authority.",
            TubeVoiceKind.Kt88UltralinearHifi, InputSignalKind.HifiAcousticArpeggio,
            DriveMv: 150, GainPercent: 72, BassPercent: 50, MidPercent: 50, TreblePercent: 50,
            CathodeBypassEnabled: true, CabVoicing: SpeakerCabVoicing.BypassFlat,
            VariacPercent: 100, PresencePercent: 50, BrightCapEnabled: false, ReverbMixPercent: 0),

        new("HiFi", "ECC88 SRPP 300 Ω Headphone OTL",
            "Stacked totem-pole ECC88 (6DJ8) Class A stage driving 300 Ω audiophile headphones directly.",
            TubeVoiceKind.Ecc88SrppHeadphone, InputSignalKind.JazzChordMelody,
            DriveMv: 150, GainPercent: 70, BassPercent: 50, MidPercent: 50, TreblePercent: 50,
            CathodeBypassEnabled: true, CabVoicing: SpeakerCabVoicing.BypassFlat,
            VariacPercent: 100, PresencePercent: 50, BrightCapEnabled: false, ReverbMixPercent: 0),

        new("HiFi · Phono", "Dual-ECC83 Passive RIAA Vinyl Preamp",
            "Precision 3180 / 318 / 75 µs passive RIAA vinyl equalization (+17 dB bass / −19 dB treble).",
            TubeVoiceKind.Ecc83RiaaPhono, InputSignalKind.HifiAcousticArpeggio,
            DriveMv: 5, GainPercent: 50, BassPercent: 50, MidPercent: 50, TreblePercent: 50,
            CathodeBypassEnabled: false, CabVoicing: SpeakerCabVoicing.BypassFlat,
            VariacPercent: 100, PresencePercent: 50, BrightCapEnabled: false, ReverbMixPercent: 0),
    };
}
