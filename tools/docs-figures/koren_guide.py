"""Visual beginner's guide diagrams and plots for the Koren vacuum-tube model."""
import math
import re
from xml.sax.saxutils import escape

from plotting import (Figure, GRID, INK, MUTED, ORANGE, TEAL, fit_font_size)

SLATE = "#5c869c"
TINT_TEAL = "#edf6f7"
TINT_ORANGE = "#fdf2ec"
TINT_SLATE = "#f3f7fa"
TINT_WARN = "#fff4e5"


def _fmt(value):
    return f"{value:g}".replace("-", "−")


def _softplus(x):
    return math.log(1.0 + math.exp(min(30.0, x))) + max(x - 30.0, 0.0)


def _triode_ip_ma(vp, vg, mu=105.6, ex=1.356, kg1=1381.0, kp=665.0, kvb=3288.0, vct=0.421):
    x = kp * (1.0 / mu + (vg + vct) / math.sqrt(kvb + vp * vp))
    sp = _softplus(x)
    e1 = max(vp, 0.0) * sp / kp
    return (2.0 / kg1) * (e1 ** ex) * 1e3


def _textbook_ip_ma(vp, vg, mu=105.6, ex=1.356, kg1=1381.0, vct=0.421):
    e1 = max(vp / mu + vg + vct, 0.0)
    return (2.0 / kg1) * (e1 ** ex) * 1e3


def _pentode_ma(vp, vg2, vg1, mu=10.8, ex=1.296, kg1=650.0, kg2=1629.0,
                kp=114.0, kvb=58.9, vct=2.1, naive_vct=False):
    if naive_vct:
        x = kp * (1.0 / mu + (vg1 + vct) / math.sqrt(1.0 + vg2 * vg2))
    else:
        x = kp * (
            1.0 / mu
            + vg1 / math.sqrt(1.0 + vg2 * vg2)
            + vct * vg2 / (1.0 + kvb * kvb + vg2 * vg2)
        )
    sp = _softplus(x)
    e1 = max(vg2, 0.0) * sp / kp
    ip = (2.0 / kg1) * (max(e1, 0.0) ** ex) * math.atan(max(vp, 0.0) / kvb) * 1e3
    ig2 = (1.0 / kg2) * (max(e1, 0.0) ** ex) * 1e3
    return ip, ig2


def _halo_text(f, x, y, text, color, size=11.0, anchor="start", bold=False):
    f.content.append(
        f'<text x="{x:.2f}" y="{y:.2f}" text-anchor="{anchor}" font-size="{size}" '
        f'font-weight="{700 if bold else 400}" fill="{color}" '
        f'stroke="white" stroke-width="3.5" stroke-linejoin="round" paint-order="stroke">'
        f'{escape(str(text))}</text>'
    )


def _clip_polyline(points, xmin, xmax, ymin, ymax):
    """Clip a curve to the panel plot box."""
    segments = []
    cur = []
    for (x0, y0), (x1, y1) in zip(points, points[1:]):
        dx, dy = x1 - x0, y1 - y0
        t0, t1 = 0.0, 1.0
        inside = True
        for p, q in ((-dx, x0 - xmin), (dx, xmax - x0), (-dy, y0 - ymin), (dy, ymax - y0)):
            if p == 0:
                if q < 0:
                    inside = False
                    break
            else:
                r = q / p
                if p < 0:
                    if r > t1:
                        inside = False
                        break
                    if r > t0:
                        t0 = r
                else:
                    if r < t0:
                        inside = False
                        break
                    if r < t1:
                        t1 = r
        if not inside:
            if len(cur) >= 2:
                segments.append(cur)
            cur = []
            continue
        p0 = (x0 + t0 * dx, y0 + t0 * dy)
        p1 = (x0 + t1 * dx, y0 + t1 * dy)
        if not cur:
            cur.append(p0)
        elif abs(cur[-1][0] - p0[0]) > 1e-9 or abs(cur[-1][1] - p0[1]) > 1e-9:
            if len(cur) >= 2:
                segments.append(cur)
            cur = [p0]
        cur.append(p1)
        if t1 < 1.0:
            if len(cur) >= 2:
                segments.append(cur)
            cur = []
    if len(cur) >= 2:
        segments.append(cur)
    return segments


NICE_FREQUENCIES = (
    1, 2, 5, 10, 20, 50, 100, 200, 500,
    1e3, 2e3, 5e3, 1e4, 2e4, 5e4, 1e5, 2e5, 5e5,
    1e6, 2e6, 5e6, 1e7,
)


def _hz_tick_label(log_hz):
    hz = 10.0 ** log_hz
    nice = min(NICE_FREQUENCIES, key=lambda value: abs(math.log10(value) - log_hz))
    if nice >= 1e6:
        return f"{nice / 1e6:g}M"
    if nice >= 1e3:
        return f"{nice / 1e3:g}k"
    if nice >= 1:
        return f"{nice:g}"
    if nice >= 1e-3:
        return f"{nice * 1e3:g}m"
    return f"{nice:g}"


