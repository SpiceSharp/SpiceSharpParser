"""Companion architecture diagram and physics comparison plot for Transistor vs. Tube Audio."""
import math

from koren_guide import (_Panel, _halo_text)
from plotting import (Figure, GRID, INK, MUTED, ORANGE, TEAL)
from schematic_primitives import (
    DANGER, INDIGO, SLATE, TINT_DANGER, TINT_ORANGE, TINT_SLATE, TINT_TEAL, TINT_WARN,
    banner, stage_box,
)


def _draw_architecture_comparison():
    f = Figure(
        "Transistor vs. Tube vs. Hybrid Audio: Complete Architecture Comparison",
        "Three-row block diagram comparing a classic high-voltage iron-transformer vacuum-tube amplifier, a transformerless solid-state amplifier, and a hybrid tube-preamp plus solid-state power amplifier.",
        412,
    )
    f.text(
        26, 56,
        "Tubes need high-voltage B+, glowing heaters & heavy iron OPTs; transistors use low-voltage complementary pairs with ZERO OPT!",
        MUTED, 12.1, "start",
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
        "Transistor vs. Tube Physics: Clipping Harmonics & Speaker Damping Voicing",
        "Harmonic spectrum comparison of soft tube clipping versus brick-wall solid-state clipping on the left, and frequency response across a real resonant 8-ohm loudspeaker showing DF=160 flat transistor drive versus DF=3.2 warm tube voicing on the right.",
        392,
    )
    f.text(
        26, 56,
        "Two measurable reasons tubes and transistors sound different: (1) soft H2 vs. brick-wall odd clipping, and (2) speaker damping interaction!",
        MUTED, 12.1, "start",
    )

    # Left panel: Clipped Harmonic Spectrum (H2..H9 relative to fundamental H1 = 100%)
    # Computed cleanly from realistic overdriven waves:
    # - Tube soft asymmetric knee (tanh + slight DC shift -> warm H2 + smooth H3, rapid decay!)
    # - Brick-wall high-NFB transistor hard clip at +-0.72 -> tiny H2, huge odd H3, H5, H7, H9!
    n = 256
    tube_w = []
    ss_w = []
    for k in range(n):
        x = 1.45 * math.sin(2.0 * math.pi * k / n)
        # Soft asymmetric tube transfer curve (grid-diode top + smooth cutoff bottom)
        y_t = math.tanh(0.95 * (x + 0.18)) - math.tanh(0.95 * 0.18)
        # Hard brick-wall NFB transistor clip at +-0.85
        y_s = max(-0.85, min(0.85, x))
        tube_w.append(y_t)
        ss_w.append(y_s)

    def spec_pct(wave):
        mags = []
        for h in range(1, 10):
            re = sum(wave[k] * math.cos(2.0 * math.pi * h * k / n) for k in range(n))
            im = -sum(wave[k] * math.sin(2.0 * math.pi * h * k / n) for k in range(n))
            mags.append(math.hypot(re, im))
        h1 = max(1e-9, mags[0])
        return [m / h1 * 100.0 for m in mags[1:]]  # H2..H9

    t_spec = spec_pct(tube_w)
    s_spec = spec_pct(ss_w)

    p1 = _Panel(
        f, (58, 108, 392, 316), (1.4, 9.6), (0.0, 26.0),
        [2, 3, 4, 5, 6, 7, 8, 9], [0, 5, 10, 15, 20, 25],
        "1. Overdrive Harmonics: Soft Tube vs. Brick-Wall SS",
        "Harmonic order H2–H9 (% of fundamental) at equal +3 dB overdrive",
        "Harmonic Number (2=Octave, 3=Fifth, 5–9=Harsh Fizz!)",
    )
    p1.shade_x(4.5, 9.6, TINT_DANGER, "Harsh Odd Fizz", 0.90, DANGER, 8.6)
    p1.draw_grid()

    for idx, h in enumerate(range(2, 10)):
        # Tube bar (left, orange)
        x_t = p1.fx(h - 0.18)
        y_t = p1.fy(min(25.0, t_spec[idx]))
        f.rect(f"{x_t - 6:.1f}", f"{y_t:.1f}", "11.5", f"{p1.fy(0.0) - y_t:.1f}", ORANGE, radius=2)
        # Solid-state brick-wall bar (right, teal)
        x_s = p1.fx(h + 0.18)
        y_s = p1.fy(min(25.0, s_spec[idx]))
        f.rect(f"{x_s - 6:.1f}", f"{y_s:.1f}", "11.5", f"{p1.fy(0.0) - y_s:.1f}", TEAL, radius=2)

    _halo_text(f, p1.fx(2.1), p1.fy(t_spec[0] + 2.2), "Warm H2!", ORANGE, 8.6, "start", True)
    _halo_text(f, p1.fx(5.2), p1.fy(s_spec[3] + 2.4), "SS Odd H5/H7!", TEAL, 8.5, "start", True)
    # Compact legend top-left
    f.rect(64, 114, 144, 34, "white", GRID, 5)
    f.rect(71, 121, 10, 8, ORANGE, radius=1)
    f.text(86, 128.5, "Tube (Soft Knee)", ORANGE, 8.5, "start", bold=True)
    f.rect(71, 134, 10, 8, TEAL, radius=1)
    f.text(86, 141.5, "SS (Brick-Wall Clip)", TEAL, 8.5, "start", bold=True)

    # Right panel: Speaker Frequency Response across real 8-ohm speaker (Re=6.4, Lvc=0.6mH, Res f0=65Hz R=24||L=18mH||C=330uF)
    def z_spk(freq):
        w = 2.0 * math.pi * freq
        # Voice coil Re + jwLvc
        z_vc = complex(6.4, w * 0.6e-3)
        # Parallel mechanical bass resonance at ~65 Hz (R_m=24, L_m=18mH, C_m=333uF -> f0=65 Hz)
        y_m = (1.0 / 24.0) + (1.0 / complex(0.0, w * 18e-3)) + complex(0.0, w * 333e-6)
        z_m = 1.0 / y_m
        return z_vc + z_m

    def resp_db(freq, z_out):
        zs = z_spk(freq)
        return 20.0 * math.log10(abs(zs / (zs + z_out)))

    ref_ss = resp_db(400.0, 0.05)
    ref_tb = resp_db(400.0, 2.5)

    p2 = _Panel(
        f, (452, 108, 774, 266), (1.3, 4.3), (-1.5, 4.5),
        [1.3, 2.0, 3.0, 4.0, 4.3], [-1, 0, 1, 2, 3, 4],
        "2. Clean Speaker Voicing: Damping Factor Effect",
        "Real 8 Ω speaker (65 Hz bass peak + 0.6 mH voice coil!)",
        "log10(Frequency in Hz): 2=100 Hz · 3=1 kHz · 4=10 kHz",
    )
    p2.shade_x(1.65, 1.98, TINT_WARN, "65 Hz Cone Res.", 0.90, ORANGE, 8.3)
    p2.draw_grid()

    lfs = [1.3 + 3.0 * i / 140.0 for i in range(141)]
    ss_pts = [(lf, resp_db(10 ** lf, 0.05) - ref_ss) for lf in lfs]
    tb_pts = [(lf, resp_db(10 ** lf, 2.5) - ref_tb) for lf in lfs]

    p2.curve(ss_pts, TEAL, 2.6, "6 3")
    p2.curve(tb_pts, ORANGE, 3.0)

    peak_tb = max(y for x, y in tb_pts if x < 2.2)
    f.dot(p2.fx(math.log10(65.0)), p2.fy(peak_tb), ORANGE)
    _halo_text(f, p2.fx(2.05), p2.fy(peak_tb + 0.3), f"Tube DF=3.2 (+{peak_tb:.1f} dB warm!)", ORANGE, 8.4, "start", True)
    _halo_text(f, p2.fx(3.0), p2.fy(-0.85), "Transistor DF=160 (Razor-Flat!)", TEAL, 8.4, "middle", True)

    f.rect(452, 316, 322, 46, TINT_SLATE, GRID, 7)
    f.text(613, 334, "Clean HiFi Myth Busted by Physics:", INK, 9.4, "middle", bold=True)
    f.text(613, 350, "Tube 'warmth' at clean volume is mostly low DF interacting with Z_spk!", ORANGE, 8.6, "middle", bold=True)

    f.save("transistor-vs-tube-physics", "")


def draw():
    _draw_architecture_comparison()
    _draw_physics_comparison_plot()


if __name__ == "__main__":
    draw()
