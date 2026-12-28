"""Additional high-value diagrams and plots for the Tube Hub, Audio Wave Lab, Triode/Pentode guides, and key Tube Labs."""
import math

from koren_guide import (_Panel, _halo_text)
from plotting import (Figure, GRID, INK, MUTED, ORANGE, TEAL)
from schematic_primitives import (
    DANGER, INDIGO, SLATE, TINT_DANGER, TINT_ORANGE, TINT_SLATE, TINT_TEAL, TINT_WARN,
    banner, cap_h, cap_v, gnd, jdot, pentode, pin_dot, rail, resistor_h, resistor_v,
    speaker, stage_box, transformer, triode, wire,
)


def _draw_tube_master_map():
    f = Figure(
        "Complete Tube Amplifier Anatomy: Where All 19 Junior Labs Fit!",
        "Master signal-flow block map showing how Labs 1 through 19 map onto every stage of a real vacuum-tube amplifier, its power supply, and the real-time SPICE audio engine.",
        412,
    )
    f.text(26, 56, "Every tube lab zooms into one real block of an amplifier — follow the signal from pickup/vinyl all the way to the speaker!",
           MUTED, 12.1, "start")

    # Row 1: Analog Signal Chain (Labs 1, 4, 5, 7, 9, 11, 17, 18)
    f.rect(26, 72, 748, 118, TINT_TEAL, "#9ecfd4", 9)
    f.text(40, 91, "1. Audio Signal Path (From Millivolts to Loudspeakers)", TEAL, 10.8, "start", bold=True)
    stages = [
        (38, 102, 112, 74, "Input / Preamp", "Labs 1, 5, 11\nSelf-Bias, Cc, RIAA", TINT_SLATE, INK),
        (166, 102, 124, 74, "Overdrive & EQ", "Labs 4, 9, 18\nClip, Bright, SLO", TINT_WARN, ORANGE),
        (306, 102, 116, 74, "Phase Splitter", "Lab 7\nLTP / Cathodyne", TINT_SLATE, INDIGO),
        (438, 102, 130, 74, "Power Tubes", "Labs 2, 10, 17\nPush-Pull, SOA, UL", TINT_DANGER, DANGER),
        (584, 102, 178, 74, "Real OPT → Speaker", "Labs 3, 6, 19\nN² Match, NFB, Iron", TINT_TEAL, TEAL),
    ]
    for i, (x, y, w, h, t, s, bg, col) in enumerate(stages):
        stage_box(f, x, y, w, h, t, s, bg, col, col)
        if i < len(stages) - 1:
            nx = stages[i + 1][0]
            f.arrow(x + w, y + h / 2, nx - 2, y + h / 2, INK, 2.0)

    # Row 2: Power Supply (Labs 8, 19) + NFB Loop (Lab 6)
    f.rect(26, 200, 366, 78, TINT_WARN, "#e7bfa9", 9)
    f.text(40, 219, "2. Iron Power Supply & Sag (Labs 8 & 19)", ORANGE, 10.4, "start", bold=True)
    stage_box(f, 40, 228, 104, 40, "3-Winding PT", "HV + 6.3V + 5V", TINT_SLATE, INDIGO, INDIGO)
    f.arrow(144, 248, 162, 248, ORANGE, 1.8)
    stage_box(f, 164, 228, 100, 40, "5AR4 / 5U4", "Blues Sag!", TINT_WARN, ORANGE, ORANGE)
    f.arrow(264, 248, 282, 248, ORANGE, 1.8)
    stage_box(f, 284, 228, 96, 40, "B+1 / 2 / 3", "Choke + RC", TINT_TEAL, TEAL, TEAL)

    f.rect(408, 200, 366, 78, TINT_SLATE, INDIGO, 9)
    f.text(422, 219, "3. Real-Time SPICE Audio Engine (Labs 12–16)", INDIGO, 10.4, "start", bold=True)
    stage_box(f, 422, 228, 84, 40, "4× 192kHz", "Lab 15", TINT_TEAL, TEAL, TEAL)
    f.arrow(506, 248, 518, 248, INDIGO, 1.8)
    stage_box(f, 520, 228, 118, 40, "FIXEDTRAP+Koren", "Labs 12, 13, 14", TINT_WARN, ORANGE, ORANGE)
    f.arrow(638, 248, 650, 248, INDIGO, 1.8)
    stage_box(f, 652, 228, 110, 40, "Schur 2×2 MNA", "Lab 16 (6 µs!)", TINT_TEAL, INDIGO, INDIGO)

    # Row 3: Output / Listening Bridge
    f.rect(26, 288, 748, 62, TINT_SLATE, GRID, 9)
    f.text(400, 309, "From Equations → Interactive Labs → Audible Sound!", INK, 11.2, "middle", bold=True)
    f.text(400, 329, "Render offline stereo .WAVE comparisons OR play your real guitar live through all 20 amps in TubeAudioStudio!", TEAL, 9.8, "middle", bold=True)

    banner(f, 360, "Start Anywhere:  Beginners → Labs 1–5 (Core Tone)  ·  Builders → Labs 6–11 & 17–19  ·  DSP/SPICE Devs → Labs 12–16!",
           "Compare with the Transistor Preamp & Power Amp Guides to see why solid-state amps drop both giant iron transformers!")
    f.diagram("tube-amp-master-map")


