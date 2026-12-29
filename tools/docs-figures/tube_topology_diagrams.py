"""Clean, color-coded SVG schematic diagrams for the six Easy Tube Amp & Preamp Topology guides."""
from plotting import Figure, GRID, INK, MUTED, ORANGE, TEAL
from schematic_primitives import (
    DANGER, INDIGO, SLATE, TINT_DANGER, TINT_ORANGE, TINT_SLATE, TINT_TEAL, TINT_WARN,
    banner, cap_h, cap_v, gnd, jdot, pin_dot, rail, resistor_h, resistor_v, speaker,
    stage_box, transformer, triode, wire,
)


def _inductor_v(f, x, y1, y2, label="", sub="", color=INDIGO, side="right", turns=4):
    """Vertical inductor coil between y1 and y2 at x."""
    mid = 0.5 * (y1 + y2)
    h = min(40.0, abs(y2 - y1) - 10.0)
    ya, yb = mid - h / 2, mid + h / 2
    wire(f, [(x, y1), (x, ya)], INK, 1.9)
    wire(f, [(x, yb), (x, y2)], INK, 1.9)
    r = (h / turns) / 2.0
    d = f"M{x:.1f},{ya:.1f}"
    for i in range(turns):
        ny = ya + (i + 1) * (h / turns)
        d += f" A{r * 1.15:.1f},{r:.1f} 0 0,1 {x:.1f},{ny:.1f}"
    f.content.append(f'<path d="{d}" fill="none" stroke="{color}" stroke-width="2.1"/>')
    anchor = "start" if side == "right" else "end"
    tx = x + 12 if side == "right" else x - 12
    if label:
        f.text(tx, mid + (0 if sub else 3.5), label, color, 9.2, anchor, bold=True)
    if sub:
        f.text(tx, mid + 11.5, sub, MUTED, 8.2, anchor)


def _current_source_v(f, x, y1, y2, label="", sub="", color=INDIGO, side="right"):
    """Vertical constant-current source symbol (circle + downward arrow) between y1 and y2."""
    mid = 0.5 * (y1 + y2)
    wire(f, [(x, y1), (x, mid - 15)], INK, 1.9)
    wire(f, [(x, mid + 15), (x, y2)], INK, 1.9)
    f.content.append(f'<circle cx="{x:.1f}" cy="{mid:.1f}" r="15" fill="white" stroke="{color}" stroke-width="2.0"/>')
    wire(f, [(x, mid - 8), (x, mid + 7)], color, 2.0)
    f.content.append(f'<polygon points="{x:.1f},{mid + 9:.1f} {x - 4.5:.1f},{mid + 2:.1f} {x + 4.5:.1f},{mid + 2:.1f}" fill="{color}"/>')
    anchor = "start" if side == "right" else "end"
    tx = x + 20 if side == "right" else x - 20
    if label:
        f.text(tx, mid + (0 if sub else 3.5), label, color, 9.2, anchor, bold=True)
    if sub:
        f.text(tx, mid + 11.5, sub, MUTED, 8.2, anchor)


