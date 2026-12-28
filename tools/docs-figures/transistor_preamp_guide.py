"""Companion SVG figure for the Transistor Preamps junior guide and interactive lab."""
import math

from koren_guide import (_Panel, _halo_text, TINT_SLATE, TINT_TEAL, TINT_WARN)
from plotting import (Figure, GRID, INK, MUTED, ORANGE, TEAL)

INDIGO = "#4d5e91"


def _draw_transistor_preamp_plot():
    f = Figure(
        "Transistor Preamps: β-Proof Biasing & the Split-RE Gain vs. THD Sweet Spot",
        "Collector bias voltage versus transistor beta comparing naive 1-resistor bias against voltage-divider plus RE bias on the left, and split-RE gain versus distortion tradeoff on the right.",
        392,
    )
    f.text(
        26, 56,
        "A good preamp locks DC bias near Vcc/2 regardless of β spread, then splits RE to trade excess gain for 10× cleaner audio!",
        MUTED, 12.2, "start",
    )

    # Left panel: Collector V_C vs transistor beta (80 .. 450) on +12 V supply, RC = 4.7 kOhm
    vcc = 12.0
    vbe = 0.67
    rc = 4700.0

    # 1. Naive single base resistor RB = 1.5 MEG (tuned to hit ~6 V at beta = 170)
    rb_naive = 1.5e6

    def vc_naive(beta):
        ib = (vcc - vbe) / rb_naive
        ic = min(beta * ib, (vcc - 0.2) / rc)
        return vcc - ic * rc

    # 2. Voltage divider R1=82k, R2=18k, RE=1.04k (same topology as BJT Preamp Cookbook!)
    r1, r2, re_dc = 82e3, 18e3, 1040.0
    vth = vcc * (r2 / (r1 + r2))
    rth = (r1 * r2) / (r1 + r2)

    def vc_divider(beta):
        ib = max(0.0, (vth - vbe) / (rth + (beta + 1.0) * re_dc))
        ic = beta * ib
        ve = (beta + 1.0) * ib * re_dc
        return max(ve + 0.2, vcc - ic * rc)

    p1 = _Panel(
        f, (58, 108, 392, 316), (80.0, 440.0), (0.0, 12.0),
        [100, 200, 300, 400], [0, 3, 6, 9, 12],
        "1. DC Bias Stability vs. Transistor β Spread",
        "12 V supply, RC = 4.7 kΩ · Same part # varies β = 100–400!",
        "Transistor Current Gain β (h_FE)  ·  Collector V_C (V)",
    )
    p1.shade_x(80.0, 440.0, TINT_SLATE, "", 0.9, MUTED, 8.5)
    # Highlight safe headroom band (4.5 V .. 7.5 V)
    y_hi, y_lo = p1.fy(7.5), p1.fy(4.5)
    f.rect(f"{p1.x0:.2f}", f"{y_hi:.2f}", f"{p1.x1 - p1.x0:.2f}", f"{y_lo - y_hi:.2f}", TINT_TEAL)
    p1.draw_grid()

    betas = [80.0 + 360.0 * i / 120.0 for i in range(121)]
    p1.curve([(b, vc_naive(b)) for b in betas], ORANGE, 2.7, "6 4")
    p1.curve([(b, vc_divider(b)) for b in betas], TEAL, 3.0)

    # Mark saturation danger line
    y_sat = p1.fy(0.3)
    f.line(p1.x0, y_sat, p1.x1, y_sat, ORANGE, 1.2, "3 3")

    _halo_text(f, p1.fx(260.0), p1.fy(6.85), "Divider + RE (Rock-Steady ~5.5 V!)", TEAL, 8.7, "middle", True)
    _halo_text(f, p1.fx(145.0), p1.fy(9.6), "Naive 1-Resistor Bias", ORANGE, 8.6, "start", True)
    _halo_text(f, p1.fx(355.0), p1.fy(1.65), "Slams into saturation!", ORANGE, 8.4, "middle", True)

    # Right panel: Split-RE Gain & THD tradeoff at 15 mVpk input (I_E = 1.4 mA -> r_e = 18.6 Ohm, RC||RL = 4.27 kOhm)
    re_small = 0.02585 / 0.001385  # ~18.66 Ohm
    r_ac = (4700.0 * 47000.0) / (4700.0 + 47000.0)  # 4273 Ohm

    def gain_vs_re1(re1):
        return r_ac / (re_small + re1)

    # Compute realistic small-signal nonlinear THD at 15 mVpk input via exponential BJT diode equation
    def thd_vs_re1(re1):
        vt = 0.02585
        iq = 0.001385
        v_in_pk = 0.015
        n = 64
        ics = []
        for k in range(n):
            dv = v_in_pk * math.sin(2.0 * math.pi * k / n)
            # Solve: dv = vt * ln(ic / iq) + (ic - iq) * re1 via Newton
            ic = iq
            for _ in range(14):
                fv = vt * math.log(max(1e-9, ic) / iq) + (ic - iq) * re1 - dv
                dfv = vt / max(1e-9, ic) + re1
                ic = max(1e-8, ic - fv / dfv)
            # Clamp at saturation limit (5.5 V / 4.27k -> ~1.29 mA AC peak above iq)
            ic = min(ic, iq + 0.00125)
            ics.append(ic - iq)
        h = []
        for m in range(1, 7):
            re_s = sum(ics[k] * math.cos(2.0 * math.pi * m * k / n) for k in range(n))
            im_s = -sum(ics[k] * math.sin(2.0 * math.pi * m * k / n) for k in range(n))
            h.append(math.hypot(re_s, im_s))
        h1 = max(1e-12, h[0])
        return math.sqrt(sum(x * x for x in h[1:])) / h1 * 100.0

    # Compare 3 discrete architectures cleanly as paired bars (Gain & THD) on right side
    f.text(448, 84, "2. The Split-RE Secret (15 mVpk Input)", INK, 13.5, "start", bold=True)
    f.text(448, 99, "Leaving just 220 Ω unbypassed cuts THD > 25×!", MUTED, 11, "start")

    modes = [
        ("Full Bypass (0 Ω)", 0.0, ORANGE),
        ("Split RE (220 Ω)", 220.0, TEAL),
        ("Unbypassed (1 kΩ)", 1040.0, INDIGO),
    ]
    gains = [gain_vs_re1(r) for _, r, _ in modes]
    thds = [thd_vs_re1(r) for _, r, _ in modes]

    # Top bar group: Voltage Gain (log-scaled bar so 4x, 18x, and 229x all read clearly)
    f.text(448, 126, "Midband Voltage Gain (V/V)", INK, 10.8, "start", bold=True)
    bx0, bmax = 556.0, 148.0
    max_log_g = math.log10(260.0)
    for idx, ((lbl, _, col), g) in enumerate(zip(modes, gains)):
        y = 135 + idx * 24
        bw = bmax * (math.log10(max(1.2, g)) / max_log_g)
        f.text(bx0 - 8, y + 13, lbl, col, 9.2, "end", bold=True)
        f.rect(f"{bx0:.1f}", f"{y:.1f}", f"{bw:.1f}", "17", col, radius=3)
        _halo_text(f, bx0 + bw + 6, y + 13, f"{g:.1f}×", col, 9.5, "start", True)

    # Bottom bar group: THD %
    f.text(448, 222, "Harmonic Distortion THD (at 15 mVpk)", INK, 10.8, "start", bold=True)
    max_thd = max(thds[0], 10.0)
    for idx, ((lbl, _, col), t) in enumerate(zip(modes, thds)):
        y = 231 + idx * 24
        bw = max(5.0, bmax * (t / max_thd))
        f.text(bx0 - 8, y + 13, lbl, col, 9.2, "end", bold=True)
        f.rect(f"{bx0:.1f}", f"{y:.1f}", f"{bw:.1f}", "17", col, radius=3)
        _halo_text(f, bx0 + bw + 6, y + 13, f"{t:.2f}%", col, 9.5, "start", True)

    # Bottom summary box on right
    f.rect(448, 314, 326, 48, TINT_WARN, "#e7bfa9", 7)
    f.text(611, 332, "Preamp Design Rule: Split RE + Output Buffer!", ORANGE, 9.5, "middle", bold=True)
    f.text(611, 349, "Gain ≈ −(RC || RL)/(RE1 + r_e) · Add JFET for 1 MΩ guitar Z_in!", INK, 8.7, "middle", bold=True)

    f.save("transistor-preamp", "")


def draw():
    _draw_transistor_preamp_plot()


if __name__ == "__main__":
    draw()
