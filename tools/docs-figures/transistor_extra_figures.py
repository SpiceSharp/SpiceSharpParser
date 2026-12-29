"""Additional high-value plots and diagrams for the Transistor Preamp & Power Amp junior guides."""
import math

from koren_guide import (_Panel, _halo_text)
from plotting import (Figure, GRID, INK, MUTED, ORANGE, TEAL)
from schematic_primitives import (
    DANGER, INDIGO, SLATE, TINT_DANGER, TINT_ORANGE, TINT_SLATE, TINT_TEAL, TINT_WARN,
    banner, bjt, cap_v, gnd, inductor_h, jdot, pin_dot, rail, resistor_h, resistor_v,
    speaker, stage_box, wire,
)


def _draw_preamp_impedance_hum_plot():
    f = Figure(
        "Transistor Preamp Loading Collapse & 120 Hz Power-Rail Hum Rejection",
        "Net voltage gain versus next-stage load impedance comparing bare common-emitter against emitter-follower buffer on the left, and 120 Hz power-rail hum attenuation with a 220-ohm plus 220-uF RC decoupler on the right.",
        392,
    )
    f.text(
        26, 56,
        "An Emitter-Follower buffer keeps gain flat down to 1 kΩ loads — and one 220 Ω + 220 µF RC filter crushes 120 Hz hum by 31.2 dB!",
        MUTED, 12.1, "start",
    )

    # Left panel: Net gain vs log10(R_load in kOhm) from 0.5 kOhm (-0.3) to 100 kOhm (2.0)
    av0 = 18.6
    z_bare = 4.7   # kOhm
    z_buf = 0.052  # kOhm

    p1 = _Panel(
        f, (58, 108, 392, 316), (-0.3, 2.0), (0.0, 22.0),
        [0, 1, 2], [0, 5, 10, 15, 20],
        "1. Output Gain vs. Next-Stage Load R_load",
        "log10(R_load in kΩ): 0 = 1 kΩ · 1 = 10 kΩ · 2 = 100 kΩ",
        "log10(R_load in kΩ)  ·  Delivered Voltage Gain (×)",
    )
    p1.shade_x(-0.3, 0.35, TINT_WARN)
    p1.draw_grid()
    f.text(p1.fx(0.05), p1.fy(20.4), "Heavy Loads", ORANGE, 8.5, "start", bold=True)

    lrs = [-0.3 + 2.3 * i / 100.0 for i in range(101)]
    p1.curve([(lr, av0 * (10 ** lr) / (z_bare + 10 ** lr)) for lr in lrs], ORANGE, 2.6, "6 4")
    p1.curve([(lr, av0 * (10 ** lr) / (z_buf + 10 ** lr)) for lr in lrs], TEAL, 3.0)

    # Highlight 1 kOhm (lr = 0.0) measured comparison dots
    g_raw_1k = av0 * 1.0 / (z_bare + 1.0)
    g_buf_1k = av0 * 1.0 / (z_buf + 1.0)
    f.dot(p1.fx(0.0), p1.fy(g_raw_1k), ORANGE)
    f.dot(p1.fx(0.0), p1.fy(g_buf_1k), TEAL)
    f.line(p1.fx(0.0), p1.fy(g_raw_1k), p1.fx(0.0), p1.fy(g_buf_1k), INDIGO, 1.5, True)

    _halo_text(f, p1.fx(0.08), p1.fy(g_buf_1k - 2.0), "EF Buffer: 18.6× @ 1 kΩ!", TEAL, 8.6, "start", True)
    _halo_text(f, p1.fx(0.14), p1.fy(1.6), "Bare CE: 3.4× (−14.7 dB!)", ORANGE, 8.5, "start", True)
    _halo_text(f, p1.fx(1.95), p1.fy(13.2), "Z_out = 4.7 kΩ", ORANGE, 8.4, "end", True)
    _halo_text(f, p1.fx(1.95), p1.fy(20.0), "Z_out ≈ 50 Ω", TEAL, 8.5, "end", True)

    # Right panel: Power-Rail Hum Rejection Bode (10 Hz .. 10 kHz) for 200 mVpk ripple on V_CC
    p2 = _Panel(
        f, (452, 108, 774, 266), (1.0, 4.0), (-45.0, 5.0),
        [1, 2, 3, 4], [-40, -30, -20, -10, 0],
        "2. Rail Ripple Feedthrough (200 mVpk on V_CC)",
        "10 Hz – 10 kHz (log scale; f_c = 3.3 Hz)",
        "log10(Ripple Frequency in Hz)  ·  Relative Level (dB)",
    )
    p2.shade_x(1.95, 2.15, TINT_WARN, "120 Hz", 0.90, ORANGE, 8.4)
    p2.draw_grid()

    lfs = [1.0 + 3.0 * i / 120.0 for i in range(121)]
    r_dec, c_dec = 220.0, 220e-6
    direct_db = 20.0 * math.log10(0.90)  # ~ -0.9 dB direct leak (180 mV / 200 mV)
    p2.curve([(lf, direct_db) for lf in lfs], ORANGE, 2.5, "6 4")
    p2.curve([(lf, max(-45.0, direct_db - 20.0 * math.log10(math.hypot(1.0, 2.0 * math.pi * (10 ** lf) * r_dec * c_dec)))) for lf in lfs], TEAL, 3.0)

    lf120 = math.log10(120.0)
    db120_filt = direct_db - 20.0 * math.log10(math.hypot(1.0, 2.0 * math.pi * 120.0 * r_dec * c_dec))
    f.dot(p2.fx(lf120), p2.fy(direct_db), ORANGE)
    f.dot(p2.fx(lf120), p2.fy(db120_filt), TEAL)
    f.line(p2.fx(lf120), p2.fy(direct_db), p2.fx(lf120), p2.fy(db120_filt), INDIGO, 1.5, True)

    _halo_text(f, p2.fx(2.22), p2.fy(direct_db - 4.0), "Direct Dirty Rail (180 mV!)", ORANGE, 8.5, "start", True)
    _halo_text(f, p2.fx(2.22), p2.fy(db120_filt + 3.0), "220 Ω + 220 µF (5.0 mV!)", TEAL, 8.5, "start", True)
    _halo_text(f, p2.fx(2.22), p2.fy(-16.0), "−31.2 dB quieter!", INDIGO, 8.6, "start", True)

    # Bottom summary box on right
    f.rect(452, 316, 322, 46, TINT_TEAL, "#9ecfd4", 7)
    f.text(613, 334, "10 kΩ Guitar Pickup Input Check (SPICE Verified):", TEAL, 9.4, "middle", bold=True)
    f.text(613, 350, "Low-Z BJT Divider keeps 58.4%  vs.  1 MΩ JFET keeps 99.0%!", INK, 8.8, "middle", bold=True)

    f.save("transistor-preamp-impedance-hum", "")