def _draw_cathode_follower_diagram():
    f = Figure(
        "Schematic: Cathode Follower Buffer vs. Common-Cathode Gain Stage",
        "Side-by-side schematics of a self-biased ECC88 cathode follower with low output impedance and an ECC88 common-cathode gain stage with high output impedance.",
        396,
    )
    f.text(
        26, 56,
        "Same ECC88 tube and +220 V supply — moving the output from Plate to Cathode trades gain for muscle.",
        MUTED, 11.4, "start",
    )

    # Left panel: Self-biased Cathode Follower
    f.rect(26, 72, 366, 264, TINT_TEAL, "#9ecfd4", 10)
    f.text(209, 90, "1. Self-Biased Cathode Follower (Buffer)", TEAL, 12.0, "middle", bold=True)

    rail(f, 215, 124, "B+ (+220 V)", ORANGE)
    g, p, k = triode(f, 215, 166, "ECC88", INK)
    wire(f, [(215, 124), p], ORANGE, 2.0)

    # Input + Cin + bootstrapped RG
    pin_dot(f, 54, 166)
    f.text(46, 170, "In", INK, 9.4, "end", bold=True)
    cap_h(f, 54, 124, 166, "Cin", "1 µF", TEAL)
    wire(f, [(124, 166), g], ORANGE, 1.9)
    jdot(f, 124, 166)
    resistor_v(f, 124, 166, 240, "RG", "470 kΩ", INK, "left")
    wire(f, [(124, 240), (215, 240)], INK, 1.9)
    jdot(f, 215, 240)

    # RK1 + RK2 under cathode
    resistor_v(f, 215, 190, 240, "RK1", "220 Ω", ORANGE, "right")
    resistor_v(f, 215, 240, 306, "RK2", "10 kΩ", INK, "right")
    gnd(f, 215, 306)

    # Output off cathode
    jdot(f, 215, 194)
    cap_h(f, 215, 322, 194, "Cout", "47 µF", TEAL)
    pin_dot(f, 322, 194)
    f.text(330, 198, "Out", TEAL, 9.6, "start", bold=True)
    f.text(330, 212, "0° (non-inv)", MUTED, 8.2, "start")

    f.text(268, 134, "Z_out ≈ 108 Ω!", TEAL, 9.4, "start", bold=True)
    f.text(268, 147, "Gain: 0.96 → 0.82", MUTED, 8.5, "start")
    f.text(132, 232, "+106.6 V", ORANGE, 8.2, "start", bold=True)
    f.text(204, 206, "+109.0 V", TEAL, 8.2, "end", bold=True)

    # Right panel: Common-Cathode Gain Stage
    f.rect(408, 72, 366, 264, TINT_SLATE, GRID, 10)
    f.text(591, 90, "2. Common-Cathode Stage (Voltage Gain)", ORANGE, 12.0, "middle", bold=True)

    rail(f, 595, 124, "B+ (+220 V)", ORANGE)
    resistor_v(f, 595, 124, 178, "RP", "10 kΩ", ORANGE, "right")
    g2, p2, k2 = triode(f, 595, 208, "ECC88", INK)
    wire(f, [(595, 178), p2], INK, 1.9)

    # Input + Cin + RG to ground
    pin_dot(f, 434, 208)
    f.text(426, 212, "In", INK, 9.4, "end", bold=True)
    cap_h(f, 434, 504, 208, "Cin", "1 µF", TEAL)
    wire(f, [(504, 208), g2], ORANGE, 1.9)
    jdot(f, 504, 208)
    resistor_v(f, 504, 208, 306, "RG", "470 kΩ", INK, "left")
    gnd(f, 504, 306)

    # RK || CK under cathode
    resistor_v(f, 595, 232, 306, "RK", "220 Ω", INK, "left")
    jdot(f, 595, 240)
    wire(f, [(595, 240), (668, 240)], TEAL, 1.8)
    cap_v(f, 668, 240, 306, "CK", "470 µF", TEAL, "right")
    wire(f, [(595, 306), (668, 306)], INK, 1.8)
    jdot(f, 595, 306)
    gnd(f, 595, 306)

    # Output off plate
    jdot(f, 595, 178)
    cap_h(f, 595, 704, 178, "Cout", "47 µF", TEAL)
    pin_dot(f, 704, 178)
    f.text(712, 182, "Out", ORANGE, 9.6, "start", bold=True)
    f.text(712, 196, "180° (inv)", MUTED, 8.2, "start")

    f.text(650, 134, "Z_out ≈ 2.5 kΩ", ORANGE, 9.4, "start", bold=True)
    f.text(650, 147, "Gain: 22.7 → 4.43", MUTED, 8.5, "start")

    banner(
        f, 348,
        "Cathode Follower Rule:  Gain ≈ 0.96 (no voltage boost)   ·   Output Impedance ≈ 1 / gm (≈ 108 Ω)",
        "Use a Common-Cathode stage to make voltage BIG, then follow it with a Cathode Follower to drive cables, tone stacks, or 600 Ω loads!",
    )
    f.diagram("tube-topology-cathode-follower")


