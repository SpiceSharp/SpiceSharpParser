"""Vacuum-tube plate curves, transfer characteristics, and amplifier plots."""
import math
from xml.sax.saxutils import escape

from plotting import (Figure, GRID, INK, LEFT, MUTED, ORANGE, RIGHT, TEAL,
                      estimate_text_width, load, window)

CURVE_SECONDARY = "#5c869c"
CURVE_SLATE = "#7d99aa"
CURVE_INDIGO = "#4d5e91"
CURVE_FOREST = "#2f7d5b"


def _fmt_num(value):
    text = f"{value:g}"
    return text.replace("-", "−")


def _fmt_vg(vg):
    return f"{_fmt_num(vg)}V"


def _clip_box(points, xmin, xmax, ymin, ymax):
    """Clip a polyline to [xmin, xmax] x [ymin, ymax] using Liang-Barsky."""
    segments = []
    current = []
    for (x0, y0), (x1, y1) in zip(points, points[1:]):
        dx, dy = x1 - x0, y1 - y0
        t0, t1 = 0.0, 1.0
        inside = True
        for p, q in (
            (-dx, x0 - xmin),
            (dx, xmax - x0),
            (-dy, y0 - ymin),
            (dy, ymax - y0),
        ):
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
            if len(current) >= 2:
                segments.append(current)
            current = []
            continue
        p0 = (x0 + t0 * dx, y0 + t0 * dy)
        p1 = (x0 + t1 * dx, y0 + t1 * dy)
        if not current:
            current.append(p0)
        elif abs(current[-1][0] - p0[0]) > 1e-9 or abs(current[-1][1] - p0[1]) > 1e-9:
            if len(current) >= 2:
                segments.append(current)
            current = [p0]
        current.append(p1)
        if t1 < 1.0:
            if len(current) >= 2:
                segments.append(current)
            current = []
    if len(current) >= 2:
        segments.append(current)
    return segments


def _label_box(x, y, text, size, anchor, bold):
    w = estimate_text_width(str(text), size, bold) + 2.0
    if anchor == "middle":
        x0, x1 = x - w / 2, x + w / 2
    elif anchor == "end":
        x0, x1 = x - w, x
    else:
        x0, x1 = x, x + w
    return (x0, y - size * 0.90, x1, y + size * 0.24)


def _overlaps(a, b, pad_x=3.0, pad_y=2.0):
    return (a[0] < b[2] + pad_x and b[0] < a[2] + pad_x
            and a[1] < b[3] + pad_y and b[1] < a[3] + pad_y)


def _seg_hits_box(seg, box, pad=2.0):
    (x0, y0), (x1, y1) = seg
    bx0, by0, bx1, by1 = box[0] - pad, box[1] - pad, box[2] + pad, box[3] + pad
    if max(x0, x1) < bx0 or min(x0, x1) > bx1 or max(y0, y1) < by0 or min(y0, y1) > by1:
        return False
    dx, dy = x1 - x0, y1 - y0
    t0, t1 = 0.0, 1.0
    for p, q in ((-dx, x0 - bx0), (dx, bx1 - x0), (-dy, y0 - by0), (dy, by1 - y0)):
        if p == 0:
            if q < 0:
                return False
        else:
            r = q / p
            if p < 0:
                if r > t1:
                    return False
                if r > t0:
                    t0 = r
            else:
                if r < t0:
                    return False
                if r < t1:
                    t1 = r
    return t0 <= t1


def _curve_hits(box, curve_segs, pad=2.0):
    hits = 0
    for seg in curve_segs:
        if _seg_hits_box(seg, box, pad):
            hits += 1
    return hits


def _eval_seg_y(seg, target_x):
    for (x0, y0), (x1, y1) in zip(seg, seg[1:]):
        if (x0 <= target_x <= x1) or (x1 <= target_x <= x0):
            if abs(x1 - x0) < 1e-12:
                return y0
            return y0 + (y1 - y0) * (target_x - x0) / (x1 - x0)
    return None


def _seg_tangent_px(seg, idx, fx, fy):
    i0 = max(0, idx - 1)
    i1 = min(len(seg) - 1, idx + 1)
    if i0 == i1:
        return (1.0, 0.0)
    dx = fx(seg[i1][0]) - fx(seg[i0][0])
    dy = fy(seg[i1][1]) - fy(seg[i0][1])
    mag = math.hypot(dx, dy)
    if mag < 1e-9:
        return (1.0, 0.0)
    return (dx / mag, dy / mag)


def _draw_halo_text(f, x, y, text, color, size=10.0, anchor="end", bold=False):
    f.content.append(
        f'<text x="{x:.2f}" y="{y:.2f}" text-anchor="{anchor}" font-size="{size}" '
        f'font-weight="{700 if bold else 400}" fill="{color}" '
        f'stroke="white" stroke-width="3.2" stroke-linejoin="round" paint-order="stroke">'
        f'{escape(str(text))}</text>')


