"""Beginner diagrams for the Power Tubes Junior Guide & Lab."""
import math

from koren_guide import (
    _Panel,
    _halo_text,
    _pentode_ma,
    _triode_ip_ma,
    SLATE,
    TINT_ORANGE,
    TINT_SLATE,
    TINT_TEAL,
    TINT_WARN,
)
from plotting import Figure, GRID, INK, MUTED, ORANGE, TEAL

INDIGO = "#4d5e91"


def _draw_story_diagram():
    f = Figure(
        "Power tubes from zero: triodes, pentodes & the OPT gearbox",
        "Three side-by-side tube cards comparing an ECC83 small-signal triode, a 300B power triode, and an EL34 power pentode, followed by the signal chain from guitar pickup through an output transformer to an 8-ohm speaker.",
        560,
    )
    f.text(
        26, 56,
        "Small triode = volts · power triode = amps · pentode = efficient power · OPT = voltage/current gearbox",
        MUTED, 12.0, "start",
    )

    cards = [
        (
            26, "1. Small-signal triode", "ECC83 / 12AX7", SLATE, TINT_SLATE,
            "Preamp megaphone",
            ["P · G1 · K", "Tiny 1–2 mA stream", "μ ≈ 100 · rp ≈ 61 kΩ"],
            "Boosts a 50 mV guitar whisper.", "Low current — cannot move a speaker.",
        ),
        (
            278, "2. Power triode", "300B", ORANGE, TINT_ORANGE,
            "Single-ended muscle",
            ["P · G1 · K", "Dense ~59 mA stream", "μ ≈ 3.9 · rp ≈ 709 Ω"],
            "Big cathode/plate soak up ~18 W heat.", "Low gain — needs a ±60 V driver!",
        ),
        (
            530, "3. Power pentode", "EL34 / 6L6 / KT88", TEAL, TINT_TEAL,
            "Efficient powerhouse",
            ["P · G2 · G1 · K (+ G3 to K)", "~83 mA plate + 12 mA screen", "Flat curves · high rp · knee 59 V"],
            "Screen G2 pulls even when plate dips.", "G3 blocks splash-back; more power!",
        ),
    ]

    for cx, title, tube, accent, bg, role, bullets, line1, line2 in cards:
        bw = 236
        f.rect(cx, 72, bw, 306, bg, "#9bb2c0" if accent != SLATE else GRID, 11)
        f.text(cx + bw / 2, 94, title, accent if accent != SLATE else INK, 13.6, "middle", bold=True)
        f.text(cx + bw / 2, 110, tube, MUTED, 10.7, "middle", bold=True)

        gx = cx + 47
        f.content.append(
            f'<rect x="{gx}" y="122" width="142" height="156" rx="64" '
            f'fill="white" stroke="#9bb2c0" stroke-width="2"/>'
        )
        px_l, px_r = gx + 33, gx + 109
        mid = gx + 71

        # Plate P at top
        f.rect(px_l, 136, 76, 12, INK, radius=3)
        f.text(mid, 145, "P", "white", 9.8, "middle", bold=True)
        # Cathode K at bottom
        f.rect(px_l + 2, 252, 72, 13, ORANGE, radius=4)
        f.text(mid, 262, "K (hot)", "white", 9.1, "middle", bold=True)

        if accent == SLATE:
            f.content.append(
                f'<line x1="{px_l - 2}" y1="208" x2="{px_r + 2}" y2="208" '
                f'stroke="{ORANGE}" stroke-width="3.8" stroke-dasharray="9 6"/>'
            )
            f.text(px_r + 7, 212, "G1", ORANGE, 10, "start", bold=True)
            for ax in (mid - 19, mid, mid + 19):
                f.arrow(ax, 248, ax, 154, TEAL, 1.5)
        elif accent == ORANGE:
            f.content.append(
                f'<line x1="{px_l - 2}" y1="208" x2="{px_r + 2}" y2="208" '
                f'stroke="{ORANGE}" stroke-width="4.2" stroke-dasharray="9 6"/>'
            )
            f.text(px_r + 7, 212, "G1", ORANGE, 10, "start", bold=True)
            for ax in (mid - 23, mid - 8, mid + 8, mid + 23):
                f.arrow(ax, 247, ax, 154, TEAL, 2.4)
        else:
            f.content.append(
                f'<line x1="{px_l - 2}" y1="224" x2="{px_r + 2}" y2="224" '
                f'stroke="{ORANGE}" stroke-width="3.2" stroke-dasharray="9 6"/>'
            )
            f.text(px_r + 6, 228, "G1", ORANGE, 9.4, "start", bold=True)
            f.content.append(
                f'<line x1="{px_l - 2}" y1="194" x2="{px_r + 2}" y2="194" '
                f'stroke="{TEAL}" stroke-width="3.3" stroke-dasharray="9 6"/>'
            )
            f.text(px_r + 6, 198, "G2", TEAL, 9.4, "start", bold=True)
            f.content.append(
                f'<line x1="{px_l - 2}" y1="164" x2="{px_r + 2}" y2="164" '
                f'stroke="{INDIGO}" stroke-width="3.0" stroke-dasharray="12 8"/>'
            )
            f.text(px_r + 6, 168, "G3", INDIGO, 9.4, "start", bold=True)
            f.content.append(
                f'<polyline points="{px_l - 2},164 {gx + 14},164 {gx + 14},258 {px_l + 2},258" '
                f'fill="none" stroke="{INDIGO}" stroke-width="1.7"/>'
            )
            for ax in (mid - 21, mid + 21):
                f.arrow(ax, 247, ax, 154, TEAL, 2.0)

        # Role pill
        pill_bg = {"Preamp megaphone": "#e7eff4", "Single-ended muscle": "#f8dfd0",
                   "Efficient powerhouse": "#d6ecee"}[role]
        f.rect(cx + 16, 287, bw - 32, 22, pill_bg, radius=11)
        f.text(cx + bw / 2, 302, role, accent if accent != SLATE else INK, 10.3, "middle", bold=True)

        for i, bullet in enumerate(bullets):
            f.text(cx + bw / 2, 327 + i * 15, "• " + bullet, INK if i < 2 else MUTED, 9.7, "middle",
                   bold=(i == 2))
        f.text(cx + bw / 2, 368, line1, INK, 9.2, "middle")

    # Bottom: whole amplifier signal chain
    f.text(26, 412, "How the pieces fit inside ONE real amplifier:", INK, 14.2, "start", bold=True)

    chain = [
        (26, 126, "Pickup / DAC", "50 mV whisper\ntiny current", SLATE, TINT_SLATE),
        (174, 126, "Preamp + Driver", "ECC83 / 6SN7\nbuilds ±60 V swing", TEAL, TINT_TEAL),
        (322, 126, "Power tube", "300B triode or\nEL34 pentode", ORANGE, TINT_ORANGE),
        (470, 126, "OPT gearbox", "N : 1 turns\nhigh V ↔ high I", INDIGO, "#eef0f8"),
        (618, 156, "8 Ω Speaker", "needs ~1–3 A\ncone moves!", SLATE, TINT_SLATE),
    ]
    for i, (bx, bw, title, detail, accent, bg) in enumerate(chain):
        f.rect(bx, 430, bw, 82, bg, "#c3d5df", 9)
        f.text(bx + bw / 2, 452, title, accent, 11.7, "middle", bold=True)
        lines = detail.split("\n")
        for j, line in enumerate(lines):
            f.text(bx + bw / 2, 471 + j * 15, line, INK, 9.7, "middle")
        if i < len(chain) - 1:
            f.arrow(bx + bw + 3, 471, bx + bw + 18, 471, ORANGE, 2.2)

    # OPT formula banner
    f.rect(26, 522, 748, 28, TINT_WARN, "#eccbb9", 7)
    f.text(
        400, 540,
        "OPT magic: N = √(Zp / Zs)   →   300B: N = √(3500 / 8) ≈ 20.9 : 1   →   8 Ω looks like 3.5 kΩ to the tube!",
        ORANGE, 10.8, "middle", bold=True,
    )

    f.diagram("power-tubes-story")