def _draw_tube_audio_wave_pipeline():
    f = Figure(
        "Hear Your Tubes: Offline .WAVE Re-Amping vs. Live WASAPI Studio Pipeline",
        "Dual architecture diagram comparing offline SPICE .WAVE stereo re-amping against the real-time 4x oversampled WASAPI low-latency guitar processing chain in TubeAudioStudio.",
        378,
    )
    f.text(26, 56, "Two ways to hear your SPICE tube netlists: exact offline .WAVE files from any console app, or live sub-10 ms WASAPI guitar playing!",
           MUTED, 12.1, "start")

    # Top row: Offline .WAVE Re-Amping
    f.rect(26, 74, 748, 108, TINT_TEAL, "#9ecfd4", 9)
    f.text(40, 94, "Path A — Offline SPICE .WAVE Re-Amping (Pure Netlist, Zero Audio Drivers Needed!)", TEAL, 10.6, "start", bold=True)
    stage_box(f, 40, 106, 136, 62, "Dry Guitar WAV", "V1 in 0 WAVE\nwavefile=\"dry.wav\"", TINT_SLATE, INK, INK)
    f.arrow(176, 137, 204, 137, TEAL, 2.0)
    stage_box(f, 206, 106, 166, 62, "Full SPICE .TRAN", "ECC83 / EL34 / 300B\n+ Real Caps & Blocking", TINT_WARN, ORANGE, ORANGE)
    f.arrow(372, 137, 400, 137, TEAL, 2.0)
    stage_box(f, 402, 106, 166, 62, ".WAVE Output", ".WAVE out.wav 16 44100\nV(dry) V(tube_out)", TINT_TEAL, TEAL, TEAL)
    f.arrow(568, 137, 596, 137, TEAL, 2.0)
    stage_box(f, 598, 106, 160, 62, "Stereo A/B WAV", "Left = Dry Clean\nRight = Warm Tube!", TINT_SLATE, INDIGO, INDIGO)

    # Bottom row: Live WASAPI Real-Time Studio
    f.rect(26, 194, 748, 116, TINT_WARN, "#e7bfa9", 9)
    f.text(40, 214, "Path B — Live Real-Time Guitar Rig (samples/tube-audio-studio · WASAPI < 10 ms!)", ORANGE, 10.6, "start", bold=True)
    stage_box(f, 40, 226, 118, 68, "USB Guitar In", "WASAPI Capture\n48 kHz Float", TINT_SLATE, INK, INK)
    f.arrow(158, 260, 180, 260, ORANGE, 2.0)
    stage_box(f, 182, 226, 164, 68, "4× Oversampling", "192 kHz Upsample\nKills Aliasing Fizz!", TINT_TEAL, TEAL, TEAL)
    f.arrow(346, 260, 368, 260, ORANGE, 2.0)
    stage_box(f, 370, 226, 178, 68, "FastKoren MNA", "FIXEDTRAP + Schur 2×2\nLive Knobs (~6 µs!)", TINT_WARN, ORANGE, ORANGE)
    f.arrow(548, 260, 570, 260, ORANGE, 2.0)
    stage_box(f, 572, 226, 186, 68, "Cab IR + Reverb", "12\" Guitar Speaker Sim\n→ Live Speakers / WAV", TINT_SLATE, INDIGO, INDIGO)

    banner(f, 326, "Why Guitar Distortion Needs a Speaker Cabinet Filter (Cab IR):  Raw Preamp Overdrive Has Buzz Up to 15 kHz!",
           "A real 12\" guitar speaker naturally rolls off past ~5 kHz — turning harsh fuzz into creamy rock tone!")
    f.diagram("tube-audio-wave-pipeline")


