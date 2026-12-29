"""Companion schematic, flowchart, and graph SVG diagrams for all 17 Solver Junior Labs."""
import math

from koren_guide import (_Panel, _halo_text)
from plotting import (Figure, GRID, INK, MUTED, ORANGE, TEAL)
from schematic_primitives import (
    DANGER, INDIGO, SLATE, TINT_DANGER, TINT_ORANGE, TINT_SLATE, TINT_TEAL, TINT_WARN,
    banner, cap_h, cap_v, diode_v, gnd, inductor_h, jdot, pin_dot, rail,
    resistor_h, resistor_v, stage_box, wire,
)


def _arrow(f, x1, y1, x2, y2, color=INK, width=1.8, dash=None):
    """Draw a clean line with a triangular arrowhead at (x2, y2)."""
    extra = f' stroke-dasharray="{dash}"' if dash else ""
    f.content.append(
        f'<line x1="{x1:.1f}" y1="{y1:.1f}" x2="{x2:.1f}" y2="{y2:.1f}" '
        f'stroke="{color}" stroke-width="{width}" stroke-linecap="round"{extra}/>'
    )
    ang = math.atan2(y2 - y1, x2 - x1)
    size = 6.5
    p1x = x2 - size * math.cos(ang - 0.45)
    p1y = y2 - size * math.sin(ang - 0.45)
    p2x = x2 - size * math.cos(ang + 0.45)
    p2y = y2 - size * math.sin(ang + 0.45)
    f.content.append(
        f'<polygon points="{x2:.1f},{y2:.1f} {p1x:.1f},{p1y:.1f} {p2x:.1f},{p2y:.1f}" fill="{color}"/>'
    )


def _circle_source(f, cx, cy, r, sym, label, sub="", color=ORANGE, side="left"):
    f.content.append(
        f'<circle cx="{cx:.1f}" cy="{cy:.1f}" r="{r:.1f}" fill="white" stroke="{color}" stroke-width="2.1"/>'
    )
    f.text(cx, cy + 4.5, sym, color, 11.0, "middle", bold=True)
    anchor = "end" if side == "left" else "start"
    tx = cx - r - 8 if side == "left" else cx + r + 8
    if label:
        f.text(tx, cy - (1 if sub else -3.5), label, color, 9.5, anchor, bold=True)
    if sub:
        f.text(tx, cy + 11, sub, MUTED, 8.4, anchor)


def _node_badge(f, x, y, text, bg, fg):
    w = max(36.0, len(text) * 6.0 + 12.0)
    f.rect(f"{x - w / 2:.1f}", f"{y - 10:.1f}", f"{w:.1f}", "20.0", bg, fg, 10)
    f.text(x, y + 3.5, text, fg, 8.7, "middle", bold=True)


def _lab01_mna_stamps_diagram():
    f = Figure(
        "Solver Lab 1 Diagram: 3-Node Resistor Ladder & Bank-Account KCL Ledger",
        "Schematic of the 3-node resistor ladder showing node voltages 8.33 V, 5.00 V, and 1.67 V, KCL current conservation at every junction, and why cutting ground paths causes a singular matrix.",
        396,
    )
    f.text(26, 56, "Every wire junction acts like a bank account: current IN must equal current OUT — and cutting all paths to 0 V breaks the bank!",
           MUTED, 12.1, "start")

    # Left schematic card
    f.rect(26, 72, 424, 260, TINT_SLATE, GRID, 10)
    f.text(238, 93, "1. Runnable 3-Node Ladder (Exact KCL Balance)", INK, 12.2, "middle", bold=True)

    # Current source I1 on left (0 -> n1)
    wire(f, [(90, 294), (90, 224)], INK, 1.9)
    _circle_source(f, 90, 204, 18, "↑", "I1", "10 mA", ORANGE, "left")
    wire(f, [(90, 186), (90, 134), (168, 134)], INK, 1.9)
    _arrow(f, 106, 124, 146, 124, ORANGE, 1.8)
    f.text(126, 117, "10.0 mA", ORANGE, 8.6, "middle", bold=True)

    # Nodes n1 (168,134), n2 (286,134), n3 (392,134)
    jdot(f, 168, 134, TEAL, 4.0)
    resistor_h(f, 168, 286, 134, "R2", "2 kΩ (0.5 mS)", INK, -12)
    jdot(f, 286, 134, TEAL, 4.0)
    resistor_h(f, 286, 392, 134, "R3", "2 kΩ (0.5 mS)", INK, -12)
    jdot(f, 392, 134, TEAL, 4.0)

    # Grounded resistors R1 (n1->0) and R4 (n3->0)
    resistor_v(f, 168, 134, 294, "R1", "1 kΩ", TEAL, "right")
    resistor_v(f, 392, 134, 294, "R4", "1 kΩ", TEAL, "left")

    # Bottom ground bus
    wire(f, [(90, 294), (392, 294)], INK, 2.0)
    jdot(f, 168, 294)
    gnd(f, 238, 294)
    jdot(f, 238, 294)

    # Node voltage badges + branch current arrows
    _node_badge(f, 168, 110, "n1: 8.33 V", TINT_TEAL, TEAL)
    _node_badge(f, 286, 110, "n2: 5.00 V", TINT_TEAL, TEAL)
    _node_badge(f, 392, 110, "n3: 1.67 V", TINT_TEAL, TEAL)
    f.text(198, 256, "↓ 8.33 mA", TEAL, 8.6, "start", bold=True)
    f.text(362, 256, "↓ 1.67 mA", TEAL, 8.6, "end", bold=True)
    f.text(286, 174, "→ 1.67 mA →", INDIGO, 8.6, "middle", bold=True)

    # Right concept card: Bank ledger + Floating island crash vs Gmin rescue
    f.rect(468, 72, 306, 260, "#ffffff", GRID, 10)
    f.text(621, 93, "2. Ground Anchors vs. Floating Island", INK, 12.2, "middle", bold=True)

    stage_box(f, 484, 108, 274, 62,
              "Healthy Ladder (R1 & R4 Connected)",
              "det(Y) > 0  ·  Every node has a DC path to 0 V\n8.33 mA + 1.67 mA = 10.00 mA return!",
              TINT_TEAL, TEAL, TEAL)
    stage_box(f, 484, 182, 274, 62,
              "Cut R1 & R4 → Floating Island Crash!",
              "Row 1 + Row 2 + Row 3 = [0, 0, 0] · v = 10 mA\ndet(Y) = 0  →  Singular Matrix Exception!",
              TINT_DANGER, DANGER, DANGER)
    stage_box(f, 484, 256, 274, 62,
              "SPICE Rescue: .OPTIONS GMIN=1e-12",
              "Adds tiny 1 TΩ leak from each node to 0 V\nAnchors diagonal so det(Y) > 0 without loading!",
              TINT_WARN, ORANGE, ORANGE)

    banner(f, 344,
           "4-Corner Stamp Law:  Floating R(a↔b) adds +g to (a,a),(b,b) and −g to (a,b),(b,a)   |   Grounded R(a→0) adds +g to (a,a) ONLY!",
           "Why? Ground '0' is fixed at 0.000 V forever, so SPICE drops Row 0 and Col 0 from the matrix!")
    f.diagram("solver-lab-01-mna-stamps")


def _lab02_voltage_branch_mna_diagram():
    f = Figure(
        "Solver Lab 2 Diagram: Voltage/Inductor Branches, Sign Rule & Parallel-Battery Crash",
        "Schematic of a 6 V supply driving an inductor and resistor divider showing negative supply current convention, compared against a singular parallel voltage loop and its Rser rescue.",
        396,
    )
    f.text(26, 56, "Ideal voltage sources & DC inductors act like 0 Ω constraints — so MNA adds their unknown branch currents to the solution vector!",
           MUTED, 12.0, "start")

    # Left: Runnable Lab 2 Circuit with current sign arrows
    f.rect(26, 72, 412, 260, TINT_SLATE, GRID, 10)
    f.text(232, 93, "1. Voltage Source V1 + DC Inductor L1 (2 Branch Rows)", INK, 11.8, "middle", bold=True)

    wire(f, [(86, 286), (86, 224)], INK, 1.9)
    _circle_source(f, 86, 202, 19, "+ −", "V1", "6.0 V", ORANGE, "left")
    wire(f, [(86, 183), (86, 140), (132, 140)], INK, 1.9)
    inductor_h(f, 132, 232, 140, "L1 (DC = 0 Ω!)", "10 mH", INDIGO)
    jdot(f, 232, 140, TEAL, 3.8)
    resistor_h(f, 232, 344, 140, "R1", "1 kΩ", INK, -12)
    jdot(f, 344, 140, TEAL, 3.8)
    resistor_v(f, 344, 140, 286, "R2", "2 kΩ", TEAL, "right")
    wire(f, [(86, 286), (344, 286)], INK, 2.0)
    gnd(f, 210, 286)
    jdot(f, 210, 286)

    _node_badge(f, 116, 114, "n1: 6.0 V", TINT_ORANGE, ORANGE)
    _node_badge(f, 232, 114, "n2: 6.0 V", TINT_TEAL, TEAL)
    _node_badge(f, 344, 114, "n3: 4.0 V", TINT_TEAL, TEAL)

    # Current sign convention callout
    _arrow(f, 110, 168, 152, 168, TEAL, 1.9)
    f.text(132, 183, "Physical: 2 mA →", TEAL, 8.6, "middle", bold=True)
    f.rect(120, 206, 196, 62, "#ffffff", ORANGE, 7)
    f.text(218, 224, "Why SPICE prints I(V1) = −2.00 mA:", ORANGE, 9.2, "middle", bold=True)
    f.text(218, 240, "+ current enters the '+' pin!", INK, 8.8, "middle")
    f.text(218, 255, "2 mA LEAVES '+' → −2 mA enters!", MUTED, 8.5, "middle")

    # Right: Parallel battery crash vs Rser rescue + 0 V ammeter
    f.rect(456, 72, 318, 260, "#ffffff", GRID, 10)
    f.text(615, 93, "2. Parallel Voltage Loop Crash vs. Rser Rescue", INK, 11.8, "middle", bold=True)

    stage_box(f, 472, 108, 286, 64,
              "CRASH: Ideal 6 V || 5 V (Two Identical Rows!)",
              "Row V1: 1·v1 = 6 V   AND   Row V2: 1·v1 = 5 V\nContradiction → det(M) = 0 (Singular Matrix!)",
              TINT_DANGER, DANGER, DANGER)
    stage_box(f, 472, 182, 286, 64,
              "RESCUE: Add Rser = 0.2 Ω on V2",
              "Row V2 becomes: 1·v1 − 0.2·i(V2) = 5 V\nNonzero diagonal (−0.2) → i(V2) = +5.00 A solved!",
              TINT_TEAL, TEAL, TEAL)
    stage_box(f, 472, 256, 286, 64,
              "PRO TRICK: 0 V Dummy Ammeter (Vsense)",
              "Vsense a b 0 adds a free exact branch current\nvariable I(Vsense) with zero voltage drop!",
              TINT_SLATE, INDIGO, INDIGO)

    banner(f, 344,
           "Zero-Diagonal Alert:  Ideal V-sources & DC inductors stamp 0 on the main diagonal — requiring row/column pivoting (Lab 4)!",
           "Negative I(V) on a positive battery means it is DELIVERING power; positive I(V) means it is being CHARGED!")
    f.diagram("solver-lab-02-voltage-branch-mna")


