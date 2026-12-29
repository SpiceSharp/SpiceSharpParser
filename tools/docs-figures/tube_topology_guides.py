"""Closed-form and SPICE-verified figures for the Easy Tube Amp & Preamp Topology guides.

Every plotted value comes directly from the runnable SPICE netlists inside the
matching articles (verified by TubeTopologyGuidesTests), keeping the figures
dependency-free, deterministic, and 100% synchronized with simulation results.
"""
import math

from koren_guide import _Panel, _halo_text
from plotting import Figure, INK, MUTED, ORANGE, TEAL
from schematic_primitives import INDIGO, TINT_SLATE, TINT_TEAL


def _load_ticks():
    return [math.log10(600), math.log10(2000), math.log10(10000), math.log10(1_000_000)]


def _load_labels():
    return {
        math.log10(600): "600 Ω",
        math.log10(2000): "2 kΩ",
        math.log10(10000): "10 kΩ",
        math.log10(1_000_000): "1 MΩ",
    }


def _draw_cathode_follower_plot():
    f = Figure(
        "Cathode Follower vs Common-Cathode: Gain Into Real Loads",
        "Two panels compare a self-biased ECC88 cathode follower with an ECC88 common-cathode stage driving 1 MOhm, 10 kOhm, 2 kOhm and 600 Ohm loads from a 1 V AC input at 1 kHz.",
        382,
    )
    f.text(
        26, 57,
        "A cathode follower has no voltage gain, but it holds 0.82× into a 600 Ω load while a gain stage collapses 5.1×.",
        MUTED, 12.0, "start",
    )

    loads = [1_000_000.0, 10_000.0, 2_000.0, 600.0]
    cf = [0.958041, 0.948244, 0.910620, 0.816162]
    cc = [22.7033, 18.2373, 10.1612, 4.43409]

    p1 = _Panel(
        f, (78, 116, 372, 316), (math.log10(500), 6.1), (0.0, 1.05),
        _load_ticks(), [0, 0.25, 0.5, 0.75, 1.0],
        "1. Self-Biased Cathode Follower (ECC88)",
        "Gain stays between 0.82 and 0.96 (Z_out ≈ 108 Ω)",
        "Load resistance (log scale)",
        xtick_labels=_load_labels(),
    )
    p1.draw_grid()
    p1.curve([(math.log10(r), g) for r, g in zip(loads, cf)], TEAL, 2.8)
    for r, g in zip(loads, cf):
        p1.dot(math.log10(r), g, TEAL)
    _halo_text(f, p1.fx(math.log10(600)) + 8, p1.fy(0.816) + 15, "0.82", TEAL, 10.2, "start", True)
    _halo_text(f, p1.fx(math.log10(1_000_000)) - 8, p1.fy(0.958) - 10, "0.96", TEAL, 10.2, "end", True)

    p2 = _Panel(
        f, (474, 116, 742, 316), (math.log10(500), 6.1), (0.0, 25.0),
        _load_ticks(), [0, 5, 10, 15, 20, 25],
        "2. Common-Cathode Gain Stage (ECC88)",
        "A 600 Ω load cuts gain from 22.7 to 4.43",
        "Load resistance (log scale)",
        xtick_labels=_load_labels(),
    )
    p2.draw_grid()
    p2.curve([(math.log10(r), g) for r, g in zip(loads, cc)], ORANGE, 2.8)
    for r, g in zip(loads, cc):
        p2.dot(math.log10(r), g, ORANGE)
    _halo_text(f, p2.fx(math.log10(600)) + 8, p2.fy(4.43) + 16, "4.43", ORANGE, 10.2, "start", True)
    _halo_text(f, p2.fx(math.log10(1_000_000)) - 8, p2.fy(22.70) - 10, "22.7", ORANGE, 10.2, "end", True)
    f.save("tube-topology-cathode-follower", "")


