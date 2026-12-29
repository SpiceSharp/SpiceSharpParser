"""Beginner visual guide diagrams and plots explaining how triodes work."""
import math

from koren_guide import (_Panel, _halo_text, _solve_ecc83_loadline_vp, _triode_ip_ma,
                         SLATE, TINT_ORANGE, TINT_SLATE, TINT_TEAL, TINT_WARN)
from plotting import (Figure, GRID, INK, MUTED, ORANGE, TEAL)

INDIGO = "#4d5e91"
FOREST = "#2f7d5b"

TRIODE_SPECS = [
    # name, vp, vg, mu, ex, kg1, kp, kvb, vct, ig1, cgk, cgp, cpk, role, color
    ("ECC83",  250.0, -2.0,  105.6, 1.356, 1381.0, 665.0,  3288.0,  0.421, 500e-6, 1.6,  1.6,  0.33, "High-gain preamp",      TEAL),
    ("ECC81",  250.0, -2.0,  95.0,  1.66,  720.0,  143.0,  266.0,   0.97,  500e-6, 2.2,  1.5,  0.5,  "Phase splitter/driver", FOREST),
    ("ECC88",  90.0,  -1.3,  43.8,  1.15,  115.0,  124.0,  1500.0, -0.27,  800e-6, 3.3,  1.4,  1.8,  "Low-noise frame-grid",  INDIGO),
    ("6SN7GT", 250.0, -8.0,  21.2,  1.29,  1345.0, 160.0,  100.0,   0.12,  600e-6, 3.0,  4.0,  1.2,  "Octal HiFi driver",     SLATE),
    ("ECC82",  250.0, -8.5,  20.5,  1.20,  1075.0, 84.6,   100.0,  -0.29,  500e-6, 1.6,  1.5,  0.4,  "Low-gain buffer",       "#507c8f"),
    ("12BH7A", 250.0, -10.5, 20.2,  1.70,  2500.0, 80.0,   300.0,   2.2,   650e-6, 3.2,  2.6,  0.5,  "Beefy cathode follower","#3f6982"),
    ("300B",   300.0, -61.0, 4.07,  1.23,  573.0,  43.5,   4000.0, -6.0,   1000e-6,9.0,  15.0, 4.3,  "Power triode (SET)",    ORANGE),
]


def _solve_12bh7a_follower_vk(vin, bplus=250.0, rk=18e3):
    lo, hi = 0.0, bplus
    for _ in range(60):
        vk = 0.5 * (lo + hi)
        ip_a = _triode_ip_ma(bplus - vk, vin - vk, 20.2, 1.70, 2500.0, 80.0, 300.0, 2.2) * 1e-3
        if ip_a * rk > vk:
            lo = vk
        else:
            hi = vk
    return 0.5 * (lo + hi)


