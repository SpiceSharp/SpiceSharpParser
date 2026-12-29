"""Reusable, dependency-free SVG electronic schematic symbol primitives for junior guides."""
import math
from xml.sax.saxutils import escape

from plotting import (Figure, GRID, INK, MUTED, ORANGE, TEAL, fit_font_size)

INDIGO = "#4d5e91"
DANGER = "#b42318"
SLATE = "#5c869c"
TINT_TEAL = "#edf6f7"
TINT_ORANGE = "#fdf2ec"
TINT_SLATE = "#f3f7fa"
TINT_WARN = "#fff4e5"
TINT_DANGER = "#fef2f2"


def wire(f, pts, color=INK, width=2.0, dash=None):
    """Draw an orthogonal/polyline wire through [(x,y), ...]."""
    d = " ".join(f"{x:.1f},{y:.1f}" for x, y in pts)
    extra = f' stroke-dasharray="{dash}"' if dash else ""
    f.content.append(
        f'<polyline points="{d}" fill="none" stroke="{color}" '
        f'stroke-width="{width}" stroke-linecap="round" stroke-linejoin="round"{extra}/>'
    )


def jdot(f, x, y, color=INK, r=3.2):
    f.content.append(f'<circle cx="{x:.1f}" cy="{y:.1f}" r="{r}" fill="{color}"/>')


def pin_dot(f, x, y, color=INK, r=3.5):
    f.content.append(f'<circle cx="{x:.1f}" cy="{y:.1f}" r="{r}" fill="white" stroke="{color}" stroke-width="1.8"/>')


def gnd(f, x, y, color=INK):
    wire(f, [(x, y), (x, y + 10)], color, 2.0)
    wire(f, [(x - 10, y + 10), (x + 10, y + 10)], color, 2.2)
    wire(f, [(x - 6.5, y + 14.5), (x + 6.5, y + 14.5)], color, 1.9)
    wire(f, [(x - 3, y + 19), (x + 3, y + 19)], color, 1.7)


def rail(f, x, y, label, color=ORANGE, up=True):
    dy = -10 if up else 10
    wire(f, [(x, y), (x, y + dy)], color, 2.0)
    wire(f, [(x - 12, y + dy), (x + 12, y + dy)], color, 2.4)
    ly = y + dy - 5 if up else y + dy + 13
    f.text(x, ly, label, color, 9.6, "middle", bold=True)


def resistor_h(f, x1, x2, y, label="", sub="", color=INK, label_dy=-10):
    """Horizontal resistor between x1 and x2 at y."""
    mid = 0.5 * (x1 + x2)
    w = min(34.0, abs(x2 - x1) - 10.0)
    xa, xb = mid - w / 2, mid + w / 2
    wire(f, [(x1, y), (xa, y)], color, 1.9)
    wire(f, [(xb, y), (x2, y)], color, 1.9)
    pts = [(xa, y)]
    steps = 6
    for i in range(steps):
        px = xa + (i + 0.5) * (w / steps)
        py = y + (-5.5 if i % 2 == 0 else 5.5)
        pts.append((px, py))
    pts.append((xb, y))
    wire(f, pts, color, 1.9)
    if label:
        f.text(mid, y + label_dy, label, color, 9.4, "middle", bold=True)
    if sub:
        f.text(mid, y + (16 if label_dy < 0 else -10), sub, MUTED, 8.4, "middle")


def resistor_v(f, x, y1, y2, label="", sub="", color=INK, side="right"):
    """Vertical resistor between y1 and y2 at x."""
    mid = 0.5 * (y1 + y2)
    h = min(34.0, abs(y2 - y1) - 10.0)
    ya, yb = mid - h / 2, mid + h / 2
    wire(f, [(x, y1), (x, ya)], color, 1.9)
    wire(f, [(x, yb), (x, y2)], color, 1.9)
    pts = [(x, ya)]
    steps = 6
    for i in range(steps):
        py = ya + (i + 0.5) * (h / steps)
        px = x + (-5.5 if i % 2 == 0 else 5.5)
        pts.append((px, py))
    pts.append((x, yb))
    wire(f, pts, color, 1.9)
    anchor = "start" if side == "right" else "end"
    tx = x + 10 if side == "right" else x - 10
    if label:
        f.text(tx, mid + (0 if sub else 3.5), label, color, 9.4, anchor, bold=True)
    if sub:
        f.text(tx, mid + 11.5, sub, MUTED, 8.3, anchor)


