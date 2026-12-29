"""Schematic and architecture SVG diagrams for the Transistor Preamp & Power Amp junior guides."""
from plotting import (Figure, GRID, INK, MUTED, ORANGE, TEAL)
from schematic_primitives import (
    DANGER, INDIGO, SLATE, TINT_DANGER, TINT_ORANGE, TINT_SLATE, TINT_TEAL, TINT_WARN,
    banner, bjt, cap_h, cap_v, diode_v, gnd, jdot, jfet, pin_dot, rail, resistor_h,
    resistor_v, speaker, stage_box, transformer, wire,
)


def _draw_preamp_topology():
    f = Figure(
        "Transistor Preamp Biasing: Naive 1-Resistor Trap vs. Divider + Split-RE",
        "Side-by-side schematic comparing a beta-sensitive 1-resistor bias common-emitter stage against a rock-steady voltage-divider stage with split emitter resistor RE1/RE2 and bypass capacitor CE.",
        420,
    )
    f.text(26, 56, "Pinning V_B with a stiff divider + RE locks DC bias near V_CC/2 across β = 100–400; splitting RE cuts THD > 130×!",
           MUTED, 12.2, "start")

    # Left card: Naive 1-Resistor Trap
    f.rect(26, 72, 336, 286, TINT_DANGER, "#f0c6c2", 10)
    f.text(194, 94, "1. Naive 1-Resistor Bias (TRAP!)", DANGER, 13.0, "middle", bold=True)
    f.text(194, 110, "I_C = β · I_B  →  swapping β slams Q1 into saturation!", MUTED, 9.6, "middle")

    rail(f, 210, 136, "+12 V", ORANGE)
    wire(f, [(140, 136), (210, 136)], ORANGE, 1.9)
    jdot(f, 210, 136, ORANGE)
    resistor_v(f, 140, 136, 224, "R_B", "1.5 MΩ", DANGER, "left")
    resistor_v(f, 210, 136, 190, "R_C", "4.7 kΩ", INK, "right")
    wire(f, [(210, 190), (210, 202)], INK, 1.9)
    b1, c1, e1 = bjt(f, 202, 224, False, "Q1", DANGER)
    wire(f, [(140, 224), b1], INK, 1.9)
    jdot(f, 140, 224)
    cap_h(f, 70, 140, 224, "C_in", "10 µF", TEAL)
    pin_dot(f, 70, 224)
    f.text(62, 228, "In", INK, 9.5, "end", bold=True)
    wire(f, [e1, (210, 286)], INK, 1.9)
    gnd(f, 210, 286)
    jdot(f, 210, 198)
    wire(f, [(210, 198), (236, 198)], INK, 1.9)
    cap_h(f, 236, 300, 198, "C_out", "10 µF", TEAL)
    pin_dot(f, 300, 198)
    f.text(308, 202, "Out", INK, 9.5, "start", bold=True)
    f.text(294, 248, "β=100 → 8.1 V", MUTED, 9.0, "middle", bold=True)
    f.text(294, 263, "β=400 → 0.2 V!", DANGER, 9.4, "middle", bold=True)
    f.text(194, 344, "No emitter feedback → drifts wildly with β & heat!", DANGER, 9.5, "middle", bold=True)

    # Right card: Voltage-Divider + Split-RE (Gold Standard)
    f.rect(380, 72, 394, 286, TINT_TEAL, "#9ecfd4", 10)
    f.text(577, 94, "2. Voltage-Divider + Split-RE (Gold Standard!)", TEAL, 13.0, "middle", bold=True)
    f.text(577, 110, "DC uses RE1+RE2 (1.04 kΩ) · AC uses RE1 (220 Ω) only!", MUTED, 9.6, "middle")

    rail(f, 560, 136, "+12 V", ORANGE)
    wire(f, [(476, 136), (560, 136)], ORANGE, 1.9)
    jdot(f, 560, 136, ORANGE)
    resistor_v(f, 476, 136, 206, "R1", "82 kΩ", INK, "left")
    resistor_v(f, 476, 206, 304, "R2", "18 kΩ", INK, "left")
    gnd(f, 476, 304)
    jdot(f, 476, 206)
    cap_h(f, 404, 476, 206, "C_in", "10 µF", TEAL)
    pin_dot(f, 404, 206)
    f.text(398, 210, "In", INK, 9.5, "end", bold=True)

    resistor_v(f, 560, 136, 186, "R_C", "4.7 kΩ", INK, "left")
    b2, c2, e2 = bjt(f, 552, 206, False, "Q1", TEAL)
    wire(f, [(476, 206), b2], INK, 1.9)
    f.text(514, 198, "2.1 V", TEAL, 8.8, "middle", bold=True)

    # Split emitter: RE1 (220) + RE2 (820) || CE (100u)
    resistor_v(f, 560, 228, 266, "RE1", "220 Ω", ORANGE, "left")
    resistor_v(f, 560, 266, 304, "RE2", "820 Ω", INK, "left")
    jdot(f, 560, 266)
    wire(f, [(560, 266), (626, 266)], TEAL, 1.9)
    cap_v(f, 626, 266, 304, "C_E", "100 µF", TEAL, "right")
    wire(f, [(560, 304), (626, 304)], INK, 1.9)
    jdot(f, 560, 304)
    gnd(f, 560, 304)

    # Collector output + voltage tags
    jdot(f, 560, 182)
    wire(f, [(560, 182), (598, 182)], INK, 1.9)
    cap_h(f, 598, 682, 182, "C_out", "10 µF", TEAL)
    resistor_v(f, 682, 182, 246, "R_L", "47 kΩ", MUTED, "right")
    gnd(f, 682, 246)
    pin_dot(f, 728, 182)
    wire(f, [(682, 182), (728, 182)], INK, 1.9)
    jdot(f, 682, 182)
    f.text(734, 186, "Out", INK, 9.5, "start", bold=True)
    f.text(592, 173, "5.5 V DC", TEAL, 8.6, "middle", bold=True)
    f.text(577, 344, "V_C stays 5.5–6.1 V across β=100–400 · Gain ≈ −17.6× · THD = 0.09%!", TEAL, 9.3, "middle", bold=True)

    banner(f, 368, "Design Rule:  I_E = (V_B − 0.67 V) / (RE1 + RE2)    |    AC Gain  ≈  −(R_C || R_L) / (RE1 + r_e)",
           "Leave RE1 = 150–330 Ω unbypassed so exponential r_e nonlinearity is swamped out by linear resistance!")
    f.diagram("transistor-preamp-topology")