class _Panel:
    """Self-contained mini-axes helper for multi-panel SVG figures."""

    def __init__(self, fig, box, xdom, ydom, xticks, yticks, title, subtitle="", xlabel="",
                 tick_size=11, title_size=13.5, sub_size=11, xtick_labels=None, ytick_labels=None):
        self.fig = fig
        self.x0, self.y0, self.x1, self.y1 = box
        self.xmin, self.xmax = xdom
        self.ymin, self.ymax = ydom
        self.fx = lambda x: self.x0 + (self.x1 - self.x0) * (x - self.xmin) / (self.xmax - self.xmin)
        self.fy = lambda y: self.y1 - (self.y1 - self.y0) * (y - self.ymin) / (self.ymax - self.ymin)

        panel_w = self.x1 - self.x0
        max_hdr_w = min(panel_w + 18.0, 782.0 - self.x0)
        fitted_title = fit_font_size(title, max_hdr_w, title_size, bold=True, min_size=9.0)
        fig.text(self.x0, self.y0 - (24 if subtitle else 10), title, INK, fitted_title, "start", bold=True)
        if subtitle:
            fitted_sub = fit_font_size(subtitle, max_hdr_w, sub_size, bold=False, min_size=8.2)
            fig.text(self.x0, self.y0 - 9, subtitle, MUTED, fitted_sub, "start")

        self.xticks = xticks
        self.yticks = yticks
        is_log_frequency = (
            xtick_labels is None
            and ("log10(Frequency in Hz)" in xlabel or "log10(Hz)" in xlabel)
        )
        if is_log_frequency:
            xlabel = xlabel.replace("log10(Frequency in Hz)", "Frequency (Hz, log scale)").replace(
                "log10(Hz)", "Frequency (Hz, log scale)"
            )
            xlabel = re.sub(
                r"(Frequency \(Hz, log scale\))\s*:\s*[^·]*=.*$",
                r"\1",
                xlabel,
            )
            xtick_labels = {t: _hz_tick_label(t) for t in xticks}
        self.xtick_labels = xtick_labels or {}
        self.ytick_labels = ytick_labels or {}
        self.tick_size = tick_size
        self.xlabel = xlabel

    def shade_x(self, a, b, fill, label="", label_y_frac=0.92, label_color=MUTED, size=10.5):
        ua, ub = self.fx(max(a, self.xmin)), self.fx(min(b, self.xmax))
        self.fig.rect(f"{ua:.2f}", f"{self.y0:.2f}", f"{max(0.0, ub - ua):.2f}",
                      f"{self.y1 - self.y0:.2f}", fill)
        if label:
            ly = self.y1 - (self.y1 - self.y0) * label_y_frac
            self.fig.text((ua + ub) / 2, ly, label, label_color, size, "middle", bold=True)

    def draw_grid(self, show_x_ticks=True):
        for t in self.yticks:
            py = self.fy(t)
            self.fig.line(self.x0, py, self.x1, py, MUTED if t == 0 else GRID, 1)
            self.fig.text(self.x0 - 7, py + 4, self.ytick_labels.get(t, _fmt(t)), MUTED, self.tick_size, "end")
        for t in self.xticks:
            px = self.fx(t)
            self.fig.line(px, self.y0, px, self.y1, MUTED if t == 0 else GRID, 1)
            if show_x_ticks:
                self.fig.text(px, self.y1 + 17, self.xtick_labels.get(t, _fmt(t)), MUTED, self.tick_size, "middle")
        # Outer frame edges
        self.fig.line(self.x0, self.y0, self.x1, self.y0, GRID, 1)
        self.fig.line(self.x0, self.y1, self.x1, self.y1, MUTED if self.ymin == 0 else GRID, 1)
        self.fig.line(self.x0, self.y0, self.x0, self.y1, GRID, 1)
        self.fig.line(self.x1, self.y0, self.x1, self.y1, GRID, 1)
        if self.xlabel:
            cx = (self.x0 + self.x1) / 2
            max_xl_w = min((self.x1 - self.x0) + 32.0, 2.0 * (786.0 - cx), 2.0 * (cx - 14.0))
            xl_size = fit_font_size(self.xlabel, max_xl_w, 11.5, bold=True, min_size=8.5)
            self.fig.text(cx, self.y1 + 35, self.xlabel, MUTED, xl_size, "middle", bold=True)

    def curve(self, points, color=TEAL, width=2.6, dash=""):
        style = f' stroke-dasharray="{dash}"' if dash else ""
        for seg in _clip_polyline(points, self.xmin, self.xmax, self.ymin, self.ymax):
            coords = []
            for x, y in seg:
                u, v = self.fx(x), self.fy(y)
                if not coords or abs(u - coords[-1][0]) >= 0.8 or abs(v - coords[-1][1]) >= 0.8:
                    coords.append((u, v))
            if coords[-1] != (u, v):
                coords.append((u, v))
            path = " ".join(f"{u:.2f},{v:.2f}" for u, v in coords)
            self.fig.content.append(
                f'<polyline points="{path}" fill="none" stroke="{color}" '
                f'stroke-width="{width}" stroke-linejoin="round"{style}/>'
            )

    def dot(self, x, y, color=ORANGE, r=4.6):
        self.fig.content.append(
            f'<circle cx="{self.fx(x):.2f}" cy="{self.fy(y):.2f}" r="{r}" '
            f'fill="{color}" stroke="white" stroke-width="1.8"/>'
        )

    def hline(self, y, color=MUTED, width=1.4, dash="6 4"):
        py = self.fy(y)
        style = f' stroke-dasharray="{dash}"' if dash else ""
        self.fig.content.append(
            f'<path d="M{self.x0:.2f},{py:.2f} L{self.x1:.2f},{py:.2f}" '
            f'stroke="{color}" stroke-width="{width}"{style}/>'
        )

    def vline(self, x, color=MUTED, width=1.4, dash="5 4"):
        px = self.fx(x)
        style = f' stroke-dasharray="{dash}"' if dash else ""
        self.fig.content.append(
            f'<path d="M{px:.2f},{self.y0:.2f} L{px:.2f},{self.y1:.2f}" '
            f'stroke="{color}" stroke-width="{width}"{style}/>'
        )