def _place_curve_labels(f, box, xdomain, ydomain, label_entries, reserved_boxes=None, curve_segs=None):
    """Place crisp, non-overlapping direct labels cleanly off plotted curves."""
    x0, y0, x1, y1 = box
    xmin, xmax = xdomain
    ymin, ymax = ydomain
    fx = lambda x: x0 + (x1 - x0) * (x - xmin) / (xmax - xmin)
    fy = lambda y: y1 - (y1 - y0) * (y - ymin) / (ymax - ymin)

    placed = list(reserved_boxes or [])
    segs = list(curve_segs or [])
    ordered = sorted(label_entries, key=lambda e: (0 if e.get("priority") else 1))

    def _offsets_for_point(px, py, tx, ty):
        """Return candidate (cx, cy, anchor) offsets clear of the local curve tangent."""
        steep = abs(ty) > abs(tx) * 0.75
        if steep:
            return [
                (px - 6, py + 3, "end"),
                (px + 6, py + 3, "start"),
                (px - 8, py - 3, "end"),
                (px + 8, py - 3, "start"),
                (px - 6, py + 10, "end"),
                (px + 6, py + 10, "start"),
                (px - 12, py + 3, "end"),
                (px + 12, py + 3, "start"),
                (px - 16, py - 2, "end"),
                (px + 16, py - 2, "start"),
                (px, py - 10, "middle"),
                (px, py + 14, "middle"),
                (px + 14, py + 12, "start"),
                (px - 14, py - 10, "end"),
            ]
        else:
            return [
                (px, py - 6, "middle"),
                (px, py + 12, "middle"),
                (px - 2, py - 6, "end"),
                (px + 2, py - 6, "start"),
                (px - 2, py + 12, "end"),
                (px + 2, py + 12, "start"),
                (px, py - 10, "middle"),
                (px, py + 15, "middle"),
                (px - 6, py + 3, "end"),
                (px + 6, py + 3, "start"),
                (px, py - 15, "middle"),
                (px, py + 19, "middle"),
                (px - 4, py - 12, "end"),
                (px + 4, py + 15, "start"),
            ]

    for entry in ordered:
        seg = entry["seg"]
        text = entry["label"]
        color = entry["color"]
        bold = entry.get("bold", False)
        base_size = entry.get("size", 10.0)
        mode = entry.get("mode", "auto")
        if not seg:
            continue

        # Collect ordered anchor points (px, py, tx, ty) along the curve
        anchors = []
        if mode == "at_frac":
            fracs = list(entry.get("fracs", (0.72, 0.55, 0.85, 0.38, 0.25))) + [0.95, 0.64, 0.46, 0.30, 0.18, 0.10, 0.04]
            for frac in fracs:
                idx = min(len(seg) - 1, max(0, int(round(frac * (len(seg) - 1)))))
                tx, ty = _seg_tangent_px(seg, idx, fx, fy)
                anchors.append((fx(seg[idx][0]), fy(seg[idx][1]), tx, ty))
        elif mode == "at_x":
            xs_try = list(entry.get("xs", ()))
            for tx_val in xs_try:
                ty_val = _eval_seg_y(seg, tx_val)
                if ty_val is not None:
                    # Estimate tangent near tx_val
                    eps = 0.02 * (xmax - xmin)
                    y_l = _eval_seg_y(seg, tx_val - eps)
                    y_r = _eval_seg_y(seg, tx_val + eps)
                    if y_l is not None and y_r is not None:
                        dx_p = fx(tx_val + eps) - fx(tx_val - eps)
                        dy_p = fy(y_r) - fy(y_l)
                        mag = max(1e-9, math.hypot(dx_p, dy_p))
                        t_vec = (dx_p / mag, dy_p / mag)
                    else:
                        t_vec = (1.0, 0.0)
                    anchors.append((fx(tx_val), fy(ty_val), t_vec[0], t_vec[1]))
            # Fallback sweep along curve if explicit xs are all crowded
            for frac in (0.85, 0.72, 0.58, 0.44, 0.30, 0.94, 0.18):
                idx = min(len(seg) - 1, max(0, int(round(frac * (len(seg) - 1)))))
                tx, ty = _seg_tangent_px(seg, idx, fx, fy)
                anchors.append((fx(seg[idx][0]), fy(seg[idx][1]), tx, ty))
        else:
            p_end = seg[-1]
            p_start = seg[0]
            end_pt = p_end if p_end[0] >= p_start[0] else p_start
            ex, ey = end_pt
            hit_top = abs(ey - ymax) <= 0.035 * (ymax - ymin)
            hit_right = abs(ex - xmax) <= 0.035 * (xmax - xmin)

            if mode == "pentode_right" or (hit_right and not hit_top):
                for frac in (0.98, 0.90, 0.80, 0.70, 0.58, 0.46, 0.34, 0.22):
                    tx_val = xmin + frac * (xmax - xmin)
                    ty_val = _eval_seg_y(seg, tx_val)
                    if ty_val is not None:
                        anchors.append((fx(tx_val), fy(ty_val), 1.0, 0.0))
            else:
                for frac in (0.94, 0.86, 0.78, 0.68, 0.58, 0.48, 0.38, 0.28, 0.18):
                    idx = min(len(seg) - 1, max(0, int(round(frac * (len(seg) - 1)))))
                    tx, ty = _seg_tangent_px(seg, idx, fx, fy)
                    anchors.append((fx(seg[idx][0]), fy(seg[idx][1]), tx, ty))

        # Search for a strictly collision-free placement (0 label overlaps AND 0 curve hits)
        chosen = None
        sizes_to_try = [base_size, max(7.4, round(base_size - 1.2, 1)), max(6.8, round(base_size - 2.0, 1))]
        for sz in sizes_to_try:
            for px, py, tx, ty in anchors:
                for cx, cy, anc in _offsets_for_point(px, py, tx, ty):
                    b = _label_box(cx, cy, text, sz, anc, bold)
                    if b[0] < x0 + 2 or b[2] > x1 - 2 or b[1] < y0 + 2 or b[3] > y1 - 2:
                        continue
                    if any(_overlaps(b, prev) for prev in placed):
                        continue
                    if _curve_hits(b, segs, pad=2.5) == 0:
                        chosen = (cx, cy, anc, sz, b)
                        break
                if chosen is not None:
                    break
            if chosen is not None:
                break

        # If every candidate inside the panel hits a curve, only place if priority or keep uncluttered
        if chosen is not None:
            cx, cy, anc, sz, b = chosen
            _draw_halo_text(f, cx, cy, text, color, size=sz, anchor=anc, bold=bold)
            placed.append(b)
        else:
            # Relax slightly: try pad=0.8 (near-miss) at reduced size, else skip non-priority dense curve label
            sz = max(7.6, round(base_size - 1.2, 1))
            best = None
            for px, py, tx, ty in anchors:
                for cx, cy, anc in _offsets_for_point(px, py, tx, ty):
                    b = _label_box(cx, cy, text, sz, anc, bold)
                    if b[0] < x0 + 2 or b[2] > x1 - 2 or b[1] < y0 + 2 or b[3] > y1 - 2:
                        continue
                    if any(_overlaps(b, prev) for prev in placed):
                        continue
                    hits = _curve_hits(b, segs, pad=1.2)
                    if best is None or hits < best[0]:
                        best = (hits, cx, cy, anc, sz, b)
                        if hits == 0:
                            break
                if best is not None and best[0] == 0:
                    break
            if best is not None and (best[0] == 0 or entry.get("priority")):
                _, cx, cy, anc, sz, b = best
                _draw_halo_text(f, cx, cy, text, color, size=sz, anchor=anc, bold=bold)
                placed.append(b)


def _draw_panel(f, box, title, subtitle, xdomain, xticks, yticks, curves,
                qpoints=None, vlines=None, right_yticks=None, right_color=ORANGE,
                stacked_header=False, extra_labels=None):
    """Draw one compact subplot inside box = (x0, y0, x1, y1)."""
    x0, y0, x1, y1 = box
    xmin, xmax = xdomain
    ymin, ymax = yticks[0], yticks[-1]
    fx = lambda x: x0 + (x1 - x0) * (x - xmin) / (xmax - xmin)
    fy = lambda y: y1 - (y1 - y0) * (y - ymin) / (ymax - ymin)

    if stacked_header:
        f.text(x0, y0 - 24, title, INK, 14, "start", bold=True)
        if subtitle:
            f.text(x0, y0 - 8, subtitle, MUTED, 11.5, "start", bold=False)
    else:
        f.text(x0, y0 - 10, title, INK, 14, "start", bold=True)
        if subtitle:
            f.text(x1, y0 - 10, subtitle, MUTED, 12, "end", bold=False)

    for yv in yticks:
        f.line(x0, fy(yv), x1, fy(yv), MUTED if yv == 0 else GRID, 1)
        f.text(x0 - 7, fy(yv) + 4, _fmt_num(yv), MUTED, 12, "end")

    if right_yticks is not None:
        rmin, rmax = right_yticks[0], right_yticks[-1]
        fry = lambda y: y1 - (y1 - y0) * (y - rmin) / (rmax - rmin)
        for rv in right_yticks:
            f.text(x1 + 7, fry(rv) + 4, _fmt_num(rv), right_color, 11.5, "start")

    for xv in xticks:
        f.line(fx(xv), y0, fx(xv), y1, MUTED if (xv == 0 and xmin < 0 < xmax) else GRID, 1)
        f.text(fx(xv), y1 + 19, _fmt_num(xv), MUTED, 12, "middle")

    f.line(x0, y0, x0, y1, GRID, 1)
    f.line(x1, y0, x1, y1, GRID, 1)

    curve_segs = []
    for xv in xticks:
        if xv == 0 and xmin < 0 < xmax:
            curve_segs.append(((fx(xv), y0), (fx(xv), y1)))
    if vlines:
        for vx, col in vlines:
            if xmin <= vx <= xmax:
                f.line(fx(vx), y0, fx(vx), y1, col, 1.3, dash=True)
                curve_segs.append(((fx(vx), y0), (fx(vx), y1)))

    label_entries = []
    for item in curves:
        pts, color, width, dashed = item[:4]
        use_right = False
        meta = None
        if len(item) > 4:
            if isinstance(item[4], dict):
                meta = item[4]
            else:
                use_right = bool(item[4])
                if len(item) > 5 and isinstance(item[5], dict):
                    meta = item[5]

        y_lo = right_yticks[0] if (use_right and right_yticks) else ymin
        y_hi = right_yticks[-1] if (use_right and right_yticks) else ymax
        y_map = (lambda y: y1 - (y1 - y0) * (y - y_lo) / (y_hi - y_lo)) if (use_right and right_yticks) else fy

        longest_seg = None
        for seg in _clip_box(pts, xmin, xmax, y_lo, y_hi):
            if longest_seg is None or len(seg) > len(longest_seg):
                longest_seg = seg
            coords = []
            for x, y in seg:
                u, v = fx(x), y_map(y)
                if not coords or abs(u - coords[-1][0]) >= 0.8 or abs(v - coords[-1][1]) >= 0.8:
                    coords.append((u, v))
            end = (fx(seg[-1][0]), y_map(seg[-1][1]))
            if coords[-1] != end:
                coords.append(end)
            if len(coords) >= 2:
                for p_a, p_b in zip(coords, coords[1:]):
                    curve_segs.append((p_a, p_b))
                path = " ".join(f"{u:.2f},{v:.2f}" for u, v in coords)
                style = ' stroke-dasharray="6 4"' if dashed else ""
                f.content.append(
                    f'<polyline points="{path}" fill="none" stroke="{color}" '
                    f'stroke-width="{width}" stroke-linejoin="round"{style}/>')

        if meta and meta.get("label") and longest_seg is not None:
            # Map right-axis y back to left-axis data space so label placement works uniformly
            seg_mapped = longest_seg
            if use_right and right_yticks:
                seg_mapped = [
                    (sx, ymin + (sy - y_lo) * (ymax - ymin) / (y_hi - y_lo))
                    for sx, sy in longest_seg
                ]
            label_entries.append({
                "seg": seg_mapped,
                "label": meta["label"],
                "color": meta.get("color", color),
                "bold": meta.get("bold", False),
                "priority": meta.get("priority", False),
                "size": meta.get("size", 9.8),
                "mode": meta.get("mode", "auto"),
                "fracs": meta.get("fracs", (0.72, 0.55, 0.85, 0.38, 0.25)),
                "xs": meta.get("xs", ()),
            })

    reserved = []
    if qpoints:
        for qp in qpoints:
            qx, qy = qp[0], qp[1]
            col = qp[2] if len(qp) > 2 else ORANGE
            use_right = qp[3] if len(qp) > 3 else False
            if use_right and right_yticks:
                y_lo, y_hi = right_yticks[0], right_yticks[-1]
                cy = y1 - (y1 - y0) * (qy - y_lo) / (y_hi - y_lo)
            else:
                cy = fy(qy)
            if xmin <= qx <= xmax and (y0 - 1) <= cy <= (y1 + 1):
                cx = fx(qx)
                f.content.append(
                    f'<circle cx="{cx:.2f}" cy="{cy:.2f}" r="4.3" '
                    f'fill="{col}" stroke="white" stroke-width="1.8"/>')
                reserved.append((cx - 6, cy - 6, cx + 6, cy + 6))

    if extra_labels:
        for lx, ly, txt, col, anc, sz, bld in extra_labels:
            px, py = fx(lx), fy(ly)
            _draw_halo_text(f, px, py, txt, col, size=sz, anchor=anc, bold=bld)
            reserved.append(_label_box(px, py, txt, sz, anc, bld))

    if label_entries:
        _place_curve_labels(f, box, xdomain, (ymin, ymax), label_entries, reserved_boxes=reserved, curve_segs=curve_segs)


