"""Companion SVG diagrams and plots for 4 Junior Audio Guides:
1. Op-Amps & Baxandall Tone Controls
2. Guitar Pedals & Soft/Hard Diode Clipping
3. Audio Grounding, Balanced XLR & Cable Capacitance
4. Decibels (dB), dBu/dBV & Gain Staging
"""
import math

from koren_guide import (_Panel, _halo_text)
from plotting import (Figure, GRID, INK, MUTED, ORANGE, TEAL)
from schematic_primitives import (
    DANGER, INDIGO, SLATE, TINT_DANGER, TINT_ORANGE, TINT_SLATE, TINT_TEAL, TINT_WARN,
    banner, cap_h, cap_v, diode_v, gnd, jdot, pin_dot, resistor_h, resistor_v, stage_box, wire,
)


def _opamp_tri(f, cx, cy, label="Op-Amp", col=TEAL):
    """Draw a compact right-pointing op-amp triangle centered near (cx, cy)."""
    pts = f"{cx - 22},{cy - 22} {cx - 22},{cy + 22} {cx + 24},{cy}"
    f.content.append(f'<polygon points="{pts}" fill="white" stroke="{col}" stroke-width="2.1"/>')
    f.text(cx - 14, cy - 6, "−", ORANGE, 11, "middle", bold=True)
    f.text(cx - 14, cy + 12, "+", TEAL, 11, "middle", bold=True)
    if label:
        f.text(cx, cy + 33, label, col, 8.6, "middle", bold=True)
    return (cx - 22, cy - 10), (cx - 22, cy + 10), (cx + 24, cy)  # inv, noninv, out


# ==============================================================================
# 1. OP-AMP AUDIO GUIDE (Diagram + Plot)
# ==============================================================================
def _draw_opamp_topologies():
    f = Figure(
        "Three Classic Audio Op-Amp Circuits (All Obey Just 2 Golden Rules!)",
        "Three side-by-side schematics of a Unity Buffer, Non-Inverting Amplifier, and Inverting Amplifier / Mixer built with an audio op-amp.",
        406,
    )
    f.text(
        26, 56,
        "Rule 1: Inputs draw 0 current  ·  Rule 2: Negative feedback forces V(−) = V(+)  — that's all you need for 90% of audio chips!",
        MUTED, 12.0, "start",
    )

    # Card 1: Unity Buffer (1x)
    f.rect(26, 72, 238, 272, TINT_TEAL, "#9ecfd4", 10)
    f.text(145, 93, "1. Unity Buffer (1×)", TEAL, 12.2, "middle", bold=True)
    f.text(145, 108, "Z_in = MΩ · Z_out < 1 Ω!", MUTED, 9.0, "middle")
    inv, non, out = _opamp_tri(f, 152, 200, "TL072", TEAL)
    pin_dot(f, 52, non[1])
    wire(f, [(52, non[1]), non], TEAL, 2.0)
    f.text(46, non[1] + 4, "In", INK, 9.2, "end", bold=True)
    wire(f, [out, (216, out[1])], INK, 2.0)
    pin_dot(f, 216, out[1])
    f.text(224, out[1] + 4, "Out", INK, 9.2, "start", bold=True)
    # Direct feedback wire out -> inv
    jdot(f, 198, out[1], ORANGE)
    wire(f, [(198, out[1]), (198, 152), (104, 152), (104, inv[1]), inv], ORANGE, 2.0)
    f.text(152, 144, "100% Feedback Wire!", ORANGE, 8.5, "middle", bold=True)
    f.text(145, 294, "A_v = +1.00× (0 dB)", TEAL, 9.6, "middle", bold=True)
    f.text(145, 312, "Drives long cables & tone", MUTED, 8.6, "middle")
    f.text(145, 326, "stacks with ZERO loss!", MUTED, 8.6, "middle")

    # Card 2: Non-Inverting Gain (1 + Rf/Rg)
    f.rect(281, 72, 238, 272, TINT_SLATE, INDIGO, 10)
    f.text(400, 93, "2. Non-Inverting Amp", INDIGO, 12.2, "middle", bold=True)
    f.text(400, 108, "A_v = 1 + (R_f / R_g) = +11×", MUTED, 9.0, "middle")
    inv2, non2, out2 = _opamp_tri(f, 408, 200, "NE5532", INDIGO)
    pin_dot(f, 306, non2[1])
    wire(f, [(306, non2[1]), non2], TEAL, 2.0)
    f.text(300, non2[1] + 4, "In", INK, 9.2, "end", bold=True)
    wire(f, [out2, (472, out2[1])], INK, 2.0)
    pin_dot(f, 472, out2[1])
    f.text(480, out2[1] + 4, "Out", INK, 9.2, "start", bold=True)
    jdot(f, 456, out2[1], ORANGE)
    wire(f, [(456, out2[1]), (456, 148)], ORANGE, 1.9)
    resistor_h(f, 356, 456, 148, "R_f = 10 kΩ", "", ORANGE, -10)
    wire(f, [(356, 148), (356, inv2[1]), inv2], ORANGE, 1.9)
    jdot(f, 356, inv2[1])
    resistor_v(f, 356, inv2[1], 260, "R_g", "1 kΩ", INK, "left")
    gnd(f, 356, 260)
    f.text(400, 304, "High Z_in · Same phase (+)", INDIGO, 9.2, "middle", bold=True)
    f.text(400, 322, "Great for guitar/mic preamps!", MUTED, 8.6, "middle")

    # Card 3: Inverting Amp / Summing Mixer (-Rf/Rin)
    f.rect(536, 72, 238, 272, TINT_WARN, "#e7bfa9", 10)
    f.text(655, 93, "3. Inverting / Mixer", ORANGE, 12.2, "middle", bold=True)
    f.text(655, 108, "A_v = −R_f / R_in  (Virtual GND!)", MUTED, 9.0, "middle")
    inv3, non3, out3 = _opamp_tri(f, 668, 200, "NE5532", ORANGE)
    wire(f, [non3, (624, non3[1]), (624, 248)], TEAL, 1.9)
    gnd(f, 624, 248)
    pin_dot(f, 550, inv3[1])
    resistor_h(f, 550, 622, inv3[1], "R_in", "10k", INK, -10)
    wire(f, [(622, inv3[1]), inv3], ORANGE, 1.9)
    jdot(f, 622, inv3[1], DANGER)
    wire(f, [(622, inv3[1]), (622, 148)], ORANGE, 1.9)
    resistor_h(f, 622, 718, 148, "R_f = 100 kΩ", "", ORANGE, -10)
    wire(f, [(718, 148), (718, out3[1]), out3, (736, out3[1])], INK, 1.9)
    jdot(f, 718, out3[1], ORANGE)
    pin_dot(f, 736, out3[1])
    f.text(655, 294, "V(−) sits at 0.00 V Virtual GND!", DANGER, 9.0, "middle", bold=True)
    f.text(655, 312, "Add more R_in resistors to mix", MUTED, 8.5, "middle")
    f.text(655, 326, "multiple channels cleanly!", MUTED, 8.5, "middle")

    banner(f, 356, "Single-Supply (+9 V / +12 V) Op-Amp Trick:  Tie the '+' Reference to a Buffered +Vcc/2 Virtual Ground & Add Cin / Cout!",
           "Never exceed the op-amp's ±V supply rails — and watch Gain-Bandwidth Product (f_max = GBW ÷ Gain)!")
    f.diagram("opamp-topologies")


