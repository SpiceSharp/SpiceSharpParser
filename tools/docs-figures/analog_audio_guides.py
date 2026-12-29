"""Four-panel figures for the analog audio signal-chain, filter/EQ and noise guides."""
import math

from koren_guide import _Panel, _halo_text
from plotting import Figure, GRID, INK, MUTED, ORANGE, TEAL

INDIGO = "#4d5e91"
RED = "#a33a3a"

FREQ_TICKS_20_20K = {
    1.3: "20",
    2.0: "100",
    3.0: "1k",
    4.0: "10k",
    4.3: "20k",
}

FREQ_TICKS_10_20K = {
    1.0: "10",
    2.0: "100",
    3.0: "1k",
    4.0: "10k",
    4.3: "20k",
}

FREQ_TICKS_10_100K = {
    1.0: "10",
    2.0: "100",
    3.0: "1k",
    4.0: "10k",
    5.0: "100k",
}


def _clamp(value, low, high):
    return max(low, min(high, value))


def _sum_chain_plot():
    f = Figure(
        "Analog audio signal chain: levels, loading and cable capacitance",
        "Four panels: nominal audio levels in dBu, voltage bridging versus input/output impedance ratio, coupling-capacitor bass corner for 10 kΩ/100 kΩ/1 MΩ inputs, and cable-capacitance treble roll-off versus length for microphone, line and guitar source impedances.",
        630,
    )
    f.text(
        26, 56,
        "Match levels and impedance at every block: sources are tiny, loads should be light, and cables add capacitance.",
        MUTED, 11.2, "start",
    )

    # Panel 1: signal-level ladder
    p1 = _Panel(
        f, (58, 112, 386, 278), (-70.0, 40.0), (0.0, 7.0),
        [-60, -40, -20, 0, 20, 40], [],
        "1. Signal levels from microphone to speaker",
        "Nominal RMS level on the dBu scale (0 dBu = 0.775 V RMS)",
        "Level (dBu): −60 = 0.78 mV · 0 = 0.78 V · +20 = 7.75 V",
        tick_size=9.6, title_size=11.4, sub_size=9.2,
    )
    p1.draw_grid()
    levels = [
        ("Dynamic microphone: −60 dBu (0.78 mV)", -60.0, TEAL),
        ("Guitar pickup (nominal): −30 dBu (25 mV)", -30.0, INDIGO),
        ("Consumer RCA: −10 dBV (−7.8 dBu, 0.32 V)", -7.8, ORANGE),
        ("Pro balanced line: +4 dBu (1.23 V)", 4.0, TEAL),
        ("Speaker amp 10 W (8 Ω): +21 dBu (8.9 V)", 21.2, ORANGE),
        ("Speaker amp 50 W (8 Ω): +28 dBu (20.0 V)", 28.2, RED),
    ]
    for i, (label, level, color) in enumerate(levels):
        row = 6.35 - i * 1.02
        py = p1.fy(row)
        x0 = p1.fx(-70.0)
        xd = p1.fx(level)
        f.rect(f"{x0:.2f}", f"{py - 4:.2f}", f"{xd - x0:.2f}", "8", color, "none", 2)
        f.dot(xd, py, color)
        f.text(p1.x0 + 2, py - 7, label, INK, 7.4, "start", True)

    # Panel 2: voltage bridging
    p2 = _Panel(
        f, (452, 112, 774, 278), (-1.0, 3.0), (-24.0, 2.0),
        [-1, 0, 1, 2, 3], [-24, -18, -12, -6, 0],
        "2. Voltage bridging: keep Z_in ≥ 10 × Z_out",
        "Load voltage relative to the unloaded source voltage",
        "Input impedance / source impedance ratio",
        tick_size=9.6, title_size=11.4, sub_size=9.2,
        xtick_labels={-1: "0.1:1", 0: "1:1", 1: "10:1", 2: "100:1", 3: "1000:1"},
    )
    p2.draw_grid()
    losses = [
        (lf, 20.0 * math.log10((10.0 ** lf) / (1.0 + 10.0 ** lf)))
        for lf in [(-1.0 + 4.0 * i / 160.0) for i in range(161)]
    ]
    p2.curve(losses, TEAL, 2.7)
    p2.hline(-1.0, MUTED, 1.1, "5 4")
    points = [
        (0.0, "1:1 = −6.0 dB", ORANGE, "start", 8.0, 14),
        (1.0, "10:1 = −0.83 dB", TEAL, "middle", 0.0, -10),
        (2.0, "100:1 ≈ 0 dB", TEAL, "middle", 0.0, 20),
    ]
    for lf, label, color, anchor, dx, dy in points:
        value = 20.0 * math.log10((10.0 ** lf) / (1.0 + 10.0 ** lf))
        p2.dot(lf, value, color)
        _halo_text(f, p2.fx(lf) + dx, p2.fy(value) + dy, label, color, 7.8, anchor, True)
    _halo_text(f, p2.fx(2.0), p2.fy(-13.5), "dashed = −1 dB guideline", MUTED, 7.8, "middle", True)

    # Panel 3: input impedance and coupling-capacitor bass corner
    p3 = _Panel(
        f, (58, 362, 386, 522), (1.3, 4.3), (-20.0, 2.0),
        [1.3, 2.0, 3.0, 4.0, 4.3], [-20, -15, -10, -5, 0],
        "3. Input Z + coupling cap = bass corner",
        "Same 100 nF coupling capacitor into 10 kΩ, 100 kΩ and 1 MΩ",
        "Frequency (Hz, log scale)",
        tick_size=9.6, title_size=11.4, sub_size=9.2,
        xtick_labels=FREQ_TICKS_20_20K,
    )
    p3.draw_grid()
    p3.hline(-3.0, MUTED, 1.1, "5 4")
    for zin, fc, color in [
        (10e3, 159.15, ORANGE),
        (100e3, 15.92, TEAL),
        (1e6, 1.59, INDIGO),
    ]:
        curve = []
        for i in range(161):
            lf = 1.3 + 3.0 * i / 160.0
            freq = 10.0 ** lf
            mag = (freq / fc) / math.sqrt(1.0 + (freq / fc) ** 2)
            curve.append((lf, 20.0 * math.log10(mag)))
        p3.curve(curve, color, 2.4, "" if zin != 100e3 else "7 4")
    legend_x = p3.fx(2.28)
    for idx, (label, color) in enumerate([
        ("Z_in = 10 kΩ · f_c = 159 Hz", ORANGE),
        ("Z_in = 100 kΩ · f_c = 15.9 Hz", TEAL),
        ("Z_in = 1 MΩ · f_c = 1.6 Hz", INDIGO),
    ]):
        ly = p3.fy(-11.5 - idx * 3.0)
        f.line(legend_x, ly, legend_x + 18, ly, color, 2.6, idx == 1)
        f.text(legend_x + 23, ly + 3, label, color, 7.6, "start", True)
    p3.dot(1.3 + 3.0 * (math.log10(159.15) - 1.3) / 3.0, -3.0, ORANGE)
    _halo_text(f, p3.fx(4.22), p3.fy(-3.0) + 11, "−3 dB", MUTED, 7.8, "end", True)

    # Panel 4: cable capacitance treble roll-off
    p4 = _Panel(
        f, (452, 362, 774, 522), (0.0, 50.0), (3.0, 6.5),
        [0, 10, 20, 30, 40, 50], [3, 4, 5, 6],
        "4. Cable capacitance steals treble",
        "100 pF/m cable: cutoff frequency falls as length × source impedance rises",
        "Cable length (m)",
        tick_size=9.6, title_size=11.4, sub_size=9.2,
        ytick_labels={3: "1k", 4: "10k", 5: "100k", 6: "1M"},
    )
    p4.draw_grid()
    p4.hline(math.log10(20000.0), ORANGE, 1.3, "5 4")
    _halo_text(f, p4.fx(2.5), p4.fy(math.log10(20000.0)) + 12, "20 kHz", ORANGE, 7.8, "start", True)
    for rsrc, color, label, label_x in [
        (150.0, TEAL, "mic 150 Ω", 42.0),
        (1000.0, ORANGE, "line 1 kΩ", 25.0),
        (10000.0, INDIGO, "guitar 10 kΩ", 40.0),
    ]:
        curve = []
        for i in range(151):
            length = 50.0 * i / 150.0
            c = 100e-12 * length
            fc = 1.0 / (2.0 * math.pi * rsrc * c) if length > 0 else 1e12
            curve.append((length, _clamp(math.log10(fc), 3.0, 6.5)))
        p4.curve(curve, color, 2.4, "" if rsrc != 1000.0 else "7 4")
        lf_at = math.log10(1.0 / (2.0 * math.pi * rsrc * 100e-12 * label_x))
        _halo_text(f, p4.fx(label_x), p4.fy(_clamp(lf_at, 3.0, 6.5)) - 8, label, color, 7.8, "middle", True)

    cross_length = 1.0 / (2.0 * math.pi * 10000.0 * 20000.0 * 100e-12)
    p4.dot(cross_length, math.log10(20000.0), INDIGO)
    _halo_text(f, p4.fx(9.0), p4.fy(3.32),
               "10 kΩ + 100 pF/m hits 20 kHz at ~8 m", INK, 7.6, "start", True)

    f.rect(58, 580, 716, 28, "#edf6f7", GRID, 6)
    f.text(416, 598,
           "Rule of thumb: source Z low, load Z high (≥ 10×), coupling cap large enough for the lowest bass note.",
           INK, 9.0, "middle", bold=True)

    f.save("audio-signal-chain-levels", "")


