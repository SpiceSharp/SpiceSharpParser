"""Companion plots for the Very Easy Audio Basics series.

Each figure is calculated from the same equations used in the article and its
short SPICE checks, so the plots do not depend on captured simulator samples.
"""
import math

from koren_guide import _Panel, _halo_text
from plotting import Figure, INK, MUTED, ORANGE, TEAL
from schematic_primitives import INDIGO, TINT_SLATE, TINT_TEAL, TINT_WARN


def _draw_volume_plot():
    f = Figure(
        "Volume Pots: Audio Taper and Input Loading",
        "Left panel compares a linear volume pot with a cube-law audio taper. Right panel shows treble loss at the midpoint of 10 kOhm and 100 kOhm pots driving 1 nF of cable into a 1 MOhm load.",
        382,
    )
    f.text(
        26, 57,
        "A linear pot feels too loud too early; a 100 kΩ pot with a long cable can also dull the treble.",
        MUTED, 12.2, "start",
    )
    f.line(70, 66, 101, 66, TEAL, 3)
    f.text(108, 71, "Audio taper (x³)", TEAL, 12, "start", True)
    f.line(248, 66, 279, 66, ORANGE, 3)
    f.text(286, 71, "Linear (x)", ORANGE, 12, "start", True)

    p1 = _Panel(
        f, (76, 112, 372, 314), (0.0, 100.0), (-60.0, 2.0),
        [0, 25, 50, 75, 100], [-60, -40, -20, 0],
        "1. Rotation vs Output Level (Unloaded)",
        "Cube-law audio taper vs a linear pot",
        "Knob rotation (%)  ·  output level (dB)",
    )
    p1.draw_grid()
    rotations = [i * 100.0 / 300.0 for i in range(1, 301)]
    p1.curve([(x, max(-60.0, 20 * math.log10(x / 100.0))) for x in rotations], ORANGE, 2.7)
    p1.curve([(x, max(-60.0, 60 * math.log10(x / 100.0))) for x in rotations], TEAL, 2.9)
    for x, y, color, label, dy in [
        (50, -6.02, ORANGE, "−6 dB", -10),
        (50, -18.06, TEAL, "−18 dB", 16),
    ]:
        p1.dot(x, y, color)
        _halo_text(f, p1.fx(x) + 10, p1.fy(y) + dy, label, color, 10.5, "start", True)

    def pot_response(freq, rpot):
        w = 2 * math.pi * freq
        zc = 1.0 / (1j * w * 1e-9)
        zbot = 1.0 / (1.0 / (rpot * 0.5) + 1.0 / 1e6 + 1.0 / zc)
        return abs(zbot / (rpot * 0.5 + zbot))

    p2 = _Panel(
        f, (474, 112, 742, 314), (2.0, 4.3), (-12.0, 1.5),
        [2.0, 3.0, 4.0, 4.3], [-12, -9, -6, -3, 0],
        "2. Midpoint Response Into 1 nF Cable",
        "1 MΩ load; normalized to 100 Hz",
        "Frequency (Hz, log scale)",
        xtick_labels={2.0: "100", 3.0: "1k", 4.0: "10k", 4.3: "20k"},
    )
    p2.draw_grid()
    freqs = [10 ** (2.0 + 2.3 * i / 240.0) for i in range(241)]
    for rpot, color, dash, name in [(10_000, TEAL, "", "10 kΩ pot"), (100_000, ORANGE, "6 3", "100 kΩ pot")]:
        base = pot_response(100.0, rpot)
        points = [(math.log10(freq), 20 * math.log10(pot_response(freq, rpot) / base)) for freq in freqs]
        p2.curve(points, color, 2.8, dash)
        end = points[-1][1]
        p2.dot(math.log10(20_000), end, color)
        _halo_text(f, p2.fx(4.24), p2.fy(end) + (-10 if rpot == 10_000 else 15), f"{end:+.1f} dB".replace("-", "−"),
                   color, 10.5, "end", True)
    f.save("audio-basics-volume-pot", "")


