"""Companion SVG plots and diagrams for all 17 Under-the-Hood SpiceSharp Junior Labs."""
import math

from koren_guide import (_Panel, _halo_text, SLATE, TINT_ORANGE, TINT_SLATE, TINT_TEAL, TINT_WARN)
from plotting import (Figure, GRID, INK, MUTED, ORANGE, TEAL)

INDIGO = "#4d5e91"


def _dot(f, cx, cy, r, color):
    f.content.append(
        f'<circle cx="{cx:.2f}" cy="{cy:.2f}" r="{r:.2f}" fill="{color}" stroke="white" stroke-width="1.2"/>'
    )


def _cell(f, x, y, w, h, fill, stroke, label, text_col, font_sz=10.0, bold=True):
    f.rect(f"{x:.1f}", f"{y:.1f}", f"{w:.1f}", f"{h:.1f}", fill, stroke, 4)
    if label:
        f.text(x + w / 2.0, y + h * 0.63, label, text_col, font_sz, "middle", bold=bold)


def _draw_lab01_mna_stamps():
    """Solver Lab 1: From Wires to Y * v = b (Resistor & Current-Source Stamps)."""
    f = Figure(
        "Solver Lab 1: How resistors & current sources stamp into Y · v = b",
        "Four-corner conductance stamp (+g, -g, -g, +g) of a resistor between nodes 1 and 2 on the left, and nodal voltage solution versus R2 resistance on the right.",
        384,
    )
    f.text(26, 56, "Every resistor R between node i and node j simply adds +g to diagonals (i,i),(j,j) and −g to (i,j),(j,i)!",
           MUTED, 12.4, "start")

    # Left panel: Visual 3x3 MNA Stamp Table for I1=6mA->Node 1, R1(1->2)=1k, R2(2->0)=2k, R3(1->0)=3k
    f.text(46, 84, "1. Color-Coded 4-Corner Stamp (Y · v = b)", INK, 13.5, "start", bold=True)
    f.text(46, 99, "I1=6 mA→n1 · R1(1↔2)=1 kΩ (1 mS) · R2(2↔0)=2 kΩ (0.5 mS)", MUTED, 10.6, "start")

    x0, y0, cw, ch = 78.0, 134.0, 108.0, 52.0
    headers = ["Col v₁", "Col v₂"]
    rows = ["Row 1 (KCL @ n1)", "Row 2 (KCL @ n2)"]
    for c, htxt in enumerate(headers):
        f.text(x0 + c * (cw + 8) + cw / 2, y0 - 10, htxt, INK, 10.8, "middle", bold=True)
    f.text(x0 + 2 * (cw + 8) + 34, y0 - 10, "RHS b", ORANGE, 10.8, "middle", bold=True)

    cells = [
        [("+g₁ + g₃", "1.33 mS", TINT_TEAL, TEAL), ("−g₁", "−1.00 mS", TINT_ORANGE, ORANGE)],
        [("−g₁", "−1.00 mS", TINT_ORANGE, ORANGE), ("+g₁ + g₂", "1.50 mS", TINT_TEAL, TEAL)],
    ]
    rhs = [("+6.0 mA", TINT_WARN, ORANGE), ("0.0 mA", TINT_SLATE, MUTED)]

    for r in range(2):
        ry = y0 + r * (ch + 10)
        f.text(x0 - 8, ry + 22, f"n{r + 1}", INK, 11.5, "end", bold=True)
        for c in range(2):
            sym, num, bg, fg = cells[r][c]
            cx = x0 + c * (cw + 8)
            f.rect(f"{cx:.1f}", f"{ry:.1f}", f"{cw:.1f}", f"{ch:.1f}", bg, fg, 6)
            f.text(cx + cw / 2, ry + 21, sym, fg, 11.2, "middle", bold=True)
            f.text(cx + cw / 2, ry + 39, num, INK, 10.0, "middle")
        bx = x0 + 2 * (cw + 8) + 4
        f.rect(f"{bx:.1f}", f"{ry:.1f}", "62.0", f"{ch:.1f}", rhs[r][1], GRID, 6)
        f.text(bx + 31, ry + 30, rhs[r][0], rhs[r][2], 10.5, "middle", bold=True)

    f.rect(46, 268, 344, 86, TINT_SLATE, GRID, 7)
    f.text(218, 288, "Solved in 1 Matrix Step:  v₁ = 9.00 V,  v₂ = 6.00 V", TEAL, 11.0, "middle", bold=True)
    f.text(218, 308, "• Ground '0' is omitted because V(0) = 0 V is already known!", INK, 9.8, "middle")
    f.text(218, 325, "• Cut all paths to Ground → rows sum to 0 → det(Y) = 0 (Floating!)", ORANGE, 9.7, "middle", bold=True)
    f.text(218, 342, "• SpiceSharp's ElementSet<double> stamps all 4 corners in 1 call.", MUTED, 9.4, "middle")

    # Right panel: Node voltages v1 and v2 as R2 sweeps 0.5 kOhm .. 10 kOhm
    p2 = _Panel(
        f, (454, 108, 774, 316), (0.5, 10.0), (0.0, 16.0),
        [1, 2, 4, 6, 8, 10], [0, 4, 8, 12, 16],
        "2. Live MNA Solution vs. Load Resistor R₂",
        "Sweeping R₂ from 0.5 kΩ to 10 kΩ updates Y[2,2] = g₁ + 1/R₂",
        "Load Resistor R₂ (kΩ)  ·  Solved Node Voltage (V)",
    )
    p2.draw_grid()
    g1, g3, i1 = 1e-3, 1.0 / 3000.0, 6e-3
    v1_pts, v2_pts = [], []
    for k in range(100):
        r2_k = 0.5 + 9.5 * k / 99.0
        g2 = 1.0 / (r2_k * 1e3)
        y11, y12, y22 = g1 + g3, -g1, g1 + g2
        det = y11 * y22 - y12 * y12
        v1 = (y22 * i1) / det
        v2 = (-y12 * i1) / det
        v1_pts.append((r2_k, v1))
        v2_pts.append((r2_k, v2))

    p2.curve(v1_pts, TEAL, 2.9)
    p2.curve(v2_pts, ORANGE, 2.6, "6 4")
    _dot(f, p2.fx(2.0), p2.fy(9.0), 4.6, TEAL)
    _dot(f, p2.fx(2.0), p2.fy(6.0), 4.6, ORANGE)
    _halo_text(f, p2.fx(4.8), p2.fy(13.6), "V(n1) (Top Node)", TEAL, 9.6, "start", True)
    _halo_text(f, p2.fx(4.8), p2.fy(10.0), "V(n2) (Divider Out)", ORANGE, 9.6, "start", True)

    f.save("solver-lab-01-mna-stamps", "")


def _draw_lab02_voltage_branch_mna():
    """Solver Lab 2: Why Voltage Sources & Inductors Add an Extra Branch Row."""
    f = Figure(
        "Solver Lab 2: The 'Modified' in MNA — why V-sources & inductors add a branch row",
        "Augmented MNA matrix with extra branch-current unknown i_V avoiding division by zero on R=0 on the left, and branch current plus zero-diagonal pivot structure on the right.",
        384,
    )
    f.text(26, 56, "An ideal voltage source has R = 0 Ω (g = 1/0 = ∞!) — so MNA adds branch current i_V as an extra matrix unknown!",
           MUTED, 12.3, "start")

    f.text(46, 84, "1. Augmented MNA Matrix (Nodes + Branch Row)", INK, 13.5, "start", bold=True)
    f.text(46, 99, "V1(n1→0) = 10 V · R1(n1→n2) = 1 kΩ · R2(n2→0) = 2 kΩ", MUTED, 10.6, "start")

    x0, y0, cw, ch = 72.0, 130.0, 74.0, 40.0
    cols = ["v₁", "v₂", "i_V1"]
    for c, ct in enumerate(cols):
        f.text(x0 + c * (cw + 5) + cw / 2, y0 - 8, ct, ORANGE if c == 2 else INK, 10.5, "middle", bold=True)
    f.text(x0 + 3 * (cw + 5) + 28, y0 - 8, "RHS", INDIGO, 10.5, "middle", bold=True)

    grid = [
        [("+g₁", TINT_TEAL, TEAL), ("−g₁", TINT_SLATE, INK), ("+1", TINT_WARN, ORANGE), ("0", TINT_SLATE, MUTED)],
        [("−g₁", TINT_SLATE, INK), ("g₁+g₂", TINT_TEAL, TEAL), ("0", TINT_SLATE, MUTED), ("0", TINT_SLATE, MUTED)],
        [("+1", TINT_WARN, ORANGE), ("0", TINT_SLATE, MUTED), ("0 !", "#fde8e8", ORANGE), ("10 V", TINT_TEAL, TEAL)],
    ]
    rnames = ["KCL n1", "KCL n2", "V1 Eqn"]
    for r in range(3):
        ry = y0 + r * (ch + 6)
        f.text(x0 - 6, ry + 25, rnames[r], ORANGE if r == 2 else INK, 10.0, "end", bold=True)
        for c in range(3):
            lbl, bg, fg = grid[r][c]
            _cell(f, x0 + c * (cw + 5), ry, cw, ch, bg, fg if c == 2 or r == 2 else GRID, lbl, fg, 10.5)
        rlbl, rbg, rfg = grid[r][3]
        _cell(f, x0 + 3 * (cw + 5) + 3, ry, 52, ch, rbg, GRID, rlbl, rfg, 10.2)

    f.rect(46, 276, 344, 78, TINT_WARN, "#e7bfa9", 7)
    f.text(218, 295, "Look at Bottom-Right Cell A[3,3] = 0 !", ORANGE, 10.8, "middle", bold=True)
    f.text(218, 313, "• Row 3 says:  +1·v₁ + 0·v₂ + 0·i_V1 = 10 V  (enforces v₁ = 10 V!)", INK, 9.5, "middle")
    f.text(218, 329, "• DC Inductor L also stamps +1/−1 with 0 Ω (v_L = 0 at DC)!", INK, 9.5, "middle")
    f.text(218, 345, "• Two V-sources in parallel create 2 identical '+1' rows → Singular!", ORANGE, 9.4, "middle", bold=True)

    # Right panel: DC inductor + voltage source transient / Rser loop rescue
    f.text(442, 84, "2. Bonus: You Get Source Current i_V1 for Free!", INK, 13.5, "start", bold=True)
    f.text(442, 99, "In SPICE, V(1)=10 V and I(V1)=−3.33 mA (negative = leaves + pin!)", MUTED, 10.5, "start")

    p2 = _Panel(
        f, (462, 132, 772, 316), (0.0, 12.0), (-12.0, 4.0),
        [0, 3, 6, 9, 12], [-12, -8, -4, 0, 4],
        "", "",
        "Supply Voltage V1 (V)  ·  Solved V(n2) (V) & I(V1) (mA)",
    )
    p2.draw_grid()
    vs = [0.2 * i for i in range(61)]
    p2.curve([(v, v * (2.0 / 3.0)) for v in vs], TEAL, 2.9)
    p2.curve([(v, -v / 3.0) for v in vs], ORANGE, 2.6, "6 4")
    p2.curve([(0.0, 0.0), (12.0, 0.0)], MUTED, 1.0)
    _halo_text(f, p2.fx(6.2), p2.fy(3.2), "V(n2) = ⅔·V1 (Volts)", TEAL, 9.5, "start", True)
    _halo_text(f, p2.fx(6.2), p2.fy(-3.8), "I(V1) = −V1 / 3 kΩ (mA)", ORANGE, 9.5, "start", True)

    f.save("solver-lab-02-voltage-branch-mna", "")