def cap_h(f, x1, x2, y, label="", sub="", color=TEAL, label_dy=-14):
    """Horizontal capacitor between x1 and x2 at y."""
    mid = 0.5 * (x1 + x2)
    gap = 4.5
    wire(f, [(x1, y), (mid - gap, y)], INK, 1.9)
    wire(f, [(mid + gap, y), (x2, y)], INK, 1.9)
    wire(f, [(mid - gap, y - 10), (mid - gap, y + 10)], color, 2.6)
    wire(f, [(mid + gap, y - 10), (mid + gap, y + 10)], color, 2.6)
    if label:
        f.text(mid, y + label_dy, label, color, 9.4, "middle", bold=True)
    if sub:
        f.text(mid, y + (21 if label_dy < 0 else -13), sub, MUTED, 8.3, "middle")


def cap_v(f, x, y1, y2, label="", sub="", color=TEAL, side="right"):
    """Vertical capacitor between y1 and y2 at x."""
    mid = 0.5 * (y1 + y2)
    gap = 4.5
    wire(f, [(x, y1), (x, mid - gap)], INK, 1.9)
    wire(f, [(x, mid + gap), (x, y2)], INK, 1.9)
    wire(f, [(x - 10, mid - gap), (x + 10, mid - gap)], color, 2.6)
    wire(f, [(x - 10, mid + gap), (x + 10, mid + gap)], color, 2.6)
    anchor = "start" if side == "right" else "end"
    tx = x + 13 if side == "right" else x - 13
    if label:
        f.text(tx, mid + (0 if sub else 3.5), label, color, 9.4, anchor, bold=True)
    if sub:
        f.text(tx, mid + 11.5, sub, MUTED, 8.3, anchor)


def inductor_h(f, x1, x2, y, label="", sub="", color=INDIGO, turns=4):
    mid = 0.5 * (x1 + x2)
    w = min(38.0, abs(x2 - x1) - 10.0)
    xa, xb = mid - w / 2, mid + w / 2
    wire(f, [(x1, y), (xa, y)], INK, 1.9)
    wire(f, [(xb, y), (x2, y)], INK, 1.9)
    r = (w / turns) / 2.0
    d = f"M{xa:.1f},{y:.1f}"
    for i in range(turns):
        nx = xa + (i + 1) * (w / turns)
        d += f" A{r:.1f},{r * 1.15:.1f} 0 0,1 {nx:.1f},{y:.1f}"
    f.content.append(f'<path d="{d}" fill="none" stroke="{color}" stroke-width="2.1"/>')
    if label:
        f.text(mid, y - 11, label, color, 9.4, "middle", bold=True)
    if sub:
        f.text(mid, y + 14, sub, MUTED, 8.3, "middle")


def diode_v(f, x, y1, y2, down=True, label="", color=ORANGE, side="right"):
    """Vertical diode pointing down (y1->y2) or up (y2->y1)."""
    mid = 0.5 * (y1 + y2)
    wire(f, [(x, y1), (x, mid - 7)], INK, 1.9)
    wire(f, [(x, mid + 7), (x, y2)], INK, 1.9)
    if down:
        f.content.append(f'<polygon points="{x - 7},{mid - 7} {x + 7},{mid - 7} {x},{mid + 7}" fill="{color}"/>')
        wire(f, [(x - 7, mid + 7), (x + 7, mid + 7)], color, 2.2)
    else:
        f.content.append(f'<polygon points="{x - 7},{mid + 7} {x + 7},{mid + 7} {x},{mid - 7}" fill="{color}"/>')
        wire(f, [(x - 7, mid - 7), (x + 7, mid - 7)], color, 2.2)
    if label:
        anchor = "start" if side == "right" else "end"
        tx = x + 11 if side == "right" else x - 11
        f.text(tx, mid + 3.5, label, color, 9.0, anchor, bold=True)


