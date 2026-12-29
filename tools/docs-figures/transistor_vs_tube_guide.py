"""Companion architecture diagram and physics comparison plot for Transistor vs. Tube Audio."""
import math

from koren_guide import (_Panel, _halo_text)
from plotting import (Figure, GRID, INK, MUTED, ORANGE, TEAL)
from schematic_primitives import (
    DANGER, INDIGO, SLATE, TINT_DANGER, TINT_ORANGE, TINT_SLATE, TINT_TEAL, TINT_WARN,
    banner, stage_box,
)


def _spk_z(freq):
    """Real 8-ohm speaker model: Re=6.4 ohm + Lvc=0.6 mH + 65 Hz mechanical resonance."""
    w = 2.0 * math.pi * freq
    z_vc = complex(6.4, w * 0.6e-3)
    y_m = (1.0 / 24.0) + (1.0 / complex(0.0, w * 18e-3)) + complex(0.0, w * 333e-6)
    return z_vc + 1.0 / y_m


def _resp_db(freq, z_out):
    zs = _spk_z(freq)
    return 20.0 * math.log10(abs(zs / (zs + z_out)))


def _draw_architecture_comparison():
    f = Figure(
        "Transistor vs. tube vs. hybrid: signal path & power",
        "Three-row block diagram comparing a high-voltage iron-transformer tube amplifier, a transformerless solid-state amplifier, and a hybrid tube-preamp plus solid-state power amplifier.",
        412,
    )
    f.text(
        26, 56,
        "Tubes need high-voltage B+ and heavy OPT iron; transistors drive 4–8 Ω speakers directly from low-voltage rails.",
        MUTED, 11.8, "start",
    )

    # Row 1: Classic Vacuum-Tube Amp
    f.rect(26, 72, 748, 86, TINT_WARN, "#e7bfa9", 9)
    f.text(40, 91, "1. All-Tube Amplifier (High Voltage 360 V · Heavy Iron · Warm Soft Clipping · DF ≈ 2–8)", ORANGE, 10.6, "start", bold=True)
    stage_box(f, 40, 102, 126, 44, "ECC83 Preamp", "250 V · Warm H2", TINT_SLATE, ORANGE, ORANGE)
    f.arrow(166, 124, 190, 124, ORANGE, 2.0)
    stage_box(f, 192, 102, 134, 44, "EL34 / 300B", "360 V · 6.3 V Heat", TINT_DANGER, DANGER, DANGER)
    f.arrow(326, 124, 350, 124, ORANGE, 2.0)
    stage_box(f, 352, 102, 140, 44, "Output Transf. OPT", "Z = N² × 8 Ω (Heavy!)", TINT_SLATE, INDIGO, INDIGO)
    f.arrow(492, 124, 516, 124, ORANGE, 2.0)
    stage_box(f, 518, 102, 104, 44, "8 Ω Speaker", "Z_out ≈ 2.5 Ω", TINT_WARN, ORANGE, ORANGE)
    stage_box(f, 636, 102, 124, 44, "3-Winding PT", "Heavy 60 Hz Iron", TINT_SLATE, SLATE, INK)

    # Row 2: All-Transistor / Solid-State Amp
    f.rect(26, 168, 748, 86, TINT_TEAL, "#9ecfd4", 9)
    f.text(40, 187, "2. Solid-State Transistor Amplifier (Low Voltage ±24 V / SMPS · Zero OPT · Tight DF > 100!)", TEAL, 10.6, "start", bold=True)
    stage_box(f, 40, 198, 126, 44, "BJT / JFET Pre", "12 V · 0.05% THD", TINT_TEAL, TEAL, TEAL)
    f.arrow(166, 220, 190, 220, TEAL, 2.0)
    stage_box(f, 192, 198, 164, 44, "NPN/PNP OTL or BTL", "Class AB or 90% Class D", TINT_TEAL, TEAL, TEAL)
    f.arrow(356, 220, 396, 220, TEAL, 2.2)
    f.text(376, 211, "Direct!", TEAL, 8.6, "middle", bold=True)
    stage_box(f, 398, 198, 120, 44, "NO OPT Needed!", "Z_out < 0.05 Ω", TINT_SLATE, TEAL, TEAL)
    f.arrow(518, 220, 540, 220, TEAL, 2.0)
    stage_box(f, 542, 198, 92, 44, "4–8 Ω Spk", "Iron grip!", TINT_TEAL, TEAL, TEAL)
    stage_box(f, 646, 198, 114, 44, "SMPS / Batt", "Light & Cool!", TINT_SLATE, INDIGO, INDIGO)

    # Row 3: Hybrid Amp (Best of Both Worlds!)
    f.rect(26, 264, 748, 84, TINT_SLATE, INDIGO, 9)
    f.text(40, 283, "3. Hybrid Amplifier (Tube Preamp Tone + Solid-State Transformerless Power & Efficiency!)", INDIGO, 10.6, "start", bold=True)
    stage_box(f, 40, 294, 176, 42, "ECC83 / ECC88 Tube Pre", "Warm H2 & soft overdrive!", TINT_WARN, ORANGE, ORANGE)
    f.arrow(216, 315, 248, 315, INDIGO, 2.2)
    stage_box(f, 250, 294, 196, 42, "NPN/PNP or Class D Power", "Direct 4–8 Ω drive · No OPT!", TINT_TEAL, TEAL, TEAL)
    f.arrow(446, 315, 478, 315, INDIGO, 2.2)
    stage_box(f, 480, 294, 280, 42, "Best of Both Worlds!", "Tube harmonics + compact light power + tight bass!", TINT_SLATE, INDIGO, INDIGO)

    banner(f, 360, "Why Tubes Need Iron While Transistors Don't:  Tubes = High-V / Low-I (1–40 kΩ)  ·  Transistors = Low-V / High-I (< 0.1 Ω)!",
           "Remember the opposite failure hazards: NEVER unplug a tube amp's speaker (∞ Ω flyback); NEVER short a transistor amp (< 2 Ω)!")
    f.diagram("transistor-vs-tube-architecture")