def _draw_lab03_controlled_sources():
    """Solver Lab 3: Controlled Sources (G, E, F, H) & Asymmetric Matrices."""
    f = Figure(
        "Solver Lab 3: Controlled sources (G, E, F, H) — how gain makes Y asymmetric",
        "Comparison of symmetric passive resistor matrix stamps versus asymmetric VCCS/VCVS stamps on the left, and closed-loop feedback gain versus open-loop gain A on the right.",
        384,
    )
    f.text(26, 56, "Passive resistors stamp symmetric mirrors (Y[i,j] = Y[j,i]); amplifiers stamp control columns without back-loading inputs!",
           MUTED, 12.2, "start")

    f.text(46, 84, "1. The 4 SPICE Controlled Sources at a Glance", INK, 13.5, "start", bold=True)
    f.text(46, 99, "Which ones expand the MNA matrix with an extra branch row?", MUTED, 10.8, "start")

    cards = [
        ("G  (VCCS)", "I = gm · V_ctrl", "No extra row! (+gm in [out, ctrl])", TEAL, TINT_TEAL),
        ("E  (VCVS)", "V_out = A · V_ctrl", "+1 branch row (+1 out, −A ctrl)", INDIGO, TINT_SLATE),
        ("F  (CCCS)", "I_out = β · I_sense", "Reads V-source branch (+β in KCL)", TEAL, TINT_TEAL),
        ("H  (CCVS)", "V_out = r_m · I_sense", "+1 branch row (−r_m on I_sense)", ORANGE, TINT_WARN),
    ]
    y = 118
    for title, eqn, note, fg, bg in cards:
        f.rect(46, y, 344, 52, bg, fg, 6)
        f.text(58, y + 21, title, fg, 11.2, "start", bold=True)
        f.text(162, y + 21, eqn, INK, 10.8, "start", bold=True)
        f.text(58, y + 40, note, MUTED, 9.6, "start")
        y += 60

    # Right panel: Closed-loop VCVS op-amp gain G_closed = A / (1 + beta * A)
    p2 = _Panel(
        f, (456, 108, 774, 316), (0.0, 5.0), (0.0, 11.5),
        [0, 1, 2, 3, 4, 5], [0, 2, 4, 6, 8, 10],
        "2. VCVS Op-Amp Feedback:  A / (1 + β·A)",
        "Log10(Open-Loop Gain A):  1 = 10×, 3 = 1,000×, 5 = 100,000×",
        "log10(Open-Loop VCVS Gain A)  ·  Closed-Loop Gain (×)",
    )
    p2.draw_grid()
    las = [5.0 * i / 120.0 for i in range(121)]
    for beta, target_lbl, col, dash in [
        (0.10, "β = 0.10 → locks onto 10.0×!", TEAL, ""),
        (0.20, "β = 0.20 → locks onto 5.0×!", INDIGO, "6 4"),
        (0.50, "β = 0.50 → locks onto 2.0×!", ORANGE, "3 3"),
    ]:
        p2.curve([(la, (10 ** la) / (1.0 + beta * (10 ** la))) for la in las], col, 2.7, dash)

    _halo_text(f, p2.fx(2.5), p2.fy(10.35), "β = 0.10 → 10.0×", TEAL, 9.4, "start", True)
    _halo_text(f, p2.fx(2.5), p2.fy(5.45), "β = 0.20 → 5.0×", INDIGO, 9.4, "start", True)
    _halo_text(f, p2.fx(2.5), p2.fy(2.45), "β = 0.50 → 2.0×", ORANGE, 9.4, "start", True)

    f.save("solver-lab-03-controlled-sources", "")


def _draw_lab04_sparse_lu_pivoting():
    """Solver Lab 4: Sparse Matrix Fill-In & Markowitz Pivoting."""
    f = Figure(
        "Solver Lab 4: Sparse LU factorization — why pivot order prevents 'fill-in'",
        "Eliminating a star hub node first creates dense O(N^2) fill-in on the left, while Markowitz minimum-degree ordering preserves O(N) sparsity on the right.",
        384,
    )
    f.text(26, 56, "Eliminating a hub node connected to 6 branches fills in all 6×5 = 30 cross-cells; Markowitz saves the hub for last!",
           MUTED, 12.2, "start")

    # Left visual: Bad order (Hub Node 1 eliminated first -> entire 6x6 subblock fills in red!)
    f.text(46, 84, "1. Bad Pivot Order (Hub Node First → Dense!)", INK, 13.2, "start", bold=True)
    f.text(46, 99, "7×7 Star Circuit: 19 nonzeros explode to 49 nonzeros!", ORANGE, 10.6, "start", bold=True)

    n = 7
    cs = 28.0
    lx0, ly0 = 78.0, 114.0
    for r in range(n):
        for c in range(n):
            orig = (r == c) or (r == 0) or (c == 0)
            fillin = not orig
            bg = TINT_TEAL if orig else TINT_WARN
            fg = TEAL if orig else ORANGE
            lbl = "×" if orig else "+F"
            _cell(f, lx0 + c * (cs + 3), ly0 + r * (cs + 3), cs, cs, bg, fg, lbl, fg, 9.0)

    f.text(185, 348, "× = Original Stamp (19)   ·   +F = Extra Fill-In (30!)", ORANGE, 10.0, "middle", bold=True)

    # Right visual: Markowitz order (Leaf nodes 1..6 first, Hub Node 7 last -> ZERO fill-in!)
    f.text(436, 84, "2. Markowitz Order (Leaves First → 0 Fill-In!)", INK, 13.2, "start", bold=True)
    f.text(436, 99, "Same 7×7 Circuit reordered: stays at 19 nonzeros (0 fill-in!)", TEAL, 10.6, "start", bold=True)

    rx0, ry0 = 468.0, 114.0
    for r in range(n):
        for c in range(n):
            orig = (r == c) or (r == n - 1) or (c == n - 1)
            bg = TINT_TEAL if orig else "#f8fbfd"
            fg = TEAL if orig else "#cbd8e0"
            lbl = "×" if orig else "·"
            _cell(f, rx0 + c * (cs + 3), ry0 + r * (cs + 3), cs, cs, bg, TEAL if orig else GRID, lbl, fg, 9.2)

    f.text(575, 348, "× = Original Stamp (19)   ·   · = Untouched Zero (30 skipped!)", TEAL, 10.0, "middle", bold=True)

    f.save("solver-lab-04-sparse-lu-pivoting", "")


def _draw_lab05_nonlinear_companion():
    """Solver Lab 5: Linear vs. Nonlinear Devices — G_eq + I_eq Companion Tangent."""
    f = Figure(
        "Solver Lab 5: Linearizing a curved device into G_eq (Matrix) + I_eq (RHS)",
        "Shockley diode curve I(V) linearized at guess V_k into tangent slope G_eq and y-intercept current source I_eq on the left, and the equivalent linear circuit stamp on the right.",
        384,
    )
    f.text(26, 56, "Matrices only solve straight lines — so at guess V_k, SPICE replaces I(V) with tangent G_eq·V + I_eq!",
           MUTED, 12.4, "start")

    is_d, vt = 1e-12, 0.02585 * 1.3
    def id_ma(v):
        return is_d * (math.exp(min(30.0, v / vt)) - 1.0) * 1e3

    vk = 0.68
    ik = id_ma(vk)
    geq = (is_d / vt) * math.exp(vk / vt) * 1e3  # mA / V = mS
    ieq = ik - geq * vk  # negative y-intercept in mA!

    p1 = _Panel(
        f, (58, 108, 396, 316), (0.0, 0.80), (-12.0, 16.0),
        [0.0, 0.2, 0.4, 0.6, 0.8], [-10, -5, 0, 5, 10, 15],
        "1. Tangent Line:  I(V) ≈ G_eq · V + I_eq",
        f"At V_k = {vk:.2f} V:  I_k = {ik:.2f} mA,  Slope G_eq = {geq:.1f} mS",
        "Diode Voltage V_d (V)  ·  Current (mA)",
    )
    p1.draw_grid()
    vs = [0.80 * i / 120.0 for i in range(121)]
    p1.curve([(v, id_ma(v)) for v in vs], TEAL, 3.0)
    p1.curve([(0.40, geq * 0.40 + ieq), (0.78, geq * 0.78 + ieq)], ORANGE, 2.4, "6 4")

    # Extend dashed line to V=0 conceptually or mark intercept formula
    _dot(f, p1.fx(vk), p1.fy(ik), 5.0, TEAL)
    _halo_text(f, p1.fx(0.66), p1.fy(ik + 2.2), f"(V_k={vk}V, I_k={ik:.1f}mA)", TEAL, 9.3, "end", True)
    _halo_text(f, p1.fx(0.42), p1.fy(-8.5), f"Tangent I_tan(V) = G_eq·V + ({ieq:.1f} mA)", ORANGE, 9.2, "start", True)

    # Right panel: Where G_eq and I_eq go in Y * v = b!
    f.text(438, 84, "2. Why Nonlinear Devices Stamp Both Y and RHS!", INK, 13.4, "start", bold=True)
    f.text(438, 99, "I_eq = I(V_k) − G_eq·V_k is NOT zero whenever I(V) is curved!", MUTED, 10.6, "start")

    f.rect(438, 118, 338, 102, TINT_TEAL, "#b5dce0", 8)
    f.text(607, 140, "In Matrix Y  (4-Corner Conductance Stamp):", TEAL, 11.0, "middle", bold=True)
    f.text(607, 164, "Y[pos, pos] += +G_eq        Y[pos, neg] += −G_eq", INK, 10.2, "middle", bold=True)
    f.text(607, 184, "Y[neg, pos] += −G_eq        Y[neg, neg] += +G_eq", INK, 10.2, "middle", bold=True)
    f.text(607, 206, "(For a linear resistor, I_eq = 0 — only Y is stamped!)", MUTED, 9.4, "middle")

    f.rect(438, 232, 338, 122, TINT_WARN, "#e7bfa9", 8)
    f.text(607, 254, "In Right-Hand Side b  (Offset Current Stamp):", ORANGE, 11.0, "middle", bold=True)
    f.text(607, 278, "RHS[pos]  +=  −I_eq   =   −(I(V_k) − G_eq · V_k)", INK, 10.2, "middle", bold=True)
    f.text(607, 298, "RHS[neg]  +=  +I_eq   =   +(I(V_k) − G_eq · V_k)", INK, 10.2, "middle", bold=True)
    f.text(607, 324, "Sign check: KCL moves known current +I_eq leaving 'pos'", MUTED, 9.4, "middle")
    f.text(607, 340, "to the right-hand side of Y·v = b, flipping its sign to −I_eq!", MUTED, 9.4, "middle")

    f.save("solver-lab-05-nonlinear-companion", "")