def _draw_direct_coupled_preamp_plot():
    f = Figure(
        "Direct-Coupled ECC83 Preamp: Buffering and Active Loading",
        "Grouped bars compare an unbuffered ECC83 common-cathode stage, the same stage with a direct-coupled ECC83 cathode follower, and an active-loaded CCS version with a cathode follower, all driving 1 MOhm, 10 kOhm and 2 kOhm loads at 1 kHz.",
        390,
    )
    f.text(
        26, 57,
        "Buffering protects gain into heavy loads; a current-source plate load unlocks ECC83's full μ ≈ 100×.",
        MUTED, 11.6, "start",
    )

    series = [
        ("Common-cathode alone", [59.9223, 12.7592, 3.05238], ORANGE),
        ("CC + direct-coupled CF", [61.1785, 58.1377, 48.4141], TEAL),
        ("Active CCS load + CF", [100.462, 95.4297, 79.3650], INDIGO),
    ]

    f.line(86, 76, 116, 76, ORANGE, 3)
    f.text(122, 81, "Unbuffered CC", ORANGE, 11.4, "start", True)
    f.line(260, 76, 290, 76, TEAL, 3)
    f.text(296, 81, "CC + Direct-Coupled CF", TEAL, 11.4, "start", True)
    f.line(486, 76, 516, 76, INDIGO, 3)
    f.text(522, 81, "Active CCS Load + CF", INDIGO, 11.4, "start", True)

    p = _Panel(
        f, (80, 118, 738, 318), (0.0, 3.0), (0.0, 112.0),
        [0.5, 1.5, 2.5], [0, 20, 40, 60, 80, 100],
        "", "", "Voltage gain at 1 kHz (V_out / V_in)",
        xtick_labels={0.5: "1 MΩ load", 1.5: "10 kΩ load", 2.5: "2 kΩ load"},
    )
    p.draw_grid()
    for group_index in range(3):
        center = 0.5 + group_index
        for series_index, (_, values, color) in enumerate(series):
            x0 = center - 0.39 + series_index * 0.27
            x1 = x0 + 0.23
            y = values[group_index]
            f.rect(f"{p.fx(x0):.2f}", f"{p.fy(y):.2f}", f"{p.fx(x1) - p.fx(x0):.2f}",
                   f"{p.fy(0) - p.fy(y):.2f}", color, radius=2)
            _halo_text(f, p.fx((x0 + x1) / 2), p.fy(y) - 7, f"{y:.1f}", color, 9.2, "middle", True)
    f.rect(26, 354, 748, 28, TINT_SLATE, "#b7c7d1", 6)
    f.text(400, 372, "An ideal SPICE current source shows the theoretical ceiling; a real pentode or transistor CCS has finite impedance and voltage compliance.",
           INK, 9.0, "middle", True)
    f.save("tube-topology-direct-coupled-preamp", "")


def _draw_cascode_ground_grid_plot():
    f = Figure(
        "Cascode and Grounded-Grid Stages Hold Gain at High Frequency",
        "Frequency response of an ECC88 common-cathode stage, a two-triode ECC88 cascode driven from a 100 kOhm source, and an ECC88 grounded-grid stage driven from a 50 Ohm source, all with 10 kOhm plate loads.",
        382,
    )
    f.text(
        26, 57,
        "With a 100 kΩ source, common-cathode Miller loss arrives early; cascode holds 70× at 100 kHz.",
        MUTED, 11.6, "start",
    )
    f.line(74, 76, 104, 76, ORANGE, 3)
    f.text(110, 81, "Common-cathode (100 kΩ src)", ORANGE, 10.8, "start", True)
    f.line(324, 76, 354, 76, INDIGO, 3)
    f.text(360, 81, "Cascode (100 kΩ src)", INDIGO, 10.8, "start", True)
    f.line(528, 76, 558, 76, TEAL, 3)
    f.text(564, 81, "Grounded-grid (50 Ω src)", TEAL, 10.8, "start", True)

    p = _Panel(
        f, (78, 116, 738, 316), (3.0, 7.0), (0.0, 90.0),
        [3, 4, 5, 6, 7], [0, 15, 30, 45, 60, 75, 90],
        "", "",
        "Frequency (Hz, log scale)",
        xtick_labels={3: "1k", 4: "10k", 5: "100k", 6: "1M", 7: "10M"},
    )
    p.draw_grid()
    freqs = [1e3, 1e4, 1e5, 1e6, 1e7]
    cc = [22.7066, 22.1358, 9.06335, 0.987493, 0.0986834]
    cascode = [80.1159, 79.9903, 69.7541, 13.9318, 1.16954]
    gg = [17.3867, 17.4438, 17.4442, 17.4182, 15.2933]
    for values, color, dash in [(cc, ORANGE, ""), (cascode, INDIGO, ""), (gg, TEAL, "6 3")]:
        p.curve([(math.log10(freq), gain) for freq, gain in zip(freqs, values)], color, 2.8, dash)
        for freq, gain in zip(freqs, values):
            p.dot(math.log10(freq), gain, color, r=3.6)
    _halo_text(f, p.fx(4.0), p.fy(82.5), "cascode: 80.1× → 69.8× @ 100 kHz", INDIGO, 10.2, "start", True)
    _halo_text(f, p.fx(3.10), p.fy(8.0), "grounded-grid: flat 17.4× to 1 MHz", TEAL, 10.2, "start", True)
    _halo_text(f, p.fx(3.10), p.fy(34.0), "common-cathode: 9.1× @ 100 kHz", ORANGE, 10.2, "start", True)
    f.save("tube-topology-cascode-ground-grid", "")