def _draw_opamp_baxandall_gbw_plot():
    f = Figure(
        "Active Baxandall Tone Control & Op-Amp Gain-Bandwidth Trade-Off (GBW)",
        "Active Baxandall bass and treble boost/cut shelving curves on the left, and op-amp closed-loop bandwidth versus gain showing GBW = 10 MHz on the right.",
        392,
    )
    f.text(
        26, 56,
        "Active op-amp EQ gives symmetrical ±12 dB boost & cut with ZERO mid-scoop — while GBW = Gain × Bandwidth caps high-gain treble!",
        MUTED, 12.0, "start",
    )

    lfs = [1.3 + 3.0 * i / 140.0 for i in range(141)]
    p1 = _Panel(
        f, (58, 108, 392, 316), (1.3, 4.3), (-15.0, 15.0),
        [1.3, 2.0, 3.0, 4.0, 4.3], [-12, -6, 0, 6, 12],
        "1. Active Baxandall Bass & Treble EQ (±12 dB)",
        "Symmetrical shelving around 1 kHz — flat 0 dB at center!",
        "log10(Frequency in Hz): 2=100 Hz · 3=1 kHz · 4=10 kHz",
    )
    p1.draw_grid()
    f.line(p1.x0, p1.fy(0.0), p1.x1, p1.fy(0.0), SLATE, 1.3)

    def bax(freq, bass_db, treb_db):
        b = bass_db / (1.0 + (freq / 160.0) ** 1.6)
        t = treb_db / (1.0 + (3200.0 / freq) ** 1.6)
        return b + t

    p1.curve([(lf, bax(10 ** lf, 12.0, 12.0)) for lf in lfs], TEAL, 2.8)
    p1.curve([(lf, bax(10 ** lf, -12.0, -12.0)) for lf in lfs], ORANGE, 2.6, "6 3")
    p1.curve([(lf, bax(10 ** lf, 12.0, -10.0)) for lf in lfs], INDIGO, 2.2, "3 3")

    _halo_text(f, p1.fx(1.42), p1.fy(13.2), "+12 dB Boost", TEAL, 8.4, "start", True)
    _halo_text(f, p1.fx(1.42), p1.fy(-13.2), "−12 dB Cut", ORANGE, 8.4, "start", True)
    _halo_text(f, p1.fx(3.0), p1.fy(2.0), "Flat 0 dB @ Center", SLATE, 8.1, "middle", True)

    # Right panel: Op-Amp Gain-Bandwidth Product (GBW = 10 MHz, NE5532 vs 1 MHz LM741!)
    p2 = _Panel(
        f, (452, 108, 774, 266), (2.0, 7.0), (0.0, 82.0),
        [2, 3, 4, 5, 6, 7], [0, 20, 40, 60, 80],
        "2. Op-Amp Gain-Bandwidth Product (GBW Wall)",
        "2=100 Hz · 3=1 kHz · 4=10 kHz · 5=100 kHz · 6=1 MHz · 7=10 MHz",
        "log10(Frequency in Hz)  ·  Closed-Loop Gain (dB)",
    )
    p2.shade_x(2.0, 4.3, TINT_TEAL, "Audio Band", 0.90, TEAL, 8.4)
    p2.draw_grid()

    lfs2 = [2.0 + 5.0 * i / 150.0 for i in range(151)]

    def cl_db(freq, g_dc, gbw):
        fc = gbw / g_dc
        return max(0.0, 20.0 * math.log10(g_dc / math.hypot(1.0, freq / fc)))

    # Open-loop ceiling (NE5532 10 MHz)
    p2.curve([(lf, min(82.0, max(0.0, 20.0 * math.log10(10e6 / (10 ** lf))))) for lf in lfs2], SLATE, 1.8, "4 3")
    p2.curve([(lf, cl_db(10 ** lf, 1000.0, 10e6)) for lf in lfs2], ORANGE, 2.5)   # 60 dB -> fc = 10 kHz!
    p2.curve([(lf, cl_db(10 ** lf, 100.0, 10e6)) for lf in lfs2], INDIGO, 2.5)    # 40 dB -> fc = 100 kHz
    p2.curve([(lf, cl_db(10 ** lf, 10.0, 10e6)) for lf in lfs2], TEAL, 2.8)       # 20 dB -> fc = 1 MHz!

    _halo_text(f, p2.fx(2.2), p2.fy(64.5), "60 dB (f_c = 10 kHz!)", ORANGE, 8.2, "start", True)
    _halo_text(f, p2.fx(2.2), p2.fy(44.5), "40 dB (f_c = 100 kHz)", INDIGO, 8.2, "start", True)
    _halo_text(f, p2.fx(2.2), p2.fy(24.5), "20 dB (f_c = 1 MHz)", TEAL, 8.2, "start", True)
    _halo_text(f, p2.fx(5.8), p2.fy(46.0), "GBW = 10 MHz", SLATE, 8.2, "start", True)

    f.rect(452, 316, 322, 46, TINT_WARN, "#e7bfa9", 7)
    f.text(613, 334, "Never Ask One Op-Amp for +60 dB in Audio!", ORANGE, 9.4, "middle", bold=True)
    f.text(613, 350, "Split into two +30 dB stages → 30× wider bandwidth & 30× lower THD!", INK, 8.4, "middle", bold=True)

    f.save("opamp-baxandall-gbw", "")


