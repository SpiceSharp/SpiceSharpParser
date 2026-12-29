"""Schematic and architecture SVG diagrams for all 19 Junior Tube Circuit & SPICE Labs."""
from plotting import (Figure, GRID, INK, MUTED, ORANGE, TEAL)
from schematic_primitives import (
    DANGER, INDIGO, SLATE, TINT_DANGER, TINT_ORANGE, TINT_SLATE, TINT_TEAL, TINT_WARN,
    banner, cap_h, cap_v, diode_v, gnd, inductor_h, jdot, pentode, pin_dot, rail,
    resistor_h, resistor_v, speaker, stage_box, transformer, triode, wire,
)


def _lab01_self_bias():
    f = Figure(
        "Lab 1 Schematic: Self-Bias Cathode Resistor (RK) & Bypass Cap (CK)",
        "Schematic of a self-biased ECC83 triode stage showing RG tying the grid to 0 V, RK lifting the cathode to +1.32 V, and CK providing an AC ground shortcut.",
        378,
    )
    f.text(26, 56, "Grid sits at 0 V DC — cathode current through RK lifts K to +1.32 V, giving Vgk = −1.32 V with ZERO negative battery!",
           MUTED, 12.1, "start")

    f.rect(26, 72, 412, 246, TINT_SLATE, GRID, 10)
    rail(f, 240, 102, "B+ (+250 V)", ORANGE)
    resistor_v(f, 240, 102, 166, "RP", "100 kΩ", INK, "left")
    g, p, k = triode(f, 240, 194, "ECC83", INK)
    wire(f, [(240, 166), p], INK, 1.9)
    jdot(f, 240, 162)
    wire(f, [(240, 162), (296, 162)], INK, 1.9)
    cap_h(f, 296, 368, 162, "Cc", "22 nF", TEAL)
    pin_dot(f, 368, 162)
    f.text(376, 166, "Out", INK, 9.5, "start", bold=True)
    f.text(248, 152, "+172 V DC", ORANGE, 8.4, "start", bold=True)

    # Input + RG to ground
    cap_h(f, 64, 142, 194, "Cin", "22 nF", TEAL)
    pin_dot(f, 64, 194)
    f.text(56, 198, "In", INK, 9.5, "end", bold=True)
    wire(f, [(142, 194), g], ORANGE, 1.9)
    jdot(f, 142, 194)
    resistor_v(f, 142, 194, 286, "RG", "1 MΩ", INK, "left")
    gnd(f, 142, 286)
    f.text(176, 186, "0 V DC", TEAL, 8.6, "middle", bold=True)

    # RK || CK under cathode
    resistor_v(f, 240, 218, 286, "RK", "1.5 kΩ", ORANGE, "left")
    jdot(f, 240, 224)
    wire(f, [(240, 224), (318, 224)], TEAL, 1.9)
    cap_v(f, 318, 224, 286, "CK", "22 µF", TEAL, "right")
    wire(f, [(240, 286), (318, 286)], INK, 1.9)
    jdot(f, 240, 286)
    gnd(f, 240, 286)
    f.text(280, 218, "+1.32 V!", ORANGE, 8.8, "middle", bold=True)

    # Right explanation box
    f.rect(456, 72, 318, 246, TINT_TEAL, "#9ecfd4", 10)
    f.text(615, 96, "How RK & CK Split DC vs. AC", TEAL, 12.6, "middle", bold=True)
    stage_box(f, 474, 114, 282, 54, "DC Bias Path (through RK)", "I_k × 1.5 kΩ = +1.32 V → V_gk = −1.32 V", TINT_WARN, "#e7bfa9", ORANGE)
    stage_box(f, 474, 180, 282, 54, "AC Path WITH CK (22 µF)", "CK shorts K to AC ground → full ~61× gain!", TINT_TEAL, TEAL, TEAL)
    stage_box(f, 474, 246, 282, 54, "AC Path WITHOUT CK", "K wiggles in phase → ~32× gain & ½ H2!", TINT_SLATE, INDIGO, INDIGO)

    banner(f, 330, "Step-Stool Rule:  V_gk = 0 V − (I_k × R_K)    |    Bass Shelf Corner:  f_ck = 1 / (2π · R_K · C_K)",
           "Guitar amps often shrink CK to 0.68–2.2 µF on purpose to keep bass tight while boosting mids & treble!")
    f.diagram("tube-lab-self-bias")


def _lab02_push_pull():
    f = Figure(
        "Lab 2 Schematic: Push-Pull Class AB1 Twin EL34 & Center-Tapped OPT",
        "Schematic of a balanced push-pull EL34 output stage driven with opposite-phase signals into a center-tapped output transformer showing DC flux and even-harmonic H2 cancellation.",
        396,
    )
    f.text(26, 56, "Two matched tubes pull opposite halves of the center-tapped primary — canceling DC saturation AND H2 distortion to 0.00%!",
           MUTED, 12.1, "start")

    f.rect(26, 72, 748, 264, TINT_SLATE, GRID, 10)
    # Phase splitter block on left
    stage_box(f, 44, 146, 120, 112, "Phase Splitter", "+Vin (top)\n−Vin (bot)", TINT_TEAL, "#9ecfd4", TEAL)

    # Top EL34
    g1a, g2a, pa, ka = pentode(f, 290, 140, "EL34 (A)", ORANGE)
    wire(f, [(164, 147), g1a], ORANGE, 2.0)
    f.text(214, 138, "+Vin (0°)", ORANGE, 9.0, "middle", bold=True)
    wire(f, [ka, (290, 184), (242, 184)], TEAL, 1.8)
    gnd(f, 242, 184)

    # Bottom EL34
    g1b, g2b, pb, kb = pentode(f, 290, 266, "EL34 (B)", TEAL)
    wire(f, [(164, 273), g1b], TEAL, 2.0)
    f.text(214, 264, "−Vin (180°)", TEAL, 9.0, "middle", bold=True)
    wire(f, [kb, (290, 306)], TEAL, 1.8)
    gnd(f, 290, 306)

    # Center-tapped OPT
    (ptop, pct, pbot), (stop, sbot) = transformer(f, 510, 203, h=110, ct_pri=True, label="Push-Pull OPT", sub="Raa = 3.4–4 kΩ", color=INDIGO)
    wire(f, [pa, (290, 104), (446, 104), (446, ptop[1]), ptop], ORANGE, 2.0)
    wire(f, [pb, (290, 234), (446, 234), (446, pbot[1]), pbot], TEAL, 2.0)
    # B+ into center tap!
    wire(f, [pct, (416, pct[1])], ORANGE, 2.2)
    rail(f, 416, pct[1], "B+ (+360 V)", ORANGE)
    f.text(440, 128, "I_A ↑", ORANGE, 9.0, "end", bold=True)
    f.text(440, 282, "I_B ↓", TEAL, 9.0, "end", bold=True)

    # Speaker on secondary
    wire(f, [stop, (614, stop[1]), (614, 193)], INK, 2.0)
    wire(f, [sbot, (614, sbot[1]), (614, 213)], INK, 2.0)
    speaker(f, 614, 203, "8 Ω Spk")
    gnd(f, 578, sbot[1])
    jdot(f, 578, sbot[1])
    f.text(650, 116, "Output ∝ (I_A − I_B)", INDIGO, 10.2, "middle", bold=True)
    f.text(650, 134, "Even H2 & H4 cancel!", TEAL, 9.2, "middle", bold=True)
    f.text(650, 272, "Class A: −14 V (hot)", MUTED, 8.6, "middle")
    f.text(650, 286, "Class AB1: −22 V (sweet!)", TEAL, 8.8, "middle", bold=True)
    f.text(650, 300, "Class B: −38 V (notch!)", DANGER, 8.6, "middle", bold=True)

    banner(f, 348, "Push-Pull Magic:  DC Flux Cancels in Center Tap (No Air Gap Needed!)  ·  Symmetric Distortion Cancels H2 → 0%!",
           "Bias too cold (Class B) and both tubes shut OFF around zero, carving an audible crossover notch!")
    f.diagram("tube-lab-push-pull")