def _draw_three_states_diagram():
    f = Figure(
        "The 3 states of a triode (ECC83 at Vp = 250 V)",
        "Three glass-tube cross-sections illustrating ECC83 in cutoff at -4 V, normal Class A operation at -2 V, and positive-grid overdrive at +1 V.",
        452,
    )
    f.text(26, 56, "One tiny wire mesh (Grid G) controls the entire electron stream — from shut off to wide-open diode overdrive",
           MUTED, 12.6, "start")

    cards = [
        (26,  "1. Cutoff (Faucet OFF)",    "Vg = −4 V", SLATE,  TINT_SLATE,
         "Ip ≈ 6.5 µA  ·  Ig = 0",
         ["Negative wall pushes electrons back", "Almost zero current reaches plate"]),
        (282, "2. Class A (Sweet Spot)",   "Vg = −2 V", TEAL,   TINT_TEAL,
         "Ip = 1.20 mA  ·  Ig = 0",
         ["Smooth stream controlled by voltage", "Zero grid current → huge input Z!"]),
        (538, "3. Overdrive (Vg > 0)",     "Vg = +1 V", ORANGE, TINT_ORANGE,
         "Ip = 8.70 mA  ·  Ig = 500 µA",
         ["Floodgates wide open to plate P", "Positive G steals current like a diode"]),
    ]

    for idx, (cx, title, vg_txt, accent, bg, readout, bullets) in enumerate(cards):
        bw = 236
        f.rect(cx, 72, bw, 314, bg if idx == 1 else TINT_SLATE,
               "#8ec5ca" if idx == 1 else GRID, 10)
        f.text(cx + bw / 2, 95, title, accent if idx > 0 else INK, 13.8, "middle", bold=True)
        f.text(cx + bw / 2, 112, vg_txt, accent, 11.5, "middle", bold=True)

        # Glass bulb
        gx = cx + 48
        mid = gx + 70
        px_l, px_r = gx + 34, gx + 106
        f.content.append(
            f'<rect x="{gx}" y="122" width="140" height="162" rx="64" '
            f'fill="white" stroke="#9bb2c0" stroke-width="2"/>'
        )
        # Plate P
        f.rect(px_l, 138, 72, 12, INK, radius=3)
        f.text(mid, 147, "P (+250 V)", "white", 9.3, "middle", bold=True)
        # Cathode K
        f.rect(px_l + 2, 252, 68, 13, ORANGE, radius=4)
        f.text(mid, 262, "K (hot 0 V)", "white", 9.2, "middle", bold=True)

        # Grid G mesh
        g_col = SLATE if idx == 0 else (ORANGE if idx == 1 else TEAL)
        if idx == 0:
            # Red/orange repelling barrier halo around G
            f.rect(px_l - 8, 206, 88, 18, "#fde8dc", radius=9)
        f.content.append(
            f'<line x1="{px_l - 2}" y1="215" x2="{px_r + 2}" y2="215" '
            f'stroke="{g_col}" stroke-width="3.8" stroke-dasharray="9 6"/>'
        )
        f.text(px_r + 7, 219, "G", g_col, 10.5, "start", bold=True)

        if idx == 0:
            # Electrons bounced back down below G!
            for ax in (mid - 18, mid, mid + 18):
                f.arrow(ax, 248, ax, 224, SLATE, 1.7)
            _halo_text(f, mid, 200, "blocked!", ORANGE, 9.6, "middle", True)
        elif idx == 1:
            # Clean steady Class A arrows flanking label
            for ax in (mid - 26, mid + 26):
                f.arrow(ax, 248, ax, 155, TEAL, 2.0)
            _halo_text(f, mid, 180, "clean", TEAL, 9.0, "middle", True)
            _halo_text(f, mid, 192, "stream", TEAL, 9.0, "middle", True)
        else:
            # Dense wide-open stream + side branch stolen by positive grid!
            for ax in (mid - 22, mid - 7, mid + 7, mid + 22):
                f.arrow(ax, 248, ax, 155, TEAL, 2.2)
            # Grid current arrow exiting left along grid wire
            f.arrow(px_l + 6, 215, gx + 4, 215, ORANGE, 2.2)
            _halo_text(f, gx + 14, 204, "Ig!", ORANGE, 9.6, "start", True)

        # Readout pill + 2 short bullets
        pill_bg = TINT_TEAL if idx == 1 else (TINT_ORANGE if idx == 2 else "#e7eff4")
        f.rect(cx + 14, 294, bw - 28, 22, pill_bg, radius=11)
        f.text(cx + bw / 2, 309, readout, accent if idx > 0 else INK, 10.4, "middle", bold=True)
        f.text(cx + bw / 2, 336, "• " + bullets[0], INK, 10.1, "middle")
        f.text(cx + bw / 2, 355, "• " + bullets[1], MUTED, 10.0, "middle")

    # Bottom golden rule bar
    f.rect(26, 400, 748, 36, TINT_TEAL, "#b9dce0", 7)
    f.text(400, 415,
           "The Triode Golden Triangle:   μ  =  gm  ×  rp",
           TEAL, 12.2, "middle", bold=True)
    f.text(400, 430,
           "Max voltage boost (μ) = Grid touchiness (gm, in mA/V) × Internal resistance (rp, in kΩ).  Example ECC83: 1.64 mS × 61.3 kΩ ≈ 100.5!",
           INK, 10.6, "middle")

    f.diagram("triode-how-it-works")