def _draw_physics_comparison_plot():
    f = Figure(
        "Why the same speaker sounds different: impedance & damping",
        "A speaker's impedance is not flat: its 65 Hz bass peak turns amplifier output impedance Z_out into a tone control. Real model: Re=6.4 ohm, Lvc=0.6 mH, 65 Hz cone resonance.",
        438,
    )
    f.text(
        26, 56,
        "V_spk = V_amp × Z_spk / (Z_out + Z_spk)   ·   DF = 8 Ω / Z_out   ·   lower Z_out grips the cone harder",
        MUTED, 11.7, "start",
    )

    # Left panel: speaker impedance magnitude Zspk(f)
    p1 = _Panel(
        f, (58, 108, 386, 306), (1.3, 4.3), (0.0, 35.0),
        [1.3, 2.0, 3.0, 4.0, 4.3], [0, 10, 20, 30],
        "1. Real 8 Ω speaker impedance Z_spk(f)",
        "Not flat: ~30 Ω at 65 Hz, ~6.5 Ω midband, rising in treble",
        "log10(Frequency in Hz): 2=100 Hz · 3=1 kHz · 4=10 kHz",
        tick_size=10.2, title_size=12.0, sub_size=9.9,
    )
    p1.shade_x(1.62, 2.03, TINT_WARN, "", 0.90)
    p1.draw_grid()
    lfs = [1.3 + 3.0 * i / 160.0 for i in range(161)]
    zpts = [(lf, abs(_spk_z(10 ** lf))) for lf in lfs]
    p1.curve(zpts, ORANGE, 2.8)
    p1.hline(8.0, MUTED, 1.1, "4 4")
    f.dot(p1.fx(math.log10(65.0)), p1.fy(abs(_spk_z(65.0))), ORANGE)
    _halo_text(f, p1.fx(2.10), p1.fy(27.0), "≈ 30 Ω at 65 Hz", ORANGE, 8.4, "start", True)
    f.dot(p1.fx(math.log10(400.0)), p1.fy(abs(_spk_z(400.0))), TEAL)
    _halo_text(f, p1.fx(math.log10(400.0)) + 4, p1.fy(abs(_spk_z(400.0))) + 16,
               "≈ 6.5 Ω at 400 Hz", TEAL, 8.2, "start", True)

    # Right panel: normalized frequency response for Zout = 0.05 vs 2.5 ohm
    ref_ss = _resp_db(400.0, 0.05)
    ref_tb = _resp_db(400.0, 2.5)
    p2 = _Panel(
        f, (452, 108, 774, 306), (1.3, 4.3), (-1.5, 4.5),
        [1.3, 2.0, 3.0, 4.0, 4.3], [-1, 0, 1, 2, 3, 4],
        "2. Speaker voltage response (normalized at 400 Hz)",
        "Same speaker! Only the amplifier's Z_out changed",
        "log10(Frequency in Hz): 2=100 Hz · 3=1 kHz · 4=10 kHz",
        tick_size=10.2, title_size=12.0, sub_size=9.9,
    )
    p2.shade_x(1.62, 2.03, TINT_WARN, "65 Hz", 0.91, ORANGE, 8.0)
    p2.draw_grid()
    ss_pts = [(lf, _resp_db(10 ** lf, 0.05) - ref_ss) for lf in lfs]
    tb_pts = [(lf, _resp_db(10 ** lf, 2.5) - ref_tb) for lf in lfs]
    p2.curve(ss_pts, TEAL, 2.5, "6 3")
    p2.curve(tb_pts, ORANGE, 2.9)
    lift_tb = _resp_db(65.0, 2.5) - ref_tb
    lift_ss = _resp_db(65.0, 0.05) - ref_ss
    f.dot(p2.fx(math.log10(65.0)), p2.fy(lift_tb), ORANGE)
    _halo_text(f, p2.fx(2.05), p2.fy(lift_tb + 0.45),
               f"Tube Z_out=2.5 Ω (DF 3.2): +{lift_tb:.2f} dB", ORANGE, 8.2, "start", True)
    _halo_text(f, p2.fx(3.1), p2.fy(-0.78),
               f"Transistor Z_out=0.05 Ω (DF 160): +{lift_ss:.2f} dB — flat", TEAL, 8.0, "middle", True)

    f.rect(58, 356, 716, 54, TINT_SLATE, GRID, 8)
    f.text(416, 376, "The amp's output impedance and the speaker's impedance form a voltage divider.", INK, 9.8, "middle", bold=True)
    f.text(416, 394, "Tube Z_out ≈ 1–3 Ω → the 65 Hz resonance gets a warm +1.5 to +2.5 dB bump; transistor Z_out < 0.1 Ω → ruler-flat.",
           ORANGE, 9.1, "middle", bold=True)

    f.save("transistor-vs-tube-physics", "")