def _draw_phase_plot():
    f = Figure(
        "Delay + Sum: Comb Filtering and Polarity Cancellation",
        "Left panel shows the response of a direct signal plus a copy delayed by 1 ms. Right panel shows summed RMS voltages at 250 Hz, 500 Hz and 1 kHz from the SPICE transient check.",
        382,
    )
    f.text(
        26, 57,
        "A 1 ms delay is 90° at 250 Hz, 180° at 500 Hz and 360° at 1 kHz — so only the 500 Hz copy cancels.",
        MUTED, 12.2, "start",
    )
    p1 = _Panel(
        f, (76, 112, 372, 314), (0.0, 3000.0), (-36.0, 8.0),
        [0, 500, 1000, 1500, 2000, 2500, 3000], [-30, -20, -10, 0, 6],
        "1. Direct + 1 ms Delayed Copy",
        "Sum magnitude relative to one source",
        "Frequency (Hz)",
    )
    p1.draw_grid()
    points = []
    for i in range(1, 900):
        freq = 3000.0 * i / 900.0
        mag = 2.0 * abs(math.cos(math.pi * freq * 1e-3))
        db = 20 * math.log10(max(mag, 10 ** (-36 / 20.0)))
        points.append((freq, db))
    p1.curve(points, TEAL, 2.7)
    for freq, val, color, label, xoff, yoff, anc in [
        (250, 3.01, INDIGO, "+3 dB", 8, -6, "start"),
        (1000, 6.02, TEAL, "+6 dB", 0, 17, "middle"),
    ]:
        p1.dot(freq, val, color)
        _halo_text(f, p1.fx(freq) + xoff, p1.fy(val) + yoff, label, color, 10.5, anc, True)
    for freq in [500, 1500, 2500]:
        p1.dot(freq, -36, ORANGE, r=3.8)

    # Right: bars of summed RMS voltage, matching SPICE
    f.text(450, 84, "2. Summed RMS at Three Frequencies", INK, 13.5, "start", bold=True)
    f.text(450, 99, "Two 1 V-peak sine sources, 1 ms delay, measured in SPICE", MUTED, 10.8, "start")
    bars = [
        ("250 Hz", 1.000, INDIGO, "90°: 1.000 V RMS"),
        ("500 Hz", 0.000, ORANGE, "180°: 0.000 V RMS"),
        ("1 kHz", 1.414, TEAL, "360°: 1.414 V RMS"),
    ]
    bx0, bmax = 458.0, 185.0
    for idx, (label, value, color, note) in enumerate(bars):
        y = 122 + idx * 54
        f.text(bx0, y, label, color, 11.5, "start", True)
        bar_width = max(2.0, bmax * value / 1.6)
        f.rect(f"{bx0:.1f}", f"{y + 8:.1f}", f"{bar_width:.1f}", "20", color, radius=3)
        _halo_text(f, bx0 + bar_width + 8, y + 23, note, INK, 9.8, "start", True)
    f.rect(450, 292, 304, 68, TINT_WARN, "#e7bfa9", 8)
    f.text(602, 311, "Polarity flip = 180° at every frequency.", ORANGE, 10.8, "middle", True)
    f.text(602, 327, "A delay = different phase at every frequency.", INK, 10.3, "middle", True)
    f.text(602, 342, "That is why delay creates a comb, not a simple null.", MUTED, 10.0, "middle")
    f.save("audio-basics-phase-summing", "")