def _lab03_controlled_sources_diagram():
    f = Figure(
        "Solver Lab 3 Diagram: One-Way Controlled Sources (G, E, F, H) & Op-Amp Feedback",
        "Schematic of the four SPICE controlled sources on the left and a non-inverting VCVS op-amp feedback circuit on the right showing how asymmetric matrix stamps produce closed-loop gain 10x.",
        396,
    )
    f.text(26, 56, "Passive resistors push symmetrically both ways (Y[a,b] = Y[b,a]); amplifiers are one-way streets that make the MNA matrix asymmetric!",
           MUTED, 11.9, "start")

    # Left: 2x2 grid of G, E, F, H mini-diagrams
    f.rect(26, 72, 368, 260, TINT_SLATE, GRID, 10)
    f.text(210, 93, "1. The 4 One-Way Building Blocks", INK, 12.2, "middle", bold=True)

    boxes = [
        (40, 106, "G · VCCS (gm)", "Senses V → Drives I\n+0 extra rows (Fastest!)", TINT_TEAL, TEAL),
        (214, 106, "E · VCVS (Gain A)", "Senses V → Drives V\n+1 branch row (Op-amp)", TINT_SLATE, INDIGO),
        (40, 218, "F · CCCS (Gain β)", "Senses I(Vsense) → I\n+0 rows (Reads V col)", TINT_TEAL, TEAL),
        (214, 218, "H · CCVS (Rm)", "Senses I(Vsense) → V\n+1 branch row", TINT_WARN, ORANGE),
    ]
    for bx, by, title, body, bg, fg in boxes:
        f.rect(bx, by, 166, 98, bg, fg, 8)
        f.text(bx + 83, by + 20, title, fg, 10.6, "middle", bold=True)
        # Tiny one-way sensor -> driver graphic
        f.rect(bx + 14, by + 30, 44, 22, "#ffffff", GRID, 4)
        f.text(bx + 36, by + 44, "Ctrl", INK, 8.2, "middle", bold=True)
        _arrow(f, bx + 62, by + 41, bx + 102, by + 41, fg, 2.0)
        f.rect(bx + 106, by + 30, 46, 22, "#ffffff", fg, 4)
        f.text(bx + 129, by + 44, "Out", fg, 8.2, "middle", bold=True)
        for i, line in enumerate(body.split("\n")):
            f.text(bx + 83, by + 70 + i * 14, line, INK if i == 0 else MUTED, 8.6, "middle", bold=(i == 0))

    # Right: Non-inverting Op-Amp Feedback Schematic (E1 = 10,000, Rf = 9k, Rg = 1k)
    f.rect(412, 72, 362, 260, "#ffffff", GRID, 10)
    f.text(593, 93, "2. Op-Amp Feedback Solved Purely by Matrix Algebra", INK, 11.8, "middle", bold=True)

    # Op-amp triangle
    f.content.append(
        f'<polygon points="502,126 502,202 580,164" fill="{TINT_TEAL}" stroke="{TEAL}" stroke-width="2.2"/>'
    )
    f.text(514, 150, "+", TEAL, 12.0, "middle", bold=True)
    f.text(514, 184, "−", ORANGE, 12.5, "middle", bold=True)
    f.text(536, 168, "E1", TEAL, 10.0, "middle", bold=True)
    f.text(544, 122, "A = 10,000", INDIGO, 8.8, "middle", bold=True)

    # Input V1 = 0.5 V into +
    pin_dot(f, 444, 146, TEAL)
    wire(f, [(444, 146), (502, 146)], TEAL, 2.0)
    f.text(444, 134, "in = 0.500 V", TEAL, 8.6, "middle", bold=True)

    # Output node + RL + feedback loop
    wire(f, [(580, 164), (710, 164)], INK, 2.0)
    jdot(f, 650, 164, TEAL, 3.8)
    pin_dot(f, 710, 164, TEAL)
    f.text(712, 148, "out = 4.995 V", TEAL, 9.0, "middle", bold=True)

    # RL to ground
    resistor_v(f, 710, 164, 286, "RL", "2 kΩ", INK, "right")
    gnd(f, 710, 286)

    # Feedback path: out -> Rf -> fb -> Rg -> gnd, and fb -> '-'
    wire(f, [(650, 164), (650, 232)], ORANGE, 1.9)
    resistor_h(f, 526, 650, 232, "Rf", "9 kΩ", ORANGE, -11)
    jdot(f, 526, 232, ORANGE, 3.8)
    wire(f, [(526, 232), (470, 232), (470, 180), (502, 180)], ORANGE, 1.9)
    resistor_v(f, 526, 232, 294, "Rg", "1 kΩ", ORANGE, "right")
    gnd(f, 526, 294)
    _node_badge(f, 466, 256, "fb = 0.4995 V", TINT_WARN, ORANGE)

    f.rect(584, 266, 178, 54, TINT_SLATE, INDIGO, 7)
    f.text(673, 284, "Virtual Short Emerges!", INDIGO, 9.4, "middle", bold=True)
    f.text(673, 299, "V(+) − V(−) = 0.50 mV", INK, 8.8, "middle")
    f.text(673, 312, "Gain = A/(1+βA) = 9.99×", TEAL, 8.8, "middle", bold=True)

    banner(f, 344,
           "Why SPICE Needs General LU (Not Cholesky):  G/E/F/H stamp unilateral cells where M[out, in] ≠ M[in, out]!",
           "Swapping '+' and '−' flips (1 + βA) into (1 − βA) — turning stable negative feedback into runaway positive feedback!")
    f.diagram("solver-lab-03-controlled-sources")


def _lab04_sparse_lu_pivoting_diagram():
    f = Figure(
        "Solver Lab 4 Diagram: Graph Clique Fill-In vs. Markowitz & Reuse Lifecycle",
        "Graph elimination comparison showing how eliminating the star hub first creates a dense 6-clique of 30 fill-in edges versus zero fill-in for leaf-first ordering, alongside SpiceSharp's OrderAndFactor reuse flow.",
        396,
    )
    f.text(26, 56, "Eliminating a node wires all of its remaining neighbors together — so saving busy power-rail hubs for last saves 1,000× the math!",
           MUTED, 11.9, "start")

    # Left: Graph view of Hub-First (dense red clique!) vs Leaf-First (0 fill edges!)
    f.rect(26, 72, 412, 260, TINT_SLATE, GRID, 10)
    f.text(232, 93, "1. Graph Intuition: Eliminating Hub n1 vs. Leaves n2..n7", INK, 11.8, "middle", bold=True)

    # Left mini-graph: Hub eliminated -> 6-clique of red fill-in edges
    cx1, cy1, rad = 128.0, 208.0, 62.0
    pts1 = [(cx1 + rad * math.cos(i * math.pi / 3.0), cy1 + rad * math.sin(i * math.pi / 3.0)) for i in range(6)]
    for i in range(6):
        for j in range(i + 1, 6):
            wire(f, [pts1[i], pts1[j]], DANGER, 1.3, "3 2")
    for idx, (px, py) in enumerate(pts1):
        f.content.append(f'<circle cx="{px:.1f}" cy="{py:.1f}" r="11" fill="white" stroke="{DANGER}" stroke-width="1.8"/>')
        f.text(px, py + 3.5, f"n{idx + 2}", DANGER, 8.5, "middle", bold=True)
    f.content.append(f'<circle cx="{cx1:.1f}" cy="{cy1:.1f}" r="12" fill="{TINT_DANGER}" stroke="{DANGER}" stroke-width="1.8" stroke-dasharray="3 2"/>')
    f.text(cx1, cy1 + 3.5, "✕n1", DANGER, 8.2, "middle", bold=True)
    f.text(cx1, 124, "Hub n1 First → 6-Clique!", DANGER, 9.6, "middle", bold=True)
    f.text(cx1, 296, "+30 Red Fill-In Cells!", DANGER, 9.4, "middle", bold=True)
    f.text(cx1, 312, "91 ops (100% dense!)", MUTED, 8.5, "middle")

    # Right mini-graph: Leaves eliminated -> 0 fill edges, hub survives cleanly
    cx2, cy2 = 334.0, 208.0
    pts2 = [(cx2 + rad * math.cos(i * math.pi / 3.0), cy2 + rad * math.sin(i * math.pi / 3.0)) for i in range(6)]
    for px, py in pts2:
        wire(f, [(cx2, cy2), (px, py)], TEAL, 1.9)
    for idx, (px, py) in enumerate(pts2):
        f.content.append(f'<circle cx="{px:.1f}" cy="{py:.1f}" r="11" fill="{TINT_TEAL}" stroke="{TEAL}" stroke-width="1.8"/>')
        f.text(px, py + 3.5, f"n{idx + 2}", TEAL, 8.5, "middle", bold=True)
    f.content.append(f'<circle cx="{cx2:.1f}" cy="{cy2:.1f}" r="13" fill="{TEAL}" stroke="white" stroke-width="1.8"/>')
    f.text(cx2, cy2 + 3.5, "n1", "white", 9.0, "middle", bold=True)
    f.text(cx2, 124, "Leaves First (Markowitz)", TEAL, 9.6, "middle", bold=True)
    f.text(cx2, 296, "0 Fill-In Cells!", TEAL, 9.4, "middle", bold=True)
    f.text(cx2, 312, "12 ops (7.6× faster!)", MUTED, 8.5, "middle")

    # Right: SpiceSharp LU Pivot & Reuse Flow
    f.rect(456, 72, 318, 260, "#ffffff", GRID, 10)
    f.text(615, 93, "2. How SpiceSharp Keeps Sparse LU Blazing Fast", INK, 11.6, "middle", bold=True)

    stage_box(f, 472, 108, 286, 56,
              "Step 1: Markowitz Score = (r − 1) × (c − 1)",
              "Picks candidate pivot with fewest row/col neighbors\nLeaves score 0 × 0 = 0 → always eliminated first!",
              TINT_TEAL, TEAL, TEAL)
    _arrow(f, 615, 164, 615, 178, INDIGO, 1.8)
    stage_box(f, 472, 180, 286, 56,
              "Step 2: Threshold Pivoting (Safety Guard)",
              "Rejects 0-diagonals (V-sources!) or tiny pivots\n(< 1e-3 × maxCol) and swaps rows/cols cleanly!",
              TINT_WARN, ORANGE, ORANGE)
    _arrow(f, 615, 236, 615, 250, INDIGO, 1.8)
    stage_box(f, 472, 252, 286, 64,
              "Step 3: OrderAndFactor() Once → Factor() Forever",
              "Pivot search runs ONCE on Iter 1; all later Newton\n& .TRAN steps reuse the exact linked-list order!",
              TINT_SLATE, INDIGO, INDIGO)

    banner(f, 344,
           "Why L · U Beats A⁻¹:  For a 10,000-node chip, A is 99.96% zeros, A⁻¹ is ~100% dense (800 MB!), while sparse L · U stays O(N)!",
           "Forward substitution (L·y = b) + Back substitution (U·x = y) solves the whole circuit in microseconds!")
    f.diagram("solver-lab-04-sparse-lu-pivoting")