def _draw_triode_circuits_schematic():
    f = Figure(
        "One Triode, Two Classic Circuits: Common-Cathode Gain vs. Cathode Follower",
        "Side-by-side schematics comparing an inverting ECC83 common-cathode voltage amplifier against a non-inverting 12BH7A cathode follower buffer.",
        396,
    )
    f.text(26, 56, "Same 3-pin triode, two completely different superpowers: take output from Plate P for −59× boost, or Cathode K for low-Z drive!",
           MUTED, 12.1, "start")

    # Left: Common-Cathode Gain Stage (output on Plate)
    f.rect(26, 72, 366, 264, TINT_TEAL, "#9ecfd4", 10)
    f.text(209, 94, "1. Common-Cathode Voltage Gain (ECC83)", TEAL, 11.8, "middle", bold=True)
    f.text(209, 109, "Output from PLATE (P) → Big −59× Inverted Boost!", MUTED, 9.0, "middle")

    rail(f, 196, 134, "B+ (+250 V)", ORANGE)
    resistor_v(f, 196, 134, 190, "RP", "100 kΩ", INK, "left")
    g1, p1, k1 = triode(f, 196, 218, "ECC83", TEAL)
    pin_dot(f, 76, 218)
    wire(f, [(76, 218), g1], ORANGE, 2.0)
    f.text(68, 222, "In", INK, 9.4, "end", bold=True)
    resistor_v(f, 196, 242, 294, "RK", "1.5 kΩ", INK, "left")
    gnd(f, 196, 294)
    jdot(f, 196, 186, TEAL)
    cap_h(f, 196, 326, 186, "Cc", "22 nF", TEAL)
    pin_dot(f, 326, 186, TEAL)
    f.text(334, 190, "−Out", TEAL, 9.4, "start", bold=True)
    f.text(209, 324, "Gain ≈ −59× · High Z_out (~38 kΩ) · Cin ≈ 99 pF", TEAL, 8.9, "middle", bold=True)

    # Right: Cathode Follower Buffer (output on Cathode)
    f.rect(408, 72, 366, 264, TINT_WARN, "#e7bfa9", 10)
    f.text(591, 94, "2. Cathode Follower Buffer (12BH7A)", ORANGE, 11.8, "middle", bold=True)
    f.text(591, 109, "Output from CATHODE (K) → +0.95×, Ultra-Low Z_out!", MUTED, 9.0, "middle")

    rail(f, 576, 134, "B+ (+250 V)", ORANGE)
    g2, p2, k2 = triode(f, 576, 196, "12BH7A", ORANGE)
    wire(f, [(576, 134), p2], ORANGE, 2.0)
    f.text(620, 152, "No RP!", ORANGE, 8.8, "start", bold=True)
    pin_dot(f, 456, 196)
    wire(f, [(456, 196), g2], ORANGE, 2.0)
    f.text(448, 200, "In", INK, 9.4, "end", bold=True)
    resistor_v(f, 576, 220, 294, "RK", "18 kΩ", INK, "left")
    gnd(f, 576, 294)
    jdot(f, 576, 228, ORANGE)
    cap_h(f, 576, 706, 228, "Cc", "0.1 µF", TEAL)
    pin_dot(f, 706, 228, ORANGE)
    f.text(714, 232, "+Out", ORANGE, 9.4, "start", bold=True)
    f.text(591, 324, "Gain ≈ +0.95× · Low Z_out (~300 Ω!) · Cin ≈ 3 pF!", ORANGE, 8.9, "middle", bold=True)

    banner(f, 348, "Classic Pairing:  Common-Cathode Gain Stage (Boosts Voltage) → Cathode Follower (Drives Tone Stacks & Long Cables!)",
           "Notice the Cathode Follower has NO Miller multiplication because its plate is tied straight to AC ground (B+)!")
    f.diagram("triode-circuits-schematic")


def _draw_pentode_three_modes():
    f = Figure(
        "One EL34 Pentode, Three Wiring Modes: Pentode, Ultra-Linear & Triode-Strapped",
        "Three-column schematic showing how wiring screen grid G2 to B+, to a 43% OPT primary tap, or to the plate transforms the exact same EL34 power tube.",
        406,
    )
    f.text(26, 56, "Move ONE single wire — the Screen Grid (G2) — and the exact same EL34 transforms from rock punch to silky triode HiFi!",
           MUTED, 12.1, "start")

    cards = [
        (26, "1. True Pentode", "G2 tied to steady B+", ORANGE, TINT_WARN, "#e7bfa9",
         "~35–45 W (Max Power!)", "High r_p (~15 kΩ) · Needs NFB"),
        (281, "2. 43% Ultra-Linear", "G2 tied to 43% OPT tap", TEAL, TINT_TEAL, "#9ecfd4",
         "~30–35 W (HiFi Sweet!)", "Medium r_p (~3 kΩ) · Low THD"),
        (536, "3. Triode-Strapped", "G2 tied to Plate (100 Ω)", INDIGO, TINT_SLATE, "#b2c6d4",
         "~16–20 W (Warmest!)", "Low r_p (~900 Ω) · Tight bass"),
    ]
    for idx, (cx, title, sub, col, bg, border, pwr, rp) in enumerate(cards):
        f.rect(cx, 72, 238, 272, bg, border, 10)
        f.text(cx + 119, 93, title, col, 12.2, "middle", bold=True)
        f.text(cx + 119, 108, sub, MUTED, 9.1, "middle")

        tx = cx + 82
        g1, g2, p, k = pentode(f, tx, 212, "EL34", col)
        pin_dot(f, cx + 22, g1[1])
        wire(f, [(cx + 22, g1[1]), g1], ORANGE, 1.9)
        gnd(f, tx, 266)
        wire(f, [k, (tx, 266)], INK, 1.8)

        # OPT primary on top right
        (ptop, ptap, pbot), _ = transformer(f, cx + 186, 162, h=64, ct_pri=(idx == 1), label="OPT", color=INDIGO)
        rail(f, cx + 146, ptop[1], "B+", ORANGE)
        wire(f, [(cx + 146, ptop[1]), ptop], ORANGE, 1.9)
        wire(f, [p, (tx, 180), (cx + 150, 180), (cx + 150, pbot[1]), pbot], INK, 1.9)

        if idx == 0:
            # G2 -> B+ rail
            wire(f, [g2, (cx + 136, g2[1]), (cx + 136, ptop[1]), (cx + 146, ptop[1])], ORANGE, 2.3)
            jdot(f, cx + 146, ptop[1], ORANGE)
        elif idx == 1:
            # G2 -> 43% OPT tap
            wire(f, [g2, (cx + 136, g2[1]), (cx + 136, ptap[1]), ptap], TEAL, 2.3)
            f.text(cx + 142, ptap[1] - 7, "43%", TEAL, 8.4, "start", bold=True)
        else:
            # G2 -> Plate via 100 Ohm resistor!
            wire(f, [g2, (cx + 136, g2[1]), (cx + 136, 180)], INDIGO, 2.3)
            jdot(f, cx + 136, 180, INDIGO)
            f.text(cx + 144, 200, "100 Ω", INDIGO, 8.4, "start", bold=True)

        f.text(cx + 119, 314, pwr, col, 9.4, "middle", bold=True)
        f.text(cx + 119, 330, rp, MUTED, 8.6, "middle")

    banner(f, 356, "Many Boutique Guitar & HiFi Amps Put a 'Pentode / Triode' Toggle Switch on the Back Panel to Flip G2 Between B+ and Plate!",
           "Always include a 470 Ω – 1 kΩ screen stopper resistor in Pentode/UL mode so G2 never melts under overdrive!")
    f.diagram("pentode-three-modes")