def _draw_lab06_pnjlim_convergence():
    """Solver Lab 6: Why Naive Newton Explodes on Diodes & How pnjlim Rescues It."""
    f = Figure(
        "Solver Lab 6: Why naive Newton explodes on diodes — and how pnjlim saves it",
        "Iteration count and voltage trajectory comparing undamped Newton shooting to +5 V (10^64 A overflow / 150+ crawl steps) versus SPICE pnjlim logarithmic damping converging in 5 steps.",
        384,
    )
    f.text(26, 56, "From Vd = 0 V, an undamped tangent shoots straight to +5.0 V (exp(5/0.026) ≈ 10⁸³ A!) — pnjlim tames it to 5 steps!",
           MUTED, 12.2, "start")

    # Simulate 5V -> 1kOhm -> Diode (Is=1e-14, Vt=0.02585) with and without pnjlim!
    is_d, vt, vsup, r = 1e-14, 0.02585, 5.0, 1000.0
    vcrit = vt * math.log(vt / (math.sqrt(2.0) * is_d))

    def run_diode(use_pnjlim, max_it=35):
        vd = 0.0
        traj = [(0, vd)]
        for it in range(1, max_it + 1):
            # Cap exponent at 80 in mock "clamped float" so naive doesn't crash Python, showing the 150-step crawl!
            arg = min(40.0, vd / vt)
            id_c = is_d * (math.exp(arg) - 1.0)
            gd = (is_d / vt) * math.exp(arg) + 1e-12
            f_err = id_c + (vd - vsup) / r
            vd_new = vd - f_err / (gd + 1.0 / r)
            if use_pnjlim and vd_new > vcrit and abs(vd_new - vd) > 2.0 * vt:
                if vd > 0:
                    arg_lim = 1.0 + (vd_new - vd) / vt
                    if arg_lim > 0:
                        vd_new = vd + vt * math.log(arg_lim)
                    else:
                        vd_new = vcrit
                else:
                    vd_new = vt * math.log(vd_new / vt)
            vd = vd_new
            traj.append((it, min(5.0, vd)))
        return traj

    naive_tr = run_diode(False, 30)
    pnj_tr = run_diode(True, 30)

    p1 = _Panel(
        f, (58, 108, 402, 316), (0.0, 25.0), (0.0, 1.85),
        [0, 5, 10, 15, 20, 25], [0.0, 0.5, 1.0, 1.5],
        "1. Diode Voltage Guess V_d vs. Iteration #",
        "5 V + 1 kΩ + Silicon Diode (true answer = 0.659 V)",
        "Newton Iteration #  ·  Diode Voltage Guess V_d (V)",
    )
    p1.draw_grid()
    p1.curve([(it, min(1.82, v)) for it, v in naive_tr[:26]], ORANGE, 2.5, "6 4")
    p1.curve([(it, v) for it, v in pnj_tr[:26]], TEAL, 3.0)
    _dot(f, p1.fx(5), p1.fy(pnj_tr[5][1]), 4.8, TEAL)

    _halo_text(f, p1.fx(2.0), p1.fy(1.68), "Undamped shoots to 5.0 V (10⁸³ A!)", ORANGE, 9.2, "start", True)
    _halo_text(f, p1.fx(6.2), p1.fy(0.50), "pnjlim: Converged in 5 steps (0.659 V)!", TEAL, 9.3, "start", True)

    # Right panel: SpiceSharp 2-part convergence rule (Voltage + Current hat)
    f.text(442, 84, "2. SpiceSharp's Dual Convergence Check", INK, 13.5, "start", bold=True)
    f.text(442, 99, "Both voltage step AND predicted current must agree!", MUTED, 10.8, "start")

    f.rect(442, 118, 334, 72, TINT_TEAL, "#b5dce0", 7)
    f.text(609, 139, "Check 1: Node Voltage Tolerance", TEAL, 10.8, "middle", bold=True)
    f.text(609, 159, "|v[k] − v[k−1]|  ≤  Reltol · max(|v[k]|, |v[k−1]|) + Vntol", INK, 9.6, "middle", bold=True)
    f.text(609, 177, "Defaults:  Reltol = 1e−3 (0.1%),   Vntol = 1 µV", MUTED, 9.3, "middle")

    f.rect(442, 202, 334, 74, TINT_SLATE, GRID, 7)
    f.text(609, 223, "Check 2: IConvergenceBehavior Current Hat Check", INDIGO, 10.8, "middle", bold=True)
    f.text(609, 243, "|I_tangent(v[k]) − I_true(v[k])|  ≤  Reltol · |I| + Abstol", INK, 9.6, "middle", bold=True)
    f.text(609, 261, "Catches steep exponential errors even when Δv looks tiny!", MUTED, 9.3, "middle")

    f.rect(442, 288, 334, 66, TINT_WARN, "#e7bfa9", 7)
    f.text(609, 308, "How pnjlim Works Above V_crit (~0.61 V):", ORANGE, 10.5, "middle", bold=True)
    f.text(609, 326, "V_limited  =  V_old  +  V_t · ln(1 + (V_raw − V_old) / V_t)", INK, 9.6, "middle", bold=True)
    f.text(609, 343, "Turns a reckless +4.3 V leap into a safe +0.14 V step!", MUTED, 9.3, "middle")

    f.save("solver-lab-06-pnjlim-convergence", "")


def _draw_lab07_homotopy_rescues():
    """Solver Lab 7: Gmin Stepping, Source Stepping & .NODESET Homotopy Rescues."""
    f = Figure(
        "Solver Lab 7: When .OP gets stuck — Gmin stepping, source stepping & .NODESET",
        "Bistable Schmitt/latch residual curve with 3 equilibria where Gmin stepping smooths the curve on the left, and Source Stepping ramping supply 0% to 100% on the right.",
        384,
    )
    f.text(26, 56, "When direct Newton bounces forever on steep latches, SpiceSharp reshapes the circuit gently and walks to the answer!",
           MUTED, 12.2, "start")

    # Left panel: S-shaped latch residual F(v) = (v - 2.5)/2.0 - 1.9*tanh(2.5*(v - 2.5)) + Gmin*(v - 2.5)
    p1 = _Panel(
        f, (58, 108, 392, 316), (0.0, 5.0), (-1.6, 1.6),
        [0, 1, 2, 3, 4, 5], [-1.5, -1.0, -0.5, 0.0, 0.5, 1.0, 1.5],
        "1. Gmin Stepping Smooths Multi-Root Traps",
        "Big Gmin gives 1 easy root → shrink Gmin to 10⁻¹² S!",
        "Latch Node Voltage V (V)  ·  KCL Residual F(V) (mA)",
    )
    p1.draw_grid()
    vs = [5.0 * i / 140.0 for i in range(141)]
    p1.curve([(v, (v - 2.5) * 0.45 - 1.35 * math.tanh(2.2 * (v - 2.5)) + 0.12) for v in vs], TEAL, 2.9)
    p1.curve([(v, (v - 2.5) * (0.45 + 1.8) - 1.35 * math.tanh(2.2 * (v - 2.5)) + 0.12) for v in vs], ORANGE, 2.4, "6 4")

    _halo_text(f, p1.fx(0.35), p1.fy(1.25), "Start: Big Gmin (1 easy root!)", ORANGE, 9.2, "start", True)
    _halo_text(f, p1.fx(2.55), p1.fy(-1.22), "Final Gmin=1pS (3 latch states)", TEAL, 9.2, "middle", True)

    # Right panel: Source Stepping homotopy path V_out(alpha) as V_dd scales 0% -> 100%
    p2 = _Panel(
        f, (454, 108, 774, 316), (0.0, 100.0), (0.0, 5.2),
        [0, 25, 50, 75, 100], [0, 1, 2, 3, 4, 5],
        "2. Source Stepping: Ramp Supplies 0% → 100%",
        "Each tiny % step warm-starts Newton from the last point!",
        "Supply Scale Factor α (%)  ·  Tracked Node Voltage (V)",
    )
    p2.draw_grid()
    alphas = [2.0 * i for i in range(51)]
    hi_branch = [(a, (a / 100.0) * 2.5 + (0.0 if a < 35 else 2.1 * math.sqrt((a - 35.0) / 65.0))) for a in alphas]
    lo_branch = [(a, (a / 100.0) * 2.5 - (0.0 if a < 35 else 2.1 * math.sqrt((a - 35.0) / 65.0))) for a in alphas]
    p2.curve(hi_branch, TEAL, 2.9)
    p2.curve(lo_branch, INDIGO, 2.4, "6 4")
    for a_dot in (0, 20, 40, 60, 80, 100):
        idx = a_dot // 2
        _dot(f, p2.fx(a_dot), p2.fy(hi_branch[idx][1]), 3.8, TEAL)

    _halo_text(f, p2.fx(48), p2.fy(4.65), ".NODESET V(q)=5 picks Upper State", TEAL, 9.2, "start", True)
    _halo_text(f, p2.fx(48), p2.fy(0.35), ".NODESET V(q)=0 picks Lower State", INDIGO, 9.2, "start", True)

    f.save("solver-lab-07-homotopy-rescues", "")