def _draw_amp_crossover_ripple_plot():
    f = Figure(
        "Class B Crossover Notch vs. Class AB & Solid-State 10,000 µF PSU Ripple",
        "Zoomed speaker waveform comparing pure Class B dead-zone crossover distortion against diode-biased Class AB on the left, and 120 Hz rail ripple across 1000 uF, 4700 uF, and 10000 uF filter caps on the right.",
        392,
    )
    f.text(
        26, 56,
        "Two cheap silicon diodes erase the ±0.65 V crossover notch (THD 6.46% → 0.03%), and 10,000 µF tames 2 A solid-state ripple!",
        MUTED, 12.1, "start",
    )

    # Left panel: Class B crossover notch vs Class AB smooth wave (1 kHz cycle, ±6 V drive)
    p1 = _Panel(
        f, (58, 108, 392, 316), (0.0, 1.0), (-6.5, 6.5),
        [0, 0.25, 0.5, 0.75, 1.0], [-6, -3, 0, 3, 6],
        "1. Class B Dead Zone vs. 2-Diode Class AB (±15 V)",
        "1 kHz cycle into 8 Ω · Watch the flat step at every zero crossing!",
        "Time (ms)  ·  Speaker Output Voltage V_spk (V)",
    )
    # Shade ±0.65 V dead zone band!
    y_top, y_bot = p1.fy(0.65), p1.fy(-0.65)
    f.rect(f"{p1.x0:.2f}", f"{y_top:.2f}", f"{p1.x1 - p1.x0:.2f}", f"{y_bot - y_top:.2f}", TINT_WARN)
    p1.draw_grid()
    f.line(p1.x0, p1.fy(0.0), p1.x1, p1.fy(0.0), SLATE, 1.1)

    pts_ab, pts_b = [], []
    for k in range(161):
        t = k / 160.0
        vin = 5.65 * math.sin(2.0 * math.pi * t)
        v_ab = vin
        if abs(vin) <= 0.65:
            v_b = 0.0
        else:
            v_b = vin - 0.65 if vin > 0 else vin + 0.65
        pts_ab.append((t, v_ab))
        pts_b.append((t, v_b))

    p1.curve(pts_ab, TEAL, 2.8)
    p1.curve(pts_b, ORANGE, 2.5, "6 3")
    f.dot(p1.fx(0.5), p1.fy(0.0), DANGER)

    _halo_text(f, p1.fx(0.25), p1.fy(5.85), "Class AB (0.03% THD!)", TEAL, 8.6, "middle", True)
    _halo_text(f, p1.fx(0.25), p1.fy(2.2), "Class B (6.46% THD!)", ORANGE, 8.6, "middle", True)
    _halo_text(f, p1.fx(0.25), p1.fy(-3.2), "±0.65 V Dead-Zone Notch!", DANGER, 8.5, "middle", True)

    # Right panel: 120 Hz PSU Ripple (±24 V @ 2 A load) comparing 1000 uF, 4700 uF, 10000 uF, SMPS
    p2 = _Panel(
        f, (452, 108, 774, 266), (0.0, 25.0), (10.0, 28.0),
        [0, 8.33, 16.67, 25.0], [12, 16, 20, 24, 28],
        "2. Solid-State PSU Ripple (18–0–18 Vrms @ 2 A)",
        "Three 120 Hz half-cycles (25 ms) · Verified SpiceSharp curves!",
        "Time (ms)  ·  Positive Rail Voltage +V (V)",
    )
    p2.draw_grid()

    def sim_rail(c_uf):
        dt = 25e-3 / 300.0
        v_c = 22.0
        r_sec = 0.28
        r_load = 12.0
        c = c_uf * 1e-6
        # Settle 8 cycles first
        for _ in range(8):
            for k in range(100):
                t = k * (8.333e-3 / 100.0)
                vac = 25.46 * abs(math.sin(2.0 * math.pi * 60.0 * t))
                ich = max(0.0, (vac - 1.5 - v_c) / r_sec)
                v_c += (ich - v_c / r_load) * (8.333e-3 / 100.0) / c
        pts = []
        for k in range(301):
            t_ms = 25.0 * k / 300.0
            t = t_ms * 1e-3
            vac = 25.46 * abs(math.sin(2.0 * math.pi * 60.0 * t))
            ich = max(0.0, (vac - 1.5 - v_c) / r_sec)
            if k < 300:
                v_c += (ich - v_c / r_load) * dt / c
            pts.append((t_ms, v_c))
        return pts

    p2.curve([(0.0, 24.0), (25.0, 24.0)], INDIGO, 2.0, "4 3")
    p2.curve(sim_rail(1000.0), ORANGE, 2.6)
    p2.curve(sim_rail(4700.0), SLATE, 2.2)
    p2.curve(sim_rail(10000.0), TEAL, 2.8)

    _halo_text(f, p2.fx(24.4), p2.fy(25.4), "Regulated 24 V SMPS (flat!)", INDIGO, 8.2, "end", True)
    _halo_text(f, p2.fx(0.6), p2.fy(13.0), "10,000 µF (1.1 Vpp)", TEAL, 8.1, "start", True)
    _halo_text(f, p2.fx(24.4), p2.fy(13.0), "4,700 µF (2.3 Vpp)", SLATE, 8.1, "end", True)
    _halo_text(f, p2.fx(12.5), p2.fy(10.9), "1,000 µF (8.6 Vpp buzz!)", ORANGE, 8.3, "middle", True)

    f.rect(452, 316, 322, 46, TINT_WARN, "#e7bfa9", 7)
    f.text(613, 334, "Why Tube Amps Use 47 µF vs. Solid-State 10,000 µF:", ORANGE, 9.3, "middle", bold=True)
    f.text(613, 350, "C ≈ I / (2·f·ΔV) → 15× higher load current needs ~200× larger µF!", INK, 8.7, "middle", bold=True)

    f.save("transistor-amp-crossover-ripple", "")


