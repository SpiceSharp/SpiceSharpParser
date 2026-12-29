"""Six companion color-coded schematic diagrams for the Very Easy Audio Basics articles."""
import math

from plotting import Figure, GRID, INK, MUTED, ORANGE, TEAL
from schematic_primitives import (
    DANGER, INDIGO, SLATE, TINT_ORANGE, TINT_SLATE, TINT_TEAL, TINT_WARN,
    banner, cap_h, cap_v, gnd, jdot, pin_dot, rail, resistor_h, resistor_v,
    speaker, stage_box, transformer, wire,
)


def _mini_wave(f, x0, y0, w, amp, cycles, color, phase=0.0, width=2.0, dash=None):
    pts = []
    for k in range(37):
        t = k / 36.0
        px = x0 + w * t
        py = y0 - amp * math.sin(2.0 * math.pi * cycles * t + phase)
        pts.append((px, py))
    wire(f, pts, color, width, dash)


def _opamp_tri(f, cx, cy, label="", color=TEAL):
    """Simple op-amp triangle centered near (cx, cy). Returns (inv_in, noninv_in, out)."""
    x_l, x_r = cx - 26, cx + 28
    y_t, y_b = cy - 26, cy + 26
    f.content.append(
        f'<polygon points="{x_l},{y_t} {x_l},{y_b} {x_r},{cy}" '
        f'fill="white" stroke="{color}" stroke-width="2.0" stroke-linejoin="round"/>'
    )
    f.text(x_l + 8, cy - 8, "−", ORANGE, 11.5, "middle", bold=True)
    f.text(x_l + 8, cy + 14, "+", TEAL, 11.0, "middle", bold=True)
    if label:
        f.text(cx - 4, cy + 3, label, color, 8.2, "middle", bold=True)
    return (x_l, cy - 11), (x_l, cy + 11), (x_r, cy)


def _draw_volume_pot_diagram():
    f = Figure(
        "Inside a Volume Potentiometer & Its Midpoint Cable Trap",
        "Left: a potentiometer acts as two series resistors R_TOP and R_BOT sharing one movable wiper. Right: at 50% rotation, the wiper presents R_pot/4 source resistance driving cable capacitance and next-stage load.",
        352,
    )
    f.text(
        26, 56,
        "A volume knob splits one resistor into two — and at halfway (x = 0.5), its output resistance peaks at R_pot / 4.",
        MUTED, 11.8, "start",
    )

    # Left card: Inside a potentiometer
    f.rect(26, 72, 366, 212, TINT_TEAL, "#9ecfd4", 10)
    f.text(209, 93, "1. Inside a Volume Potentiometer", TEAL, 11.8, "middle", bold=True)
    f.text(209, 108, "Two series resistors sharing one movable wiper (0 ≤ x ≤ 1)", MUTED, 8.8, "middle")

    # Top input pin -> R_TOP -> wiper junction -> R_BOT -> GND
    pin_dot(f, 112, 134, ORANGE)
    f.text(104, 138, "IN", ORANGE, 9.4, "end", bold=True)
    wire(f, [(112, 134), (168, 134)], ORANGE, 2.0)
    resistor_v(f, 168, 134, 192, "R_TOP", "R_pot·(1 − x)", INK, "left")
    jdot(f, 168, 192, TEAL)
    resistor_v(f, 168, 192, 248, "R_BOT", "R_pot·x", INK, "left")
    gnd(f, 168, 248)

    # Wiper arrow to OUT
    f.arrow(204, 192, 174, 192, TEAL, 2.0)
    wire(f, [(202, 192), (274, 192)], TEAL, 2.0)
    pin_dot(f, 274, 192, TEAL)
    f.text(282, 196, "OUT (wiper)", TEAL, 9.2, "start", bold=True)

    f.rect(204, 126, 174, 48, "white", "#b9dce0", 6)
    f.text(291, 143, "Unloaded Divider", INK, 9.2, "middle", bold=True)
    f.text(291, 157, "Linear: V_out = V_in · x", ORANGE, 8.4, "middle", bold=True)
    f.text(291, 169, "Audio:  V_out ≈ V_in · x³", TEAL, 8.4, "middle", bold=True)

    f.text(291, 232, "x = 0 → muted (0 V)", MUTED, 8.4, "middle")
    f.text(291, 246, "x = 1 → full level (0 dB)", MUTED, 8.4, "middle")

    # Right card: Midpoint Thevenin trap
    f.rect(408, 72, 366, 212, TINT_ORANGE, "#e7bfa9", 10)
    f.text(591, 93, "2. Midpoint Trap (x = 50% Rotation)", ORANGE, 11.8, "middle", bold=True)
    f.text(591, 108, "R_TOP || R_BOT = R_pot / 4 forms a treble RC filter with cable!", MUTED, 8.8, "middle")

    pin_dot(f, 444, 164, ORANGE)
    f.text(444, 151, "V_in/2", ORANGE, 8.6, "middle", bold=True)
    resistor_h(f, 444, 566, 164, "R_wiper", "R_pot / 4", ORANGE)
    jdot(f, 566, 164, TEAL)
    wire(f, [(566, 164), (664, 164)], TEAL, 2.0)
    cap_v(f, 566, 164, 224, "C_cable", "1 nF", TEAL, "left")
    gnd(f, 566, 224)
    jdot(f, 664, 164, INDIGO)
    resistor_v(f, 664, 164, 224, "R_in", "≥ 10× R_pot", INDIGO, "right")
    gnd(f, 664, 224)

    f.rect(424, 250, 334, 24, "white", "#e7bfa9", 5)
    f.text(591, 266, "10 kΩ pot → −0.4 dB @ 20 kHz   |   100 kΩ pot → −10.1 dB!", ORANGE, 8.6, "middle", bold=True)

    banner(
        f, 298,
        "Design Rule:  Keep Pot Resistance Moderate (10–50 kΩ) and Next-Stage Input Impedance ≥ 10× the Pot!",
        "Lower wiper resistance keeps cables bright; high input impedance preserves both level and smooth audio taper.",
    )
    f.diagram("audio-basics-volume-pot")