def _lab05_nonlinear_companion_diagram():
    f = Figure(
        "Solver Lab 5 Diagram: Replacing a Curved Diode With Its Linear Norton Companion",
        "Circuit transformation showing a nonlinear silicon diode replaced at voltage guess Vk by a parallel conductance Geq and offset current source Ieq, contrasted with the broken zero-intercept bug.",
        396,
    )
    f.text(26, 56, "A linear matrix cannot hold exp(V/Vt) — so at guess Vk, every curved device disguises itself as resistor Geq || current source Ieq!",
           MUTED, 11.9, "start")

    # Left: Real Circuit -> Norton Companion Circuit
    f.rect(26, 72, 434, 260, TINT_SLATE, GRID, 10)
    f.text(243, 93, "1. The Disguise Trick at Guess Vk = 0.74 V", INK, 12.0, "middle", bold=True)

    # Mini original circuit (left sub-box)
    f.rect(40, 108, 168, 208, "#ffffff", GRID, 8)
    f.text(124, 125, "Real Curved Diode", INDIGO, 9.8, "middle", bold=True)
    wire(f, [(74, 278), (74, 218)], INK, 1.8)
    _circle_source(f, 74, 200, 15, "+−", "2.5V", "", ORANGE, "left")
    wire(f, [(74, 185), (74, 152), (96, 152)], INK, 1.8)
    resistor_h(f, 96, 158, 152, "500 Ω", "", INK, -10)
    diode_v(f, 158, 152, 278, True, "D1", ORANGE, "right")
    wire(f, [(74, 278), (158, 278)], INK, 1.8)
    gnd(f, 116, 278)
    jdot(f, 116, 278)
    f.text(124, 306, "I = Is·(e^(V/Vt) − 1)", ORANGE, 8.3, "middle", bold=True)

    # Transformation arrow
    _arrow(f, 212, 204, 246, 204, TEAL, 2.8)
    f.text(229, 188, "Linearize", TEAL, 8.5, "middle", bold=True)
    f.text(229, 222, "@ Vk", TEAL, 8.5, "middle", bold=True)

    # Norton companion circuit (right sub-box)
    f.rect(250, 108, 198, 208, TINT_TEAL, TEAL, 8)
    f.text(349, 125, "Linear Norton Companion", TEAL, 9.8, "middle", bold=True)
    wire(f, [(278, 278), (278, 218)], INK, 1.8)
    _circle_source(f, 278, 200, 14, "+−", "", "", ORANGE, "left")
    wire(f, [(278, 186), (278, 152), (294, 152)], INK, 1.8)
    resistor_h(f, 294, 344, 152, "500", "", INK, -10)
    jdot(f, 344, 152, TEAL, 3.6)
    resistor_v(f, 344, 152, 278, "Geq", "92 mS", TEAL, "left")
    wire(f, [(344, 152), (404, 152), (404, 186)], INK, 1.8)
    _circle_source(f, 404, 204, 16, "↓", "Ieq", "−65 mA", ORANGE, "right")
    wire(f, [(404, 220), (404, 278), (278, 278)], INK, 1.8)
    gnd(f, 344, 278)
    jdot(f, 344, 278)
    f.text(349, 306, "100% Linear → 1 Matrix Solve!", TEAL, 8.4, "middle", bold=True)

    # Right: With Ieq vs Forgetting Ieq
    f.rect(476, 72, 298, 260, "#ffffff", GRID, 10)
    f.text(625, 93, "2. The #1 Custom-Device Bug: Missing Ieq!", INK, 11.6, "middle", bold=True)

    stage_box(f, 492, 110, 266, 66,
              "CORRECT: Stamp BOTH Geq AND Ieq",
              "Y[d,d] += Geq   AND   RHS[d] -= Ieq (+65 mA)\nTangent touches curve at 0.74 V → solves 0.706 V!",
              TINT_TEAL, TEAL, TEAL)
    stage_box(f, 492, 186, 266, 66,
              "BUG: Stamp Geq Only (Forget Ieq!)",
              "Line forced through (0, 0) like a plain 10.8 Ω R!\nGives WRONG answer 0.13 V instead of 0.71 V!",
              TINT_DANGER, DANGER, DANGER)
    stage_box(f, 492, 262, 266, 56,
              "C¹ Smoothness Rule (IdealDiode / Tubes)",
              "Slope Geq must NEVER jump abruptly at a knee\nor Newton bounces back & forth forever!",
              TINT_WARN, ORANGE, ORANGE)

    banner(f, 344,
           "Golden Norton Formula:   G_eq = dI/dV (into Matrix Y)    |    I_eq = I(V_k) − G_eq · V_k (subtracted from RHS b)!",
           "Warning: For a steep forward diode, I_eq is HUGE and NEGATIVE (−65 mA) — subtracting it pushes +65 mA into RHS!")
    f.diagram("solver-lab-05-nonlinear-companion")


def _lab06_pnjlim_convergence_diagram():
    f = Figure(
        "Solver Lab 6 Diagram: How pnjlim() Compresses Wild Jumps & Dual Convergence",
        "Logarithmic voltage clamping curve of SPICE's pnjlim function on the left and the four-step Newton guard-rail and dual-tolerance pipeline on the right.",
        396,
    )
    f.text(26, 56, "Without pnjlim(), cold-starting a 24 V diode circuit jumps to 10^403 A (NaN!) — pnjlim() compresses any wild jump logarithmically!",
           MUTED, 11.9, "start")

    # Left panel: pnjlim compression graph (V_raw 0..24 V vs V_used 0..1.0 V from V_old=0.0)
    p1 = _Panel(
        f, (62, 108, 412, 306), (0.0, 24.0), (0.0, 1.15),
        [0, 5, 10, 15, 20, 24], [0.0, 0.25, 0.50, 0.75, 1.00],
        "1. pnjlim() Compression Curve (from V_old = 0 V)",
        "Above V_crit = 0.614 V, wild proposals compress smoothly via V_T·ln(...)",
        "Raw Matrix Proposal V_raw (V)  ·  Accepted V_used (V)",
    )
    p1.shade_x(0.0, 0.6145, TINT_TEAL)
    p1.draw_grid()

    vt = 0.02585
    vcrit = vt * math.log(vt / (math.sqrt(2.0) * 1e-14))  # ~0.6145 V
    # Unclamped clipped line (shoots off top immediately!)
    p1.curve([(0.0, 0.0), (1.15, 1.15)], DANGER, 2.2, "5 4")
    # pnjlim curve starting from v_old = 0.0 (when v_raw > vcrit, spice limits to vcrit or v_old + vt*ln(...))
    # Show the classic Berkeley SPICE formula from v_old = 0.614 V (step 1 cap to vcrit -> step 2 log) and direct log from 0.614
    pts_lim = []
    for k in range(121):
        vr = 24.0 * k / 120.0
        if vr <= vcrit:
            vu = vr
        else:
            vu = vcrit + vt * math.log(1.0 + (vr - vcrit) / vt)
        pts_lim.append((vr, vu))
    p1.curve(pts_lim, TEAL, 3.0)

    # Mark 5 V and 24 V points
    v5_used = vcrit + vt * math.log(1.0 + (5.0 - vcrit) / vt)
    v24_used = vcrit + vt * math.log(1.0 + (24.0 - vcrit) / vt)
    f.dot(p1.fx(5.0), p1.fy(v5_used), ORANGE)
    f.dot(p1.fx(24.0), p1.fy(v24_used), INDIGO)
    _halo_text(f, p1.fx(2.1), p1.fy(1.03), "Raw Newton (→ 24 V = ∞ A!)", DANGER, 8.6, "start", True)
    _halo_text(f, p1.fx(5.5), p1.fy(v5_used - 0.14), f"5 V → {v5_used:.3f} V (7 steps!)", ORANGE, 8.6, "start", True)
    _halo_text(f, p1.fx(23.5), p1.fy(v24_used + 0.12), f"24 V → {v24_used:.3f} V (Safe!)", INDIGO, 8.5, "end", True)
    _halo_text(f, p1.fx(1.2), p1.fy(0.32), "V_crit ≈ 0.614 V", TEAL, 8.4, "start", True)

    # Right: Dual Convergence Guard-Rail Pipeline
    f.rect(442, 72, 332, 260, "#ffffff", GRID, 10)
    f.text(608, 93, "2. Dual Convergence Gate (Why |ΔV| Alone Lies!)", INK, 11.4, "middle", bold=True)

    stage_box(f, 458, 108, 300, 56,
              "Gate 1: Node Voltage Settled (|ΔV|)",
              "|V_new − V_old| ≤ RELTOL·max(|V|) + VNTOL (1 µV)\nWarning: If pnjlim clamped the step, |ΔV| looks small!",
              TINT_SLATE, INDIGO, INDIGO)
    _arrow(f, 608, 164, 608, 178, TEAL, 1.8)
    stage_box(f, 458, 180, 300, 58,
              "Gate 2: Branch Current Truth Check (|Î − I|)",
              "|I_tangent(V_new) − I_true(V_new)| ≤ RELTOL·|I| + 1 pA\nForces Newton to keep going until diode current matches!",
              TINT_TEAL, TEAL, TEAL)
    _arrow(f, 608, 238, 608, 252, ORANGE, 1.8)
    stage_box(f, 458, 254, 300, 62,
              "Budget Guardrails: ITL1 / ITL2 / ITL4",
              "ITL1=100 (.OP) · ITL2=50 (.DC) · ITL4=10 (.TRAN)\nIf exceeded, triggers Homotopy Rescue (Lab 7)!",
              TINT_WARN, ORANGE, ORANGE)

    banner(f, 344,
           "Why Unclamped Newton Takes 173 Steps From 5 V:  Sliding down exp(V/Vt) only steps left by 1·Vt = 25.85 mV per iteration!",
           "pnjlim() lands right inside the quadratic sweet spot on Step 1 — cutting 173+ iterations down to 7!")
    f.diagram("solver-lab-06-pnjlim-convergence")