def _draw_analogy_diagram():
    f = Figure(
        "Inside a vacuum tube — and Koren's 4-step pipeline",
        "Visual comparison of a triode and pentode alongside the 4-step Koren calculation using ECC83 numbers.",
        506,
    )
    f.text(26, 56, "Think of a vacuum tube as an electron faucet controlled by a wire mesh near the hot emitter",
           MUTED, 13, "start")

    # ---- Top-left card: Triode ----
    f.rect(26, 72, 362, 212, TINT_SLATE, GRID, 10)
    f.text(42, 95, "Triode (3 pins: P, G, K)", INK, 14.5, "start", bold=True)
    f.text(374, 95, "e.g. ECC83", TEAL, 12, "end", bold=True)

    # Glass bulb
    f.content.append('<rect x="48" y="108" width="118" height="142" rx="54" fill="white" stroke="#9bb2c0" stroke-width="2"/>')
    # Plate P
    f.rect(74, 126, 66, 12, INK, radius=3)
    f.text(107, 135, "P", "white", 10.5, "middle", bold=True)
    # Grid G (dashed mesh)
    f.content.append('<line x1="72" y1="184" x2="142" y2="184" stroke="#b65324" stroke-width="4" stroke-dasharray="10 6"/>')
    # Cathode K (hot emitter)
    f.rect(76, 218, 62, 13, ORANGE, radius=4)
    f.text(107, 228, "K (hot)", "white", 10, "middle", bold=True)
    # Electron upward flow arrows
    for ax in (88, 107, 126):
        f.arrow(ax, 214, ax, 144, TEAL, 1.8)

    # Callout labels inside Triode card
    f.text(180, 127, "Plate (P): +250 V", INK, 12, "start", bold=True)
    f.text(180, 142, "Pulls electrons upward", MUTED, 11, "start")

    f.text(180, 178, "Grid (G): −2 V", ORANGE, 12, "start", bold=True)
    f.text(180, 193, "Sits very close to K, so 1 V on G", MUTED, 11, "start")
    f.text(180, 207, "has MU (≈100×) more leverage!", MUTED, 11, "start")

    f.text(180, 232, "Cathode (K): 0 V", INK, 12, "start", bold=True)
    f.text(180, 247, "Heated metal boils off electrons", MUTED, 11, "start")

    f.rect(42, 256, 330, 20, TINT_TEAL, "#b9dce0", 5)
    f.text(207, 270, "Plate pull (+Vp/MU) fights grid push (Vg)", TEAL, 11, "middle", bold=True)

    # ---- Top-right card: Pentode ----
    f.rect(412, 72, 362, 212, TINT_SLATE, GRID, 10)
    f.text(428, 95, "Pentode (4 pins: P, G2, G1, K)", INK, 14.5, "start", bold=True)
    f.text(760, 95, "e.g. EL34", TEAL, 12, "end", bold=True)

    # Glass bulb
    f.content.append('<rect x="434" y="108" width="118" height="142" rx="54" fill="white" stroke="#9bb2c0" stroke-width="2"/>')
    # Plate P
    f.rect(460, 122, 66, 11, INK, radius=3)
    f.text(493, 131, "P", "white", 10, "middle", bold=True)
    # Screen Grid G2
    f.content.append('<line x1="458" y1="158" x2="528" y2="158" stroke="#087e83" stroke-width="3.6" stroke-dasharray="9 6"/>')
    # Control Grid G1
    f.content.append('<line x1="458" y1="191" x2="528" y2="191" stroke="#b65324" stroke-width="3.6" stroke-dasharray="9 6"/>')
    # Cathode K
    f.rect(462, 220, 62, 12, ORANGE, radius=4)
    f.text(493, 229, "K (hot)", "white", 9.5, "middle", bold=True)
    for ax in (474, 493, 512):
        f.arrow(ax, 216, ax, 138, TEAL, 1.8)

    # Callout labels inside Pentode card
    f.text(566, 124, "Plate (P): +250 V", INK, 12, "start", bold=True)
    f.text(566, 138, "Collects electrons via atan(Vp/KVB)", MUTED, 10.8, "start")

    f.text(566, 158, "Screen (G2): +250 V", TEAL, 12, "start", bold=True)
    f.text(566, 172, "Shields K from P & pulls electrons", MUTED, 10.8, "start")

    f.text(566, 193, "Control Grid (G1): −13.5 V", ORANGE, 12, "start", bold=True)
    f.text(566, 207, "Throttles flow just like triode G", MUTED, 10.8, "start")

    f.text(566, 228, "Cathode (K): 0 V", INK, 12, "start", bold=True)
    f.text(566, 242, "Emits electron stream", MUTED, 10.8, "start")

    f.rect(428, 256, 330, 20, TINT_TEAL, "#b9dce0", 5)
    f.text(593, 270, "G2 shields K from P → flat pentode plateau!", TEAL, 11, "middle", bold=True)

    # ---- Bottom half: 4-step pipeline ----
    f.text(26, 314, "Koren's 4-step calculation (worked ECC83 example: Vp = 250 V, Vg = −2 V)",
           INK, 14.5, "start", bold=True)

    steps = [
        (26, 168, "1. Score x", "BX node", "ON (+), knee (0), OFF (−)",
         "KP·(1/MU + (Vg+VCT)/√(KVB+Vp²))", "x = +2.20", TINT_SLATE, INK),
        (218, 168, "2. Softplus sp(x)", "Smooth ReLU", "Rounds the hard 0 corner",
         "ln(1 + exp(x))", "sp = 2.31", TINT_SLATE, INK),
        (410, 168, "3. Effective E1", "Back to volts", "Cancels KP when ON",
         "Vp · sp / KP", "E1 = 0.868 V", TINT_SLATE, INK),
        (602, 172, "4. Current Ip", "BPLATE source", "Child–Langmuir curve",
         "(2 / KG1) · E1^EX", "Ip = 1.20 mA", TINT_TEAL, TEAL),
    ]
    for idx, (bx, bw, title, tag, desc, formula, badge, bg, accent) in enumerate(steps):
        stroke = "#8ec5ca" if accent == TEAL else GRID
        f.rect(bx, 326, bw, 130, bg, stroke, 10)
        f.text(bx + bw / 2, 347, title, accent, 13, "middle", bold=True)
        f.text(bx + bw / 2, 363, tag, MUTED, 10.5, "middle")
        f.text(bx + bw / 2, 383, desc, INK, 10.8, "middle")
        f.text(bx + bw / 2, 402, formula, MUTED, 9.6 if idx == 0 else 10.5, "middle")
        # Result pill
        pill_fill = TEAL if accent == TEAL else INK
        f.rect(bx + 24, 417, bw - 48, 26, pill_fill, radius=13)
        f.text(bx + bw / 2, 434, badge, "white", 12, "middle", bold=True)
        if idx < 3:
            f.arrow(bx + bw + 3, 391, bx + bw + 21, 391, ORANGE, 2.4)

    f.rect(26, 468, 748, 26, TINT_ORANGE, "#eccbb9", 6)
    f.text(400, 485,
           "Pentode shortcut: run the exact same Steps 1–3 using Vg2 instead of Vp, then multiply Step 4 by atan(Vp / KVB).",
           ORANGE, 11.8, "middle", bold=True)

    f.diagram("koren-tube-analogy")