def _lab03_transformer():
    f = Figure(
        "Lab 3 Schematic: Output Transformer Impedance Gearbox (Z_p = N² × R_spk)",
        "Schematic of a single-ended EL84 power stage coupled to an 8-ohm speaker via an N-to-1 output transformer showing voltage step-down, current step-up, and N-squared impedance reflection.",
        374,
    )
    f.text(26, 56, "High-voltage, low-current tubes cannot drive 8 Ω directly — an N : 1 transformer transforms 8 Ω into N² × 8 Ω = 5.2 kΩ!",
           MUTED, 12.1, "start")

    f.rect(26, 72, 748, 240, TINT_SLATE, GRID, 10)
    g1, g2, p, k = pentode(f, 170, 202, "EL84", ORANGE)
    pin_dot(f, 70, g1[1])
    wire(f, [(70, g1[1]), g1], ORANGE, 2.0)
    f.text(62, g1[1] + 4, "In", INK, 9.5, "end", bold=True)
    wire(f, [g2, (238, g2[1]), (238, 126)], INDIGO, 1.8)
    f.text(238, 118, "+250 V G2", INDIGO, 8.6, "middle", bold=True)
    resistor_v(f, 170, 228, 280, "RK", "135 Ω", INK, "left")
    gnd(f, 170, 280)

    # OPT
    (ptop, _, pbot), (stop, sbot) = transformer(f, 430, 168, h=76, ct_pri=False, label="OPT (N = 25.5 : 1)", sub="Z_p = 25.5² × 8 = 5.2 kΩ", color=INDIGO)
    rail(f, 326, ptop[1], "B+ (+250 V)", ORANGE)
    wire(f, [(326, ptop[1]), ptop], ORANGE, 2.0)
    wire(f, [p, (170, 152), (350, 152), (350, pbot[1]), pbot], TEAL, 2.1)
    f.text(294, 174, "High V (~200 Vpk)", TEAL, 8.6, "middle", bold=True)
    f.text(294, 187, "Low I (~48 mA)", TEAL, 8.6, "middle", bold=True)

    # Secondary -> Speaker
    wire(f, [stop, (582, stop[1]), (582, 158)], INK, 2.0)
    wire(f, [sbot, (582, sbot[1]), (582, 178)], INK, 2.0)
    speaker(f, 582, 168, "8 Ω Spk")
    gnd(f, 520, sbot[1])
    jdot(f, 520, sbot[1])
    f.text(628, 116, "Low V (V ÷ 25.5)", ORANGE, 9.0, "middle", bold=True)
    f.text(628, 132, "High I (I × 25.5)!", ORANGE, 9.0, "middle", bold=True)
    f.text(628, 240, "Direct 8 Ω (N=1): 0.01 W", DANGER, 8.8, "middle", bold=True)
    f.text(628, 256, "Matched 5.2 kΩ: ~5.5 W!", TEAL, 9.0, "middle", bold=True)

    banner(f, 324, "Bicycle Gearbox Law:  V_sec = V_pri / N   ·   I_sec = I_pri × N   ⇒   Z_pri = N² × R_speaker!",
           "In SPICE, set L_sec = L_pri / N² (e.g. L_pri = 20 H, L_sec = 30.8 mH for 5.2 kΩ : 8 Ω) with K1 LPRI LSEC 0.999!")
    f.diagram("tube-lab-transformer")


def _lab04_overdrive_tone():
    f = Figure(
        "Lab 4 Schematic: ECC83 Grid-Stopper Clipping & Classic Passive FMV Tone Stack",
        "Schematic showing an ECC83 overdrive stage with a 100 kOhm grid stopper resistor feeding a 3-knob passive Fender/Marshall/Vox RC tone stack.",
        378,
    )
    f.text(26, 56, "Soft cutoff rounds the bottom half, positive-grid diode current flattens the top, and 3 passive pots carve the 500 Hz scoop!",
           MUTED, 12.1, "start")

    # Left: Grid-Stopper Overdrive Stage
    f.rect(26, 72, 344, 244, TINT_WARN, "#e7bfa9", 10)
    f.text(198, 92, "1. Asymmetric Overdrive Stage", ORANGE, 12.0, "middle", bold=True)
    pin_dot(f, 54, 194)
    f.text(54, 214, "Guitar In", INK, 8.6, "middle", bold=True)
    resistor_h(f, 54, 166, 194, "R_stop = 100 kΩ", "clamps V_g > 0!", DANGER, -11)
    g, p, k = triode(f, 224, 194, "ECC83", ORANGE)
    wire(f, [(166, 194), g], ORANGE, 2.0)
    rail(f, 224, 124, "B+ (+250 V)", ORANGE)
    resistor_v(f, 224, 124, 170, "RP", "100 kΩ", INK, "right")
    resistor_v(f, 224, 218, 282, "RK", "1.5 kΩ", INK, "left")
    gnd(f, 224, 282)
    jdot(f, 224, 162)
    cap_h(f, 224, 348, 162, "Cc", "22 nF", TEAL)
    f.text(320, 248, "Top: Grid Diode", DANGER, 8.6, "middle", bold=True)
    f.text(320, 262, "(odd H3, H5!)", MUTED, 8.2, "middle")
    f.text(320, 282, "Bot: Soft Cutoff", TEAL, 8.6, "middle", bold=True)
    f.text(320, 296, "(warm even H2)", MUTED, 8.2, "middle")

    # Right: Passive FMV Tone Stack
    f.rect(386, 72, 388, 244, TINT_TEAL, "#9ecfd4", 10)
    f.text(580, 92, "2. Passive FMV 3-Knob Tone Stack", TEAL, 12.0, "middle", bold=True)
    wire(f, [(348, 162), (434, 162)], INK, 2.0)
    jdot(f, 434, 162)
    # Top treble branch
    cap_h(f, 434, 548, 134, "C_treb", "250–500 pF", TEAL, -12)
    wire(f, [(434, 162), (434, 134)], INK, 1.9)
    # Bottom slope + bass/mid branch
    resistor_h(f, 434, 524, 192, "R_slope", "33–56 kΩ", INDIGO, -10)
    wire(f, [(434, 162), (434, 192)], INK, 1.9)
    cap_h(f, 524, 592, 192, "C_bass", "22 nF", ORANGE, -12)
    wire(f, [(592, 192), (636, 192)], INK, 1.8)
    # Interactive Treble / Bass / Mid pot blocks
    stage_box(f, 554, 114, 96, 40, "TREBLE", "250 kΩ Pot", TINT_SLATE, TEAL, TEAL)
    stage_box(f, 554, 228, 96, 40, "BASS + MID", "250k / 25k", TINT_WARN, ORANGE, ORANGE)
    wire(f, [(636, 192), (636, 228)], INK, 1.8)
    wire(f, [(602, 154), (602, 228)], INK, 1.6, "3 3")
    gnd(f, 602, 268)
    # Output from treble wiper
    wire(f, [(650, 134), (736, 134)], TEAL, 2.2)
    pin_dot(f, 736, 134, TEAL)
    f.text(736, 154, "To Stage 2", TEAL, 8.8, "middle", bold=True)
    f.text(712, 210, "Passive RC", INK, 9.0, "middle", bold=True)
    f.text(712, 226, "−8 dB scoop", ORANGE, 8.8, "middle", bold=True)
    f.text(712, 240, "@ ~500 Hz!", ORANGE, 8.8, "middle", bold=True)

    banner(f, 328, "Why Passive Tone Knobs Interact:  Treble, Bass & Mid Share Nodes — Turning Mid Down Deepens the Classic 500 Hz Scoop!",
           "Driving the tone stack from a low-Z Cathode Follower (like Marshall JCM800) prevents heavy loading loss!")
    f.diagram("tube-lab-overdrive-tone")