def _panel_grid(cols_x, rows_y, panel_w, panel_h, idx):
    col = idx % 2
    row = idx // 2
    x0 = cols_x[col]
    y0 = rows_y[row]
    return (x0, y0, x0 + panel_w, y0 + panel_h)


def _legend_strip(f, y, items):
    """Draw a compact horizontal legend strip with explicit x positions."""
    for kind, x, color, label, dashed in items:
        if kind == "dot":
            f.content.append(f'<circle cx="{x + 5}" cy="{y}" r="4.3" fill="{color}" stroke="white" stroke-width="1.7"/>')
            f.text(x + 15, y + 4, label, color, 12.5, "start", bold=True)
        else:
            w = 2.6 if kind == "bold" else 1.8
            f.line(x, y, x + 22, y, color, w, dash=dashed)
            f.text(x + 28, y + 4, label, color if kind == "bold" else MUTED, 12.5, "start", bold=(kind == "bold"))


def triode_curves():
    data = load("tube-triodes")
    tubes = data["tubes"]

    specs = [
        ("ECC83", "ECC83 (12AX7)", (0, 400), [0, 100, 200, 300, 400], [0, 1, 2, 3, 4], -2.0, (250, 1.20), "250 V, −2 V · 1.20 mA"),
        ("12BH7A", "12BH7A", (0, 400), [0, 100, 200, 300, 400], [0, 10, 20, 30, 40], -10.5, (250, 11.5), "250 V, −10.5 V · 11.5 mA"),
        ("ECC82", "ECC82 (12AU7)", (0, 400), [0, 100, 200, 300, 400], [0, 10, 20, 30], -8.5, (250, 10.5), "250 V, −8.5 V · 10.5 mA"),
        ("ECC81", "ECC81 (12AT7)", (0, 400), [0, 100, 200, 300, 400], [0, 10, 20, 30], -2.0, (250, 10.0), "250 V, −2 V · 10.0 mA"),
        ("6SN7GT", "6SN7GT", (0, 400), [0, 100, 200, 300, 400], [0, 10, 20, 30], -8.0, (250, 9.0), "250 V, −8 V · 9.0 mA"),
        ("ECC88", "ECC88 (6DJ8)", (0, 200), [0, 50, 100, 150, 200], [0, 10, 20, 30, 40], -1.3, (90, 15.0), "90 V, −1.3 V · 15.0 mA"),
        ("300B", "300B", (0, 450), [0, 150, 300, 450], [0, 60, 120, 180], -61.0, (300, 60.0), "300 V, −61 V · 60.0 mA"),
    ]

    f = Figure(
        "Built-in vacuum triode plate curves and ECC83 transfer",
        "Simulated plate current versus plate voltage for all seven triodes with labeled grid voltage Vg curves and orange dots at each datasheet operating point, plus ECC83 transfer and positive-grid conduction.",
        height=858,
    )

    _legend_strip(f, 56, [
        ("line", 26, CURVE_SECONDARY, "Labeled Vg curves", False),
        ("bold", 198, TEAL, "Datasheet bias Vg", False),
        ("dot", 362, ORANGE, "Datasheet Q-point", False),
        ("line", 528, ORANGE, "Grid current Ig (panel 8)", True),
    ])

    cols_x = (66, 462)
    rows_y = (98, 286, 474, 662)
    panel_w, panel_h = 316, 124

    for idx, (key, label, xdom, xticks, yticks, bias_vg, qp, sub) in enumerate(specs):
        box = _panel_grid(cols_x, rows_y, panel_w, panel_h, idx)
        curves = []
        bias_curve = None
        for c in tubes[key]["curves"]:
            vg = c["vg"]
            pts = [(p[0], p[1]) for p in c["points"]]
            if abs(vg - bias_vg) < 1e-6:
                bias_curve = (pts, TEAL, 2.6, False, {"label": _fmt_vg(vg), "color": TEAL, "bold": True, "priority": True, "size": 9.8})
            else:
                curves.append((pts, CURVE_SECONDARY, 1.5, False, {"label": _fmt_vg(vg), "color": MUTED, "size": 9.2, "priority": (vg == 0)}))
        if bias_curve is not None:
            curves.append(bias_curve)
        _draw_panel(f, box, label, sub, xdom, xticks, yticks, curves, qpoints=[qp])

    tr = data["ecc83Transfer"]
    ia_pts = [(row[0], row[1]) for row in tr]
    ig_pts = [(row[0], row[2]) for row in tr]
    box8 = _panel_grid(cols_x, rows_y, panel_w, panel_h, 7)
    _draw_panel(
        f,
        box8,
        "ECC83 transfer",
        "Va = 250 V · Ia / Ig",
        (-4, 2),
        [-4, -3, -2, -1, 0, 1, 2],
        [0, 3, 6, 9, 12],
        [
            (ia_pts, TEAL, 2.6, False, {"label": "Ia", "color": TEAL, "bold": True, "mode": "at_x", "xs": (0.8, 0.2), "size": 10.5}),
            (ig_pts, ORANGE, 2.2, True, {"label": "Ig (Vg>0)", "color": ORANGE, "bold": True, "mode": "at_x", "xs": (1.1, 1.4), "size": 9.8}),
        ],
        qpoints=[(-2.0, 1.20)],
    )

    f.text(400, 842, "Plate voltage Va (V)  ·  Panel 8: grid voltage Vg (V)  ·  Vertical axes: current (mA)", INK, 13, bold=True)
    f._write("triode-curves-plot.svg")