def _draw_phase_summing_diagram():
    f = Figure(
        "Polarity Flip vs. Time Delay Summing (Comb Filtering)",
        "Left: summing two identical waves in phase doubles amplitude (+6 dB), while flipping polarity cancels them to 0 V at all frequencies. Right: summing a signal with a 1 ms delayed copy creates frequency-dependent nulls and peaks.",
        356,
    )
    f.text(
        26, 56,
        "Polarity reverses every frequency by 180°; a fixed delay shifts phase by 360° × f × T, making a comb of nulls and peaks.",
        MUTED, 11.4, "start",
    )

    # Left card: Polarity flip
    f.rect(26, 72, 366, 216, TINT_TEAL, "#9ecfd4", 10)
    f.text(209, 93, "1. Polarity: Add (+6 dB) vs. Cancel (0 V)", TEAL, 11.8, "middle", bold=True)
    f.text(209, 108, "Flipping polarity multiplies by −1 at every frequency", MUTED, 8.8, "middle")

    # Top row: In-phase sum
    f.rect(42, 120, 334, 72, "white", "#b9dce0", 7)
    f.text(54, 136, "In-Phase (0°)", TEAL, 9.2, "start", bold=True)
    _mini_wave(f, 54, 164, 52, 12, 1.5, TEAL, 0.0, 2.0)
    f.text(122, 168, "+", INK, 13.0, "middle", bold=True)
    _mini_wave(f, 138, 164, 52, 12, 1.5, INDIGO, 0.0, 2.0)
    f.text(206, 168, "=", INK, 13.0, "middle", bold=True)
    _mini_wave(f, 222, 164, 54, 20, 1.5, TEAL, 0.0, 2.6)
    f.text(286, 160, "2.0 V pk", TEAL, 9.4, "start", bold=True)
    f.text(286, 174, "(+6.0 dB)", MUTED, 8.4, "start")

    # Bottom row: Out-of-phase cancel
    f.rect(42, 204, 334, 72, "white", "#e7bfa9", 7)
    f.text(54, 220, "Inverted (180°)", ORANGE, 9.2, "start", bold=True)
    _mini_wave(f, 54, 248, 52, 12, 1.5, TEAL, 0.0, 2.0)
    f.text(122, 252, "+", INK, 13.0, "middle", bold=True)
    _mini_wave(f, 138, 248, 52, 12, 1.5, ORANGE, math.pi, 2.0)
    f.text(206, 252, "=", INK, 13.0, "middle", bold=True)
    wire(f, [(222, 248), (276, 248)], DANGER, 2.6)
    f.text(286, 244, "0.0 V", DANGER, 9.6, "start", bold=True)
    f.text(286, 258, "(Full Null!)", DANGER, 8.4, "start")

    # Right card: Delay summing (comb filter)
    f.rect(408, 72, 366, 216, TINT_SLATE, "#b7c7d1", 10)
    f.text(591, 93, "2. Direct + 1 ms Delay = Comb Filter", INDIGO, 11.8, "middle", bold=True)
    f.text(591, 108, "Phase shift = 360° × f × T changes with frequency!", MUTED, 8.8, "middle")

    # Branching signal paths into Sigma summing node
    pin_dot(f, 434, 158, INK)
    f.text(434, 145, "In", INK, 9.0, "middle", bold=True)
    wire(f, [(434, 158), (470, 158)], INK, 2.0)
    jdot(f, 470, 158, INK)
    # Top direct path
    wire(f, [(470, 158), (470, 132), (656, 132), (656, 144)], TEAL, 2.0)
    f.text(560, 126, "Direct path (0 ms)", TEAL, 8.6, "middle", bold=True)
    # Bottom delayed path
    wire(f, [(470, 158), (470, 184), (506, 184)], ORANGE, 2.0)
    stage_box(f, 506, 166, 110, 34, "Delay T = 1 ms", "", TINT_WARN, ORANGE, ORANGE)
    wire(f, [(616, 184), (656, 184), (656, 172)], ORANGE, 2.0)
    # Summing node
    f.content.append(f'<circle cx="656" cy="158" r="14" fill="white" stroke="{INDIGO}" stroke-width="2.2"/>')
    f.text(656, 163, "Σ", INDIGO, 14.0, "middle", bold=True)
    wire(f, [(670, 158), (732, 158)], INDIGO, 2.2)
    pin_dot(f, 732, 158, INDIGO)
    f.text(742, 162, "Sum", INDIGO, 9.0, "start", bold=True)

    # Three frequency outcome pills
    pills = [
        (424, "250 Hz (90°)", "1.41 V (+3 dB)", TINT_SLATE, INDIGO),
        (538, "500 Hz (180°)", "0.00 V (NULL!)", TINT_ORANGE, DANGER),
        (652, "1 kHz (360°)", "2.00 V (+6 dB)", TINT_TEAL, TEAL),
    ]
    for px, top, bot, bg, col in pills:
        f.rect(px, 214, 106, 56, bg, col, 7)
        f.text(px + 53, 234, top, col, 8.8, "middle", bold=True)
        f.text(px + 53, 252, bot, INK, 8.4, "middle", bold=True)

    banner(
        f, 302,
        "Rule of Thumb:  First Delay Null = 1 / (2·T)   ·   First Peak = 1 / T   (T = 1 ms → 500 Hz Null, 1 kHz Peak)",
        "Check relative polarity on stereo speakers, dual mics, and parallel FX mixes whenever bass or mids vanish!",
    )
    f.diagram("audio-basics-phase-summing")