def _draw_push_pull_h2_proof():
    f = Figure(
        "Lab 2 Visual Proof: How Push-Pull Erases Even-Harmonic H2 Straight to 0.00%!",
        "Three aligned waveform panels showing Tube A lopsided positive distortion, Tube B mirror-image lopsided distortion, and their center-tapped transformer subtraction yielding a pure symmetric sine.",
        384,
    )
    f.text(26, 56, "Both tubes distort identically in opposite directions — when the OPT subtracts (I_A − I_B), the asymmetric H2 bulge cancels out!",
           MUTED, 12.1, "start")

    # Three side-by-side clean mini-panels: IA, IB, and IA - IB!
    xs = [i / 100.0 for i in range(101)]
    # Model a tube with fundamental + 25% 2nd harmonic (asymmetric top-heavy wave!)
    def ia_fn(t):
        s = math.sin(2.0 * math.pi * t)
        return 0.85 * s + 0.28 * (s * s) + 0.12

    def ib_fn(t):
        s = -math.sin(2.0 * math.pi * t)
        return 0.85 * s + 0.28 * (s * s) + 0.12

    panels = [
        ((46, 114, 260, 276), "1. Tube A Current (I_A)", "+Vin → top stretches, bottom squashes (+H2!)", ORANGE, ia_fn, "H2 = +16.5%"),
        ((298, 114, 512, 276), "2. Tube B Current (I_B)", "−Vin → EXACT same upward H2 bulge!", TEAL, ib_fn, "H2 = +16.5%"),
        ((550, 114, 764, 276), "3. Speaker (I_A − I_B)", "Bulges subtract → PURE symmetric wave!", INDIGO, lambda t: 0.55 * (ia_fn(t) - ib_fn(t)), "H2 = 0.00%!"),
    ]
    for (box, title, sub, col, fn, badge) in panels:
        p = _Panel(f, box, (0.0, 1.0), (-1.2, 1.4), [0, 0.5, 1.0], [-1, 0, 1], title, sub, "One audio cycle", tick_size=9.5, title_size=11.4, sub_size=9.1)
        p.draw_grid()
        f.line(p.x0, p.fy(0.0), p.x1, p.fy(0.0), SLATE, 1.0)
        p.curve([(t, fn(t)) for t in xs], col, 2.8)
        f.rect(box[0] + 54, box[1] + 6, 106, 20, "white", col, 10)
        f.text(box[0] + 107, box[1] + 19.5, badge, col, 9.4, "middle", bold=True)

    f.text(279, 198, "−", INK, 22, "middle", bold=True)
    f.text(531, 198, "=", INK, 22, "middle", bold=True)

    banner(f, 330, "Two-Line Algebra Proof:   I_A = +a₁·x + a₂·x²   &   I_B = −a₁·x + a₂·x²    ⇒    I_A − I_B = 2·a₁·x  (a₂·x² VANISHES!)",
           "Notice odd harmonics (a₃·x³) keep opposite signs and ADD together — which is why push-pull power crunch is crisp odd H3!")
    f.diagram("tube-lab-push-pull-waveforms")


def _draw_guitar_rig_signal_flow():
    f = Figure(
        "Lab 4 Signal Chain: Inside a Classic 4-Stage High-Gain Guitar Tube Preamp",
        "Voltage buildup diagram tracing a 50 mV guitar pickup signal through clean boost, volume/bright control, crunch clipping, cold-clipper, cathode follower, and passive FMV tone stack.",
        366,
    )
    f.text(26, 56, "Watch a tiny 50 mV guitar string grow over 1,600× through cascaded ECC83 stages — shaping feel before hitting the tone stack!",
           MUTED, 12.1, "start")

    f.rect(26, 72, 748, 228, TINT_SLATE, GRID, 10)
    chain = [
        (40, "Guitar", "50 mVpk", "10 kΩ pickup", TINT_SLATE, INK),
        (146, "V1A Clean", "2.5 Vpk", "Self-bias 50×", TINT_TEAL, TEAL),
        (256, "Gain+Bright", "0–2.5 V", "1 MΩ + 120 pF", TINT_SLATE, INDIGO),
        (366, "V1B Crunch", "45 Vpk!", "Grid-diode clip", TINT_WARN, ORANGE),
        (476, "V2A Cold", "80 Vpk!", "39 kΩ SLO clip", TINT_DANGER, DANGER),
        (586, "V2B Buffer", "76 Vpk", "Cathode Fol.", TINT_TEAL, TEAL),
        (690, "FMV Tone", "25 Vpk", "500 Hz scoop", TINT_WARN, ORANGE),
    ]
    for i, (x, title, lvl, sub, bg, col) in enumerate(chain):
        w = 88 if i == 0 or i == len(chain) - 1 else 92
        stage_box(f, x, 104, w, 92, title, f"{lvl}\n{sub}", bg, col, col)
        if i < len(chain) - 1:
            nx = chain[i + 1][0]
            f.arrow(x + w, 150, nx - 2, 150, INK, 1.9)

    # Bottom voltage-level ramp bar
    f.text(40, 224, "Signal Swing Evolution:", INK, 9.6, "start", bold=True)
    bars = [(84, 6, TEAL), (192, 18, TEAL), (302, 20, INDIGO), (412, 46, ORANGE), (522, 62, DANGER), (632, 60, TEAL), (734, 34, ORANGE)]
    for bx, bh, col in bars:
        f.rect(bx - 16, 286 - bh, 32, bh, col, radius=3)
    f.text(412, 232, "CLIPPING STARTS HERE!", DANGER, 8.8, "middle", bold=True)

    banner(f, 314, "Why Marshall JCM800 Puts a Cathode Follower (V2B) Right Before the FMV Tone Stack:  Low Z_out Stops Tone Pots From Loading V2A!",
           "Fender puts the tone stack after V1A (clean sparkle); Marshall puts it after clipping (sculpts overdrive harmonics)!")
    f.diagram("tube-lab-guitar-rig-signal-flow")


