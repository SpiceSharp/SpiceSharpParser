"""Beginner visual guide diagrams and plots explaining how pentodes work."""
import math
from xml.sax.saxutils import escape

from koren_guide import (_Panel, _halo_text, _pentode_ma,
                         SLATE, TINT_ORANGE, TINT_SLATE, TINT_TEAL, TINT_WARN)
from plotting import (Figure, GRID, INK, MUTED, ORANGE, TEAL)

INDIGO = "#4d5e91"
FOREST = "#2f7d5b"

POWER_TUBES = [
    ("6V6GT", 250.0, -12.5, 9.0,  1.266, 1757.0, 6279.0,  92.0,  39.9, -1.26, "Beam tetrode", SLATE),
    ("EL84",  250.0, -7.3,  19.1, 1.328, 567.0,  1795.0,  238.0, 49.0, -0.17, "Pentode",      FOREST),
    ("6L6GC", 250.0, -14.0, 8.0,  1.60,  4368.0, 23405.0, 85.0,  54.3,  2.31, "Beam tetrode", INDIGO),
    ("EL34",  250.0, -13.5, 10.8, 1.296, 650.0,  1629.0,  114.0, 58.9,  2.1,  "Pentode",      TEAL),
    ("KT88",  250.0, -15.0, 8.0,  1.345, 832.0,  14244.0, 89.0,  52.9,  0.08, "Beam tetrode", ORANGE),
]