def _draw_direct_coupled_preamp_diagram():
    f = Figure(
        "Schematic: Direct-Coupled ECC83 Preamp (CC + CF) & Active CCS Load",
        "Schematic of a two-triode ECC83 preamp where the gain stage plate connects directly to the cathode follower grid without a coupling capacitor, plus an inset showing constant-current-source active loading.",
        396,
    )
    f.text(
        26, 56,
        "Wire V1's plate straight to V2's grid (no interstage cap), or swap RP for a CCS to unlock full μ.",
        MUTED, 11.4, "start",
    )

    # Main left circuit: Direct-Coupled CC + CF
    f.rect(26, 72, 488, 264, TINT_SLATE, GRID, 10)
    f.text(270, 90, "Direct-Coupled Gain Stage (V1) + Cathode Follower (V2)", INK, 11.8, "middle", bold=True)

    # Shared B+ rail
    wire(f, [(172, 124), (362, 124)], ORANGE, 2.2)
    rail(f, 267, 124, "B+ (+300 V)", ORANGE)
    jdot(f, 172, 124, ORANGE)
    jdot(f, 362, 124, ORANGE)

    # V1 Common-Cathode
    resistor_v(f, 172, 124, 178, "RP", "100 kΩ", ORANGE, "left")
    g1, p1, k1 = triode(f, 172, 208, "V1 (ECC83)", INK)
    wire(f, [(172, 178), p1], INK, 1.9)

    pin_dot(f, 64, 208)
    f.text(56, 212, "In", INK, 9.4, "end", bold=True)
    wire(f, [(64, 208), g1], ORANGE, 1.9)
    resistor_v(f, 172, 232, 306, "RK1", "1.5 kΩ", INK, "left")
    jdot(f, 172, 240)
    wire(f, [(172, 240), (236, 240)], TEAL, 1.8)
    cap_v(f, 236, 240, 306, "CK1", "100 µF", TEAL, "right")
    wire(f, [(172, 306), (236, 306)], INK, 1.8)
    jdot(f, 172, 306)
    gnd(f, 172, 306)

    # Direct wire from V1 plate to V2 grid!
    g2, p2, k2 = triode(f, 362, 180, "V2 (ECC83)", TEAL)
    wire(f, [(362, 124), p2], ORANGE, 2.0)
    jdot(f, 172, 180, TEAL)
    wire(f, [(172, 180), g2], TEAL, 2.6)
    f.text(266, 170, "DIRECT WIRE!", TEAL, 9.4, "middle", bold=True)
    f.text(266, 194, "+196.5 V DC (no cap)", ORANGE, 8.4, "middle", bold=True)

    # V2 Cathode resistor + Output
    resistor_v(f, 362, 204, 306, "RK2", "100 kΩ", INK, "left")
    gnd(f, 362, 306)
    jdot(f, 362, 212)
    cap_h(f, 362, 466, 212, "Cout", "10 µF", TEAL)
    pin_dot(f, 466, 212)
    f.text(474, 216, "Out", TEAL, 9.6, "start", bold=True)
    f.text(392, 242, "+196.6 V DC", ORANGE, 8.4, "start", bold=True)

    # Right panel: Active CCS upgrade
    f.rect(530, 72, 244, 264, TINT_TEAL, "#9ecfd4", 10)
    f.text(652, 90, "Upgrade: Active CCS Load", INDIGO, 11.8, "middle", bold=True)
    rail(f, 618, 124, "B+ (+300 V)", ORANGE)
    _current_source_v(f, 618, 124, 190, "I_CCS", "0.85 mA", INDIGO, "right")
    g3, p3, k3 = triode(f, 618, 224, "V1", INK)
    wire(f, [(618, 190), p3], INDIGO, 2.0)
    jdot(f, 618, 192, INDIGO)
    wire(f, [(618, 192), (710, 192)], INDIGO, 2.0)
    f.text(716, 196, "To V2", INDIGO, 9.0, "start", bold=True)
    wire(f, [(570, 224), g3], ORANGE, 1.8)
    wire(f, [k3, (618, 266)], INK, 1.8)
    stage_box(
        f, 546, 272, 212, 52,
        "Why Gain Jumps 61× → 100.5×",
        "AC load Z → ∞, so stage hits full μ!\nEven into 2 kΩ: 79.4× (vs 3.05× unbuf)",
        "white", "#9ecfd4", INDIGO,
    )

    banner(
        f, 348,
        "Direct-Coupled Magic:  V1 Plate (+196.5 V) Biases V2 Grid Automatically   ·   V2 Cathode Follows at +196.6 V",
        "Check heater-to-cathode voltage rating (Vhk_max) in real hardware — V2's cathode sits ~200 V above ground, so elevate the heater supply!",
    )
    f.diagram("tube-topology-direct-coupled-preamp")


