"""Companion schematic diagram and impedance/SPL/crossover plots for the Speaker Plots & Impedance junior guide."""
import math

from koren_guide import (_Panel, _halo_text)
from plotting import (Figure, GRID, INK, MUTED, ORANGE, TEAL)
from schematic_primitives import (
    DANGER, INDIGO, SLATE, TINT_DANGER, TINT_ORANGE, TINT_SLATE, TINT_TEAL, TINT_WARN,
    banner, cap_h, cap_v, gnd, inductor_h, jdot, pin_dot, resistor_h, resistor_v,
    speaker, stage_box, wire,
)


def _z_sealed(freq, re=6.4, le=0.6e-3, rm=24.0, lm=18e-3, cm=330e-6):
    w = 2.0 * math.pi * freq
    z_vc = complex(re, w * le)
    y_m = (1.0 / rm) + (1.0 / complex(0.0, w * lm)) + complex(0.0, w * cm)
    return z_vc + (1.0 / y_m)


def _z_ported(freq):
    # Classic two-peak bass-reflex equivalent: voice coil + two coupled mechanical/port resonances
    # Peak 1 near ~34 Hz, saddle valley near ~55 Hz, Peak 2 near ~88 Hz
    w = 2.0 * math.pi * freq
    z_vc = complex(6.4, w * 0.6e-3)
    # Peak 1 (lower box/port mode ~34 Hz): Rm1=22, Lm1=28mH, Cm1=780uF
    y1 = (1.0 / 22.0) + (1.0 / complex(0.0, w * 28e-3)) + complex(0.0, w * 780e-6)
    # Peak 2 (upper driver/box mode ~88 Hz): Rm2=26, Lm2=13mH, Cm2=250uF
    y2 = (1.0 / 26.0) + (1.0 / complex(0.0, w * 13e-3)) + complex(0.0, w * 250e-6)
    return z_vc + (1.0 / y1) + (1.0 / y2)


def _z_with_zobel(z_drv, freq, rz=6.4, cz=14.65e-6):
    w = 2.0 * math.pi * freq
    z_zob = complex(rz, -1.0 / (w * cz))
    return 1.0 / ((1.0 / z_drv) + (1.0 / z_zob))