def _draw_negative_feedback_diagram():
    f = Figure(
        "Negative Feedback: Loop Block Diagram & 10× Op-Amp Implementation",
        "Left: cruise-control negative feedback loop subtracting beta times V_out from V_in before a high-gain amplifier A. Right: real non-inverting op-amp using Rf = 9 kOhm and Rg = 1 kOhm to lock closed-loop gain at 10x.",
        356,
    )
    f.text(
        26, 56,
        "Subtracting a fraction β of the output forces a wild high-gain amplifier A to obey two precision resistors: Gain ≈ 1 / β.",
        MUTED, 11.4, "start",
    )

    # Left card: Block diagram
    f.rect(26, 72, 366, 216, TINT_SLATE, "#b7c7d1", 10)
    f.text(209, 93, "1. The Cruise-Control Feedback Loop", INDIGO, 11.8, "middle", bold=True)
    f.text(209, 108, "Error = V_in − β·V_out shrinks toward zero when A·β ≫ 1", MUTED, 8.8, "middle")

    # V_in -> summing node -> Amp A -> V_out
    pin_dot(f, 48, 154, INK)
    f.text(48, 140, "V_in", INK, 9.2, "middle", bold=True)
    f.arrow(52, 154, 86, 154, INK, 2.0)
    f.content.append(f'<circle cx="102" cy="154" r="14" fill="white" stroke="{INDIGO}" stroke-width="2.0"/>')
    f.text(102, 159, "Σ", INDIGO, 13.5, "middle", bold=True)
    f.text(80, 146, "+", TEAL, 10.0, "middle", bold=True)
    f.text(114, 178, "−", ORANGE, 12.0, "middle", bold=True)

    f.arrow(116, 154, 172, 154, TEAL, 2.0)
    f.text(144, 145, "error", TEAL, 8.2, "middle", bold=True)
    stage_box(f, 174, 130, 124, 48, "Amplifier (A)", "Open-loop: 100–10,000", TINT_TEAL, TEAL, TEAL)
    wire(f, [(298, 154), (358, 154)], INK, 2.2)
    jdot(f, 326, 154, ORANGE)
    pin_dot(f, 358, 154, TEAL)
    f.text(358, 140, "V_out", TEAL, 9.2, "middle", bold=True)

    # Bottom feedback branch
    wire(f, [(326, 154), (326, 224), (288, 224)], ORANGE, 2.0)
    stage_box(f, 174, 204, 114, 40, "Feedback (β)", "β = 0.1 (1/10)", TINT_WARN, ORANGE, ORANGE)
    wire(f, [(174, 224), (102, 224), (102, 172)], ORANGE, 2.0)
    f.arrow(102, 184, 102, 170, ORANGE, 2.0)
    f.text(136, 214, "β·V_out", ORANGE, 8.5, "middle", bold=True)

    f.text(209, 272, "Closed-Loop Gain  =  A / (1 + A·β)  ≈  1 / β", INK, 9.4, "middle", bold=True)

    # Right card: Non-inverting op-amp
    f.rect(408, 72, 366, 216, TINT_TEAL, "#9ecfd4", 10)
    f.text(591, 93, "2. Real 10× Non-Inverting Amplifier", TEAL, 11.8, "middle", bold=True)
    f.text(591, 108, "R_f = 9 kΩ and R_g = 1 kΩ lock β = 0.1 → Gain = 10×", MUTED, 8.8, "middle")

    inv, non, out = _opamp_tri(f, 594, 166, "A", TEAL)
    pin_dot(f, 456, non[1], TEAL)
    wire(f, [(456, non[1]), non], TEAL, 2.0)
    f.text(448, non[1] + 4, "V_in", TEAL, 9.2, "end", bold=True)

    wire(f, [out, (728, out[1])], INK, 2.0)
    pin_dot(f, 728, out[1], TEAL)
    f.text(736, out[1] + 4, "V_out", TEAL, 9.2, "start", bold=True)

    # Feedback network on top (Rf) and down to ground (Rg)
    jdot(f, 678, out[1], ORANGE)
    wire(f, [(678, out[1]), (678, 128)], ORANGE, 1.9)
    resistor_h(f, 522, 678, 128, "R_f = 9 kΩ", "", ORANGE, -9)
    wire(f, [(522, 128), (522, inv[1]), inv], ORANGE, 1.9)
    jdot(f, 522, inv[1], ORANGE)
    resistor_v(f, 522, inv[1], 234, "R_g", "1 kΩ", INK, "left")
    gnd(f, 522, 234)
    f.text(591, 274, "A = 100 → 9.09×   |   A = 1,000 → 9.90×   |   A = 10,000 → 9.99×", TEAL, 8.2, "middle", bold=True)

    banner(
        f, 302,
        "The Three Gifts of Negative Feedback:  Stable Gain (1/β)  ·  Lower Distortion (÷ 1+Aβ)  ·  Wider Bandwidth (× 1+Aβ)",
        "Remember the limits: feedback cannot un-clip a rail-limited output, and excess phase shift at high frequency causes oscillation.",
    )
    f.diagram("audio-basics-negative-feedback")