def _filter_eq_plot():
    f = Figure(
        "Audio filters and tone controls: shapes, Q, shelves and crossover phase",
        "Four panels: low-pass/high-pass/band-pass/notch magnitude curves, second-order low-pass resonance versus Q, Baxandall-style bass and treble boost/cut shelves, and a 2.5 kHz two-way crossover showing flat in-phase sum versus a deep reversed-polarity null.",
        630,
    )
    f.text(
        26, 56,
        "A filter is a frequency-dependent voltage divider. Its shape is set by corner frequency, slope, Q and phase.",
        MUTED, 11.2, "start",
    )

    # Panel 1: four filter shapes
    p1 = _Panel(
        f, (58, 108, 386, 278), (1.3, 4.3), (-30.0, 4.0),
        [1.3, 2.0, 3.0, 4.0, 4.3], [-30, -24, -18, -12, -6, 0],
        "1. Four filter shapes (1 kHz corner)",
        "Low-pass, high-pass, band-pass (Q = 2) and notch (Q = 3)",
        "Frequency (Hz, log scale)",
        tick_size=9.6, title_size=11.4, sub_size=9.2,
        xtick_labels=FREQ_TICKS_20_20K,
    )
    p1.draw_grid()
    lfs = [1.3 + 3.0 * i / 180.0 for i in range(181)]
    f0 = 1000.0
    lp, hp, bp, notch = [], [], [], []
    for lf in lfs:
        freq = 10.0 ** lf
        x = freq / f0
        lp.append((lf, _clamp(-10.0 * math.log10(1.0 + x * x), -30.0, 4.0)))
        hp.append((lf, _clamp(20.0 * math.log10(x / math.sqrt(1.0 + x * x)), -30.0, 4.0)))
        bp.append((lf, _clamp(-10.0 * math.log10(1.0 + (2.0 * (x - 1.0 / x)) ** 2), -30.0, 4.0)))
        num = abs(1.0 - x * x)
        den = math.sqrt((1.0 - x * x) ** 2 + (x / 3.0) ** 2)
        notch.append((lf, _clamp(20.0 * math.log10(max(num / den, 1e-6)), -30.0, 4.0)))
    p1.curve(lp, TEAL, 2.4)
    p1.curve(hp, ORANGE, 2.4, "7 4")
    p1.curve(bp, INDIGO, 2.2)
    p1.curve(notch, RED, 2.4)
    _halo_text(f, p1.fx(3.9), p1.fy(-3.0), "LP", TEAL, 7.8, "start", True)
    _halo_text(f, p1.fx(1.35), p1.fy(-3.0), "HP", ORANGE, 7.8, "start", True)
    _halo_text(f, p1.fx(2.75), p1.fy(0.8), "BP", INDIGO, 7.8, "middle", True)
    _halo_text(f, p1.fx(3.12), p1.fy(-26.5), "notch", RED, 7.6, "start", True)

    # Panel 2: Q resonance
    p2 = _Panel(
        f, (452, 108, 774, 278), (2.3, 4.0), (-30.0, 18.0),
        [2.3, 3.0, 4.0], [-30, -20, -10, 0, 10],
        "2. Q sets resonance and peak height",
        "Second-order low-pass at 1 kHz: Q = 0.5, 0.707, 2 and 5",
        "Frequency (Hz, log scale)",
        tick_size=9.6, title_size=11.4, sub_size=9.2,
        xtick_labels={2.3: "200", 3.0: "1k", 4.0: "10k"},
    )
    p2.draw_grid()
    p2.hline(0.0, MUTED, 1.0, "5 4")
    q_specs = [
        (0.5, TEAL, "Q = 0.5 (critically damped)"),
        (0.707, "#177a4f", "Q = 0.707 (Butterworth)"),
        (2.0, ORANGE, "Q = 2 (+6.3 dB peak)"),
        (5.0, INDIGO, "Q = 5 (+14 dB peak)"),
    ]
    for q, color, label in q_specs:
        curve = []
        for i in range(181):
            lf = 2.3 + 1.7 * i / 180.0
            x = (10.0 ** lf) / 1000.0
            mag = 1.0 / math.sqrt((1.0 - x * x) ** 2 + (x / q) ** 2)
            curve.append((lf, _clamp(20.0 * math.log10(mag), -30.0, 18.0)))
        p2.curve(curve, color, 2.4)
    legend_x = p2.fx(2.36)
    for idx, (_, color, label) in enumerate(q_specs):
        ly = p2.fy(-17.5 - idx * 3.2)
        f.line(legend_x, ly, legend_x + 16, ly, color, 2.5)
        f.text(legend_x + 21, ly + 3, label, color, 7.4, "start", True)
    _halo_text(f, p2.fx(3.17), p2.fy(15.3), "Q=5: +14 dB peak", INDIGO, 7.2, "start", True)
    _halo_text(f, p2.fx(3.17), p2.fy(8.8), "Q=2: +6.3 dB peak", ORANGE, 7.2, "start", True)

    # Panel 3: Baxandall shelves
    p3 = _Panel(
        f, (58, 362, 386, 522), (1.3, 4.3), (-14.0, 14.0),
        [1.3, 2.0, 3.0, 4.0, 4.3], [-12, -6, 0, 6, 12],
        "3. Bass and treble shelves (boost / cut)",
        "Baxandall-style ±12 dB shelves around the flat 0 dB midpoint",
        "Frequency (Hz, log scale)",
        tick_size=9.6, title_size=11.4, sub_size=9.2,
        xtick_labels=FREQ_TICKS_20_20K,
    )
    p3.draw_grid()
    p3.hline(0.0, MUTED, 1.0, "5 4")
    bass_up, bass_dn, treb_up, treb_dn = [], [], [], []
    for lf in lfs:
        freq = 10.0 ** lf
        b = 12.0 / (1.0 + (freq / 100.0) ** 2)
        t = 12.0 * (freq / 10000.0) ** 2 / (1.0 + (freq / 10000.0) ** 2)
        bass_up.append((lf, b))
        bass_dn.append((lf, -b))
        treb_up.append((lf, t))
        treb_dn.append((lf, -t))
    p3.curve(bass_up, TEAL, 2.4)
    p3.curve(bass_dn, TEAL, 2.2, "7 4")
    p3.curve(treb_up, ORANGE, 2.4)
    p3.curve(treb_dn, ORANGE, 2.2, "7 4")
    _halo_text(f, p3.fx(1.45), p3.fy(12.0) - 7, "bass boost", TEAL, 7.7, "start", True)
    _halo_text(f, p3.fx(1.45), p3.fy(-12.0) + 11, "bass cut", TEAL, 7.7, "start", True)
    _halo_text(f, p3.fx(4.15), p3.fy(12.0) - 7, "treble boost", ORANGE, 7.7, "end", True)
    _halo_text(f, p3.fx(4.15), p3.fy(-12.0) + 11, "treble cut", ORANGE, 7.7, "end", True)

    # Panel 4: crossover sum and phase/polarity
    p4 = _Panel(
        f, (452, 362, 774, 522), (1.3, 4.3), (-40.0, 8.0),
        [1.3, 2.0, 3.0, 4.0, 4.3], [-40, -30, -20, -10, 0],
        "4. 2-way crossover: polarity decides the sum",
        "2.5 kHz 12 dB/oct low-pass + high-pass; flat sum vs wrong-polarity null",
        "Frequency (Hz, log scale)",
        tick_size=9.6, title_size=11.4, sub_size=9.2,
        xtick_labels=FREQ_TICKS_20_20K,
    )
    p4.draw_grid()
    fc = 2500.0
    lpc, hpc, sumc, revc = [], [], [], []
    for lf in lfs:
        freq = 10.0 ** lf
        x = freq / fc
        lp_mag = 1.0 / (1.0 + x * x)
        hp_mag = x * x / (1.0 + x * x)
        lpc.append((lf, _clamp(20.0 * math.log10(lp_mag), -40.0, 8.0)))
        hpc.append((lf, _clamp(20.0 * math.log10(hp_mag), -40.0, 8.0)))
        sumc.append((lf, 0.0))
        rev_mag = abs((1.0 - x * x) / (1.0 + x * x))
        revc.append((lf, _clamp(20.0 * math.log10(max(rev_mag, 1e-3)), -40.0, 8.0)))
    p4.curve(lpc, TEAL, 2.4)
    p4.curve(hpc, ORANGE, 2.4, "7 4")
    p4.curve(sumc, "#177a4f", 2.6)
    p4.curve(revc, RED, 2.4, "3 3")
    p4.vline(math.log10(fc), MUTED, 1.1, "4 4")
    _halo_text(f, p4.fx(math.log10(fc)) + 5, p4.fy(6.0), "2.5 kHz", MUTED, 7.8, "start", True)
    _halo_text(f, p4.fx(1.45), p4.fy(-4.0), "LP", TEAL, 7.8, "start", True)
    _halo_text(f, p4.fx(4.15), p4.fy(-4.0), "HP", ORANGE, 7.8, "end", True)
    _halo_text(f, p4.fx(3.75), p4.fy(1.4), "in-phase sum ≈ flat", "#177a4f", 7.6, "start", True)
    _halo_text(f, p4.fx(3.32), p4.fy(-32.0), "wrong polarity", RED, 7.4, "end", True)
    _halo_text(f, p4.fx(3.32), p4.fy(-36.5), "→ deep null", RED, 7.4, "end", True)

    f.rect(58, 580, 716, 28, "#edf6f7", GRID, 6)
    f.text(416, 598,
           "Corner sets where; order sets slope (6/12/18/24 dB per octave); Q sets resonance; phase sets whether drivers add or cancel.",
           INK, 8.9, "middle", bold=True)

    f.save("audio-filters-eq", "")