def _lab07_homotopy_rescues_diagram():
    f = Figure(
        "Solver Lab 7 Diagram: 3-Rung Homotopy Rescue Ladder & Two-Pass .NODESET Springs",
        "Symmetric CMOS SRAM latch schematic with three equilibria on the left, and SpiceSharp's three-rung Gmin and source-stepping homotopy ladder plus two-pass NODESET spring mechanics on the right.",
        396,
    )
    f.text(26, 56, "When direct Newton stalls or faces 3 valid flip-flop states, SPICE deforms the circuit into an easy 1-root problem and morphs back!",
           MUTED, 11.8, "start")

    # Left: Cross-coupled CMOS SRAM Latch & 3 Equilibria
    f.rect(26, 72, 354, 260, TINT_SLATE, GRID, 10)
    f.text(203, 93, "1. Symmetric CMOS Latch (3 Valid DC Roots!)", INK, 11.8, "middle", bold=True)

    # Two cross-coupled inverter boxes
    stage_box(f, 52, 118, 120, 62, "Inverter 1", "MP1 + MN1\nOut: Q", TINT_TEAL, TEAL, TEAL)
    stage_box(f, 232, 118, 120, 62, "Inverter 2", "MP2 + MN2\nOut: Qb", TINT_WARN, ORANGE, ORANGE)
    _arrow(f, 172, 136, 232, 136, TEAL, 2.0)
    _arrow(f, 232, 164, 172, 164, ORANGE, 2.0)
    f.text(202, 128, "Q", TEAL, 9.2, "middle", bold=True)
    f.text(202, 177, "Qb", ORANGE, 9.2, "middle", bold=True)

    # 3 equilibria visual valley curve (double-well potential!)
    f.rect(44, 198, 318, 120, "#ffffff", GRID, 8)
    f.text(203, 215, "Energy Landscape: 2 Valleys + 1 Razor-Edge Hilltop", INDIGO, 9.3, "middle", bold=True)
    pts_w = []
    for k in range(81):
        u = -1.35 + 2.7 * k / 80.0
        # Double well y(u) = (u^2 - 1)^2
        yv = (u * u - 1.0) ** 2
        px = 203.0 + u * 96.0
        py = 290.0 - yv * 42.0
        pts_w.append((px, py))
    wire(f, pts_w, INDIGO, 2.4)
    f.dot(203.0 - 96.0, 290.0, TEAL)
    f.dot(203.0, 248.0, DANGER)
    f.dot(203.0 + 96.0, 290.0, ORANGE)
    f.text(107, 308, "LOW (0V, 5V)", TEAL, 8.6, "middle", bold=True)
    f.text(203, 236, "2.5V / 2.5V (Unstable!)", DANGER, 8.4, "middle", bold=True)
    f.text(299, 308, "HIGH (5V, 0V)", ORANGE, 8.6, "middle", bold=True)

    # Right: 3-Rung Rescue Ladder + Two-Pass .NODESET
    f.rect(398, 72, 376, 260, "#ffffff", GRID, 10)
    f.text(586, 93, "2. Automatic 3-Rung Ladder & .NODESET vs. .IC", INK, 11.6, "middle", bold=True)

    stage_box(f, 414, 108, 344, 46,
              "Rung 1: Direct Newton (Full 100% VDD, Gmin=1e-12)",
              "Fastest path (3–10 iters) — succeeds on ~95% of circuits!",
              TINT_TEAL, TEAL, TEAL)
    _arrow(f, 586, 154, 586, 164, ORANGE, 1.7)
    stage_box(f, 414, 166, 344, 46,
              "Rung 2: Gmin Stepping (10⁻² S → 10⁻¹² S to Ground)",
              "Temporary heavy ground shunts flatten S-curves to 1 root!",
              TINT_WARN, ORANGE, ORANGE)
    _arrow(f, 586, 212, 586, 222, INDIGO, 1.7)
    stage_box(f, 414, 224, 344, 46,
              "Rung 3: Source Stepping (Ramp Supplies α: 0% → 100%)",
              "At α=0 every node is 0 V; tracks power-up gently to VDD!",
              TINT_SLATE, INDIGO, INDIGO)
    f.rect(414, 278, 344, 42, TINT_TEAL, "#9ecfd4", 7)
    f.text(586, 295, "Two-Pass .NODESET:  Pass 1 = Spring Pulls Into Valley", TEAL, 9.0, "middle", bold=True)
    f.text(586, 311, "Pass 2 = Spring DELETED! (100% Unforced True Equilibrium)", INK, 8.6, "middle")

    banner(f, 344,
           "Homotopy Rule:  Deform the hard nonlinear circuit into a trivial 1-root circuit, then warm-start step-by-step back to reality!",
           ".NODESET releases its spring in Pass 2; .IC keeps a strong clamp at t = 0+ to launch symmetric CMOS latches cleanly!")
    f.diagram("solver-lab-07-homotopy-rescues")


def _lab08_ac_complex_matrix_diagram():
    f = Figure(
        "Solver Lab 8 Diagram: Stage 1 Real .OP Freeze → Stage 2 Complex Phasor Wheel",
        "Common-emitter BJT circuit transitioning from nonlinear DC operating point to linear small-signal AC complex matrix on the left, paired with a complex phasor rotation wheel on the right.",
        396,
    )
    f.text(26, 56, ".AC NEVER simulates sine waves in time and NEVER clips — it freezes DC slopes once and solves one Complex matrix per frequency!",
           MUTED, 11.8, "start")

    # Left: Two-stage flow (Stage 1 Real DC -> Stage 2 Complex AC)
    f.rect(26, 72, 412, 260, TINT_SLATE, GRID, 10)
    f.text(232, 93, "1. Two-Stage Hand-Off Inside FrequencySimulation", INK, 11.8, "middle", bold=True)

    stage_box(f, 44, 110, 376, 86,
              "Stage 1: Real Nonlinear .OP (ElementSet<double>)",
              "• ω = 0: Caps OPEN, Inductors 0 V shorts, AC source OFF\n"
              "• Full Newton-Raphson finds exact DC bias (V_c, I_c)\n"
              "• Freezes slopes: gm = ∂Ic/∂Vbe, g_pi, g_o, C_je, C_jc!",
              TINT_WARN, ORANGE, ORANGE)
    _arrow(f, 232, 196, 232, 218, TEAL, 2.5)
    f.text(320, 211, "InitializeParameters()", TEAL, 8.6, "middle", bold=True)
    stage_box(f, 44, 222, 376, 94,
              "Stage 2: Pure Linear Complex Sweep (ElementSet<Complex>)",
              "• DC rails (VCC = 12 V) become 0 V AC GROUND!\n"
              "• Stamps R → g,  C → +jωC,  L → −jωL,  Q1 → frozen gm\n"
              "• 1 Complex LU solve per frequency (0 Newton loops!)",
              TINT_TEAL, TEAL, TEAL)

    # Right: Complex Phasor Wheel (Re vs Im) + AC 1000 trap
    f.rect(456, 72, 318, 260, "#ffffff", GRID, 10)
    f.text(615, 93, "2. Output Phasor Rotation on Complex Plane", INK, 11.6, "middle", bold=True)

    cx, cy, r = 615.0, 186.0, 62.0
    # Axes
    wire(f, [(cx - 78, cy), (cx + 78, cy)], GRID, 1.4)
    wire(f, [(cx, cy - 68), (cx, cy + 68)], GRID, 1.4)
    f.text(cx + 82, cy + 3, "+Re", MUTED, 8.3, "start", bold=True)
    f.text(cx - 82, cy + 3, "−Re", MUTED, 8.3, "end", bold=True)
    f.text(cx + 4, cy - 58, "+j Im", MUTED, 8.3, "start", bold=True)
    f.text(cx + 4, cy + 64, "−j Im", MUTED, 8.3, "start", bold=True)
    # Semicircle locus for inverting single-pole stage (-A / (1 + j f/fc))
    locus = []
    for k in range(61):
        th = math.pi - (math.pi / 2.0) * k / 60.0  # 180 deg to 90 deg
        mag = r * abs(math.cos(math.pi - th))
        locus.append((cx + mag * math.cos(th), cy - mag * math.sin(th)))
    wire(f, locus, INDIGO, 1.6, "4 3")

    # 3 phasor arrows: 1 kHz (-180 deg, mag=r), f_c (-135 deg, mag=0.707r), 10*f_c (-96 deg)
    _arrow(f, cx, cy, cx - r, cy, TEAL, 2.5)
    f.text(cx - r - 4, cy - 10, "1 kHz (0 dB)", TEAL, 8.4, "end", bold=True)
    p45x = cx - r * 0.5
    p45y = cy - r * 0.5
    _arrow(f, cx, cy, p45x, p45y, ORANGE, 2.4)
    f.text(p45x - 6, p45y - 8, "f_c (−3 dB, +45°)", ORANGE, 8.4, "end", bold=True)
    _arrow(f, cx, cy, cx - 6, cy - 22, INDIGO, 2.1)
    f.text(cx + 8, cy - 30, "10×f_c (−20 dB)", INDIGO, 8.2, "start", bold=True)

    f.rect(472, 266, 286, 54, TINT_DANGER, DANGER, 7)
    f.text(615, 284, "The 'AC 1000' Beginner Trap!", DANGER, 9.5, "middle", bold=True)
    f.text(615, 300, "Because Stage 2 is 100% linear, AC 1000 outputs", INK, 8.4, "middle")
    f.text(615, 313, "15,000 V with ZERO clipping! Always use AC 1!", DANGER, 8.4, "middle", bold=True)

    banner(f, 344,
           "Why .AC Gives -200 dB by Mistake:  If Stage 1 .OP left your transistor cut off (gm = 0), Stage 2 freezes 0 gain at EVERY frequency!",
           "Need clipping or THD harmonics? Switch to .TRAN + .FOUR — .AC only sees the frozen small-signal tangent!")
    f.diagram("solver-lab-08-ac-complex-matrix")


