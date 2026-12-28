"""Companion SVG figure for the Transistor Amps, Speakers & Transformerless Power junior guide."""
import math

from koren_guide import (_Panel, _halo_text, SLATE, TINT_SLATE, TINT_TEAL, TINT_WARN)
from plotting import (Figure, GRID, INK, MUTED, ORANGE, TEAL)

INDIGO = "#4d5e91"


def _draw_transistor_amp_plot():
    f = Figure(
        "Transistor Amps & Speakers (No OPT!): Output Topologies & Class AB Heat",
        "Clean 8-ohm output power across Single-Supply Cap-Coupled, BTL (4x power), and Split-Rail OTL topologies on the left, and Class AB worst-case 40.5% heat dissipation versus Class D on the right.",
        392,
    )
    f.text(
        26, 56,
        "Complementary NPN/PNP emitter followers drive 8 Ω directly (R_out < 0.1 Ω) — ditching the heavy Output Transformer!",
        MUTED, 12.4, "start",
    )

    # Left panel: Clean 8-ohm RMS power vs Supply Voltage V (6 V .. 36 V)
    r_spk = 8.0
    v_drop = 1.8   # Realistic Vce(sat) + emitter ballast + driver drop per rail

    def p_single(v):
        vpk = max(0.0, 0.5 * v - v_drop)
        return (vpk * vpk) / (2.0 * r_spk)

    def p_btl(v):
        vpk = max(0.0, v - 2.0 * v_drop)
        return (vpk * vpk) / (2.0 * r_spk)

    def p_split(v):
        vpk = max(0.0, v - v_drop)
        return (vpk * vpk) / (2.0 * r_spk)

    p1 = _Panel(
        f, (58, 108, 392, 316), (6.0, 36.0), (0.0, 75.0),
        [6, 12, 18, 24, 30, 36], [0, 15, 30, 45, 60, 75],
        "1. Clean 8 Ω Output Power vs. Supply Voltage",
        "Single +V (Cap-Coupled & BTL) vs. Split ±V (Direct OTL)",
        "Supply Voltage V (volts)  ·  Vertical: Clean Sine Power (W)",
    )
    p1.shade_x(11.0, 15.0, TINT_WARN, "12 V Car", 0.90, ORANGE, 8.6)
    p1.shade_x(22.5, 25.5, TINT_TEAL, "24 V Brick", 0.90, TEAL, 8.6)
    p1.draw_grid()

    vs = [6.0 + 30.0 * i / 120.0 for i in range(121)]
    p1.curve([(v, p_single(v)) for v in vs], ORANGE, 2.5, "6 4")
    p1.curve([(v, p_btl(v)) for v in vs], TEAL, 3.0)
    p1.curve([(v, p_split(v)) for v in vs], INDIGO, 2.4)

    # Highlight 24 V reference dots
    for val, col in ((p_single(24.0), ORANGE), (p_btl(24.0), TEAL), (p_split(24.0), INDIGO)):
        f.dot(p1.fx(24.0), p1.fy(val), col)

    _halo_text(f, p1.fx(35.2), p1.fy(67.5), "Split ±V Direct", INDIGO, 8.8, "end", True)
    _halo_text(f, p1.fx(35.2), p1.fy(52.0), "BTL on +V (4×!)", TEAL, 8.9, "end", True)
    _halo_text(f, p1.fx(35.2), p1.fy(44.5), "No output cap!", TEAL, 8.0, "end", False)
    _halo_text(f, p1.fx(35.2), p1.fy(19.5), "Single +V + C_out", ORANGE, 8.7, "end", True)
    _halo_text(f, p1.fx(24.4), p1.fy(24.5), "~26 W @ 24 V", TEAL, 8.3, "start", True)
    _halo_text(f, p1.fx(24.4), p1.fy(8.5), "~6.5 W", ORANGE, 8.3, "start", True)

    # Right panel: Class AB Worst-Case Thermal Dissipation Hump (30 W, ±24 V, 8 Ω) vs Class D
    v_rail = 24.0
    p_max_ideal = (v_rail * v_rail) / (2.0 * r_spk)  # 36 W ideal ceiling; usable clean ~30.8 W
    i_q = 0.035  # 35 mA quiescent bias

    def p_diss_ab(p_out):
        # Exact average supply power for Class AB sine wave into R_L (neglecting tiny idle overlap at high Vpk)
        vpk = math.sqrt(2.0 * r_spk * p_out)
        i_pk = vpk / r_spk
        p_sup_signal = (2.0 / math.pi) * v_rail * i_pk
        # Smooth blend from idle bias 2*V_rail*I_q into active conduction
        p_sup_idle = 2.0 * v_rail * i_q * math.exp(-p_out / 0.8)
        return max(0.0, p_sup_signal + p_sup_idle - p_out)

    def p_diss_d(p_out):
        # 90% efficient Class D + 0.6 W idle switching loss
        return 0.6 + p_out * (1.0 / 0.90 - 1.0)

    p2 = _Panel(
        f, (452, 108, 774, 266), (0.0, 32.0), (0.0, 18.0),
        [0, 8, 16, 24, 32], [0, 4, 8, 12, 16],
        "2. Transistor Heat vs. Loudness (±24 V, 8 Ω)",
        "Class AB peaks at ~40.5% power (~14.6 W heat!) — NOT full volume!",
        "Delivered Speaker Power P_out (W)  ·  Heat P_diss (W)",
    )
    p2.draw_grid()

    pouts = [31.0 * i / 120.0 for i in range(121)]
    ab_pts = [(p, p_diss_ab(p)) for p in pouts]
    cd_pts = [(p, p_diss_d(p)) for p in pouts]

    # Peak heat point: P_out = 2 * V_rail^2 / (pi^2 * R_L)
    p_worst_out = (2.0 * v_rail * v_rail) / (math.pi * math.pi * r_spk)
    p_worst_heat = p_diss_ab(p_worst_out)

    f.line(p2.fx(p_worst_out), p2.fy(0.0), p2.fx(p_worst_out), p2.fy(p_worst_heat), ORANGE, 1.4, "4 3")
    p2.curve(cd_pts, TEAL, 2.5, "6 3")
    p2.curve(ab_pts, ORANGE, 3.0)
    f.dot(p2.fx(p_worst_out), p2.fy(p_worst_heat), ORANGE)

    _halo_text(
        f, p2.fx(p_worst_out + 1.5), p2.fy(p_worst_heat + 1.2),
        f"Peak Heat: {p_worst_heat:.1f} W (40.5% out!)",
        ORANGE, 8.5, "middle", True,
    )
    _halo_text(f, p2.fx(30.8), p2.fy(10.0), "Class AB", ORANGE, 8.7, "end", True)
    _halo_text(f, p2.fx(30.8), p2.fy(5.2), "Class D (~90% eff.)", TEAL, 8.6, "end", True)
    _halo_text(f, p2.fx(1.2), p2.fy(2.6), "Cool idle", MUTED, 8.0, "start", False)

    # Bottom summary banner on right
    f.rect(452, 316, 322, 46, TINT_SLATE, GRID, 7)
    f.text(613, 334, "Powering Without a Heavy 50/60 Hz Iron Transformer:", INK, 9.5, "middle", bold=True)
    f.text(613, 350, "24 V Isolated SMPS Brick + BTL = ~26 W, 0 V DC, No OPT, No C_out!", TEAL, 8.7, "middle", bold=True)

    f.save("transistor-amp-speaker-power", "")


def draw():
    _draw_transistor_amp_plot()


if __name__ == "__main__":
    draw()