def _noise_distortion_plot():
    f = Figure(
        "Audio noise & distortion: spectra, SINAD & symptoms",
        "Four panels: conceptual noise spectrum with 50/60 Hz hum, 100/120 Hz ripple spikes and broadband hiss; harmonic spectra for clean, soft and hard clipping; SINAD versus signal level with noise-limited and clipping-limited regions; and a diagnostic frequency map of hum, ripple, switching whine, hiss and crackle.",
        630,
    )
    f.text(
        26, 56,
        "Noise is everything that is not the signal; distortion is the signal changing shape. Measure both, then trace the source.",
        MUTED, 11.2, "start",
    )

    # Panel 1: noise spectrum
    p1 = _Panel(
        f, (58, 108, 386, 278), (1.0, 4.3), (-100.0, -20.0),
        [1.0, 2.0, 3.0, 4.0, 4.3], [-100, -80, -60, -40, -20],
        "1. Noise spectrum: hum spikes over a hiss floor",
        "50/60 Hz hum, 100/120 Hz ripple harmonics and broadband floor",
        "Frequency (Hz, log scale)",
        tick_size=9.6, title_size=11.4, sub_size=9.2,
        xtick_labels=FREQ_TICKS_10_20K,
    )
    p1.draw_grid()
    floor = []
    for i in range(181):
        lf = 1.0 + 3.3 * i / 180.0
        freq = 10.0 ** lf
        flicker = -94.0 + 22.0 * math.log10(100.0 / freq)
        floor.append((lf, _clamp(max(-92.0, flicker), -100.0, -20.0)))
    p1.curve(floor, TEAL, 2.3)
    for freq, peak, color in [
        (50.0, -42.0, ORANGE), (60.0, -48.0, ORANGE),
        (100.0, -38.0, RED), (120.0, -43.0, RED),
        (150.0, -56.0, RED), (180.0, -60.0, RED),
        (200.0, -64.0, RED), (300.0, -70.0, RED),
    ]:
        lf = math.log10(freq)
        if 1.0 <= lf <= 4.3:
            f.line(p1.fx(lf), p1.fy(-92.0), p1.fx(lf), p1.fy(peak), color, 2.1)
            p1.dot(lf, peak, color)
    _halo_text(f, p1.fx(math.log10(50.0)) - 5, p1.fy(-42.0) - 8, "50/60 Hz hum", ORANGE, 7.7, "end", True)
    _halo_text(f, p1.fx(math.log10(100.0)) + 4, p1.fy(-38.0) - 12, "100/120 Hz ripple + harmonics", RED, 7.4, "start", True)
    _halo_text(f, p1.fx(1.06), p1.fy(-72.0), "1/f rise", TEAL, 7.6, "start", True)
    _halo_text(f, p1.fx(4.25), p1.fy(-92.0) - 8, "broadband hiss floor", TEAL, 7.7, "end", True)

    # Panel 2: harmonic distortion bars
    p2 = _Panel(
        f, (452, 108, 774, 278), (0.4, 7.6), (-80.0, 18.0),
        [1, 2, 3, 4, 5, 6, 7], [-80, -60, -40, -20, 0],
        "2. Harmonic recipe: clean vs soft vs hard clipping",
        "Harmonic level relative to the 1 kHz fundamental (dB)",
        "Harmonic of 1 kHz fundamental",
        tick_size=9.6, title_size=11.4, sub_size=9.2,
        xtick_labels={1: "H1", 2: "H2", 3: "H3", 4: "H4", 5: "H5", 6: "H6", 7: "H7"},
    )
    p2.draw_grid()
    clean = [0.0, -76.0, -82.0, -88.0, -90.0, -94.0, -96.0]
    soft = [0.0, -20.0, -28.0, -38.0, -48.0, -57.0, -64.0]
    hard = [0.0, -58.0, -10.0, -54.0, -16.0, -60.0, -22.0]
    group_colors = [TEAL, ORANGE, RED]
    bar_w = 5.4
    for h in range(1, 8):
        cx = p2.fx(float(h))
        for idx, values in enumerate([clean, soft, hard]):
            x = cx - (1.5 * (bar_w + 1.8)) + idx * (bar_w + 1.8)
            y_top = p2.fy(values[h - 1])
            y_bottom = p2.fy(-80.0)
            f.rect(f"{x:.2f}", f"{y_top:.2f}", f"{bar_w:.2f}", f"{max(1.0, y_bottom - y_top):.2f}",
                   group_colors[idx], "none", 1.2)
    # Legend above the 0 dB ceiling of the bar chart
    legend_y = p2.y0 + 7
    for idx, (label, color) in enumerate([("clean", TEAL), ("soft/asymmetric", ORANGE), ("hard/symmetric", RED)]):
        lx = p2.x0 + 6 + idx * 88
        f.rect(f"{lx:.2f}", f"{legend_y:.2f}", "8", "8", color, "none", 1)
        f.text(lx + 12, legend_y + 7.5, label, INK, 7.1, "start", True)

    # Panel 3: SINAD vs level
    p3 = _Panel(
        f, (58, 362, 386, 522), (-60.0, 0.0), (40.0, 100.0),
        [-60, -50, -40, -30, -20, -10, 0], [40, 50, 60, 70, 80, 90, 100],
        "3. SINAD vs. signal level: find the sweet spot",
        "Noise dominates low levels; clipping distortion dominates near 0 dBFS",
        "Signal level vs. clipping (dBFS)",
        tick_size=9.6, title_size=11.4, sub_size=9.2,
    )
    p3.shade_x(-60.0, -25.0, "#edf6f7", "noise-limited", 0.86)
    p3.shade_x(-25.0, -4.0, "#f1f8f0", "sweet spot", 0.86)
    p3.shade_x(-4.0, 0.0, "#fde8dc")
    p3.draw_grid()
    sinad_curve = []
    for i in range(181):
        level = -60.0 + 60.0 * i / 180.0
        snr_db = level + 100.0  # -100 dBFS noise floor
        dist_db = -95.0 + 55.0 / (1.0 + math.exp(-(level + 4.0) / 2.0))
        combined = -10.0 * math.log10(10.0 ** (-snr_db / 10.0) + 10.0 ** (dist_db / 10.0))
        sinad_curve.append((level, _clamp(combined, 40.0, 100.0)))
    p3.curve(sinad_curve, TEAL, 2.7)
    _halo_text(f, p3.fx(-0.8), p3.fy(94.5), "clip", ORANGE, 7.6, "end", True)
    sweet_peak = max((pt for pt in sinad_curve if -25 <= pt[0] <= -4), key=lambda pt: pt[1])
    p3.dot(sweet_peak[0], sweet_peak[1], ORANGE)
    _halo_text(f, p3.fx(-14.5), p3.fy(52.0),
               f"peak ≈ {sweet_peak[1]:.0f} dB @ {sweet_peak[0]:.0f} dBFS", ORANGE, 7.2, "middle", True)

    # Panel 4: diagnostic frequency map
    p4 = _Panel(
        f, (452, 362, 774, 522), (1.0, 5.0), (0.0, 5.0),
        [1, 2, 3, 4, 5], [],
        "4. Symptom fingerprints across the audio band",
        "Where to look first when you hear hum, buzz, whine, hiss or crackle",
        "Frequency (Hz, log scale)",
        tick_size=9.6, title_size=11.4, sub_size=9.2,
        xtick_labels=FREQ_TICKS_10_100K,
    )
    p4.draw_grid()
    rows = [
        (4.5, "Mains hum: 50/60 Hz + low harmonics", ORANGE),
        (3.5, "Rectified ripple: 100/120 Hz + harmonics", RED),
        (2.5, "SMPS / digital whine: 1–20 kHz + products", INDIGO),
        (1.5, "Thermal / amplifier hiss: broadband 20 Hz–20 kHz", TEAL),
        (0.5, "Crackle / intermittent pops: random, broadband", MUTED),
    ]
    for row_y, label, color in rows:
        py = p4.fy(row_y)
        f.text(p4.x0 + 2, py - 10, label, INK, 7.4, "start", True)
    def row_tick(lf, row_y, color, width=1.9):
        y_top = p4.fy(row_y) + 1
        y_bottom = p4.fy(row_y) + 8
        f.line(p4.fx(lf), y_top, p4.fx(lf), y_bottom, color, width)
    # Row 1: 50/60 Hz and low harmonics
    for freq in [50, 60, 100, 120, 150, 180, 200, 240, 300, 360]:
        row_tick(math.log10(freq), 4.5, ORANGE, 2.0)
    # Row 2: 100/120 Hz ripple
    for freq in [100, 120, 200, 240, 300, 360]:
        row_tick(math.log10(freq), 3.5, RED, 2.0)
    # Row 3: SMPS hash band and products
    for i in range(70):
        lf = 3.0 + 1.3 * i / 69.0
        row_tick(lf, 2.5, INDIGO, 1.2)
    # Row 4: broadband hiss line across 20 Hz - 20 kHz
    f.line(p4.fx(1.3), p4.fy(1.5) + 5, p4.fx(4.3), p4.fy(1.5) + 5, TEAL, 2.5)
    # Row 5: crackle spikes
    for lf in [1.25, 1.55, 2.1, 2.6, 2.85, 3.3, 3.65, 4.05, 4.35]:
        row_tick(lf, 0.5, MUTED, 1.8)

    f.rect(58, 580, 716, 28, "#edf6f7", GRID, 6)
    f.text(416, 598,
           "Trace by symptom: short the input, isolate stages, check grounding, inspect supply ripple, then measure THD/SINAD.",
           INK, 9.0, "middle", bold=True)

    f.save("audio-noise-distortion", "")


def draw():
    _sum_chain_plot()
    _filter_eq_plot()
    _noise_distortion_plot()


if __name__ == "__main__":
    draw()