def _draw_choke_parafeed_plot():
    f = Figure(
        "Choke Loading and Parafeed: More Gain, More Headroom, Transformer Output",
        "Left panel compares ECC88 frequency response with a 10 kOhm plate resistor, an undamped 100 H plate choke, and a choke damped with 100 kOhm. Right panel shows a 2.5:1 parafeed output transformer driving 600 Ohm with the same 100 H plate choke.",
        392,
    )
    f.text(
        26, 57,
        "A plate choke drops only ~0.8 V DC (Vp = 149.2 V vs 77.7 V), boosting both midband gain and available voltage swing.",
        MUTED, 11.8, "start",
    )

    freqs = [20, 100, 1000, 20000]
    resistor = [21.9631, 22.0512, 22.0549, 22.0549]
    choke = [25.3955, 25.9502, 25.9727, 25.9729]
    damped = [24.4240, 24.9233, 24.9435, 24.9437]

    p1 = _Panel(
        f, (78, 116, 380, 326), (math.log10(20), math.log10(20000)), (18.0, 28.0),
        [math.log10(20), math.log10(100), math.log10(1000), math.log10(10000), math.log10(20000)],
        [18, 20, 22, 24, 26, 28],
        "1. Resistor vs Plate Choke (100 kΩ load)",
        "10 kΩ resistor · 100 H choke · 100 kΩ damping",
        "Frequency (Hz, log scale)",
        xtick_labels={math.log10(20): "20", math.log10(100): "100", math.log10(1000): "1k", math.log10(10000): "10k", math.log10(20000): "20k"},
        title_size=12.6,
    )
    p1.draw_grid()
    for values, color, dash in [(resistor, ORANGE, ""), (damped, INDIGO, "6 3"), (choke, TEAL, "")]:
        p1.curve([(math.log10(freq), gain) for freq, gain in zip(freqs, values)], color, 2.6, dash)
        for freq, gain in zip(freqs, values):
            p1.dot(math.log10(freq), gain, color, r=3.2)
    f.rect(92, 266, 204, 48, "white", "#cbd8df", 5)
    for idx, (name, color, dash) in enumerate([
        ("100 H choke (26.0×, Vp=149 V)", TEAL, False),
        ("Choke + 100 kΩ damp (24.9×)", INDIGO, True),
        ("10 kΩ resistor (22.1×, Vp=78 V)", ORANGE, False),
    ]):
        yline = 278 + idx * 15
        f.line(100, yline, 120, yline, color, 2.3, dash)
        f.text(126, yline + 4, name, color, 9.0, "start", True)

    p2 = _Panel(
        f, (480, 116, 742, 326), (math.log10(20), math.log10(20000)), (0.0, 6.0),
        [math.log10(20), math.log10(100), math.log10(1000), math.log10(10000), math.log10(20000)],
        [0, 1, 2, 3, 4, 5, 6],
        "2. Parafeed Output Into 600 Ω",
        "1 V AC in · 2.5:1 OPT (12.5 H/2 H) · 0 V DC out",
        "Frequency (Hz, log scale)",
        xtick_labels={math.log10(20): "20", math.log10(100): "100", math.log10(1000): "1k", math.log10(10000): "10k", math.log10(20000): "20k"},
        title_size=12.6,
    )
    p2.draw_grid()
    p2_freqs = [20, 100, 1000, 20000]
    p2_values = [3.10906, 4.88311, 5.04348, 5.03029]
    p2.curve([(math.log10(freq), value) for freq, value in zip(p2_freqs, p2_values)], TEAL, 2.8)
    for freq, value in zip(p2_freqs, p2_values):
        p2.dot(math.log10(freq), value, TEAL)
    _halo_text(f, p2.fx(math.log10(20)) + 8, p2.fy(3.11) + 16, "3.11 V", TEAL, 10.0, "start", True)
    _halo_text(f, p2.fx(math.log10(1000)), p2.fy(5.04) - 11, "5.04 V midband", TEAL, 10.0, "middle", True)
    _halo_text(f, p2.fx(math.log10(20000)) - 6, p2.fy(5.03) + 16, "5.03 V", TEAL, 10.0, "end", True)
    f.save("tube-topology-choke-parafeed", "")