def _draw_speaker_equivalent_diagram():
    f = Figure(
        "Inside an '8 Ω' Speaker: SPICE Equivalent Circuit, Zobel & 2-Way Crossover",
        "Schematic diagram showing the 5-part Thiele-Small electrical equivalent circuit of a real moving-coil woofer, a Zobel impedance-flattening network, a 2-way passive crossover, and series-parallel cabinet wiring.",
        412,
    )
    f.text(
        26, 56,
        "A loudspeaker is a motor with coil resistance (Re), coil inductance (Le), and a resonant mass-spring cone (RLC tank)!",
        MUTED, 12.1, "start",
    )

    # Top-left: 5-Part SPICE Woofer Model + Zobel Network
    f.rect(26, 72, 476, 178, TINT_TEAL, "#9ecfd4", 10)
    f.text(264, 93, "1. Real 8 Ω Woofer SPICE Model + Zobel Flattening Network", TEAL, 11.4, "middle", bold=True)
    f.text(264, 108, "Drive with I1 = 1 A AC → V(spk) reads |Z(f)| directly in Ohms!", MUTED, 8.8, "middle")

    pin_dot(f, 44, 156, ORANGE)
    f.text(44, 142, "Amp +", ORANGE, 8.6, "middle", bold=True)
    wire(f, [(44, 156), (92, 156)], INK, 2.0)
    jdot(f, 92, 156, INDIGO)

    # Zobel shunt branch on left (Rz + Cz to GND)
    resistor_v(f, 92, 156, 192, "R_z", "6.4 Ω", INDIGO, "left")
    cap_v(f, 92, 192, 228, "C_z", "14.7 µF", INDIGO, "left")
    gnd(f, 92, 228)

    # Series Re + Le
    resistor_h(f, 92, 186, 156, "R_e (6.4 Ω)", "DC wire R", INK, -10)
    inductor_h(f, 186, 286, 156, "L_e (0.6 mH)", "Treble rise!", ORANGE)

    # Parallel Mechanical Resonance Tank (R_es || L_es || C_es)
    f.rect(294, 122, 194, 114, "white", SLATE, 7)
    f.text(391, 137, "Cone Resonance Tank (f_s = 65 Hz)", SLATE, 8.7, "middle", bold=True)
    wire(f, [(286, 156), (456, 156)], INK, 1.9)
    jdot(f, 324, 156)
    jdot(f, 390, 156)
    jdot(f, 456, 156)
    resistor_v(f, 324, 156, 214, "R_es", "24 Ω", MUTED, "right")
    # L_es vertical mini box/coil representation
    wire(f, [(390, 156), (390, 170)], INK, 1.8)
    f.rect(376, 170, 28, 28, TINT_WARN, ORANGE, 4)
    f.text(390, 187, "L_es", ORANGE, 8.2, "middle", bold=True)
    f.text(390, 207, "18mH", MUTED, 7.6, "middle")
    wire(f, [(390, 198), (390, 214)], INK, 1.8)
    cap_v(f, 456, 156, 214, "C_es", "330µ", TEAL, "left")
    wire(f, [(324, 214), (456, 214)], INK, 1.9)
    jdot(f, 390, 214)
    gnd(f, 390, 214)

    # Top-right: 2-Way Passive Crossover (2.5 kHz)
    f.rect(518, 72, 256, 178, TINT_WARN, "#e7bfa9", 10)
    f.text(646, 93, "2. 2-Way Crossover (2.5 kHz)", ORANGE, 11.4, "middle", bold=True)
    f.text(646, 108, "Splits bass to Woofer & highs to Tweeter!", MUTED, 8.7, "middle")

    pin_dot(f, 534, 174, INK)
    wire(f, [(534, 174), (556, 174)], INK, 2.0)
    jdot(f, 556, 174)
    # Top branch: Tweeter HPF (Cap blocks deadly bass!)
    wire(f, [(556, 174), (556, 142)], TEAL, 2.0)
    cap_h(f, 556, 668, 142, "C_hp (8 µF)", "Blocks bass!", TEAL, -11)
    speaker(f, 672, 142, "Tweeter")
    wire(f, [(668, 142), (672, 142)], TEAL, 1.9)
    # Bottom branch: Woofer LPF (Inductor blocks treble!)
    wire(f, [(556, 174), (556, 210)], ORANGE, 2.0)
    inductor_h(f, 556, 668, 210, "L_lp (0.5 mH)", "Blocks highs!", ORANGE)
    speaker(f, 672, 210, "Woofer")
    wire(f, [(668, 210), (672, 210)], ORANGE, 1.9)

    # Bottom row: Series vs Parallel vs 4x12 Cabinet Wiring Cheat Sheet!
    f.rect(26, 260, 748, 88, TINT_SLATE, GRID, 10)
    f.text(40, 279, "3. Multi-Speaker Cabinet Wiring Rules (Watch Transistor Minimum-Ω Limits & Tube OPT Taps!)", INK, 10.6, "start", bold=True)
    stage_box(f, 40, 288, 224, 50, "Parallel: 8 Ω || 8 Ω = 4 Ω", "2× current on transistor amp!", TINT_DANGER, DANGER, DANGER)
    stage_box(f, 288, 288, 224, 50, "Series: 8 Ω + 8 Ω = 16 Ω", "½ power on SS · Use 16 Ω tube tap!", TINT_TEAL, TEAL, TEAL)
    stage_box(f, 536, 288, 224, 50, "4×12\" Series-Parallel = 8 Ω", "Two 16 Ω pairs in parallel → 8 Ω!", TINT_SLATE, INDIGO, INDIGO)

    banner(f, 360, "Exact Zobel Formula:   R_z = R_e   &   C_z = L_e / R_e²    (Example: 0.6 mH ÷ 6.4² = 14.65 µF flattens Z past 20 kHz!)",
           "Always flatten a woofer's rising L_e with a Zobel before wiring a passive 2-way crossover — otherwise f_x shifts wildly!")
    f.diagram("speaker-equivalent-circuit")