# ==============================================================================
# 2. GUITAR PEDALS & DIODE CLIPPING (Diagram + Plot)
# ==============================================================================
def _draw_pedal_clipping_diagram():
    f = Figure(
        "Guitar Pedal Overdrive: Soft Clipping (Tube Screamer) vs. Hard Clipping (RAT/DS-1)",
        "Side-by-side schematics comparing soft feedback-loop diode clipping against hard shunt-to-ground diode clipping, plus asymmetric 2-vs-1 diodes and true versus buffered bypass.",
        412,
    )
    f.text(
        26, 56,
        "Move the EXACT same two 1N4148 diodes from inside the feedback loop to ground — and creamy blues crunch turns into aggressive rock distortion!",
        MUTED, 11.9, "start",
    )

    # Left: Soft Clipping (Tube Screamer)
    f.rect(26, 72, 366, 206, TINT_TEAL, "#9ecfd4", 10)
    f.text(209, 93, "1. Soft Clipping (Tube Screamer Style)", TEAL, 11.8, "middle", bold=True)
    f.text(209, 108, "Diodes IN feedback loop → Gain drops smoothly to 1×!", MUTED, 8.9, "middle")
    inv, non, out = _opamp_tri(f, 224, 212, "4558 / TL072", TEAL)
    pin_dot(f, 52, non[1])
    wire(f, [(52, non[1]), non], TEAL, 2.0)
    f.text(46, non[1] + 4, "In", INK, 9.2, "end", bold=True)
    wire(f, [out, (336, out[1])], INK, 2.0)
    pin_dot(f, 336, out[1])
    f.text(344, out[1] + 4, "Out", INK, 9.2, "start", bold=True)
    # Feedback resistor + anti-parallel diodes in parallel!
    jdot(f, 290, out[1], ORANGE)
    wire(f, [(290, out[1]), (290, 134)], ORANGE, 1.9)
    resistor_h(f, 152, 290, 134, "Drive Pot (50–500 kΩ)", "", INK, -10)
    # Anti-parallel diodes box in feedback
    f.rect(176, 154, 92, 24, TINT_WARN, ORANGE, 5)
    f.text(222, 170, "D1 ⇄ D2 (0.65V)", ORANGE, 8.6, "middle", bold=True)
    wire(f, [(152, 166), (176, 166)], ORANGE, 1.8)
    wire(f, [(268, 166), (290, 166)], ORANGE, 1.8)
    wire(f, [(152, 134), (152, inv[1]), inv], ORANGE, 1.9)
    jdot(f, 152, inv[1])
    resistor_v(f, 152, inv[1], 254, "4.7k", "", INK, "left")
    gnd(f, 152, 254)
    f.text(209, 268, "Clean signal STILL mixes through → warm, rounded blues!", TEAL, 8.7, "middle", bold=True)

    # Right: Hard Clipping (RAT / DS-1 / Fuzz)
    f.rect(408, 72, 366, 206, TINT_WARN, "#e7bfa9", 10)
    f.text(591, 93, "2. Hard Clipping (RAT / DS-1 Style)", ORANGE, 11.8, "middle", bold=True)
    f.text(591, 108, "Diodes shunt output straight to GND → Flat rock fuzz!", MUTED, 8.9, "middle")
    stage_box(f, 426, 146, 112, 64, "High-Gain", "Op-Amp (+35 dB)", TINT_SLATE, INDIGO, INDIGO)
    resistor_h(f, 538, 636, 178, "R_lim (1 kΩ)", "", INK, -10)
    jdot(f, 636, 178, DANGER)
    diode_v(f, 636, 178, 236, True, "D1", DANGER, "left")
    wire(f, [(636, 178), (682, 178)], DANGER, 1.9)
    jdot(f, 682, 178, DANGER)
    diode_v(f, 682, 178, 236, False, "D2", DANGER, "right")
    wire(f, [(636, 236), (682, 236)], INK, 1.9)
    gnd(f, 659, 236)
    wire(f, [(682, 178), (740, 178)], INK, 2.0)
    pin_dot(f, 740, 178)
    f.text(746, 182, "Out", INK, 9.2, "start", bold=True)
    f.text(591, 268, "Clamps peaks hard at ±V_f → punchy, compressed rock!", ORANGE, 8.7, "middle", bold=True)

    # Bottom row: Diode Flavors & Asymmetric Trick
    f.rect(26, 288, 748, 62, TINT_SLATE, GRID, 9)
    stage_box(f, 38, 298, 168, 42, "Germanium (0.3 V)", "Dark, squishy fuzz", TINT_WARN, ORANGE, ORANGE)
    stage_box(f, 222, 298, 168, 42, "Silicon 1N4148 (0.65 V)", "Classic crunch", TINT_TEAL, TEAL, TEAL)
    stage_box(f, 406, 298, 168, 42, "Red LED (1.8 V!)", "Loud, open Marshall roar", TINT_DANGER, DANGER, DANGER)
    stage_box(f, 590, 298, 172, 42, "Asymmetric (2 vs. 1)", "Adds warm even H2!", TINT_SLATE, INDIGO, INDIGO)

    banner(f, 360, "Pedalboard Tip — Buffered vs. True Bypass:  Put ONE Good Buffer Early on a Long Pedalboard to Stop 20 ft of Cable From Eating Treble!",
           "Every diode overdrive pedal runs safely on a touch-safe 9 V battery — the single best first DIY electronics project!")
    f.diagram("guitar-pedals-clipping")