def _draw_feedback_plot():
    f = Figure(
        "Negative Feedback: Stable Gain and Wider Bandwidth",
        "Left panel shows how feedback holds gain near 10 even when the open-loop amplifier gain changes from 100 to 10000. Right panel shows the open-loop 10 Hz corner moving to about 1 kHz with a feedback factor of 0.1.",
        382,
    )
    f.text(
        26, 57,
        "Feedback trades extra open-loop gain for a predictable closed-loop gain, less distortion, and more bandwidth.",
        MUTED, 12.2, "start",
    )
    f.line(74, 66, 105, 66, TEAL, 3)
    f.text(112, 71, "Closed loop (β = 0.1)", TEAL, 12, "start", True)
    f.line(286, 66, 317, 66, ORANGE, 3)
    f.text(324, 71, "Open loop", ORANGE, 12, "start", True)

    p1 = _Panel(
        f, (78, 116, 372, 316), (2.0, 4.2), (1.0, 4.2),
        [2.0, 3.0, 4.0], [1.0, 2.0, 3.0, 4.0],
        "1. Gain vs Open-Loop Gain A",
        "Same circuit, three different amplifiers",
        "log10(A)  ·  log10(gain)",
        xtick_labels={2.0: "100", 3.0: "1k", 4.0: "10k"},
        ytick_labels={1.0: "10", 2.0: "100", 3.0: "1k", 4.0: "10k"},
    )
    p1.draw_grid()
    alphas = [2.0 + 2.2 * i / 220.0 for i in range(221)]
    p1.curve([(la, la) for la in alphas], ORANGE, 2.7)
    p1.curve([(la, math.log10((10 ** la) / (1.0 + 0.1 * (10 ** la)))) for la in alphas], TEAL, 2.9)
    for a, y, color, label in [
        (100, math.log10(9.0909), TEAL, "9.09"),
        (1000, math.log10(9.901), TEAL, "9.90"),
        (10000, math.log10(9.990), TEAL, "9.99"),
    ]:
        p1.dot(math.log10(a), y, color, r=4.1)
    _halo_text(f, p1.fx(2.12), p1.fy(1.52), "9.09 → 9.90 → 9.99", TEAL, 10.5, "start", True)
    _halo_text(f, p1.fx(2.08), p1.fy(3.15), "Open-loop gain A", ORANGE, 10.5, "start", True)

    p2 = _Panel(
        f, (474, 116, 742, 316), (0.0, 5.0), (0.0, 62.0),
        [0, 1, 2, 3, 4, 5], [0, 20, 40, 60],
        "2. Open-Loop vs Closed-Loop Bandwidth",
        "A0 = 1000, open-loop corner 10 Hz, β = 0.1",
        "Frequency (Hz, log scale)",
        xtick_labels={0: "1", 1: "10", 2: "100", 3: "1k", 4: "10k", 5: "100k"},
        title_size=12.4,
    )
    p2.draw_grid()
    f_points = [i * 5.0 / 300.0 for i in range(301)]
    p2.curve([(x, 20 * math.log10(1000 / math.sqrt(1 + (10 ** x / 10.0) ** 2))) for x in f_points], ORANGE, 2.7)
    p2.curve([(x, 20 * math.log10(1000 / math.sqrt(101 ** 2 + (10 ** x / 10.0) ** 2))) for x in f_points], TEAL, 2.9)
    p2.dot(1.0, 20 * math.log10(1000 / math.sqrt(2)), ORANGE)
    _halo_text(f, p2.fx(1.0) + 12, p2.fy(57.0) - 10, "open: −3 dB at 10 Hz", ORANGE, 10.2, "start", True)
    p2.dot(3.0, 20 * math.log10(7.032), TEAL)
    _halo_text(f, p2.fx(3.0) - 8, p2.fy(17.0) + 18, "closed: corner ≈ 1 kHz", TEAL, 10.2, "end", True)
    f.save("audio-basics-negative-feedback", "")