def _draw_impedance_phase_plot():
    f = Figure(
        "Reading a Speaker Impedance Plot: |Z(f)| Magnitude & Phase Angle ∠Z(f)",
        "Log-frequency speaker impedance magnitude comparing sealed box, ported bass-reflex double-hump, and Zobel-flattened woofer on the left, alongside electrical phase angle on the right.",
        392,
    )
    f.text(
        26, 56,
        "An '8 Ω' speaker swings from 6.4 Ω up past 30–75 Ω! Learn to spot Re, fs, the ported double-hump, Le treble rise & phase swings!",
        MUTED, 12.0, "start",
    )

    lfs = [1.3 + 3.0 * i / 180.0 for i in range(181)]  # 20 Hz .. 20 kHz

    # Left panel: |Z(f)| (0 .. 60 Ohms)
    p1 = _Panel(
        f, (58, 108, 392, 316), (1.3, 4.3), (0.0, 62.0),
        [1.3, 2.0, 3.0, 4.0, 4.3], [0, 10, 20, 30, 40, 50, 60],
        "1. Impedance Magnitude |Z(f)| (20 Hz – 20 kHz)",
        "1.3=20 Hz · 2=100 Hz · 3=1 kHz · 4=10 kHz · 4.3=20 kHz",
        "log10(Frequency in Hz)  ·  Impedance |Z| (Ω)",
    )
    p1.shade_x(1.3, 2.15, TINT_WARN, "Bass Resonance", 0.91, ORANGE, 8.4)
    p1.draw_grid()

    # 8 Ohm nominal dashed line
    f.line(p1.x0, p1.fy(8.0), p1.x1, p1.fy(8.0), SLATE, 1.2, True)

    sealed_z = [(lf, min(61.5, abs(_z_sealed(10 ** lf)))) for lf in lfs]
    ported_z = [(lf, min(61.5, abs(_z_ported(10 ** lf)))) for lf in lfs]
    zobel_z = [(lf, min(61.5, abs(_z_with_zobel(_z_sealed(10 ** lf), 10 ** lf)))) for lf in lfs]

    p1.curve(ported_z, INDIGO, 2.3, "5 3")
    p1.curve(sealed_z, ORANGE, 2.8)
    p1.curve(zobel_z, TEAL, 2.6)

    # Mark key landmarks
    f.dot(p1.fx(math.log10(65.3)), p1.fy(abs(_z_sealed(65.3))), ORANGE)
    f.dot(p1.fx(math.log10(55.0)), p1.fy(abs(_z_ported(55.0))), INDIGO)
    f.dot(p1.fx(math.log10(15000.0)), p1.fy(abs(_z_with_zobel(_z_sealed(15000.0), 15000.0))), TEAL)

    _halo_text(f, p1.fx(1.86), p1.fy(34.5), "Sealed f_s (65 Hz)", ORANGE, 8.4, "start", True)
    _halo_text(f, p1.fx(2.15), p1.fy(26.0), "Ported 2-Hump", INDIGO, 8.3, "start", True)
    _halo_text(f, p1.fx(1.74), p1.fy(9.5), "f_B saddle", INDIGO, 8.0, "middle", True)
    _halo_text(f, p1.fx(4.08), p1.fy(52.0), "L_e rise!", ORANGE, 8.5, "end", True)
    _halo_text(f, p1.fx(4.24), p1.fy(12.2), "Zobel Flat (6.4 Ω!)", TEAL, 8.4, "end", True)

    # Right panel: Electrical Phase Angle ∠Z(f) (-60 to +85 deg)
    p2 = _Panel(
        f, (452, 108, 774, 266), (1.3, 4.3), (-60.0, 85.0),
        [1.3, 2.0, 3.0, 4.0, 4.3], [-60, -30, 0, 30, 60],
        "2. Impedance Phase ∠Z(f) (Degrees)",
        "+ = Inductive (lags) · 0° = Pure Resistive · − = Capacitive",
        "log10(Frequency in Hz)  ·  Phase Angle (degrees)",
    )
    p2.draw_grid()
    f.line(p2.x0, p2.fy(0.0), p2.x1, p2.fy(0.0), SLATE, 1.3)

    sealed_ph = [(lf, math.degrees(math.atan2(_z_sealed(10 ** lf).imag, _z_sealed(10 ** lf).real))) for lf in lfs]
    zobel_ph = [(lf, math.degrees(math.atan2(_z_with_zobel(_z_sealed(10 ** lf), 10 ** lf).imag, _z_with_zobel(_z_sealed(10 ** lf), 10 ** lf).real))) for lf in lfs]

    p2.curve(sealed_ph, ORANGE, 2.8)
    p2.curve(zobel_ph, TEAL, 2.6, "6 3")

    _halo_text(f, p2.fx(1.66), p2.fy(52.0), "+48°", ORANGE, 8.3, "middle", True)
    _halo_text(f, p2.fx(2.00), p2.fy(-47.0), "−48° (EPDR load!)", ORANGE, 8.3, "start", True)
    _halo_text(f, p2.fx(4.22), p2.fy(67.0), "No Zobel (+79°!)", ORANGE, 8.4, "end", True)
    _halo_text(f, p2.fx(4.22), p2.fy(10.0), "With Zobel (~0°!)", TEAL, 8.5, "end", True)

    f.rect(452, 316, 322, 46, TINT_WARN, "#e7bfa9", 7)
    f.text(613, 334, "What Is EPDR (Equivalent Peak Dissipation Resistance)?", ORANGE, 9.2, "middle", bold=True)
    f.text(613, 350, "High phase (±45°) + low |Z| makes an 8 Ω speaker heat amps like 3–4 Ω!", INK, 8.5, "middle", bold=True)

    f.save("speaker-impedance-phase", "")