def _draw_softplus_plot():
    f = Figure(
        "Why Koren uses Softplus instead of max(x, 0)",
        "Comparing sharp max(x, 0) against smooth Softplus ln(1 + exp(x)) both mathematically and on a real ECC83 curve.",
        390,
    )
    f.text(26, 56, "One smooth function fixes SPICE Newton convergence AND matches real tube cutoff curves",
           MUTED, 13, "start")

    # Left panel: ReLU vs Softplus
    p1 = _Panel(
        f, (60, 106, 372, 322), (-5.0, 5.0), (0.0, 5.8),
        [-4, -2, 0, 2, 4], [0, 1, 2, 3, 4, 5],
        "1. Math view: sharp max(x, 0) vs. Softplus",
        "Identical far right, smooth bend at 0, gentle tail on left",
        "Score x (unitless)",
    )
    p1.shade_x(-5.0, -1.5, TINT_SLATE, "OFF (x < 0)", 0.935, MUTED, 10.2)
    p1.shade_x(-1.5, 1.5, TINT_WARN)
    p1.shade_x(1.5, 5.0, TINT_TEAL, "ON (x > 0)", 0.935, TEAL, 10.2)
    p1.draw_grid()
    f.text(p1.fx(0.18), p1.fy(5.42), "Knee", ORANGE, 10.0, "start", bold=True)

    xs = [-5.0 + 10.0 * i / 200 for i in range(201)]
    p1.curve([(x, max(x, 0.0)) for x in xs], ORANGE, 2.3, "7 4")
    p1.curve([(x, _softplus(x)) for x in xs], TEAL, 3.0)
    p1.dot(0.0, math.log(2.0), ORANGE, 4.5)

    _halo_text(f, p1.fx(1.25), p1.fy(0.32), "(0, 0.69) smooth!", TEAL, 10.0, "start", True)
    _halo_text(f, p1.fx(0.18), p1.fy(4.35), "Softplus ln(1+eˣ)", TEAL, 10.2, "start", True)
    _halo_text(f, p1.fx(4.85), p1.fy(1.55), "Sharp max(x, 0)", ORANGE, 10.2, "end", True)
    # Arrow to kink at (0,0)
    f.arrow(p1.fx(-2.0), p1.fy(2.05), p1.fx(-0.15), p1.fy(0.15), ORANGE, 1.8)
    _halo_text(f, p1.fx(-4.75), p1.fy(3.15), "Sharp corner breaks", ORANGE, 9.8, "start", True)
    _halo_text(f, p1.fx(-4.75), p1.fy(2.62), "SPICE derivatives!", ORANGE, 9.8, "start", True)

    # Right panel: Real ECC83 textbook vs Koren
    p2 = _Panel(
        f, (454, 106, 768, 322), (-4.5, 0.0), (0.0, 6.2),
        [-4, -3, -2, -1, 0], [0, 1, 2, 3, 4, 5, 6],
        "2. Real ECC83 transfer curve at Vp = 250 V",
        "Same when ON, realistic smooth cutoff tail when OFF",
        "Grid voltage Vg (V)  ·  Vertical: Plate current Ip (mA)",
    )
    p2.draw_grid()

    vgs = [-4.5 + 4.5 * i / 200 for i in range(201)]
    p2.curve([(vg, _textbook_ip_ma(250.0, vg)) for vg in vgs], ORANGE, 2.3, "7 4")
    p2.curve([(vg, _triode_ip_ma(250.0, vg)) for vg in vgs], TEAL, 3.0)
    ip_q = _triode_ip_ma(250.0, -2.0)
    p2.dot(-2.0, ip_q, ORANGE, 5.0)

    _halo_text(f, p2.fx(-2.05), p2.fy(2.65), "Datasheet point", ORANGE, 10.3, "end", True)
    _halo_text(f, p2.fx(-2.05), p2.fy(2.18), "(−2 V, 1.20 mA)", ORANGE, 9.9, "end", False)
    f.arrow(p2.fx(-2.30), p2.fy(2.02), p2.fx(-2.04), p2.fy(ip_q + 0.14), ORANGE, 1.5)
    _halo_text(f, p2.fx(-1.25), p2.fy(4.85), "Koren ECC83", TEAL, 10.8, "end", True)
    _halo_text(f, p2.fx(-0.12), p2.fy(1.75), "1930s textbook", ORANGE, 10.0, "end", True)
    _halo_text(f, p2.fx(-0.12), p2.fy(1.25), "max(E1, 0)^EX", ORANGE, 9.6, "end", False)

    # Callout on hard cutoff vs smooth tail (cleanly separated in upper-left)
    f.arrow(p2.fx(-3.45), p2.fy(1.05), p2.fx(-2.85), p2.fy(0.16), ORANGE, 1.6)
    _halo_text(f, p2.fx(-4.35), p2.fy(1.55), "Textbook hits hard 0", ORANGE, 9.8, "start", True)
    _halo_text(f, p2.fx(-4.35), p2.fy(1.12), "Koren curves smoothly", TEAL, 9.8, "start", True)

    f.save("koren-softplus", "")