def _draw_preamp_chain():
    f = Figure(
        "Complete Quiet 2-Stage Preamp: High-Z Input, Gain, Buffer & RC Hum Filter",
        "Architecture diagram showing a 10 kOhm guitar pickup feeding a 1 MOhm JFET or BJT input, a Split-RE voltage gain stage, an Emitter-Follower low-Z output buffer, and an overhead 220 Ohm plus 220 uF RC rail hum decoupler.",
        390,
    )
    f.text(26, 56, "Solve ALL three real-world preamp headaches at once: input loading, heavy-load gain collapse, and 120 Hz power-rail hum!",
           MUTED, 12.1, "start")

    # Overhead RC Power-Rail Hum Decoupler rail!
    f.rect(26, 72, 748, 72, TINT_WARN, "#e7bfa9", 8)
    f.text(42, 92, "Overhead Power-Rail Hum Filter (PSRR +31 dB!)", ORANGE, 10.6, "start", bold=True)
    pin_dot(f, 64, 118, DANGER)
    f.text(64, 134, "Dirty +12 V", DANGER, 8.6, "middle", bold=True)
    resistor_h(f, 64, 220, 118, "R_dec = 220 Ω", "drops 0.4 V DC", ORANGE, -11)
    jdot(f, 220, 118, TEAL)
    cap_v(f, 220, 118, 144, "", "", TEAL)
    f.text(238, 134, "C_dec = 220 µF (f_c = 3.3 Hz!)", TEAL, 8.8, "start", bold=True)
    wire(f, [(220, 118), (620, 118)], TEAL, 2.4)
    f.text(470, 109, "Whisper-Quiet Filtered Preamp +11.6 V Rail (120 Hz hum cut 36×!)", TEAL, 9.2, "middle", bold=True)
    # Drop feeds down to stages
    for sx in (413, 584):
        jdot(f, sx, 118, TEAL)
        f.arrow(sx, 118, sx, 170, TEAL, 1.8)

    # Main signal chain (y = 172..282)
    stage_box(f, 26, 178, 118, 92, "Audio Source", "Guitar 10 kΩ", TINT_ORANGE, "#e7bfa9", ORANGE)
    f.text(85, 254, "15–50 mVpk", MUTED, 8.4, "middle")
    f.arrow(144, 224, 174, 224, INK, 2.2)

    stage_box(f, 176, 178, 134, 92, "1 MΩ JFET Front", "Z_in = 1 MΩ!", TINT_TEAL, "#9ecfd4", TEAL)
    f.text(243, 254, "Keeps 99% pickup!", TEAL, 8.5, "middle", bold=True)
    f.arrow(310, 224, 338, 224, INK, 2.2)

    stage_box(f, 340, 178, 146, 92, "Split-RE CE Gain", "A_v ≈ −18× (25 dB)", TINT_SLATE, GRID, INK)
    f.text(413, 254, "Z_out = 4.7 kΩ", ORANGE, 8.5, "middle", bold=True)
    f.arrow(486, 224, 514, 224, INK, 2.2)

    stage_box(f, 516, 178, 136, 92, "Emitter Follower", "Q2 Buffer (0.99×)", TINT_TEAL, "#9ecfd4", TEAL)
    f.text(584, 254, "Z_out ≈ 50 Ω!", TEAL, 8.6, "middle", bold=True)
    f.arrow(652, 224, 680, 224, INK, 2.2)

    stage_box(f, 682, 178, 92, 92, "Next Stage", "Pot / Amp", TINT_SLATE, GRID, INDIGO)
    f.text(728, 254, "1 kΩ–47 kΩ", MUTED, 8.4, "middle")

    # Impedance ratio callouts underneath
    f.text(160, 294, "R_s ≪ Z_in", TEAL, 9.2, "middle", bold=True)
    f.text(160, 307, "(no pickup loss!)", MUTED, 8.3, "middle")
    f.text(413, 294, "Linear RE1 = 220 Ω", INDIGO, 9.2, "middle", bold=True)
    f.text(413, 307, "(0.09% clean THD)", MUTED, 8.3, "middle")
    f.text(668, 294, "Z_out ≪ R_load", TEAL, 9.2, "middle", bold=True)
    f.text(668, 307, "(drives 1 kΩ flat!)", MUTED, 8.3, "middle")

    banner(f, 332, "Golden Rule of Signal Chains:  Always keep  Z_source ≪ Z_in  (≥ 10×)  and  Z_out ≪ R_load  (≤ 1/10×)!",
           "Without Q2's Emitter-Follower buffer, a 1 kΩ load cuts a 4.7 kΩ CE stage's gain by 5.4× (−14.7 dB)!")
    f.diagram("transistor-preamp-chain")