def _draw_power_supply_diagram():
    f = Figure(
        "Linear Audio Power Supply: Transformer, Bridge, Reservoir & RC Filter",
        "Schematic of a 12 V AC secondary driving a 4-diode full-wave bridge rectifier, a 47 to 1000 microfarad reservoir capacitor, and an RC post-filter producing a quiet DC audio rail.",
        360,
    )
    f.text(
        26, 56,
        "Each stage removes more 50/60 Hz mains wiggle: bridge flips both halves → reservoir fills gaps → RC filter polishes rail.",
        MUTED, 11.4, "start",
    )

    f.rect(26, 72, 748, 222, TINT_SLATE, "#b7c7d1", 10)

    # 1. Transformer secondary (12 V RMS AC)
    (ptop, _, pbot), (stop, sbot) = transformer(f, 96, 152, h=56, label="12 V AC", sub="50/60 Hz", color=INDIGO)
    f.text(46, 156, "Mains", MUTED, 8.8, "middle", bold=True)

    # 2. Bridge Rectifier box
    wire(f, [stop, (164, stop[1])], ORANGE, 2.0)
    wire(f, [sbot, (164, sbot[1])], ORANGE, 2.0)
    stage_box(f, 164, 116, 116, 72, "Bridge Rectifier", "4 Diodes (D1–D4)\n−1.4 V drop", TINT_WARN, ORANGE, ORANGE)

    # Bridge DC+ and GND outputs
    wire(f, [(280, 132), (376, 132)], ORANGE, 2.2)
    wire(f, [(280, 174), (316, 174), (316, 206), (684, 206)], INK, 2.0)
    gnd(f, 316, 206)

    # 3. Reservoir capacitor C_filt
    jdot(f, 376, 132, TEAL)
    cap_v(f, 376, 132, 206, "C_filt", "47–1000 µF", TEAL, "right")
    jdot(f, 376, 206, INK)
    f.text(364, 114, "Unfiltered (+15.6 V)", ORANGE, 8.8, "middle", bold=True)

    # 4. RC post-filter
    resistor_h(f, 376, 540, 132, "R_filt (100 Ω)", "", INK, 17)
    jdot(f, 540, 132, TEAL)
    cap_v(f, 540, 132, 206, "C_post", "1000 µF", TEAL, "right")
    jdot(f, 540, 206, INK)

    # 5. Quiet DC Rail -> Load
    wire(f, [(540, 132), (684, 132)], TEAL, 2.4)
    jdot(f, 684, 132, TEAL)
    resistor_v(f, 684, 132, 206, "R_load", "Audio Stage", INDIGO, "right")
    jdot(f, 684, 206, INK)
    f.text(642, 116, "Quiet DC Rail (−36 dB ripple!)", TEAL, 8.8, "middle", bold=True)

    # Bottom mini waveform progression strip
    boxes = [
        (46, 150, "1. Secondary AC", "16.97 Vpk sine", "sine", INDIGO),
        (220, 160, "2. After Bridge", "100 Hz half-sine pulses", "pulses", ORANGE),
        (404, 166, "3. After C_filt", "0.14–2.46 Vpp sawtooth", "ripple", ORANGE),
        (594, 160, "4. After RC + PSRR", "Sub-mV quiet DC!", "flat", TEAL),
    ]
    for bx, bw, title, sub, kind, col in boxes:
        f.rect(bx, 232, bw, 52, "white", "#cbd8df", 6)
        f.text(bx + bw / 2, 246, title, col, 8.6, "middle", bold=True)
        wx0, wy0, ww = bx + 16, 261, bw - 32
        if kind == "sine":
            _mini_wave(f, wx0, wy0, ww, 6.5, 2.0, col, 0.0, 1.8)
        elif kind == "pulses":
            pts = [(wx0 + ww * k / 40.0, wy0 + 5 - 10.0 * abs(math.sin(2.0 * math.pi * k / 40.0))) for k in range(41)]
            wire(f, pts, col, 1.8)
        elif kind == "ripple":
            pts = [(wx0 + ww * k / 40.0, wy0 - 3 + 4.0 * ((k % 10) / 10.0)) for k in range(41)]
            wire(f, pts, col, 1.8)
        else:
            wire(f, [(wx0, wy0 - 2), (wx0 + ww, wy0 - 2)], col, 2.2)
        f.text(bx + bw / 2, 278, sub, MUTED, 7.8, "middle")

    banner(
        f, 306,
        "Ripple Estimate:  V_ripple ≈ I_load / (2 · f_mains · C)   ·   Double C = Half Ripple   ·   +60 dB PSRR = 1,000× Quieter!",
        "Safety reminder: model low-voltage secondaries in SPICE, keep charging pulses off signal grounds, and never lift mains earth.",
    )
    f.diagram("audio-basics-power-supply")