def _draw_triode_knobs_plot():
    f = Figure(
        "Turn one knob at a time: what each Koren parameter does",
        "Six-panel sensitivity chart on ECC83 showing how varying MU, KG1, EX, KP, KVB, and VCT individually reshapes plate current.",
        634,
    )
    # Shared legend strip under title
    f.text(26, 56, "Baseline = ECC83 (teal); each panel varies ONE parameter:", MUTED, 12.2, "start")
    lx = 446
    f.content.append(f'<line x1="{lx}" y1="52" x2="{lx + 26}" y2="52" stroke="{SLATE}" stroke-width="2.4" stroke-dasharray="6 4"/>')
    f.text(lx + 32, 56, "Lower", SLATE, 11.5, "start", bold=True)
    lx = 524
    f.content.append(f'<line x1="{lx}" y1="52" x2="{lx + 26}" y2="52" stroke="{TEAL}" stroke-width="3"/>')
    f.text(lx + 32, 56, "ECC83 default", TEAL, 11.5, "start", bold=True)
    lx = 654
    f.content.append(f'<line x1="{lx}" y1="52" x2="{lx + 26}" y2="52" stroke="{ORANGE}" stroke-width="2.6"/>')
    f.text(lx + 32, 56, "Higher", ORANGE, 11.5, "start", bold=True)

    cols = [(52, 266), (306, 520), (560, 774)]
    rows = [(114, 286), (374, 546)]

    def sweep_vg(vmin, vmax, **kw):
        return [(vmin + (vmax - vmin) * i / 140, _triode_ip_ma(250.0, vmin + (vmax - vmin) * i / 140, **kw))
                for i in range(141)]

    def sweep_vp(vmin, vmax, vg, **kw):
        return [(vmin + (vmax - vmin) * i / 140, _triode_ip_ma(vmin + (vmax - vmin) * i / 140, vg, **kw))
                for i in range(141)]

    # 1. MU
    p = _Panel(f, (cols[0][0], rows[0][0], cols[0][1], rows[0][1]), (-4.5, 0.0), (0.0, 9.0),
               [-4, -3, -2, -1, 0], [0, 3, 6, 9],
               "1. MU — Grid leverage", "Higher MU cuts off sooner (more gain)", "Vg (V)  ·  Vp = 250 V",
               tick_size=10.5, title_size=12.8, sub_size=10.2)
    p.draw_grid()
    p.curve(sweep_vg(-4.5, 0.0, mu=75.0), SLATE, 2.2, "6 4")
    p.curve(sweep_vg(-4.5, 0.0, mu=105.6), TEAL, 2.8)
    p.curve(sweep_vg(-4.5, 0.0, mu=155.0), ORANGE, 2.4)
    _halo_text(f, p.fx(-4.3), p.fy(7.6), "MU=75", SLATE, 9.6, "start", True)
    _halo_text(f, p.fx(-4.3), p.fy(6.1), "MU=105.6", TEAL, 9.6, "start", True)
    _halo_text(f, p.fx(-4.3), p.fy(4.6), "MU=155", ORANGE, 9.6, "start", True)

    # 2. KG1
    p = _Panel(f, (cols[1][0], rows[0][0], cols[1][1], rows[0][1]), (0.0, 300.0), (0.0, 9.0),
               [0, 100, 200, 300], [0, 3, 6, 9],
               "2. KG1 — Current divider", "Higher KG1 = LESS current (denominator)", "Vp (V)  ·  Vg = −1 V",
               tick_size=10.5, title_size=12.8, sub_size=10.2)
    p.draw_grid()
    p.curve(sweep_vp(0.0, 300.0, -1.0, kg1=700.0), SLATE, 2.2, "6 4")
    p.curve(sweep_vp(0.0, 300.0, -1.0, kg1=1381.0), TEAL, 2.8)
    p.curve(sweep_vp(0.0, 300.0, -1.0, kg1=2600.0), ORANGE, 2.4)
    _halo_text(f, p.fx(14), p.fy(7.7), "KG1=700", SLATE, 9.6, "start", True)
    _halo_text(f, p.fx(288), p.fy(4.7), "1381", TEAL, 9.8, "end", True)
    _halo_text(f, p.fx(288), p.fy(1.4), "2600", ORANGE, 9.8, "end", True)

    # 3. EX
    p = _Panel(f, (cols[2][0], rows[0][0], cols[2][1], rows[0][1]), (-4.0, 0.0), (0.0, 8.5),
               [-4, -3, -2, -1, 0], [0, 2, 4, 6, 8],
               "3. EX — Curve steepness", "Higher EX bends upward more steeply", "Vg (V)  ·  Vp = 250 V",
               tick_size=10.5, title_size=12.8, sub_size=10.2)
    p.draw_grid()
    p.curve(sweep_vg(-4.0, 0.0, ex=1.15), SLATE, 2.2, "6 4")
    p.curve(sweep_vg(-4.0, 0.0, ex=1.356), TEAL, 2.8)
    p.curve(sweep_vg(-4.0, 0.0, ex=1.65), ORANGE, 2.4)
    _halo_text(f, p.fx(-3.85), p.fy(7.3), "EX=1.65", ORANGE, 9.6, "start", True)
    _halo_text(f, p.fx(-3.85), p.fy(5.9), "EX=1.356", TEAL, 9.6, "start", True)
    _halo_text(f, p.fx(-3.85), p.fy(4.5), "EX=1.15", SLATE, 9.6, "start", True)

    # 4. KP
    p = _Panel(f, (cols[0][0], rows[1][0], cols[0][1], rows[1][1]), (-4.5, -1.0), (0.0, 4.6),
               [-4, -3, -2, -1], [0, 1, 2, 3, 4],
               "4. KP — Cutoff sharpness", "Lower KP = softer, longer cutoff tail", "Vg (V) zoomed near cutoff",
               tick_size=10.5, title_size=12.8, sub_size=10.2)
    p.draw_grid()
    p.curve(sweep_vg(-4.5, -1.0, kp=150.0), SLATE, 2.2, "6 4")
    p.curve(sweep_vg(-4.5, -1.0, kp=665.0), TEAL, 2.8)
    p.curve(sweep_vg(-4.5, -1.0, kp=2500.0), ORANGE, 2.4)
    _halo_text(f, p.fx(-4.35), p.fy(3.85), "KP=150 (soft)", SLATE, 9.4, "start", True)
    _halo_text(f, p.fx(-4.35), p.fy(3.05), "KP=665", TEAL, 9.4, "start", True)
    _halo_text(f, p.fx(-4.35), p.fy(2.25), "KP=2500 (sharp)", ORANGE, 9.4, "start", True)

    # 5. KVB
    p = _Panel(f, (cols[1][0], rows[1][0], cols[1][1], rows[1][1]), (0.0, 220.0), (0.0, 2.4),
               [0, 50, 100, 150, 200], [0, 0.8, 1.6, 2.4],
               "5. KVB — Low-Vp bend", "Higher KVB lifts low-voltage curves", "Vp (V)  ·  Vg = −1.5 V",
               tick_size=10.5, title_size=12.8, sub_size=10.2)
    p.draw_grid()
    p.curve(sweep_vp(0.0, 220.0, -1.5, kvb=100.0), SLATE, 2.2, "6 4")
    p.curve(sweep_vp(0.0, 220.0, -1.5, kvb=3288.0), TEAL, 2.8)
    p.curve(sweep_vp(0.0, 220.0, -1.5, kvb=25000.0), ORANGE, 2.4)
    _halo_text(f, p.fx(10), p.fy(2.10), "KVB=25000", ORANGE, 9.5, "start", True)
    _halo_text(f, p.fx(10), p.fy(1.70), "KVB=3288", TEAL, 9.5, "start", True)
    _halo_text(f, p.fx(10), p.fy(1.30), "KVB=100", SLATE, 9.5, "start", True)

    # 6. VCT
    p = _Panel(f, (cols[2][0], rows[1][0], cols[2][1], rows[1][1]), (-4.5, 0.0), (0.0, 9.0),
               [-4, -3, -2, -1, 0], [0, 3, 6, 9],
               "6. VCT — Horizontal shift", "Slides the entire curve left or right", "Vg (V)  ·  Vp = 250 V",
               tick_size=10.5, title_size=12.8, sub_size=10.2)
    p.draw_grid()
    p.curve(sweep_vg(-4.5, 0.0, vct=-0.5), SLATE, 2.2, "6 4")
    p.curve(sweep_vg(-4.5, 0.0, vct=0.421), TEAL, 2.8)
    p.curve(sweep_vg(-4.5, 0.0, vct=1.5), ORANGE, 2.4)
    _halo_text(f, p.fx(-4.3), p.fy(7.6), "VCT=+1.5V", ORANGE, 9.6, "start", True)
    _halo_text(f, p.fx(-4.3), p.fy(6.1), "VCT=+0.42V", TEAL, 9.6, "start", True)
    _halo_text(f, p.fx(-4.3), p.fy(4.6), "VCT=−0.5V", SLATE, 9.6, "start", True)

    f.save("koren-triode-knobs", "Vertical axis in every panel: Plate current Ip (mA)")