def pentode_curves():
    data = load("tube-pentodes")
    tubes = data["tubes"]

    specs = [
        ("EL84", "EL84 (6BQ5)", (0, 400), [0, 100, 200, 300, 400], [0, 40, 80, 120, 160], -7.3, (250, 48.0), "−7.3 V · 48 mA"),
        ("EL34", "EL34 (6CA7)", (0, 450), [0, 150, 300, 450], [0, 80, 160, 240, 320], -13.5, (250, 100.0), "−13.5 V · 100 mA"),
        ("6L6GC", "6L6GC", (0, 450), [0, 150, 300, 450], [0, 50, 100, 150, 200], -14.0, (250, 72.0), "−14 V · 72 mA"),
        ("6V6GT", "6V6GT", (0, 400), [0, 100, 200, 300, 400], [0, 30, 60, 90, 120], -12.5, (250, 45.0), "−12.5 V · 45 mA"),
        ("KT88", "KT88 (6550)", (0, 450), [0, 150, 300, 450], [0, 100, 200, 300, 400], -15.0, (250, 140.0), "−15 V · 140 mA"),
    ]

    f = Figure(
        "Power pentode and beam tetrode curves (Vg2 = 250 V)",
        "Simulated plate current versus plate voltage with labeled control-grid Vg1 curves and datasheet operating points at Va = Vg2 = 250 V, plus EL34 pentode versus triode-strapped mode.",
        height=670,
    )

    _legend_strip(f, 56, [
        ("line", 26, CURVE_SECONDARY, "Labeled Vg1 curves", False),
        ("bold", 198, TEAL, "Datasheet bias Vg1", False),
        ("dot", 362, ORANGE, "Datasheet Q-point", False),
        ("line", 528, ORANGE, "Triode-strapped G2 = P", True),
    ])

    cols_x = (66, 462)
    rows_y = (98, 286, 474)
    panel_w, panel_h = 316, 124

    for idx, (key, label, xdom, xticks, yticks, bias_vg, qp, sub) in enumerate(specs):
        box = _panel_grid(cols_x, rows_y, panel_w, panel_h, idx)
        curves = []
        bias_curve = None
        for c in tubes[key]["curves"]:
            vg = c["vg"]
            pts = [(p[0], p[1]) for p in c["points"]]
            if abs(vg - bias_vg) < 1e-6:
                bias_curve = (pts, TEAL, 2.6, False, {"label": _fmt_vg(vg), "color": TEAL, "bold": True, "priority": True, "mode": "pentode_right", "size": 9.8})
            else:
                curves.append((pts, CURVE_SECONDARY, 1.5, False, {"label": _fmt_vg(vg), "color": MUTED, "mode": "pentode_right", "size": 9.2, "priority": (vg == 0)}))
        if bias_curve is not None:
            curves.append(bias_curve)
        _draw_panel(f, box, label, sub, xdom, xticks, yticks, curves, qpoints=[qp])

    el34_pent_by_vg = {c["vg"]: [(p[0], p[1]) for p in c["points"]] for c in tubes["EL34"]["curves"]}
    comp_curves = []
    for c in data["el34Triode"]["curves"]:
        vg = c["vg"]
        if vg in el34_pent_by_vg:
            comp_curves.append((el34_pent_by_vg[vg], TEAL, 2.2, False, {"label": _fmt_vg(vg), "color": TEAL, "bold": True, "mode": "pentode_right", "size": 9.5, "priority": True}))
        comp_curves.append(([(p[0], p[1]) for p in c["points"]], ORANGE, 2.0, True, {"label": f"{_fmt_vg(vg)} tri", "color": ORANGE, "mode": "auto", "size": 9.0}))

    box6 = _panel_grid(cols_x, rows_y, panel_w, panel_h, 5)
    _draw_panel(
        f,
        box6,
        "EL34 modes",
        "Vg2 = 250 V vs. G2 = P",
        (0, 450),
        [0, 150, 300, 450],
        [0, 80, 160, 240, 320],
        comp_curves,
    )

    f.text(400, 654, "Plate voltage Va (V)  ·  Vertical axes: plate current Ia (mA) at Vg2 = 250 V", INK, 13, bold=True)
    f._write("pentode-curves-plot.svg")


def ecc83_detailed():
    detail = load("tube-ecc83-detail")
    triodes = load("tube-triodes")["tubes"]["ECC83"]["curves"]

    f = Figure(
        "ECC83 (12AX7) detailed characteristics",
        "Common-cathode plate versus grid voltage, constant-current contours, 100 kΩ DC load line with 1.2 W dissipation limit, and small-signal gm, rp and μ versus plate current.",
        height=644,
    )

    cols_x = (66, 454)
    rows_y = (112, 384)
    panel_w, panel_h = 310, 158

    # Panel 1: Common-cathode stage Va vs Vg (B+ = 250 V; Rp = 47k, 100k, 220k)
    q = detail["loadLineQ"]
    stage_styles = {
        47.0: (CURVE_SECONDARY, 2.0, False, "47 kΩ", (0.2, -0.3)),
        100.0: (TEAL, 2.8, False, "100 kΩ", (-0.6, -1.0)),
        220.0: (INK, 2.0, True, "220 kΩ", (-1.5, -1.8)),
    }
    stage_curves = []
    for st in detail["stageTransfer"]:
        col, w, dash, lbl, xs = stage_styles[st["rpKohm"]]
        stage_curves.append((
            [(p[0], p[1]) for p in st["points"]],
            col, w, dash,
            {"label": lbl, "color": col, "bold": (st["rpKohm"] == 100.0), "priority": True, "mode": "at_x", "xs": xs, "size": 9.8},
        ))

    box1 = _panel_grid(cols_x, rows_y, panel_w, panel_h, 0)
    _draw_panel(
        f,
        box1,
        "Plate vs. grid voltage",
        "B+ = 250 V · Rp = 47k, 100k, 220k",
        (-4, 1),
        [-4, -3, -2, -1, 0, 1],
        [0, 50, 100, 150, 200, 250],
        stage_curves,
        qpoints=[(q["vg"], q["va"], ORANGE)],
        stacked_header=True,
    )
    f.text(box1[0] + panel_w / 2, box1[3] + 38, "Grid voltage Vg (V)  ·  Vertical: Va (V)", MUTED, 12, bold=True)

    # Panel 2: Constant-current contours (Vg vs Va for Ia = 0.2..3.0 mA)
    cc_curves = []
    for cc in detail["constantCurrent"]:
        ia = cc["iaMa"]
        pts = [(p[0], p[1]) for p in cc["points"]]
        is1 = abs(ia - 1.0) < 1e-6
        col = TEAL if is1 else CURVE_SECONDARY
        cc_curves.append((
            pts, col, 2.6 if is1 else 1.6, False,
            {"label": f"{ia:g}mA", "color": col, "bold": is1, "priority": is1 or ia in (0.2, 3.0), "mode": "at_frac", "fracs": (0.78, 0.62, 0.45, 0.88), "size": 9.2},
        ))

    box2 = _panel_grid(cols_x, rows_y, panel_w, panel_h, 1)
    _draw_panel(
        f,
        box2,
        "Constant-current contours",
        "Ia = 0.2 … 3.0 mA (slope ≈ μ)",
        (0, 400),
        [0, 100, 200, 300, 400],
        [-4, -3, -2, -1, 0],
        cc_curves,
        qpoints=[(250, -2.0, ORANGE)],
        stacked_header=True,
    )
    f.text(box2[0] + panel_w / 2, box2[3] + 38, "Plate voltage Va (V)  ·  Vertical: Vg (V)", MUTED, 12, bold=True)

    # Panel 3: Plate curves (with Vg labels) + 100 kOhm DC load line + Pa = 1.2 W hyperbola
    ll_curves = []
    for c in triodes:
        vg = c["vg"]
        pts = [(p[0], p[1]) for p in c["points"]]
        is_q = abs(vg - (-1.5)) < 1e-6
        ll_curves.append((
            pts,
            TEAL if is_q else CURVE_SLATE,
            2.3 if is_q else 1.4,
            False,
            {"label": _fmt_vg(vg), "color": TEAL if is_q else MUTED, "bold": is_q, "priority": is_q or vg in (0, -3.0), "size": 9.2},
        ))
    ll_curves.append(([(0, 2.5), (250, 0)], INK, 2.5, False, {"label": "100k load", "color": INK, "bold": True, "priority": True, "mode": "at_x", "xs": (68, 95), "size": 9.5}))
    pa_pts = [(va, 1200.0 / va) for va in range(250, 405, 5)]
    ll_curves.append((pa_pts, ORANGE, 2.0, True, {"label": "1.2 W", "color": ORANGE, "bold": True, "priority": True, "mode": "at_x", "xs": (360, 340), "size": 9.5}))

    box3 = _panel_grid(cols_x, rows_y, panel_w, panel_h, 2)
    _draw_panel(
        f,
        box3,
        "100 kΩ load line & 1.2 W limit",
        "Q: 172 V, 0.78 mA (Vg = −1.5 V)",
        (0, 400),
        [0, 100, 200, 300, 400],
        [0, 1, 2, 3, 4],
        ll_curves,
        qpoints=[(q["va"], q["iaMa"], ORANGE)],
        stacked_header=True,
    )
    f.text(box3[0] + panel_w / 2, box3[3] + 38, "Plate voltage Va (V)  ·  Vertical: Ia (mA)", MUTED, 12, bold=True)

    # Panel 4: Small-signal gm (left, mS), rp (right, kOhm) & mu (right) vs Ia at Va = 250 V
    ss = detail["smallSignal"]
    gm_pts = [(r[1], r[2]) for r in ss]
    rp_pts = [(r[1], r[3]) for r in ss]
    mu_pts = [(r[1], r[4]) for r in ss]
    q_ss = min(ss, key=lambda r: abs(r[1] - 1.2))

    box4 = (454, 384, 750, 384 + panel_h)
    _draw_panel(
        f,
        box4,
        "Small-signal vs. Ia (250 V)",
        "gm left (mS) · rp (kΩ) & μ right",
        (0, 3.0),
        [0, 0.6, 1.2, 1.8, 2.4, 3.0],
        [0, 0.6, 1.2, 1.8, 2.4, 3.0],
        [
            (gm_pts, TEAL, 2.6, False, False, {"label": "gm", "color": TEAL, "bold": True, "priority": True, "mode": "at_x", "xs": (2.3, 1.8), "size": 10.2}),
            (mu_pts, INK, 2.1, False, True, {"label": "μ ≈ 100", "color": INK, "bold": True, "priority": True, "mode": "at_x", "xs": (2.2, 1.8), "size": 9.8}),
            (rp_pts, ORANGE, 2.2, True, True, {"label": "rp", "color": ORANGE, "bold": True, "priority": True, "mode": "at_x", "xs": (0.75, 2.2), "size": 10.2}),
        ],
        qpoints=[
            (q_ss[1], q_ss[2], TEAL, False),
            (q_ss[1], q_ss[4], INK, True),
            (q_ss[1], q_ss[3], ORANGE, True),
        ],
        vlines=[(1.2, ORANGE)],
        right_yticks=[0, 30, 60, 90, 120, 150],
        right_color=MUTED,
        stacked_header=True,
    )
    f.text((box4[0] + box4[2]) / 2, box4[3] + 38, "Plate current Ia (mA)  ·  Left: mS  ·  Right: kΩ / μ", MUTED, 12, bold=True)

    _legend_strip(f, 56, [
        ("bold", 26, TEAL, "Primary curve / gm", False),
        ("line", 190, INK, "220 kΩ / load line / μ", False),
        ("line", 364, ORANGE, "1.2 W limit / rp (kΩ)", True),
        ("dot", 542, ORANGE, "Operating point", False),
    ])

    f.text(400, 626, "Simulated directly from built-in ECC83 subcircuit (.DC, .OP, and 1 Hz small-signal .AC)", INK, 12.5, bold=True)
    f._write("ecc83-characteristics-plot.svg")