def _draw_pedal_diodes_plot():
    f = Figure(
        "Pedal Clipping Waveforms: Germanium vs. Silicon vs. LED & Asymmetric H2",
        "Clipped guitar waveforms comparing Germanium 0.3 V, Silicon 0.65 V, and Red LED 1.8 V thresholds on the left, and symmetric versus asymmetric 2-vs-1 diode harmonic spectra on the right.",
        392,
    )
    f.text(
        26, 56,
        "Higher diode forward voltage V_f gives louder, cleaner punch — while putting 2 diodes one way and 1 the other unlocks tube-like H2!",
        MUTED, 12.0, "start",
    )

    p1 = _Panel(
        f, (58, 108, 392, 316), (0.0, 1.0), (-2.3, 2.3),
        [0, 0.25, 0.5, 0.75, 1.0], [-2, -1, 0, 1, 2],
        "1. Hard-Clipped Waveforms by Diode Type (2.2 Vpk in)",
        "Same input drive, 3 different clipping ceilings (V_f)!",
        "One 1 kHz Cycle (ms)  ·  Clipped Output (V)",
    )
    p1.draw_grid()
    f.line(p1.x0, p1.fy(0.0), p1.x1, p1.fy(0.0), SLATE, 1.1)

    def clip_diode(v, vf_pos, vf_neg, knee=0.08):
        if v >= 0:
            return vf_pos * math.tanh(v / (vf_pos + knee)) if vf_pos > 0.1 else v
        return -vf_neg * math.tanh(-v / (vf_neg + knee))

    ts = [k / 160.0 for k in range(161)]
    p1.curve([(t, 2.2 * math.sin(2 * math.pi * t)) for t in ts], SLATE, 1.4, "4 3")
    p1.curve([(t, clip_diode(2.2 * math.sin(2 * math.pi * t), 1.80, 1.80, 0.15)) for t in ts], DANGER, 2.6)
    p1.curve([(t, clip_diode(2.2 * math.sin(2 * math.pi * t), 0.68, 0.68, 0.08)) for t in ts], TEAL, 2.8)
    p1.curve([(t, clip_diode(2.2 * math.sin(2 * math.pi * t), 0.30, 0.30, 0.05)) for t in ts], ORANGE, 2.5, "5 3")

    _halo_text(f, p1.fx(0.25), p1.fy(1.92), "Red LED (±1.8 V loud!)", DANGER, 8.3, "middle", True)
    _halo_text(f, p1.fx(0.25), p1.fy(0.88), "Silicon (±0.68 V)", TEAL, 8.3, "middle", True)
    _halo_text(f, p1.fx(0.75), p1.fy(-0.55), "Germanium (±0.30 V)", ORANGE, 8.2, "middle", True)

    # Right panel: Symmetric (1 vs 1) vs Asymmetric (2 vs 1 -> SD-1!) harmonic bars
    n = 128
    sym_w = [clip_diode(2.0 * math.sin(2 * math.pi * k / n), 0.68, 0.68) for k in range(n)]
    asy_w = [clip_diode(2.0 * math.sin(2 * math.pi * k / n), 1.36, 0.68) for k in range(n)]

    def h_pcts(w):
        mean = sum(w) / n
        ac = [x - mean for x in w]
        m = []
        for h in range(1, 7):
            re = sum(ac[k] * math.cos(2 * math.pi * h * k / n) for k in range(n))
            im = -sum(ac[k] * math.sin(2 * math.pi * h * k / n) for k in range(n))
            m.append(math.hypot(re, im))
        return [x / m[0] * 100.0 for x in m[1:]]  # H2..H6

    s_p, a_p = h_pcts(sym_w), h_pcts(asy_w)

    p2 = _Panel(
        f, (452, 108, 774, 266), (1.4, 6.6), (0.0, 32.0),
        [2, 3, 4, 5, 6], [0, 10, 20, 30],
        "2. Symmetric (1v1) vs. Asymmetric (2v1, BOSS SD-1)",
        "Adding ONE extra diode unlocks huge warm even H2!",
        "Harmonic Order (H2–H6, % of fundamental)",
    )
    p2.draw_grid()

    for idx, h in enumerate(range(2, 7)):
        xs = p2.fx(h - 0.16)
        xa = p2.fx(h + 0.16)
        ys, ya = p2.fy(min(31.0, s_p[idx])), p2.fy(min(31.0, a_p[idx]))
        f.rect(f"{xs - 7:.1f}", f"{ys:.1f}", "13", f"{p2.fy(0.0) - ys:.1f}", TEAL, radius=2)
        f.rect(f"{xa - 7:.1f}", f"{ya:.1f}", "13", f"{p2.fy(0.0) - ya:.1f}", ORANGE, radius=2)

    _halo_text(f, p2.fx(2.16), p2.fy(a_p[0] + 2.5), f"Asym H2 = {a_p[0]:.0f}%!", ORANGE, 8.4, "start", True)
    _halo_text(f, p2.fx(2.0), p2.fy(3.2), "Sym=0%", TEAL, 7.9, "end", True)
    f.rect(624, 114, 144, 34, "white", GRID, 5)
    f.rect(631, 121, 10, 8, TEAL, radius=1)
    f.text(646, 128.5, "Symmetric (1 vs 1)", TEAL, 8.3, "start", bold=True)
    f.rect(631, 134, 10, 8, ORANGE, radius=1)
    f.text(646, 141.5, "Asymmetric (2 vs 1)", ORANGE, 8.3, "start", bold=True)

    f.rect(452, 316, 322, 46, TINT_TEAL, "#9ecfd4", 7)
    f.text(613, 334, "Tube Screamer Mid-Hump Secret:", TEAL, 9.3, "middle", bold=True)
    f.text(613, 350, "4.7 kΩ + 47 nF clips > 720 Hz ONLY → clean bass + cutting solo mids!", INK, 8.4, "middle", bold=True)

    f.save("guitar-pedals-diodes", "")