def _draw_lab08_ac_complex_matrix():
    """Solver Lab 8: How .AC Works — Freezing .OP into Complex (G + j*w*C) * V = I."""
    f = Figure(
        "Solver Lab 8: How .AC small-signal analysis works — (G + jωC) · V(ω) = I(ω)",
        "Two-step .OP freeze into linear complex admittances on the left, and complex phasor trajectory plus Bode magnitude/phase of an RC+transistor stage on the right.",
        384,
    )
    f.text(26, 56, ".AC solves .OP once, freezes every nonlinear curve into its tangent slope g, and solves 1 linear Complex matrix per frequency!",
           MUTED, 12.1, "start")

    # Left diagram: Phase 1 (.OP real double) -> Phase 2 (.AC Complex)
    f.text(46, 84, "1. Why .AC Never Runs Newton Per Frequency!", INK, 13.4, "start", bold=True)
    f.text(46, 99, "100% linear complex algebra — even if you write 'AC 1000'!", MUTED, 10.6, "start")

    f.rect(46, 114, 344, 104, TINT_WARN, "#e7bfa9", 7)
    f.text(218, 135, "Step 1: Solve DC .OP (ElementSet<double>)", ORANGE, 10.8, "middle", bold=True)
    f.text(218, 155, "• Capacitors = Open (0) · Inductors = Short (0 Ω)", INK, 9.7, "middle")
    f.text(218, 173, "• Newton finds DC bias V_Q and local slopes gm, gd", INK, 9.7, "middle")
    f.text(218, 191, "• IFrequencyBehavior.InitializeParameters() saves gm, gd!", TEAL, 9.7, "middle", bold=True)

    f.rect(46, 232, 344, 120, TINT_TEAL, "#b5dce0", 7)
    f.text(218, 253, "Step 2: Sweep ω = 2πf (ElementSet<Complex>)", TEAL, 10.8, "middle", bold=True)
    f.text(218, 274, "• Resistor R →  Complex(1/R, 0)", INK, 9.7, "middle")
    f.text(218, 292, "• Capacitor C → Complex(0, +ω·C)   [Laplace s = jω]", INK, 9.7, "middle", bold=True)
    f.text(218, 310, "• Inductor L  → Complex(0, −1/(ω·L))", INK, 9.7, "middle", bold=True)
    f.text(218, 330, "• 1 Complex LU solve per frequency → Magnitude & Phase!", INDIGO, 9.7, "middle", bold=True)

    # Right panel: Complex Nyquist semicircle + Bode Magnitude/Phase vs log10(f/fc)
    p2 = _Panel(
        f, (454, 108, 774, 316), (-1.5, 1.5), (-95.0, 10.0),
        [-1, 0, 1], [-90, -60, -30, 0],
        "2. Complex Phasor Output  H(jω) = 1 / (1 + j·f/f_c)",
        "At f = f_c (0 on axis):  |H| = 0.707 (−3.01 dB) & Phase = −45°!",
        "log10(f / f_c)  ·  Gain (dB, ×3 scaled) & Phase (deg)",
    )
    p2.draw_grid()
    xs = [-1.5 + 3.0 * i / 120.0 for i in range(121)]
    # Plot Phase in degrees (-90..0) and 3*Gain_dB so both share the axis cleanly
    p2.curve([(x, -math.degrees(math.atan(10 ** x))) for x in xs], ORANGE, 2.5, "6 4")
    p2.curve([(x, 3.0 * (-10.0 * math.log10(1.0 + (10 ** (2 * x))))) for x in xs], TEAL, 2.9)
    _dot(f, p2.fx(0.0), p2.fy(-45.0), 4.8, ORANGE)
    _dot(f, p2.fx(0.0), p2.fy(3.0 * -3.0103), 4.8, TEAL)

    _halo_text(f, p2.fx(-1.38), p2.fy(-18.0), "Gain (3× dB scale: −3 dB @ f_c)", TEAL, 9.2, "start", True)
    _halo_text(f, p2.fx(-1.38), p2.fy(-52.0), "Phase (°: −45° @ f_c → −90°)", ORANGE, 9.2, "start", True)

    f.save("solver-lab-08-ac-complex-matrix", "")


def _draw_lab09_adaptive_lte_timesteps():
    """Solver Lab 9: Adaptive .TRAN — Local Truncation Error (LTE), Rejections & Breakpoints."""
    f = Figure(
        "Solver Lab 9: Adaptive .TRAN — Local Truncation Error (LTE) & rejected steps",
        "Adaptive timestep sizing shrinking on sharp pulse edges and expanding on flat plateaus on the left, and an LTE rejection rollback and retry on the right.",
        384,
    )
    f.text(26, 56, "Adaptive Trapezoidal stretches dt 50× during quiet stretches and automatically rejects, rolls back, and shrinks dt on fast edges!",
           MUTED, 12.1, "start")

    # Left panel: RC response to a step edge at t=2 ms with adaptive sample markers
    p1 = _Panel(
        f, (58, 108, 394, 316), (0.0, 10.0), (-0.1, 1.15),
        [0, 2, 4, 6, 8, 10], [0.0, 0.5, 1.0],
        "1. Adaptive Steps Cluster Only Where Needed",
        "Dense nanosecond dots on the 2 ms edge → huge strides after!",
        "Time (ms)  ·  Capacitor Voltage V(out) (V)",
    )
    p1.shade_x(1.9, 3.2, TINT_WARN, "Fast Edge", 0.90, ORANGE, 9.2)
    p1.draw_grid()

    def v_rc(t_ms):
        return 0.0 if t_ms < 2.0 else 1.0 - math.exp(-(t_ms - 2.0) / 0.8)

    fine = [(10.0 * i / 250.0, v_rc(10.0 * i / 250.0)) for i in range(251)]
    p1.curve(fine, TEAL, 2.6)

    sample_times = [0.0, 0.6, 1.6, 2.0, 2.04, 2.10, 2.18, 2.30, 2.48, 2.75, 3.15, 3.75, 4.65, 5.95, 7.8, 10.0]
    for ts in sample_times:
        _dot(f, p1.fx(ts), p1.fy(v_rc(ts)), 3.6, INDIGO if ts >= 2.0 and ts <= 3.2 else TEAL)

    _halo_text(f, p1.fx(4.3), p1.fy(0.84), "dt doubles when curve flattens!", TEAL, 9.3, "start", True)

    # Right panel: Zoomed view of a Rejected Step (LTE too large -> Rollback -> Halve dt -> Accept!)
    p2 = _Panel(
        f, (454, 108, 774, 316), (1.8, 3.0), (-0.05, 1.05),
        [1.8, 2.1, 2.4, 2.7, 3.0], [0.0, 0.25, 0.5, 0.75, 1.0],
        "2. Inside an LTE Step Rejection & Rollback",
        "Cubic divided-difference predicts error > Reltol → Retry!",
        "Zoomed Time (ms)  ·  Accepted vs. Rejected Trial",
    )
    p2.draw_grid()
    zoom_fine = [(1.8 + 1.2 * i / 120.0, v_rc(1.8 + 1.2 * i / 120.0)) for i in range(121)]
    p2.curve(zoom_fine, TEAL, 2.7)

    # Overly bold step from t=2.0 to t=2.75 overshoots LTE!
    p2.curve([(2.0, 0.0), (2.75, 0.82)], ORANGE, 2.4, "5 4")
    _dot(f, p2.fx(2.75), p2.fy(0.82), 5.0, ORANGE)
    _dot(f, p2.fx(2.22), p2.fy(v_rc(2.22)), 4.8, TEAL)

    _halo_text(f, p2.fx(2.73), p2.fy(0.90), "✗ Rejected (LTE > tol!)", ORANGE, 9.3, "end", True)
    _halo_text(f, p2.fx(2.26), p2.fy(0.18), "✓ Shrunk dt retry accepted!", TEAL, 9.3, "start", True)

    f.save("solver-lab-09-adaptive-lte-timesteps", "")


def _draw_lab10_charge_flux_conservation():
    """Solver Lab 10: Nonlinear Charge Q(V) & Flux Phi(I) Conservation."""
    f = Figure(
        "Solver Lab 10: Nonlinear Q(V) & Flux(I) — why i = C(V)·dV/dt creates fake charge!",
        "Comparison of charge-conserving dQ/dt integration versus non-conserving C(V)*dV/dt ratcheting DC voltage upward every AC cycle on the left, and NonlinearCapacitor Q(x) curve on the right.",
        384,
    )
    f.text(26, 56, "Multiplying C(V_old)·(V_new − V_old)/dt leaks charge on every AC cycle — SpiceSharp integrates total Charge Q(V) via IDerivative!",
           MUTED, 12.0, "start")

    # Simulate AC current source I(t) = I0*cos(w*t) driving a varactor C(v) = C0 / sqrt(1 + max(-0.8, v))
    # True physics: Q(t) = integral I dt = (I0/w)*sin(w*t) -> strictly periodic, returns to V=0 every cycle!
    # Naive non-conserving update: v[n] = v[n-1] + (I[n]*dt) / C(v[n-1]) -> drifts every cycle!
    n_per_cyc = 36
    n_cycs = 5
    dt = 1.0 / n_per_cyc
    v_naive = 0.0
    naive_pts = [(0.0, 0.0)]
    exact_pts = [(0.0, 0.0)]

    def cap_of_v(v):
        return 1.0 / (1.0 + 0.45 * max(-1.5, min(3.0, v)) ** 2)  # symmetric or asymmetric varactor: use 1 / (1 + 0.5*exp(0.8*v))

    def c_asym(v):
        return 0.5 + 1.5 / (1.0 + math.exp(-1.6 * v))

    # Integrate Q(v) numerically for exact Q-conserving inverse
    q_table = []
    q_acc = 0.0
    for k in range(-200, 401):
        vv = k * 0.01
        if k > -200:
            q_acc += 0.5 * (c_asym((k - 1) * 0.01) + c_asym(vv)) * 0.01
        q_table.append((vv, q_acc))
    q0 = [q for vv, q in q_table if abs(vv) < 1e-9][0]
    q_table = [(vv, q - q0) for vv, q in q_table]

    def v_from_q(q_target):
        for i in range(1, len(q_table)):
            if q_table[i][1] >= q_target:
                v0, qa = q_table[i - 1]
                v1, qb = q_table[i]
                return v0 + (v1 - v0) * (q_target - qa) / max(1e-12, qb - qa)
        return q_table[-1][0]

    q_true = 0.0
    for step in range(1, n_per_cyc * n_cycs + 1):
        t = step * dt
        i_in = 3.6 * math.cos(2.0 * math.pi * (t - 0.5 * dt))
        dq = i_in * dt
        q_true += dq
        # Naive Forward/Lagging C(v[n-1]) integration drifts!
        v_naive += dq / c_asym(v_naive)
        naive_pts.append((t, v_naive))
        exact_pts.append((t, v_from_q(q_true)))

    p1 = _Panel(
        f, (58, 108, 406, 316), (0.0, 5.0), (-1.2, 2.2),
        [0, 1, 2, 3, 4, 5], [-1.0, 0.0, 1.0, 2.0],
        "1. Varactor Driven by Pure Zero-DC Sine Current",
        "Naive C(V)·ΔV/Δt invents fake DC voltage out of thin air!",
        "AC Cycles  ·  Capacitor Voltage V(t) (V)",
    )
    p1.draw_grid()
    p1.curve(naive_pts, ORANGE, 2.5, "5 3")
    p1.curve(exact_pts, TEAL, 2.8)

    _halo_text(f, p1.fx(2.1), p1.fy(1.88), "✗ Naive C(V)·ΔV/Δt (Fake DC drift!)", ORANGE, 9.2, "start", True)
    _halo_text(f, p1.fx(1.8), p1.fy(-0.98), "✓ SpiceSharp dQ(V)/dt (0.000 V drift!)", TEAL, 9.2, "start", True)

    # Right panel: How NonlinearCapacitor stamps Q(x) + C_inc = dQ/dV
    f.text(442, 84, "2. Inside CustomComponents.NonlinearCapacitor", INK, 13.3, "start", bold=True)
    f.text(442, 99, "LTspice syntax:  C1 out 0 Q={10n*tanh(x)}  (Flux= for L!)", MUTED, 10.5, "start")

    steps_box = [
        ("1. Evaluate Total Charge Q(V_k)", "chargeState.Value = EvaluateCharge(V_k)", TEAL, TINT_TEAL),
        ("2. Integrate Time Derivative i = dQ/dt", "chargeState.Derive()  // Trapezoidal / Gear", INDIGO, TINT_SLATE),
        ("3. Linearize Tangent C_inc = dQ/dV", "info = chargeState.GetContributions(C_inc, V_k)", ORANGE, TINT_WARN),
        ("4. Stamp Companion J & I_eq", "_timeElements.Add(+J, −J, −J, +J, −Rhs, +Rhs)", TEAL, TINT_TEAL),
    ]
    y = 116
    for head, code, fg, bg in steps_box:
        f.rect(442, y, 334, 52, bg, fg, 6)
        f.text(454, y + 20, head, fg, 10.4, "start", bold=True)
        f.text(454, y + 39, code, INK, 9.4, "start")
        y += 60

    f.save("solver-lab-10-charge-flux-conservation", "")


