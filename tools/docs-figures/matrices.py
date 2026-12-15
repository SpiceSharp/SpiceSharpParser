"""Worked matrix examples for the first four chapters of the solver guide."""
from plotting import Figure, GRID, INK, MUTED, ORANGE, TEAL


PALE, MINT, PEACH = "#eef3f8", "#e2f5f3", "#fff0e8"
VARIABLES = ("V(in)", "V(out)", "I(V1)", "rhs")


def table(f, x, y, columns, rows, values, width, height, *, highlight=(), new=(), rhs=False):
    """Align each equation with its unknowns. Keep the known column separate."""
    for j, name in enumerate(columns):
        f.text(x + (j + 0.5) * width, y - 10, name, INK, 14, bold=True)
    for i, (name, row) in enumerate(zip(rows, values, strict=True)):
        top = y + i * height
        f.text(x - 9, top + height / 2 + 5, name, MUTED, 15, "end")
        for j, value in enumerate(row):
            left = x + j * width
            fill, color, stroke = (PALE, INK, GRID) if value else ("white", MUTED, GRID)
            if (i, j) in highlight:
                fill, color, stroke = MINT, TEAL, TEAL
            if (i, j) in new:
                fill, color, stroke = PEACH, ORANGE, ORANGE
            f.rect(left + 2, top + 2, width - 4, height - 4, fill, stroke, 4)
            label = f"{value:g}".replace("-", "−")
            f.text(left + width / 2, top + height / 2 + 6, label, color, 17,
                   bold=bool(value) or stroke != GRID)
    if rhs:
        split = x + (len(columns) - 1) * width
        f.line(split, y - 24, split, y + len(rows) * height, MUTED, 1.4)


def assembly():
    f = Figure("Building the 10 V divider one device at a time",
               "R1 fills four cells. R2 raises the output conductance from 1 to 1.5 mS. "
               "V1 adds two unit coefficients and sets the last right-hand entry to 10 V.", 285)
    # Use volts and milliamperes throughout, so 1 / resistance in kΩ gives mS.
    stamps = [
        ("1. Connect R1", {(0, 0): 1, (0, 1): -1, (1, 0): -1, (1, 1): 1}),
        ("2. Add R2 to ground", {(1, 1): 0.5}),
        ("3. Apply V1", {(0, 2): 1, (2, 0): 1, (2, 3): 10}),
    ]
    system = [[0] * 4 for _ in range(3)]
    for k, (title, stamp) in enumerate(stamps):
        x = 56 + k * 259
        for (i, j), value in stamp.items():
            system[i][j] += value
        f.text(x + 95, 74, title, INK, 17, bold=True)
        table(f, x, 111, VARIABLES, ("in", "out", "V1"), system, 51, 38,
              highlight=stamp, rhs=True)
    assert system == [[1, -1, 1, 0], [-1, 1.5, 0, 0], [1, 0, 0, 10]]
    f.rect(28, 246, 17, 17, MINT, TEAL, 3)
    f.text(54, 260, "Changed in this step", TEAL, 15, "start", True)
    f.text(772, 260, "Voltages in V   ·   Currents in mA   ·   Conductances in mS", anchor="end")
    f.diagram("matrix-assembly")


def equation():
    f = Figure("Reading the output equation across a row",
               "Multiplying the output row by the solution gives −10 mA plus 10 mA plus "
               "zero. Their sum equals the zero current injection at out.", 308)
    # The second row of the assembled divider, with voltages in V and current in mA.
    positions = [202, 366, 530, 706]
    for x, name in zip(positions, VARIABLES):
        f.text(x, 76, name, INK, 17, bold=True)
    for x, row in zip(positions, [
        ("−1 mS", "10 V", "−10 mA"),
        ("1.5 mS", "(20/3) V", "10 mA"),
        ("0", "−(10/3) mA", "0 mA"),
    ]):
        for y, value, fill, color in zip([110, 169, 228], row, [MINT, PALE, PEACH], [TEAL, INK, ORANGE]):
            f.rect(x - 70, y - 19, 140, 38, fill, radius=5)
            f.text(x, y + 6, value, color, 17, bold=True)
        f.text(x, 146, "×", INK, 18)
        f.text(x, 205, "=", INK, 18)
    for y, label in [(110, "Coefficient"), (169, "Solution"), (228, "Product")]:
        f.text(26, y + 5, label, INK, 15, "start")
    for x, sign in [(284, "+"), (448, "+"), (617, "=")]:
        f.text(x, 234, sign, INK, 19, bold=True)
    f.rect(642, 209, 128, 38, INK, radius=5)
    f.text(706, 234, "0 mA", "white", 17, bold=True)
    f.arrow(706, 94, 706, 195, MUTED, 1.5)
    f.text(400, 286, "R1 delivers 3.33 mA to out. R2 carries 3.33 mA to ground.", INK, 16)
    f.diagram("matrix-equation")