# ==============================================================================
# 3. AUDIO GROUNDING, BALANCED XLR & HUM HUNTING (Diagram + Plot)
# ==============================================================================
def _draw_grounding_balanced_diagram():
    f = Figure(
        "Killing 60 Hz Audio Buzz: Balanced XLR Cancellation & Star Grounding",
        "Architecture diagram comparing unbalanced RCA/TS cables that pass hum straight into the amp against balanced XLR differential cancellation, alongside bad daisy-chain grounding versus clean star grounding.",
        412,
    )
    f.text(
        26, 56,
        "Balanced XLR subtracts identical hum right out of existence (CMRR > 60 dB!), and Star Grounding stops amp current polluting preamps!",
        MUTED, 11.9, "start",
    )

    # Top: Unbalanced vs Balanced XLR
    f.rect(26, 72, 748, 138, TINT_TEAL, "#9ecfd4", 9)
    f.text(40, 91, "1. Why Balanced XLR / TRS Kills Cable Hum (Differential Receiver Computes: V_hot − V_cold!)", TEAL, 10.6, "start", bold=True)
    stage_box(f, 40, 104, 126, 92, "Balanced Out", "Pin 2: +Signal\nPin 3: −Signal\nPin 1: Shield", TINT_SLATE, INDIGO, INDIGO)

    # Twisted pair lines picking up identical +Hum!
    wire(f, [(166, 126), (484, 126)], ORANGE, 2.2)
    wire(f, [(166, 166), (484, 166)], TEAL, 2.2)
    wire(f, [(166, 188), (484, 188)], SLATE, 1.5, "4 3")
    f.text(325, 117, "Pin 2 (Hot):   +Audio  +  HUM", ORANGE, 9.2, "middle", bold=True)
    f.text(325, 157, "Pin 3 (Cold):  −Audio  +  HUM", TEAL, 9.2, "middle", bold=True)
    f.text(325, 182, "Pin 1 (Shield drains RF to chassis)", MUTED, 8.2, "middle")

    stage_box(f, 486, 104, 152, 92, "Diff Receiver", "(+Audio + HUM)\n− (−Audio + HUM)\n= 2× Audio + 0 HUM!", TINT_TEAL, TEAL, TEAL)
    f.arrow(638, 150, 666, 150, TEAL, 2.2)
    stage_box(f, 668, 118, 92, 64, "Clean Out", "HUM GONE!\n(> 60 dB)", TINT_TEAL, TEAL, TEAL)

    # Bottom: Bad Daisy-Chain Ground Loop vs Clean Star Ground
    f.rect(26, 220, 366, 128, TINT_DANGER, "#f0c6c2", 9)
    f.text(209, 240, "2. BAD: Daisy-Chain Ground (HUM TRAP!)", DANGER, 11.2, "middle", bold=True)
    stage_box(f, 42, 254, 96, 42, "Preamp", "1 mV signal", TINT_SLATE, INK, INK)
    stage_box(f, 162, 254, 102, 42, "Power Amp", "3 A spikes!", TINT_WARN, ORANGE, ORANGE)
    stage_box(f, 286, 254, 90, 42, "PSU Cap", "0 V Ref", TINT_SLATE, INDIGO, INDIGO)
    wire(f, [(90, 296), (90, 318), (331, 318), (331, 296)], DANGER, 2.6)
    wire(f, [(213, 296), (213, 318)], DANGER, 2.6)
    f.text(209, 336, "3 A PSU current rides on preamp wire → V = I·R = BUZZ!", DANGER, 8.7, "middle", bold=True)

    f.rect(408, 220, 366, 128, TINT_TEAL, "#9ecfd4", 9)
    f.text(591, 240, "3. GOOD: Star Ground (Whisper-Quiet!)", TEAL, 11.2, "middle", bold=True)
    stage_box(f, 424, 252, 96, 40, "Preamp", "Own wire", TINT_TEAL, TEAL, TEAL)
    stage_box(f, 542, 252, 100, 40, "Power Amp", "Own wire", TINT_WARN, ORANGE, ORANGE)
    stage_box(f, 664, 252, 94, 40, "Speaker −", "Own wire", TINT_SLATE, INDIGO, INDIGO)
    # All 3 meet at ONE central star point!
    jdot(f, 591, 322, TEAL, 5.5)
    wire(f, [(472, 292), (591, 322)], TEAL, 2.0)
    wire(f, [(592, 292), (591, 322)], ORANGE, 2.0)
    wire(f, [(711, 292), (591, 322)], INDIGO, 2.0)
    f.text(591, 339, "ONE Central Star Point at Main PSU Cap (−) — ZERO shared buzz!", TEAL, 8.7, "middle", bold=True)

    banner(f, 360, "Quick Hum Fix Between PC & Powered Monitors:  Use Balanced TRS/XLR Cables OR a 1:1 Audio Isolation Transformer (Breaks Ground Loop)!",
           "SAFETY: NEVER snap off the 3rd safety-earth prong on a wall power plug to cure hum — that pin saves lives!")
    f.diagram("audio-grounding-balanced")