def _lab09_adaptive_lte_timesteps_diagram():
    f = Figure(
        "Solver Lab 9 Diagram: Capacitor Companion, Nested LTE Loops & Breakpoint Guard",
        "Trapezoidal capacitor companion model and nested Newton plus LTE rollback flowchart on the left, paired with a visual timeline showing breakpoints catching a narrow pulse versus skipping it on the right.",
        396,
    )
    f.text(26, 56, ".TRAN turns capacitors into resistors at each step, shrinks dt whenever curvature error (LTE) spikes, and uses breakpoints to hit pulse corners!",
           MUTED, 11.7, "start")

    # Left: Nested loops flowchart + Capacitor companion badge
    f.rect(26, 72, 412, 260, TINT_SLATE, GRID, 10)
    f.text(232, 93, "1. Inside Transient: Two Nested Guard Loops", INK, 11.8, "middle", bold=True)

    stage_box(f, 44, 108, 376, 48,
              "Cap Companion:  G_eq = 2C / Δt   ||   I_hist = (2C/Δt)·v_n + i_n",
              "Tiny Δt → stiff short!   Huge Δt → open circuit!   100% linear in Y!",
              TINT_TEAL, TEAL, TEAL)
    _arrow(f, 232, 156, 232, 168, INDIGO, 1.8)
    stage_box(f, 44, 170, 376, 50,
              "Inner Loop: Newton KCL Balance (≤ ITL4 = 10 iters)",
              "Fail to converge? → Reject step & shrink Δt ← Δt / 8!",
              TINT_WARN, ORANGE, ORANGE)
    _arrow(f, 232, 220, 232, 232, INDIGO, 1.8)
    stage_box(f, 44, 234, 376, 82,
              "Outer Check: Local Truncation Error (LTE ∝ Δt³·|v'''|)",
              "• Even AFTER Newton converges, estimates polynomial curvature error!\n"
              "• LTE > TRTOL × tol? → ROLL BACK history & retry smaller Δt!\n"
              "• LTE tiny? → Gently expand Δt (accordion!) up to MaxStep!",
              TINT_SLATE, INDIGO, INDIGO)

    # Right: Breakpoints ON vs OFF pulse skip comparison
    f.rect(456, 72, 318, 260, "#ffffff", GRID, 10)
    f.text(615, 93, "2. Why Breakpoints (◆) Save Narrow Pulses", INK, 11.6, "middle", bold=True)

    # Top timeline: Breakpoints OFF (leaps right over 2.0..2.6 ms pulse!)
    f.rect(472, 108, 286, 98, TINT_DANGER, DANGER, 7)
    f.text(615, 124, "Breakpoints OFF: Missed Pulse (Peak = 0.00 V!)", DANGER, 9.2, "middle", bold=True)
    # Pulse shape
    wire(f, [(486, 186), (596, 186), (602, 144), (632, 144), (638, 186), (744, 186)], MUTED, 1.5, "3 2")
    # Giant leap over pulse
    wire(f, [(486, 186), (566, 186), (674, 186), (744, 186)], DANGER, 2.4)
    f.dot(566, 186, DANGER)
    f.dot(674, 186, DANGER)
    f.content.append(f'<path d="M566,182 Q620,126 674,182" fill="none" stroke="{DANGER}" stroke-width="1.6" stroke-dasharray="4 3"/>')
    f.text(620, 174, "Leaps 1.4 → 3.6 ms!", DANGER, 8.2, "middle", bold=True)

    # Bottom timeline: Breakpoints ON (lands squarely on 2.0 ms & 2.6 ms!)
    f.rect(472, 218, 286, 100, TINT_TEAL, TEAL, 7)
    f.text(615, 234, "Breakpoints ON: Exact Corner Capture!", TEAL, 9.2, "middle", bold=True)
    wire(f, [(486, 298), (596, 298), (602, 254), (632, 254), (638, 298), (744, 298)], TEAL, 2.4)
    for bx, by in [(596, 298), (602, 254), (632, 254), (638, 298)]:
        f.content.append(
            f'<polygon points="{bx},{by - 5} {bx + 5},{by} {bx},{by + 5} {bx - 5},{by}" fill="{INDIGO}"/>'
        )
    f.text(617, 278, "◆ Exact Stops!", INDIGO, 8.4, "middle", bold=True)
    f.text(615, 311, "Forces order=1 & tiny Δt right at pulse corners", MUTED, 8.1, "middle")

    banner(f, 344,
           "Timestep Too Small Fix:  Add realistic tiny stray cap (1 pF) so 2C/Δt anchors the matrix diagonal when Δt shrinks!",
           "Real-time 48 kHz audio uses FixedTrapezoidal or zero-breakpoint ring buffers (Lab 15) to avoid breakpoint stutter!")
    f.diagram("solver-lab-09-adaptive-lte-timesteps")


def _lab10_charge_flux_conservation_diagram():
    f = Figure(
        "Solver Lab 10 Diagram: The 1978 Charge-Ratchet Bug & Electromagnetic Duality",
        "Step-by-step up-and-down cycle showing how naive C(V_prev) dV/dt leaves a +0.29 V fake DC ratchet every cycle versus exact telescoping Q(V) conservation, paired with Q(V) and Flux(I) duality.",
        396,
    )
    f.text(26, 56, "In discrete timesteps, C(V_prev)·ΔV/Δt creates fake perpetual DC energy — integrating conserved state Q(V) guarantees 0.0000 V drift!",
           MUTED, 11.7, "start")

    # Left: One-Cycle Ratchet Comparison
    f.rect(26, 72, 418, 260, TINT_SLATE, GRID, 10)
    f.text(235, 93, "1. One Zero-Mean AC Cycle (+1 µC In, −1 µC Out)", INK, 11.8, "middle", bold=True)

    # Top box: Naive C(V_prev) ratchet
    f.rect(42, 108, 386, 100, TINT_DANGER, DANGER, 8)
    f.text(235, 125, "BROKEN: Naive  ΔV = ΔQ / C(V_prev)", DANGER, 10.0, "middle", bold=True)
    f.rect(54, 136, 106, 58, "#ffffff", GRID, 6)
    f.text(107, 154, "Half-Cycle UP", INK, 8.6, "middle", bold=True)
    f.text(107, 169, "C(0V) = 1.0 µF", MUTED, 8.2, "middle")
    f.text(107, 184, "0 → +1.00 V", ORANGE, 8.8, "middle", bold=True)
    _arrow(f, 162, 165, 182, 165, DANGER, 1.8)
    f.rect(184, 136, 116, 58, "#ffffff", GRID, 6)
    f.text(242, 154, "Half-Cycle DOWN", INK, 8.6, "middle", bold=True)
    f.text(242, 169, "C(+1V) = 1.4 µF!", DANGER, 8.2, "middle", bold=True)
    f.text(242, 184, "−1/1.4 = −0.71 V", DANGER, 8.8, "middle", bold=True)
    _arrow(f, 302, 165, 322, 165, DANGER, 1.8)
    f.rect(324, 136, 94, 58, "#fde8e8", DANGER, 6)
    f.text(371, 157, "Net Drift:", DANGER, 8.6, "middle", bold=True)
    f.text(371, 177, "+0.29 V!", DANGER, 11.2, "middle", bold=True)

    # Bottom box: Telescoping State Q(V)
    f.rect(42, 220, 386, 98, TINT_TEAL, TEAL, 8)
    f.text(235, 237, "EXACT: SpiceSharp Conserved State  Q(V_n) − Q(V_{n-1}) = ΔQ", TEAL, 9.7, "middle", bold=True)
    f.text(235, 258, "Σ [ Q(V_n) − Q(V_{n-1}) ]  =  Q(V_end) − Q(V_start)  =  0", INK, 10.2, "middle", bold=True)
    f.text(235, 277, "Intermediate steps cancel identically (telescoping sum)!", TEAL, 8.9, "middle", bold=True)
    f.text(235, 296, "Even at 6 coarse steps/cycle → V_end = 0.0000 V (Zero Free Energy!)", MUTED, 8.5, "middle")

    # Right: Capacitive Q(V) <-> Inductive Flux(I) Duality
    f.rect(462, 72, 312, 260, "#ffffff", GRID, 10)
    f.text(618, 93, "2. Exact Duality: Charge Q(V) ↔ Flux Φ(I)", INK, 11.6, "middle", bold=True)

    stage_box(f, 478, 110, 280, 96,
              "Nonlinear Capacitor:  Q = f(x)  [x = V]",
              "Syntax:  C1 out 0 Q=1u*x+0.35u*x*x\n"
              "Conserved State:  Charge Q(V)  [Coulombs]\n"
              "Time Law:  I = dQ/dt   |   Jacobian:  C_inc = dQ/dV",
              TINT_TEAL, TEAL, TEAL)
    stage_box(f, 478, 220, 280, 96,
              "Saturating Inductor:  Flux = f(x)  [x = I]",
              "Syntax:  L1 out 0 Flux=1m*x-100u*x*x*x\n"
              "Conserved State:  Flux Φ(I)  [Weber-Turns]\n"
              "Time Law:  V = dΦ/dt   |   Jacobian:  L_inc = dΦ/dI",
              TINT_WARN, ORANGE, ORANGE)

    banner(f, 344,
           "Ward-Dutton Law (1978):  ALWAYS integrate the conserved physical quantity (Charge Q or Flux Φ) — NEVER C(V)·ΔV/Δt!",
           "SpiceSharp's IDerivative stores Q(V_n) at every step and asks GetContributions(dQ/dV) for the exact chain-rule Jacobian!")
    f.diagram("solver-lab-10-charge-flux-conservation")


def _lab11_entity_behavior_lifecycle_diagram():
    f = Figure(
        "Solver Lab 11 Diagram: Stateless Entity Blueprint → Zero-GC ElementSet<double>",
        "Three-layer SpiceSharp C# architecture separating immutable Circuit entities from per-simulation behaviors and cached ElementSet matrix pointers on the left, paired with a CubicResistor hot-loop trace on the right.",
        396,
    )
    f.text(26, 56, "SpiceSharp splits stateless Blueprints (Entity) from live Workers (IBehavior) and caches matrix pointers once for zero-GC speed!",
           MUTED, 11.8, "start")

    # Left: 3-Layer Architecture
    f.rect(26, 72, 412, 260, TINT_SLATE, GRID, 10)
    f.text(232, 93, "1. The 3-Layer SpiceSharp C# Architecture", INK, 11.8, "middle", bold=True)

    stage_box(f, 44, 108, 376, 58,
              "Layer 1: Entity + ParameterSet (Stateless Blueprint)",
              "Resistor, Diode, KorenTriode inside Circuit\nThread-safe: Run .AC and .TRAN on the same Circuit in parallel!",
              TINT_SLATE, INDIGO, INDIGO)
    _arrow(f, 232, 166, 232, 178, TEAL, 2.0)
    f.text(320, 174, "CreateBehaviors(sim)", TEAL, 8.3, "middle", bold=True)
    stage_box(f, 44, 180, 376, 58,
              "Layer 2: IBiasing / ITime / IFrequency Workers",
              "Created fresh per Execute() — .OP skips Time & Complex RAM!\nTemperature() runs ONCE before Newton starts.",
              TINT_TEAL, TEAL, TEAL)
    _arrow(f, 232, 238, 232, 250, ORANGE, 2.0)
    f.text(320, 246, "Bound ONCE in ctor!", ORANGE, 8.3, "middle", bold=True)
    stage_box(f, 44, 252, 376, 66,
              "Layer 3: Cached ElementSet<double> Direct Pointers",
              "Direct refs to (p,p), (p,n), (n,p), (n,n) & RHS (p,n)\nLoad() calls _elements.Add(...) → O(1) & 0 Heap Allocations!",
              TINT_WARN, ORANGE, ORANGE)

    # Right: CubicResistor Hot-Loop Trace
    f.rect(456, 72, 318, 260, "#ffffff", GRID, 10)
    f.text(615, 93, "2. Inside CubicResistor.Load() (Hot Inner Loop)", INK, 11.4, "middle", bold=True)

    # Mini schematic at top
    wire(f, [(500, 184), (500, 152)], INK, 1.8)
    _circle_source(f, 500, 138, 12, "2V", "", "", ORANGE, "left")
    wire(f, [(500, 126), (500, 114), (532, 114)], INK, 1.8)
    resistor_h(f, 532, 616, 114, "R1 (100 Ω)", "", INK, -9)
    jdot(f, 616, 114, TEAL, 3.5)
    f.rect(600, 130, 32, 36, TINT_TEAL, TEAL, 5)
    f.text(616, 152, "V³", TEAL, 10.0, "middle", bold=True)
    wire(f, [(616, 114), (616, 130)], INK, 1.8)
    wire(f, [(616, 166), (616, 184), (500, 184)], INK, 1.8)
    gnd(f, 558, 184)
    jdot(f, 558, 184)
    f.text(642, 144, "RCUB", TEAL, 9.2, "start", bold=True)
    f.text(642, 158, "I = g1·V + g3·V³", MUTED, 8.2, "start")

    # 4-line code execution box
    f.rect(472, 210, 286, 108, TINT_SLATE, INDIGO, 7)
    f.text(484, 228, "1. Read:  v = _vPos.Value − _vNeg.Value", INK, 8.7, "start", bold=True)
    f.text(484, 246, "2. Curve: i = g1*v + g3*v³", TEAL, 8.7, "start", bold=True)
    f.text(484, 264, "3. Slope: geq = g1 + 3*g3*v²", ORANGE, 8.7, "start", bold=True)
    f.text(484, 282, "4. RHS:   ieq = i − geq*v", INDIGO, 8.7, "start", bold=True)
    f.text(484, 302, "5. Stamp: _elements.Add(geq,−geq,−geq,geq,−ieq,ieq)", TEAL, 8.4, "start", bold=True)

    banner(f, 344,
           "Zero-GC Golden Rule:  NEVER allocate 'new' objects or look up dictionaries inside IBiasingBehavior.Load()!",
           "Load() runs tens of thousands of times per second — pre-cache every variable and ElementSet in the constructor!")
    f.diagram("solver-lab-11-entity-behavior-lifecycle")