def _draw_lab11_entity_behavior_lifecycle():
    """Solver Lab 11: SpiceSharp Entity -> ParameterSet -> BindingContext -> Behaviors Lifecycle."""
    f = Figure(
        "Solver Lab 11: Anatomy of a SpiceSharp component & simulation lifecycle",
        "Separation of Entity, ParameterSet, and simulation Behaviors on the left, and the exact execution loop from CreateBehaviors through Load, Solve, IsConvergent, and Accept on the right.",
        384,
    )
    f.text(26, 56, "An Entity is just a blueprint — when sim.Run(circuit) starts, it spawns specialized Behaviors for OP, AC, or TRAN!",
           MUTED, 12.2, "start")

    # Left column: Entity -> Behaviors architecture diagram
    f.text(46, 84, "1. Blueprint (Entity) vs. Active Workers (Behaviors)", INK, 13.3, "start", bold=True)
    f.rect(86, 102, 250, 50, TINT_SLATE, INDIGO, 8)
    f.text(211, 123, "Entity  (e.g. KorenTriode / IdealDiode)", INDIGO, 10.8, "middle", bold=True)
    f.text(211, 141, "Holds Pin Names + ParameterSet (MU, RON...)", MUTED, 9.4, "middle")

    f.text(211, 171, "CreateBehaviors(ISimulation)  ⇓", TEAL, 10.5, "middle", bold=True)

    behs = [
        ("ITemperatureBehavior", "Precomputes thermal constants once", TINT_SLATE, INDIGO),
        ("IBiasingBehavior",     "Stamps DC/Newton ElementSet<double>", TINT_TEAL, TEAL),
        ("IConvergenceBehavior", "Checks |I_hat − I| ≤ tol after Solve", TINT_WARN, ORANGE),
        ("ITimeBehavior",        "Integrates IDerivative Q/Flux in .TRAN", TINT_TEAL, TEAL),
        ("IFrequencyBehavior",   "Stamps ElementSet<Complex> in .AC", TINT_SLATE, INDIGO),
    ]
    y = 182
    for bname, bdesc, bg, fg in behs:
        f.rect(46, y, 338, 32, bg, fg, 5)
        f.text(56, y + 20, bname, fg, 9.8, "start", bold=True)
        f.text(204, y + 20, bdesc, INK, 9.1, "start")
        y += 36

    # Right column: Exact sim.Run() state machine pipeline
    f.text(432, 84, "2. Exact Execution Order Inside sim.Run(circuit)", INK, 13.3, "start", bold=True)
    stages = [
        ("1. Setup & Bind",       "Allocate node indices + MatrixLocations", INDIGO, TINT_SLATE),
        ("2. Temperature()",      "Run ITemperatureBehavior once before sweep", INDIGO, TINT_SLATE),
        ("3. InitializeStates()", "Seed capacitor Q(0) / inductor Flux(0) from .OP", TEAL, TINT_TEAL),
        ("4. Newton Loop: Load()","Clear matrix → every IBiasingBehavior stamps Y & b", ORANGE, TINT_WARN),
        ("5. LU Factor & Solve()", "SparseLinearSystem solves Y · v_next = b", ORANGE, TINT_WARN),
        ("6. IsConvergent()?",    "No → loop to #4  |  Yes → Accept() & Export!", TEAL, TINT_TEAL),
    ]
    y = 104
    for stitle, sdesc, fg, bg in stages:
        f.rect(432, y, 344, 38, bg, fg, 6)
        f.text(444, y + 16, stitle, fg, 10.2, "start", bold=True)
        f.text(444, y + 31, sdesc, INK, 9.2, "start")
        y += 43

    f.save("solver-lab-11-entity-behavior-lifecycle", "")


def _draw_lab12_behavioral_autodiff():
    """Solver Lab 12: How SpiceSharpBehavioral Differentiates AST Expressions Automatically."""
    f = Figure(
        "Solver Lab 12: Automatic symbolic differentiation in SpiceSharpBehavioral",
        "Expression parse tree for I = V(a)^2 * sin(V(b)) splitting into exact partial derivative trees dI/dV(a) and dI/dV(b) on the left, and speedup of fused evaluation on the right.",
        384,
    )
    f.text(26, 56, "When you write B1 out 0 I={V(a)^2 * sin(V(b))}, SpiceSharpBehavioral applies chain & product rules on the AST at setup!",
           MUTED, 12.0, "start")

    # Left panel: Visual AST + Symbolic Partial Derivative Trees
    f.text(46, 84, "1. AST Symbolic Derivative Builder", INK, 13.4, "start", bold=True)
    f.text(46, 99, "Input Expression:   f(a, b)  =  V(a)²  ×  sin(V(b))", MUTED, 10.6, "start")

    # Root AST box
    _cell(f, 165, 114, 96, 30, TINT_SLATE, INDIGO, "Multiply (×)", INDIGO, 10.0)
    f.line(195, 144, 125, 166, INDIGO, 1.8)
    f.line(230, 144, 300, 166, INDIGO, 1.8)
    _cell(f, 72, 166, 106, 28, TINT_SLATE, INDIGO, "Pow(V(a), 2)", INK, 9.6)
    _cell(f, 246, 166, 108, 28, TINT_SLATE, INDIGO, "sin(V(b))", INK, 9.6)

    f.text(214, 216, "Symbolic Differentiation  ∂f / ∂V_i   ⇓", TEAL, 10.6, "middle", bold=True)

    f.rect(46, 228, 338, 56, TINT_TEAL, TEAL, 6)
    f.text(58, 248, "Jacobian Column V(a):   ∂I / ∂V(a)", TEAL, 10.3, "start", bold=True)
    f.text(58, 269, "=  2 · V(a) · sin(V(b))      [Compiled to IL Func<double>!]", INK, 9.7, "start", bold=True)

    f.rect(46, 294, 338, 56, TINT_WARN, ORANGE, 6)
    f.text(58, 314, "Jacobian Column V(b):   ∂I / ∂V(b)", ORANGE, 10.3, "start", bold=True)
    f.text(58, 335, "=  V(a)² · cos(V(b))         [Exact — zero finite-diff noise!]", INK, 9.7, "start", bold=True)

    # Right panel: Why Finite Differences fail vs Symbolic AD vs Fused C# CSE
    f.text(436, 84, "2. Finite-Diff vs. Tree Auto-Diff vs. Fused C#", INK, 13.4, "start", bold=True)
    f.text(436, 99, "Why exact derivatives & shared subexpressions matter", MUTED, 10.6, "start")

    rows = [
        ("Finite Difference  (f(v+h)−f(v))/h", "Precision loss if h too big/small; N+1 evals", ORANGE, TINT_WARN),
        ("SpiceSharpBehavioral Separate Delegates", "Exact machine precision! Re-runs shared exp()", INDIGO, TINT_SLATE),
        ("Fused Value + Gradient (KorenTubeMath)", "Exact precision + evaluates exp/log/pow ONCE!", TEAL, TINT_TEAL),
    ]
    y = 118
    for rtitle, rsub, fg, bg in rows:
        f.rect(436, y, 340, 62, bg, fg, 7)
        f.text(448, y + 23, rtitle, fg, 10.3, "start", bold=True)
        f.text(448, y + 45, rsub, INK, 9.5, "start")
        y += 74

    f.text(606, 352, "Tip: Keep reciprocals separate (x)**(-0.5) in B-sources!", MUTED, 9.6, "middle", bold=True)

    f.save("solver-lab-12-behavioral-autodiff", "")