def _draw_loadline_plot():
    triode300b = (4.07, 1.23, 573.0, 43.5, 4000.0, -6.0)
    el34 = (10.8, 1.296, 650.0, 1629.0, 114.0, 58.9, 2.1)

    def ip300(vp, vg):
        return _triode_ip_ma(vp, vg, *triode300b)

    def ipel34(vp, vg1, vg2=250.0):
        return _pentode_ma(vp, vg2, vg1, *el34)[0]

    f = Figure(
        "Power stage plate curves: 300B triode vs. EL34 pentode",
        "Left: 300B plate curves with a 3.5-kilohm load line through the 300 V, 59 mA operating point. Right: EL34 pentode plate curves with a 2.5-kilohm load line, 59 V knee, and operating point. Bottom banner summarizes the pentode, ultra-linear, and triode-strapped power modes.",
        516,
    )
    f.text(
        26, 56,
        "Tube current swing × OPT reflected load R_ac = big voltage swing · P_out = Vrms² / R_ac",
        MUTED, 11.9, "start",
    )

    # ---------- Left panel: 300B SET ----------
    p1 = _Panel(
        f, (58, 104, 386, 342), (0.0, 550.0), (0.0, 200.0),
        [0, 100, 200, 300, 400, 500], [0, 50, 100, 150, 200],
        "1. 300B power triode (Single-Ended)",
        "300 V · −61 V · 59 mA (17.8 W). Load 3.5 kΩ : 8 Ω = 20.9 : 1.",
        "Plate-to-cathode voltage Vp (V)  ·  Vertical: Plate current Ip (mA)",
    )
    p1.shade_x(0.0, 550.0, "white", "")
    p1.draw_grid()

    # 300B plate curves
    for vg, col in [(0, ORANGE), (-20, ORANGE), (-40, SLATE), (-60, SLATE), (-80, SLATE), (-100, SLATE)]:
        pts = [(vp, ip300(vp, vg)) for vp in range(0, 551, 5)]
        p1.curve(pts, col, 2.2 if vg >= -40 else 1.8)

    # 300B load line through (300 V, 59.2 mA), slope -1/3500
    r300 = 3500.0
    ipq300 = ip300(300.0, -61.0)
    vp0, ip0 = 300.0, ipq300 / 1000.0
    def load_y(vp):
        return (ip0 + (vp0 - vp) / r300) * 1000.0
    pts = [(vp, load_y(vp)) for vp in range(0, 551, 4)]
    p1.curve(pts, TEAL, 3.0, "8 5")
    p1.dot(300.0, ipq300, ORANGE, 5.2)
    _halo_text(f, p1.fx(300.0) - 10, p1.fy(ipq300) + 20, "Q: 300 V, 59 mA", ORANGE, 9.3, "end", True)

    # Maximum-dissipation hyperbola for 300B (40 W)
    soa = [(vp, 40000.0 / vp) for vp in range(210, 551, 5)]
    p1.curve(soa, "#b42318", 1.8, "3 4")
    _halo_text(f, p1.fx(515), p1.fy(40000.0 / 515) - 7, "40 W max", "#b42318", 8.6, "end", True)

    # Mark ±60 V grid-drive endpoints along the actual curve intersection (approx from model)
    # Solved with exact Koren equations for vg = -121 V and vg = -1 V.
    p1.dot(462.1, 12.9, TEAL, 4.2)
    p1.dot(94.9, 117.9, TEAL, 4.2)
    _halo_text(f, p1.fx(472), p1.fy(24), "−121 V grid", TEAL, 8.4, "start", True)
    _halo_text(f, p1.fx(94.9), p1.fy(130), "−1 V grid", TEAL, 8.4, "middle", True)
    f.text(
        p1.x0 + 8, p1.y1 - 10,
        "±60 V grid drive → ≈ 5 W, H2 ≈ 5.8% (open-loop)",
        TEAL, 9.2, "start", bold=True,
    )

    # ---------- Right panel: EL34 pentode ----------
    p2 = _Panel(
        f, (458, 104, 774, 286), (0.0, 500.0), (0.0, 250.0),
        [0, 100, 200, 300, 400, 500], [0, 50, 100, 150, 200, 250],
        "2. EL34 power pentode (G2 = +250 V)",
        "250 V · −15 V · 83 mA + 12.4 mA screen. Load 2.5 kΩ.",
        "Plate-to-cathode voltage Vp (V)  ·  Plate current Ip (mA)",
    )
    p2.shade_x(0.0, 58.9, TINT_ORANGE, "")
    p2.draw_grid()
    f.text(p2.fx(29), p2.fy(232), "KNEE", ORANGE, 8.8, "middle", bold=True)
    f.text(p2.fx(29), p2.fy(218), "< 59 V", ORANGE, 8.1, "middle", bold=True)

    for vg, col in [(0, TEAL), (-5, TEAL), (-10, TEAL), (-15, TEAL), (-20, SLATE), (-25, SLATE)]:
        pts = [(vp, ipel34(vp, vg)) for vp in range(0, 501, 4)]
        p2.curve(pts, col, 2.3 if vg >= -15 else 1.8)
        y = ipel34(345, vg)
        if y <= 244:
            _halo_text(f, p2.fx(345) + 3, p2.fy(y) - 3, f"{str(vg).replace('-', '−')} V", col if vg >= -15 else MUTED, 8.4, "start", True)

    r34 = 2500.0
    ipq34 = ipel34(250.0, -15.0)
    vp0b, ip0b = 250.0, ipq34 / 1000.0
    def load_y34(vp):
        return (ip0b + (vp0b - vp) / r34) * 1000.0
    p2.curve([(vp, load_y34(vp)) for vp in range(0, 501, 4)], ORANGE, 3.0, "8 5")
    p2.dot(250.0, ipq34, TEAL, 5.0)
    _halo_text(f, p2.fx(250.0) - 8, p2.fy(ipq34) + 18, "Q: 250 V, 83 mA", TEAL, 9.0, "end", True)
    _halo_text(f, p2.fx(440), p2.fy(load_y34(440)) - 6, "2.5 kΩ load line", ORANGE, 8.9, "end", True)

    # Small mode summary box below right panel
    f.rect(458, 352, 316, 94, TINT_SLATE, GRID, 9)
    f.text(474, 371, "Same EL34, three G2 wirings (push-pull pair, ~400 V B+):", INK, 9.6, "start", bold=True)
    modes = [
        ("Pentode (G2 → +250 V)", "40 W · rp 15 kΩ · punch", TEAL),
        ("Ultra-Linear (43% tap)", "32 W · rp 2.1 kΩ · HiFi", INDIGO),
        ("Triode-strapped (G2 → P)", "18 W · rp 0.9 kΩ · warm", ORANGE),
    ]
    for i, (name, detail, col) in enumerate(modes):
        y = 389 + i * 17
        f.dot(470, y, col)
        f.text(480, y + 3, name, col, 8.7, "start", bold=True)
        f.text(760, y + 3, detail, MUTED, 8.5, "end")

    # Bottom explanatory banner
    f.rect(58, 388, 328, 76, TINT_TEAL, "#b5dce0", 9)
    f.text(74, 407, "Why the triode sags and the pentode keeps pulling:", INK, 9.6, "start", bold=True)
    f.text(74, 424, "Drop Vp by ~150 V at fixed grid bias:", MUTED, 8.7, "start")
    f.text(74, 441, "• 300B: 59 mA → ~0 mA (plate pull fades!)", ORANGE, 8.7, "start", bold=True)
    f.text(74, 457, "• EL34: 83 mA → ~75 mA (G2 keeps pulling!)", TEAL, 8.7, "start", bold=True)

    f.text(
        400, 500,
        "Read the load line: Q point = idle bias · steeper line = smaller load impedance · stay below Pmax and above the knee.",
        INK, 10.3, "middle", bold=True,
    )

    f.save("power-tubes-loadline", "")


def draw():
    _draw_story_diagram()
    _draw_loadline_plot()


if __name__ == "__main__":
    draw()