def _lab12_behavioral_autodiff_diagram():
    f = Figure(
        "Solver Lab 12 Diagram: Symbolic AST Auto-Diff Pipeline & The if() Derivative Cliff",
        "Symbolic AST differentiation pipeline turning a behavioral formula into compiled Jacobian delegates on the left, paired with a plot contrasting a broken sharp if() cliff against a smooth tanh() transition on the right.",
        396,
    )
    f.text(26, 56, "SpiceSharpBehavioral differentiates your text formula symbolically to 16 digits — but sharp if() jumps still blind Newton's derivative!",
           MUTED, 11.7, "start")

    # Left: AST Symbolic Differentiation Pipeline
    f.rect(26, 72, 380, 260, TINT_SLATE, GRID, 10)
    f.text(216, 93, "1. From B-Source Text to 16-Digit Jacobian", INK, 11.8, "middle", bold=True)

    stage_box(f, 44, 108, 344, 42,
              "Netlist Text:  B1 out 0 I={V(a)^2 * sin(V(b))}",
              "Parsed ONCE into an abstract syntax tree (AST)!",
              TINT_SLATE, INDIGO, INDIGO)
    _arrow(f, 216, 150, 216, 162, TEAL, 1.8)
    stage_box(f, 44, 164, 344, 62,
              "Symbolic Product & Chain Rule Walker",
              "Col V(a):  ∂I/∂V(a) = 2 · V(a) · sin(V(b))   (16-digit exact!)\n"
              "Col V(b):  ∂I/∂V(b) = V(a)² · cos(V(b))     (Zero h-tuning!)",
              TINT_TEAL, TEAL, TEAL)
    _arrow(f, 216, 226, 216, 238, ORANGE, 1.8)
    stage_box(f, 44, 240, 344, 76,
              "Compiled IL Delegates vs. Native C# CSE",
              "• B-Source: Seconds to write; separate value & ∂ trees\n"
              "• Native C# (KorenTriode): Fuses 1 exp/log → 3.1× faster!",
              TINT_WARN, ORANGE, ORANGE)

    # Right: Plot of Sharp if(V > 0.5, 1, 0) cliff vs Smooth tanh() transition
    p2 = _Panel(
        f, (452, 108, 774, 306), (0.0, 1.0), (-0.1, 1.15),
        [0.0, 0.25, 0.5, 0.75, 1.0], [0.0, 0.25, 0.5, 0.75, 1.0],
        "2. Sharp if() Cliff vs. Smooth tanh() Ramp",
        "Derivative is 0 on both flat shelves of if() → Newton is BLIND!",
        "Control Voltage V(a) (V)  ·  Normalized Output I(V)",
    )
    p2.shade_x(0.42, 0.58, TINT_WARN)
    p2.draw_grid()

    # Sharp if() step
    p2.curve([(0.0, 0.0), (0.5, 0.0), (0.5, 1.0), (1.0, 1.0)], DANGER, 2.5, "6 4")
    # Smooth 0.5*(1 + tanh((v - 0.5)/0.04))
    pts_s = [(k / 100.0, 0.5 * (1.0 + math.tanh((k / 100.0 - 0.5) / 0.05))) for k in range(101)]
    p2.curve(pts_s, TEAL, 3.0)

    f.dot(p2.fx(0.5), p2.fy(0.5), TEAL)
    _halo_text(f, p2.fx(0.12), p2.fy(0.14), "if(): ∂I/∂V = 0 (Blind!)", DANGER, 8.5, "start", True)
    _halo_text(f, p2.fx(0.54), p2.fy(0.92), "∞ Cliff @ 0.5 V!", DANGER, 8.5, "start", True)
    _halo_text(f, p2.fx(0.58), p2.fy(0.48), "Smooth tanh()", TEAL, 8.8, "start", True)
    _halo_text(f, p2.fx(0.58), p2.fy(0.35), "C¹ slope guides Newton!", TEAL, 8.2, "start", False)

    banner(f, 344,
           "Finite-Difference Trap:  Small h (10⁻¹⁴) triggers catastrophic float64 cancellation; Symbolic AD keeps 10⁻¹⁶ precision everywhere!",
           "Always swap sharp if(V > Vth, 1, 0) in analog B-sources for smooth 0.5 * (1 + tanh((V - Vth) / 0.02))!")
    f.diagram("solver-lab-12-behavioral-autodiff")


def _lab13_parser_compiler_pipeline_diagram():
    f = Figure(
        "Solver Lab 13 Diagram: Subcircuit Flattening Scopes & Ground-BFS Linter",
        "Lexical subcircuit flattening of two parameterized LP_STAGE instances with hoisted out-of-order PARAM on the left, paired with a Ground-BFS reachability graph catching a floating capacitive node on the right.",
        396,
    )
    f.text(26, 56, "SpiceSharp only understands flat global names — SpiceCompiler hoists .PARAMs, flattens X1.*/X2.* scopes, and BFS-checks ground!",
           MUTED, 11.7, "start")

    # Left: Out-of-order .PARAM + X1/X2 lexical flattening
    f.rect(26, 72, 386, 260, TINT_SLATE, GRID, 10)
    f.text(219, 93, "1. Hoisted .PARAM & Isolated X1 / X2 Scopes", INK, 11.8, "middle", bold=True)

    stage_box(f, 42, 108, 354, 62,
              "Source Netlist (Out-of-Order OK!)",
              "X1 in mid LP R={Rbase}      ·   X2 mid out LP R={Rbase*3}\n"
              ".PARAM Rbase=2k  (at bottom! Hoisted FIRST in Stage 3!)",
              TINT_SLATE, INDIGO, INDIGO)
    _arrow(f, 130, 170, 130, 192, TEAL, 2.0)
    _arrow(f, 308, 170, 308, 192, ORANGE, 2.0)

    stage_box(f, 42, 194, 170, 68,
              "Child Scope X1",
              "R = 2,000 Ω\nX1.R1 (in → mid)\nX1.C1 (mid → 0)",
              TINT_TEAL, TEAL, TEAL)
    stage_box(f, 226, 194, 170, 68,
              "Child Scope X2",
              "R = 6,000 Ω\nX2.R1 (mid → out)\nX2.C1 (out → 0)",
              TINT_WARN, ORANGE, ORANGE)

    f.rect(42, 272, 354, 46, TINT_DANGER, DANGER, 7)
    f.text(219, 290, "2 Classic Text Traps:  Line 1 is ALWAYS the Title!", DANGER, 9.2, "middle", bold=True)
    f.text(219, 306, "AND '1M' = 1 milli (0.001)! Write '1MEG' for 1,000,000!", INK, 8.7, "middle")

    # Right: Ground-BFS Reachability Linter (Healthy vs Floating Cap Divider)
    f.rect(430, 72, 344, 260, "#ffffff", GRID, 10)
    f.text(602, 93, "2. Stage 5 Ground-BFS Floating-Node Linter", INK, 11.6, "middle", bold=True)

    # Top: Healthy DC path
    f.rect(446, 108, 312, 96, TINT_TEAL, TEAL, 8)
    f.text(602, 124, "Healthy Circuit (All Nodes Reachable From '0')", TEAL, 9.2, "middle", bold=True)
    wire(f, [(484, 168), (558, 168)], TEAL, 2.2)
    wire(f, [(558, 168), (644, 168)], TEAL, 2.2)
    wire(f, [(644, 168), (718, 168)], TEAL, 2.2)
    for nx, lbl in [(484, "0"), (558, "in"), (644, "mid"), (718, "out")]:
        f.content.append(f'<circle cx="{nx}" cy="168" r="14" fill="{TEAL}" stroke="white" stroke-width="1.6"/>')
        f.text(nx, 171.5, lbl, "white", 8.6, "middle", bold=True)
    f.text(521, 158, "V1", INK, 8.0, "middle", bold=True)
    f.text(601, 158, "R1", INK, 8.0, "middle", bold=True)
    f.text(681, 158, "R2", INK, 8.0, "middle", bold=True)
    f.text(602, 196, "BFS Queue visits every node → SmokeTester PASS!", TEAL, 8.3, "middle", bold=True)

    # Bottom: Floating capacitive divider (mid is UNREACHABLE!)
    f.rect(446, 216, 312, 104, TINT_DANGER, DANGER, 8)
    f.text(602, 232, "Floating Cap Divider (BFS Catches DC Island!)", DANGER, 9.2, "middle", bold=True)
    wire(f, [(484, 274), (566, 274)], TEAL, 2.2)
    wire(f, [(566, 274), (656, 274)], DANGER, 1.8, "3 3")
    wire(f, [(656, 274), (726, 274)], DANGER, 1.8, "3 3")
    for nx, lbl, col in [(484, "0", TEAL), (566, "in", TEAL), (656, "mid!", DANGER), (726, "0", TEAL)]:
        f.content.append(f'<circle cx="{nx}" cy="274" r="14" fill="{col}" stroke="white" stroke-width="1.6"/>')
        f.text(nx, 277.5, lbl, "white", 8.2, "middle", bold=True)
    f.text(525, 263, "V1", INK, 8.0, "middle", bold=True)
    f.text(611, 263, "C1 (Open)", DANGER, 7.8, "middle", bold=True)
    f.text(691, 263, "C2 (Open)", DANGER, 7.8, "middle", bold=True)
    f.text(602, 308, "Fix: Add 100MEG bleed resistor from 'mid' to '0'!", DANGER, 8.4, "middle", bold=True)

    banner(f, 344,
           "Zero-Alloc TIME Hook:  In .TRAN, Stage 4 binds 'TIME' ONCE to () => method.Time — zero expression reparsing during simulation!",
           "Use CircuitInspector + SmokeTester.QuickCheck(result.Model) in C# to catch floating nodes before launching long sweeps!")
    f.diagram("solver-lab-13-parser-compiler-pipeline")