def _draw_lab13_parser_compiler_pipeline():
    """Solver Lab 13: Inside SpiceCompiler — Lexer -> Preprocessor -> Subcircuit Expansion -> Linter."""
    f = Figure(
        "Solver Lab 13: Inside SpiceCompiler — from .cir text to flattened Circuit & Linter",
        "Five-stage SpiceSharpParser compilation pipeline on the left, and hierarchical ScopedExpression parameter resolution plus NetlistLinter ground-reachability BFS on the right.",
        384,
    )
    f.text(26, 56, "SpiceCompiler turns raw SPICE text into validated SpiceSharp entities, dynamic .STEP resolvers, and BFS lint diagnostics!",
           MUTED, 12.0, "start")

    # Left column: 5-stage pipeline
    f.text(46, 84, "1. The 5 Stages of SpiceCompiler.CompileText()", INK, 13.3, "start", bold=True)
    pipe = [
        ("Stage 1: Lexer & Parser", "Text → Tokens → SpiceNetlist AST Statements", INDIGO, TINT_SLATE),
        ("Stage 2: Preprocessors", ".INCLUDE / .LIB splicing + .IF / .ELSE pruning", INDIGO, TINT_SLATE),
        ("Stage 3: SpiceStatementsOrderer", "Orders .PARAM/.OPTIONS → .SUBCKT/.MODEL → R/C/X → .TRAN", TEAL, TINT_TEAL),
        ("Stage 4: Readers & X-Expansion", "Flattens X1.R1 nodes & binds CustomComponents", TEAL, TINT_TEAL),
        ("Stage 5: NetlistLinter BFS", "Checks floating nodes, missing models & .TRAN tmax!", ORANGE, TINT_WARN),
    ]
    y = 100
    for ptitle, psub, fg, bg in pipe:
        f.rect(46, y, 344, 45, bg, fg, 6)
        f.text(58, y + 18, ptitle, fg, 10.2, "start", bold=True)
        f.text(58, y + 35, psub, INK, 9.2, "start")
        y += 51

    # Right column: ScopedExpression + NetlistLinter BFS graph illustration
    f.text(432, 84, "2. Two Clever Tricks Inside SpiceSharpParser", INK, 13.3, "start", bold=True)

    f.rect(432, 100, 344, 118, TINT_TEAL, "#b5dce0", 7)
    f.text(604, 121, "Trick A: ScopedExpression (.STEP Without Recursion!)", TEAL, 10.4, "middle", bold=True)
    f.text(446, 143, ".PARAM R=1k", INK, 9.8, "start", bold=True)
    f.text(446, 161, "X1 a b DIVIDER R={R*2}   →  Evaluates in Caller Scope!", INK, 9.5, "start")
    f.text(446, 181, "• Avoids infinite R={R*2} self-shadowing stack overflow", MUTED, 9.3, "start")
    f.text(446, 199, "• Propagates .STEP PARAM R=1k, 2k into nested X1.X2!", MUTED, 9.3, "start")

    f.rect(432, 230, 344, 124, TINT_WARN, "#e7bfa9", 7)
    f.text(604, 251, "Trick B: NetlistLinter DC-Path-to-Ground BFS", ORANGE, 10.4, "middle", bold=True)
    f.text(446, 273, "• Starts Breadth-First Search at Ground Node '0'", INK, 9.5, "start")
    f.text(446, 292, "• Walks across R, L, V, D, Q, M, KorenTriode (DC paths)", INK, 9.5, "start")
    f.text(446, 311, "• Blocks on Capacitors C & Ideal Current Sources I!", ORANGE, 9.5, "start", bold=True)
    f.text(446, 331, "• Any unvisited node → Clear error BEFORE matrix crash!", TEAL, 9.5, "start", bold=True)

    f.save("solver-lab-13-parser-compiler-pipeline", "")


def _draw_lab14_bdf2_l_stability():
    """Solver Lab 14: FixedTrapezoidal vs. Gear/BDF2 vs. FixedEuler (A-Stability vs L-Stability)."""
    f = Figure(
        "Solver Lab 14: FixedTrap vs. Gear/BDF2 vs. FixedEuler — A-Stability & L-Stability",
        "Stiff switch step response showing FixedTrapezoidal Nyquist zigzag ringing versus L-stable Gear/BDF2 and FixedEuler on the left, and amplification factor |R(z)| as stiffness grows on the right.",
        384,
    )
    f.text(26, 56, "When Δt ≫ τ (stiff switches/chokes), FixedTrap bounces +−+− (R → −1); Gear/BDF2 damps stiff ringing to 0 AND keeps treble crisp!",
           MUTED, 11.9, "start")

    # Left panel: Stiff RC decay dy/dt = -y/tau with step stiffness s = dt/tau = 12 (e.g. switch flips to 0.05 Ohm!)
    # Starting from y0 = 1.0 at n = 0
    s_stiff = 12.0
    n_steps = 12
    exact_pts = [(k * 0.1, math.exp(-s_stiff * k * 0.1)) for k in range(n_steps * 10 + 1)]

    # FixedTrap: y_n = ((1 - s/2) / (1 + s/2)) * y_{n-1}
    r_trap = (1.0 - 0.5 * s_stiff) / (1.0 + 0.5 * s_stiff)
    trap_pts = [(0.0, 1.0)]
    y = 1.0
    for n in range(1, n_steps + 1):
        y *= r_trap
        trap_pts.append((float(n), y))

    # FixedEuler: y_n = (1 / (1 + s)) * y_{n-1}
    r_euler = 1.0 / (1.0 + s_stiff)
    euler_pts = [(0.0, 1.0)]
    y = 1.0
    for n in range(1, n_steps + 1):
        y *= r_euler
        euler_pts.append((float(n), y))

    # Gear / BDF2: step 1 uses Euler startup, steps n >= 2 use (3 + 2s)*y_n = 4*y_{n-1} - y_{n-2}
    bdf2_pts = [(0.0, 1.0), (1.0, r_euler)]
    y_m2, y_m1 = 1.0, r_euler
    for n in range(2, n_steps + 1):
        y_n = (4.0 * y_m1 - y_m2) / (3.0 + 2.0 * s_stiff)
        bdf2_pts.append((float(n), y_n))
        y_m2, y_m1 = y_m1, y_n

    p1 = _Panel(
        f, (58, 108, 392, 316), (0.0, 10.0), (-0.85, 1.15),
        [0, 2, 4, 6, 8, 10], [-0.8, -0.4, 0.0, 0.4, 0.8, 1.0],
        "1. Stiff Switch Flip (Δt / τ = 12): Trap Ringing!",
        "Exact solution drops to 0 in < 1 step — watch FixedTrap zigzag!",
        "Discrete Audio Step Index n  ·  State Voltage y(n) (V)",
    )
    f.rect(f"{p1.x0:.1f}", f"{p1.fy(0.0):.1f}", f"{p1.x1 - p1.x0:.1f}", f"{p1.fy(-0.85) - p1.fy(0.0):.1f}", TINT_WARN)
    p1.draw_grid()
    _halo_text(f, p1.fx(6.2), p1.fy(-0.68), "Unphysical Negative Ringing!", ORANGE, 8.8, "middle", True)
    p1.curve([(0.0, 0.0), (10.0, 0.0)], MUTED, 1.0)
    p1.curve(exact_pts, INK, 1.8, "3 3")
    p1.curve(trap_pts[:11], ORANGE, 2.4)
    p1.curve(euler_pts[:11], INDIGO, 2.2, "6 4")
    p1.curve(bdf2_pts[:11], TEAL, 3.0)
    for k in range(1, 9):
        _dot(f, p1.fx(trap_pts[k][0]), p1.fy(trap_pts[k][1]), 3.0, ORANGE)

    _halo_text(f, p1.fx(3.2), p1.fy(0.68), "FixedTrap (+−+− zigzag!)", ORANGE, 9.2, "start", True)
    _halo_text(f, p1.fx(2.3), p1.fy(0.16), "Gear / BDF2 & Euler → 0.00 V!", TEAL, 9.2, "start", True)

    # Right panel: Stiff Amplification Magnitude |R(z)| vs stiffness s = Δt / τ in [0, 25]
    p2 = _Panel(
        f, (452, 108, 774, 316), (0.0, 25.0), (0.0, 1.12),
        [0, 5, 10, 15, 20, 25], [0.0, 0.25, 0.50, 0.75, 1.0],
        "2. Stiff Damping |R(z)| as Δt / τ → ∞ (L-Stability)",
        "A-stable needs |R| ≤ 1 · L-stable demands |R(∞)| → 0!",
        "Stiffness Ratio s = Δt / τ  ·  Amplification Factor |R(−s)|",
    )
    p2.draw_grid()
    p2.curve([(0.0, 1.0), (25.0, 1.0)], MUTED, 1.1, "4 4")

    ss = [25.0 * i / 125.0 for i in range(126)]
    p2.curve([(s, abs((1.0 - 0.5 * s) / (1.0 + 0.5 * s))) for s in ss], ORANGE, 2.6)
    p2.curve([(s, 1.0 / (1.0 + s)) for s in ss], INDIGO, 2.3, "6 4")

    bdf_mag = []
    for s in ss:
        # Characteristic roots of (3 + 2s)*r^2 - 4r + 1 = 0
        disc = 1.0 - 2.0 * s
        if disc >= 0.0:
            rmax = (2.0 + math.sqrt(disc)) / (3.0 + 2.0 * s)
        else:
            rmax = math.sqrt(1.0 / (3.0 + 2.0 * s))
        bdf_mag.append((s, rmax))
    p2.curve(bdf_mag, TEAL, 3.0)

    _halo_text(f, p2.fx(14.0), p2.fy(0.92), "FixedTrap → |R| = 1.0 (NOT L-stable!)", ORANGE, 8.9, "middle", True)
    _halo_text(f, p2.fx(13.5), p2.fy(0.32), "Gear / BDF2 → 0 (L-stable + 2nd-order!)", TEAL, 8.9, "middle", True)
    _halo_text(f, p2.fx(14.5), p2.fy(0.11), "FixedEuler → 0 (1st-order dulls treble)", INDIGO, 8.7, "middle", True)

    f.save("solver-lab-14-bdf2-l-stability", "")