def _lab05_coupling_bandwidth():
    f = Figure(
        "Lab 5 Schematic: Coupling Cap (Cc) DC Wall & Miller Treble Corner",
        "Schematic of two coupled triode stages showing Cc blocking +172 V DC into Rg for the bass high-pass corner and R_drive plus Miller Cin forming the treble low-pass corner.",
        412,
    )
    f.text(26, 56, "One coupling cap strips +172 V DC off the audio signal — while two simple RC corners frame the 20 Hz – 20 kHz window!",
           MUTED, 12.1, "start")

    f.rect(26, 72, 748, 276, TINT_SLATE, GRID, 10)
    # Stage 1
    rail(f, 130, 108, "B+ (+250 V)", ORANGE)
    resistor_v(f, 130, 108, 168, "RP1", "100 kΩ", INK, "left")
    g1, p1, k1 = triode(f, 130, 198, "Stage 1", INK)
    gnd(f, 130, 244)
    wire(f, [k1, (130, 244)], INK, 1.9)
    jdot(f, 130, 168)
    f.text(170, 136, "+172 V DC!", DANGER, 9.0, "middle", bold=True)

    # Coupling Cap Cc (Bass HPF!)
    cap_h(f, 130, 316, 168, "Cc = 22 nF", "BLOCKS +172 V DC!", TEAL, -14)
    jdot(f, 316, 168)
    resistor_v(f, 316, 168, 238, "Rg", "1 MΩ", TEAL, "left")
    gnd(f, 316, 238)
    f.text(336, 136, "0.0 V DC!", TEAL, 9.0, "middle", bold=True)

    # Grid stopper + Miller Cin (Treble LPF!)
    resistor_h(f, 316, 488, 168, "R_stop (10–120 kΩ)", "Series drive R", ORANGE, -11)
    jdot(f, 488, 168)
    cap_v(f, 488, 168, 238, "C_Miller", "~99 pF!", ORANGE, "right")
    gnd(f, 488, 238)

    # Stage 2
    g2, p2, k2 = triode(f, 620, 198, "Stage 2", INDIGO)
    wire(f, [(488, 168), (576, 168), (576, 198), g2], ORANGE, 2.0)
    rail(f, 620, 108, "B+", ORANGE)
    resistor_v(f, 620, 108, 174, "RP2", "100 kΩ", INK, "right")
    wire(f, [k2, (620, 244)], INK, 1.9)
    gnd(f, 620, 244)

    # Corner badges cleanly below ground symbols
    stage_box(f, 186, 286, 210, 48, "Bass High-Pass Corner", "f_low = 1 / (2π · (R_out1 + Rg) · Cc)", TINT_TEAL, TEAL, TEAL)
    stage_box(f, 424, 286, 224, 48, "Treble Low-Pass Corner", "f_high = 1 / (2π · R_drive · C_Miller)", TINT_WARN, ORANGE, ORANGE)

    banner(f, 362, "Miller Multiplier:  C_in = C_gk + C_gp × (1 + |A_v|)   →   ECC83 (60× gain) turns 1.6 pF into ~99 pF!",
           "Driving a 12BH7A Cathode Follower (A_v ≈ 0.95× → C_in ≈ 3 pF) opens treble bandwidth past 150 kHz!")
    f.diagram("tube-lab-coupling-bandwidth")


def _lab06_nfb_damping():
    f = Figure(
        "Lab 6 Schematic: Global Negative Feedback (NFB), Damping & Presence Cap",
        "Schematic of a tube amplifier loop showing global negative feedback returning from the 8-ohm speaker tap through Rnfb to the driver cathode, with a Presence capacitor shunting high-frequency feedback.",
        378,
    )
    f.text(26, 56, "One feedback resistor trades spare gain to cut THD & output Z by 4× — while C_pres lifts highs for sparkling guitar Presence!",
           MUTED, 12.1, "start")

    f.rect(26, 72, 748, 244, TINT_SLATE, GRID, 10)
    # Forward path blocks
    pin_dot(f, 48, 152)
    f.text(48, 138, "In", INK, 9.5, "middle", bold=True)
    f.arrow(48, 152, 86, 152, INK, 2.0)
    stage_box(f, 88, 114, 148, 76, "Driver Stage", "Open Gain A = 100×", TINT_TEAL, "#9ecfd4", TEAL)
    f.arrow(236, 152, 274, 152, INK, 2.0)
    stage_box(f, 276, 114, 162, 76, "Power Tubes + OPT", "High Z_out (~10 Ω)", TINT_WARN, "#e7bfa9", ORANGE)
    wire(f, [(438, 152), (566, 152), (566, 166)], INK, 2.2)
    jdot(f, 520, 152, INDIGO)
    speaker(f, 566, 176, "8 Ω Spk")
    wire(f, [(566, 186), (566, 214)], INK, 2.0)
    gnd(f, 566, 214)

    # NFB return path along bottom!
    wire(f, [(520, 152), (520, 266), (436, 266)], INDIGO, 2.2)
    resistor_h(f, 290, 436, 266, "R_nfb (e.g. 27 kΩ)", "Global NFB loop (β)", INDIGO, -10)
    wire(f, [(290, 266), (162, 266)], INDIGO, 2.2)
    f.arrow(162, 266, 162, 192, INDIGO, 2.2)
    jdot(f, 162, 266, INDIGO)

    # Shunt leg: R_kfb + Presence Cap C_pres!
    resistor_v(f, 110, 266, 304, "R_kfb", "1 kΩ", INK, "left")
    wire(f, [(110, 266), (162, 266)], INK, 1.9)
    gnd(f, 110, 304)
    # Presence cap bypasses feedback highs to ground!
    cap_v(f, 224, 266, 304, "C_pres", "0.1 µF", ORANGE, "right")
    wire(f, [(162, 266), (224, 266)], ORANGE, 1.9)
    jdot(f, 224, 266, ORANGE)
    gnd(f, 224, 304)

    f.text(684, 126, "With 12 dB NFB:", TEAL, 9.6, "middle", bold=True)
    f.text(684, 144, "• Gain ÷ 4", INK, 9.0, "middle")
    f.text(684, 160, "• THD ÷ 4!", TEAL, 9.0, "middle", bold=True)
    f.text(684, 176, "• Damping × 4!", TEAL, 9.0, "middle", bold=True)
    f.text(684, 248, "Reversed OPT leads", DANGER, 9.0, "middle", bold=True)
    f.text(684, 263, "= Positive Feedback", DANGER, 8.8, "middle", bold=True)
    f.text(684, 278, "HOWLING OSCILLATOR!", DANGER, 8.8, "middle", bold=True)

    banner(f, 328, "Closed-Loop Formula:  A_cl = A / (1 + A·β)    |    Z_out_cl = Z_out / (1 + A·β)    |    Damping Factor = R_spk / Z_out",
           "Shunting the NFB ground leg with C_pres removes feedback ONLY in the treble — boosting highs cleanly!")
    f.diagram("tube-lab-nfb-damping")


def _lab07_phase_splitter():
    f = Figure(
        "Lab 7 Schematic: Cathodyne (Concertina) vs. Long-Tailed Pair (LTP) Phase Splitters",
        "Side-by-side schematics of a single-triode Cathodyne phase splitter and a twin-triode Long-Tailed Pair differential phase inverter.",
        406,
    )
    f.text(26, 56, "Push-pull amps need two mirror-image signals (+Out and −Out) — here are the two classic tube circuits that split 1 wave into 2!",
           MUTED, 12.1, "start")

    # Left: Cathodyne (1 triode)
    f.rect(26, 72, 344, 272, TINT_TEAL, "#9ecfd4", 10)
    f.text(198, 94, "1. Cathodyne / Concertina (1 Triode)", TEAL, 12.2, "middle", bold=True)
    f.text(198, 110, "Exact RP = RK → Gain = −0.96× & +0.96×!", MUTED, 9.3, "middle")

    rail(f, 180, 134, "B+ (+250 V)", ORANGE)
    resistor_v(f, 180, 134, 188, "RP", "47 kΩ", INK, "left")
    g, p, k = triode(f, 180, 214, "V1", TEAL)
    pin_dot(f, 68, 214)
    wire(f, [(68, 214), g], ORANGE, 2.0)
    f.text(60, 218, "In", INK, 9.5, "end", bold=True)
    resistor_v(f, 180, 238, 304, "RK", "47 kΩ", INK, "left")
    gnd(f, 180, 304)
    # Two outputs
    jdot(f, 180, 184)
    cap_h(f, 180, 294, 184, "Cc1", "", ORANGE)
    pin_dot(f, 294, 184, ORANGE)
    f.text(302, 188, "−Out (180°)", ORANGE, 9.0, "start", bold=True)
    jdot(f, 180, 244)
    cap_h(f, 180, 294, 244, "Cc2", "", TEAL)
    pin_dot(f, 294, 244, TEAL)
    f.text(302, 248, "+Out (0°)", TEAL, 9.0, "start", bold=True)
    f.text(198, 330, "Ultra-clean, 0 dB gain · Needs driver ahead", MUTED, 9.0, "middle", bold=True)

    # Right: Long-Tailed Pair (2 triodes)
    f.rect(386, 72, 388, 272, TINT_WARN, "#e7bfa9", 10)
    f.text(580, 94, "2. Long-Tailed Pair / LTP (2 Triodes)", ORANGE, 12.2, "middle", bold=True)
    f.text(580, 110, "Gives BOTH phase splitting AND ~25× voltage gain!", MUTED, 9.3, "middle")

    rail(f, 580, 134, "B+ (+300 V)", ORANGE)
    wire(f, [(500, 134), (660, 134)], ORANGE, 1.9)
    jdot(f, 580, 134, ORANGE)
    resistor_v(f, 500, 134, 188, "RP1", "82 kΩ", INK, "left")
    resistor_v(f, 660, 134, 188, "RP2", "100 kΩ", INK, "left")
    g1, p1, k1 = triode(f, 500, 214, "V1", ORANGE)
    g2, p2, k2 = triode(f, 660, 214, "V2", TEAL, flip_grid=True)
    pin_dot(f, 412, 214)
    wire(f, [(412, 214), g1], ORANGE, 2.0)
    f.text(406, 218, "In", INK, 9.2, "end", bold=True)
    # V2 grid AC grounded!
    cap_v(f, 724, 214, 260, "Cg2", "0.1 µF", TEAL, "right")
    wire(f, [g2, (724, 214)], TEAL, 1.8)
    gnd(f, 724, 260)
    # Shared tail resistor!
    wire(f, [k1, (500, 250), (660, 250), k2], INDIGO, 2.1)
    jdot(f, 580, 250, INDIGO)
    resistor_v(f, 580, 250, 294, "R_tail", "22 kΩ", INDIGO, "right")
    gnd(f, 580, 294)
    # Outputs
    jdot(f, 500, 182)
    f.text(486, 186, "−Out", ORANGE, 8.8, "end", bold=True)
    jdot(f, 660, 182)
    f.text(674, 186, "+Out", TEAL, 8.8, "start", bold=True)
    f.text(580, 330, "Use 82 kΩ / 100 kΩ plates for perfect rock-amp balance!", ORANGE, 9.0, "middle", bold=True)

    banner(f, 356, "Why Marshall & Fender Love LTP:  Delivers High Gain + Classic Push-Pull Overdrive + Easy NFB Return on V2 Grid!",
           "Why HiFi Amps Love Cathodyne:  Exact unity balance with almost zero distortion (uses 1 half of a dual triode)!")
    f.diagram("tube-lab-phase-splitter")