def transfer_curves():
    data = load("tube-transfers")

    specs = [
        ("ECC83", "ECC83 (12AX7)", (-4.5, 0), [-4, -3, -2, -1, 0], [0, 2, 4, 6, 8], 250.0, (-2.0, 1.20), "Va: 100 … 300 V", "Va"),
        ("ECC82", "ECC82 (12AU7)", (-24, 0), [-24, -18, -12, -6, 0], [0, 10, 20, 30, 40], 250.0, (-8.5, 10.5), "Va: 100 … 300 V", "Va"),
        ("ECC81", "ECC81 (12AT7)", (-7, 0), [-7, -5, -3, -1, 0], [0, 10, 20, 30], 250.0, (-2.0, 10.0), "Va: 100 … 300 V", "Va"),
        ("ECC88", "ECC88 (6DJ8)", (-6, 0), [-6, -4, -2, 0], [0, 10, 20, 30, 40], 90.0, (-1.3, 15.0), "Va: 60 … 150 V", "Va"),
        ("T300B", "300B", (-100, 0), [-100, -75, -50, -25, 0], [0, 60, 120, 180], 300.0, (-61.0, 60.0), "Va: 150 … 400 V", "Va"),
        ("EL34", "EL34 (Va = 250 V)", (-35, 0), [-35, -25, -15, -5, 0], [0, 100, 200, 300], 250.0, (-13.5, 100.0), "Vg2: 150 … 300 V", "Vg2"),
    ]

    f = Figure(
        "Transfer characteristics (Ia vs. Vg across supply voltages)",
        "Simulated plate current versus control-grid voltage with labeled plate voltages Va for five triodes and labeled screen-grid voltages Vg2 for EL34.",
        height=670,
    )

    _legend_strip(f, 56, [
        ("line", 26, CURVE_SECONDARY, "Labeled Va (or Vg2 on EL34)", False),
        ("bold", 256, TEAL, "Nominal datasheet voltage", False),
        ("dot", 478, ORANGE, "Datasheet Q-point", False),
    ])

    cols_x = (66, 462)
    rows_y = (98, 286, 474)
    panel_w, panel_h = 316, 124

    for idx, (key, label, xdom, xticks, yticks, nom_v, qp, sub, prefix) in enumerate(specs):
        box = _panel_grid(cols_x, rows_y, panel_w, panel_h, idx)
        curves = []
        nom_curve = None
        for c in data[key]["curves"]:
            val = c.get("va", c.get("vg2"))
            pts = [(p[0], p[1]) for p in c["points"]]
            clbl = f"{val:g}V"
            if abs(val - nom_v) < 1e-6:
                nom_curve = (pts, TEAL, 2.7, False, {"label": clbl, "color": TEAL, "bold": True, "priority": True, "size": 9.4})
            else:
                curves.append((pts, CURVE_SECONDARY, 1.5, False, {"label": clbl, "color": MUTED, "size": 9.0}))
        if nom_curve is not None:
            curves.append(nom_curve)
        _draw_panel(f, box, label, sub, xdom, xticks, yticks, curves, qpoints=[qp])

    f.text(400, 654, "Control-grid voltage Vg (V)  ·  Vertical axes: plate current Ia (mA)", INK, 13, bold=True)
    f._write("tube-transfer-curves-plot.svg")


def triode_comparisons():
    data = load("tube-triode-compare")

    f = Figure(
        "Triode comparison: gain, μ contours, gm and grid current",
        "Comparison across built-in triodes of common-cathode plate versus grid voltage, constant-current contours, small-signal transconductance versus plate current, and positive-grid conduction.",
        height=644,
    )

    cols_x = (66, 462)
    rows_y = (112, 384)
    panel_w, panel_h = 316, 158

    palette = {
        "ECC83": (TEAL, 2.6, False),
        "ECC81": (ORANGE, 2.2, False),
        "ECC88": (INK, 2.3, False),
        "6SN7GT": (CURVE_INDIGO, 2.0, False),
        "ECC82": (CURVE_SECONDARY, 2.0, True),
        "12BH7A": (CURVE_FOREST, 2.0, False),
        "300B": (CURVE_INDIGO, 2.1, False),
        "EL34": (ORANGE, 2.2, False),
        "KT88": (INK, 2.4, False),
    }

    _legend_strip(f, 56, [
        ("bold", 26, TEAL, "ECC83", False),
        ("bold", 104, ORANGE, "ECC81 / EL34", False),
        ("bold", 226, INK, "ECC88 / KT88", False),
        ("line", 354, CURVE_FOREST, "12BH7A", False),
        ("line", 442, CURVE_INDIGO, "6SN7GT / 300B", False),
        ("line", 574, CURVE_SECONDARY, "ECC82", True),
    ])

    # Panel 1: Common-cathode stage Va vs Vg (B+ = 250 V)
    st_xs = {"ECC83": (-1.7, -2.5), "ECC81": (-4.5, -3.5), "6SN7GT": (-8.5, -7.0), "ECC82": (-10.5, -12.0), "12BH7A": (-13.5, -11.5)}
    st_curves = []
    for name in ("ECC83", "ECC81", "6SN7GT", "ECC82", "12BH7A"):
        col, w, dash = palette[name]
        st_curves.append(([(p[0], p[1]) for p in data["stages"][name]], col, w, dash,
                          {"label": name, "color": col, "bold": name in ("ECC83", "ECC81"), "priority": name in ("ECC83", "ECC81"), "mode": "at_x", "xs": st_xs[name], "size": 9.2}))
    box1 = _panel_grid(cols_x, rows_y, panel_w, panel_h, 0)
    _draw_panel(
        f,
        box1,
        "Common-cathode Va vs. Vg",
        "ECC83: 100k · others: 22k (B+ = 250 V)",
        (-18, 0),
        [-18, -12, -6, 0],
        [0, 50, 100, 150, 200, 250],
        st_curves,
        stacked_header=True,
    )
    f.text(box1[0] + panel_w / 2, box1[3] + 38, "Grid voltage Vg (V)  ·  Vertical: Va (V)", MUTED, 12, bold=True)

    # Panel 2: Constant-current contours (Vg vs Va)
    ci_xs = {"ECC83": (270, 320), "ECC81": (330, 260), "ECC88": (160, 190), "6SN7GT": (340, 280), "ECC82": (290, 220), "12BH7A": (220, 300)}
    ci_curves = []
    for name in ("ECC83", "ECC81", "ECC88", "6SN7GT", "ECC82", "12BH7A"):
        col, w, dash = palette[name]
        ci_curves.append(([(p[0], p[1]) for p in data["constI"][name]["points"]], col, w, dash,
                          {"label": name, "color": col, "bold": name in ("ECC83", "ECC88"), "priority": name in ("ECC83", "ECC81", "ECC88"), "mode": "at_x", "xs": ci_xs[name], "size": 9.0}))
    box2 = _panel_grid(cols_x, rows_y, panel_w, panel_h, 1)
    _draw_panel(
        f,
        box2,
        "Constant-current Vg vs. Va",
        "Nominal Ia per tube (slope ≈ μ)",
        (0, 400),
        [0, 100, 200, 300, 400],
        [-18, -12, -6, 0],
        ci_curves,
        stacked_header=True,
    )
    f.text(box2[0] + panel_w / 2, box2[3] + 38, "Plate voltage Va (V)  ·  Vertical: Vg (V)", MUTED, 12, bold=True)

    # Panel 3: gm vs Ia across 6 small-signal triodes
    gm_curves = []
    gm_q = [
        (1.2, 1.6, ORANGE),
        (10.5, 2.2, ORANGE),
        (9.0, 2.6, ORANGE),
        (11.5, 3.1, ORANGE),
        (10.0, 5.5, ORANGE),
        (15.0, 12.5, ORANGE),
    ]
    gm_xs = {"ECC88": (18, 12), "ECC81": (16, 13), "12BH7A": (20, 17), "6SN7GT": (21, 16), "ECC82": (21, 15), "ECC83": (3.8, 2.5)}
    for name in ("ECC83", "ECC82", "6SN7GT", "12BH7A", "ECC81", "ECC88"):
        col, w, dash = palette[name]
        gm_curves.append(([(r[1], r[2]) for r in data["gmCurves"][name]], col, w, dash,
                          {"label": name, "color": col, "bold": name in ("ECC88", "ECC83"), "priority": name in ("ECC88", "ECC81", "ECC83"), "mode": "at_x", "xs": gm_xs[name], "size": 9.0}))
    box3 = _panel_grid(cols_x, rows_y, panel_w, panel_h, 2)
    _draw_panel(
        f,
        box3,
        "Transconductance gm vs. Ia",
        "ECC88 at 90 V · others 250 V",
        (0, 25),
        [0, 5, 10, 15, 20, 25],
        [0, 4, 8, 12, 16],
        gm_curves,
        qpoints=gm_q,
        stacked_header=True,
    )
    f.text(box3[0] + panel_w / 2, box3[3] + 38, "Plate current Ia (mA)  ·  Vertical: gm (mS)", MUTED, 12, bold=True)

    # Panel 4: Positive grid current Ig vs Vg (> 0 V)
    ig_curves = []
    for name in ("KT88", "EL34", "300B", "ECC88", "ECC83"):
        col, w, dash = palette[name]
        ig_curves.append(([(p[0], p[1]) for p in data["gridCurrent"][name]], col, w, dash,
                          {"label": name, "color": col, "bold": name in ("KT88", "ECC83"), "priority": name in ("KT88", "EL34", "ECC83"), "mode": "pentode_right", "size": 9.2}))
    box4 = _panel_grid(cols_x, rows_y, panel_w, panel_h, 3)
    _draw_panel(
        f,
        box4,
        "Positive grid conduction Ig",
        "IG1 · max(Vgk, 0)^1.5",
        (-0.5, 2.5),
        [-0.5, 0, 0.5, 1, 1.5, 2, 2.5],
        [0, 2, 4, 6, 8],
        ig_curves,
        stacked_header=True,
    )
    f.text(box4[0] + panel_w / 2, box4[3] + 38, "Grid voltage Vg (V)  ·  Vertical: Ig (mA)", MUTED, 12, bold=True)

    f.text(400, 626, "Orange dots in panel 3 mark each triode's typical datasheet gm at its nominal Class A bias", INK, 12.5, bold=True)
    f._write("triode-comparison-plot.svg")