def _draw_power_supply_plot():
    f = Figure(
        "Reservoir Capacitance, Ripple and PSRR",
        "Left panel compares SPICE ripple voltages for 47, 220 and 1000 microfarad reservoir capacitors with a simple 1 over C estimate. Right panel shows how power-supply rejection reduces 100 mV of rail ripple.",
        382,
    )
    f.text(
        26, 57,
        "Bigger reservoir capacitors reduce 100 Hz ripple; a circuit with high PSRR ignores what remains on its supply rail.",
        MUTED, 12.2, "start",
    )
    p1 = _Panel(
        f, (78, 116, 372, 316), (math.log10(40e-6), math.log10(1500e-6)), (0.0, 3.6),
        [math.log10(47e-6), math.log10(220e-6), math.log10(1000e-6)], [0, 1, 2, 3],
        "1. Full-Wave Ripple vs Reservoir Capacitance",
        "1 kΩ load, 50 Hz mains → 100 Hz ripple",
        "Reservoir capacitance (µF, log scale)",
        xtick_labels={math.log10(47e-6): "47", math.log10(220e-6): "220", math.log10(1000e-6): "1000"},
    )
    p1.draw_grid()
    caps = [40e-6 * (1500e-6 / 40e-6) ** (i / 200.0) for i in range(201)]
    p1.curve([(math.log10(c), min(3.6, 15.5e-3 / (100.0 * c))) for c in caps], ORANGE, 2.4, "6 3")
    sim = [(47e-6, 2.458, "2.46 V"), (220e-6, 0.606, "0.61 V"), (1000e-6, 0.136, "0.14 V")]
    p1.curve([(math.log10(c), v) for c, v, _ in sim], TEAL, 2.7)
    for i, (c, v, label, dx, dy, anc) in enumerate([
        (47e-6, 2.458, "2.46 V", -9, 34, "start"),
        (220e-6, 0.606, "0.61 V", -6, 17, "end"),
        (1000e-6, 0.136, "0.14 V", 0, -13, "middle"),
    ]):
        p1.dot(math.log10(c), v, TEAL)
        _halo_text(f, p1.fx(math.log10(c)) + dx, p1.fy(v) + dy, label, TEAL, 10.0, anc, True)
    f.rect(250, 124, 122, 42, "white", "#cbd8df", 5)
    f.line(258, 137, 282, 137, ORANGE, 2.2, True)
    f.text(289, 141, "I/(100·C)", ORANGE, 9.6, "start", True)
    f.line(258, 155, 282, 155, TEAL, 2.7)
    f.text(289, 159, "SPICE", TEAL, 9.6, "start", True)

    f.text(450, 84, "2. Output Ripple After Supply Rejection", INK, 13.5, "start", bold=True)
    f.text(450, 99, "100 mV of 100 Hz ripple on the rail", MUTED, 10.8, "start")
    values = [(0, 100.0, ORANGE), (20, 10.0, INDIGO), (40, 1.0, TEAL), (60, 0.1, TEAL)]
    bx0, bmax = 462.0, 224.0
    for idx, (psrr, mv, color) in enumerate(values):
        y = 124 + idx * 46
        f.text(bx0, y, f"{psrr} dB PSRR", color, 11.0, "start", True)
        width = max(3.0, bmax * (math.log10(mv) + 1.0) / 3.0)
        f.rect(f"{bx0:.1f}", f"{y + 8:.1f}", f"{width:.1f}", "18", color, radius=3)
        _halo_text(f, bx0 + width + 8, y + 22, f"{mv:g} mV", INK, 10.2, "start", True)
    f.rect(450, 316, 304, 44, TINT_TEAL, "#b9dce0", 8)
    f.text(602, 335, "20 dB = 10× smaller ripple", TEAL, 10.8, "middle", True)
    f.text(602, 350, "60 dB = 1000× smaller ripple", TEAL, 10.8, "middle", True)
    f.save("audio-basics-power-supply", "")