def _draw_microphones_pickups_diagram():
    f = Figure(
        "Electrical Models of Dynamic Mics, Piezo Pickups & 48 V Phantom Power",
        "Three side-by-side schematics showing a 600 ohm dynamic microphone divider, a 10 nF capacitive piezo pickup requiring a 1 to 10 megohm buffer, and 48 V phantom power delivered through matched 6.8 kilohm resistors.",
        366,
    )
    f.text(
        26, 56,
        "Every transducer has a different source impedance — match the preamp input to preserve signal level and bass!",
        MUTED, 11.6, "start",
    )

    # Card 1: Dynamic Mic
    f.rect(26, 72, 238, 224, TINT_TEAL, "#9ecfd4", 10)
    f.text(145, 93, "1. Dynamic Mic (Coil)", TEAL, 11.4, "middle", bold=True)
    f.text(145, 108, "Resistive 150–600 Ω · No power", MUTED, 8.6, "middle")

    f.content.append(f'<circle cx="62" cy="184" r="14" fill="white" stroke="{TEAL}" stroke-width="1.9"/>')
    _mini_wave(f, 54, 184, 16, 4.5, 1.0, TEAL, 0.0, 1.6)
    f.text(62, 140, "V_mic", TEAL, 8.4, "middle", bold=True)
    wire(f, [(62, 170), (62, 148), (82, 148)], INK, 1.9)
    resistor_h(f, 82, 166, 148, "R_mic", "600 Ω", ORANGE)
    wire(f, [(166, 148), (200, 148)], TEAL, 2.0)
    jdot(f, 200, 148, TEAL)
    resistor_v(f, 200, 148, 220, "R_in", "10 kΩ", INDIGO, "right")
    wire(f, [(62, 198), (62, 220), (200, 220)], INK, 1.9)
    gnd(f, 130, 220)
    f.text(145, 266, "Keep R_in ≥ 10 × R_mic", TEAL, 8.8, "middle", bold=True)
    f.text(145, 281, "(600 Ω → 10 kΩ = −0.5 dB loss)", MUTED, 8.2, "middle")

    # Card 2: Piezo Pickup
    f.rect(281, 72, 238, 224, TINT_ORANGE, "#e7bfa9", 10)
    f.text(400, 93, "2. Piezo Pickup (Capacitive)", ORANGE, 11.4, "middle", bold=True)
    f.text(400, 108, "Small 10 nF cap → high-pass!", MUTED, 8.6, "middle")

    f.content.append(f'<circle cx="316" cy="184" r="14" fill="white" stroke="{ORANGE}" stroke-width="1.9"/>')
    _mini_wave(f, 308, 184, 16, 4.5, 1.0, ORANGE, 0.0, 1.6)
    f.text(316, 140, "V_piezo", ORANGE, 8.2, "middle", bold=True)
    wire(f, [(316, 170), (316, 148), (344, 148)], INK, 1.9)
    cap_h(f, 344, 416, 148, "C_piezo", "10 nF", ORANGE)
    wire(f, [(416, 148), (446, 148)], TEAL, 2.0)
    jdot(f, 446, 148, TEAL)
    resistor_v(f, 446, 148, 220, "R_in", "1–10 MΩ", TEAL, "right")
    wire(f, [(316, 198), (316, 220), (446, 220)], INK, 1.9)
    gnd(f, 382, 220)
    f.text(400, 266, "10 kΩ kills bass (−24 dB @ 100 Hz)!", DANGER, 8.5, "middle", bold=True)
    f.text(400, 281, "1 MΩ buffer → flat to 16 Hz!", TEAL, 8.4, "middle", bold=True)

    # Card 3: Condenser + 48 V Phantom Power
    f.rect(536, 72, 238, 224, TINT_SLATE, "#b7c7d1", 10)
    f.text(655, 93, "3. 48 V Phantom Power (P48)", INDIGO, 11.4, "middle", bold=True)
    f.text(655, 108, "Matched 6.8 kΩ feed on Pins 2 & 3", MUTED, 8.6, "middle")

    rail(f, 655, 134, "+48 V DC", ORANGE)
    wire(f, [(610, 134), (700, 134)], ORANGE, 2.0)
    jdot(f, 655, 134, ORANGE)
    resistor_v(f, 610, 134, 196, "6.8k", "", ORANGE, "left")
    resistor_v(f, 700, 134, 196, "6.8k", "", ORANGE, "right")

    # XLR Pin 2 (Hot) and Pin 3 (Cold) lines
    jdot(f, 610, 196, TEAL)
    jdot(f, 700, 196, INDIGO)
    wire(f, [(562, 196), (610, 196)], TEAL, 2.0)
    wire(f, [(700, 196), (748, 196)], INDIGO, 2.0)
    pin_dot(f, 562, 196, TEAL)
    pin_dot(f, 748, 196, INDIGO)
    f.text(562, 214, "Pin 2 (+)", TEAL, 8.2, "middle", bold=True)
    f.text(748, 214, "Pin 3 (−)", INDIGO, 8.2, "middle", bold=True)
    f.text(655, 226, "V_pin2 = V_pin3 → 0 V diff!", INK, 8.6, "middle", bold=True)
    f.text(655, 266, "Audio is differential; DC is equal", INDIGO, 8.6, "middle", bold=True)
    f.text(655, 281, "V_mic = 48 V − 3.4 kΩ · I_total", MUTED, 8.2, "middle")

    banner(
        f, 312,
        "Quick Match:  Dynamic Mic → ≥ 2–10 kΩ   ·   Piezo / Guitar → ≥ 1 MΩ Buffer   ·   Condenser → Clean +48 V Phantom",
        "Turn phantom power OFF before hot-plugging vintage ribbon microphones or unbalanced TS cables!",
    )
    f.diagram("audio-basics-microphones-pickups")


