"""Shared, dependency-free SVG drawing utilities for documentation figures."""
import json
import math
from pathlib import Path
from xml.sax.saxutils import escape

ROOT = Path(__file__).resolve().parents[2]
WORK = ROOT / "artifacts/docs-figures"
OUTPUT = ROOT / "src/docs/figures"
INK, MUTED, GRID = "#17324d", "#425d72", "#dce6ec"
TEAL, ORANGE = "#087e83", "#b65324"
LEFT, RIGHT = 90, 758


def load(name):
    return json.loads((WORK / f"{name}.json").read_bytes())


def samples(data, signal, run=0, scale=1):
    trace = data["traces"][run]
    column = 1 + trace["signals"].index(signal)
    return [(row[0] * scale, row[column]) for row in trace["rows"]]


def crossing(points, level):
    """Interpolate the first crossing on the actual simulation time grid."""
    for (x0, y0), (x1, y1) in zip(points, points[1:]):
        if y0 <= level < y1:
            return x0 + (level - y0) * (x1 - x0) / (y1 - y0)
    raise ValueError(f"No rising crossing at {level}")


_NARROW_CHARS = set("ilI1!|.,:;'`()[]{} ")
_WIDE_CHARS = set("WMmw@Ω—≈→←↔µ%∞∑∆")


def estimate_text_width(text, size, bold=False):
    """Conservative pure-Python pixel width estimate calibrated for DejaVu Sans."""
    s = str(text)
    if not s:
        return 0.0
    units = 0.0
    for ch in s:
        if ch in _NARROW_CHARS:
            units += 0.36
        elif ch in _WIDE_CHARS:
            units += 0.96
        elif ch.isupper():
            units += 0.75
        else:
            units += 0.64
    return units * size * (1.09 if bold else 1.02)


def fit_font_size(text, max_width, size, bold=False, min_size=7.0):
    """Scale font size down only when needed so text stays within max_width."""
    est = estimate_text_width(text, size, bold)
    if est <= max_width or est <= 0:
        return size
    return round(max(min_size, size * (max_width / est)), 1)


class Figure:
    def __init__(self, title, description, height=340):
        self.height = height
        self.content = [
            f'<svg xmlns="http://www.w3.org/2000/svg" width="800" height="{height}" '
            f'viewBox="0 0 800 {height}" role="img" aria-labelledby="title description">',
            f'<title id="title">{escape(title)}</title>',
            f'<desc id="description">{escape(description)}</desc>',
            f'<rect width="800" height="{height}" fill="white"/>',
            '<g font-family="DejaVu Sans, Arial, sans-serif">',
        ]
        title_size = fit_font_size(title, 744.0, 21.0, bold=True, min_size=12.0)
        self.text(26, 34, title, INK, title_size, "start", bold=True)

    def text(self, x, y, label, color=MUTED, size=15, anchor="middle", bold=False):
        if x == 26 and anchor == "start" and 48 <= y <= 62:
            size = fit_font_size(label, 744.0, size, bold=bold, min_size=8.5)
        self.content.append(
            f'<text x="{x:.2f}" y="{y:.2f}" text-anchor="{anchor}" font-size="{size}" '
            f'font-weight="{700 if bold else 400}" fill="{color}">{escape(str(label))}</text>')

    def line(self, x1, y1, x2, y2, color=GRID, width=1, dash=False):
        style = ' stroke-dasharray="5 5"' if dash else ""
        self.content.append(f'<path d="M{x1:.2f},{y1:.2f} L{x2:.2f},{y2:.2f}" '
                            f'stroke="{color}" stroke-width="{width}"{style}/>')

    def dot(self, x, y, color=TEAL):
        self.content.append(f'<circle cx="{x:.2f}" cy="{y:.2f}" r="5" '
                            f'fill="{color}" stroke="white" stroke-width="2"/>')

    def rect(self, x, y, width, height, fill, stroke="none", radius=0):
        self.content.append(
            f'<rect x="{x}" y="{y}" width="{width}" height="{height}" rx="{radius}" '
            f'fill="{fill}" stroke="{stroke}"/>')

    def arrow(self, x1, y1, x2, y2, color=INK, width=2):
        angle = math.atan2(y2 - y1, x2 - x1)
        dx, dy = math.cos(angle), math.sin(angle)
        x, y = x2 - 9 * dx, y2 - 9 * dy
        self.line(x1, y1, x, y, color, width)
        self.content.append(
            f'<polygon points="{x2},{y2} {x - 5 * dy:.2f},{y + 5 * dx:.2f} '
            f'{x + 5 * dy:.2f},{y - 5 * dx:.2f}" fill="{color}"/>')

    def axes(self, domain, ticks, values, label, top=78, bottom=270, show_x=True):
        self.x = lambda x: LEFT + (RIGHT - LEFT) * (x - domain[0]) / (domain[1] - domain[0])
        self.y = lambda y: bottom - (bottom - top) * (y - values[0]) / (values[-1] - values[0])
        self.text(LEFT, top - 13, label, INK, 15, "start", bold=True)
        for t in values:
            self.line(LEFT, self.y(t), RIGHT, self.y(t), MUTED if t == 0 else GRID)
            self.text(LEFT - 10, self.y(t) + 5, f"{t:g}".replace("-", "−"), anchor="end")
        for t in ticks:
            self.line(self.x(t), top, self.x(t), bottom)
            if show_x:
                value = ticks[t] if isinstance(ticks, dict) else str(t).replace("-", "−")
                self.text(self.x(t), bottom + 24, value)

    def curve(self, points, color=TEAL, dashed=False):
        # Drop points closer than one pixel to the previous one, retaining vertical edges.
        coords = []
        for x, y in points:
            u, v = self.x(x), self.y(y)
            if not coords or abs(u - coords[-1][0]) >= 1 or abs(v - coords[-1][1]) >= 1:
                coords.append((u, v))
        coords.append((u, v))
        path = " ".join(f"{u:.2f},{v:.2f}" for u, v in coords)
        style = ' stroke-dasharray="9 5"' if dashed else ""
        self.content.append(f'<polyline points="{path}" fill="none" stroke="{color}" '
                            f'stroke-width="3" stroke-linejoin="round"{style}/>')

    def save(self, name, xlabel):
        self.text((LEFT + RIGHT) / 2, self.height - 15, xlabel, INK, 16, bold=True)
        self._write(f"{name}-plot.svg")

    def diagram(self, name):
        self._write(f"{name}-diagram.svg")

    def _write(self, filename):
        self.content.extend(["</g>", "</svg>"])
        (OUTPUT / filename).write_text("\n".join(self.content) + "\n", encoding="utf-8", newline="\n")


def interpolate(points, x):
    """Evaluate the plotted line between two consecutive simulation samples."""
    for (x0, y0), (x1, y1) in zip(points, points[1:]):
        if x0 <= x <= x1 and x1 > x0:
            return y0 + (y1 - y0) * (x - x0) / (x1 - x0)
    raise ValueError(f"No sample interval at {x}")


def window(points, start, stop):
    """Clip a time series to an interval, including the two endpoints."""
    return [(start, interpolate(points, start)),
            *((x, y) for x, y in points if start < x < stop),
            (stop, interpolate(points, stop))]


def legend(f, entries, x=410, y=58, spacing=166):
    for i, (name, color, dashed) in enumerate(entries):
        left = x + i * spacing
        f.line(left, y, left + 31, y, color, 3, dashed)
        f.text(left + 38, y + 5, name, color, 15, "start", True)