def _draw_cascode_ground_grid_diagram():
    f = Figure(
        "Schematic: Common-Cathode vs. Cascode vs. Grounded-Grid (HF Bandwidth)",
        "Three-column schematic comparing an ECC88 common-cathode stage suffering from Miller capacitance, a stacked two-triode cascode shielding the lower plate, and a grounded-grid stage driven at the cathode.",
        396,
    )
    f.text(
        26, 56,
        "Miller effect multiplies Cgp in a normal stage; Cascode holds V1's plate still, and Grounded-Grid grounds G.",
        MUTED, 11.2, "start",
    )

    # Column 1: Common-Cathode (Miller trap)
    f.rect(26, 72, 238, 264, TINT_ORANGE, "#e7bfa9", 10)
    f.text(145, 90, "1. Common-Cathode", ORANGE, 11.6, "middle", bold=True)
    rail(f, 168, 122, "B+ (+180 V)", ORANGE)
    resistor_v(f, 168, 122, 172, "RP", "10 kΩ", INK, "right")
    g1, p1, k1 = triode(f, 168, 202, "ECC88", INK)
    wire(f, [(168, 172), p1], INK, 1.9)
    resistor_h(f, 56, 134, 202, "Rsrc", "100 kΩ", ORANGE)
    wire(f, [(134, 202), g1], ORANGE, 1.9)
    pin_dot(f, 56, 202)
    resistor_v(f, 168, 226, 272, "RK||CK", "220 Ω", INK, "right")
    gnd(f, 168, 272)
    jdot(f, 168, 174)
    wire(f, [(168, 174), (222, 174)], ORANGE, 2.0)
    pin_dot(f, 222, 174)
    f.text(230, 178, "Out", ORANGE, 8.8, "start", bold=True)
    f.rect(38, 296, 214, 34, "white", "#e7bfa9", 5)
    f.text(145, 310, "Miller C_in ≈ 37 pF!", DANGER, 9.2, "middle", bold=True)
    f.text(145, 323, "100 kHz gain drops 22.7 → 9.1×", MUTED, 8.3, "middle")

    # Column 2: Cascode
    f.rect(280, 72, 240, 264, TINT_SLATE, "#b7c7d1", 10)
    f.text(400, 90, "2. Stacked Cascode", INDIGO, 11.6, "middle", bold=True)
    rail(f, 424, 122, "B+ (+240 V)", ORANGE)
    resistor_v(f, 424, 122, 158, "RP", "10 kΩ", INK, "right")
    g2u, p2u, k2u = triode(f, 424, 182, "V2", INDIGO)
    wire(f, [(424, 158), p2u], INK, 1.9)
    jdot(f, 424, 158)
    wire(f, [(424, 158), (484, 158)], INDIGO, 2.0)
    pin_dot(f, 484, 158)
    f.text(490, 162, "Out", INDIGO, 8.8, "start", bold=True)
    # Upper grid AC-grounded
    wire(f, [g2u, (344, 182)], TEAL, 1.9)
    cap_v(f, 344, 182, 214, "Cg2", "1 µF", TEAL, "left")
    gnd(f, 344, 214)
    f.text(352, 172, "+96 V DC", MUTED, 7.8, "start")
    # Lower triode V1
    g2l, p2l, k2l = triode(f, 424, 246, "V1", INK)
    wire(f, [k2u, p2l], INDIGO, 2.2)
    resistor_h(f, 296, 376, 246, "Rsrc (100 kΩ)", "", ORANGE, label_dy=17)
    wire(f, [(376, 246), g2l], ORANGE, 1.9)
    pin_dot(f, 296, 246)
    resistor_v(f, 424, 270, 304, "RK||CK", "220 Ω", INK, "right")
    gnd(f, 424, 304)
    f.text(288, 314, "V1 gain ≈ −1× (tiny Miller!)", INDIGO, 8.0, "start", bold=True)
    f.text(288, 326, "80× gain · 70× @ 100 kHz", MUTED, 8.0, "start")

    # Column 3: Grounded-Grid
    f.rect(536, 72, 238, 264, TINT_TEAL, "#9ecfd4", 10)
    f.text(655, 90, "3. Grounded-Grid", TEAL, 11.6, "middle", bold=True)
    rail(f, 678, 122, "B+ (+180 V)", ORANGE)
    resistor_v(f, 678, 122, 172, "RP", "10 kΩ", INK, "right")
    g3, p3, k3 = triode(f, 678, 202, "ECC88", TEAL)
    wire(f, [(678, 172), p3], INK, 1.9)
    jdot(f, 678, 174)
    wire(f, [(678, 174), (734, 174)], TEAL, 2.0)
    pin_dot(f, 734, 174)
    f.text(740, 178, "Out", TEAL, 8.8, "start", bold=True)
    # Grid straight to ground!
    wire(f, [g3, (614, 202), (614, 224)], TEAL, 2.2)
    gnd(f, 614, 224)
    f.text(600, 194, "G = 0 V!", TEAL, 8.6, "end", bold=True)
    # Input into cathode via Cin + 50 Ohm source
    jdot(f, 678, 248)
    cap_h(f, 594, 678, 248, "Cin", "10 µF", TEAL)
    pin_dot(f, 558, 248)
    wire(f, [(558, 248), (594, 248)], ORANGE, 1.9)
    f.text(558, 238, "In (50 Ω)", ORANGE, 8.4, "start", bold=True)
    resistor_v(f, 678, 226, 272, "RK", "220 Ω", INK, "right")
    gnd(f, 678, 272)
    f.rect(548, 296, 214, 34, "white", "#9ecfd4", 5)
    f.text(655, 310, "Grid shields plate from K!", TEAL, 9.2, "middle", bold=True)
    f.text(655, 323, "Flat 17.4× past 1 MHz!", MUTED, 8.3, "middle")

    banner(
        f, 348,
        "Why Cascode Wins for High-Z Inputs:  High Input Z + Pentode-Like Gain (80×) + Triode Low Noise + Wide Bandwidth",
        "Grounded-Grid has low input impedance (≈ 1/gm ≈ 110 Ω), making it ideal for 50 Ω RF/MC sources, while Cascode accepts high-Z sources cleanly.",
    )
    f.diagram("tube-topology-cascode-ground-grid")