def bjt(f, cx, cy, pnp=False, label="", color=INK):
    """Draw NPN or PNP BJT centered at (cx, cy).
    Terminals: Base = (cx - 18, cy), Collector = (cx + 12, cy - 18), Emitter = (cx + 12, cy + 18) for NPN
    or Collector bottom / Emitter top if pnp=True (standard push-pull totem-pole orientation: E top, C bottom!).
    Returns (base, top_pin, bot_pin)."""
    f.content.append(f'<circle cx="{cx:.1f}" cy="{cy:.1f}" r="18" fill="white" stroke="{color}" stroke-width="1.8"/>')
    # Base bar & lead
    wire(f, [(cx - 18, cy), (cx - 6, cy)], color, 2.0)
    wire(f, [(cx - 6, cy - 10), (cx - 6, cy + 10)], color, 2.8)
    # Top diagonal + pin
    wire(f, [(cx - 6, cy - 5), (cx + 8, cy - 14), (cx + 8, cy - 22)], color, 1.9)
    # Bottom diagonal + pin
    wire(f, [(cx - 6, cy + 5), (cx + 8, cy + 14), (cx + 8, cy + 22)], color, 1.9)
    if not pnp:
        # NPN: arrow pointing OUT on bottom emitter
        f.content.append(f'<polygon points="{cx + 7},{cy + 13} {cx + 0},{cy + 12.5} {cx + 3},{cy + 7.5}" fill="{color}"/>')
    else:
        # PNP (emitter at top for totem-pole!): arrow pointing IN on top emitter
        f.content.append(f'<polygon points="{cx - 4},{cy - 6} {cx + 2.5},{cy - 7} {cx - 0.5},{cy - 12}" fill="{color}"/>')
    if label:
        f.text(cx + 22, cy + 3.5, label, color, 9.4, "start", bold=True)
    return (cx - 18, cy), (cx + 8, cy - 22), (cx + 8, cy + 22)


def jfet(f, cx, cy, label="", color=TEAL):
    """Draw N-JFET centered at (cx, cy). Returns (gate, drain, source)."""
    f.content.append(f'<circle cx="{cx:.1f}" cy="{cy:.1f}" r="18" fill="white" stroke="{color}" stroke-width="1.8"/>')
    wire(f, [(cx - 18, cy + 4), (cx - 6, cy + 4)], color, 2.0)
    wire(f, [(cx - 5, cy - 10), (cx - 5, cy + 10)], color, 2.8)
    # Arrow pointing IN at gate
    f.content.append(f'<polygon points="{cx - 6},{cy + 4} {cx - 12},{cy + 0.5} {cx - 12},{cy + 7.5}" fill="{color}"/>')
    wire(f, [(cx - 5, cy - 7), (cx + 8, cy - 7), (cx + 8, cy - 22)], color, 1.9)
    wire(f, [(cx - 5, cy + 7), (cx + 8, cy + 7), (cx + 8, cy + 22)], color, 1.9)
    if label:
        f.text(cx + 22, cy + 3.5, label, color, 9.4, "start", bold=True)
    return (cx - 18, cy + 4), (cx + 8, cy - 22), (cx + 8, cy + 22)


def mosfet(f, cx, cy, p_channel=False, label="", color=INK):
    """Draw an enhancement MOSFET centered at (cx, cy). Returns (gate, drain, source)."""
    f.content.append(f'<circle cx="{cx:.1f}" cy="{cy:.1f}" r="18" fill="white" stroke="{color}" stroke-width="1.8"/>')
    wire(f, [(cx - 18, cy), (cx - 8, cy)], color, 2.0)
    wire(f, [(cx - 8, cy - 9), (cx - 8, cy + 9)], color, 2.5)
    # Three broken channel segments mark an enhancement-mode device.
    wire(f, [(cx - 2.5, cy - 10), (cx - 2.5, cy - 4)], color, 2.6)
    wire(f, [(cx - 2.5, cy - 2.5), (cx - 2.5, cy + 2.5)], color, 2.6)
    wire(f, [(cx - 2.5, cy + 4), (cx - 2.5, cy + 10)], color, 2.6)
    wire(f, [(cx - 2.5, cy - 7), (cx + 8, cy - 7), (cx + 8, cy - 22)], color, 1.9)
    wire(f, [(cx - 2.5, cy + 7), (cx + 8, cy + 7), (cx + 8, cy + 22)], color, 1.9)
    # Bulk tied to source at the middle tab; arrow points into an N-channel.
    wire(f, [(cx - 2.5, cy), (cx + 8, cy), (cx + 8, cy + 7)], color, 1.9)
    if p_channel:
        f.content.append(f'<polygon points="{cx + 4.5},{cy:.1f} {cx - 0.5},{cy - 3.5} {cx - 0.5},{cy + 3.5}" fill="{color}"/>')
    else:
        f.content.append(f'<polygon points="{cx - 0.5},{cy:.1f} {cx + 4.5},{cy - 3.5} {cx + 4.5},{cy + 3.5}" fill="{color}"/>')
    if label:
        f.text(cx + 22, cy + 3.5, label, color, 9.4, "start", bold=True)
    return (cx - 18, cy), (cx + 8, cy - 22), (cx + 8, cy + 22)