def _draw_pentode_plot():
    f = Figure(
        "How a pentode makes a flat plateau (EL34 example)",
        "The atan(Vp / KVB) collector curve creates the pentode knee and plateau, contrasted with triode-strapped operation on the same EL34.",
        390,
    )
    f.text(26, 56, "Fixing the screen grid at 250 V decouples electron flow from Vp — leaving only the atan(Vp/KVB) knee",
           MUTED, 13, "start")

    # Left panel: atan(Vp / KVB)
    p1 = _Panel(
        f, (60, 106, 372, 322), (0.0, 300.0), (0.0, 1.95),
        [0, 60, 120, 180, 240, 300], [0, 0.5, 1.0, 1.5],
        "1. Plate collector factor: atan(Vp / KVB)",
        "Rises fast below KVB (the knee), then flattens near π/2",
        "Plate voltage Vp (V)",
    )
    p1.shade_x(0.0, 58.9, TINT_WARN, "Knee", 0.92, ORANGE, 10.2)
    p1.shade_x(58.9, 300.0, TINT_TEAL, "Flat plateau (Vp >> KVB)", 0.92, TEAL, 10.2)
    p1.draw_grid()
    p1.hline(math.pi / 2.0, INK, 1.4, "5 4")
    _halo_text(f, p1.fx(294), p1.fy(math.pi / 2.0) - 5, "Ceiling π/2 ≈ 1.57", INK, 9.8, "end", True)

    vps = [300.0 * i / 180 for i in range(181)]
    p1.curve([(v, math.atan(v / 25.0)) for v in vps], SLATE, 2.1, "6 4")
    p1.curve([(v, math.atan(v / 58.9)) for v in vps], TEAL, 3.0)
    p1.curve([(v, math.atan(v / 120.0)) for v in vps], ORANGE, 2.3)
    p1.dot(250.0, math.atan(250.0 / 58.9), ORANGE, 4.6)

    _halo_text(f, p1.fx(290), p1.fy(0.60), "KVB = 25 V (sharp)", SLATE, 9.6, "end", True)
    _halo_text(f, p1.fx(290), p1.fy(0.39), "EL34 (58.9 V)", TEAL, 9.8, "end", True)
    _halo_text(f, p1.fx(290), p1.fy(0.18), "KVB = 120 V (soft)", ORANGE, 9.6, "end", True)

    # Right panel: EL34 Pentode vs Triode-strapped
    p2 = _Panel(
        f, (454, 106, 768, 322), (0.0, 350.0), (0.0, 200.0),
        [0, 50, 100, 150, 200, 250, 300, 350], [0, 50, 100, 150, 200],
        "2. Same EL34 (Vg1 = −13.5 V): Pentode vs. Triode",
        "Connect G2 to 250 V → flat plateau; connect G2 to P → triode!",
        "Plate voltage Vp (V)  ·  Vertical: Current (mA)",
    )
    p2.draw_grid()

    vps2 = [350.0 * i / 180 for i in range(181)]
    pent_ip = [(v, _pentode_ma(v, 250.0, -13.5)[0]) for v in vps2]
    pent_ig2 = [(v, _pentode_ma(v, 250.0, -13.5)[1]) for v in vps2]
    tri_ip = [(v, _pentode_ma(v, v, -13.5)[0]) for v in vps2]

    p2.curve(pent_ig2, SLATE, 2.2, "6 4")
    p2.curve(tri_ip, ORANGE, 2.6)
    p2.curve(pent_ip, TEAL, 3.0)
    ip_q, ig2_q = _pentode_ma(250.0, 250.0, -13.5)
    p2.dot(250.0, ip_q, ORANGE, 5.2)

    _halo_text(f, p2.fx(115), p2.fy(122), "Pentode Ip (Vg2 = 250 V)", TEAL, 10.0, "middle", True)
    _halo_text(f, p2.fx(286), p2.fy(176), "Triode-strapped", ORANGE, 10.3, "end", True)
    _halo_text(f, p2.fx(286), p2.fy(160), "(G2 wired to P)", ORANGE, 9.6, "end", False)
    _halo_text(f, p2.fx(195), p2.fy(28), f"Screen Ig2 ({ig2_q:.1f} mA)", SLATE, 10.0, "start", True)
    _halo_text(f, p2.fx(344), p2.fy(64), f"Both match at 250 V", INK, 9.6, "end", True)
    _halo_text(f, p2.fx(344), p2.fy(49), f"({ip_q:.1f} mA)", INK, 9.6, "end", False)
    f.arrow(p2.fx(280), p2.fy(70), p2.fx(255), p2.fy(ip_q - 4), INK, 1.4)

    f.save("koren-pentode", "")


def _draw_safety_tricks_plot():
    f = Figure(
        "Two real-world SPICE bugs our library prevents",
        "Derivative continuity at x = 30 for min(30, x) versus min(x, 30), and pentode low-screen-voltage cutoff cleanup on EL34.",
        390,
    )
    f.text(26, 56, "Why standard-analog.lib adds two small safeguards beyond textbook Koren equations",
           MUTED, 13, "start")

    # Left panel: derivative at x = 30 tie
    p1 = _Panel(
        f, (60, 106, 372, 322), (25.0, 35.0), (-0.1, 1.35),
        [26, 28, 30, 32, 34], [0, 0.5, 1.0],
        "1. Overflow splice & slope at x = 30",
        "Above x = 30, ln(1+eˣ) = x to 13 digits — but mind the tie!",
        "Score x around the splice boundary",
    )
    p1.draw_grid()
    f.line(p1.fx(30.0), p1.fy(0.0), p1.fx(30.0), p1.fy(1.06), MUTED, 1.2, True)

    # Fixed min(30, x): slope is 1.0 everywhere
    p1.curve([(25.0, 1.0), (35.0, 1.0)], TEAL, 3.0)
    # Buggy min(x, 30): slope equals 1 everywhere EXCEPT right at x = 30 where tie collapses to 0!
    p1.curve([(25.0, 1.0), (29.85, 1.0), (30.0, 0.0), (30.15, 1.0), (35.0, 1.0)], ORANGE, 2.2, "5 4")
    p1.dot(30.0, 0.0, ORANGE, 5.2)
    p1.dot(30.0, 1.0, TEAL, 4.6)

    _halo_text(f, p1.fx(30.0), p1.fy(1.16), "Fixed min(30, x): slope = 1.0 everywhere", TEAL, 10.3, "middle", True)
    _halo_text(f, p1.fx(30.35), p1.fy(0.05), "Buggy min(x, 30) drops to 0!", ORANGE, 10.2, "start", True)

    # Explanation box cleanly in left half (unobstructed spike at x = 30!)
    bx0, bx1 = p1.fx(25.25), p1.fx(29.65)
    by0, by1 = p1.fy(0.76), p1.fy(0.20)
    f.rect(f"{bx0:.2f}", f"{by0:.2f}", f"{bx1 - bx0:.2f}", f"{by1 - by0:.2f}", TINT_SLATE, GRID, 6)
    cx = (bx0 + bx1) / 2
    f.text(cx, by0 + 18, "Why split at x = 30?", INK, 10.3, "middle", bold=True)
    f.text(cx, by0 + 36, "Past x = 709, exp(x)", MUTED, 9.7, "middle")
    f.text(cx, by0 + 50, "overflows to ∞ (NaN).", MUTED, 9.7, "middle")
    f.text(cx, by0 + 66, "A straight line above 30", MUTED, 9.7, "middle")
    f.text(cx, by0 + 80, "stays exact & safe.", MUTED, 9.7, "middle")

    # Right panel: low-Vg2 pentode bug on EL34 at Vg1 = -1.5 V
    p2 = _Panel(
        f, (454, 106, 768, 322), (0.0, 35.0), (0.0, 23.5),
        [0, 5, 10, 15, 20, 25, 30, 35], [0, 5, 10, 15, 20],
        "2. Low screen-voltage fix (EL34, Vg1 = −1.5 V)",
        "Splitting VCT stops false conduction when Vg2 is small",
        "Screen voltage Vg2 (V)  ·  Vertical: Plate current Ip (mA)",
    )
    p2.shade_x(0.0, 14.0, TINT_WARN, "Should be OFF", 0.93, ORANGE, 10.2)
    p2.draw_grid()

    vg2s = [35.0 * i / 180 for i in range(181)]
    naive_pts = [(v, _pentode_ma(250.0, v, -1.5, naive_vct=True)[0]) for v in vg2s]
    fixed_pts = [(v, _pentode_ma(250.0, v, -1.5, naive_vct=False)[0]) for v in vg2s]

    p2.curve(naive_pts, ORANGE, 2.5, "7 4")
    p2.curve(fixed_pts, TEAL, 3.0)
    naive_10 = _pentode_ma(250.0, 10.0, -1.5, naive_vct=True)[0]
    p2.dot(10.0, naive_10, ORANGE, 4.5)
    p2.dot(10.0, _pentode_ma(250.0, 10.0, -1.5, naive_vct=False)[0], TEAL, 4.5)

    _halo_text(f, p2.fx(1.2), p2.fy(16.2), "Naive VCT/√(1+Vg2²)", ORANGE, 10.0, "start", True)
    _halo_text(f, p2.fx(1.2), p2.fy(14.1), "leaks 7.1 mA at 10 V!", ORANGE, 9.7, "start", False)
    f.arrow(p2.fx(7.0), p2.fy(13.0), p2.fx(9.6), p2.fy(naive_10 + 0.7), ORANGE, 1.5)
    _halo_text(f, p2.fx(34.3), p2.fy(3.2), "Split VCT:", TEAL, 9.6, "end", True)
    _halo_text(f, p2.fx(34.3), p2.fy(1.4), "0 mA in cutoff", TEAL, 9.2, "end", False)

    f.save("koren-safety-tricks", "")