def _draw_lab15_live_adaptive_tran():
    """Solver Lab 15: Running Adaptive LTE .TRAN Live on a Locked 48 kHz Audio Clock."""
    f = Figure(
        "Solver Lab 15: Running adaptive LTE .TRAN live on a locked 48 kHz audio clock",
        "Dual timeline showing 1-sample lookahead ring buffer bridging uniform 48 kHz WASAPI ticks with variable adaptive LTE substeps and rollbacks on the left, and live CPU load across pure SpiceSharp engines on the right.",
        384,
    )
    f.text(26, 56, "1-sample lookahead (20.8 µs) + zero-breakpoint ring buffer + bounded substeps let unmodified SpiceSharp AdaptTrap/Gear stream live!",
           MUTED, 11.7, "start")

    # Left panel: Dual Timeline Diagram (0..104 us = 5 audio samples @ 48 kHz)
    f.text(44, 84, "1. Bridging Locked 48 kHz Clock & Adaptive Substeps", INK, 13.2, "start", bold=True)
    f.text(44, 99, "targetTime = (writeIdx − 1)·dt stays strictly inside ring [oldest, latest]!", MUTED, 10.2, "start")

    lx0, lx1 = 56.0, 392.0
    dt_us = 20.833
    t_max = 5.0 * dt_us

    def tx(t_us):
        return lx0 + (t_us / t_max) * (lx1 - lx0)

    # Track A: Uniform 48 kHz Audio Ring Buffer
    y_aud = 142.0
    f.text(44, y_aud - 22, "WASAPI 48 kHz Audio Clock (uniform Δt = 20.83 µs)", TEAL, 9.8, "start", bold=True)
    # Highlight 1-sample lookahead window between sample 3 and sample 4
    f.rect(f"{tx(3 * dt_us):.1f}", f"{y_aud - 14:.1f}", f"{tx(4 * dt_us) - tx(3 * dt_us):.1f}", "28", TINT_TEAL, TEAL, 5)
    f.line(lx0, y_aud, lx1, y_aud, TEAL, 2.2)
    for k in range(6):
        xk = tx(k * dt_us)
        f.line(xk, y_aud - 8, xk, y_aud + 8, TEAL, 2.0)
        _dot(f, xk, y_aud, 4.0, TEAL)
        lbl = f"n={k}" if k < 4 else ("tgt" if k == 4 else "new")
        f.text(xk, y_aud + 20, lbl, TEAL if k >= 3 else MUTED, 8.8, "middle", bold=(k >= 3))
    _halo_text(f, tx(3.5 * dt_us), y_aud - 19, "1-Sample Lookahead!", TEAL, 8.8, "middle", True)

    # Track B: Adaptive LTE SpiceSharp Solver Timeline (with CK switch flip at t = 45 us -> 2 red rollbacks!)
    y_sol = 236.0
    f.text(44, y_sol - 34, "Adaptive SpiceSharp LTE Solver (MaxStep = 20.83 µs, 0 Breakpoints)", INDIGO, 9.5, "start", bold=True)
    f.line(lx0, y_sol, lx1, y_sol, INDIGO, 2.0)

    # Accepted uneven steps (in us)
    acc_times = [0.0, 20.83, 41.67, 45.2, 49.0, 56.5, 68.0, 83.33, 98.5]
    for t_a in acc_times:
        xa = tx(t_a)
        _dot(f, xa, y_sol, 4.0, INDIGO)

    # Rejected LTE rollback attempts during CK switch flip around 45 us
    for t_rej, dy in [(58.0, -14.0), (50.5, -14.0)]:
        xr = tx(t_rej)
        f.line(tx(41.67), y_sol, xr, y_sol + dy, ORANGE, 1.5, "3 2")
        f.text(xr, y_sol + dy - 3, "✕", ORANGE, 10.5, "middle", bold=True)

    f.arrow(tx(45.2), y_sol + 24, tx(45.2), y_sol + 7, ORANGE, 1.6)
    _halo_text(f, tx(48.0), y_sol + 36, "Live CK Flip! 2 LTE rollbacks → tiny 3.5 µs substeps", ORANGE, 8.9, "middle", True)

    # Vertical dashed interpolation projection from bracketing solver points to targetTime (n=4 = 83.33 us)
    x_tgt = tx(4 * dt_us)
    f.line(x_tgt, y_aud + 10, x_tgt, y_sol - 6, TEAL, 1.6, "4 3")

    # Summary callout under timeline
    f.rect(44, 294, 350, 62, TINT_SLATE, GRID, 7)
    f.text(219, 313, "Why 1-Sample Lookahead Makes Live LTE Safe:", INK, 10.0, "middle", bold=True)
    f.text(219, 329, "• Every Probe(method.Time) & rollback stays inside [oldest, latest]", MUTED, 9.1, "middle")
    f.text(219, 344, "• MaxSubSteps = 24 caps violent switch spikes → 0/0 WASAPI xruns!", TEAL, 9.2, "middle", bold=True)

    # Right panel: Measured Live Pure SpiceSharp (NO DK-MNA) CPU Load @ 48 kHz
    f.text(432, 84, "2. Pure SpiceSharp Live CPU Load (No DK-MNA!)", INK, 13.2, "start", bold=True)
    f.text(432, 99, "Measured 48 kHz WASAPI streaming in TubeAudioStudio (Release)", MUTED, 10.4, "start")

    bars = [
        ("Adapt-Trap 1× (1-Tube)",   11.1, TEAL,   "9.0× RT (1.01/smp)"),
        ("Adapt-Gear 1× (1-Tube)",   11.3, TEAL,   "8.8× RT (L-stable)"),
        ("SS-Trap 1× (3-Tube)",      28.4, INDIGO, "3.5× RT (Sparse LU)"),
        ("Adapt-Trap 1× (3-Tube)",   31.8, INDIGO, "3.1× RT (Auto LTE)"),
        ("Adapt-Gear ½× (5-Tube)",   35.4, ORANGE, "2.8× RT (Cubic 2×)"),
        ("B-Src ¼× (5-Tube)",        43.2, ORANGE, "2.3× RT (Catmull 4×)"),
    ]
    y = 128
    for lbl, cpu, col, note in bars:
        w = max(8.0, (cpu / 60.0) * 96.0)
        f.text(544, y + 11, lbl, INK, 9.1, "end", bold=True)
        f.rect(550, y, "96.0", "16", TINT_SLATE, GRID, 3)
        f.rect(550, y, f"{w:.1f}", "16", col, radius=3)
        f.text(652, y + 11, f"{cpu:.1f}%", col, 9.1, "start", bold=True)
        f.text(685, y + 11, note, MUTED, 8.4, "start")
        y += 30

    f.rect(432, 314, 344, 42, TINT_TEAL, "#b5dce0", 7)
    f.text(604, 331, "Rate Scaling: ¼× (Catmull-Rom) · ½× (Cubic) · 1× · 2× · 4×", TEAL, 9.7, "middle", bold=True)
    f.text(604, 347, "Hot-swap all 9 SPICE engines live in TubeAudioStudio with 0 clicks!", INK, 9.2, "middle")

    f.save("solver-lab-15-live-adaptive-tran", "")


def _draw_lab16_noise_adjoint_matrix():
    """Solver Lab 16: .NOISE Analysis & the Adjoint (Transposed-Matrix) Trick."""
    f = Figure(
        "Solver Lab 16: .NOISE & the adjoint transpose trick (Yᵀ · z = e_out)",
        "Forward admittance matrix Y flipping into upper-triangular transpose Y^T for one-shot adjoint noise calculation on the left, and preamp output versus input-referred noise density across 20 Hz to 20 kHz on the right.",
        384,
    )
    f.text(26, 56, "Instead of solving K times for K noisy parts, SpiceSharp solves Yᵀ · z = e_out ONCE per frequency reusing LU factors!",
           MUTED, 11.7, "start")

    # Left panel: Y (forward signal) vs Y^T (backward adjoint noise sensitivity) + noise share bars
    f.text(42, 84, "1. Why Yᵀ Finds Every Part's Hiss in 1 Solve", INK, 13.0, "start", bold=True)
    f.text(42, 99, "Forward Y pushes g→out · Adjoint Yᵀ pulls sensitivity out→g!", MUTED, 10.2, "start")

    # Small side-by-side 2x2 boxes: Y on left, arrow, Y^T on right
    f.text(112, 118, "Forward Y (AC)", INDIGO, 9.8, "middle", bold=True)
    _cell(f, 44, 124, 66, 26, TINT_SLATE, GRID, "Y_in", INK, 9.2)
    _cell(f, 113, 124, 66, 26, "#f8fbfd", GRID, "0", MUTED, 9.2, bold=False)
    _cell(f, 44, 153, 66, 26, TINT_WARN, ORANGE, "+gm", ORANGE, 9.5)
    _cell(f, 113, 153, 66, 26, TINT_SLATE, GRID, "Y_out", INK, 9.2)

    f.arrow(186, 151, 214, 151, TEAL, 2.0)
    f.text(200, 143, "T", TEAL, 10.2, "middle", bold=True)

    f.text(290, 118, "Adjoint Yᵀ · z = [0, 1]ᵀ", TEAL, 9.8, "middle", bold=True)
    _cell(f, 222, 124, 66, 26, TINT_TEAL, TEAL, "Y_in", TEAL, 9.2)
    _cell(f, 291, 124, 66, 26, TINT_WARN, ORANGE, "+gm !", ORANGE, 9.5)
    _cell(f, 222, 153, 66, 26, "#f8fbfd", GRID, "0", MUTED, 9.2, bold=False)
    _cell(f, 291, 153, 66, 26, TINT_TEAL, TEAL, "Y_out", TEAL, 9.2)

    # Adjoint formula box
    f.rect(42, 189, 344, 52, TINT_TEAL, "#b5dce0", 6)
    f.text(214, 206, "1 Transposed Back-Solve (0 extra LU!):  z_out = Z_out,  z_g = A_v · Z_in", TEAL, 9.4, "middle", bold=True)
    f.text(214, 223, "Noise at Output = 4kT·G_k · |z_p − z_n|²   →   Input noise scales by |A_v|²!", INK, 9.2, "middle")
    f.text(214, 236, "K = 100 resistors?  Naive = 100 solves  vs.  Adjoint = 1 solve!", MUTED, 8.7, "middle")

    # Component noise contribution bars (10 kOhm Rin, 100 kOhm Rg, 20 kOhm Rp, gm = 2 mS -> Av = -36.4x)
    f.text(42, 260, "Output Noise Power Share (Rin=10 kΩ, Rg=100 kΩ, Rp=20 kΩ, gm=2 mS):", INK, 9.2, "start", bold=True)
    shares = [
        ("R_in (Input 10 kΩ)",   90.8, ORANGE, "×|Av|² = 1,322×!"),
        ("R_g  (Grid 100 kΩ)",    9.1, INDIGO, "Shunted by R_in"),
        ("R_p  (Plate 20 kΩ)",    0.1, TEAL,   "Not amplified!"),
    ]
    yb = 270
    for lbl, pct, col, note in shares:
        w = max(5.0, (pct / 100.0) * 116.0)
        f.text(146, yb + 12, lbl, INK, 8.9, "end", bold=True)
        f.rect(152, yb + 1, "116.0", "15", TINT_SLATE, GRID, 3)
        f.rect(152, yb + 1, f"{w:.1f}", "15", col, radius=3)
        f.text(274, yb + 12, f"{pct:.1f}%", col, 8.9, "start", bold=True)
        f.text(312, yb + 12, note, MUTED, 8.3, "start")
        yb += 24

    # Right panel: Log-frequency Noise Density (20 Hz .. 20 kHz, log10(f) in [1.3, 4.3])
    # Circuit: Rin=10k (or 47k), Rg=100k, gm=2mS, Rp=20k, Cfilt=1.5nF (fc=5.3 kHz)
    k4t = 4.0 * 1.380649e-23 * 300.15
    rg = 100e3
    rp = 20e3
    gm = 2e-3
    cfilt = 1.5e-9

    def eval_noise_nv(freq, rin):
        w = 2.0 * math.pi * freq
        g_in = 1.0 / rin
        g_g = 1.0 / rg
        g_p = 1.0 / rp
        # |Z_in| = 1 / (g_in + g_g), |Z_out|^2 = 1 / (g_p^2 + (w*cfilt)^2)
        z_out_sq = 1.0 / (g_p * g_p + (w * cfilt) ** 2)
        z_in = 1.0 / (g_in + g_g)
        z_g_sq = (gm * z_in) ** 2 * z_out_sq
        # Output PSD V^2/Hz
        s_out = k4t * (g_in * z_g_sq + g_g * z_g_sq + g_p * z_out_sq)
        # |H(jw)|^2 = (g_in * z_in * gm)^2 * z_out_sq
        h_sq = (g_in * z_in * gm) ** 2 * z_out_sq
        s_in = s_out / h_sq
        return math.sqrt(s_out) * 1e9, math.sqrt(s_in) * 1e9

    p2 = _Panel(
        f, (454, 108, 774, 316), (math.log10(20.0), math.log10(20000.0)), (0.0, 1050.0),
        [math.log10(20.0), math.log10(100.0), math.log10(1000.0), math.log10(5300.0), math.log10(20000.0)],
        [0, 250, 500, 750, 1000],
        "2. Audio Preamp Noise Density (20 Hz – 20 kHz)",
        "C_filt (5.3 kHz) cuts output hiss while input-referred noise stays flat!",
        "Frequency (log₁₀ Hz: 1.3=20 Hz, 3=1 kHz, 4.3=20 kHz)  ·  nV / √Hz",
    )
    p2.draw_grid()

    out_10k, in_10k, out_47k = [], [], []
    for i in range(121):
        lf = math.log10(20.0) + (math.log10(20000.0) - math.log10(20.0)) * i / 120.0
        freq = 10.0 ** lf
        o10, i10 = eval_noise_nv(freq, 10e3)
        o47, _ = eval_noise_nv(freq, 47e3)
        out_10k.append((lf, o10))
        in_10k.append((lf, i10))
        out_47k.append((lf, o47))

    p2.curve(out_47k, ORANGE, 2.6, "6 4")
    p2.curve(out_10k, TEAL, 3.0)
    p2.curve(in_10k, INDIGO, 2.3, "3 3")

    _dot(f, p2.fx(math.log10(5305.0)), p2.fy(eval_noise_nv(5305.0, 10e3)[0]), 4.2, TEAL)
    _halo_text(f, p2.fx(1.36), p2.fy(980.0), "R_in=47 kΩ (921 nV/√Hz · −8.0 dB SNR!)", ORANGE, 8.5, "start", True)
    _halo_text(f, p2.fx(1.36), p2.fy(555.0), "R_in=10 kΩ Output (491 nV/√Hz)", TEAL, 8.7, "start", True)
    _halo_text(f, p2.fx(2.75), p2.fy(78.0), "Input-Referred V_in (13.5 nV/√Hz flat!)", INDIGO, 8.5, "middle", True)
    _halo_text(f, p2.fx(math.log10(5305.0)), p2.fy(410.0), "f_c = 5.3 kHz", TEAL, 8.5, "start", True)

    f.save("solver-lab-16-noise-adjoint-matrix", "")


