"""Four-panel audio specifications decoder plot for the junior audio specs guide."""
import math

from koren_guide import _Panel, _halo_text
from plotting import Figure, GRID, INK, MUTED, ORANGE, TEAL

INDIGO = "#4d5e91"


def _spk_z(freq):
    w = 2.0 * math.pi * freq
    z_vc = complex(6.4, w * 0.6e-3)
    y_m = (1.0 / 24.0) + (1.0 / complex(0.0, w * 18e-3)) + complex(0.0, w * 333e-6)
    return z_vc + 1.0 / y_m


def _resp_db(freq, z_out):
    zs = _spk_z(freq)
    return 20.0 * math.log10(abs(zs / (zs + z_out)))


def _draw_specs_plot():
    f = Figure(
        "Audio specs decoder: what the four numbers actually tell you",
        "Four panels: frequency response curves, THD versus output power/clipping knee, signal-to-noise and headroom window, and the effect of amplifier output impedance on a real speaker's 65 Hz bass resonance.",
        630,
    )
    f.text(
        26, 56,
        "A spec sheet is a set of measurements — read the axes and conditions, not just the headline number.",
        MUTED, 11.8, "start",
    )

    # Panel 1: frequency response
    p1 = _Panel(
        f, (58, 108, 386, 278), (1.3, 4.3), (-6.0, 6.0),
        [1.3, 2.0, 3.0, 4.0, 4.3], [-6, -3, 0, 3, 6],
        "1. Frequency response (FLAT is not automatic)",
        "Ideal flat vs. bass roll-off vs. treble roll-off (20 Hz–20 kHz)",
        "Frequency (Hz, log scale)",
        tick_size=10.2, title_size=11.8, sub_size=9.8,
        xtick_labels={1.3: "20", 2.0: "100", 3.0: "1k", 4.0: "10k", 4.3: "20k"},
    )
    p1.draw_grid()
    lfs = [1.3 + 3.0 * i / 120.0 for i in range(121)]
    flat = [(lf, 0.0) for lf in lfs]
    bass = [(lf, -6.0 / (1.0 + math.exp((lf - 1.9) * 6.0))) for lf in lfs]
    treble = [(lf, -6.0 / (1.0 + math.exp((3.5 - lf) * 5.0))) for lf in lfs]
    p1.curve(flat, TEAL, 2.6)
    p1.curve(bass, ORANGE, 2.3, "7 4")
    p1.curve(treble, INDIGO, 2.3, "3 3")
    _halo_text(f, p1.fx(3.9), p1.fy(1.1), "flat 0 dB", TEAL, 8.6, "end", True)
    _halo_text(f, p1.fx(2.6), p1.fy(-4.2), "bass roll-off", ORANGE, 8.6, "start", True)
    _halo_text(f, p1.fx(4.2), p1.fy(-4.2), "treble roll-off", INDIGO, 8.6, "end", True)

    # Panel 2: THD vs power / clipping knee
    p2 = _Panel(
        f, (452, 108, 774, 278), (0.0, 100.0), (0.0, 10.0),
        [0, 20, 40, 60, 80, 100], [0, 2, 4, 6, 8, 10],
        "2. THD vs. output power (find the knee!)",
        "Low THD below clipping; sharp rise at the usable power limit",
        "Output power (W) · THD (%)",
        tick_size=10.2, title_size=11.8, sub_size=9.8,
    )
    p2.shade_x(0.0, 55.0, "#edf6f7", "clean region", 0.9)
    p2.draw_grid()
    # Smooth soft knee vs sharper knee
    xs = [100.0 * i / 140.0 for i in range(141)]
    soft = [(x, 0.12 + 4.2 * (1.0 / (1.0 + math.exp((72.0 - x) * 0.27)))) for x in xs]
    sharp = [(x, 0.05 + 8.5 * (1.0 / (1.0 + math.exp((60.0 - x) * 0.55)))) for x in xs]
    p2.curve(soft, ORANGE, 2.5)
    p2.curve(sharp, TEAL, 2.4, "7 4")
    _halo_text(f, p2.fx(82), p2.fy(5.2), "sharp/rail-limited", TEAL, 8.2, "middle", True)
    _halo_text(f, p2.fx(30), p2.fy(3.6), "soft knee", ORANGE, 8.5, "start", True)
    _halo_text(f, p2.fx(62), p2.fy(0.75), "clipping knee →", INK, 8.0, "middle", True)

    # Panel 3: SNR and headroom
    p3 = _Panel(
        f, (58, 360, 386, 520), (0.0, 2.0), (-100.0, 10.0),
        [0.0, 0.5, 1.0, 1.5, 2.0], [-100, -80, -60, -40, -20, 0],
        "3. SNR & headroom (two different margins)",
        "Noise floor at −90 dB, nominal signal at −20 dB, clipping at 0 dB",
        "Relative level (dB)",
        tick_size=10.0, title_size=11.8, sub_size=9.8,
    )
    p3.draw_grid()
    x_snr = p3.fx(0.55)
    x_head = p3.fx(1.45)
    f.rect(f"{x_snr - 34:.1f}", f"{p3.fy(-20):.1f}", "68", f"{p3.fy(-90) - p3.fy(-20):.1f}", "#d9eef0", "#9ecfd4", 5)
    f.rect(f"{x_head - 34:.1f}", f"{p3.fy(0):.1f}", "68", f"{p3.fy(-20) - p3.fy(0):.1f}", "#fde8dc", "#e7bfa9", 5)
    _halo_text(f, x_snr, p3.fy(-57), "SNR ≈ 70 dB", TEAL, 8.2, "middle", True)
    _halo_text(f, x_head, p3.fy(-10), "headroom ≈ 20 dB", ORANGE, 8.2, "middle", True)
    for level, label, col in ((-90.0, "noise floor", MUTED), (-20.0, "nominal", TEAL), (0.0, "clipping (0 dBFS)", ORANGE)):
        f.line(p3.x0, p3.fy(level), p3.x1, p3.fy(level), col, 1.2, "5 4")
        f.text(p3.x1 - 4, p3.fy(level) - 4, label, col, 8.0, "end", True)

    # Panel 4: damping / output impedance
    p4 = _Panel(
        f, (452, 360, 774, 520), (0.0, 4.0), (0.0, 4.0),
        [0, 1, 2, 3, 4], [0, 1, 2, 3, 4],
        "4. Output impedance & speaker damping",
        "Higher Z_out lets the speaker's 65 Hz resonance rise",
        "Z_out (Ω) · 65 Hz lift vs 400 Hz (dB)",
        tick_size=10.0, title_size=11.8, sub_size=9.8,
    )
    p4.draw_grid()
    zos = [4.0 * i / 100.0 for i in range(101)]
    p4.curve([(z, _resp_db(65.0, z) - _resp_db(400.0, z)) for z in zos], ORANGE, 2.7)
    lift_tb = _resp_db(65.0, 2.5) - _resp_db(400.0, 2.5)
    lift_ss = _resp_db(65.0, 0.05) - _resp_db(400.0, 0.05)
    f.dot(p4.fx(0.05), p4.fy(lift_ss), TEAL)
    f.dot(p4.fx(2.5), p4.fy(lift_tb), ORANGE)
    _halo_text(f, p4.fx(0.18), p4.fy(0.62), f"0.05 Ω: +{lift_ss:.2f} dB (flat)", TEAL, 8.1, "start", True)
    _halo_text(f, p4.fx(2.5), p4.fy(lift_tb + 0.38), f"2.5 Ω: +{lift_tb:.2f} dB", ORANGE, 8.3, "middle", True)

    f.rect(58, 580, 716, 28, "#edf6f7", GRID, 6)
    f.text(416, 598, "Read the test conditions: load impedance, power level, frequency range, and whether the number is typical or maximum.",
           INK, 9.2, "middle", bold=True)

    f.save("audio-specs-decoder", "")


def draw():
    _draw_specs_plot()


if __name__ == "__main__":
    draw()