def pentode_screen_and_parameters():
    data = load("tube-pentode-detail")

    f = Figure(
        "Power pentodes: screen current, Vg2 scaling, triode mode & gm",
        "Plate and screen currents versus control grid, EL34 plate current across labeled screen voltages Vg2, triode-strapped comparison across five power tubes, and transconductance versus plate current.",
        height=644,
    )

    cols_x = (66, 462)
    rows_y = (112, 384)
    panel_w, panel_h = 316, 158

    p_palette = {
        "KT88": (INK, 2.4, False),
        "EL34": (TEAL, 2.5, False),
        "6L6GC": (ORANGE, 2.1, False),
        "EL84": (CURVE_FOREST, 2.2, False),
        "6V6GT": (CURVE_INDIGO, 2.0, True),
    }

    _legend_strip(f, 56, [
        ("bold", 26, INK, "KT88", False),
        ("bold", 100, TEAL, "EL34 / 250 V", False),
        ("bold", 218, ORANGE, "6L6GC / Ig2", False),
        ("bold", 336, CURVE_FOREST, "EL84", False),
        ("line", 412, CURVE_INDIGO, "6V6GT", True),
        ("dot", 498, ORANGE, "Datasheet Q-point", False),
    ])

    # Panel 1: EL34 & EL84 Ia (solid) and Ig2 (dashed) vs Vg1 at Va = Vg2 = 250 V
    sc_el34 = data["screenCurves"]["EL34"]
    sc_el84 = data["screenCurves"]["EL84"]
    box1 = _panel_grid(cols_x, rows_y, panel_w, panel_h, 0)
    _draw_panel(
        f,
        box1,
        "Plate & screen current",
        "Ia solid · Ig2 dashed (Va = Vg2 = 250 V)",
        (-30, 0),
        [-30, -20, -10, 0],
        [0, 60, 120, 180, 240],
        [
            ([(r[0], r[1]) for r in sc_el34], TEAL, 2.5, False, {"label": "EL34 Ia", "color": TEAL, "bold": True, "priority": True, "mode": "at_x", "xs": (-11, -15), "size": 9.5}),
            ([(r[0], r[2]) for r in sc_el34], ORANGE, 2.2, True, {"label": "EL34 Ig2", "color": ORANGE, "bold": True, "priority": True, "mode": "at_x", "xs": (-5, -8), "size": 9.2}),
            ([(r[0], r[1]) for r in sc_el84], CURVE_FOREST, 2.2, False, {"label": "EL84 Ia", "color": CURVE_FOREST, "bold": True, "priority": True, "mode": "at_x", "xs": (-4, -6), "size": 9.4}),
            ([(r[0], r[2]) for r in sc_el84], CURVE_INDIGO, 1.9, True, {"label": "EL84 Ig2", "color": CURVE_INDIGO, "mode": "at_x", "xs": (-3, -5), "size": 9.0}),
        ],
        qpoints=[(-13.5, 100.0, ORANGE), (-13.5, 14.9, ORANGE), (-7.3, 48.0, ORANGE), (-7.3, 5.5, ORANGE)],
        stacked_header=True,
    )
    f.text(box1[0] + panel_w / 2, box1[3] + 38, "Control-grid voltage Vg1 (V)  ·  Vertical: mA", MUTED, 12, bold=True)

    # Panel 2: EL34 plate current vs Va at Vg1 = -13.5 V for Vg2 = 150, 200, 250, 300 V
    vg2_curves = []
    for entry in data["el34ByVg2"]:
        vg2 = entry["vg2"]
        pts = [(p[0], p[1]) for p in entry["points"]]
        is250 = abs(vg2 - 250.0) < 1e-6
        col = TEAL if is250 else CURVE_SECONDARY
        vg2_curves.append((
            pts, col, 2.7 if is250 else 1.8, False,
            {"label": f"Vg2={vg2:g}V", "color": col if is250 else MUTED, "bold": is250, "priority": True, "mode": "pentode_right", "size": 9.5},
        ))
    box2 = _panel_grid(cols_x, rows_y, panel_w, panel_h, 1)
    _draw_panel(
        f,
        box2,
        "EL34 across screen voltage",
        "Vg1 = −13.5 V · labeled Vg2 curves",
        (0, 450),
        [0, 150, 300, 450],
        [0, 50, 100, 150, 200],
        vg2_curves,
        qpoints=[(250, 100.0, ORANGE)],
        stacked_header=True,
    )
    f.text(box2[0] + panel_w / 2, box2[3] + 38, "Plate voltage Va (V)  ·  Vertical: Ia (mA)", MUTED, 12, bold=True)

    # Panel 3: Triode-strapped (G2 = P) at Vg1 = -10 V across all 5 power tubes
    ts_curves = []
    for name in ("KT88", "EL34", "6L6GC", "EL84", "6V6GT"):
        col, w, dash = p_palette[name]
        ts_curves.append(([(p[0], p[1]) for p in data["triodeStrapped"][name]], col, w, dash,
                          {"label": name, "color": col, "bold": name in ("KT88", "EL34"), "priority": name in ("KT88", "EL34", "6L6GC"), "mode": "auto", "size": 9.3}))
    box3 = _panel_grid(cols_x, rows_y, panel_w, panel_h, 2)
    _draw_panel(
        f,
        box3,
        "Triode-strapped (G2 = P)",
        "All five power tubes at Vg1 = −10 V",
        (0, 400),
        [0, 100, 200, 300, 400],
        [0, 80, 160, 240, 320],
        ts_curves,
        stacked_header=True,
    )
    f.text(box3[0] + panel_w / 2, box3[3] + 38, "Plate voltage Va = Vg2 (V)  ·  Vertical: Ia (mA)", MUTED, 12, bold=True)

    # Panel 4: Power-tube gm vs Ia at Va = Vg2 = 250 V
    pgm_xs = {"EL84": (78, 92), "EL34": (155, 130), "KT88": (175, 115), "6L6GC": (115, 95), "6V6GT": (70, 60)}
    pgm_curves = []
    for name in ("KT88", "EL34", "6L6GC", "EL84", "6V6GT"):
        col, w, dash = p_palette[name]
        pgm_curves.append(([(r[0], r[1]) for r in data["gmCurves"][name]], col, w, dash,
                           {"label": name, "color": col, "bold": name in ("EL34", "KT88"), "priority": True, "mode": "at_x", "xs": pgm_xs[name], "size": 9.3}))
    pgm_q = [
        (48.0, 11.3, ORANGE),
        (100.0, 11.0, ORANGE),
        (72.0, 6.0, ORANGE),
        (45.0, 4.1, ORANGE),
        (140.0, 11.5, ORANGE),
    ]
    box4 = _panel_grid(cols_x, rows_y, panel_w, panel_h, 3)
    _draw_panel(
        f,
        box4,
        "Transconductance gm vs. Ia",
        "Va = Vg2 = 250 V",
        (0, 200),
        [0, 50, 100, 150, 200],
        [0, 4, 8, 12, 16],
        pgm_curves,
        qpoints=pgm_q,
        stacked_header=True,
    )
    f.text(box4[0] + panel_w / 2, box4[3] + 38, "Plate current Ia (mA)  ·  Vertical: gm (mS)", MUTED, 12, bold=True)

    f.text(400, 626, "Simulated directly from KOREN_PENTODE presets (.DC and 1 Hz small-signal .AC)", INK, 12.5, bold=True)
    f._write("pentode-screen-and-parameters-plot.svg")