def _draw_transfer_waveforms_plot():
    f = Figure(
        "Transistor vs. tube: the same job, three different curves",
        "Four panels: transfer curves, overdriven waveforms, exact SPICE harmonics from Lab A, and how amplifier output impedance tilts the speaker's 65 Hz bass resonance.",
        580,
    )
    f.text(
        26, 56,
        "Both devices let a small input control a bigger current; curve shape + output impedance decide what you hear.",
        MUTED, 11.8, "start",
    )

    tube = lambda x: (math.tanh(0.96 * (x + 0.24)) - math.tanh(0.96 * 0.24)) / 0.96
    jfet = lambda x: math.tanh(0.88 * x) / 0.88
    ss = lambda x: max(-0.85, min(0.85, x))

    # Panel 1: transfer curves
    p1 = _Panel(
        f, (58, 108, 386, 292), (-1.8, 1.8), (-1.3, 1.3),
        [-1.5, -1, -0.5, 0, 0.5, 1, 1.5], [-1, -0.5, 0, 0.5, 1],
        "1. Transfer curve: input → output",
        "Flat top = hard clip · rounded = soft knee · asymmetry = H2",
        "Relative input signal  ·  Relative output",
        tick_size=10.0, title_size=11.8, sub_size=9.8,
    )
    p1.draw_grid()
    xs = [-1.8 + 3.6 * i / 120.0 for i in range(121)]
    p1.curve([(x, jfet(x)) for x in xs], INDIGO, 2.0, "5 3")
    p1.curve([(x, tube(x)) for x in xs], ORANGE, 2.7)
    p1.curve([(x, ss(x)) for x in xs], TEAL, 2.4, "7 4")
    # Compact legend in the empty top-left corner (negative inputs sit in the lower half)
    f.rect(64, 114, 142, 40, "white", GRID, 4)
    for li, (lab, col, dash) in enumerate((("Tube (soft, asymmetric)", ORANGE, False),
                                           ("JFET (soft square-law)", INDIGO, True),
                                           ("High-NFB SS (flat top)", TEAL, True))):
        yy = 121 + li * 11
        f.line(69, yy, 81, yy, col, 2.2, dash)
        f.text(86, yy + 3, lab, col, 7.6, "start", bold=True)

    # Panel 2: overdriven waveforms
    p2 = _Panel(
        f, (452, 108, 774, 292), (0.0, 360.0), (-1.3, 1.3),
        [0, 90, 180, 270, 360], [-1, -0.5, 0, 0.5, 1],
        "2. Same overdriven note: output waveforms",
        "Input drive = 145% of clean ceiling (one 1 kHz cycle)",
        "Phase in degrees  ·  Relative output",
        tick_size=10.0, title_size=11.8, sub_size=9.8,
    )
    p2.draw_grid()
    degs = [360.0 * i / 144.0 for i in range(145)]
    amp = 1.45
    p2.curve([(d, 0.78 * math.sin(math.radians(d))) for d in degs], "#9fb3c2", 1.5, "4 4")
    p2.curve([(d, jfet(amp * math.sin(math.radians(d)))) for d in degs], INDIGO, 1.8, "5 3")
    p2.curve([(d, tube(amp * math.sin(math.radians(d)))) for d in degs], ORANGE, 2.6)
    p2.curve([(d, ss(amp * math.sin(math.radians(d)))) for d in degs], TEAL, 2.4, "7 4")
    _halo_text(f, p2.fx(95), p2.fy(1.13), "SS: flat-topped → odd H3/H5", TEAL, 8.0, "middle", True)
    _halo_text(f, p2.fx(260), p2.fy(-1.16), "Tube: rounded, lopsided → warm H2", ORANGE, 8.0, "middle", True)

    # Panel 3: exact SPICE Lab A harmonics
    p3 = _Panel(
        f, (58, 362, 386, 526), (0.55, 4.45), (0.0, 24.0),
        [], [0, 5, 10, 15, 20],
        "3. Exact SPICE harmonics (Lab A)",
        "Tube/JFET favor H2; flat-top SS explodes into odd H3/H5/H7",
        "Harmonic (% of fundamental H1)  ·  from .FOUR",
        tick_size=10.0, title_size=11.8, sub_size=9.8,
    )
    p3.shade_x(0.55, 1.45, TINT_TEAL, "", 0.9)
    p3.shade_x(1.55, 4.45, TINT_DANGER, "", 0.9)
    p3.draw_grid()
    for gi, label in enumerate(("H2", "H3", "H5", "H7"), start=1):
        f.line(p3.fx(gi), p3.y0, p3.fx(gi), p3.y1, GRID, 1)
        f.text(p3.fx(gi), p3.y1 + 16, label, MUTED, 10.0, "middle")
    groups = [("H2", (5.23, 9.42, 0.00)), ("H3", (3.35, 3.19, 22.04)),
              ("H5", (0.34, 1.69, 4.09)), ("H7", (0.23, 0.51, 1.71))]
    colors = (ORANGE, INDIGO, TEAL)
    for gi, (_, vals) in enumerate(groups, start=1):
        for bi, v in enumerate(vals):
            x = p3.fx(gi + (bi - 1) * 0.20) - 5.0
            y = p3.fy(v)
            f.rect(f"{x:.1f}", f"{y:.1f}", "10.0", f"{p3.fy(0.0) - y:.1f}", colors[bi], radius=2)
    # compact legend in the empty top-left corner (H2 bars are below 10%)
    f.rect(64, 369, 82, 39, "white", GRID, 4)
    labels = (("Tube", ORANGE), ("JFET", INDIGO), ("SS", TEAL))
    for i, (lab, col) in enumerate(labels):
        f.rect(69, 375 + i * 10, 8, 6, col, radius=1)
        f.text(81, 381 + i * 10, lab, col, 7.8, "start", bold=True)

    # Panel 4: 65 Hz bass lift vs output impedance
    p4 = _Panel(
        f, (452, 362, 774, 526), (0.0, 4.0), (0.0, 4.0),
        [0, 1, 2, 3, 4], [0, 1, 2, 3, 4],
        "4. Damping: 65 Hz bass lift vs Z_out",
        "Higher Z_out interacts with the speaker's 65 Hz impedance peak",
        "Amplifier output impedance Z_out (Ω)  ·  Lift at 65 Hz vs 400 Hz (dB)",
        tick_size=10.0, title_size=11.8, sub_size=9.8,
    )
    p4.draw_grid()
    zos = [4.0 * i / 100.0 for i in range(101)]
    p4.curve([(z, _resp_db(65.0, z) - _resp_db(400.0, z)) for z in zos], ORANGE, 2.7)
    lift_tb = _resp_db(65.0, 2.5) - _resp_db(400.0, 2.5)
    lift_ss = _resp_db(65.0, 0.05) - _resp_db(400.0, 0.05)
    f.dot(p4.fx(0.05), p4.fy(lift_ss), TEAL)
    f.dot(p4.fx(2.5), p4.fy(lift_tb), ORANGE)
    _halo_text(f, p4.fx(0.85), p4.fy(0.25), f"Transistor 0.05 Ω: +{lift_ss:.2f} dB", TEAL, 8.1, "start", True)
    _halo_text(f, p4.fx(2.25), p4.fy(lift_tb + 0.65), f"Tube 2.5 Ω: +{lift_tb:.2f} dB", ORANGE, 8.3, "middle", True)
    _halo_text(f, p4.fx(3.8), p4.fy(3.25), "bass bump grows", ORANGE, 8.0, "end", True)

    f.save("transistor-vs-tube-transfer-waveforms", "")


def draw():
    _draw_architecture_comparison()
    _draw_physics_comparison_plot()
    _draw_transfer_waveforms_plot()


if __name__ == "__main__":
    draw()