def _lab08_power_supply():
    f = Figure(
        "Lab 8 Schematic: Tube Rectifier, Reservoir Cap & Multi-Node B+ Ladder",
        "Schematic of a full-wave tube power supply with center-tapped transformer, 5AR4 rectifier sag resistance, reservoir capacitor C1, choke, and decoupled B+1, B+2, and B+3 rails.",
        374,
    )
    f.text(26, 56, "Real B+ is NOT an ideal battery — rectifier resistance causes blues 'sag', and RC nodes prevent preamp motorboating!",
           MUTED, 12.1, "start")

    f.rect(26, 72, 748, 240, TINT_SLATE, GRID, 10)
    # PT Secondary + Full-Wave Rectifier
    (_, _, _), (stop, sbot) = transformer(f, 84, 184, h=86, ct_pri=False, label="PT Sec", sub="280-0-280V", color=INDIGO)
    wire(f, [(106, 184), (132, 184)], INK, 1.8)
    gnd(f, 132, 184)
    # Two diodes / 5AR4 block
    stage_box(f, 152, 136, 100, 96, "5AR4 / 5U4", "R_sag ≈ 60–250 Ω", TINT_WARN, ORANGE, ORANGE)
    wire(f, [stop, (152, 152)], ORANGE, 2.0)
    wire(f, [sbot, (152, 216)], ORANGE, 2.0)

    # Main B+ rail with C1, Choke, C2, R_drop, C3
    wire(f, [(252, 166), (326, 166)], ORANGE, 2.4)
    jdot(f, 326, 166, ORANGE)
    cap_v(f, 326, 166, 260, "C1", "47 µF", TEAL, "right")
    gnd(f, 326, 260)
    f.text(326, 144, "B+1 (Power)", ORANGE, 9.2, "middle", bold=True)
    f.text(326, 156, "~360 V", MUTED, 8.3, "middle")

    inductor_h(f, 326, 484, 166, "Choke L (5–10 H)", "kills 120 Hz hum!", INDIGO)
    jdot(f, 484, 166, INDIGO)
    cap_v(f, 484, 166, 260, "C2", "47 µF", TEAL, "right")
    gnd(f, 484, 260)
    f.text(484, 144, "B+2 (Screens)", INDIGO, 9.2, "middle", bold=True)
    f.text(484, 156, "~345 V", MUTED, 8.3, "middle")

    resistor_h(f, 484, 646, 166, "R_drop (10 kΩ)", "RC decoupler", TEAL, -10)
    jdot(f, 646, 166, TEAL)
    cap_v(f, 646, 166, 260, "C3", "22 µF", TEAL, "right")
    gnd(f, 646, 260)
    f.text(646, 144, "B+3 (Preamp)", TEAL, 9.2, "middle", bold=True)
    f.text(646, 156, "~250 V (quiet!)", MUTED, 8.3, "middle")
    pin_dot(f, 728, 166, TEAL)
    wire(f, [(646, 166), (728, 166)], TEAL, 2.2)

    banner(f, 324, "Blues Sag Physics:  Hard Chord → Power Tubes Pull 2× Current → ΔV = I × R_sag Drops B+ by 20–40 V!",
           "Silicon 1N4007 diodes stay stiff and tight; 5U4GB vacuum rectifiers sag smoothly for vintage bloom!")
    f.diagram("tube-lab-power-supply")


def _lab09_volume_bright():
    f = Figure(
        "Lab 9 Schematic: Volume Pot Treble Loss & The Bright Cap Fix",
        "Schematic showing a 1 MOhm volume potentiometer split into R_top and R_bot feeding Stage 2 Miller capacitance Cin, with a Bright Cap bypassing R_top to restore treble.",
        374,
    )
    f.text(26, 56, "At halfway volume, a 1 MΩ pot inserts 250 kΩ in series with Stage 2's 99 pF Miller cap (f_c = 6.4 kHz!) — C_bright leaps right over it!",
           MUTED, 12.1, "start")

    f.rect(26, 72, 748, 240, TINT_SLATE, GRID, 10)
    pin_dot(f, 64, 178)
    f.text(64, 162, "Stage 1 Out", INK, 9.2, "middle", bold=True)
    jdot(f, 126, 178)
    wire(f, [(64, 178), (126, 178)], INK, 2.0)

    # Pot modeled as R_top + R_bot
    resistor_h(f, 126, 336, 178, "R_top (500 kΩ @ 50%)", "Series resistance!", ORANGE, 16)
    jdot(f, 336, 178)
    resistor_v(f, 336, 178, 274, "R_bot", "500 kΩ", INK, "left")
    gnd(f, 336, 274)

    # Bright Cap leaping OVER R_top!
    wire(f, [(126, 178), (126, 118)], TEAL, 2.2)
    cap_h(f, 126, 336, 118, "C_bright (120–500 pF)", "Treble bypass bridge!", TEAL, -12)
    wire(f, [(336, 118), (336, 178)], TEAL, 2.2)
    jdot(f, 126, 178, TEAL)
    jdot(f, 336, 178, TEAL)

    # Stage 2 Miller Cin
    wire(f, [(336, 178), (470, 178)], ORANGE, 2.2)
    jdot(f, 470, 178, DANGER)
    cap_v(f, 470, 178, 274, "C_Miller", "~99 pF!", DANGER, "right")
    gnd(f, 470, 274)
    g2, p2, k2 = triode(f, 608, 178, "ECC83 #2", INDIGO)
    wire(f, [(470, 178), g2], ORANGE, 2.0)
    rail(f, 608, 106, "B+", ORANGE)
    resistor_v(f, 608, 106, 154, "RP", "100 kΩ", INK, "right")
    gnd(f, 608, 224)
    wire(f, [k2, (608, 224)], INK, 1.9)

    banner(f, 324, "Worst-Case Treble Loss Is at 50% Rotation:  R_th = R_top || R_bot = 250 kΩ  →  f_c = 1 / (2π · 250k · 99 pF) = 6.4 kHz!",
           "Adding a 120 pF Bright Cap creates a capacitive divider matching Cin — keeping tone crisp even at bedroom volume!")
    f.diagram("tube-lab-volume-bright")