def _draw_choke_parafeed_diagram():
    f = Figure(
        "Schematic: Plate-Choke Loading & Parafeed Output Transformer",
        "Two-panel schematic comparing a choke-loaded ECC88 gain stage that preserves full B+ DC headroom against a parafeed output stage that keeps DC plate current out of the output transformer.",
        396,
    )
    f.text(
        26, 56,
        "An anode choke drops ~0 V at DC, presents a high AC load, and lets a DC-free transformer drive 600 Ω.",
        MUTED, 11.4, "start",
    )

    # Left panel: Plate choke vs resistor
    f.rect(26, 72, 342, 264, TINT_SLATE, GRID, 10)
    f.text(197, 90, "1. Choke-Loaded Gain Stage", INDIGO, 11.8, "middle", bold=True)
    rail(f, 186, 124, "B+ (+150 V)", ORANGE)
    _inductor_v(f, 186, 124, 182, "L_choke", "100 H", INDIGO, "left")
    # Optional damping resistor in parallel (dashed)
    jdot(f, 186, 128, INDIGO)
    jdot(f, 186, 178, INDIGO)
    wire(f, [(186, 128), (264, 128)], MUTED, 1.4, "4 3")
    resistor_v(f, 264, 128, 178, "R_damp", "100 kΩ", MUTED, "right")
    wire(f, [(186, 178), (264, 178)], MUTED, 1.4, "4 3")

    g1, p1, k1 = triode(f, 186, 212, "ECC88", INK)
    wire(f, [(186, 182), p1], INK, 1.9)
    pin_dot(f, 70, 212)
    f.text(62, 216, "In", INK, 9.2, "end", bold=True)
    wire(f, [(70, 212), g1], ORANGE, 1.9)
    resistor_v(f, 186, 236, 304, "RK||CK", "470 Ω", INK, "right")
    gnd(f, 186, 304)

    cap_h(f, 186, 316, 184, "Cout", "10 µF", TEAL)
    pin_dot(f, 316, 184)
    f.text(322, 188, "Out", TEAL, 9.4, "start", bold=True)
    f.text(54, 152, "Vp ≈ +149.2 V!", ORANGE, 9.0, "start", bold=True)
    f.text(54, 165, "(Resistor: 77.7 V)", MUTED, 8.2, "start")
    f.text(54, 274, "Plate can swing", INDIGO, 8.6, "start", bold=True)
    f.text(54, 286, "ABOVE B+!", INDIGO, 8.6, "start", bold=True)

    # Right panel: Parafeed Output Stage
    f.rect(384, 72, 390, 264, TINT_TEAL, "#9ecfd4", 10)
    f.text(579, 90, "2. Parafeed Output Stage (Zero DC in OPT!)", TEAL, 11.8, "middle", bold=True)

    rail(f, 476, 124, "B+ (+150 V)", ORANGE)
    _inductor_v(f, 476, 124, 182, "L_choke", "100 H", INDIGO, "left")
    g2, p2, k2 = triode(f, 476, 212, "ECC88", INK)
    wire(f, [(476, 182), p2], INK, 1.9)
    pin_dot(f, 404, 212)
    wire(f, [(404, 212), g2], ORANGE, 1.9)
    f.text(404, 202, "In", INK, 9.0, "start", bold=True)
    resistor_v(f, 476, 236, 304, "RK||CK", "470 Ω", INK, "right")
    gnd(f, 476, 304)

    # Blocking capacitor to output transformer
    jdot(f, 476, 184, TEAL)
    cap_h(f, 476, 594, 184, "C_blk", "10 µF", TEAL)
    (ptop, _, pbot), (stop, sbot) = transformer(f, 622, 212, h=56, ct_pri=False, label="2.5 : 1 OPT", sub="0 mA DC!", color=INDIGO)
    wire(f, [(594, 184), ptop], TEAL, 2.0)
    wire(f, [pbot, (600, 272)], INK, 1.9)
    gnd(f, 600, 272)

    # 600 Ohm load on secondary
    wire(f, [stop, (704, stop[1])], TEAL, 2.0)
    wire(f, [sbot, (704, sbot[1])], INK, 1.9)
    resistor_v(f, 704, stop[1], sbot[1], "R_load", "600 Ω", TEAL, "right")
    jdot(f, 668, sbot[1])
    gnd(f, 668, sbot[1])

    f.text(536, 152, "AC ONLY →", TEAL, 9.0, "middle", bold=True)
    f.text(476, 148, "DC ↓", ORANGE, 8.6, "start", bold=True)
    f.text(680, 148, "0.00 V DC", TEAL, 8.8, "middle", bold=True)
    f.text(680, 160, "5.04 V AC", INDIGO, 8.8, "middle", bold=True)

    banner(
        f, 348,
        "Parafeed Splits Two Jobs:  Choke Carries Steady DC Plate Current  ·  C_blk + OPT Carry Pure AC Music",
        "With zero DC magnetic bias in the output transformer core, you need no air gap — giving higher inductance in a smaller, cleaner transformer!",
    )
    f.diagram("tube-topology-choke-parafeed")