def _solve_ecc83_loadline_vp(vg, bplus=250.0, rp=100e3):
    lo, hi = 0.0, bplus
    for _ in range(60):
        mid = 0.5 * (lo + hi)
        ip_a = _triode_ip_ma(mid, vg) * 1e-3
        if mid + ip_a * rp > bplus:
            hi = mid
        else:
            lo = mid
    return 0.5 * (lo + hi)


def _draw_amplifier_story_plot():
    f = Figure(
        "How a tube turns a tiny music wiggle into a giant signal",
        "ECC83 common-cathode amplifier with B+ = 250 V and Rp = 100 kΩ showing the DC load line, Q-point, 59x inverted output swing, and gentle H2 warmth.",
        420,
    )
    f.text(26, 56, "ECC83 with a 250 V supply and 100 kΩ resistor: ±0.5 V on the grid swings the plate by 58.8 V (inverted!)",
           MUTED, 12.8, "start")

    # Left panel: Load line on ECC83 plate curves
    p1 = _Panel(
        f, (58, 108, 384, 342), (0.0, 260.0), (0.0, 2.75),
        [0, 50, 100, 150, 200, 250], [0, 0.5, 1.0, 1.5, 2.0, 2.5],
        "1. The tube map + straight Ohm's law load line",
        "The operating dot can ONLY slide along the orange resistor line",
        "Plate voltage Vp (V)  ·  Vertical: Current Ip (mA)",
    )
    p1.draw_grid()

    vps = [260.0 * i / 130 for i in range(131)]
    for vg in (-0.5, -1.0, -1.5, -2.0, -2.5):
        pts = [(v, _triode_ip_ma(v, vg)) for v in vps]
        is_q = abs(vg + 1.5) < 1e-6
        p1.curve(pts, TEAL if is_q else "#96b3c2", 2.4 if is_q else 1.5)

    # Curve labels on right / top edges
    _halo_text(f, p1.fx(142), p1.fy(2.42), "Vg=−0.5V", MUTED, 9.2, "end", False)
    _halo_text(f, p1.fx(196), p1.fy(2.58), "−1.0V", MUTED, 9.0, "end", False)
    _halo_text(f, p1.fx(254), p1.fy(2.36), "−1.5V", TEAL, 9.3, "end", True)
    _halo_text(f, p1.fx(254), p1.fy(1.42), "−2.0V", MUTED, 9.0, "end", False)
    _halo_text(f, p1.fx(254), p1.fy(0.18), "−2.5V", MUTED, 9.0, "end", False)

    # Straight DC Load Line: Ip(mA) = (250 - Vp) / 100
    p1.curve([(0.0, 2.5), (250.0, 0.0)], ORANGE, 2.4, "6 4")

    # Active swing segment (-1.0 V to -2.0 V) highlighted in bold teal
    vp_hi = _solve_ecc83_loadline_vp(-1.0)
    ip_hi = (250.0 - vp_hi) / 100.0
    vp_q = _solve_ecc83_loadline_vp(-1.5)
    ip_q = (250.0 - vp_q) / 100.0
    vp_lo = _solve_ecc83_loadline_vp(-2.0)
    ip_lo = (250.0 - vp_lo) / 100.0

    p1.curve([(vp_hi, ip_hi), (vp_lo, ip_lo)], INK, 4.2)
    p1.dot(vp_hi, ip_hi, TEAL, 4.5)
    p1.dot(vp_lo, ip_lo, TEAL, 4.5)
    p1.dot(vp_q, ip_q, ORANGE, 5.6)

    _halo_text(f, p1.fx(18), p1.fy(2.38), "100 kΩ load line", ORANGE, 9.6, "start", True)
    _halo_text(f, p1.fx(156), p1.fy(1.28), "−1.0 V", TEAL, 9.3, "start", True)
    _halo_text(f, p1.fx(224), p1.fy(0.56), "−2.0 V", TEAL, 9.3, "start", True)
    _halo_text(f, p1.fx(10), p1.fy(0.96), "Q-point (resting)", ORANGE, 9.4, "start", True)
    _halo_text(f, p1.fx(10), p1.fy(0.76), "172 V, 0.78 mA", ORANGE, 9.0, "start", False)
    f.arrow(p1.fx(108), p1.fy(0.84), p1.fx(vp_q - 8), p1.fy(ip_q), ORANGE, 1.5)

    # Right top panel: Tiny input signal Vg(t)
    p2 = _Panel(
        f, (454, 108, 770, 198), (0.0, 2.0), (-2.48, -0.52),
        [0, 0.5, 1.0, 1.5, 2.0], [-2.0, -1.5, -1.0],
        "2. Tiny input wave on Grid (Vg: ±0.5 V)",
        "Wiggles gently around −1.5 V bias (1 V peak-to-peak)",
        "",
        tick_size=10, title_size=13, sub_size=10.5,
    )
    p2.draw_grid(show_x_ticks=False)
    p2.hline(-1.5, MUTED, 1.1, "4 4")
    ts = [2.0 * i / 200 for i in range(201)]
    p2.curve([(t, -1.5 + 0.5 * math.sin(2.0 * math.pi * t)) for t in ts], ORANGE, 2.6)
    _halo_text(f, p2.fx(0.42), p2.fy(-0.80), "Grid UP (+0.5 V)", ORANGE, 9.4, "start", True)
    _halo_text(f, p2.fx(0.75), p2.fy(-2.26), "Grid DOWN (−0.5 V)", ORANGE, 9.4, "middle", True)

    # Right bottom panel: Giant inverted output Vp(t)
    p3 = _Panel(
        f, (454, 246, 770, 342), (0.0, 2.0), (120.0, 226.0),
        [0, 0.5, 1.0, 1.5, 2.0], [140, 172, 200],
        "3. Giant inverted output on Plate (Vp: 58.8 Vpp!)",
        "Bottom dips −30.8 V vs. top +28.0 V → gentle 'warm' H2!",
        "Time (milliseconds, 1 kHz tone)",
        tick_size=10, title_size=13, sub_size=10.5,
    )
    p3.draw_grid()
    p3.hline(vp_q, MUTED, 1.1, "4 4")
    # Pure symmetric reference sine wave (faint dashed) so asymmetry is visible
    amp_avg = 0.5 * ((vp_lo - vp_q) + (vp_q - vp_hi))
    p3.curve([(t, vp_q - amp_avg * math.sin(2.0 * math.pi * t)) for t in ts], "#9eb6c4", 1.7, "5 4")
    # Real Koren ECC83 plate waveform
    p3.curve([(t, _solve_ecc83_loadline_vp(-1.5 + 0.5 * math.sin(2.0 * math.pi * t))) for t in ts], TEAL, 2.9)

    _halo_text(f, p3.fx(1.25), p3.fy(127.0), "Plate DOWN (−30.8 V)", TEAL, 9.2, "middle", True)
    _halo_text(f, p3.fx(0.75), p3.fy(211.0), "Plate UP (+28.0 V)", TEAL, 9.2, "middle", True)
    _halo_text(f, p3.fx(1.75), p3.fy(211.0), "59× louder!", INK, 9.8, "middle", True)

    # Footer takeaway strip
    f.rect(26, 388, 748, 22, TINT_TEAL, "#b9dce0", 5)
    f.text(400, 403,
           "Why inverted? Raising Vg opens the tube → more current through Rp → larger voltage drop → Vp goes DOWN!",
           TEAL, 11.4, "middle", bold=True)

    f.save("koren-amplifier-story", "")