def _draw_paraphase_plot():
    f = Figure(
        "Paraphase Phase Splitter: Trim Balance and 180° Outputs",
        "Left panel shows output A and B magnitudes for a 1 V AC input at 1 kHz with 14, 14.9 and 16 kOhm balance resistors. Right panel shows the two normalized outputs 180 degrees apart at the 14.9 kOhm balance point.",
        382,
    )
    f.text(
        26, 57,
        "V1 inverts the signal; V2 inverts a tapped slice back to 0°. One resistor trims them within 0.1%.",
        MUTED, 11.6, "start",
    )

    p1 = _Panel(
        f, (78, 120, 372, 316), (math.log10(13800), math.log10(16300)), (55.0, 74.0),
        [math.log10(14000), math.log10(14900), math.log10(16000)], [55, 60, 65, 70],
        "1. Balance Trim (1 kHz)",
        "ECC83, 150 kΩ plate loads, 1 MΩ top divider",
        "Divider resistor R_bot to ground",
        xtick_labels={math.log10(14000): "14 kΩ", math.log10(14900): "14.9 kΩ", math.log10(16000): "16 kΩ"},
        title_size=13.0,
    )
    p1.draw_grid()
    rdivs = [14000, 14900, 16000]
    a_values = [64.9560, 64.9586, 64.9618]
    b_values = [61.0346, 64.9028, 69.6217]
    p1.curve([(math.log10(r), v) for r, v in zip(rdivs, a_values)], ORANGE, 2.7)
    p1.curve([(math.log10(r), v) for r, v in zip(rdivs, b_values)], TEAL, 2.9)
    for r, a, b in zip(rdivs, a_values, b_values):
        p1.dot(math.log10(r), a, ORANGE, r=4.0)
        p1.dot(math.log10(r), b, TEAL, r=4.0)
    _halo_text(f, p1.fx(math.log10(14000)) + 8, p1.fy(66.2), "Out A (65.0×)", ORANGE, 9.8, "start", True)
    _halo_text(f, p1.fx(math.log10(16000)) - 6, p1.fy(71.2), "Out B (69.6×)", TEAL, 9.8, "end", True)
    p1.vline(math.log10(14900), MUTED, 1.4, "4 3")
    _halo_text(f, p1.fx(math.log10(14900)) + 6, p1.fy(58.5), "14.9 kΩ: 0.09% err", INDIGO, 9.6, "start", True)

    p2 = _Panel(
        f, (474, 120, 742, 316), (0.0, 1.0), (-1.25, 1.25),
        [0, 0.25, 0.5, 0.75, 1.0], [-1, 0, 1],
        "2. Outputs at the Balance Point",
        "Normalized waves: Out A = −180.0°, Out B = −0.6°",
        "One 1 kHz period",
        xtick_labels={0: "0", 0.25: "T/4", 0.5: "T/2", 0.75: "3T/4", 1.0: "T"},
        title_size=13.0,
    )
    p2.draw_grid()
    points_b = [(x, math.sin(2 * math.pi * x)) for x in (i / 120.0 for i in range(121))]
    points_a = [(x, -math.sin(2 * math.pi * x)) for x in (i / 120.0 for i in range(121))]
    p2.curve(points_b, TEAL, 2.9)
    p2.curve(points_a, ORANGE, 2.6, "6 4")
    _halo_text(f, p2.fx(0.25), p2.fy(1.0) - 11, "Out B (second plate, 0°)", TEAL, 9.6, "middle", True)
    _halo_text(f, p2.fx(0.75), p2.fy(-1.0) + 17, "Out A (first plate, −180°)", ORANGE, 9.6, "middle", True)
    f.save("tube-topology-paraphase", "")