def triode(f, cx, cy, label="", color=INK, flip_grid=False):
    """Draw vacuum triode symbol centered at (cx, cy). Returns (grid, plate, cathode)."""
    f.content.append(f'<circle cx="{cx:.1f}" cy="{cy:.1f}" r="20" fill="white" stroke="{color}" stroke-width="1.8"/>')
    # Plate P at top
    wire(f, [(cx - 10, cy - 9), (cx + 10, cy - 9)], color, 2.8)
    wire(f, [(cx, cy - 9), (cx, cy - 24)], color, 1.9)
    # Grid G dashed in middle
    gx = (cx + 22) if flip_grid else (cx - 22)
    wire(f, [(cx - 10, cy), (cx + 10, cy)], ORANGE, 2.4, "4 3")
    wire(f, [(cx + 10 if flip_grid else cx - 10, cy), (gx, cy)], ORANGE, 1.9)
    # Cathode K at bottom
    wire(f, [(cx - 8, cy + 11), (cx - 8, cy + 9), (cx + 8, cy + 9), (cx + 8, cy + 11)], TEAL, 2.4)
    wire(f, [(cx, cy + 9), (cx, cy + 24)], TEAL, 1.9)
    if label:
        tx = (cx - 25) if flip_grid else (cx + 24)
        anc = "end" if flip_grid else "start"
        f.text(tx, cy + 3.5, label, color, 9.4, anc, bold=True)
    return (gx, cy), (cx, cy - 24), (cx, cy + 24)


def pentode(f, cx, cy, label="", color=INK):
    """Draw pentode/beam-tetrode symbol centered at (cx, cy). Returns (g1, g2, plate, cathode)."""
    f.content.append(f'<circle cx="{cx:.1f}" cy="{cy:.1f}" r="22" fill="white" stroke="{color}" stroke-width="1.8"/>')
    # Plate
    wire(f, [(cx - 10, cy - 12), (cx + 10, cy - 12)], color, 2.8)
    wire(f, [(cx, cy - 12), (cx, cy - 26)], color, 1.9)
    # G3 suppressor (internal)
    wire(f, [(cx - 9, cy - 5), (cx + 9, cy - 5)], SLATE, 1.7, "4 3")
    # G2 screen (exits right)
    wire(f, [(cx - 10, cy + 1), (cx + 10, cy + 1)], INDIGO, 2.2, "4 3")
    wire(f, [(cx + 10, cy + 1), (cx + 25, cy + 1)], INDIGO, 1.8)
    # G1 control grid (exits left)
    wire(f, [(cx - 10, cy + 7), (cx + 10, cy + 7)], ORANGE, 2.4, "4 3")
    wire(f, [(cx - 10, cy + 7), (cx - 25, cy + 7)], ORANGE, 1.9)
    # Cathode
    wire(f, [(cx - 8, cy + 15), (cx - 8, cy + 13), (cx + 8, cy + 13), (cx + 8, cy + 15)], TEAL, 2.4)
    wire(f, [(cx, cy + 13), (cx, cy + 26)], TEAL, 1.9)
    if label:
        f.text(cx + 26, cy - 10, label, color, 9.4, "start", bold=True)
    return (cx - 25, cy + 7), (cx + 25, cy + 1), (cx, cy - 26), (cx, cy + 26)