def _draw_lab17_custom_audio_component():
    """Solver Lab 17: Build a Complete 5-Behavior Custom SpiceSharp Audio Component."""
    f = Figure(
        "Solver Lab 17: Build a 5-behavior custom SpiceSharp audio component",
        "Five-layer SpiceSharp behavior inheritance stack dispatching OP, DC, AC, TRAN, and NOISE on the left, and AudioSoftClipper transient soft-clipping waveforms at 27 C versus 85 C on the right.",
        384,
    )
    f.text(26, 56, "One custom C# Component<T> class can power .TEMP, .OP/.DC, .AC, .TRAN, and .NOISE by stacking 5 clean SpiceSharp behaviors!",
           MUTED, 11.7, "start")

    # Left panel: 5-Behavior Architecture Stack
    f.text(44, 84, "1. The 5-Behavior Inheritance Stack in C#", INK, 13.0, "start", bold=True)
    f.text(44, 99, "CreateBehaviors() picks the deepest interface the simulation asks for!", MUTED, 10.2, "start")

    layers = [
        ("1. ITemperatureBehavior", "Temperature()", "V_T = k_B·T/q · updates Is(T) on .TEMP", INDIGO, TINT_SLATE),
        ("2. IBiasing + IConvergence", "Load() · IsConvergent()", "ElementSet<double> (G_eq, I_eq) + tol check", TEAL, TINT_TEAL),
        ("3. IFrequencyBehavior", "InitializeParameters() · Load()", "ElementSet<Complex>: G_eq + jω·C_j (.AC)", INDIGO, TINT_SLATE),
        ("4. ITimeBehavior", "InitializeStates() · Load()", "IDerivative Q = C_j·V → Trap/Gear/Euler!", ORANGE, TINT_WARN),
        ("5. INoiseBehavior", "Load() · Compute()", "NoiseShot(2qI) + NoiseThermal → Yᵀ adjoint!", TEAL, TINT_TEAL),
    ]
    y = 112
    for title, meth, desc, fg, bg in layers:
        f.rect(44, y, 348, 44, bg, fg, 6)
        f.text(54, y + 17, title, fg, 9.8, "start", bold=True)
        f.text(384, y + 17, meth, INK, 8.8, "end", bold=True)
        f.text(54, y + 34, desc, MUTED, 8.8, "start")
        y += 50

    # Right panel: AudioSoftClipper output waveform (clean 1.8 Vpk input vs 27 C soft-clipped vs 85 C thermal shift)
    # Circuit: Vin = 1.8*sin(2*pi*1000*t), R1 = 4.7 kOhm, shunt AudioSoftClipper(Is=10uA, N=2.0, Cj=10nF)
    p2 = _Panel(
        f, (454, 108, 774, 316), (0.0, 1.0), (-2.0, 2.0),
        [0.0, 0.25, 0.5, 0.75, 1.0], [-2.0, -1.0, 0.0, 1.0, 2.0],
        "2. AudioSoftClipper Output (1 kHz, 1.8 Vpk Drive)",
        "Smooth 2·Is·sinh(V / N·V_T) clipping + C_j slew & .TEMP knee shift!",
        "Time t (ms)  ·  Voltage (V)",
    )
    p2.draw_grid()
    p2.curve([(0.0, 0.0), (1.0, 0.0)], MUTED, 1.0)

    def solve_clipper_wave(temp_c, cj_nf):
        t_k = temp_c + 273.15
        vt = (1.380649e-23 * t_k) / 1.602176634e-19
        # Realistic silicon diode saturation current scaling (Is = 10 nA @ 27 C, doubles every 10 C)
        is_t = 1e-8 * (2.0 ** ((temp_c - 27.0) / 10.0))
        v_scale = 2.0 * vt
        r_ser = 4700.0
        cj = cj_nf * 1e-9
        n_pts = 200
        dt = 1e-3 / n_pts
        gc = (2.0 * cj) / dt if cj > 0 else 0.0

        # Warm-up 1 cycle + record 1 cycle
        v_prev = 0.0
        i_c_prev = 0.0
        pts = []
        for step in range(2 * n_pts + 1):
            t = step * dt
            vin = 1.8 * math.sin(2.0 * math.pi * 1000.0 * t)
            # Newton-Raphson solve: (v - vin)/r_ser + 2*is_t*sinh(v/v_scale) + gc*(v - v_prev) - i_c_prev = 0
            v = v_prev
            for _ in range(24):
                x = max(-20.0, min(20.0, v / v_scale))
                i_d = 2.0 * is_t * math.sinh(x)
                g_d = (2.0 * is_t / v_scale) * math.cosh(x)
                f_val = (v - vin) / r_ser + i_d + gc * (v - v_prev) - i_c_prev
                df = (1.0 / r_ser) + g_d + gc
                dv = -f_val / df
                v += max(-0.08, min(0.08, dv))
                if abs(dv) < 1e-11:
                    break
            i_c_new = gc * (v - v_prev) - i_c_prev if cj > 0 else 0.0
            v_prev = v
            i_c_prev = i_c_new
            if step >= n_pts:
                pts.append(((step - n_pts) * dt * 1e3, v))
        return pts

    vin_pts = [(i / 160.0, 1.8 * math.sin(2.0 * math.pi * i / 160.0)) for i in range(161)]
    out_27 = solve_clipper_wave(27.0, 10.0)
    out_85 = solve_clipper_wave(85.0, 10.0)

    p2.curve(vin_pts, GRID, 2.0, "5 4")
    p2.curve(out_27, TEAL, 3.0)
    p2.curve(out_85, ORANGE, 2.4, "6 4")

    _halo_text(f, p2.fx(0.25), p2.fy(1.86), "Clean Input (1.8 Vpk)", MUTED, 8.6, "middle", True)
    _halo_text(f, p2.fx(0.25), p2.fy(0.84), "27 °C Output (±0.53 V clip)", TEAL, 8.8, "middle", True)
    _halo_text(f, p2.fx(0.75), p2.fy(-0.82), "85 °C (.TEMP shifts to ±0.39 V!)", ORANGE, 8.6, "middle", True)

    f.save("solver-lab-17-custom-audio-component", "")


def draw():
    _draw_lab01_mna_stamps()
    _draw_lab02_voltage_branch_mna()
    _draw_lab03_controlled_sources()
    _draw_lab04_sparse_lu_pivoting()
    _draw_lab05_nonlinear_companion()
    _draw_lab06_pnjlim_convergence()
    _draw_lab07_homotopy_rescues()
    _draw_lab08_ac_complex_matrix()
    _draw_lab09_adaptive_lte_timesteps()
    _draw_lab10_charge_flux_conservation()
    _draw_lab11_entity_behavior_lifecycle()
    _draw_lab12_behavioral_autodiff()
    _draw_lab13_parser_compiler_pipeline()
    _draw_lab14_bdf2_l_stability()
    _draw_lab15_live_adaptive_tran()
    _draw_lab16_noise_adjoint_matrix()
    _draw_lab17_custom_audio_component()


if __name__ == "__main__":
    draw()