def _draw_audio_transformers_diagram():
    f = Figure(
        "Audio Transformers: Reflected Impedance, Bass Limit & Ground Isolation",
        "Left: a 17.68:1 output transformer reflects an 8 ohm loudspeaker to 2.5 kilohms at the primary while blocking DC. Right: primary magnetizing inductance L_p sets the bass cutoff, and a 1:1 transformer breaks ground loops.",
        360,
    )
    f.text(
        26, 56,
        "Magnetic coupling scales voltage by 1/n, current by n, and impedance by n² — with zero wire path for DC or ground hum!",
        MUTED, 11.4, "start",
    )

    # Left card: Impedance reflection 17.68:1
    f.rect(26, 72, 366, 220, TINT_TEAL, "#9ecfd4", 10)
    f.text(209, 93, "1. Turns Ratio & Reflected Load (n = 17.68 : 1)", TEAL, 11.4, "middle", bold=True)
    f.text(209, 108, "Impedance scales by n²:  17.68² × 8 Ω = 2,500 Ω", MUTED, 8.8, "middle")

    # AC source -> primary -> transformer -> speaker
    f.content.append(f'<circle cx="72" cy="176" r="14" fill="white" stroke="{ORANGE}" stroke-width="1.9"/>')
    _mini_wave(f, 64, 176, 16, 4.5, 1.0, ORANGE, 0.0, 1.6)
    f.text(72, 138, "1 V AC", ORANGE, 8.6, "middle", bold=True)

    (ptop, _, pbot), (stop, sbot) = transformer(f, 206, 176, h=58, label="n = 17.68 : 1", sub="DC blocked", color=INDIGO)
    wire(f, [(72, 162), (72, ptop[1]), ptop], ORANGE, 2.0)
    wire(f, [(72, 190), (72, pbot[1]), pbot], INK, 1.9)
    f.text(134, 138, "Z_p = 2.5 kΩ", INDIGO, 8.8, "middle", bold=True)
    f.text(134, 220, "I_p = 0.40 mA", MUTED, 8.2, "middle")

    wire(f, [stop, (292, stop[1]), (292, 166)], TEAL, 2.0)
    wire(f, [sbot, (292, sbot[1]), (292, 186)], INK, 1.9)
    speaker(f, 292, 176, "8 Ω")
    f.text(266, 138, "56.6 mV", TEAL, 8.8, "middle", bold=True)
    f.text(266, 220, "I_s = 7.07 mA", MUTED, 8.2, "middle")

    f.rect(42, 250, 334, 30, "white", "#9ecfd4", 6)
    f.text(209, 269, "V_s = V_p / n   ·   I_s = n · I_p   ·   Z_p = n² · Z_s", INK, 9.0, "middle", bold=True)

    # Right card: Bass limit (Lp) + Ground-loop isolation
    f.rect(408, 72, 366, 220, TINT_SLATE, "#b7c7d1", 10)
    f.text(591, 93, "2. Bass Limit (L_p) & 1:1 Isolation", INDIGO, 11.4, "middle", bold=True)
    f.text(591, 108, "Shunt magnetizing inductance L_p steals bass when ω·L_p drops", MUTED, 8.6, "middle")

    # Top sub-box: Bass limit equivalent circuit
    f.rect(424, 118, 334, 86, "white", "#cbd8df", 7)
    pin_dot(f, 444, 146, ORANGE)
    resistor_h(f, 444, 526, 146, "R_s (2.5k)", "", ORANGE, -9)
    jdot(f, 526, 146, INDIGO)
    wire(f, [(526, 146), (620, 146)], INDIGO, 2.0)
    # Shunt Lp coil (compact vertical box/inductor)
    wire(f, [(526, 146), (526, 160)], INDIGO, 1.9)
    f.rect(514, 160, 24, 22, TINT_SLATE, INDIGO, 4)
    f.text(526, 175, "L_p", INDIGO, 8.4, "middle", bold=True)
    wire(f, [(526, 182), (526, 194)], INK, 1.9)
    wire(f, [(444, 194), (620, 194)], INK, 1.8)
    # Reflected load R_ref
    wire(f, [(620, 146), (620, 160)], TEAL, 1.9)
    f.rect(604, 160, 32, 22, TINT_TEAL, TEAL, 4)
    f.text(620, 175, "R_ref", TEAL, 8.0, "middle", bold=True)
    wire(f, [(620, 182), (620, 194)], INK, 1.9)
    f.text(700, 148, "f_-3dB =", INK, 8.6, "middle", bold=True)
    f.text(700, 164, "(R_s||R_ref)", INDIGO, 8.4, "middle", bold=True)
    f.text(700, 179, "/ (2π · L_p)", INDIGO, 8.4, "middle", bold=True)

    # Bottom sub-box: 1:1 Isolation breaks ground loop
    f.rect(424, 214, 334, 68, TINT_TEAL, "#9ecfd4", 7)
    f.text(591, 230, "1:1 DI / Isolation Transformer Breaks Signal Ground Loops", TEAL, 8.8, "middle", bold=True)
    stage_box(f, 438, 240, 96, 32, "Source", "GND A (0.0 V)", "white", ORANGE, ORANGE)
    f.arrow(536, 256, 558, 256, ORANGE, 1.8)
    stage_box(f, 560, 240, 62, 32, "1 : 1", "No wire!", "white", INDIGO, INDIGO)
    f.arrow(624, 256, 646, 256, TEAL, 1.8)
    stage_box(f, 648, 240, 96, 32, "Mixer", "GND B (+0.2 V)", "white", TEAL, TEAL)

    banner(
        f, 306,
        "Big Bass Needs Big Iron:  At 2.5 kΩ || 2.5 kΩ, 2 H Rolls Off at 99 Hz (−14 dB @ 20 Hz) vs. 50 H Flat to 4 Hz!",
        "Use a signal-side 1:1 isolation transformer (DI box) to break hum loops — never disconnect mains safety earth!",
    )
    f.diagram("audio-basics-audio-transformers")


def draw():
    _draw_volume_pot_diagram()
    _draw_phase_summing_diagram()
    _draw_negative_feedback_diagram()
    _draw_power_supply_diagram()
    _draw_microphones_pickups_diagram()
    _draw_audio_transformers_diagram()


if __name__ == "__main__":
    draw()