def _draw_power_supply_sag_comparison():
    f = Figure(
        "Lab 8 Comparison: Silicon vs. 5AR4 vs. 5U4GB Blues Sag on a Power-Chord Burst",
        "Transient B+ rail voltage plot comparing stiff silicon 1N4007 diodes against 5AR4 and 5U4GB vacuum rectifiers during a sudden 250 mA guitar chord burst on the left, and B+1 to B+3 ripple rejection on the right.",
        392,
    )
    f.text(26, 56, "Strike a loud power chord and output tubes gulp 3× current — vacuum rectifiers drop B+ smoothly for musical compression ('bloom')!",
           MUTED, 12.1, "start")

    # Left panel: B+1 transient sag during 20 ms..100 ms chord burst (80 mA idle -> 260 mA chord -> 80 mA release)
    p1 = _Panel(
        f, (58, 108, 392, 316), (0.0, 160.0), (290.0, 385.0),
        [0, 40, 80, 120, 160], [300, 320, 340, 360, 380],
        "1. B+1 Voltage Sag During a Hard Power Chord",
        "Idle (80 mA) → Chord Burst (260 mA, 25–95 ms) → Release",
        "Time (ms)  ·  Main Power Rail B+1 (V)",
    )
    p1.shade_x(25.0, 95.0, TINT_WARN, "Power Chord!", 0.91, ORANGE, 8.8)
    p1.draw_grid()

    def sim_sag(v_open, r_rect, c_uf=47.0):
        c = c_uf * 1e-6
        v = v_open - 0.08 * r_rect
        dt = 0.001  # 1 ms
        pts = []
        for ms in range(161):
            i_load = 0.26 if (25 <= ms <= 95) else 0.08
            v_target = v_open - i_load * r_rect
            tau = r_rect * c * 4.5 + 0.004  # realistic charging/recovery envelope
            v += (v_target - v) * (dt / tau)
            pts.append((float(ms), v))
        return pts

    p1.curve(sim_sag(378.0, 35.0), TEAL, 2.7)         # Silicon 1N4007 (stiff!)
    p1.curve(sim_sag(368.0, 110.0), INDIGO, 2.6)      # 5AR4 / GZ34 (classic Marshall/Vox)
    p1.curve(sim_sag(358.0, 220.0), ORANGE, 2.8, "6 3")  # 5U4GB (deep blues tweed sag!)

    _halo_text(f, p1.fx(155.0), p1.fy(377.0), "Silicon 1N4007 (−6 V tight!)", TEAL, 8.3, "end", True)
    _halo_text(f, p1.fx(155.0), p1.fy(359.0), "5AR4 / GZ34 (−20 V classic)", INDIGO, 8.3, "end", True)
    _halo_text(f, p1.fx(92.0), p1.fy(305.0), "5U4GB (−40 V blues sag!)", ORANGE, 8.4, "middle", True)

    # Right panel: Multi-node 120 Hz Ripple Rejection bars (B+1 -> B+2 -> B+3)
    f.text(448, 84, "2. 120 Hz Hum Rejection Down the B+ Ladder", INK, 13.0, "start", bold=True)
    f.text(448, 99, "Each RC / Choke filter node strips another 20–30 dB of buzz!", MUTED, 10.6, "start")

    nodes = [
        ("B+1 (Power Plates)", 14.5, ORANGE, "14.5 Vpp (cancels in PP OPT!)"),
        ("B+2 (Screen Grids)", 0.95, INDIGO, "0.95 Vpp (after 5 H Choke!)"),
        ("B+3 (Preamp V1)", 0.04, TEAL, "0.04 Vpp (−51 dB silent!)"),
    ]
    bx0, bmax = 456.0, 290.0
    for idx, (lbl, vpp, col, note) in enumerate(nodes):
        y = 128 + idx * 58
        f.text(bx0, y, lbl, col, 10.2, "start", bold=True)
        # Log bar so 0.04, 0.95, 14.5 all show clearly!
        bw = max(12.0, bmax * ((math.log10(vpp) - math.log10(0.02)) / (math.log10(20.0) - math.log10(0.02))))
        f.rect(f"{bx0:.1f}", f"{y + 8:.1f}", f"{bw:.1f}", "22", col, radius=4)
        _halo_text(f, bx0 + min(bw + 8, 172), y + 23, note, INK, 8.8, "start", True)

    f.rect(452, 316, 322, 46, TINT_TEAL, "#9ecfd4", 7)
    f.text(613, 334, "Why Preamp Tubes Need Separate B+3 Decoupling:", TEAL, 9.3, "middle", bold=True)
    f.text(613, 350, "Stops 120 Hz buzz AND prevents low-frequency 'motorboating'!", INK, 8.7, "middle", bold=True)

    f.save("tube-lab-power-supply-sag-comparison", "")