def amplifier_ecc83_12bh7a():
    data = load("tube-ecc83-12bh7a")
    meas = data["measurements"]
    gain_1k = meas["gain_1khz"]
    bias = meas["output_bias"]
    vpp = meas["output_pp"]

    f = Figure(
        "ECC83 + 12BH7A two-stage amplifier",
        f"Flat gain of {gain_1k:.2f} V/V at 1 kHz and clean {vpp:.2f} V peak-to-peak steady-state output around {bias:.1f} V DC.",
        height=492,
    )

    ac_pts = [(math.log10(row[0]), row[1]) for row in data["ac"]]
    ticks = {2: "100", 3: "1k", 4: "10k", 5: "100k"}
    f.axes((2, 5), ticks, [0, 10, 20, 30, 40], "AC voltage gain, VM(output) (V/V)", 76, 206)
    f.curve(ac_pts, TEAL)
    f.line(f.x(3), f.y(0), f.x(3), f.y(gain_1k), ORANGE, 1.6, True)
    f.dot(f.x(3), f.y(gain_1k), ORANGE)
    f.text(f.x(3) + 16, f.y(gain_1k) + 22, f"1 kHz  ·  {gain_1k:.2f} V/V", ORANGE, 15, "start", bold=True)
    f.text((LEFT + RIGHT) / 2, 250, "Frequency (Hz, logarithmic scale)", INK, 15, bold=True)

    vout_pts = [(row[0] * 1e3, row[2]) for row in data["tran"]]
    vout_win = window(vout_pts, 1.0, 3.0)
    f.axes((1, 3), [1, 1.5, 2, 2.5, 3], [163.5, 164, 164.5, 165, 165.5], "Steady-state output, V(output) (V)", 296, 424)
    f.text(RIGHT, 283, f"{vpp:.2f} Vpp  ·  DC bias {bias:.1f} V", ORANGE, 15, "end", bold=True)
    f.line(LEFT, f.y(bias), RIGHT, f.y(bias), ORANGE, 1.4, True)
    f.curve(vout_win, TEAL)

    f.save("tube-ecc83-12bh7a", "Time (ms)")


def amplifier_ecc83_el84():
    data = load("tube-ecc83-el84")
    meas = data["measurements"]
    gain_1k = meas["speaker_gain_1khz"]
    vpp = meas["speaker_pp"]

    f = Figure(
        "ECC83 + EL84 single-ended amplifier (8 Ω load)",
        f"Parafeed Class A1 output stage delivers {gain_1k:.2f} V/V gain at 1 kHz and {vpp:.2f} V peak-to-peak across 8 Ω.",
        height=492,
    )

    ac_pts = [(math.log10(row[0]), row[1]) for row in data["ac"]]
    ticks = {
        math.log10(50): "50",
        2.0: "100",
        math.log10(500): "500",
        3.0: "1k",
        math.log10(5000): "5k",
        4.0: "10k",
        math.log10(50000): "50k",
    }
    f.axes((math.log10(50), math.log10(50000)), ticks, [0, 20, 40, 60, 80], "Speaker gain, VM(speaker) (V/V)", 76, 206)
    f.curve(ac_pts, TEAL)
    f.line(f.x(3.0), f.y(0), f.x(3.0), f.y(gain_1k), ORANGE, 1.6, True)
    f.dot(f.x(3.0), f.y(gain_1k), ORANGE)
    f.text(f.x(3.0) + 16, f.y(gain_1k) + 22, f"1 kHz  ·  {gain_1k:.2f} V/V", ORANGE, 15, "start", bold=True)
    f.text((LEFT + RIGHT) / 2, 250, "Frequency (Hz, logarithmic scale)", INK, 15, bold=True)

    vspk_pts = [(row[0] * 1e3, row[2]) for row in data["tran"]]
    vspk_win = window(vspk_pts, 2.0, 4.0)
    f.axes((2, 4), [2, 2.5, 3, 3.5, 4], [-3, -1.5, 0, 1.5, 3], "Speaker voltage, V(speaker) across 8 Ω (V)", 296, 424)
    f.text(RIGHT, 283, f"{vpp:.2f} Vpp  ·  EL84 Idc {meas['pwr_plate_current'] * 1000:.1f} mA", ORANGE, 15, "end", bold=True)
    f.curve(vspk_win, TEAL)

    f.save("tube-ecc83-el84", "Time (ms)")