def _draw_amp_otl_topologies():
    f = Figure(
        "Three Transformerless (OTL) Transistor Speaker Output Topologies",
        "Three side-by-side schematic cards comparing Single-Supply Cap-Coupled, Split-Rail Direct-Coupled, and Bridge-Tied Load (BTL) speaker output stages with zero output transformer.",
        438,
    )
    f.text(26, 56, "Complementary NPN/PNP emitter followers drive 8 Ω directly (R_out < 0.1 Ω) — three ways to keep 0.00 V DC off the speaker:",
           MUTED, 12.1, "start")

    # Card 1: Single-Supply Cap-Coupled
    f.rect(26, 72, 238, 304, TINT_WARN, "#e7bfa9", 10)
    f.text(145, 93, "1. Single +Vcc + C_out", ORANGE, 12.4, "middle", bold=True)
    f.text(145, 108, "1 rail · Needs 2200 µF cap", MUTED, 9.2, "middle")

    rail(f, 100, 134, "+12 / +24 V", ORANGE)
    b1n, c1n, e1n = bjt(f, 92, 166, False, "NPN", ORANGE)
    wire(f, [(100, 134), c1n], ORANGE, 1.9)
    b1p, e1p, c1p = bjt(f, 92, 232, True, "PNP", TEAL)
    wire(f, [e1n, e1p], INK, 2.0)
    jdot(f, 100, 199)
    wire(f, [c1p, (100, 270)], INK, 1.9)
    gnd(f, 100, 270)
    # 2 bias diodes on left
    wire(f, [(54, 166), b1n], INK, 1.7)
    wire(f, [(54, 232), b1p], INK, 1.7)
    diode_v(f, 54, 166, 199, True, "", ORANGE)
    diode_v(f, 54, 199, 232, True, "", ORANGE)
    f.text(44, 202, "AB", ORANGE, 8.3, "end", bold=True)
    # Cout + Speaker
    cap_h(f, 100, 184, 199, "C_out", "2200 µF", INDIGO, -13)
    wire(f, [(184, 199), (196, 199), (196, 212)], INK, 1.9)
    speaker(f, 196, 222, "8 Ω")
    wire(f, [(196, 232), (196, 270)], INK, 1.9)
    gnd(f, 196, 270)
    f.text(145, 316, "Midpoint sits at +Vcc/2", INK, 9.0, "middle", bold=True)
    f.text(145, 332, "f_low = 1 / (2π · 8 · C_out)", MUTED, 8.6, "middle")
    f.text(145, 350, "24 V → ~6.5 W · Turn-on pop", ORANGE, 8.8, "middle", bold=True)

    # Card 2: Split-Rail Direct OTL
    f.rect(281, 72, 238, 304, TINT_TEAL, "#9ecfd4", 10)
    f.text(400, 93, "2. Split ±V Direct OTL", TEAL, 12.4, "middle", bold=True)
    f.text(400, 108, "No OPT · No output cap!", MUTED, 9.2, "middle")

    rail(f, 355, 134, "+24 V", ORANGE)
    b2n, c2n, e2n = bjt(f, 347, 166, False, "NPN", ORANGE)
    wire(f, [(355, 134), c2n], ORANGE, 1.9)
    b2p, e2p, c2p = bjt(f, 347, 232, True, "PNP", TEAL)
    wire(f, [e2n, e2p], INK, 2.0)
    jdot(f, 355, 199)
    rail(f, 355, 270, "−24 V", TEAL, up=False)
    wire(f, [c2p, (355, 270)], TEAL, 1.9)
    wire(f, [(309, 166), b2n], INK, 1.7)
    wire(f, [(309, 232), b2p], INK, 1.7)
    diode_v(f, 309, 166, 199, True, "", ORANGE)
    diode_v(f, 309, 199, 232, True, "", ORANGE)
    # Direct wire to speaker!
    wire(f, [(355, 199), (451, 199), (451, 212)], TEAL, 2.4)
    f.text(408, 190, "Direct 0.00 V!", TEAL, 8.6, "middle", bold=True)
    speaker(f, 451, 222, "8 Ω")
    wire(f, [(451, 232), (451, 270)], INK, 1.9)
    gnd(f, 451, 270)
    f.text(400, 316, "Bandwidth all the way to 0 Hz!", INK, 9.0, "middle", bold=True)
    f.text(400, 332, "Add DC-protect relay + Zobel", MUTED, 8.6, "middle")
    f.text(400, 350, "±24 V → ~31 W · HiFi standard", TEAL, 8.8, "middle", bold=True)

    # Card 3: Bridge-Tied Load (BTL)
    f.rect(536, 72, 238, 304, TINT_SLATE, "#b2c6d4", 10)
    f.text(655, 93, "3. Bridge-Tied Load (BTL)", INDIGO, 12.4, "middle", bold=True)
    f.text(655, 108, "1 rail · NO cap · 4× power!", MUTED, 9.2, "middle")

    rail(f, 594, 134, "+24 V", ORANGE)
    rail(f, 716, 134, "+24 V", ORANGE)
    stage_box(f, 556, 156, 76, 56, "Amp A", "(+Vin)", TINT_ORANGE, "#e7bfa9", ORANGE)
    stage_box(f, 678, 156, 76, 56, "Amp B", "(−Vin)", TINT_TEAL, "#9ecfd4", TEAL)
    wire(f, [(594, 134), (594, 156)], ORANGE, 1.9)
    wire(f, [(716, 134), (716, 156)], ORANGE, 1.9)
    gnd(f, 594, 212)
    gnd(f, 716, 212)
    # Floating speaker between Amp A and Amp B!
    wire(f, [(632, 184), (644, 184), (644, 234)], ORANGE, 2.2)
    wire(f, [(678, 184), (666, 184), (666, 234)], TEAL, 2.2)
    f.rect(630, 234, 50, 24, "white", INK, 4)
    f.text(655, 250, "8 Ω Spk", INK, 9.2, "middle", bold=True)
    f.text(655, 274, "Floats between A & B!", INDIGO, 8.8, "middle", bold=True)
    f.text(655, 289, "(Neither terminal grounded!)", MUTED, 8.2, "middle")
    f.text(655, 316, "Idle: +12 V − +12 V = 0 V DC", INK, 9.0, "middle", bold=True)
    f.text(655, 332, "Each half sees R_spk / 2!", MUTED, 8.6, "middle")
    f.text(655, 350, "+24 V → ~26 W (4× Single!)", INDIGO, 8.8, "middle", bold=True)

    banner(f, 386, "Inside Every Class AB Stage:  2 Bias Diodes (or V_be Multiplier on Heatsink) + 0.22–0.47 Ω Emitter Ballast Resistors",
           "Eliminates ±0.65 V Class B crossover notch (THD 6.5% → 0.03%) AND prevents thermal runaway (−2 mV/°C)!")
    f.diagram("transistor-amp-otl-topologies")