def _draw_tube_family_map():
    f = Figure(
        "Meet all 12 built-in tubes: which one does what?",
        "Beginner's visual roster of all twelve SpiceSharpParser tubes grouped by role (preamps, drivers, and power tubes) with datasheet plate current.",
        566,
    )
    f.text(26, 56, "Typical Class A plate current (log scale, 1 → 150 mA) — pick by job:",
           MUTED, 12.6, "start")

    # Legend pills
    f.rect(520, 42, 116, 20, TINT_TEAL, "#98ccd1", 10)
    f.text(578, 56, "3-pin Triode", TEAL, 10.8, "middle", bold=True)
    f.rect(646, 42, 128, 20, TINT_ORANGE, "#e5baa4", 10)
    f.text(710, 56, "4-pin Pentode", ORANGE, 10.8, "middle", bold=True)

    groups = [
        ("1. Voltage Boosters (Preamps — turn tiny mic/guitar signals into big voltages)", [
            ("ECC83 (12AX7)", 1.20, True,  "μ ≈ 100", "Highest gain; classic HiFi & guitar preamp"),
            ("ECC81 (12AT7)", 10.2, True,  "μ ≈ 61",  "High gain with extra drive; phase splitters"),
            ("ECC88 (6DJ8)",  14.9, True,  "12.6 mS", "Low-noise frame-grid preamp (runs at 90 V)"),
        ]),
        ("2. Middle-Stage Drivers (low distortion, comfortable pushing bigger loads)", [
            ("6SN7GT",        9.01, True,  "μ ≈ 20",  "Ultra-clean octal HiFi preamp & driver"),
            ("ECC82 (12AU7)", 10.5, True,  "μ ≈ 17",  "Low-gain buffer & phase inverter"),
            ("12BH7A",        11.7, True,  "μ ≈ 17",  "Beefy driver & cathode follower"),
        ]),
        ("3. Speaker Power Tubes (big current → drive an output transformer & speaker)", [
            ("6V6GT",         45.7, False, "4.1 mS",  "Sweet small combo & low-watt HiFi"),
            ("EL84 (6BQ5)",   48.2, False, "11.3 mS", "Chimey 5–15 W amp (single-ended or push-pull)"),
            ("300B",          59.3, True,  "μ ≈ 3.9", "Famous audiophile power triode (SET HiFi)"),
            ("6L6GC",         71.8, False, "5.9 mS",  "Clean American guitar & HiFi power tube"),
            ("EL34 (6CA7)",   99.3, False, "11.0 mS", "Classic British rock & 35 W HiFi power"),
            ("KT88 (6550)",   140.2, False, "11.5 mS", "Heavyweight HiFi & high-power bass"),
        ]),
    ]

    bar_x0, bar_x1 = 158.0, 408.0
    # Log scale from 0.8 mA to 180 mA
    lo_log, hi_log = math.log10(0.8), math.log10(180.0)
    fx = lambda ma: bar_x0 + (bar_x1 - bar_x0) * (math.log10(ma) - lo_log) / (hi_log - lo_log)

    y = 84
    # Subtle grid ticks across entire chart area
    tick_vals = [1, 3, 10, 30, 100]
    for tv in tick_vals:
        px = fx(tv)
        f.line(px, 76, px, 524, GRID, 1, dash=True)
        f.text(px, 541, f"{tv} mA", MUTED, 10.5, "middle")

    for gtitle, items in groups:
        f.rect(26, y - 13, 748, 22, TINT_SLATE, GRID, 5)
        f.text(36, y + 2, gtitle, INK, 11.8, "start", bold=True)
        y += 27
        for name, ip_ma, is_triode, stat, note in items:
            col = TEAL if is_triode else ORANGE
            bg = TINT_TEAL if is_triode else TINT_ORANGE
            # Tube name
            f.text(148, y + 4, name, INK, 11.5, "end", bold=True)
            # Bar
            bw = max(8.0, fx(ip_ma) - bar_x0)
            f.rect(f"{bar_x0:.1f}", f"{y - 9:.1f}", f"{bw:.1f}", "18", col, radius=4)
            # Value right next to bar
            _halo_text(f, bar_x0 + bw + 6, y + 4, f"{ip_ma:.1f} mA" if ip_ma < 20 else f"{ip_ma:.0f} mA",
                       col, 10.2, "start", True)
            # Stat badge
            f.rect(476, y - 9, 58, 18, bg, radius=9)
            f.text(505, y + 4, stat, col, 9.8, "middle", bold=True)
            # Plain-English role note
            f.text(544, y + 4, note, MUTED, 9.8, "start")
            y += 28
        y += 8

    f.text(400, 558, "All 12 models live in standard-analog.lib — switch between them by changing just the subcircuit name!",
           INK, 11.2, "middle", bold=True)
    f.diagram("koren-tube-family-map")


def draw():
    _draw_analogy_diagram()
    _draw_amplifier_story_plot()
    _draw_softplus_plot()
    _draw_triode_knobs_plot()
    _draw_pentode_plot()
    _draw_safety_tricks_plot()
    _draw_tube_family_map()


if __name__ == "__main__":
    draw()