def _draw_evolution_diagram():
    f = Figure(
        "Why engineers invented the pentode (3-step evolution)",
        "Three side-by-side glass-tube diagrams showing how adding the screen grid G2 and suppressor grid G3 solves triode Miller feedback and tetrode secondary-emission kinks.",
        452,
    )
    f.text(26, 56, "Each extra mesh inside the glass solves one real-world problem — and explains why a 5-part pentode has 4 SPICE pins",
           MUTED, 12.6, "start")

    cards = [
        (26,  "1. Triode (3 parts)",   "P · G · K",            SLATE,  TINT_SLATE,
         "Problem: Plate fights itself!",
         ["Plate swings down as current rises", "High CGP blurs treble (Miller effect)"]),
        (282, "2. Tetrode (4 parts)",  "P · G2 · G1 · K",      ORANGE, TINT_ORANGE,
         "Catch: Splash-back kink!",
         ["Steady G2 shields K → flat curves!", "Electrons bounce off P back to G2!"]),
        (538, "3. Pentode (5 parts)",  "P · G3 · G2 · G1 · K", TEAL,   TINT_TEAL,
         "Fixed: Clean knee & power!",
         ["G3 (at 0 V) bounces splash back to P", "High power + tiny CGP (0.5–1.2 pF)"]),
    ]

    for idx, (cx, title, parts, accent, bg, verdict, bullets) in enumerate(cards):
        bw = 236
        f.rect(cx, 72, bw, 314, bg if idx == 2 else TINT_SLATE,
               "#8ec5ca" if idx == 2 else GRID, 10)
        f.text(cx + bw / 2, 95, title, accent if idx > 0 else INK, 14, "middle", bold=True)
        f.text(cx + bw / 2, 112, parts, MUTED, 10.8, "middle", bold=True)

        # Glass bulb centered in card
        gx = cx + 48
        f.content.append(
            f'<rect x="{gx}" y="122" width="140" height="162" rx="64" '
            f'fill="white" stroke="#9bb2c0" stroke-width="2"/>'
        )

        # Electrodes inside glass
        px_l, px_r = gx + 34, gx + 106
        mid = gx + 70
        # Plate P at top
        f.rect(px_l, 138, 72, 12, INK, radius=3)
        f.text(mid, 147, "P (Plate)", "white", 9.5, "middle", bold=True)
        # Cathode K at bottom
        f.rect(px_l + 2, 252, 68, 13, ORANGE, radius=4)
        f.text(mid, 262, "K (hot 0 V)", "white", 9.2, "middle", bold=True)

        if idx == 0:
            # Triode: just G
            f.content.append(
                f'<line x1="{px_l - 2}" y1="216" x2="{px_r + 2}" y2="216" '
                f'stroke="{ORANGE}" stroke-width="3.6" stroke-dasharray="9 6"/>'
            )
            f.text(px_r + 8, 220, "G", ORANGE, 10.5, "start", bold=True)
            for ax in (mid - 18, mid, mid + 18):
                f.arrow(ax, 248, ax, 155, TEAL, 1.7)
            # Miller feedback loop arrow between P and G
            f.arrow(px_l - 8, 148, px_l - 8, 212, ORANGE, 1.6)
            f.text(px_l - 12, 184, "CGP", ORANGE, 9.2, "end", bold=True)
        elif idx == 1:
            # Tetrode: G1 + G2 + secondary splash-back arrow!
            f.content.append(
                f'<line x1="{px_l - 2}" y1="224" x2="{px_r + 2}" y2="224" '
                f'stroke="{ORANGE}" stroke-width="3.4" stroke-dasharray="9 6"/>'
            )
            f.text(px_r + 6, 228, "G1", ORANGE, 9.8, "start", bold=True)
            f.content.append(
                f'<line x1="{px_l - 2}" y1="190" x2="{px_r + 2}" y2="190" '
                f'stroke="{TEAL}" stroke-width="3.4" stroke-dasharray="9 6"/>'
            )
            f.text(px_r + 6, 194, "G2", TEAL, 9.8, "start", bold=True)
            for ax in (mid - 16, mid + 16):
                f.arrow(ax, 248, ax, 155, TEAL, 1.7)
            # Secondary electron splashing backwards from P to G2!
            f.arrow(mid, 152, mid, 185, ORANGE, 2.2)
            _halo_text(f, mid, 173, "splash!", ORANGE, 9.2, "middle", True)
        else:
            # Pentode: G1 + G2 + G3 (tied to K!) bouncing splash back up to P!
            f.content.append(
                f'<line x1="{px_l - 2}" y1="228" x2="{px_r + 2}" y2="228" '
                f'stroke="{ORANGE}" stroke-width="3.2" stroke-dasharray="9 6"/>'
            )
            f.text(px_r + 6, 232, "G1", ORANGE, 9.6, "start", bold=True)
            f.content.append(
                f'<line x1="{px_l - 2}" y1="200" x2="{px_r + 2}" y2="200" '
                f'stroke="{TEAL}" stroke-width="3.2" stroke-dasharray="9 6"/>'
            )
            f.text(px_r + 6, 204, "G2", TEAL, 9.6, "start", bold=True)
            f.content.append(
                f'<line x1="{px_l - 2}" y1="173" x2="{px_r + 2}" y2="173" '
                f'stroke="{INDIGO}" stroke-width="3.0" stroke-dasharray="12 8"/>'
            )
            f.text(px_r + 6, 177, "G3", INDIGO, 9.6, "start", bold=True)
            # Internal wire tying G3 to K on left inside glass
            f.content.append(
                f'<polyline points="{px_l - 2},173 {gx + 16},173 {gx + 16},258 {px_l + 2},258" '
                f'fill="none" stroke="{INDIGO}" stroke-width="1.8"/>'
            )
            for ax in (mid - 23, mid + 23):
                f.arrow(ax, 248, ax, 155, TEAL, 1.7)
            # Bounced back UP to Plate!
            f.arrow(mid, 170, mid, 153, INDIGO, 2.0)
            _halo_text(f, mid, 165, "bounce!", INDIGO, 8.8, "middle", True)

        # Verdict pill + 2 short bullets
        pill_bg = TINT_ORANGE if idx == 1 else (TINT_TEAL if idx == 2 else "#e7eff4")
        f.rect(cx + 14, 294, bw - 28, 22, pill_bg, radius=11)
        f.text(cx + bw / 2, 309, verdict, accent if idx > 0 else INK, 10.6, "middle", bold=True)
        f.text(cx + bw / 2, 336, "• " + bullets[0], INK, 10.2, "middle")
        f.text(cx + bw / 2, 355, "• " + bullets[1], MUTED, 10.0, "middle")

        if idx < 2:
            f.arrow(cx + bw + 2, 224, cx + bw + 18, 224, ORANGE, 2.4)

    # Bottom explanatory bar about 4 SPICE pins
    f.rect(26, 400, 748, 36, TINT_ORANGE, "#eccbb9", 7)
    f.text(400, 415,
           "Why does a 5-electrode pentode only have 4 pins (P, G2, G1, K) in SpiceSharpParser?",
           ORANGE, 11.6, "middle", bold=True)
    f.text(400, 430,
           "Because the 5th electrode (Suppressor G3, or beam-forming plates in 6L6GC/6V6GT/KT88) is permanently wired to K inside the tube!",
           INK, 10.8, "middle")

    f.diagram("pentode-evolution")