def transformer(f, cx, cy, h=52, ct_pri=False, label="", sub="", color=INDIGO):
    """Vertical iron-core transformer centered at (cx, cy).
    Returns ((pri_top, pri_ct, pri_bot), (sec_top, sec_bot))."""
    y1, y2 = cy - h / 2, cy + h / 2
    # Two vertical iron core bars
    wire(f, [(cx - 2.5, y1 + 2), (cx - 2.5, y2 - 2)], SLATE, 2.2)
    wire(f, [(cx + 2.5, y1 + 2), (cx + 2.5, y2 - 2)], SLATE, 2.2)
    # Primary coil (left)
    turns = 4
    r = (h / turns) / 2.0
    dp = f"M{cx - 10:.1f},{y1:.1f}"
    for i in range(turns):
        ny = y1 + (i + 1) * (h / turns)
        dp += f" A{r:.1f},{r:.1f} 0 0,1 {cx - 10:.1f},{ny:.1f}"
    f.content.append(f'<path d="{dp}" fill="none" stroke="{color}" stroke-width="2.1"/>')
    # Secondary coil (right)
    ds = f"M{cx + 10:.1f},{y1:.1f}"
    for i in range(turns):
        ny = y1 + (i + 1) * (h / turns)
        ds += f" A{r:.1f},{r:.1f} 0 0,0 {cx + 10:.1f},{ny:.1f}"
    f.content.append(f'<path d="{ds}" fill="none" stroke="{TEAL}" stroke-width="2.1"/>')
    # Leads
    wire(f, [(cx - 10, y1), (cx - 22, y1)], INK, 1.9)
    wire(f, [(cx - 10, y2), (cx - 22, y2)], INK, 1.9)
    if ct_pri:
        wire(f, [(cx - 10, cy), (cx - 22, cy)], ORANGE, 2.0)
        jdot(f, cx - 10, cy, ORANGE, 2.6)
    wire(f, [(cx + 10, y1), (cx + 22, y1)], INK, 1.9)
    wire(f, [(cx + 10, y2), (cx + 22, y2)], INK, 1.9)
    if label:
        f.text(cx, y1 - 10, label, color, 9.4, "middle", bold=True)
    if sub:
        f.text(cx, y2 + 14, sub, MUTED, 8.4, "middle")
    return ((cx - 22, y1), (cx - 22, cy), (cx - 22, y2)), ((cx + 22, y1), (cx + 22, y2))


def speaker(f, x, cy, label="8 Ω"):
    """Draw loudspeaker symbol with terminals at (x, cy-10) and (x, cy+10)."""
    wire(f, [(x, cy - 10), (x + 8, cy - 10), (x + 8, cy - 7)], INK, 1.9)
    wire(f, [(x, cy + 10), (x + 8, cy + 10), (x + 8, cy + 7)], INK, 1.9)
    f.rect(x + 6, cy - 9, 8, 18, "#e6eef3", INK, 1)
    f.content.append(
        f'<polygon points="{x + 14},{cy - 9} {x + 28},{cy - 20} {x + 28},{cy + 20} {x + 14},{cy + 9}" '
        f'fill="{TINT_TEAL}" stroke="{INK}" stroke-width="1.8"/>'
    )
    if label:
        f.text(x + 34, cy + 3.5, label, INK, 9.4, "start", bold=True)


def stage_box(f, x, y, w, h, title, sub="", fill=TINT_SLATE, stroke=GRID, title_col=INK):
    f.rect(x, y, w, h, fill, stroke, 8)
    max_w = max(20.0, w - 12.0)
    if sub:
        lines = sub.split("\n")
        total_h = 15 + 12.5 * len(lines)
        start_y = y + (h - total_h) / 2.0 + 11.0
        tsize = fit_font_size(title, max_w, 10.4, bold=True, min_size=7.2)
        f.text(x + w / 2, start_y, title, title_col, tsize, "middle", bold=True)
        for idx, line in enumerate(lines):
            lsize = fit_font_size(line, max_w, 8.7, bold=False, min_size=6.8)
            f.text(x + w / 2, start_y + 13.5 + idx * 12.5, line, MUTED, lsize, "middle")
    else:
        tsize = fit_font_size(title, max_w, 10.6, bold=True, min_size=7.2)
        f.text(x + w / 2, y + h / 2 + 4, title, title_col, tsize, "middle", bold=True)


def banner(f, y, title, sub="", fill=TINT_TEAL, stroke="#b9dce0", title_col=TEAL):
    f.rect(26, y, 748, 38, fill, stroke, 7)
    if sub:
        tsize = fit_font_size(title, 720.0, 11.0, bold=True, min_size=7.6)
        ssize = fit_font_size(sub, 720.0, 9.6, bold=False, min_size=7.4)
        f.text(400, y + 15, title, title_col, tsize, "middle", bold=True)
        f.text(400, y + 30, sub, INK, ssize, "middle")
    else:
        tsize = fit_font_size(title, 720.0, 11.2, bold=True, min_size=7.6)
        f.text(400, y + 23, title, title_col, tsize, "middle", bold=True)