def _draw_soa_thermal_diagram():
    f = Figure(
        "Lab 10 Visual Guide: EL34 Load Lines vs. the 25 W Hyperbolic Red-Plating Wall",
        "Plate voltage versus current diagram showing the 25-watt hyperbolic safe operating area boundary for an EL34 alongside safe Class A, safe Class AB1, and dangerous over-biased red-plating operating points.",
        388,
    )
    f.text(26, 56, "Stay under the curved 25 W hyperbola at idle! Class AB1 peaks can briefly step above it because average heat stays safe!",
           MUTED, 12.1, "start")

    p1 = _Panel(
        f, (58, 108, 458, 314), (0.0, 480.0), (0.0, 220.0),
        [0, 100, 200, 300, 400], [0, 50, 100, 150, 200],
        "EL34 Plate Safe Operating Area (P_a_max = 25 W)",
        "Curved boundary: I_p = 25 W / V_p  (above = red-plating!)",
        "Plate Voltage V_pk (V)  ·  Plate Current I_p (mA)",
    )
    # Shade danger zone above 25 W hyperbola
    poly_pts = [(p1.fx(480.0), p1.fy(220.0)), (p1.fx(113.6), p1.fy(220.0))]
    for v in range(114, 481, 4):
        poly_pts.append((p1.fx(float(v)), p1.fy(min(220.0, 25000.0 / v))))
    pts_str = " ".join(f"{x:.1f},{y:.1f}" for x, y in poly_pts)
    f.content.append(f'<polygon points="{pts_str}" fill="{TINT_DANGER}" stroke="none"/>')
    p1.draw_grid()

    # 25 W hyperbola & 70% (17.5 W) idle guide
    p1.curve([(float(v), 25000.0 / v) for v in range(114, 481, 3)], DANGER, 3.0)
    p1.curve([(float(v), 17500.0 / v) for v in range(80, 481, 3)], TEAL, 2.0, "6 4")

    # Class AB1 load line (B+ = 360 V, Q = 45 mA -> 16.2 W safe idle, swings up to 210 mA @ 60 V!)
    p1.curve([(60.0, 205.0), (360.0, 45.0), (450.0, 0.0)], INDIGO, 2.8)
    f.dot(p1.fx(360.0), p1.fy(45.0), TEAL)      # Safe AB1 Q-point (16.2 W)
    f.dot(p1.fx(360.0), p1.fy(95.0), DANGER)    # Dangerous red-plating Q-point (34.2 W!)

    _halo_text(f, p1.fx(355.0), p1.fy(188.0), "RED-PLATING ZONE (> 25 W!)", DANGER, 9.2, "middle", True)
    _halo_text(f, p1.fx(360.0), p1.fy(110.0), "Bad Idle: 95 mA (34 W!)", DANGER, 8.5, "middle", True)
    _halo_text(f, p1.fx(350.0), p1.fy(24.0), "Safe AB1 Idle: 45 mA (16 W)", TEAL, 8.5, "middle", True)
    _halo_text(f, p1.fx(180.0), p1.fy(155.0), "Class AB1 Load Line", INDIGO, 8.6, "start", True)

    # Right summary card
    f.rect(482, 108, 292, 206, TINT_SLATE, GRID, 10)
    f.text(628, 130, "Why Peak Excursions Are Safe", INK, 11.4, "middle", bold=True)
    stage_box(f, 496, 144, 264, 48, "1. Thermal Inertia (Seconds!)", "Metal plates average heat over cycles — brief audio peaks above 25 W stay cool!", TINT_TEAL, TEAL, TEAL)
    stage_box(f, 496, 200, 264, 48, "2. Use the 70% Rule at Idle", "Target I_idle = 0.70 × P_max / B+ (≈ 48 mA @ 360 V on EL34)", TINT_WARN, ORANGE, ORANGE)
    stage_box(f, 496, 256, 264, 48, "3. Watch Screen G2 Too!", "At low V_p (left end of load line), I_g2 spikes — always fit 1 kΩ R_g2!", TINT_DANGER, DANGER, DANGER)

    banner(f, 338, "Golden Bias Formula:   I_idle (Class AB1)  ≈  0.70 × P_a_max / B+    (EL34: 0.70 × 25 W ÷ 360 V ≈ 48.6 mA!)",
           "In Class A Single-Ended amps, bias up to 90–100% of P_a_max — plate dissipation actually DROPS when music plays!")
    f.diagram("tube-lab-soa-thermal")