def _draw_three_modes_plot():
    f = Figure(
        "One EL34 tube, three ways to wire Screen Grid G2",
        "Comparing Pentode, Ultra-Linear (40% tap), and Triode-strapped EL34 curves intersecting at 250 V, plus the full pentode plate family with a 2.5 kΩ load line.",
        406,
    )
    f.text(26, 56, "How you wire pin G2 completely transforms the tube's resistance (rp), power, and curve shape",
           MUTED, 12.8, "start")

    # Left panel: Pentode vs UL 40% vs Triode on EL34 at Vg1 = -13.5 V
    p1 = _Panel(
        f, (58, 108, 376, 330), (0.0, 350.0), (0.0, 210.0),
        [0, 50, 100, 150, 200, 250, 300, 350], [0, 50, 100, 150, 200],
        "1. Same EL34 (Vg1 = −13.5 V), 3 G2 wirings",
        "All three cross at (250 V, 99.3 mA) — but with very different slopes!",
        "Plate voltage Vp (V)  ·  Vertical: Plate current Ip (mA)",
    )
    p1.draw_grid()

    vps = [350.0 * i / 180 for i in range(181)]
    pent = [(v, _pentode_ma(v, 250.0, -13.5)[0]) for v in vps]
    ul40 = [(v, _pentode_ma(v, max(0.0, 250.0 + 0.4 * (v - 250.0)), -13.5)[0]) for v in vps]
    tri = [(v, _pentode_ma(v, v, -13.5)[0]) for v in vps]

    p1.curve(tri, ORANGE, 2.5)
    p1.curve(ul40, INDIGO, 2.6, "7 4")
    p1.curve(pent, TEAL, 3.0)
    ip_q = _pentode_ma(250.0, 250.0, -13.5)[0]
    p1.dot(250.0, ip_q, ORANGE, 5.2)

    _halo_text(f, p1.fx(100), p1.fy(94), "Pentode (rp = 15 kΩ)", TEAL, 9.8, "middle", True)
    _halo_text(f, p1.fx(346), p1.fy(126), "Ultra-Linear 40%", INDIGO, 9.6, "end", True)
    _halo_text(f, p1.fx(346), p1.fy(112), "(rp = 2.1 kΩ)", INDIGO, 9.1, "end", False)
    _halo_text(f, p1.fx(282), p1.fy(188), "Triode (G2=P)", ORANGE, 9.8, "end", True)
    _halo_text(f, p1.fx(282), p1.fy(173), "(rp = 0.9 kΩ)", ORANGE, 9.2, "end", False)
    _halo_text(f, p1.fx(344), p1.fy(56), "Same Q-point:", INK, 9.5, "end", True)
    _halo_text(f, p1.fx(344), p1.fy(41), "250 V, 99.3 mA", INK, 9.3, "end", False)
    f.arrow(p1.fx(282), p1.fy(64), p1.fx(255), p1.fy(ip_q - 5), INK, 1.5)

    # Right panel: Full EL34 Pentode curve family + 2.5k load line + shaded knee
    p2 = _Panel(
        f, (454, 108, 772, 330), (0.0, 420.0), (0.0, 260.0),
        [0, 60, 120, 180, 240, 300, 360, 420], [0, 50, 100, 150, 200, 250],
        "2. Why pentodes make big speaker power",
        "Flat curves let Vp swing almost down to the ~60 V knee!",
        "Plate voltage Vp (V)  ·  Vertical: Plate current Ip (mA)",
    )
    p2.shade_x(0.0, 60.0, TINT_WARN, "Knee", 0.92, ORANGE, 10.0)
    p2.draw_grid()

    vps2 = [420.0 * i / 180 for i in range(181)]
    for vg1, col, w in [(0.0, "#7ea2b5", 1.7), (-5.0, "#7ea2b5", 1.7), (-10.0, "#7ea2b5", 1.7),
                        (-13.5, TEAL, 2.8), (-20.0, "#7ea2b5", 1.7), (-25.0, "#7ea2b5", 1.7)]:
        p2.curve([(v, _pentode_ma(v, 250.0, vg1)[0]) for v in vps2], col, w)

    # Labels along right side for Vg1 curves
    for vg1, txt, col, bold in [(0.0, "0V", MUTED, False), (-5.0, "−5V", MUTED, False),
                                (-10.0, "−10V", MUTED, False), (-13.5, "−13.5V", TEAL, True),
                                (-20.0, "−20V", MUTED, False), (-25.0, "−25V", MUTED, False)]:
        yval = _pentode_ma(415.0, 250.0, vg1)[0]
        if 8 < yval < 252:
            _halo_text(f, p2.fx(415), p2.fy(yval) - 5, txt, col, 9.2, "end", bold)

    # AC 2.5 kOhm load line passing through Q=(250 V, 99.3 mA): Ip(mA) = 99.3 - (Vp - 250)/2.5
    # Hits Ip=0 at Vp = 250 + 99.3*2.5 = 498 V; hits Vp=60 at Ip = 99.3 + 190/2.5 = 175.3 mA
    p2.curve([(60.0, 175.3), (420.0, 31.3)], ORANGE, 2.5, "6 4")
    p2.dot(250.0, ip_q, ORANGE, 5.2)
    p2.dot(68.0, 172.1, TEAL, 4.2)
    _halo_text(f, p2.fx(218), p2.fy(242), "2.5 kΩ speaker load line", ORANGE, 9.8, "start", True)
    _halo_text(f, p2.fx(218), p2.fy(226), "Huge swing → ~10 W Class A!", INK, 9.3, "start", False)
    f.arrow(p2.fx(228), p2.fy(218), p2.fx(165), p2.fy(138), ORANGE, 1.5)

    f.rect(26, 376, 748, 22, TINT_TEAL, "#b9dce0", 5)
    f.text(400, 391,
           "Wiring shortcut in SpiceSharpParser:  Pentode: X1 p s g 0 EL34   ·   Ultra-Linear: X1 p tap g 0 EL34   ·   Triode: X1 p p g 0 EL34",
           TEAL, 11.0, "middle", bold=True)

    f.save("pentode-three-modes", "")