def _draw_paraphase_diagram():
    f = Figure(
        "Schematic: Two-Triode ECC83 Paraphase Phase Splitter",
        "Schematic of a classic paraphase phase splitter where triode V1 produces inverted output A, a precision divider taps 1/68th of A to drive triode V2, and V2 produces balanced non-inverted output B.",
        396,
    )
    f.text(
        26, 56,
        "V1 makes Output A (−180°); a tiny divider feeds 1/gain of A into V2 to make a matched Output B (0°).",
        MUTED, 11.4, "start",
    )

    f.rect(26, 72, 748, 264, TINT_SLATE, GRID, 10)

    # Shared B+ rail
    wire(f, [(210, 108), (576, 108)], ORANGE, 2.2)
    rail(f, 393, 108, "B+ (+300 V)", ORANGE)
    jdot(f, 210, 108, ORANGE)
    jdot(f, 576, 108, ORANGE)

    # V1 left triode
    resistor_v(f, 210, 108, 166, "RP1", "150 kΩ", ORANGE, "left")
    g1, p1, k1 = triode(f, 210, 200, "V1 (ECC83)", INK)
    wire(f, [(210, 166), p1], INK, 1.9)
    pin_dot(f, 70, 200)
    f.text(62, 204, "In (0°)", INK, 9.6, "end", bold=True)
    wire(f, [(70, 200), g1], ORANGE, 2.0)
    resistor_v(f, 210, 224, 298, "RK1||CK1", "2.2 kΩ", INK, "left")
    gnd(f, 210, 298)

    # Output A branch
    jdot(f, 210, 168, ORANGE)
    wire(f, [(210, 168), (288, 168), (288, 128), (344, 128)], ORANGE, 2.2)
    pin_dot(f, 344, 128, ORANGE)
    f.text(352, 132, "Out A (−180°, 65.0×)", ORANGE, 9.6, "start", bold=True)

    # Divider from Output A to V2 grid!
    jdot(f, 288, 168, ORANGE)
    cap_h(f, 288, 368, 168, "C_div", "1 µF", TEAL)
    resistor_h(f, 368, 468, 168, "R_top", "1 MΩ", INDIGO)
    wire(f, [(468, 168), (468, 200)], INDIGO, 2.0)
    jdot(f, 468, 200, INDIGO)
    resistor_v(f, 468, 200, 298, "R_bot", "14.9 kΩ (trim)", INDIGO, "left")
    gnd(f, 468, 298)
    f.text(418, 218, "÷68 tap!", INDIGO, 9.2, "middle", bold=True)

    # V2 right triode
    resistor_v(f, 576, 108, 166, "RP2", "150 kΩ", TEAL, "left")
    g2, p2, k2 = triode(f, 576, 200, "V2 (ECC83)", TEAL)
    wire(f, [(576, 166), p2], INK, 1.9)
    wire(f, [(468, 200), g2], INDIGO, 2.0)
    resistor_v(f, 576, 224, 298, "RK2||CK2", "2.2 kΩ", INK, "left")
    gnd(f, 576, 298)

    # Output B branch
    jdot(f, 576, 168, TEAL)
    wire(f, [(576, 168), (656, 168)], TEAL, 2.2)
    pin_dot(f, 656, 168, TEAL)
    f.text(664, 165, "Out B (0°)", TEAL, 9.8, "start", bold=True)
    f.text(664, 180, "64.9× (matched!)", TEAL, 8.8, "start", bold=True)

    # Balance summary callout box
    stage_box(
        f, 622, 238, 138, 80,
        "Balance Rule",
        "Tap ratio ≈ 1 / A_v2\n14.9 kΩ / 1.015 MΩ\n= 1 / 68.1 → 0.09% err!",
        "white", "#b7c7d1", INDIGO,
    )

    banner(
        f, 348,
        "Paraphase Idea:  V1 Inverts Once (−180°)  ·  R_top / R_bot Cuts by 1/Gain  ·  V2 Inverts Again (0°)",
        "Simple and gives huge 65× voltage gain — just remember to trim R_bot when tube gain changes, because V2 depends on V1's output!",
    )
    f.diagram("tube-topology-paraphase")