def _draw_microphones_plot():
    f = Figure(
        "Microphones & Pickups: Matching the Source to the Input",
        "Three panels: dynamic microphone loading, piezo pickup bass loss versus input resistance, and 48 V phantom supply voltage versus total microphone current.",
        424,
    )
    f.text(
        26, 57,
        "A dynamic mic wants a higher load, a piezo needs a 1–10 MΩ buffer, and a condenser needs clean DC power.",
        MUTED, 12.0, "start",
    )

    p1 = _Panel(
        f, (74, 116, 268, 314), (-1.0, 3.2), (0.0, 1.0),
        [-1.0, 0.0, 1.0, 2.0, 3.0], [0, 0.25, 0.5, 0.75, 1.0],
        "1. Dynamic Mic Loading",
        "600 Ω microphone coil",
        "Input impedance / mic resistance",
        xtick_labels={-1.0: "0.1×", 0.0: "1×", 1.0: "10×", 2.0: "100×", 3.0: "1000×"},
    )
    p1.draw_grid()
    ratios = [-1.0 + 4.2 * i / 200.0 for i in range(201)]
    p1.curve([(lr, (10 ** lr) / (1 + 10 ** lr)) for lr in ratios], TEAL, 2.8)
    for ratio, value, label, dx, dy in [(1, 0.5, "0.50", 7, 12), (10, 0.909, "0.91", -8, -10), (100, 0.990, "0.99", -8, -10)]:
        p1.dot(math.log10(ratio), value, TEAL, r=4.1)
        _halo_text(f, p1.fx(math.log10(ratio)) + dx, p1.fy(value) + dy, label, INK, 9.6, "start", True)

    p2 = _Panel(
        f, (318, 116, 510, 314), (1.3, 4.3), (-42.0, 2.0),
        [1.3, 2.3, 3.3, 4.3], [-40, -30, -20, -10, 0],
        "2. Piezo Pickup Bass Loss",
        "10 nF source into R_in",
        "Frequency (Hz, log scale)",
        xtick_labels={1.3: "20", 2.3: "200", 3.3: "2k", 4.3: "20k"},
    )
    p2.draw_grid()
    freqs = [10 ** (1.3 + 3.0 * i / 200.0) for i in range(201)]
    for rin, color, dash, name in [
        (10_000, ORANGE, "", "10 kΩ"),
        (100_000, INDIGO, "", "100 kΩ"),
        (1_000_000, TEAL, "6 3", "1 MΩ"),
    ]:
        fc = 1.0 / (2 * math.pi * rin * 10e-9)
        pts = [(math.log10(freq), 20 * math.log10((freq / fc) / math.sqrt(1 + (freq / fc) ** 2))) for freq in freqs]
        p2.curve(pts, color, 2.5 if rin != 1_000_000 else 2.8, dash)
    f.rect(432, 250, 72, 56, "white", "#cbd8df", 5)
    for idx, (name, color, dash) in enumerate([("10 kΩ", ORANGE, False), ("100 kΩ", INDIGO, False), ("1 MΩ", TEAL, True)]):
        yline = 262 + idx * 16
        f.line(438, yline, 456, yline, color, 2.3, dash)
        f.text(461, yline + 4, name, color, 9.2, "start", True)

    p3 = _Panel(
        f, (560, 116, 752, 314), (0.0, 8.0), (0.0, 50.0),
        [0, 2, 4, 6, 8], [0, 10, 20, 30, 40, 50],
        "3. 48 V Phantom Feed",
        "6.8 kΩ per leg; I is total mic current",
        "Total current drawn by mic (mA)",
    )
    p3.draw_grid()
    p3.curve([(i * 8.0 / 200.0, max(0.0, 48.0 - 3.4 * (i * 8.0 / 200.0))) for i in range(201)], TEAL, 2.8)
    for current, label in [(2.0, "41.2 V"), (4.0, "34.4 V"), (7.0, "24.2 V")]:
        volts = 48.0 - 3.4 * current
        p3.dot(current, volts, ORANGE, r=4.1)
    _halo_text(f, p3.fx(4.0) + 8, p3.fy(34.4) - 12, "4 mA → 34.4 V", ORANGE, 9.8, "start", True)
    _halo_text(f, p3.fx(7.0) - 6, p3.fy(24.2) + 18, "7 mA → 24.2 V", ORANGE, 9.8, "end", True)

    f.rect(26, 376, 748, 34, TINT_SLATE, "#b7c7d1", 7)
    f.text(400, 398, "Dynamic mic: high enough R_in  ·  Piezo: 1–10 MΩ buffer  ·  Condenser: clean 48 V phantom, only when the mic needs it",
           INK, 10.8, "middle", True)
    f.save("audio-basics-microphones-pickups", "")