def _lab10_soa_dissipation():
    f = Figure(
        "Lab 10 Schematic: Power-Tube Safe Operating Area (Plate & Screen Heat Paths)",
        "Schematic of an EL34 power pentode highlighting plate dissipation Pa = Vpk * Ip, screen grid dissipation Pg2 = Vg2k * Ig2, and the protective 1 kOhm screen stopper resistor.",
        374,
    )
    f.text(26, 56, "SPICE has no smoke detector — always check BOTH Plate heat (P_a ≤ 25 W) AND Screen Grid heat (P_g2 ≤ 8 W)!",
           MUTED, 12.1, "start")

    f.rect(26, 72, 412, 240, TINT_SLATE, GRID, 10)
    g1, g2, p, k = pentode(f, 184, 198, "EL34", DANGER)
    pin_dot(f, 74, g1[1])
    wire(f, [(74, g1[1]), g1], ORANGE, 2.0)
    f.text(66, g1[1] + 4, "V_g1", ORANGE, 9.2, "end", bold=True)

    # Plate heat path
    rail(f, 184, 104, "B+ (+360 V)", ORANGE)
    resistor_v(f, 184, 104, 172, "OPT Pri", "I_p = 65 mA", DANGER, "left")
    f.text(246, 134, "P_a = V_pk × I_p", DANGER, 9.4, "start", bold=True)
    f.text(246, 148, "≤ 25 W max!", DANGER, 8.6, "start", bold=True)

    # Screen grid G2 stopper resistor!
    wire(f, [g2, (240, g2[1])], INDIGO, 1.9)
    resistor_h(f, 240, 354, g2[1], "R_g2 = 1 kΩ", "5 W (saves G2!)", INDIGO, -11)
    wire(f, [(354, g2[1]), (392, g2[1])], INDIGO, 1.9)
    rail(f, 392, g2[1], "B+2 (+345 V)", INDIGO)
    f.text(312, 238, "P_g2 = V_g2k × I_g2", INDIGO, 8.8, "middle", bold=True)
    f.text(312, 252, "≤ 8 W max!", INDIGO, 8.5, "middle", bold=True)

    # Cathode sense resistor (1 Ohm bias check!)
    resistor_v(f, 184, 224, 280, "R_sense", "1 Ω (1mV=1mA)", TEAL, "left")
    gnd(f, 184, 280)

    # Right SOA rule card
    f.rect(456, 72, 318, 240, TINT_DANGER, "#f0c6c2", 10)
    f.text(615, 96, "3 Rules to Prevent Red-Plating", DANGER, 12.4, "middle", bold=True)
    stage_box(f, 474, 114, 282, 54, "1. The 70% Class AB Idle Rule", "Bias idle P_a ≤ 70% of P_max (≤ 17.5 W on EL34)", TINT_WARN, ORANGE, ORANGE)
    stage_box(f, 474, 178, 282, 54, "2. Always Fit R_g2 (470 Ω–2.2 kΩ)", "Stops screen current spikes when V_p dips low!", TINT_SLATE, INDIGO, INDIGO)
    stage_box(f, 474, 242, 282, 54, "3. Measure With 1 Ω Cathode Probe", "Safe multimeter check: 65 mV across 1 Ω = 65 mA!", TINT_TEAL, TEAL, TEAL)

    banner(f, 324, "SPICE Smoke-Detector Directive:   .MEAS TRAN pa_avg AVG V(p,k)*(-I(V_PLATE))   &   .MEAS TRAN pg2_avg AVG V(g2,k)*(-I(V_G2))",
           "Never let idle plate dissipation exceed datasheet P_a(max) — or real metal plates literally glow cherry-red!")
    f.diagram("tube-lab-soa-dissipation")


def _lab11_riaa_phono():
    f = Figure(
        "Lab 11 Schematic: Tube Vinyl Phono Preamp & Split-Passive RIAA EQ Network",
        "Schematic of a two-stage ECC83 phono preamp with a 47 kOhm moving-magnet cartridge input and a passive 3180, 318, and 75 microsecond RIAA equalization filter between stages.",
        374,
    )
    f.text(26, 56, "Vinyl records cut bass −20 dB and boost treble +20 dB — this exact 2-stage ECC83 + passive RC network reverses it flat!",
           MUTED, 12.1, "start")

    f.rect(26, 72, 748, 240, TINT_SLATE, GRID, 10)
    stage_box(f, 42, 134, 104, 88, "MM Cartridge", "5 mV @ 1 kHz\nR_in = 47 kΩ", TINT_WARN, ORANGE, ORANGE)
    f.text(94, 204, "47 kΩ + 150 pF", MUTED, 8.2, "middle")
    f.arrow(146, 178, 176, 178, INK, 2.0)

    stage_box(f, 178, 134, 126, 88, "Stage 1: ECC83", "+35 dB Gain\nLow-Noise Input", TINT_TEAL, TEAL, TEAL)
    f.text(241, 206, "Clean linear boost", TEAL, 8.3, "middle", bold=True)
    wire(f, [(304, 178), (344, 178)], INK, 2.0)

    # Passive RIAA RC network in middle!
    f.rect(344, 104, 212, 168, TINT_SLATE, INDIGO, 8)
    f.text(450, 122, "Passive RIAA EQ Network", INDIGO, 10.4, "middle", bold=True)
    resistor_h(f, 358, 438, 178, "R1", "220 kΩ", INDIGO, -10)
    jdot(f, 438, 178, INDIGO)
    # Shunt C1 (75 us treble cut) || (R2 + C2 for 3180/318 us bass shelf!)
    cap_v(f, 438, 178, 244, "C1", "75 µs", ORANGE, "left")
    gnd(f, 438, 244)
    wire(f, [(438, 178), (496, 178)], INDIGO, 1.9)
    jdot(f, 496, 178, INDIGO)
    resistor_v(f, 496, 178, 212, "R2", "318 µs", TEAL, "right")
    cap_v(f, 496, 212, 244, "C2", "3180 µs", TEAL, "right")
    gnd(f, 496, 244)

    f.arrow(556, 178, 586, 178, INK, 2.0)
    stage_box(f, 588, 134, 168, 88, "Stage 2: ECC83", "Recovery Gain\nNet +40 dB @ 1 kHz", TINT_TEAL, TEAL, TEAL)
    f.text(672, 206, "Flat ±0.5 dB (20 Hz–20 kHz)!", TEAL, 8.3, "middle", bold=True)

    banner(f, 324, "Three Exact RIAA Time Constants:  3180 µs (50.05 Hz Bass)  ·  318 µs (500.5 Hz Shelf)  ·  75 µs (2122 Hz Treble)",
           "Split-passive RIAA avoids clipping Stage 1 while maintaining open, musical dynamic headroom!")
    f.diagram("tube-lab-riaa-phono")


def _lab12_realtime_tran():
    f = Figure(
        "Lab 12 Architecture: Fixed-Step Trapezoidal Real-Time Audio .TRAN Loop",
        "Architecture diagram showing how a 48 kHz live audio buffer converts capacitors into fixed-step Norton companion resistors Geq = 2C/h to solve tube circuits deterministically per sample.",
        356,
    )
    f.text(26, 56, "No calculus at runtime! Fixed timestep h = 1/48 kHz turns every capacitor into one constant resistor G_eq = 2C/h + memory current I_eq!",
           MUTED, 12.1, "start")

    f.rect(26, 74, 748, 218, TINT_SLATE, GRID, 10)
    stage_box(f, 44, 118, 136, 98, "1. Audio Sample", "x[n] @ 48 kHz\nh = 20.83 µs", TINT_WARN, ORANGE, ORANGE)
    f.arrow(180, 167, 212, 167, INK, 2.2)

    stage_box(f, 214, 102, 178, 130, "2. Companion Stamp", "C → G_eq = 2C / h\nI_eq = G_eq·V_prev + I_prev", TINT_TEAL, TEAL, TEAL)
    f.text(303, 214, "Constant matrix entry!", TEAL, 8.6, "middle", bold=True)
    f.arrow(392, 167, 424, 167, INK, 2.2)

    stage_box(f, 426, 102, 166, 130, "3. Fast Newton MNA", "Solve G·V = I\n(2–4 tiny iters)", TINT_SLATE, INDIGO, INDIGO)
    f.text(509, 214, "Zero PWL allocations!", INDIGO, 8.6, "middle", bold=True)
    f.arrow(592, 167, 624, 167, INK, 2.2)

    stage_box(f, 626, 118, 130, 98, "4. Update & Out", "Save V_prev, I_prev\n→ DAC Sample y[n]", TINT_TEAL, TEAL, TEAL)

    # Feedback arrow storing capacitor history
    wire(f, [(691, 216), (691, 266), (303, 266)], INDIGO, 2.0, "5 3")
    f.arrow(303, 266, 303, 234, INDIGO, 2.0)
    f.text(497, 258, "Trapezoidal History State:  I_c[n] = (2C/h)·(V[n] − V[n−1]) − I_c[n−1]", INDIGO, 9.2, "middle", bold=True)

    banner(f, 306, "Why FIXEDTRAP Beats Variable Timestep for Live Audio:  Deterministic CPU Cost Per Sample + Zero Audible Jitter!",
           "Remember to warm-start Newton from V[n−1] — adjacent audio samples are so close that convergence takes 1–3 steps!")
    f.diagram("tube-lab-realtime-tran")


