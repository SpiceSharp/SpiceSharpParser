"""Four-panel SPICE-verified plot for the JFET & MOSFET Audio Circuits guide.

Values come from the runnable netlists in the matching article and are checked
by JfetMosfetAudioGuidesTests, so the plotted points stay synchronized with SPICE.
"""
import math

from koren_guide import _Panel, _halo_text
from plotting import Figure, INK, MUTED, ORANGE, TEAL
from schematic_primitives import INDIGO, TINT_TEAL, TINT_WARN


def _draw_harmonics_panel(f):
    p = _Panel(
        f, (78, 132, 372, 286), (0.0, 4.0), (0.0, 5.2),
        [0.5, 1.5, 2.5, 3.5], [0, 1, 2, 3, 4, 5],
        "1. Overdrive Harmonics: Warm H2 vs. Odd H3",
        "Relative harmonic amplitude at each stage's test drive",
        "Test stage  ·  % of 1 kHz fundamental",
        xtick_labels={0.5: "J201", 1.5: "ECC83", 2.5: "Class A", 3.5: "Class AB"},
    )
    p.draw_grid()
    f.rect(88, 140, 12, 10, TEAL, radius=2)
    f.text(104, 149, "H2 (even)", TEAL, 9.0, "start", True)
    f.rect(186, 140, 12, 10, ORANGE, radius=2)
    f.text(202, 149, "H3 (odd)", ORANGE, 9.0, "start", True)

    bars = [
        (3.8203, 0.0229),
        (3.8223, 1.4070),
        (0.4774, 0.0808),
        (0.0000, 0.5364),
    ]
    for index, (h2, h3) in enumerate(bars):
        center = 0.5 + index
        for offset, value, color in [(-0.16, h2, TEAL), (0.16, h3, ORANGE)]:
            x0 = center + offset - 0.10
            x1 = center + offset + 0.10
            if value > 0:
                f.rect(
                    f"{p.fx(x0):.2f}",
                    f"{p.fy(value):.2f}",
                    f"{p.fx(x1) - p.fx(x0):.2f}",
                    f"{p.fy(0) - p.fy(value):.2f}",
                    color,
                    radius=2,
                )
            if value >= 0.02:
                _halo_text(
                    f, p.fx((x0 + x1) / 2), p.fy(value) - 5,
                    f"{value:.2f}%",
                    color, 7.8, "middle", True,
                )
    _halo_text(f, p.fx(3.34), p.fy(0.2), "0", TEAL, 7.8, "middle", True)
    return p


def _draw_piezo_panel(f):
    p = _Panel(
        f, (474, 132, 742, 286), (1.3, 4.3), (0.0, 1.15),
        [1.3, 2.3, 3.3, 4.3], [0, 0.25, 0.5, 0.75, 1.0],
        "2. High-Z Loading: Guitar Pickup & Piezo",
        "Fraction of source voltage reaching the input node",
        "Frequency (Hz, log scale)",
        xtick_labels={1.3: "20", 2.3: "200", 3.3: "2k", 4.3: "20k"},
    )
    p.draw_grid()
    freqs = [10 ** (1.3 + 3.0 * i / 240.0) for i in range(241)]
    for resistance, color, dash in [
        (10_000.0, ORANGE, ""),
        (100_000.0, INDIGO, "6 3"),
        (1_000_000.0, TEAL, ""),
    ]:
        fc = 1.0 / (2.0 * math.pi * resistance * 10e-9)
        points = [
            (math.log10(freq), 1.0 / math.sqrt(1.0 + (fc / freq) ** 2))
            for freq in freqs
        ]
        p.curve(points, color, 2.5, dash)

    p.vline(math.log10(82.0), MUTED, 1.2, "4 4")
    _halo_text(f, p.fx(math.log10(82.0)) - 4, p.fy(0.68), "82 Hz", MUTED, 8.0, "end", True)
    for value, color in [
        (0.9816, TEAL),
        (0.4579, INDIGO),
        (0.05145, ORANGE),
    ]:
        p.dot(math.log10(82.0), value, color, r=3.6)

    _halo_text(f, p.fx(math.log10(82.0)) + 5, p.fy(1.06), "0.982 @ 1 MΩ", TEAL, 7.9, "start", True)
    _halo_text(f, p.fx(2.28), p.fy(0.68), "0.458 @ 100 kΩ", INDIGO, 7.8, "start", True)
    _halo_text(f, p.fx(1.98), p.fy(0.35), "0.051 @ 10 kΩ", ORANGE, 7.8, "start", True)

    f.rect(606, 244, 132, 38, TINT_TEAL, "#b9dce0", 6)
    f.text(672, 255, "Guitar pickup (10 kΩ):", INK, 7.0, "middle", True)
    f.text(672, 267, "JFET 1 MΩ → 0.990", TEAL, 7.0, "middle", True)
    f.text(672, 279, "BJT 15 kΩ → 0.596", ORANGE, 7.0, "middle", True)
    return p