def _bar_panel(f, box, title, subtitle, values, labels, ymax, yticks, color, unit_format):
    p = _Panel(
        f, box, (0.0, 2.0), (0.0, ymax), [0.5, 1.5], yticks,
        title, subtitle, "", tick_size=10.5, title_size=12.8, sub_size=10.3,
    )
    p.draw_grid(show_x_ticks=False)
    for idx, value in enumerate(values):
        x0, x1 = idx + 0.32, idx + 0.68
        f.rect(f"{p.fx(x0):.2f}", f"{p.fy(value):.2f}", f"{p.fx(x1) - p.fx(x0):.2f}",
               f"{p.fy(0) - p.fy(value):.2f}", color, radius=3)
        _halo_text(f, p.fx((x0 + x1) / 2), p.fy(value) - 8, unit_format.format(value), INK, 10.0, "middle", True)
        f.text(p.fx((x0 + x1) / 2), p.fy(0) + 19, labels[idx], INK, 10.2, "middle", True)


def _draw_parallel_single_ended_plot():
    f = Figure(
        "Parallel Single-Ended 300B: Twice the Current, Twice the Power",
        "Three panels compare one 300B with two 300B triodes in parallel single-ended operation: idle current, output power into 8 Ohms, and total harmonic distortion at the same 45 V peak 1 kHz drive.",
        400,
    )
    f.text(
        26, 57,
        "Same +300 V B+, −60 V bias, and 45 Vpk drive — each parallel 300B runs at the exact same 63.9 mA / 19.1 W.",
        MUTED, 11.3, "start",
    )
    _bar_panel(
        f, (68, 128, 250, 326), "Idle Current", "total B+ draw (mA)", [63.9, 127.8], ["1× 300B", "2× parallel"],
        150.0, [0, 30, 60, 90, 120, 150], ORANGE, "{:.1f} mA")
    _bar_panel(
        f, (302, 128, 492, 326), "Output Power", "into 8 Ω speaker (W)", [2.96, 5.91], ["1× 300B", "2× parallel"],
        7.0, [0, 1, 2, 3, 4, 5, 6, 7], TEAL, "{:.2f} W")
    _bar_panel(
        f, (544, 128, 740, 326), "Distortion", "THD at 1 kHz (%)", [3.63, 3.63], ["1× 300B", "2× parallel"],
        5.0, [0, 1, 2, 3, 4, 5], INDIGO, "{:.2f}%")
    f.rect(26, 362, 748, 28, TINT_TEAL, "#b9dce0", 6)
    f.text(400, 381, "Parallel single-ended halves the required primary load (3.5 kΩ → 1.75 kΩ) and doubles the choke and B+ current rating.",
           INK, 10.4, "middle", True)
    f.save("tube-topology-parallel-single-ended", "")


def draw():
    _draw_cathode_follower_plot()
    _draw_direct_coupled_preamp_plot()
    _draw_cascode_ground_grid_plot()
    _draw_choke_parafeed_plot()
    _draw_paraphase_plot()
    _draw_parallel_single_ended_plot()