def _lab13_newton_koren():
    f = Figure(
        "Lab 13 Architecture: Newton-Raphson Tube Loop & Native C# Koren Stamp",
        "Architecture diagram comparing behavioral expression-tree evaluation against a native C# Koren triode/pentode MNA stamp inside the Newton-Raphson linearization loop.",
        360,
    )
    f.text(26, 56, "Each Newton iteration replaces the curved Koren tube with a straight tangent (gm, gp, Ieq) — native C# skips expression parsing for 3× speed!",
           MUTED, 12.1, "start")

    f.rect(26, 74, 748, 222, TINT_SLATE, GRID, 10)
    stage_box(f, 44, 124, 140, 88, "1. Trial Guess", "V_p^(k), V_g^(k)\n(start from V[n−1])", TINT_SLATE, INDIGO, INDIGO)
    f.arrow(184, 168, 214, 168, INK, 2.2)

    stage_box(f, 216, 102, 194, 132, "2. Native C# Koren", "Compute exact:\nI_p, g_m = ∂I/∂V_g,\ng_p = ∂I/∂V_p", TINT_TEAL, TEAL, TEAL)
    f.text(313, 218, "Zero AST / allocation!", TEAL, 8.6, "middle", bold=True)
    f.arrow(410, 168, 440, 168, INK, 2.2)

    stage_box(f, 442, 114, 152, 108, "3. Linear Stamp", "Stamp g_p, g_m\n& Norton I_eq\ninto MNA matrix", TINT_WARN, ORANGE, ORANGE)
    f.arrow(594, 168, 624, 168, INK, 2.2)

    stage_box(f, 626, 124, 130, 88, "4. Check ΔV", "|ΔV| < 1 µV?\nYES → Done!", TINT_TEAL, TEAL, TEAL)

    # Loop back if not converged
    wire(f, [(691, 212), (691, 266), (114, 266)], ORANGE, 2.0, "5 3")
    f.arrow(114, 266, 114, 214, ORANGE, 2.0)
    f.text(402, 258, "NO → Clamp step (pnjlim / damping) & repeat (usually converges in just 2–4 guesses!)", ORANGE, 9.2, "middle", bold=True)

    banner(f, 308, "Tangent Companion Equation:  I_p(V) ≈ I_p(V_0) + g_m·(V_g − V_g0) + g_p·(V_p − V_p0)",
           "Quadratic convergence doubles accurate digits every step: 1e-1 → 1e-2 → 1e-4 → 1e-8 V!")
    f.diagram("tube-lab-newton-koren")


def _lab14_blocking_distortion():
    f = Figure(
        "Lab 14 Schematic: Blocking Distortion & Dynamic Grid-Cap Bias Shift (Bloom)",
        "Schematic illustrating how a hard guitar transient forward-biases the grid-cathode diode to charge Cc negatively, shifting bias toward cutoff until Cc slowly discharges through Rg.",
        374,
    )
    f.text(26, 56, "Static waveshapers stay frozen — full .TRAN captures how Cc charges negative on hard strums and slowly 'blooms' back through Rg!",
           MUTED, 12.1, "start")

    f.rect(26, 72, 748, 240, TINT_SLATE, GRID, 10)
    pin_dot(f, 68, 178)
    f.text(68, 160, "Hard Strum!", ORANGE, 9.2, "middle", bold=True)
    cap_h(f, 68, 236, 178, "Cc (22 nF)", "Charges −ΔV on peaks!", ORANGE, -14)
    jdot(f, 236, 178, ORANGE)
    resistor_v(f, 236, 178, 272, "Rg", "1 MΩ (slow leak!)", TEAL, "left")
    gnd(f, 236, 272)

    # Grid stopper + explicit grid-cathode diode path inside tube!
    resistor_h(f, 236, 370, 178, "R_stop", "100 kΩ", INK, -10)
    g, p, k = triode(f, 434, 178, "ECC83", DANGER)
    wire(f, [(370, 178), g], ORANGE, 2.0)
    rail(f, 434, 102, "B+", ORANGE)
    resistor_v(f, 434, 102, 154, "RP", "100 kΩ", INK, "right")
    wire(f, [k, (434, 244)], INK, 1.9)
    gnd(f, 434, 244)

    # Side callout showing fast attack vs slow release
    f.rect(522, 92, 234, 200, TINT_WARN, "#e7bfa9", 8)
    f.text(639, 114, "Two-Speed Dynamic Memory", ORANGE, 11.2, "middle", bold=True)
    stage_box(f, 538, 128, 202, 68, "1. Fast Attack (V_g > 0)", "Grid diode conducts (~1 kΩ)\nCharges Cc negative in < 1 ms!", TINT_DANGER, DANGER, DANGER)
    stage_box(f, 538, 208, 202, 68, "2. Slow Release (Bloom!)", "Diode turns OFF → discharges\nvia Rg (τ = Cc·Rg ≈ 22 ms!)", TINT_TEAL, TEAL, TEAL)

    banner(f, 324, "Why Real Tube Amps 'Breathe' & Sustain:  Transient Bias Shifts Down Toward Cutoff, Then Smoothly Recovers Over 20–100 ms!",
           "Oversized Cc (100 nF) + huge Rg (1 MΩ) causes sluggish 'farting out' blocking; 22 nF keeps metal riffs tight!")
    f.diagram("tube-lab-blocking-distortion")


def _lab15_aliasing_oversampling():
    f = Figure(
        "Lab 15 Architecture: 4× Oversampling (192 kHz .TRAN) to Cure Digital Aliasing Fizz",
        "Signal-flow diagram comparing 48 kHz nonlinear tube clipping where harmonics fold back as metallic aliasing against 4x oversampled 192 kHz processing with anti-alias filtering.",
        368,
    )
    f.text(26, 56, "Clipped guitar bends spawn harmonics past 40 kHz — 4× oversampling (192 kHz) gives them room so they never fold back as fizz!",
           MUTED, 12.1, "start")

    # Top row: 1x (48 kHz) Aliasing Trap
    f.rect(26, 74, 748, 96, TINT_DANGER, "#f0c6c2", 8)
    f.text(42, 94, "1× Native 48 kHz (Nyquist = 24 kHz) — Metallic Aliasing Fizz!", DANGER, 10.6, "start", bold=True)
    stage_box(f, 42, 106, 150, 48, "48 kHz Guitar In", "3 kHz bend note", TINT_SLATE, GRID, INK)
    f.arrow(192, 130, 224, 130, INK, 2.0)
    stage_box(f, 226, 106, 218, 48, "Hard Tube Clipping", "Creates H9=27 kHz, H11=33 kHz!", TINT_WARN, ORANGE, ORANGE)
    f.arrow(444, 130, 476, 130, DANGER, 2.0)
    stage_box(f, 478, 106, 276, 48, "Mirrors Back Below 24 kHz!", "27 kHz → 21 kHz · 33 kHz → 15 kHz FIZZ!", TINT_DANGER, DANGER, DANGER)

    # Bottom row: 4x (192 kHz) Clean Oversampling
    f.rect(26, 184, 748, 114, TINT_TEAL, "#9ecfd4", 8)
    f.text(42, 204, "4× Oversampled 192 kHz (Nyquist = 96 kHz) — Analog-Smooth Overdrive!", TEAL, 10.6, "start", bold=True)
    stage_box(f, 42, 218, 118, 62, "1. Upsample 4×", "48 → 192 kHz\nZero-stuff + LPF", TINT_SLATE, TEAL, TEAL)
    f.arrow(160, 249, 186, 249, TEAL, 2.0)
    stage_box(f, 188, 218, 178, 62, "2. 192 kHz .TRAN", "H3..H15 sit cleanly\nbelow 96 kHz Nyquist!", TINT_WARN, ORANGE, ORANGE)
    f.arrow(366, 249, 392, 249, TEAL, 2.0)
    stage_box(f, 394, 218, 174, 62, "3. Steep Anti-Alias", "Removes > 22 kHz\nbefore decimation!", TINT_TEAL, TEAL, TEAL)
    f.arrow(568, 249, 594, 249, TEAL, 2.0)
    stage_box(f, 596, 218, 158, 62, "4. Downsample ÷4", "Clean 48 kHz Out\n(−70 dB less fizz!)", TINT_TEAL, TEAL, TEAL)

    banner(f, 314, "Nyquist Foldback Formula:  f_alias = |f_harmonic − k · f_sample|    (at 48 kHz, a 33 kHz overtone lands at 15 kHz!)",
           "Even though human ears stop at 20 kHz, nonlinear distortion MUST run at 2×–4× sample rate to stay glass-smooth!")
    f.diagram("tube-lab-aliasing-oversampling")