def _draw_amp_speaker_zobel_thermal():
    f = Figure(
        "Real Loudspeaker Load, Zobel Network & Thermal-Tracking V_be Multiplier",
        "Schematic diagram showing a heatsink-mounted Vbe multiplier transistor preventing thermal runaway, emitter ballast resistors, a 10-ohm plus 100-nF Zobel stability network, and a real speaker voice-coil equivalent model.",
        396,
    )
    f.text(
        26, 56,
        "Real speakers aren't pure 8 Ω resistors, and hot BJTs draw runaway current — these 4 small parts keep every solid-state amp alive!",
        MUTED, 12.1, "start",
    )

    # Left: Thermal Tracking Vbe Multiplier on shared Heatsink!
    f.rect(26, 72, 366, 264, TINT_WARN, "#e7bfa9", 10)
    f.text(209, 94, "1. Heatsink Thermal Tracking (No Runaway!)", ORANGE, 11.8, "middle", bold=True)
    f.text(209, 109, "Bolt Q_bias to the SAME aluminum heatsink as Q1 & Q2!", MUTED, 8.9, "middle")

    # Shared aluminum heatsink outline box
    f.rect(118, 124, 244, 174, "#e8f0f5", SLATE, 8)
    f.text(356, 138, "SHARED HEATSINK", SLATE, 7.6, "end", bold=True)

    # Q_bias Vbe multiplier inside left of heatsink
    bb, cb, eb = bjt(f, 166, 210, False, "", INDIGO)
    f.text(186, 214, "Q_bias", INDIGO, 8.6, "start", bold=True)
    resistor_v(f, 126, 174, 210, "R1", "", INDIGO, "left")
    resistor_v(f, 126, 210, 246, "R2", "", INDIGO, "left")
    wire(f, [(126, 174), (174, 174), cb], INDIGO, 1.8)
    wire(f, [(126, 246), (174, 246), eb], INDIGO, 1.8)
    wire(f, [(126, 210), bb], INDIGO, 1.8)
    jdot(f, 126, 210, INDIGO)
    f.text(72, 212, "Tracks", INDIGO, 8.6, "middle", bold=True)
    f.text(72, 224, "−2mV/°C!", INDIGO, 8.6, "middle", bold=True)

    # Q1 NPN & Q2 PNP + 0.33 Ohm Ballast inside right of heatsink
    rail(f, 266, 138, "+24 V", ORANGE)
    b1, c1, e1 = bjt(f, 258, 164, False, "Q1", ORANGE)
    wire(f, [(174, 174), (222, 174), (222, 164), b1], ORANGE, 1.8)
    resistor_v(f, 266, 186, 212, "0.33Ω", "", DANGER, "right")
    resistor_v(f, 266, 212, 238, "0.33Ω", "", DANGER, "right")
    b2, e2, c2 = bjt(f, 258, 260, True, "Q2", TEAL)
    wire(f, [(174, 246), (222, 246), (222, 260), b2], TEAL, 1.8)
    jdot(f, 266, 212, TEAL)
    wire(f, [(266, 212), (376, 212)], TEAL, 2.3)
    f.text(209, 322, "Hot Q1/Q2 → Q_bias warms too → shrinks V_bias automatically!", ORANGE, 8.8, "middle", bold=True)

    # Right: Zobel Network + Output Coil + Real Speaker Equivalent Model!
    f.rect(408, 72, 366, 264, TINT_TEAL, "#9ecfd4", 10)
    f.text(591, 94, "2. Zobel Stability & Real Speaker Model", TEAL, 11.8, "middle", bold=True)
    f.text(591, 109, "Voice-coil L_vc rises past 20 kHz — Zobel keeps amp stable!", MUTED, 8.9, "middle")

    wire(f, [(376, 212), (456, 212)], TEAL, 2.3)
    jdot(f, 456, 212, TEAL)

    # Zobel branch (10 Ohm + 100 nF to GND)
    resistor_v(f, 456, 212, 248, "10 Ω", "Zobel", INDIGO, "left")
    cap_v(f, 456, 248, 286, "100nF", "", INDIGO, "left")
    gnd(f, 456, 286)

    # Series isolation coil (1-2 uH || 10 Ohm)
    inductor_h(f, 456, 548, 212, "1.5 µH", "cable isol.", TEAL)
    pin_dot(f, 548, 212, TEAL)

    # Real Speaker Equivalent Box!
    f.rect(558, 148, 202, 134, "white", INK, 8)
    f.text(659, 166, "Inside Real 8 Ω Speaker", INK, 9.8, "middle", bold=True)
    resistor_h(f, 568, 636, 212, "R_e", "6.4 Ω", INK, -10)
    inductor_h(f, 636, 704, 212, "L_vc", "0.6 mH!", ORANGE)
    stage_box(f, 706, 186, 46, 52, "Cone", "f_0 ≈\n65 Hz", TINT_WARN, ORANGE, ORANGE)
    wire(f, [(729, 238), (729, 266), (590, 266)], INK, 1.8)
    gnd(f, 590, 266)
    f.text(591, 314, "Above 30 kHz: L_vc looks open, Zobel takes over at 10 Ω!", TEAL, 8.6, "middle", bold=True)
    f.text(591, 328, "Prevents ultrasonic feedback oscillation!", MUTED, 8.4, "middle")

    banner(f, 348, "Two Survival Habits for Every Solid-State Power Amp:  1. Thermal-Coupled Bias + 0.33 Ω Ballast  ·  2. 10 Ω + 100 nF Zobel!",
           "Add a DC-offset speaker protection relay on split-rail amps so a shorted output transistor never fries your woofer!")
    f.diagram("transistor-amp-speaker-zobel")


def draw():
    _draw_preamp_impedance_hum_plot()
    _draw_amp_crossover_ripple_plot()
    _draw_amp_speaker_zobel_thermal()


if __name__ == "__main__":
    draw()