def _draw_cmrr_cable_loss_plot():
    f = Figure(
        "Guitar Cable Capacitance Treble Loss & Balanced XLR Hum Rejection (CMRR)",
        "Treble roll-off across 3 ft, 20 ft, and 50 ft unbuffered guitar cables on the left, and common-mode hum rejection versus resistor matching tolerance on the right.",
        392,
    )
    f.text(
        26, 56,
        "A 20 ft guitar cable adds ~600 pF — cutting highs by 4 kHz without a buffer; 0.1% resistors give balanced XLR > 60 dB hum rejection!",
        MUTED, 11.9, "start",
    )

    lfs = [2.0 + 2.3 * i / 120.0 for i in range(121)]  # 100 Hz .. 20 kHz
    # Pickup model: Rs = 10 kOhm, L_pick = 3.0 H in series with cable C_cab || 1 MOhm input!
    def pickup_db(freq, c_pf):
        w = 2 * math.pi * freq
        z_s = complex(10e3, w * 3.0)
        y_l = (1.0 / 1e6) + complex(0.0, w * (c_pf * 1e-12))
        z_l = 1.0 / y_l
        mag = abs(z_l / (z_s + z_l))
        return max(-24.0, 20.0 * math.log10(max(1e-4, mag)))

    p1 = _Panel(
        f, (58, 108, 392, 316), (2.0, 4.3), (-18.0, 12.0),
        [2.0, 2.7, 3.3, 4.0, 4.3], [-18, -12, -6, 0, 6, 12],
        "1. Passive Guitar Pickup + Cable Capacitance",
        "2=100 Hz · 3.3=2 kHz · 4=10 kHz (R_s=10k, L=3 H!)",
        "log10(Frequency in Hz)  ·  Relative Pickup Level (dB)",
    )
    p1.draw_grid()

    p1.curve([(lf, pickup_db(10 ** lf, 1500.0)) for lf in lfs], ORANGE, 2.6, "6 3")  # 50 ft cable
    p1.curve([(lf, pickup_db(10 ** lf, 600.0)) for lf in lfs], INDIGO, 2.5)          # 20 ft cable
    p1.curve([(lf, pickup_db(10 ** lf, 120.0)) for lf in lfs], TEAL, 2.9)            # 3 ft / buffered!

    _halo_text(f, p1.fx(3.92), p1.fy(9.2), "3 ft / Buffered (sparkly!)", TEAL, 8.2, "middle", True)
    _halo_text(f, p1.fx(3.60), p1.fy(5.2), "20 ft (600 pF)", INDIGO, 8.2, "start", True)
    _halo_text(f, p1.fx(3.38), p1.fy(-11.5), "50 ft (muddy!)", ORANGE, 8.3, "end", True)

    # Right panel: Balanced Diff Amp CMRR vs Resistor Tolerance (5%, 1%, 0.1%, Matched IC)
    f.text(448, 84, "2. Balanced XLR Hum Rejection (CMRR)", INK, 13.0, "start", bold=True)
    f.text(448, 99, "Tighter resistor matching erases 60 Hz hum 1,000× better!", MUTED, 10.6, "start")

    items = [
        ("Unbalanced RCA / TS", 0.0, DANGER, "0 dB (passes 100% hum!)"),
        ("Balanced (5% resistors)", 26.0, ORANGE, "26 dB (20× quieter)"),
        ("Balanced (1% resistors)", 40.0, INDIGO, "40 dB (100× quieter)"),
        ("Balanced (0.1% / INA134)", 66.0, TEAL, "66+ dB (> 2,000× quieter!)"),
    ]
    bx0, bmax = 456.0, 290.0
    for idx, (lbl, db, col, note) in enumerate(items):
        y = 122 + idx * 45
        f.text(bx0, y, lbl, col, 9.6, "start", bold=True)
        bw = max(8.0, bmax * (db / 72.0))
        f.rect(f"{bx0:.1f}", f"{y + 6:.1f}", f"{bw:.1f}", "18", col, radius=3)
        _halo_text(f, bx0 + min(bw + 7, 148), y + 19, note, INK, 8.5, "start", True)

    f.rect(452, 316, 322, 46, TINT_WARN, "#e7bfa9", 7)
    f.text(613, 334, "Why Pro Audio Uses 0.1% Matched Receiver ICs (INA134):", ORANGE, 9.2, "middle", bold=True)
    f.text(613, 350, "A 1% mismatch limits CMRR to ~40 dB; laser-trimmed ICs hit > 80 dB!", INK, 8.4, "middle", bold=True)

    f.save("audio-cmrr-cable-loss", "")