def _draw_two_circuits_plot():
    f = Figure(
        "One triode, two classic jobs: Gain Stage vs. Cathode Follower",
        "Comparing an inverting ECC83 common-cathode voltage gain stage against a non-inverting 12BH7A cathode follower buffer.",
        406,
    )
    f.text(26, 56, "Take output from the Plate (P) to boost voltage loudly — or from the Cathode (K) to buffer & drive heavy loads!",
           MUTED, 12.6, "start")

    # Left panel: ECC83 Common-Cathode Gain Stage (Vout plate vs Vin grid)
    p1 = _Panel(
        f, (58, 108, 376, 330), (-4.0, 1.0), (0.0, 260.0),
        [-4, -3, -2, -1, 0, 1], [0, 50, 100, 150, 200, 250],
        "1. Gain Stage (output on Plate P)",
        "ECC83 · Rp = 100 kΩ · Steep downward slope = −59× boost!",
        "Input Grid Voltage Vin (V)  ·  Vertical: Plate Vout (V)",
    )
    p1.shade_x(-2.2, -0.6, TINT_TEAL, "Class A", 0.91, TEAL, 9.8)
    p1.draw_grid()

    vgs = [-4.0 + 5.0 * i / 160 for i in range(161)]
    p1.curve([(vg, _solve_ecc83_loadline_vp(vg)) for vg in vgs], TEAL, 3.0)
    vp_q = _solve_ecc83_loadline_vp(-1.5)
    p1.dot(-1.5, vp_q, ORANGE, 5.2)

    _halo_text(f, p1.fx(-3.85), p1.fy(212), "Cutoff (hits B+)", MUTED, 9.5, "start", True)
    _halo_text(f, p1.fx(-1.72), p1.fy(vp_q - 24), "Q (−1.5 V → 172 V)", ORANGE, 9.4, "end", True)
    _halo_text(f, p1.fx(0.85), p1.fy(106), "Overdrive", ORANGE, 9.5, "end", True)
    _halo_text(f, p1.fx(0.85), p1.fy(90), "(clips low)", ORANGE, 9.0, "end", False)
    _halo_text(f, p1.fx(-3.85), p1.fy(38), "Inverted (−59×) · Cin ≈ 97 pF", INK, 9.4, "start", True)

    # Right panel: 12BH7A Cathode Follower (Vout cathode vs Vin grid)
    p2 = _Panel(
        f, (454, 108, 772, 330), (0.0, 180.0), (0.0, 200.0),
        [0, 30, 60, 90, 120, 150, 180], [0, 50, 100, 150, 200],
        "2. Cathode Follower (output on Cathode K)",
        "12BH7A · Rk = 18 kΩ · Follows Vin right-side-up (+0.93×)!",
        "Input Grid Voltage Vin (V)  ·  Vertical: Cathode Vout (V)",
    )
    p2.draw_grid()

    # Ideal 1:1 diagonal reference
    p2.curve([(0.0, 0.0), (180.0, 180.0)], "#9eb6c4", 1.8, "5 4")
    vins = [180.0 * i / 120 for i in range(121)]
    p2.curve([(v, _solve_12bh7a_follower_vk(v)) for v in vins], ORANGE, 3.0)
    vk_q = _solve_12bh7a_follower_vk(100.0)
    p2.dot(100.0, vk_q, TEAL, 5.2)

    _halo_text(f, p2.fx(95), p2.fy(132), "Cathode follows Grid!", ORANGE, 9.8, "end", True)
    _halo_text(f, p2.fx(95), p2.fy(116), "(100 V → 106.4 V)", ORANGE, 9.2, "end", False)
    _halo_text(f, p2.fx(174), p2.fy(116), "Ideal 1:1 line", MUTED, 9.2, "end", False)

    # Clean summary box inside bottom-right
    bx0, bx1 = p2.fx(76), p2.fx(176)
    by0, by1 = p2.fy(64), p2.fy(8)
    f.rect(f"{bx0:.1f}", f"{by0:.1f}", f"{bx1 - bx0:.1f}", f"{by1 - by0:.1f}", TINT_SLATE, GRID, 6)
    cx = (bx0 + bx1) / 2
    f.text(cx, by0 + 16, "Why use a Follower?", INK, 9.8, "middle", bold=True)
    f.text(cx, by0 + 31, "No inversion (+0.93×)", MUTED, 9.2, "middle")
    f.text(cx, by0 + 44, "Tiny Rout (~300 Ω) & ~0 pF Miller!", TEAL, 8.3, "middle", bold=True)

    f.rect(26, 376, 748, 22, TINT_ORANGE, "#eccbb9", 5)
    f.text(400, 391,
           "Classic combo (in circuits/vacuum-tubes/ecc83-12bh7a.cir): ECC83 Gain Stage boosts the signal → 12BH7A Follower drives the output cleanly!",
           ORANGE, 8.8, "middle", bold=True)

    f.save("triode-two-circuits", "")