def sparse():
    f = Figure("Two ways to reach the same sparse entry",
               "Row 2 visits columns 1, 2 and 5. Column 2 visits rows 1, 2 and 4. "
               "Both paths visit the same stored entry at row 2, column 2.", 354)
    stored = {(1, 1), (1, 2), (2, 1), (2, 2), (2, 5), (3, 5), (4, 2), (5, 3)}
    for i in range(1, 6):
        f.text(51 + 42 * i, 78, i, INK, 15, bold=True)
        f.text(48, 69 + 42 * i, i, INK, 15, bold=True)
        for j in range(1, 6):
            x, y = 51 + 42 * j, 64 + 42 * i
            f.rect(x - 19, y - 19, 38, 38, "white", GRID, 4)
            if (i, j) in stored:
                color = ORANGE if i == j == 2 else TEAL if 2 in (i, j) else INK
                f.rect(x - 12, y - 12, 24, 24, color, radius=4)
    f.text(169, 328, "8 of 25 entries allocated", INK, 16, bold=True)
    f.line(317, 63, 317, 321)
    f.text(387, 181, "Row 2", INK, 15, "end", True)
    f.text(566, 72, "Column 2", INK, 16, bold=True)
    for left, right in [(489, 517), (615, 643)]:
        f.arrow(left, 176, right, 176, MUTED)
    for top, bottom in [(130, 151), (201, 222)]:
        f.arrow(566, top, 566, bottom, MUTED)
    columns = {1: 441, 2: 566, 5: 691}
    rows = {1: 106, 2: 176, 4: 246}
    for i, j in sorted(stored):
        if 2 not in (i, j):
            continue
        x, y = columns[j], rows[i]
        color = ORANGE if i == j else TEAL
        f.rect(x - 44, y - 21, 88, 42, color, radius=6)
        f.text(x, y + 6, f"({i}, {j})", "white", 17, bold=True)
    f.text(566, 317, "One entry shared by both paths", ORANGE, 16, bold=True)
    f.diagram("matrix-sparse")


def elimination():
    f = Figure("Eliminating the first unknown",
               "Subtract twice the first row from the second. The coefficients 4 and 3 "
               "become 0 and 1, and the known value 11 becomes 1.", 287)
    before = [[2, 1, 5], [4, 3, 11]]
    factor = before[1][0] / before[0][0]
    reduced = [b - factor * a for a, b in zip(*before)]
    assert reduced == [0, 1, 1]
    for x, values, highlight in [(72, before, {(0, 0), (1, 0)}),
                                 (527, [before[0], reduced], {(1, 0), (1, 1), (1, 2)})]:
        table(f, x, 97, ("x1", "x2", "rhs"), ("r1", "r2"), values, 80, 46,
              highlight=highlight, rhs=True)
    f.text(400, 121, "r2 − 2 × r1", INK, 18, bold=True)
    f.arrow(330, 143, 470, 143, INK)
    f.text(400, 173, "4 ÷ 2 = 2", MUTED, 16)
    for x, (a, b), answer in zip([141, 397, 656], zip(*before), reduced):
        f.text(x, 229, f"{b} − {factor:g} × {a} = {answer:g}", INK, 17, bold=True)
    for x, caption in [(141, "x1 coefficient"), (397, "x2 coefficient"), (656, "Right-hand side")]:
        f.text(x, 258, caption)
    f.diagram("matrix-elimination")


def fill():
    f = Figure("How the first pivot changes fill-in",
               "Eliminating x1 connects every pair of remaining variables, filling six new "
               "cells. Eliminating x2 first leaves the four existing zeros in place.", 349)
    a = [[4, -1, -1, -1], [-1, 2, 0, 0], [-1, 0, 2, 0], [-1, 0, 0, 2]]
    f.text(143, 77, "Original matrix", INK, 17, bold=True)
    table(f, 56, 121, ("x1", "x2", "x3", "x4"), ("r1", "r2", "r3", "r4"),
          a, 46, 39)
    f.text(144, 315, "6 zero entries", MUTED, 16)
    for pivot, x in enumerate([303, 562]):
        # A single elimination step restricted to the remaining rows and columns.
        keep = [k for k in range(4) if k != pivot]
        values = [[a[i][j] - a[i][pivot] * a[pivot][j] / a[pivot][pivot]
                   for j in keep] for i in keep]
        new = {(i, j) for i in range(3) for j in range(3)
               if not a[keep[i]][keep[j]] and values[i][j]}
        assert len(new) == (6 if pivot == 0 else 0)
        f.text(x + 94, 77, f"Eliminate x{pivot + 1}", INK, 17, bold=True)
        table(f, x, 121, [f"x{k + 1}" for k in keep], [f"r{k + 1}" for k in keep],
              values, 70, 52, new=new)
        f.text(x + 98, 315, f"{len(new)} new entries", ORANGE if new else TEAL, 16, bold=True)
    f.diagram("matrix-fill")


def draw():
    assembly()
    equation()
    sparse()
    elimination()
    fill()