# ==============================================================================
# 4. DECIBELS (dB), dBu/dBV & GAIN STAGING (Diagram + Plot)
# ==============================================================================
def _draw_decibels_gain_staging_diagram():
    f = Figure(
        "Audio Levels & Gain Staging: From −50 dBu Mic Whisper to +20 dBu Power Amp",
        "Visual level ruler showing microphone, guitar, consumer line (-10 dBV), and pro line (+4 dBu) voltages alongside good versus bad gain staging between noise floor and clipping ceiling.",
        412,
    )
    f.text(
        26, 56,
        "Good gain staging keeps your signal high above the hiss floor AND safely below the clipping ceiling at EVERY stage!",
        MUTED, 12.1, "start",
    )

    # Top: Standard Audio Voltage Ladder (Mic -> Guitar -> Consumer -> Pro -> Speaker!)
    f.rect(26, 72, 748, 108, TINT_SLATE, GRID, 9)
    f.text(40, 91, "1. The Five Standard Audio Signal Levels (Know Your Volts & dBu!)", INK, 10.6, "start", bold=True)
    lvls = [
        (38, "Dynamic Mic", "−50 dBu", "2.5 mVrms", TINT_SLATE, MUTED),
        (184, "Guitar Pickup", "−20 dBu", "78 mVrms", TINT_WARN, ORANGE),
        (330, "Consumer Line", "−10 dBV", "0.316 Vrms", TINT_TEAL, TEAL),
        (476, "Pro Studio Line", "+4 dBu", "1.228 Vrms", TINT_TEAL, INDIGO),
        (622, "30 W Speaker", "+26 dBu", "15.5 Vrms!", TINT_DANGER, DANGER),
    ]
    for i, (x, t, db, v, bg, col) in enumerate(lvls):
        stage_box(f, x, 102, 134, 66, t, f"{db}\n({v})", bg, col, col)
        if i < len(lvls) - 1:
            f.arrow(x + 134, 135, lvls[i + 1][0] - 2, 135, INK, 1.8)

    # Bottom: Good vs Bad Gain Staging Comparison
    f.rect(26, 192, 366, 156, TINT_DANGER, "#f0c6c2", 9)
    f.text(209, 212, "2. BAD Gain Staging (Hiss OR Clipping!)", DANGER, 11.4, "middle", bold=True)
    stage_box(f, 40, 224, 156, 54, "Mistake A: Too Quiet!", "Stage 1 low → Stage 2 +30 dB\nAmplifies hiss +30 dB!", TINT_WARN, ORANGE, ORANGE)
    stage_box(f, 214, 224, 164, 54, "Mistake B: Too Hot!", "Stage 1 clips (+20 dBu)\nTurning Stage 2 down can't fix it!", TINT_DANGER, DANGER, DANGER)
    f.text(209, 304, "Once Stage 1 clips flat, turning down the master knob", DANGER, 8.9, "middle", bold=True)
    f.text(209, 320, "only gives you QUIETER distortion!", DANGER, 8.9, "middle", bold=True)
    f.text(209, 338, "Rule: Fix the FIRST stage in the chain first!", INK, 8.6, "middle")

    f.rect(408, 192, 366, 156, TINT_TEAL, "#9ecfd4", 9)
    f.text(591, 212, "3. GOOD Gain Staging (Sweet Spot!)", TEAL, 11.4, "middle", bold=True)
    stage_box(f, 424, 226, 334, 54, "Target: −18 dBFS Average · −6 dBFS Peaks", "18 dB clean headroom above peaks · 70+ dB above hiss!", TINT_TEAL, TEAL, TEAL)
    f.text(591, 304, "Quick dB Mental Math Cheat Sheet:", INK, 9.4, "middle", bold=True)
    f.text(591, 321, "+3 dB = 2× Power   ·   +6 dB = 2× Voltage", TEAL, 9.2, "middle", bold=True)
    f.text(591, 338, "+10 dB = 10× Power (~2× Perceived Loudness!)   ·   +20 dB = 10× V", INDIGO, 8.7, "middle", bold=True)

    banner(f, 360, "Why 0 dBu = 0.775 Vrms (Historic Oddity!):  It Is the Exact Voltage That Delivers 1 mW Into a Vintage 600 Ω Telephone Line!",
           "0 dBV = 1.000 Vrms (consumer audio) · 0 dBFS = Digital Full Scale (NEVER exceed 0.0 dBFS in a DAC/ADC!)")
    f.diagram("decibels-gain-staging")