def _draw_spl_crossover_plot():
    f = Figure(
        "Speaker Frequency Response (SPL): Sealed vs. Ported, Guitar Cab & 2-Way Crossover",
        "Acoustic SPL frequency response comparing sealed 12 dB/oct, ported 24 dB/oct, and 12-inch guitar cabinet roll-off on the left, and a 2.5 kHz 2-way passive crossover sum on the right.",
        392,
    )
    f.text(
        26, 56,
        "Read SPL curves like a pro: spot −3 dB bass cutoffs, 12 vs. 24 dB/oct slopes, guitar cab 5 kHz roll-off & 2-way crossover splices!",
        MUTED, 12.0, "start",
    )

    lfs = [1.3 + 3.0 * i / 150.0 for i in range(151)]

    # Left panel: Normalized Acoustic SPL Response (-24 to +4 dB)
    p1 = _Panel(
        f, (58, 108, 392, 316), (1.3, 4.3), (-24.0, 6.0),
        [1.3, 2.0, 3.0, 4.0, 4.3], [-24, -18, -12, -6, 0, 6],
        "1. Acoustic Frequency Response (SPL, dB)",
        "Sealed (−12 dB/oct) vs. Ported (−24 dB/oct) vs. Guitar 12\"",
        "log10(Frequency in Hz)  ·  Relative Output (dB)",
    )
    p1.shade_x(1.3, 2.0, TINT_SLATE, "Sub-Bass", 0.91, MUTED, 8.4)
    p1.draw_grid()
    f.line(p1.x0, p1.fy(-3.0), p1.x1, p1.fy(-3.0), SLATE, 1.2, True)

    def db_sealed(freq, fc=65.0, q=0.707):
        x = freq / fc
        mag = (x * x) / math.hypot(1.0 - x * x, x / q)
        return max(-24.0, 20.0 * math.log10(max(1e-4, mag)))

    def db_ported(freq, fb=45.0):
        # 4th-order Butterworth B4 high-pass (-24 dB/oct below fb!)
        x = freq / fb
        mag = (x ** 4) / math.sqrt(1.0 + x ** 8)
        return max(-24.0, 20.0 * math.log10(max(1e-4, mag)))

    def db_guitar_cab(freq):
        # 12" guitar speaker: rolls off bass below 85 Hz, presence peak at 2.5 kHz, steep drop past 5 kHz!
        hp = db_sealed(freq, 85.0, 0.85)
        peak = 3.5 * math.exp(-((math.log10(freq) - math.log10(2600.0)) / 0.22) ** 2)
        lp = -20.0 * math.log10(1.0 + (freq / 4800.0) ** 3)
        return max(-24.0, hp + peak + lp)

    p1.curve([(lf, db_guitar_cab(10 ** lf)) for lf in lfs], ORANGE, 2.6, "6 3")
    p1.curve([(lf, db_sealed(10 ** lf)) for lf in lfs], INDIGO, 2.5)
    p1.curve([(lf, db_ported(10 ** lf)) for lf in lfs], TEAL, 2.9)

    _halo_text(f, p1.fx(1.56), p1.fy(-7.2), "Ported (−24 dB/oct)", TEAL, 8.3, "start", True)
    _halo_text(f, p1.fx(1.68), p1.fy(-14.5), "Sealed (−12 dB/oct)", INDIGO, 8.3, "start", True)
    _halo_text(f, p1.fx(4.02), p1.fy(-15.5), "12\" Guitar Cab", ORANGE, 8.5, "end", True)
    _halo_text(f, p1.fx(4.02), p1.fy(-18.2), "(melts > 5 kHz fizz!)", ORANGE, 7.9, "end", False)
    _halo_text(f, p1.fx(3.1), p1.fy(-4.6), "−3 dB line", MUTED, 7.8, "middle", True)

    # Right panel: 2-Way 2.5 kHz Crossover (Woofer LPF + Tweeter HPF = Flat Sum!)
    p2 = _Panel(
        f, (452, 108, 774, 266), (2.0, 4.3), (-24.0, 4.0),
        [2.0, 2.7, 3.4, 4.0, 4.3], [-24, -18, -12, -6, 0],
        "2. 2-Way Passive Crossover @ 2.5 kHz (2nd-Order)",
        "2=100 Hz · 2.7=500 Hz · 3.4=2.5 kHz · 4=10 kHz",
        "log10(Frequency in Hz)  ·  Driver Response (dB)",
    )
    p2.draw_grid()

    lfs2 = [2.0 + 2.3 * i / 120.0 for i in range(121)]
    fx = 2500.0

    def lr2_lp(freq):
        # Linkwitz-Riley 2nd-order low-pass (-6 dB at fx!)
        x = freq / fx
        return 1.0 / complex(1.0 - x * x, 2.0 * x)

    def lr2_hp(freq):
        x = freq / fx
        return complex(-x * x, 0.0) / complex(1.0 - x * x, 2.0 * x)

    lp_pts = [(lf, max(-24.0, 20.0 * math.log10(abs(lr2_lp(10 ** lf))))) for lf in lfs2]
    hp_pts = [(lf, max(-24.0, 20.0 * math.log10(abs(lr2_hp(10 ** lf))))) for lf in lfs2]
    # Invert tweeter polarity so LR2 sums razor-flat to 0.0 dB!
    sum_pts = [(lf, 20.0 * math.log10(abs(lr2_lp(10 ** lf) - lr2_hp(10 ** lf)))) for lf in lfs2]

    p2.curve(lp_pts, ORANGE, 2.5)
    p2.curve(hp_pts, TEAL, 2.5)
    p2.curve(sum_pts, INDIGO, 2.8, "6 3")
    f.dot(p2.fx(math.log10(fx)), p2.fy(-6.0), INDIGO)

    _halo_text(f, p2.fx(2.38), p2.fy(-3.0), "Woofer LPF", ORANGE, 8.4, "middle", True)
    _halo_text(f, p2.fx(3.98), p2.fy(-3.0), "Tweeter HPF", TEAL, 8.4, "middle", True)
    _halo_text(f, p2.fx(3.40), p2.fy(1.6), "Flat 0 dB Sum!", INDIGO, 8.6, "middle", True)
    _halo_text(f, p2.fx(3.40), p2.fy(-9.5), "2.5 kHz (−6 dB)", INDIGO, 8.0, "middle", True)

    f.rect(452, 316, 322, 46, TINT_TEAL, "#9ecfd4", 7)
    f.text(613, 334, "Sensitivity Rule:  +3 dB Speaker Sensitivity = 2× Amp Power!", TEAL, 9.2, "middle", bold=True)
    f.text(613, 350, "96 dB/W/m speaker on 10 W plays as loud as 87 dB/W/m on 80 W!", INK, 8.5, "middle", bold=True)

    f.save("speaker-spl-crossover", "")


def draw():
    _draw_speaker_equivalent_diagram()
    _draw_impedance_phase_plot()
    _draw_spl_crossover_plot()


if __name__ == "__main__":
    draw()