def _lab16_schur_mna():
    f = Figure(
        "Lab 16 Architecture: Schur-Complement MNA Reduction (30 Nodes → 2×2 Core)",
        "Matrix architecture diagram showing how a 30-node tube amplifier MNA matrix is partitioned into a pre-factored linear passive block and a tiny 2x2 nonlinear tube port Schur complement.",
        360,
    )
    f.text(26, 56, "90% of an amp is linear resistors & capacitors! Pre-factor them ONCE so every Newton iteration solves a tiny 2×2 tube puzzle!",
           MUTED, 12.1, "start")

    f.rect(26, 74, 748, 222, TINT_SLATE, GRID, 10)
    # Left: Full 30x30 Partitioned Matrix
    f.text(154, 98, "1. Partitioned 30×30 MNA Matrix", INK, 10.8, "middle", bold=True)
    f.rect(54, 110, 128, 112, TINT_SLATE, INDIGO, 4)
    f.text(118, 160, "A (28×28)", INDIGO, 11.0, "middle", bold=True)
    f.text(118, 176, "Linear R, C, L", MUTED, 8.8, "middle")
    f.rect(182, 110, 56, 112, TINT_WARN, ORANGE, 4)
    f.text(210, 168, "B", ORANGE, 11.0, "middle", bold=True)
    f.rect(54, 222, 128, 48, TINT_WARN, ORANGE, 4)
    f.text(118, 250, "C", ORANGE, 11.0, "middle", bold=True)
    f.rect(182, 222, 56, 48, TINT_TEAL, TEAL, 4)
    f.text(210, 245, "D", TEAL, 11.0, "middle", bold=True)
    f.text(210, 260, "(2×2)", TEAL, 8.4, "middle", bold=True)

    f.arrow(254, 186, 300, 186, TEAL, 2.6)
    f.text(277, 174, "Schur!", TEAL, 9.2, "middle", bold=True)

    # Middle: Pre-computed Schur Complement
    stage_box(f, 306, 112, 214, 156, "2. Pre-Factor Linear A ONCE", "S_lin = D − C · A⁻¹ · B", TINT_TEAL, TEAL, TEAL)
    f.text(413, 218, "Collapses 28 linear nodes", INK, 8.8, "middle", bold=True)
    f.text(413, 234, "into a tiny 2×2 Thevenin port!", MUTED, 8.5, "middle")
    f.text(413, 252, "Re-runs in ~6 µs on knob turn!", TEAL, 8.8, "middle", bold=True)

    f.arrow(520, 186, 554, 186, ORANGE, 2.6)

    # Right: Tiny 2x2 Per-Sample Newton Solve
    stage_box(f, 558, 124, 194, 132, "3. Per-Sample Solve", "(S_lin + J_tube) · ΔV_t = R\nONLY 2×2 Matrix!", TINT_WARN, ORANGE, ORANGE)
    f.text(655, 236, "10× faster live audio!", ORANGE, 9.2, "middle", bold=True)

    banner(f, 308, "Exact Algebraic Identity (Zero Approximation!):   Eliminating Linear Nodes Produces the Exact Same Voltages to 1e-15!",
           "Turning a tone knob only re-factors A once (~6 µs) — keeping 192 kHz real-time tube SPICE butter-smooth!")
    f.diagram("tube-lab-schur-mna")


def _lab17_ultralinear_srpp():
    f = Figure(
        "Lab 17 Schematic: 43% Ultra-Linear Screen Tap vs. SRPP Totem-Pole OTL",
        "Side-by-side schematics of an Ultra-Linear EL34 output stage with screen grid G2 tied to a 43% OPT primary tap and a stacked SRPP totem-pole OTL headphone stage.",
        432,
    )
    f.text(26, 56, "Two clever wiring twists: tapping G2 at 43% gives pentode power with triode smoothness; stacking 2 triodes drives headphones OTL!",
           MUTED, 12.1, "start")

    # Left: 43% Ultra-Linear
    f.rect(26, 72, 368, 298, TINT_TEAL, "#9ecfd4", 10)
    f.text(210, 94, "1. 43% Ultra-Linear Output Stage", TEAL, 12.2, "middle", bold=True)
    f.text(210, 110, "Local screen feedback blends Pentode W + Triode damping!", MUTED, 9.2, "middle")

    g1, g2, p, k = pentode(f, 124, 224, "EL34", TEAL)
    pin_dot(f, 44, g1[1])
    wire(f, [(44, g1[1]), g1], ORANGE, 2.0)
    gnd(f, 124, 282)
    wire(f, [k, (124, 282)], INK, 1.9)

    (ptop, ptap, pbot), (stop, sbot) = transformer(f, 274, 194, h=86, ct_pri=True, label="UL OPT", sub="43% Tap!", color=INDIGO)
    rail(f, 214, ptop[1], "B+ (+360 V)", ORANGE)
    wire(f, [(214, ptop[1]), ptop], ORANGE, 2.0)
    wire(f, [p, (124, 174), (222, 174), (222, pbot[1]), pbot], TEAL, 2.0)
    # Screen G2 to 43% tap!
    wire(f, [g2, (190, g2[1]), (190, ptap[1]), ptap], INDIGO, 2.3)
    f.text(174, ptap[1] - 9, "43% Tap → G2!", INDIGO, 8.4, "middle", bold=True)
    speaker(f, 326, 194, "8 Ω")
    wire(f, [stop, (326, stop[1]), (326, 184)], INK, 1.9)
    wire(f, [sbot, (326, sbot[1]), (326, 204)], INK, 1.9)
    f.text(210, 356, "0% = Pentode · 43% = Ultra-Linear · 100% = Triode!", TEAL, 9.0, "middle", bold=True)

    # Right: SRPP Totem-Pole OTL
    f.rect(410, 72, 364, 298, TINT_WARN, "#e7bfa9", 10)
    f.text(592, 94, "2. SRPP Totem-Pole (Headphone OTL)", ORANGE, 12.2, "middle", bold=True)
    f.text(592, 110, "Upper triode pushes while lower pulls — low Z_out, no OPT!", MUTED, 9.2, "middle")

    rail(f, 540, 142, "B+ (+200 V)", ORANGE)
    g_top, p_top, k_top = triode(f, 540, 180, "V2 (Top)", ORANGE)
    wire(f, [(540, 142), p_top], ORANGE, 1.9)
    resistor_v(f, 540, 204, 240, "R_k2", "680 Ω", INDIGO, "right")
    g_bot, p_bot, k_bot = triode(f, 540, 266, "V1 (Bot)", TEAL)
    wire(f, [(540, 240), p_bot], INK, 1.9)
    # Upper grid tied below R_k2 (current sense push-pull!)
    jdot(f, 540, 240, INDIGO)
    wire(f, [(540, 240), (492, 240), (492, 180), g_top], INDIGO, 1.9)
    pin_dot(f, 444, 266)
    wire(f, [(444, 266), g_bot], ORANGE, 2.0)
    f.text(444, 254, "In", INK, 9.0, "middle", bold=True)
    resistor_v(f, 540, 290, 320, "R_k1", "680 Ω", INK, "left")
    gnd(f, 540, 320)
    # Output from top cathode via Cout to headphones!
    jdot(f, 540, 206, TEAL)
    cap_h(f, 540, 680, 206, "C_out", "100 µF", TEAL, -12)
    pin_dot(f, 680, 206, TEAL)
    f.text(722, 202, "300 Ω", TEAL, 9.2, "middle", bold=True)
    f.text(722, 216, "Phones!", TEAL, 9.2, "middle", bold=True)
    f.text(592, 356, "No OPT needed for 300 Ω headphones!", ORANGE, 9.0, "middle", bold=True)

    banner(f, 382, "Ultra-Linear Sweet Spot (43% Tap): ~85% of Full Pentode Power With Less Than Half the Output Impedance & THD!",
           "SRPP Active Push-Pull Load Boosts Gain AND Halves Z_out — Classic DIY Tube Headphone Amplifier!")
    f.diagram("tube-lab-ultralinear-srpp")