def _draw_decibels_snr_plot():
    f = Figure(
        "Decibel Multipliers (Voltage vs. Power) & Gain-Staging SNR Penalty",
        "Voltage and power ratios versus decibels on the left, and signal-to-noise ratio across optimal versus starved gain staging on the right.",
        392,
    )
    f.text(
        26, 56,
        "Remember: Voltage uses 20·log10 (every +6 dB doubles V), while Power uses 10·log10 (every +3 dB doubles Watts)!",
        MUTED, 12.1, "start",
    )

    # Left panel: dB vs Multiplier (0 .. 20 dB -> 1x..10x Voltage, 1x..100x Power on log Y!)
    p1 = _Panel(
        f, (58, 108, 392, 316), (0.0, 20.0), (0.0, 2.0),
        [0, 3, 6, 10, 15, 20], [0, 1, 2],
        "1. Decibel Cheat Chart (Log Scale: 0=1×, 1=10×, 2=100×)",
        "Power grows TWICE as fast in dB because P = V² / R!",
        "Decibels (dB)  ·  log10(Multiplier: 1=10×, 2=100×)",
    )
    p1.draw_grid()

    dbs = [20.0 * i / 80.0 for i in range(81)]
    p1.curve([(d, d / 10.0) for d in dbs], ORANGE, 2.9)       # Power ratio 10^(dB/10)
    p1.curve([(d, d / 20.0) for d in dbs], TEAL, 2.9, "6 3")  # Voltage ratio 10^(dB/20)

    for d, y, lbl, col in (
        (3.0, 0.3, "+3 dB = 2× W", ORANGE),
        (10.0, 1.0, "+10 dB = 10× W", ORANGE),
        (6.0, 0.3, "+6 dB = 2× V", TEAL),
        (20.0, 1.0, "+20 dB = 10× V", TEAL),
    ):
        f.dot(p1.fx(d), p1.fy(y), col)
        _halo_text(f, p1.fx(d) + (8 if d < 15 else -8), p1.fy(y) + (-10 if col == ORANGE else 14), lbl, col, 8.3, "start" if d < 15 else "end", True)

    # Right panel: Gain-Staging Dynamic Range Window (Optimal vs Starved vs Clipped)
    f.text(448, 84, "2. Gain Staging Dynamic-Range Window (dBu)", INK, 12.6, "start", bold=True)
    f.text(448, 99, "Same two stages (+40 dB total) — HUGE noise difference!", MUTED, 10.5, "start")

    # Three vertical meter columns showing Clipping Ceiling (+18 dBu), Signal, and Noise Floor
    cols = [
        (482, "Starved Stage 1", -88, -32, -52, ORANGE, "SNR = 20 dB (HISS!)"),
        (610, "Optimal Staging!", -88, +4, -76, TEAL, "SNR = 80 dB (CLEAN!)"),
        (728, "Clipped Stage 1", -88, +18, -76, DANGER, "CLIPPED FLAT!"),
    ]
    y_top, y_bot = 122.0, 272.0  # +20 dBu at top, -100 dBu at bottom
    fy_db = lambda db: y_bot - (y_bot - y_top) * ((db + 100.0) / 120.0)

    # Clipping ceiling line at +18 dBu
    f.line(446, fy_db(18), 774, fy_db(18), DANGER, 1.6, True)
    f.text(448, fy_db(18) - 4, "+18 dBu Clipping Ceiling", DANGER, 8.2, "start", bold=True)

    for cx, title, flr, sig, noise, col, badge in cols:
        f.rect(cx - 28, y_top, 56, y_bot - y_top, "#edf3f7", GRID, 4)
        # Noise bar from bottom up to noise floor
        yn = fy_db(noise)
        f.rect(cx - 26, yn, 52, y_bot - yn, "#d8e3eb", "none", 2)
        # Clean SNR band from noise up to signal
        ys = fy_db(sig)
        f.rect(cx - 26, ys, 52, max(4, yn - ys), col, "none", 2)
        f.text(cx, y_bot + 14, title, col, 8.8, "middle", bold=True)
        f.text(cx, y_bot + 27, badge, INK, 8.0, "middle", bold=True)

    f.rect(452, 316, 322, 46, TINT_TEAL, "#9ecfd4", 7)
    f.text(613, 334, "Friis Noise Rule (in Plain English):", TEAL, 9.4, "middle", bold=True)
    f.text(613, 350, "Give Stage 1 healthy clean gain FIRST so later stages never amplify hiss!", INK, 8.5, "middle", bold=True)

    f.save("decibels-snr-headroom", "")


def draw():
    _draw_opamp_topologies()
    _draw_opamp_baxandall_gbw_plot()
    _draw_pedal_clipping_diagram()
    _draw_pedal_diodes_plot()
    _draw_grounding_balanced_diagram()
    _draw_cmrr_cable_loss_plot()
    _draw_decibels_gain_staging_diagram()
    _draw_decibels_snr_plot()


if __name__ == "__main__":
    draw()