def _draw_riaa_eq_mirror():
    f = Figure(
        "Lab 11 Visual Guide: Vinyl Cutting vs. Tube Phono Playback = Flat 0 dB!",
        "Log-frequency Bode diagram illustrating how the RIAA record-cutting curve and the complementary tube phono playback EQ cancel each other into a flat 20 Hz to 20 kHz response.",
        384,
    )
    f.text(26, 56, "Records cut deep bass (−20 dB) so grooves don't collide and boost treble (+20 dB) above hiss — your phono preamp mirrors it flat!",
           MUTED, 12.1, "start")

    p1 = _Panel(
        f, (62, 108, 766, 306), (1.3, 4.3), (-24.0, 24.0),
        [1.3, 2.0, 3.0, 4.0, 4.3], [-20, -10, 0, 10, 20],
        "RIAA Exact Mirror Symmetry Across 20 Hz – 20 kHz (Normalized at 1 kHz = 0 dB)",
        "50.05 Hz (3180 µs)  ·  500.5 Hz (318 µs)  ·  2122 Hz (75 µs)",
        "log10(Frequency in Hz): 1.3=20 Hz · 2=100 Hz · 3=1 kHz · 4=10 kHz · 4.3=20 kHz",
    )
    p1.shade_x(1.3, 2.0, TINT_WARN, "Bass Boost (+20 dB)", 0.90, ORANGE, 9.0)
    p1.shade_x(3.33, 4.3, TINT_TEAL, "Treble Cut (−20 dB)", 0.90, TEAL, 9.0)
    p1.draw_grid()

    def riaa_play_db(freq):
        w = 2.0 * math.pi * freq
        # H_play(jw) = (1 + j*w*318us) / ((1 + j*w*3180us)*(1 + j*w*75us))
        num = math.hypot(1.0, w * 318e-6)
        den = math.hypot(1.0, w * 3180e-6) * math.hypot(1.0, w * 75e-6)
        return 20.0 * math.log10(num / den)

    ref_1k = riaa_play_db(1000.0)
    lfs = [1.3 + 3.0 * i / 150.0 for i in range(151)]
    play_pts = [(lf, riaa_play_db(10 ** lf) - ref_1k) for lf in lfs]
    cut_pts = [(lf, -(riaa_play_db(10 ** lf) - ref_1k)) for lf in lfs]

    p1.curve(cut_pts, ORANGE, 2.6, "6 4")
    p1.curve(play_pts, TEAL, 3.0)
    p1.curve([(1.3, 0.0), (4.3, 0.0)], INDIGO, 2.4)

    # Mark the 3 magic corner frequencies
    for fc, lbl in ((50.05, "50 Hz"), (500.5, "500 Hz"), (2122.0, "2.12 kHz")):
        lfc = math.log10(fc)
        val = riaa_play_db(fc) - ref_1k
        f.dot(p1.fx(lfc), p1.fy(val), TEAL)
        _halo_text(f, p1.fx(lfc), p1.fy(val - 3.6), lbl, TEAL, 8.6, "middle", True)

    _halo_text(f, p1.fx(1.62), p1.fy(16.5), "Tube Phono Playback (+20 dB bass!)", TEAL, 9.2, "start", True)
    _halo_text(f, p1.fx(1.62), p1.fy(-16.5), "Vinyl Lathe Cutting Curve (−20 dB bass)", ORANGE, 9.2, "start", True)
    _halo_text(f, p1.fx(3.0), p1.fy(3.2), "Sum = FLAT 0.0 dB Music!", INDIGO, 9.6, "middle", True)

    banner(f, 336, "Why Playing a Turntable Into a Line Input Sounds Tinny & Quiet:  Missing +40 dB Gain AND Missing +20 dB Bass / −20 dB Treble!",
           "Passive RIAA places R1/C1/R2/C2 between two ECC83 stages so there is zero global feedback loop instability!")
    f.diagram("tube-lab-riaa-eq-curve")