def _draw_follower_panel(f):
    p = _Panel(
        f, (78, 368, 372, 510), (math.log10(600.0), 6.0), (0.55, 1.0),
        [math.log10(600.0), math.log10(2000.0), math.log10(10000.0), 6.0],
        [0.6, 0.7, 0.8, 0.9, 1.0],
        "3. Unity-Gain Buffers Into Real Loads",
        "Gain at 1 kHz: JFET source follower vs. ECC88 cathode follower",
        "Load resistance (log scale)",
        xtick_labels={
            math.log10(600.0): "600 Ω",
            math.log10(2000.0): "2 kΩ",
            math.log10(10000.0): "10 kΩ",
            6.0: "1 MΩ",
        },
    )
    p.draw_grid()
    loads = [600.0, 2000.0, 10000.0, 1_000_000.0]
    jfet_points = [0.6651488588, 0.8391336768, 0.9217593782, 0.9447788413]
    tube_points = [0.8161618532, 0.9106199201, 0.9482439674, 0.9580405827]
    z_jfet = 252.24
    z_tube = 104.30
    a_jfet = 0.9447788413
    a_tube = 0.9580405827

    x_values = [math.log10(600.0) + (6.0 - math.log10(600.0)) * i / 200.0 for i in range(201)]
    p.curve([(x, a_jfet * (10 ** x) / (10 ** x + z_jfet)) for x in x_values], TEAL, 2.7)
    p.curve([(x, a_tube * (10 ** x) / (10 ** x + z_tube)) for x in x_values], ORANGE, 2.7, "6 3")
    for load, value in zip(loads, jfet_points):
        p.dot(math.log10(load), value, TEAL, r=3.6)
    for load, value in zip(loads, tube_points):
        p.dot(math.log10(load), value, ORANGE, r=3.6)
    _halo_text(f, p.fx(math.log10(600.0)) + 5, p.fy(0.665) + 14, "0.665", TEAL, 8.8, "start", True)
    _halo_text(f, p.fx(math.log10(600.0)) + 5, p.fy(0.935), "0.816", ORANGE, 8.8, "start", True)
    _halo_text(f, p.fx(3.9), p.fy(0.78), "ECC88 CF · Z_out ≈ 104 Ω", ORANGE, 8.2, "start", True)
    _halo_text(f, p.fx(3.9), p.fy(0.70), "2N5457 SF · Z_out ≈ 252 Ω", TEAL, 8.2, "start", True)
    return p


def _draw_thermal_panel(f):
    p = _Panel(
        f, (474, 368, 742, 510), (-40.0, 125.0), (-1.0, 3.2),
        [-40, 25, 85, 125], [-1, 0, 1, 2, 3],
        "4. Thermal Stability: MOSFET vs. BJT",
        "Fixed-bias current in mA (log scale) across temperature",
        "Temperature (°C)",
        ytick_labels={-1: "0.1", 0: "1", 1: "10", 2: "100", 3: "1000"},
    )
    p.draw_grid()
    temps = [-40.0, 25.0, 85.0, 125.0]
    bjt = [0.276136011, 53.64274835, 312.9028254, 543.2393144]
    mos_high = [1052.603068, 793.3451887, 651.7524409, 585.4654492]
    mos_low = [28.20862381, 31.40019756, 34.40424222, 36.4036493]
    for values, color, dash in [
        (mos_high, TEAL, ""),
        (mos_low, INDIGO, "6 3"),
        (bjt, ORANGE, ""),
    ]:
        points = [(temp, math.log10(value)) for temp, value in zip(temps, values)]
        p.curve(points, color, 2.5, dash)
        for temp, value in points:
            p.dot(temp, value, color, r=3.4)

    f.rect(558, 440, 180, 56, TINT_WARN, "#e7bfa9", 6)
    f.text(648, 454, "MOSFET 4 V: −44% (self-limiting)", TEAL, 7.3, "middle", True)
    f.text(648, 468, "MOSFET 2.8 V: +29% (near threshold)", INDIGO, 7.3, "middle", True)
    f.text(648, 482, "BJT fixed V_BE: ×1967 (runaway)", ORANGE, 7.3, "middle", True)
    return p


def draw():
    f = Figure(
        "JFET & MOSFET Audio Circuits: Four SPICE-Checked Views",
        "Four panels: H2/H3 harmonics for J201, ECC83 and MOSFET output stages; piezo and pickup loading into 1 MOhm; JFET source follower vs. ECC88 cathode follower gain into 600 Ohm to 1 MOhm; and MOSFET vs. BJT current across temperature.",
        570,
    )
    f.text(
        26, 57,
        "Square-law JFETs bring triode-like H2 warmth and 1 MΩ inputs; power MOSFETs add zero gate current and self-limiting thermal behavior.",
        MUTED, 10.8, "start",
    )
    _draw_harmonics_panel(f)
    _draw_piezo_panel(f)
    _draw_follower_panel(f)
    _draw_thermal_panel(f)
    f.save("jfet-mosfet-audio", "")


if __name__ == "__main__":
    draw()