def harmonics_analysis():
    data = load("tube-harmonics")

    f = Figure(
        "Harmonic distortion analysis (.FOUR 1 kHz)",
        "Simulated H2, H3, H4 and THD across all twelve tubes, ECC83 drive level with positive-grid onset, EL34 pentode versus triode load sweep showing the H2 null, and single-ended versus balanced push-pull EL34.",
        height=652,
    )

    _legend_strip(f, 56, [
        ("bold", 26, TEAL, "H2 (2nd harmonic)", False),
        ("bold", 198, ORANGE, "H3 (3rd harmonic)", False),
        ("line", 370, INK, "THD / Total", False),
        ("line", 494, CURVE_INDIGO, "H4 / Triode-strapped", True),
    ])

    cols_x = (66, 462)
    rows_y = (112, 388)
    panel_w, panel_h = 316, 158

    # Panel 1: All 12 tubes H2 vs H3 grouped bars (Triodes + Pentodes in Pentode mode)
    b1 = _panel_grid(cols_x, rows_y, panel_w, panel_h, 0)
    x0, y0, x1, y1 = b1
    f.text(x0, y0 - 24, "Class A H2 vs. H3 across all 12 tubes", INK, 14, "start", bold=True)
    f.text(x0, y0 - 8, "~40% bias drive · triodes H2-dominant, pentodes add H3", MUTED, 11.5, "start")
    rows12 = [r for r in data["byTube"] if r["mode"] != "Triode(G2=P)"]
    ymax1 = 6.0
    fy1 = lambda v: y1 - (y1 - y0) * (v / ymax1)
    for yv in (0, 2, 4, 6):
        f.line(x0, fy1(yv), x1, fy1(yv), MUTED if yv == 0 else GRID, 1)
        f.text(x0 - 7, fy1(yv) + 4, f"{yv}", MUTED, 12, "end")
    f.line(x0, y0, x0, y1, GRID, 1)
    f.line(x1, y0, x1, y1, GRID, 1)
    step_x = (x1 - x0) / len(rows12)
    # Vertical separator between 7 triodes and 5 pentodes
    sep_x = x0 + 7 * step_x
    f.line(sep_x, y0, sep_x, y1, MUTED, 1.0, dash=True)
    short_names = {
        "ECC83": "83", "12BH7A": "BH7", "ECC82": "82", "ECC81": "81",
        "6SN7GT": "6SN", "ECC88": "88", "300B": "300B",
        "EL84": "E84", "EL34": "E34", "6L6GC": "6L6", "6V6GT": "6V6", "KT88": "K88",
    }
    for i, r in enumerate(rows12):
        cx = x0 + (i + 0.5) * step_x
        h2v = min(ymax1, r["h2"])
        h3v = min(ymax1, r["h3"])
        bw = 8.5
        if h2v > 0.02:
            f.rect(f"{cx - bw - 0.8:.2f}", f"{fy1(h2v):.2f}", f"{bw:.2f}", f"{y1 - fy1(h2v):.2f}", TEAL)
        if h3v > 0.02:
            f.rect(f"{cx + 0.8:.2f}", f"{fy1(h3v):.2f}", f"{bw:.2f}", f"{y1 - fy1(h3v):.2f}", ORANGE)
        f.text(cx, y1 + 16, short_names[r["tube"]], MUTED, 9.5, "middle")
    f.text(x0 + 3.5 * step_x, y0 + 13, "Triodes", TEAL, 10.5, "middle", bold=True)
    f.text(x0 + 9.5 * step_x, y0 + 13, "Pentodes", ORANGE, 10.5, "middle", bold=True)
    f.text(x0 + panel_w / 2, y1 + 38, "Tube model  ·  Vertical: harmonic level (% of H1)", MUTED, 12, bold=True)

    # Panel 2: ECC83 H2, H3, H4, THD vs Input Drive (B+ = 250 V, Rp = 100k, Rg = 100k, Vg0 = -1.5 V)
    ed = data["ecc83Drive"]
    b2 = _panel_grid(cols_x, rows_y, panel_w, panel_h, 1)
    _draw_panel(
        f,
        b2,
        "ECC83 harmonics vs. input drive",
        "B+ = 250 V, Rp = 100k, Vg0 = −1.5 V (Rg = 100k)",
        (0, 2.2),
        [0, 0.5, 1, 1.5, 2],
        [0, 4, 8, 12, 16],
        [
            ([(r["vinPk"], r["thd"]) for r in ed], INK, 2.0, True, {"label": "THD", "color": INK, "bold": True, "priority": True, "mode": "at_x", "xs": (1.85, 1.4), "size": 9.6}),
            ([(r["vinPk"], r["h2"]) for r in ed], TEAL, 2.6, False, {"label": "H2", "color": TEAL, "bold": True, "priority": True, "mode": "at_x", "xs": (1.1, 0.8), "size": 9.8}),
            ([(r["vinPk"], r["h3"]) for r in ed], ORANGE, 2.5, False, {"label": "H3", "color": ORANGE, "bold": True, "priority": True, "mode": "at_x", "xs": (1.95, 1.75), "size": 9.8}),
            ([(r["vinPk"], r["h4"]) for r in ed], CURVE_INDIGO, 1.8, True, {"label": "H4", "color": CURVE_INDIGO, "bold": False, "priority": False, "mode": "at_x", "xs": (2.05, 1.85), "size": 9.2}),
        ],
        vlines=[(1.5, ORANGE)],
        extra_labels=[(1.46, 14.2, "Vg=0V", ORANGE, "end", 9.5, True)],
        stacked_header=True,
    )
    f.text(b2[0] + panel_w / 2, b2[3] + 38, "Input drive Vin (Vpk)  ·  Vertical: %", MUTED, 12, bold=True)

    # Panel 3: EL34 Pentode vs Triode H2 & H3 vs Load RL (showing iconic 1.45 kOhm H2 null!)
    el = data["el34Load"]
    b3 = _panel_grid(cols_x, rows_y, panel_w, panel_h, 2)
    _draw_panel(
        f,
        b3,
        "EL34 distortion vs. load RL",
        "Va = Vg2 = 250 V, Vg1 = −13.5 V, Vin = 8 Vpk",
        (1, 5),
        [1, 2, 3, 4, 5],
        [0, 5, 10, 15, 20],
        [
            ([(r["rlK"], r["pentH2"]) for r in el], TEAL, 2.6, False, {"label": "Pent H2", "color": TEAL, "bold": True, "priority": True, "mode": "at_x", "xs": (3.4, 2.8), "size": 9.5}),
            ([(r["rlK"], r["pentH3"]) for r in el], ORANGE, 2.3, False, {"label": "Pent H3", "color": ORANGE, "bold": True, "priority": True, "mode": "at_x", "xs": (4.1, 3.3), "size": 9.5}),
            ([(r["rlK"], r["triThd"]) for r in el], CURVE_INDIGO, 2.0, True, {"label": "Triode THD", "color": CURVE_INDIGO, "bold": True, "priority": True, "mode": "at_x", "xs": (3.8, 2.6), "size": 9.2}),
        ],
        qpoints=[(1.45, 0.13, ORANGE)],
        extra_labels=[(1.52, 8.2, "H2 null (0.13%)", TEAL, "start", 9.0, True)],
        stacked_header=True,
    )
    f.text(b3[0] + panel_w / 2, b3[3] + 38, "Plate load RL (kΩ)  ·  Vertical: distortion (%)", MUTED, 12, bold=True)

    # Panel 4: Single-Ended vs Balanced Push-Pull EL34 spectrum (RL = 2.5k, Vin = 8 Vpk)
    pp = data["pushPull"]
    b4 = _panel_grid(cols_x, rows_y, panel_w, panel_h, 3)
    x0, y0, x1, y1 = b4
    f.text(x0, y0 - 24, "Single-ended vs. push-pull EL34", INK, 14, "start", bold=True)
    f.text(x0, y0 - 8, "Balanced push-pull cancels H2 & H4 (~−86 dB)", MUTED, 11.5, "start")
    ymax4 = 8.0
    fy4 = lambda v: y1 - (y1 - y0) * (v / ymax4)
    for yv in (0, 2, 4, 6, 8):
        f.line(x0, fy4(yv), x1, fy4(yv), MUTED if yv == 0 else GRID, 1)
        f.text(x0 - 7, fy4(yv) + 4, f"{yv}", MUTED, 12, "end")
    f.line(x0, y0, x0, y1, GRID, 1)
    f.line(x1, y0, x1, y1, GRID, 1)
    cats = [("H2", "h2"), ("H3", "h3"), ("H4", "h4"), ("H5", "h5"), ("THD", "thd")]
    cstep = (x1 - x0) / len(cats)
    for i, (lbl, key) in enumerate(cats):
        cx = x0 + (i + 0.5) * cstep
        se_v = pp["se"][key]
        pp_v = pp["bal"][key]
        bw = 16.0
        if se_v > 0.01:
            f.rect(f"{cx - bw - 4:.2f}", f"{fy4(se_v):.2f}", f"{bw:.2f}", f"{y1 - fy4(se_v):.2f}", TEAL)
            _draw_halo_text(f, cx - bw / 2 - 4, fy4(se_v) - 5, f"{se_v:.2f}", TEAL, size=8.5, anchor="middle", bold=True)
        if pp_v > 0.01:
            f.rect(f"{cx + 4:.2f}", f"{fy4(pp_v):.2f}", f"{bw:.2f}", f"{y1 - fy4(pp_v):.2f}", ORANGE)
            _draw_halo_text(f, cx + bw / 2 + 4, fy4(pp_v) - 5, f"{pp_v:.2f}", ORANGE, size=8.5, anchor="middle", bold=True)
        else:
            _draw_halo_text(f, cx + bw / 2 + 4, y1 - 5, "0.00", ORANGE, size=8.5, anchor="middle", bold=True)
        f.text(cx, y1 + 18, lbl, MUTED, 11.5, "middle", bold=True)
    # Mini inline key cleanly in the open top-center region above H4/H5
    f.rect(f"{x0 + 132:.2f}", f"{y0 + 7:.2f}", "10", "10", TEAL)
    f.text(x0 + 146, y0 + 16, "Single-ended", TEAL, 10.5, "start", bold=True)
    f.rect(f"{x0 + 132:.2f}", f"{y0 + 22:.2f}", "10", "10", ORANGE)
    f.text(x0 + 146, y0 + 31, "Push-pull", ORANGE, 10.5, "start", bold=True)
    f.text(x0 + panel_w / 2, y1 + 38, "Harmonic component  ·  Vertical: %", MUTED, 12, bold=True)

    f.text(400, 634, "Computed by SpiceSharpParser's built-in .TRAN + .FOUR 1 kHz harmonic analyzer", INK, 12.5, bold=True)
    f._write("tube-harmonics-plot.svg")


def draw():
    triode_curves()
    pentode_curves()
    ecc83_detailed()
    transfer_curves()
    triode_comparisons()
    pentode_screen_and_parameters()
    harmonics_analysis()
    amplifier_ecc83_12bh7a()
    amplifier_ecc83_el84()