def _draw_seven_tubes_plot():
    f = Figure(
        "Meet all 7 built-in triodes: Gain (μ) vs. Miller capacitance",
        "Side-by-side comparison of amplification factor μ, plate resistance rp, current Ip, and typical Miller input capacitance across all seven built-in triodes.",
        412,
    )
    f.text(26, 56, "Notice the classic triode trade-off: high gain (μ) comes with high resistance (rp) and larger Miller input capacitance!",
           MUTED, 12.5, "start")

    # Left panel: Horizontal bars of Local μ with Ip & rp badges
    f.text(26, 86, "1. Gain (μ) vs. Resistance (rp) & Current (Ip)", INK, 13.4, "start", bold=True)
    f.text(26, 101, "Ordered from highest voltage gain (ECC83) to lowest-rp powerhouse (300B)", MUTED, 10.6, "start")

    bx0, max_w = 92.0, 185.0
    y = 128
    for name, vp, vg, mu, ex, kg1, kp, kvb, vct, ig1, cgk, cgp, cpk, role, col in TRIODE_SPECS:
        ip_ma = _triode_ip_ma(vp, vg, mu, ex, kg1, kp, kvb, vct)
        gm = (_triode_ip_ma(vp, vg + 1e-4, mu, ex, kg1, kp, kvb, vct) -
              _triode_ip_ma(vp, vg - 1e-4, mu, ex, kg1, kp, kvb, vct)) / 2e-4  # mS
        gp = (_triode_ip_ma(vp + 1e-3, vg, mu, ex, kg1, kp, kvb, vct) -
              _triode_ip_ma(vp - 1e-3, vg, mu, ex, kg1, kp, kvb, vct)) / 2e-3 * 1e-3  # A/V
        rp_k = 1.0 / gp / 1e3
        lmu = (gm * 1e-3) / gp

        bw = max(8.0, max_w * (lmu / 110.0))
        f.text(84, y + 4, name, INK, 11.0, "end", bold=True)
        f.rect(f"{bx0:.1f}", f"{y - 8:.1f}", f"{bw:.1f}", "17", col, radius=4)
        _halo_text(f, bx0 + bw + 5, y + 4, f"μ={lmu:.0f}" if lmu >= 10 else f"μ={lmu:.1f}", col, 9.6, "start", True)

        # Compact rp + Ip badge on right side of left column
        rp_str = f"{rp_k:.1f}k" if rp_k >= 1.0 else f"{rp_k * 1000:.0f}Ω"
        ip_str = f"{ip_ma:.1f}mA" if ip_ma < 10 else f"{ip_ma:.0f}mA"
        f.text(328, y + 4, f"rp {rp_str} · {ip_str}", MUTED, 9.4, "start")
        y += 34

    # Divider line between panels
    f.line(430, 78, 430, 360, GRID, 1.2)

    # Right panel: Bare CGP vs Effective Miller Input Capacitance Cin in a Gain Stage
    f.text(448, 86, "2. The Miller Effect (why CGP multiplies!)", INK, 13.4, "start", bold=True)
    f.text(448, 101, "Bare CGP (navy) vs. effective input Cin = CGK + CGP·(1 + Av)", MUTED, 10.6, "start")

    rx0, rmax_w = 512.0, 170.0
    y = 128
    for name, vp, vg, mu, ex, kg1, kp, kvb, vct, ig1, cgk, cgp, cpk, role, col in TRIODE_SPECS:
        gm = (_triode_ip_ma(vp, vg + 1e-4, mu, ex, kg1, kp, kvb, vct) -
              _triode_ip_ma(vp, vg - 1e-4, mu, ex, kg1, kp, kvb, vct)) / 2e-4
        gp = (_triode_ip_ma(vp + 1e-3, vg, mu, ex, kg1, kp, kvb, vct) -
              _triode_ip_ma(vp - 1e-3, vg, mu, ex, kg1, kp, kvb, vct)) / 2e-3 * 1e-3
        lmu = (gm * 1e-3) / gp
        av = 0.6 * lmu
        cin = cgk + cgp * (1.0 + av)

        w_cin = max(8.0, rmax_w * (cin / 108.0))
        w_cgp = max(3.0, rmax_w * (cgp / 108.0))

        f.text(504, y + 4, name, INK, 11.0, "end", bold=True)
        # Effective Miller Cin bar (soft orange/teal)
        f.rect(f"{rx0:.1f}", f"{y - 8:.1f}", f"{w_cin:.1f}", "17", ORANGE if cin > 70 else TEAL, radius=4)
        # Bare CGP tiny navy slice on left for visual scale!
        f.rect(f"{rx0:.1f}", f"{y - 8:.1f}", f"{w_cgp:.1f}", "17", INK, radius=3)

        _halo_text(f, rx0 + w_cin + 6, y + 4, f"{cin:.0f} pF (CGP {cgp:g}p)", INK, 9.4, "start", True)
        y += 34

    f.rect(26, 372, 748, 28, TINT_SLATE, GRID, 6)
    f.text(400, 390,
           "ECC83 has only 1.6 pF of CGP inside the glass — but 60× inverting gain multiplies it into ~100 pF at the input! (Pentodes fix this with G2.)",
           INK, 8.8, "middle", bold=True)

    f.save("triode-seven-tubes", "")


def draw():
    _draw_three_states_diagram()
    _draw_two_circuits_plot()
    _draw_seven_tubes_plot()


if __name__ == "__main__":
    draw()