def _draw_five_tubes_plot():
    f = Figure(
        "Meet all 5 built-in power pentodes & beam tetrodes",
        "Side-by-side plate curves at 250 V screen supply and plate-versus-screen current share for 6V6GT, EL84, 6L6GC, EL34, and KT88.",
        406,
    )
    f.text(26, 56, "Compare power levels at Va = Vg2 = 250 V — and notice how beam tetrodes waste less current in the screen grid!",
           MUTED, 12.6, "start")

    # Left panel: all 5 curves on shared axes at their datasheet bias
    p1 = _Panel(
        f, (58, 108, 390, 332), (0.0, 340.0), (0.0, 165.0),
        [0, 50, 100, 150, 200, 250, 300], [0, 40, 80, 120, 160],
        "1. Plate curves at datasheet bias (Vg2 = 250 V)",
        "Orange dots sit right on each tube's classic 250 V spec",
        "Plate voltage Vp (V)  ·  Vertical: Plate current Ip (mA)",
    )
    p1.draw_grid()

    vps = [340.0 * i / 160 for i in range(161)]
    label_y_nudge = {"KT88": 152, "EL34": 111, "6L6GC": 83, "EL84": 57, "6V6GT": 35}
    for name, va, vg1, mu, ex, kg1, kg2, kp, kvb, vct, kind, col in POWER_TUBES:
        pts = [(v, _pentode_ma(v, 250.0, vg1, mu, ex, kg1, kg2, kp, kvb, vct)[0]) for v in vps]
        p1.curve(pts, col, 2.7)
        ip250 = _pentode_ma(250.0, 250.0, vg1, mu, ex, kg1, kg2, kp, kvb, vct)[0]
        p1.dot(250.0, ip250, ORANGE, 4.4)
        _halo_text(f, p1.fx(334), p1.fy(label_y_nudge[name]), f"{name} ({ip250:.0f} mA)", col, 9.6, "end", True)

    # Right panel: Plate Ip vs Screen Ig2 share horizontal bars
    f.text(440, 84, "2. Where does the cathode current go?", INK, 13.5, "start", bold=True)
    f.text(440, 99, "Plate Ip (useful power) vs. Screen Ig2 (intercepted by G2)", MUTED, 11, "start")

    # Legend pills
    f.rect(440, 109, 108, 18, TINT_TEAL, "#98ccd1", 9)
    f.text(494, 122, "Plate Ip (mA)", TEAL, 9.8, "middle", bold=True)
    f.rect(558, 109, 118, 18, TINT_ORANGE, "#e5baa4", 9)
    f.text(617, 122, "Screen Ig2 (mA)", ORANGE, 9.8, "middle", bold=True)

    bx0, max_w = 510.0, 210.0
    max_tot = 155.0
    y = 148
    for name, va, vg1, mu, ex, kg1, kg2, kp, kvb, vct, kind, col in reversed(POWER_TUBES):
        ip, ig2 = _pentode_ma(va, va, vg1, mu, ex, kg1, kg2, kp, kvb, vct)
        share = ig2 / (ip + ig2) * 100.0
        w_ip = max_w * (ip / max_tot)
        w_ig2 = max(4.0, max_w * (ig2 / max_tot))

        f.text(502, y + 4, name, INK, 11.2, "end", bold=True)
        f.text(502, y + 17, kind, MUTED, 9.2, "end")

        # Plate bar + Screen bar stacked cleanly
        f.rect(f"{bx0:.1f}", f"{y - 6:.1f}", f"{w_ip:.1f}", "18", TEAL, radius=3)
        f.rect(f"{bx0 + w_ip + 2:.1f}", f"{y - 6:.1f}", f"{w_ig2:.1f}", "18", ORANGE, radius=3)

        # Readout right beside stacked bar
        _halo_text(f, bx0 + w_ip + w_ig2 + 8, y + 6, f"{ip:.0f} + {ig2:.1f} mA", INK, 9.5, "start", True)
        f.text(bx0 + w_ip + w_ig2 + 8, y + 18, f"({share:.1f}% screen)", ORANGE if share > 9.5 else TEAL, 9.2, "start", bold=True)
        y += 38

    f.rect(440, 344, 334, 48, TINT_SLATE, GRID, 7)
    f.text(607, 360, "Why do KT88 & 6L6GC waste less in G2?", INK, 10.6, "middle", bold=True)
    f.text(607, 375, "Beam tetrodes align G1 & G2 wires so electrons fly in focused", MUTED, 9.7, "middle")
    f.text(607, 387, "sheets straight between the screen wires instead of hitting them!", MUTED, 9.7, "middle")

    f.save("pentode-five-tubes", "")


def draw():
    _draw_evolution_diagram()
    _draw_three_modes_plot()
    _draw_five_tubes_plot()


if __name__ == "__main__":
    draw()