def _lab14_bdf2_l_stability_diagram():
    f = Figure(
        "Solver Lab 14 Diagram: 3 Integrator Stamps & 5 kHz Audio RLC Treble Q Preservation",
        "Comparison of FixedTrapezoidal, Gear/BDF2, and FixedEuler capacitor companion formulas on the left, paired with a 5 kHz RLC frequency-response Q plot at 48 kHz showing FixedEuler treble dulling versus Gear/BDF2 fidelity on the right.",
        396,
    )
    f.text(26, 56, "FixedTrap preserves 100% treble Q but rings on stiff switches; FixedEuler stops ringing but kills treble; Gear/BDF2 wins BOTH!",
           MUTED, 11.7, "start")

    # Left: 3 Integrator Companion Cards
    f.rect(26, 72, 376, 260, TINT_SLATE, GRID, 10)
    f.text(214, 93, "1. The 3 Discrete Capacitor Companion Rules", INK, 11.8, "middle", bold=True)

    stage_box(f, 42, 108, 344, 62,
              "FixedTrapezoidal (2-Pt Avg Slope · A-Stable Only)",
              "G_C = 2C / Δt   |   R(−∞) = −1.0  (Rings +−+− when s > 2!)\n"
              "Audio Q @ 5 kHz: 100% exact!  Best for smooth audio filters.",
              TINT_WARN, ORANGE, ORANGE)
    stage_box(f, 42, 182, 344, 64,
              "Gear / BDF2 (3-Pt Backward Diff · L-Stable + 2nd Order!)",
              "G_C = 3C / (2Δt)  ·  Uses v[n−1] & v[n−2]  |  R(−∞) = 0.0!\n"
              "Zero stiff ringing AND ~96% crisp treble Q @ 48 kHz!",
              TINT_TEAL, TEAL, TEAL)
    stage_box(f, 42, 258, 344, 60,
              "FixedEuler / BDF1 (1-Pt Slope · L-Stable, 1st Order)",
              "G_C = C / Δt  ·  Uses v[n−1] only  |  R(−∞) = 0.0\n"
              "Adds fake numerical damping → kills 5 kHz resonance (~44% Q)!",
              TINT_SLATE, INDIGO, INDIGO)

    # Right: 5 kHz RLC Audio Resonance Plot at 48 kHz (Exact vs Trap vs BDF2 vs Euler)
    p2 = _Panel(
        f, (452, 108, 774, 306), (1.0, 10.0), (-14.0, 18.0),
        [1, 3, 5, 7, 9], [-12, -6, 0, 6, 12, 18],
        "2. 5 kHz Audio RLC Resonance @ 48 kHz",
        "Discrete transfer gain |H(e^{jωΔt})| (R=251 Ω, L=50 mH, C=20.26 nF)",
        "Frequency (kHz)  ·  Magnitude Response (dB)",
    )
    p2.shade_x(4.4, 5.6, TINT_TEAL)
    p2.draw_grid()

    R, L, C = 251.0, 50e-3, 20.26e-9
    dt = 1.0 / 48_000.0

    def _rlc_db(s_op):
        h = 1.0 / (1.0 + R * C * s_op + L * C * (s_op * s_op))
        return max(-14.0, 20.0 * math.log10(max(1e-6, abs(h))))

    pts_exact, pts_trap, pts_bdf2, pts_euler = [], [], [], []
    for k in range(181):
        fk = 1.0 + 9.0 * k / 180.0
        w = 2.0 * math.pi * fk * 1000.0
        z_inv = complex(math.cos(-w * dt), math.sin(-w * dt))
        s_ex = complex(0.0, w)
        s_tr = (2.0 / dt) * (1.0 - z_inv) / (1.0 + z_inv)
        s_b2 = (3.0 - 4.0 * z_inv + (z_inv * z_inv)) / (2.0 * dt)
        s_eu = (1.0 - z_inv) / dt
        pts_exact.append((fk, _rlc_db(s_ex)))
        pts_trap.append((fk, _rlc_db(s_tr)))
        pts_bdf2.append((fk, _rlc_db(s_b2)))
        pts_euler.append((fk, _rlc_db(s_eu)))

    p2.curve(pts_exact, MUTED, 1.5, "3 3")
    p2.curve(pts_trap, ORANGE, 2.3, "6 4")
    p2.curve(pts_bdf2, TEAL, 2.9)
    p2.curve(pts_euler, INDIGO, 2.4)

    _halo_text(f, p2.fx(5.35), p2.fy(15.6), "Trap / Exact (+16 dB)", ORANGE, 8.3, "start", True)
    _halo_text(f, p2.fx(5.35), p2.fy(11.6), "Gear / BDF2 (Crisp!)", TEAL, 8.5, "start", True)
    _halo_text(f, p2.fx(5.35), p2.fy(4.6), "Euler (−9 dB Dull!)", INDIGO, 8.5, "start", True)

    banner(f, 344,
           "Stiffness Rule (s = Δt / τ):  Whenever s > 2, Trap flips sign every sample! Gear/BDF2 stays L-stable (|r| → 0) AND 2nd-order crisp!",
           "Bootstrapping BDF2: Step n = 1 takes ONE Backward-Euler step from .OP, then switches to 3-point BDF2 from n = 2 onward!")
    f.diagram("solver-lab-14-bdf2-l-stability")


def _lab15_live_adaptive_tran_diagram():
    f = Figure(
        "Solver Lab 15 Diagram: 64-Sample Ring Buffer, 1-Sample Lookahead & Multi-Rate Pipeline",
        "Memory layout of the 64-sample zero-breakpoint ring buffer with 1-sample lookahead on the left, paired with the multi-rate resampling and live knob hot-update pipeline on the right.",
        396,
    )
    f.text(26, 56, "1 sample (20.8 µs) of lookahead guarantees adaptive LTE forward steps AND rollbacks NEVER probe an audio sample that hasn't arrived yet!",
           MUTED, 11.6, "start")

    # Left: 64-Sample Ring Buffer & Lookahead Window
    f.rect(26, 72, 412, 260, TINT_SLATE, GRID, 10)
    f.text(232, 93, "1. Zero-Breakpoint Ring Buffer & 1-Sample Lookahead", INK, 11.6, "middle", bold=True)

    # Draw 7 ring slots around writeIndex n
    labels = ["n−4", "n−3", "n−2", "n−1", "n (NEW)", "n+1", "n+2"]
    sx0, sy0, sw, sh = 42.0, 128.0, 52.0, 44.0
    for idx, lbl in enumerate(labels):
        x = sx0 + idx * (sw + 3)
        if idx <= 3:
            bg, fg = TINT_TEAL, TEAL
        elif idx == 4:
            bg, fg = TINT_WARN, ORANGE
        else:
            bg, fg = TINT_DANGER, DANGER
        f.rect(f"{x:.1f}", f"{sy0:.1f}", f"{sw:.1f}", f"{sh:.1f}", bg, fg, 5)
        f.text(x + sw / 2, sy0 + 20, lbl, fg, 8.6, "middle", bold=True)
        sub = "Safe" if idx <= 3 else ("Pushed" if idx == 4 else "Future!")
        f.text(x + sw / 2, sy0 + 35, sub, MUTED if idx <= 4 else DANGER, 7.6, "middle")

    # Safe probe span arrow (from targetTime = n-1 up to n with MaxStep = dt!)
    t_x = sx0 + 3 * (sw + 3) + sw / 2
    n_x = sx0 + 4 * (sw + 3) + sw / 2
    _arrow(f, t_x, 198, t_x, 174, TEAL, 2.0)
    f.text(t_x - 4, 212, "targetTime = (n−1)·Δt", TEAL, 8.6, "middle", bold=True)
    _arrow(f, n_x, 110, n_x, 126, ORANGE, 2.0)
    f.text(n_x, 105, "latest = n·Δt", ORANGE, 8.5, "middle", bold=True)

    f.rect(42, 228, 380, 90, "#ffffff", TEAL, 8)
    f.text(232, 246, "Mathematical Guarantee (Cost: Only 20.8 µs!):", TEAL, 9.5, "middle", bold=True)
    f.text(232, 264, "• Before stepping:  currTime < (n − 1)·Δt", INK, 8.8, "middle")
    f.text(232, 280, "• With MaxStep = Δt:  currTime + MaxStep < n·Δt = latest!", TEAL, 8.8, "middle", bold=True)
    f.text(232, 296, "• Every forward probe & LTE rollback stays strictly inside", INK, 8.6, "middle")
    f.text(232, 310, "  [oldest, latest] → ZERO flat-clamp staircase glitches!", ORANGE, 8.6, "middle", bold=True)

    # Right: Bounded Substeps + Multi-Rate Resamplers + Live Knobs
    f.rect(456, 72, 318, 260, "#ffffff", GRID, 10)
    f.text(615, 93, "2. Hard Real-Time Safety & Multi-Rate Scaling", INK, 11.4, "middle", bold=True)

    stage_box(f, 472, 108, 286, 56,
              "Bounded Substep Loop (MaxSubSteps = 24)",
              "while (currT < targetTime && subs++ < 24)\nGuarantees WASAPI 2.67 ms callback NEVER hangs!",
              TINT_WARN, ORANGE, ORANGE)
    stage_box(f, 472, 174, 286, 68,
              "Multi-Rate Output Resamplers",
              "• 1× (48 kHz): Exact targetTime linear interp\n"
              "• ½× (24 kHz): 4-tap cubic midpoint\n"
              "• ¼× (12 kHz): 4-pt C¹ Catmull-Rom spline!",
              TINT_TEAL, TEAL, TEAL)
    stage_box(f, 472, 252, 286, 64,
              "Live Knob Hot-Update (< 1 µs, Zero Recompile!)",
              "Mutate cached Resistor.Parameters.Resistance\n→ call TempBehavior.Temperature() on audio thread!",
              TINT_SLATE, INDIGO, INDIGO)

    banner(f, 344,
           "Zero-Breakpoint Secret:  LiveAdaptiveWaveform.Accept() is empty — preventing 48,000 order-1 drops per second!",
           "Lazy Generator:  StopTime = 1e9 s (31.7 years!) advances only when the audio callback calls enumerator.MoveNext()!")
    f.diagram("solver-lab-15-live-adaptive-tran")