def _draw_parallel_single_ended_diagram():
    f = Figure(
        "Schematic: Parallel Single-Ended (PSE) 300B Power Amplifier",
        "Schematic showing two 300B directly heated power triodes wired in parallel into a single parafeed anode choke and halved-impedance output transformer to double output power into an 8 Ohm speaker.",
        396,
    )
    f.text(
        26, 56,
        "Two 300B triodes in parallel with half the primary impedance (1.75 kΩ) give exact 2× current and 2× watts.",
        MUTED, 11.3, "start",
    )

    f.rect(26, 72, 748, 264, TINT_SLATE, GRID, 10)

    # Shared drive input on left
    stage_box(f, 44, 174, 108, 72, "Grid Drive", "−60 V DC bias\n+ 45 Vpk (1 kHz)", TINT_WARN, "#e7bfa9", ORANGE)

    # Shared grid wire to both 300Bs
    wire(f, [(152, 210), (194, 210)], ORANGE, 2.2)
    jdot(f, 194, 210, ORANGE)
    wire(f, [(194, 210), (194, 248), (326, 248), (326, 210)], ORANGE, 2.0)

    # Left 300B (X1)
    g1, p1, k1 = triode(f, 240, 210, "300B #1", ORANGE)
    wire(f, [(194, 210), g1], ORANGE, 2.0)
    wire(f, [k1, (240, 294)], TEAL, 2.0)
    gnd(f, 240, 294)
    f.text(248, 274, "63.9 mA", ORANGE, 8.8, "start", bold=True)

    # Right 300B (X2)
    g2, p2, k2 = triode(f, 372, 210, "300B #2", TEAL)
    wire(f, [(326, 210), g2], ORANGE, 2.0)
    wire(f, [k2, (372, 294)], TEAL, 2.0)
    gnd(f, 372, 294)
    f.text(380, 274, "63.9 mA", TEAL, 8.8, "start", bold=True)

    # Joined plate bus + Choke to B+
    wire(f, [p1, (240, 166), (454, 166)], INDIGO, 2.4)
    wire(f, [p2, (372, 166)], INDIGO, 2.4)
    jdot(f, 372, 166, INDIGO)
    jdot(f, 454, 166, INDIGO)
    _inductor_v(f, 454, 108, 166, "L_choke", "25 H (128 mA)", INDIGO, "left")
    rail(f, 454, 108, "B+ (+300 V)", ORANGE)

    f.text(306, 156, "Joined Plates: 127.8 mA DC", INDIGO, 9.2, "middle", bold=True)

    # Blocking cap + OPT + 8 Ohm speaker
    cap_h(f, 454, 560, 166, "C_blk", "100 µF", TEAL)
    (ptop, _, pbot), (stop, sbot) = transformer(f, 594, 200, h=68, ct_pri=False, label="PSE OPT", sub="Z_p = 1.75 kΩ", color=INDIGO)
    wire(f, [(560, 166), ptop], TEAL, 2.2)
    wire(f, [pbot, (554, pbot[1]), (554, 286)], INK, 1.9)
    gnd(f, 554, 286)

    # Speaker on secondary
    wire(f, [stop, (686, stop[1]), (686, 190)], INK, 2.0)
    wire(f, [sbot, (686, sbot[1]), (686, 210)], INK, 2.0)
    speaker(f, 686, 200, "8 Ω")
    jdot(f, 650, sbot[1])
    gnd(f, 650, sbot[1])

    # Comparison badges
    stage_box(
        f, 622, 250, 138, 72,
        "1× vs 2× 300B",
        "1×: 3.5 kΩ → 2.96 W\n2×: 1.75 kΩ → 5.91 W\nTHD stays 3.63%!",
        TINT_TEAL, "#9ecfd4", TEAL,
    )

    banner(
        f, 348,
        "Parallel Single-Ended Law:  2× Tubes  ⇒  2× Current (127.8 mA)  ·  ½ Load (1.75 kΩ)  ·  2× Power (5.91 W)",
        "Because both tubes share the same plate voltage and each sees 3.5 kΩ, single-ended Class A distortion stays identical while speaker watts double!",
    )
    f.diagram("tube-topology-parallel-single-ended")


def draw():
    _draw_cathode_follower_diagram()
    _draw_direct_coupled_preamp_diagram()
    _draw_cascode_ground_grid_diagram()
    _draw_choke_parafeed_diagram()
    _draw_paraphase_diagram()
    _draw_parallel_single_ended_diagram()