def _draw_opt_pt_physical_anatomy():
    f = Figure(
        "Lab 19 Physical Iron Guide: Interleaved Windings, Air Gaps & 90° Chassis Mounting",
        "Three physical construction diagrams showing interleaved P-S-P-S-P output transformer windings, single-ended paper air gaps versus push-pull interleaved laminations, and 90-degree orthogonal PT to OPT chassis mounting.",
        400,
    )
    f.text(26, 56, "Why real transformer craftsmanship matters: winding geometry controls treble, air gaps stop DC saturation, and 90° layout kills hum!",
           MUTED, 12.1, "start")

    # Card 1: Interleaved Windings (P-S-P-S-P)
    f.rect(26, 72, 238, 266, TINT_TEAL, "#9ecfd4", 10)
    f.text(145, 93, "1. Interleaved OPT Bobbin", TEAL, 11.8, "middle", bold=True)
    f.text(145, 108, "Slashes L_leak 10× (treble > 60 kHz!)", MUTED, 8.7, "middle")

    # Cheap non-interleaved vs HiFi interleaved stack
    f.text(85, 130, "Cheap (k=0.99)", DANGER, 8.8, "middle", bold=True)
    f.rect(50, 138, 70, 56, TINT_WARN, ORANGE, 3)
    f.text(85, 170, "PRI", ORANGE, 10.0, "middle", bold=True)
    f.rect(50, 194, 70, 56, TINT_SLATE, TEAL, 3)
    f.text(85, 226, "SEC", TEAL, 10.0, "middle", bold=True)
    f.text(85, 266, "Dead @ 3 kHz!", DANGER, 8.4, "middle", bold=True)

    f.text(204, 130, "HiFi (k=0.9997)", TEAL, 8.8, "middle", bold=True)
    layers = [("P1", TINT_WARN, ORANGE), ("S1", TINT_TEAL, TEAL), ("P2", TINT_WARN, ORANGE), ("S2", TINT_TEAL, TEAL), ("P3", TINT_WARN, ORANGE)]
    for i, (lbl, bg, col) in enumerate(layers):
        f.rect(169, 138 + i * 22.4, 70, 22.4, bg, col, 2)
        f.text(204, 152 + i * 22.4, lbl, col, 8.8, "middle", bold=True)
    f.text(204, 266, "Flat past 60 kHz!", TEAL, 8.4, "middle", bold=True)
    f.text(145, 314, "Alternating P-S-P-S-P sandwiches", INK, 8.8, "middle", bold=True)
    f.text(145, 328, "trap stray flux tightly between coils!", MUTED, 8.4, "middle")

    # Card 2: SE Paper Air Gap vs PP Interleaved E-I
    f.rect(281, 72, 238, 266, TINT_WARN, "#e7bfa9", 10)
    f.text(400, 93, "2. SE Air Gap vs. PP Core", ORANGE, 11.8, "middle", bold=True)
    f.text(400, 108, "Why Single-Ended iron weighs 2× more!", MUTED, 8.7, "middle")

    # Top: SE E-I + Paper Gap
    f.text(400, 132, "Single-Ended (50–90 mA DC!)", ORANGE, 9.0, "middle", bold=True)
    f.rect(318, 140, 108, 52, "#cad7e0", INK, 3)
    f.text(372, 170, "All 'E' Stacks", INK, 9.2, "middle", bold=True)
    f.rect(428, 140, 8, 52, "#fde68a", ORANGE, 1)  # 0.2 mm paper gap!
    f.rect(438, 140, 44, 52, "#cad7e0", INK, 3)
    f.text(460, 170, "'I'", INK, 9.5, "middle", bold=True)
    f.text(400, 206, "0.2 mm paper gap prevents DC saturation!", ORANGE, 8.4, "middle", bold=True)

    # Bottom: PP Interleaved (No Gap!)
    f.text(400, 234, "Push-Pull (DC Cancels in CT!)", TEAL, 9.0, "middle", bold=True)
    f.rect(318, 242, 164, 50, "#b8d6da", TEAL, 3)
    f.text(400, 271, "Interleaved E-I (NO GAP!)", TEAL, 9.2, "middle", bold=True)
    f.text(400, 314, "Zero net DC flux in Push-Pull", INK, 8.8, "middle", bold=True)
    f.text(400, 328, "→ huge L_pri from compact iron!", MUTED, 8.4, "middle")

    # Card 3: 90° Orthogonal Chassis Layout
    f.rect(536, 72, 238, 266, TINT_SLATE, INDIGO, 10)
    f.text(655, 93, "3. 90° Chassis Hum Rule", INDIGO, 11.8, "middle", bold=True)
    f.text(655, 108, "Cuts 50/60 Hz hum pickup > 20 dB!", MUTED, 8.7, "middle")

    # Chassis top-view box
    f.rect(558, 126, 194, 152, "white", SLATE, 6)
    f.text(655, 142, "AMP CHASSIS (TOP VIEW)", SLATE, 8.2, "middle", bold=True)
    # PT oriented vertically
    f.rect(574, 162, 54, 88, TINT_WARN, ORANGE, 4)
    f.text(601, 202, "PT", ORANGE, 11.0, "middle", bold=True)
    f.text(601, 217, "60 Hz", MUTED, 8.4, "middle")
    f.arrow(601, 158, 601, 148, ORANGE, 1.8)
    f.arrow(601, 254, 601, 264, ORANGE, 1.8)
    # OPT rotated 90 degrees horizontally!
    f.rect(658, 184, 80, 44, TINT_TEAL, TEAL, 4)
    f.text(698, 204, "OPT", TEAL, 11.0, "middle", bold=True)
    f.text(698, 219, "90°!", TEAL, 8.8, "middle", bold=True)
    f.arrow(654, 206, 644, 206, TEAL, 1.8)
    f.arrow(742, 206, 750, 206, TEAL, 1.8)

    f.text(655, 298, "B-fields cross at 90° → ZERO pickup!", INDIGO, 8.8, "middle", bold=True)
    f.text(655, 314, "Test with headphones on OPT secondary", MUTED, 8.3, "middle")
    f.text(655, 328, "BEFORE drilling chassis holes!", INK, 8.5, "middle", bold=True)

    banner(f, 350, "Every Great Tube Amp Sounds Quiet & Wideband Because of Iron Physics — Not Just the Tubes!",
           "Always fuse the PT mains primary and keep high-voltage B+ filter caps safely discharged before working inside!")
    f.diagram("tube-lab-output-power-transformer-anatomy")


def draw():
    _draw_tube_master_map()
    _draw_tube_audio_wave_pipeline()
    _draw_triode_circuits_schematic()
    _draw_pentode_three_modes()
    _draw_push_pull_h2_proof()
    _draw_guitar_rig_signal_flow()
    _draw_power_supply_sag_comparison()
    _draw_soa_thermal_diagram()
    _draw_riaa_eq_mirror()
    _draw_opt_pt_physical_anatomy()


if __name__ == "__main__":
    draw()