def _lab16_noise_adjoint_matrix_diagram():
    f = Figure(
        "Solver Lab 16 Diagram: Forward Signal vs. Backward Adjoint Sensitivity & Hiss Share",
        "Two-node transconductance preamp schematic showing forward gain versus backward adjoint transfer impedances on the left, paired with a per-resistor noise power share bar chart on the right.",
        396,
    )
    f.text(26, 56, "Transposing Y → Yᵀ flips forward signal flow into backward sensitivity — solving ALL 100 noisy parts in 1 single transposed solve!",
           MUTED, 11.7, "start")

    # Left: 2-node Preamp Schematic with Forward (Teal) vs Backward Adjoint (Orange) Arrows
    f.rect(26, 72, 424, 260, TINT_SLATE, GRID, 10)
    f.text(238, 93, "1. Preamp Schematic: Forward Y vs. Backward Adjoint Yᵀ", INK, 11.6, "middle", bold=True)

    # Input source + RIN + RG
    pin_dot(f, 52, 162, INK)
    f.text(52, 148, "in", INK, 9.0, "middle", bold=True)
    resistor_h(f, 52, 148, 162, "RIN", "10 kΩ", DANGER, -11)
    jdot(f, 148, 162, ORANGE, 4.0)
    resistor_v(f, 148, 162, 264, "RG", "100 kΩ", ORANGE, "left")
    gnd(f, 148, 264)
    _node_badge(f, 148, 134, "g: |z_g|=357 kΩ!", TINT_DANGER, DANGER)

    # GAMP VCCS block
    stage_box(f, 186, 134, 96, 56, "GAMP", "gm = 2 mS\n(g → out)", TINT_TEAL, TEAL, TEAL)
    wire(f, [(148, 162), (186, 162)], INK, 1.9)
    wire(f, [(282, 162), (398, 162)], INK, 1.9)
    jdot(f, 326, 162, TEAL, 3.8)
    jdot(f, 382, 162, TEAL, 3.8)
    pin_dot(f, 412, 162, TEAL)
    f.text(416, 150, "out", TEAL, 9.2, "start", bold=True)
    _node_badge(f, 354, 134, "|z_out|=19.7 kΩ", TINT_TEAL, TEAL)

    # RP and CFILT to ground
    resistor_v(f, 326, 162, 264, "RP", "20 kΩ", TEAL, "left")
    gnd(f, 326, 264)
    cap_v(f, 382, 162, 264, "CFILT", "1.5 nF", INDIGO, "right")
    gnd(f, 382, 264)

    # Overlay Forward vs Backward arrows at bottom
    _arrow(f, 168, 212, 304, 212, TEAL, 2.0)
    f.text(236, 206, "Forward AC (Y): Gain 36.4× →", TEAL, 8.3, "middle", bold=True)
    _arrow(f, 304, 236, 168, 236, DANGER, 2.2)
    f.text(236, 250, "← Adjoint (Yᵀ): Pulls 1 A back!", DANGER, 8.3, "middle", bold=True)
    f.text(238, 314, "(|z_g| / |z_out|)² = (357 / 19.7)² ≈ 330× Noise Amplification!", DANGER, 8.8, "middle", bold=True)

    # Right: Per-Resistor Hiss Share Horizontal Bar Chart + 1 vs 100 Solve Card
    f.rect(468, 72, 306, 260, "#ffffff", GRID, 10)
    f.text(621, 93, "2. Who Causes the Hiss? (20 Hz – 20 kHz)", INK, 11.6, "middle", bold=True)

    bars = [
        ("RIN (10 kΩ Input)", 90.8, "90.8%  (460 nV/√Hz)", DANGER, TINT_DANGER),
        ("RG (100 kΩ Grid)", 9.1, "9.1%  (146 nV/√Hz)", ORANGE, TINT_WARN),
        ("RP (20 kΩ Plate)", 0.1, "0.1%  (17.8 nV/√Hz)", TEAL, TINT_TEAL),
    ]
    by = 114.0
    for name, pct, desc, col, bg in bars:
        f.text(484, by + 11, name, INK, 9.2, "start", bold=True)
        f.text(758, by + 11, desc, col, 8.6, "end", bold=True)
        f.rect(484, by + 18, 274, 18, "#f1f5f9", GRID, 4)
        bw = max(4.0, 274.0 * (pct / 100.0))
        f.rect(484, by + 18, f"{bw:.1f}", 18, col, col, 4)
        by += 48.0

    f.rect(484, 262, 274, 56, TINT_SLATE, INDIGO, 7)
    f.text(621, 280, "Adjoint Speedup: 100 Parts → 1 Solve!", INDIGO, 9.8, "middle", bold=True)
    f.text(621, 297, "Reuses L · U via Solver.SolveTransposed(z)", INK, 8.5, "middle")
    f.text(621, 311, "Total Output Hiss: 483 nV/√Hz  (13.5 nV/√Hz in)", TEAL, 8.5, "middle", bold=True)

    banner(f, 344,
           "Audio Rule #1:  Noise at the FIRST input stage gets amplified by Gain² (330×!) — keep input series resistance small!",
           "Output low-pass CFILT cuts output hiss above 5.3 kHz, while Input-Referred Noise stays razor-flat (13.5 nV/√Hz)!")
    f.diagram("solver-lab-16-noise-adjoint-matrix")


def _lab17_custom_audio_component_diagram():
    f = Figure(
        "Solver Lab 17 Diagram: AudioSoftClipper Circuit & Two-Branch C# Inheritance Tree",
        "Schematic of the AudioSoftClipper diode overdrive plus snubber capacitor on the left, paired with the two-branch SpiceSharp five-behavior inheritance tree and most-specific-first CreateBehaviors dispatch order on the right.",
        396,
    )
    f.text(26, 56, "Two anti-parallel diodes + snubber cap fuse into ONE 5-behavior C# component — with real .TEMP, .OP, .AC, .TRAN, and .NOISE!",
           MUTED, 11.7, "start")

    # Left: AudioSoftClipper Schematic + Thermal Knee Summary
    f.rect(26, 72, 372, 260, TINT_SLATE, GRID, 10)
    f.text(212, 93, "1. AudioSoftClipper Equivalent Circuit", INK, 11.8, "middle", bold=True)

    wire(f, [(68, 250), (68, 200)], INK, 1.8)
    _circle_source(f, 68, 182, 16, "~", "VIN", "1.8Vpk", ORANGE, "left")
    wire(f, [(68, 166), (68, 134), (92, 134)], INK, 1.8)
    resistor_h(f, 92, 186, 134, "RSER", "4.7 kΩ", INK, -11)
    jdot(f, 186, 134, TEAL, 3.8)

    # Dashed box around our single custom component!
    f.rect(198, 112, 184, 152, TINT_TEAL, TEAL, 9)
    f.text(290, 126, "ONE Component: AudioSoftClipper", TEAL, 8.8, "middle", bold=True)
    wire(f, [(186, 134), (350, 134)], INK, 1.9)
    jdot(f, 232, 134)
    jdot(f, 286, 134)
    jdot(f, 350, 134)

    diode_v(f, 232, 134, 250, True, "D1", ORANGE, "left")
    diode_v(f, 286, 134, 250, False, "D2", ORANGE, "right")
    cap_v(f, 350, 134, 250, "Cj", "10 nF", INDIGO, "right")
    wire(f, [(68, 250), (350, 250)], INK, 1.9)
    gnd(f, 232, 250)
    jdot(f, 232, 250)
    jdot(f, 286, 250)

    f.rect(42, 274, 340, 46, "#ffffff", ORANGE, 7)
    f.text(212, 292, "2·Is·sinh(V / NVt)  +  Cj = 10 nF (f_c = 3.4 kHz)", TEAL, 9.2, "middle", bold=True)
    f.text(212, 309, "27 °C: ±0.53 V knee   →   85 °C: ±0.39 V (2.4 mV/°C squish!)", ORANGE, 8.7, "middle", bold=True)

    # Right: Two-Branch Inheritance Tree & Dispatch Rule
    f.rect(416, 72, 358, 260, "#ffffff", GRID, 10)
    f.text(595, 93, "2. Two-Branch Behavior Stack (Real vs. Complex)", INK, 11.4, "middle", bold=True)

    stage_box(f, 494, 106, 202, 42,
              "1. TempBeh (ITemperatureBehavior)",
              "Computes Vt(T), Is(T) & shared Eval()",
              TINT_SLATE, INDIGO, INDIGO)
    _arrow(f, 595, 148, 595, 160, TEAL, 1.8)
    stage_box(f, 474, 162, 242, 46,
              "2. BiasBeh (IBiasing + IConvergence)",
              "Zero-GC ElementSet<double> + KCL referee",
              TINT_TEAL, TEAL, TEAL)

    # Split into Time (Real) left & Freq->Noise (Complex) right
    _arrow(f, 540, 208, 504, 224, ORANGE, 1.8)
    _arrow(f, 650, 208, 686, 224, INDIGO, 1.8)

    stage_box(f, 428, 226, 152, 54,
              "4. TimeBeh (Real)",
              "ITimeBehavior\nIDerivative qCap!",
              TINT_WARN, ORANGE, ORANGE)
    stage_box(f, 608, 226, 154, 42,
              "3. FreqBeh (Complex)",
              "LastG + s·Cj (.AC)",
              TINT_SLATE, INDIGO, INDIGO)
    _arrow(f, 685, 268, 685, 278, DANGER, 1.8)
    stage_box(f, 608, 280, 154, 40,
              "5. NoiseBeh (Yᵀ)",
              "Shot 2qI + Thermal",
              TINT_DANGER, DANGER, DANGER)

    f.rect(428, 288, 152, 32, TINT_TEAL, TEAL, 6)
    f.text(504, 302, "Dispatch Order:", TEAL, 8.2, "middle", bold=True)
    f.text(504, 314, "Most-Specific First!", INK, 8.0, "middle", bold=True)

    banner(f, 344,
           "CreateBehaviors() Rule:  Check Noise → Freq → Time → Bias → Temp! Checking Bias FIRST hides all higher layers!",
           "Why two branches? .TRAN has no IComplexSimulationState — so TimeBeh branches off BiasBeh while NoiseBeh extends FreqBeh!")
    f.diagram("solver-lab-17-custom-audio-component")


def draw():
    _lab01_mna_stamps_diagram()
    _lab02_voltage_branch_mna_diagram()
    _lab03_controlled_sources_diagram()
    _lab04_sparse_lu_pivoting_diagram()
    _lab05_nonlinear_companion_diagram()
    _lab06_pnjlim_convergence_diagram()
    _lab07_homotopy_rescues_diagram()
    _lab08_ac_complex_matrix_diagram()
    _lab09_adaptive_lte_timesteps_diagram()
    _lab10_charge_flux_conservation_diagram()
    _lab11_entity_behavior_lifecycle_diagram()
    _lab12_behavioral_autodiff_diagram()
    _lab13_parser_compiler_pipeline_diagram()
    _lab14_bdf2_l_stability_diagram()
    _lab15_live_adaptive_tran_diagram()
    _lab16_noise_adjoint_matrix_diagram()
    _lab17_custom_audio_component_diagram()


if __name__ == "__main__":
    draw()