def _draw_amp_power_options():
    f = Figure(
        "How to Power Transistor Amps: Linear Iron vs. Safe Iron-Free SMPS & Battery",
        "Three safe transistor power supply architectures comparing a 50/60 Hz iron transformer with 10,000 uF caps, an isolated 100 kHz SMPS brick with BTL, and battery power, plus a critical safety warning against un-isolated mains droppers.",
        412,
    )
    f.text(26, 56, "Ditch heavy 50/60 Hz iron SAFELY using isolated 100 kHz SMPS bricks or batteries — NEVER un-isolated mains droppers!",
           MUTED, 12.1, "start")

    # Row 1: Linear Iron PT
    f.rect(26, 72, 748, 84, TINT_SLATE, GRID, 8)
    f.text(40, 91, "Option A — Classic Linear Iron PT (Easy ±V Split Rails · Heavy · Zero Switching Noise)", INK, 10.6, "start", bold=True)
    stage_box(f, 40, 102, 118, 42, "120/230 V AC", "50/60 Hz Mains", TINT_WARN, "#e7bfa9", ORANGE)
    f.arrow(158, 123, 184, 123, INK, 2.0)
    stage_box(f, 186, 102, 134, 42, "Iron PT (2–5 kg)", "18–0–18 Vrms CT", TINT_SLATE, SLATE, INDIGO)
    f.arrow(320, 123, 346, 123, INK, 2.0)
    stage_box(f, 348, 102, 160, 42, "Bridge + 10,000 µF × 2", "Huge µF for 2–5 A!", TINT_TEAL, "#9ecfd4", TEAL)
    f.arrow(508, 123, 534, 123, INK, 2.0)
    stage_box(f, 536, 102, 224, 42, "±24 V Direct-Coupled OTL", "30 W HiFi · 3 kV Isolated", TINT_TEAL, TEAL, TEAL)

    # Row 2: Isolated High-Frequency SMPS Brick / USB-C PD
    f.rect(26, 166, 748, 84, TINT_TEAL, "#9ecfd4", 8)
    f.text(40, 185, "Option B — Safe Iron-Free Isolated SMPS Brick / USB-C PD (10× Lighter · Modern Standard!)", TEAL, 10.6, "start", bold=True)
    stage_box(f, 40, 196, 118, 42, "100–240 V AC", "Universal Wall", TINT_WARN, "#e7bfa9", ORANGE)
    f.arrow(158, 217, 184, 217, INK, 2.0)
    stage_box(f, 186, 196, 152, 42, "100 kHz Chopper", "+ Thumb Ferrite!", TINT_TEAL, TEAL, TEAL)
    f.arrow(338, 217, 364, 217, INK, 2.0)
    stage_box(f, 366, 196, 142, 42, "+24 V Regulated", "3 kV Safe Isol.!", TINT_TEAL, "#9ecfd4", TEAL)
    f.arrow(508, 217, 534, 217, INK, 2.0)
    stage_box(f, 536, 196, 224, 42, "BTL Class AB or Class D", "~26 W · No OPT, No C_out!", TINT_SLATE, INDIGO, INDIGO)

    # Row 3: Battery / Car 12 V
    f.rect(26, 260, 748, 84, TINT_SLATE, GRID, 8)
    f.text(40, 279, "Option C — Battery / Portable / Car 12 V (Pure Silent DC · Zero 50/60 Hz Hum!)", INDIGO, 10.6, "start", bold=True)
    stage_box(f, 40, 290, 140, 42, "12 V Car / Li-ion", "3.7 V – 24 V Pack", TINT_TEAL, "#9ecfd4", TEAL)
    f.arrow(180, 311, 212, 311, INK, 2.0)
    stage_box(f, 214, 290, 216, 42, "Direct BTL (5–20 W)", "OR 100 kHz DC-DC Boost → ±35 V", TINT_SLATE, INDIGO, INDIGO)
    f.arrow(430, 311, 462, 311, INK, 2.0)
    stage_box(f, 464, 290, 296, 42, "Zero Heavy Iron · Zero Mains Hum!", "Avoid bare resistor-divider virtual grounds!", TINT_WARN, "#e7bfa9", ORANGE)

    # Critical Safety Warning Banner
    banner(f, 356, "SAFETY WARNING:  NEVER Use Un-Isolated Mains Capacitive Droppers or Direct-Rectified Wall AC!",
           "Without 3 kV galvanic isolation (Iron PT or Isolated SMPS), your audio jack & speaker wires carry LETHAL 120/230 V!",
           TINT_DANGER, "#e6a7a2", DANGER)
    f.diagram("transistor-amp-power-options")


def draw():
    _draw_preamp_topology()
    _draw_preamp_chain()
    _draw_amp_otl_topologies()
    _draw_amp_power_options()


if __name__ == "__main__":
    draw()