def _lab18_cold_clipper():
    f = Figure(
        "Lab 18 Schematic: SLO 39 kΩ Cold-Clipper & Dumble Plate-to-Grid Miller Snubber",
        "Schematic of a high-gain tube stage combining a 39 kOhm unbypassed cathode cold-clipper for asymmetric metal tightness with a 22 to 180 pF plate-to-grid Miller snubber capacitor.",
        378,
    )
    f.text(26, 56, "Two legendary boutique guitar-amp mods: a giant 39 kΩ cathode resistor tightens low-end mud, and a tiny C_snub melts fizz!",
           MUTED, 12.1, "start")

    f.rect(26, 72, 434, 244, TINT_SLATE, GRID, 10)
    rail(f, 246, 104, "B+ (+280 V)", ORANGE)
    resistor_v(f, 246, 104, 166, "RP", "100 kΩ", INK, "right")
    g, p, k = triode(f, 246, 200, "ECC83", ORANGE)
    wire(f, [(246, 166), p], INK, 1.9)

    # Pre-EQ High-Pass Cc on input
    pin_dot(f, 52, 200)
    f.text(52, 186, "Hi-Gain In", INK, 8.8, "middle", bold=True)
    cap_h(f, 52, 148, 200, "C_pre", "2.2 nF (tight!)", TEAL, -12)
    wire(f, [(148, 200), g], ORANGE, 2.0)

    # Dumble Plate-to-Grid Miller Snubber Cap!
    jdot(f, 246, 164, INDIGO)
    jdot(f, 164, 200, INDIGO)
    wire(f, [(164, 200), (164, 144)], INDIGO, 2.1)
    cap_h(f, 164, 224, 144, "C_snub", "22–180 pF", INDIGO, -11)
    wire(f, [(224, 144), (224, 164), (246, 164)], INDIGO, 2.1)

    # SLO 39 kOhm unbypassed cold-clipper cathode!
    resistor_v(f, 246, 224, 286, "RK = 39 kΩ!", "NO CK bypass!", DANGER, "left")
    gnd(f, 246, 286)

    # Output
    cap_h(f, 246, 420, 164, "Cc", "22 nF", TEAL)
    pin_dot(f, 420, 164, TEAL)
    f.text(420, 184, "Out", TEAL, 9.2, "middle", bold=True)

    # Right explanation card
    f.rect(476, 72, 298, 244, TINT_WARN, "#e7bfa9", 10)
    f.text(625, 96, "Why Both Mods Work Together", ORANGE, 12.2, "middle", bold=True)
    stage_box(f, 492, 114, 266, 56, "1. Pre-EQ (2.2 nF High-Pass)", "Strips sub-bass BEFORE clipping → tight chug!", TINT_TEAL, TEAL, TEAL)
    stage_box(f, 492, 180, 266, 56, "2. 39 kΩ Cold-Clipper (SLO)", "Biases V_gk ≈ −2.8 V near cutoff → crisp H2!", TINT_DANGER, DANGER, DANGER)
    stage_box(f, 492, 246, 266, 56, "3. Miller Snubber (Dumble)", "C_snub × (1 + |A_v|) rolls off > 6 kHz fizz!", TINT_SLATE, INDIGO, INDIGO)

    banner(f, 328, "Miller Snubber Magic:  A Tiny 47 pF Cap From Plate to Grid Looks Like ~2,800 pF to Treble Fizz — Smooth Lead Tone!",
           "Never bypass the 39 kΩ SLO cathode resistor — leaving it unbypassed is what creates the asymmetrical cold-clip shelf!")
    f.diagram("tube-lab-cold-clipper-pre-eq")


def _lab19_opt_pt():
    f = Figure(
        "Lab 19 Schematic: Real Steinmetz OPT Model & 3-Winding Tube Power Transformer",
        "Side-by-side schematics of a real output transformer equivalent model with Rpri, Lleak, Cw, Lpri, and 4/8/16 ohm speaker taps alongside a 3-winding tube amp power transformer.",
        410,
    )
    f.text(26, 56, "Inside the two heaviest iron blocks on every tube amp: real OPT parasitics (left) and the 3 isolated PT windings (right)!",
           MUTED, 12.1, "start")

    # Left: Real Steinmetz OPT Equivalent Circuit
    f.rect(26, 72, 378, 276, TINT_TEAL, "#9ecfd4", 10)
    f.text(215, 94, "1. Real Output Transformer (Steinmetz OPT)", TEAL, 11.8, "middle", bold=True)
    f.text(215, 109, "L_pri sets bass · L_leak + C_w set treble · Taps scale 1 : √2 : 2", MUTED, 8.9, "middle")

    pin_dot(f, 44, 178)
    f.text(44, 162, "Tube", ORANGE, 8.8, "middle", bold=True)
    resistor_h(f, 44, 120, 178, "R_pri", "120 Ω", INK, -10)
    inductor_h(f, 120, 206, 178, "L_leak", "15–300mH", DANGER)
    jdot(f, 206, 178, INDIGO)
    cap_v(f, 206, 178, 256, "C_w", "220 pF", ORANGE, "left")
    gnd(f, 206, 256)

    (ptop, _, pbot), (stop, sbot) = transformer(f, 272, 206, h=56, ct_pri=False, label="L_pri (10–45 H)", sub="Air gap in SE!", color=INDIGO)
    wire(f, [(206, 178), ptop], INDIGO, 2.0)
    wire(f, [pbot, (234, pbot[1]), (234, pbot[1] + 22)], INK, 1.9)
    gnd(f, 234, pbot[1] + 22)

    # Multi-tap secondary 4 / 8 / 16 Ohm
    wire(f, [stop, (344, stop[1])], TEAL, 2.0)
    wire(f, [(294, 198), (344, 198)], TEAL, 2.0)
    wire(f, [(294, 214), (344, 214)], TEAL, 2.0)
    wire(f, [sbot, (336, sbot[1])], INK, 2.0)
    gnd(f, 336, sbot[1])
    for ty, lbl in ((stop[1], "16 Ω"), (198, "8 Ω"), (214, "4 Ω")):
        pin_dot(f, 344, ty, TEAL)
        f.text(352, ty + 3.5, lbl, TEAL, 8.8, "start", bold=True)
    f.text(215, 314, "Interleaved P-S-P-S-P windings slash L_leak 10×!", TEAL, 8.9, "middle", bold=True)
    f.text(215, 332, "f_low = R_eq/(2π·L_pri) · f_hi ≈ (r_p+Z_p)/(2π·L_leak)", MUTED, 8.4, "middle")

    # Right: 3-Winding Tube Power Transformer
    f.rect(420, 72, 354, 276, TINT_WARN, "#e7bfa9", 10)
    f.text(597, 94, "2. 3-Winding Tube Power Transformer (PT)", ORANGE, 11.8, "middle", bold=True)
    f.text(597, 109, "120/230 V Mains → 3 Isolated Secondaries (~195 VA!)", MUTED, 8.9, "middle")

    # Primary on left
    stage_box(f, 436, 152, 86, 108, "Mains Pri", "120/230 V\n50/60 Hz", TINT_SLATE, INDIGO, INDIGO)
    # Iron core bar
    wire(f, [(538, 126), (538, 294)], SLATE, 3.0)
    wire(f, [(546, 126), (546, 294)], SLATE, 3.0)
    f.text(542, 310, "Iron Core", SLATE, 8.4, "middle", bold=True)

    # 3 Isolated Secondaries stacked on right
    stage_box(f, 562, 124, 196, 48, "1. HV B+ (280–0–280 V)", "1.65× VA for cap-input spikes!", TINT_DANGER, DANGER, DANGER)
    stage_box(f, 562, 184, 196, 48, "2. Heaters (6.3 V / 4.5 A)", "3.15–0–3.15 V CT kills hum!", TINT_TEAL, TEAL, TEAL)
    stage_box(f, 562, 244, 196, 48, "3. Rectifier (5.0 V / 2 A)", "Floats at +360 V — ISOLATED!", TINT_WARN, ORANGE, ORANGE)
    f.text(597, 332, "60 Hz PT on 50 Hz mains → +20% core flux (B_max)!", DANGER, 8.7, "middle", bold=True)

    banner(f, 360, "Chassis Layout Golden Rule:  Mount the PT and OPT 90° Orthogonal to Each Other to Cancel 50/60 Hz Magnetic Hum Pickup!",
           "Never power up a tube amp without a speaker (or dummy load) plugged into the OPT secondary!")
    f.diagram("tube-lab-output-power-transformer")


def draw():
    _lab01_self_bias()
    _lab02_push_pull()
    _lab03_transformer()
    _lab04_overdrive_tone()
    _lab05_coupling_bandwidth()
    _lab06_nfb_damping()
    _lab07_phase_splitter()
    _lab08_power_supply()
    _lab09_volume_bright()
    _lab10_soa_dissipation()
    _lab11_riaa_phono()
    _lab12_realtime_tran()
    _lab13_newton_koren()
    _lab14_blocking_distortion()
    _lab15_aliasing_oversampling()
    _lab16_schur_mna()
    _lab17_ultralinear_srpp()
    _lab18_cold_clipper()
    _lab19_opt_pt()


if __name__ == "__main__":
    draw()