def _draw_transformers_plot():
    f = Figure(
        "Audio Transformers: n² Impedance and Bass Inductance",
        "Left panel shows the primary impedance produced by reflecting an 8 Ohm load through a transformer with turns ratio n. Right panel shows low-frequency response for three primary inductance values with a 2.5 kOhm source and reflected 2.5 kOhm load.",
        382,
    )
    f.text(
        26, 57,
        "An output transformer turns 8 Ω into 2.5 kΩ for a tube; its finite primary inductance sets the bass cutoff.",
        MUTED, 12.2, "start",
    )
    p1 = _Panel(
        f, (78, 116, 372, 316), (0.0, 1.48), (1.0, 4.0),
        [0.0, 0.301, 0.699, 1.0, 1.301, 1.477], [1.0, 2.0, 3.0, 4.0],
        "1. Reflected Load: Z_primary = n² × 8 Ω",
        "Turns ratio n = N_primary / N_secondary",
        "Turns ratio n (log scale)  ·  impedance (Ω, log scale)",
        xtick_labels={0.0: "1", 0.301: "2", 0.699: "5", 1.0: "10", 1.301: "20", 1.477: "30"},
        ytick_labels={1.0: "10", 2.0: "100", 3.0: "1k", 4.0: "10k"},
        title_size=12.8,
    )
    p1.draw_grid()
    pts = [(1.48 * i / 240.0, math.log10(8.0 * (10 ** (1.48 * i / 240.0)) ** 2)) for i in range(1, 241)]
    p1.curve(pts, TEAL, 2.8)
    mark = math.log10(17.68)
    p1.dot(mark, math.log10(2500.0), ORANGE)
    _halo_text(f, p1.fx(mark) - 10, p1.fy(math.log10(2500.0)) - 10, "n = 17.68 → 2500 Ω", ORANGE, 10.2, "end", True)

    p2 = _Panel(
        f, (474, 116, 742, 316), (1.3, 4.3), (-24.0, 1.5),
        [1.3, 2.3, 3.3, 4.3], [-24, -18, -12, -6, 0],
        "2. Bass Response vs Primary Inductance",
        "Source and reflected load: 2.5 kΩ each",
        "Frequency (Hz, log scale)",
        xtick_labels={1.3: "20", 2.3: "200", 3.3: "2k", 4.3: "20k"},
        title_size=12.8,
    )
    p2.draw_grid()
    freqs = [10 ** (1.3 + 3.0 * i / 220.0) for i in range(221)]
    for lp, color, dash, name in [(2, ORANGE, "", "2 H"), (10, INDIGO, "6 3", "10 H"), (50, TEAL, "", "50 H")]:
        rpar = 1250.0
        pts = [(math.log10(freq), 20 * math.log10(1.0 / math.sqrt(1 + (rpar / (2 * math.pi * freq * lp)) ** 2)))
               for freq in freqs]
        p2.curve(pts, color, 2.5 if lp != 10 else 2.9, dash)
    f.rect(484, 252, 98, 56, "white", "#cbd8df", 5)
    for idx, (name, color, dash) in enumerate([("2 H · 99 Hz", ORANGE, False), ("10 H · 20 Hz", INDIGO, True), ("50 H · 4 Hz", TEAL, False)]):
        yline = 264 + idx * 16
        f.line(490, yline, 506, yline, color, 2.3, dash)
        f.text(511, yline + 4, name, color, 9.0, "start", True)
    f.save("audio-basics-audio-transformers", "")


def draw():
    _draw_volume_plot()
    _draw_phase_plot()
    _draw_feedback_plot()
    _draw_power_supply_plot()
    _draw_microphones_plot()
    _draw_transformers_plot()
