"""Vector SVG replacements for multi-line ASCII diagrams in audio and transistor guides."""
from plotting import Figure, GRID, INK, MUTED, ORANGE, TEAL
from schematic_primitives import (
    DANGER, INDIGO, SLATE, TINT_DANGER, TINT_ORANGE, TINT_SLATE, TINT_TEAL,
    TINT_WARN, banner, bjt, cap_h, diode_v, gnd, jdot, pin_dot, rail,
    resistor_h, resistor_v, speaker, stage_box, wire,
)


def _opamp_tri(f, cx, cy, label="", color=TEAL):
    x_l, x_r = cx - 26, cx + 28
    y_t, y_b = cy - 26, cy + 26
    f.content.append(
        f'<polygon points="{x_l},{y_t} {x_l},{y_b} {x_r},{cy}" '
        f'fill="white" stroke="{color}" stroke-width="2.0" stroke-linejoin="round"/>'
    )
    f.text(x_l + 8, cy - 8, "−", ORANGE, 11.5, "middle", bold=True)
    f.text(x_l + 8, cy + 14, "+", TEAL, 11.0, "middle", bold=True)
    if label:
        f.text(cx - 4, cy + 3, label, color, 8.2, "middle", bold=True)
    return (x_l, cy - 11), (x_l, cy + 11), (x_r, cy)


def _draw_transistor_amp_power_architecture():
    f = Figure(
        "Inside a Solid-State Power Amplifier: Voltage Gain, Current Muscle & Zero-DC Output",
        "Block diagram tracing power from wall or battery through a reservoir DC supply to a high-voltage preamp stage and a complementary NPN/PNP current stage driving an 8 ohm speaker with zero DC offset.",
        366,
    )
    f.text(
        26, 56,
        "A solid-state amp splits the job in two: the preamp builds voltage swing, and the NPN/PNP output stage builds current muscle.",
        MUTED, 11.4, "start",
    )

    # Top PSU rail row
    f.rect(26, 72, 748, 80, TINT_WARN, "#e7bfa9", 10)
    f.text(42, 91, "Power Supply Rail (Energy Reservoir)", ORANGE, 10.6, "start", bold=True)
    stage_box(f, 42, 98, 206, 44, "Wall AC / Car Battery", "Transformer or 12 V DC source", "white", ORANGE, ORANGE)
    f.arrow(248, 120, 294, 120, ORANGE, 2.2)
    stage_box(f, 296, 98, 266, 44, "Rectifier + Bulk Reservoir Caps", "Stores steady ±15 V or +12 V DC energy", "white", ORANGE, ORANGE)
    f.arrow(562, 120, 610, 120, ORANGE, 2.2)
    stage_box(f, 612, 98, 148, 44, "Clean DC Rails", "Feeds both stages", "white", TEAL, TEAL)

    # Vertical power feed arrows down to signal row
    f.arrow(240, 152, 240, 174, ORANGE, 2.0)
    f.arrow(434, 152, 434, 174, ORANGE, 2.0)

    # Signal path row
    f.rect(26, 176, 748, 118, TINT_TEAL, "#9ecfd4", 10)
    f.text(42, 195, "Audio Signal Path (Small Voltage → Big Current → Speaker Cone)", TEAL, 10.6, "start", bold=True)

    stage_box(f, 42, 206, 110, 72, "Audio In", "0.1 V music\n(gentle µA)", "white", INK, INK)
    f.arrow(152, 242, 174, 242, TEAL, 2.2)
    stage_box(f, 176, 206, 142, 72, "1. Preamp Stage", "Boosts VOLTAGE\n0.1 V → ±10 V\n(tiny mA)", "white", INDIGO, INDIGO)
    f.arrow(318, 242, 340, 242, TEAL, 2.2)
    stage_box(f, 342, 206, 158, 72, "2. NPN + PNP Stage", "Boosts CURRENT 100×\nUnity voltage gain\n(drives amperes!)", "white", TEAL, TEAL)
    f.arrow(500, 242, 522, 242, TEAL, 2.2)
    stage_box(f, 524, 206, 134, 72, "3. Zero-DC Rule", "±V split rail, C_out,\nor BTL bridge\n(protects coil!)", "white", ORANGE, ORANGE)
    f.arrow(658, 242, 680, 242, TEAL, 2.2)

    # Speaker on far right inside signal card
    wire(f, [(682, 232), (696, 232)], TEAL, 2.0)
    wire(f, [(682, 252), (696, 252)], INK, 1.9)
    speaker(f, 696, 242, "8 Ω")

    banner(
        f, 310,
        "Golden Safety Rule:  Keep Steady DC on the 8 Ω Voice Coil Near 0.00 V (Use Split ±Rails, Coupling Cap, or BTL)!",
        "Even +4 V of accidental DC burns 2 W of silent heat into the voice coil and pushes the cone off-center.",
    )
    f.diagram("transistor-amp-power-architecture")


def _draw_transistor_amp_class_ab_thermal():
    f = Figure(
        "Class AB Diode-Biased Output Stage & Thermal Runaway Protection",
        "Left: ±15 V complementary NPN and PNP emitter followers biased by D1, D2 and 330 ohm resistors with 0.33 ohm emitter ballast resistors driving an 8 ohm speaker. Right: thermal runaway positive feedback loop versus thermally coupled heatsink stabilization.",
        412,
    )
    f.text(
        26, 56,
        "Two bias diodes hold QNA and QPA barely awake to erase Class B crossover steps — bolt them to the heatsink to prevent runaway!",
        MUTED, 11.4, "start",
    )

    # Left card: Complete Class AB schematic
    f.rect(26, 72, 412, 272, TINT_TEAL, "#9ecfd4", 10)
    f.text(232, 93, "1. ±15 V Class AB Push-Pull Stage", TEAL, 11.8, "middle", bold=True)
    f.text(232, 108, "D1 + D2 open the 1.3 V dead zone · REA1/2 stabilize idle current", MUTED, 8.6, "middle")

    # +15 V and -15 V rails
    rail(f, 152, 132, "+15 V (vcc)", ORANGE, up=True)
    wire(f, [(152, 132), (266, 132)], ORANGE, 2.0)
    jdot(f, 152, 132, ORANGE)

    rail(f, 152, 310, "−15 V (vee)", INDIGO, up=False)
    wire(f, [(152, 310), (266, 310)], INDIGO, 2.0)
    jdot(f, 152, 310, INDIGO)

    # Left bias string: RBIAS1 -> b_top -> D1 -> in -> D2 -> b_bot -> RBIAS2
    resistor_v(f, 152, 132, 178, "RBIAS1", "330 Ω", INK, "left")
    jdot(f, 152, 178, ORANGE)
    diode_v(f, 152, 178, 220, True, "D1", ORANGE, "left")
    jdot(f, 152, 220, TEAL)
    diode_v(f, 152, 220, 262, True, "D2", ORANGE, "left")
    jdot(f, 152, 262, INDIGO)
    resistor_v(f, 152, 262, 310, "RBIAS2", "330 Ω", INK, "left")

    # Input music feed to center of D1/D2
    pin_dot(f, 64, 220, TEAL)
    wire(f, [(64, 220), (152, 220)], TEAL, 2.0)
    f.text(64, 208, "In (music)", TEAL, 8.6, "middle", bold=True)

    # Top NPN QNA & bottom PNP QPA
    b_n, c_n, e_n = bjt(f, 258, 178, pnp=False, label="QNA (NPN)", color=TEAL)
    b_p, e_p, c_p = bjt(f, 258, 262, pnp=True, label="QPA (PNP)", color=INDIGO)
    wire(f, [(152, 178), b_n], ORANGE, 1.9)
    wire(f, [(152, 262), b_p], INDIGO, 1.9)
    wire(f, [(266, 132), c_n], ORANGE, 2.0)
    wire(f, [(266, 310), c_p], INDIGO, 2.0)

    # 0.33 Ohm ballast resistors meeting at out_ab (y=220)
    resistor_v(f, 266, e_n[1], 220, "", "", INK, "left")
    f.text(252, 209, "0.33 Ω", MUTED, 8.0, "end", bold=True)
    resistor_v(f, 266, 220, e_p[1], "", "", INK, "left")
    f.text(252, 237, "0.33 Ω", MUTED, 8.0, "end", bold=True)
    jdot(f, 266, 220, TEAL)

    # Output wire -> 8 Ohm speaker -> GND
    wire(f, [(266, 220), (354, 220), (354, 210)], TEAL, 2.2)
    f.text(318, 212, "out_ab", TEAL, 8.4, "middle", bold=True)
    speaker(f, 354, 220, "8 Ω")
    wire(f, [(354, 230), (354, 248)], INK, 1.9)
    gnd(f, 354, 248)

    # Right card: Thermal runaway vs stabilization
    f.rect(452, 72, 322, 272, TINT_DANGER, "#e2a3a3", 10)
    f.text(613, 93, "2. Thermal Runaway Loop (Why Heat Kills)", DANGER, 11.4, "middle", bold=True)
    f.text(613, 108, "Silicon V_be drops −2 mV per °C as output BJTs heat up!", MUTED, 8.4, "middle")

    steps = [
        (118, "1. Power BJT Heats Up (+50 °C)", "V_be turn-on voltage drops −100 mV!", "white", ORANGE, ORANGE),
        (170, "2. Cool Bias Diodes Over-Drive Bases", "Same 1.30 V bias pushes 10×–40× idle current!", "white", DANGER, DANGER),
        (222, "3. More Idle Current → Even More Heat", "Positive feedback loop → thermal runaway (POP!)", TINT_WARN, DANGER, DANGER),
    ]
    for sy, st, ss, bg, border, col in steps:
        stage_box(f, 468, sy, 290, 38, st, ss, bg, border, col)
    f.arrow(613, 156, 613, 169, DANGER, 2.0)
    f.arrow(613, 208, 613, 221, DANGER, 2.0)

    # Green cure box at bottom of right card
    stage_box(
        f, 468, 274, 290, 56,
        "The Cure: Thermal Tracking + Ballast",
        "Bolt D1/D2 (or V_be multiplier) to the SAME heatsink\nso bias voltage drops −2 mV/°C right alongside QNA/QPA!",
        TINT_TEAL, TEAL, TEAL,
    )

    banner(
        f, 358,
        "Result:  Class AB Cuts Crossover THD > 10× (3.9% → 0.14%) With Zero DC Offset on the 8 Ω Speaker!",
        "The 0.33 Ω emitter ballast resistors add local negative feedback so current stays gently bounded even when warm.",
    )
    f.diagram("transistor-amp-class-ab-thermal")


def _draw_decibels_gain_staging_comparison():
    f = Figure(
        "Why Order Matters: Bad Gain Staging (20 dB SNR) vs. Optimal (50 dB SNR)",
        "Top row shows 0 dB early gain followed by +40 dB late gain amplifying 1 mV of mid-chain noise to 100 mV for 20 dB SNR. Bottom row shows +30 dB early gain followed by +10 dB late gain delivering the same 1 V output with 30 dB better SNR.",
        388,
    )
    f.text(
        26, 56,
        "Both chains produce the EXACT same +1.000 V output volume — but boosting early towers over downstream hiss by +30 dB!",
        MUTED, 11.4, "start",
    )

    # Row 1: Case A (Bad)
    f.rect(26, 72, 748, 120, TINT_DANGER, "#e2a3a3", 10)
    f.text(42, 92, "CASE A — Bad Gain Staging: 0 dB Early + 40 dB Late (Noisy!)", DANGER, 11.0, "start", bold=True)

    stage_box(f, 42, 104, 102, 68, "Input", "+10.0 mV\nmusic", "white", INK, INK)
    f.arrow(144, 138, 168, 138, ORANGE, 2.0)
    stage_box(f, 170, 104, 130, 68, "Stage 1: ×1", "0 dB (starved!)\nOut = +10.0 mV", TINT_WARN, ORANGE, ORANGE)
    f.arrow(300, 138, 326, 138, ORANGE, 2.0)
    stage_box(f, 328, 104, 124, 68, "+1.0 mV Hiss", "Mid-chain noise\nSNR = 20 dB", "white", DANGER, DANGER)
    f.arrow(452, 138, 476, 138, DANGER, 2.0)
    stage_box(f, 478, 104, 130, 68, "Stage 2: ×100", "+40 dB (cranked!)\nBoosts hiss 100×!", TINT_WARN, DANGER, DANGER)
    f.arrow(608, 138, 632, 138, DANGER, 2.0)
    stage_box(f, 634, 104, 124, 68, "SNR = 20 dB", "Music: 1.000 V\nHiss: 100 mV!", "white", DANGER, DANGER)

    # Row 2: Case B (Optimal)
    f.rect(26, 206, 748, 120, TINT_TEAL, "#9ecfd4", 10)
    f.text(42, 226, "CASE B — Optimal Gain Staging: +30 dB Early + 10 dB Late (+30 dB Cleaner!)", TEAL, 11.0, "start", bold=True)

    stage_box(f, 42, 238, 102, 68, "Input", "+10.0 mV\nmusic", "white", INK, INK)
    f.arrow(144, 272, 168, 272, TEAL, 2.0)
    stage_box(f, 170, 238, 130, 68, "Stage 1: ×31.6", "+30 dB (healthy!)\nOut = +316 mV", "white", TEAL, TEAL)
    f.arrow(300, 272, 326, 272, TEAL, 2.0)
    stage_box(f, 328, 238, 124, 68, "+1.0 mV Hiss", "Same 1 mV noise!\nSNR = 50 dB", "white", INDIGO, INDIGO)
    f.arrow(452, 272, 476, 272, TEAL, 2.0)
    stage_box(f, 478, 238, 130, 68, "Stage 2: ×3.16", "+10 dB (gentle!)\nHiss only ×3.16", "white", TEAL, TEAL)
    f.arrow(608, 272, 632, 272, TEAL, 2.0)
    stage_box(f, 634, 238, 124, 68, "SNR = 50 dB", "Music: 1.000 V\nHiss: 3.16 mV!", "white", TEAL, TEAL)

    banner(
        f, 338,
        "Studio Gain-Staging Rule:  Apply Clean Gain Early (Quiet Preamp) — Without Clipping Peaks — So Later Hiss Stays Buried!",
        "Same +40 dB total gain, same 1.000 V output, same 1.0 mV mid-stage hiss — 31.6× (30.0 dB) less noise at the output!",
    )
    f.diagram("decibels-gain-staging-comparison")


def _draw_opamp_virtual_ground_mixer():
    f = Figure(
        "Op-Amp Virtual Ground: Inverting Seesaw & Zero-Bleed Summing Mixer",
        "Left: inverting op-amp holding its inverting node at 0.000 V virtual ground so 0.50 mA through 1 kOhm flows through 10 kOhm to produce -5.00 V. Right: two-channel summing mixer adding +0.10 mA and +0.05 mA through Rf = 10 kOhm for -1.50 V.",
        366,
    )
    f.text(
        26, 56,
        "With (+) tied to 0 V, negative feedback locks (−) at 0.000 V virtual ground — turning input voltages into isolated currents!",
        MUTED, 11.4, "start",
    )

    # Left card: Inverting amp
    f.rect(26, 72, 366, 224, TINT_TEAL, "#9ecfd4", 10)
    f.text(209, 93, "1. Inverting Amp (Virtual Ground Seesaw)", TEAL, 11.6, "middle", bold=True)
    f.text(209, 108, "Golden Rules: 0 mA into (−) pin · (−) stays locked at 0.000 V!", MUTED, 8.6, "middle")

    inv, non, out = _opamp_tri(f, 246, 210, "", TEAL)
    pin_dot(f, 52, inv[1], ORANGE)
    f.text(52, inv[1] - 13, "+0.50 V", ORANGE, 8.6, "middle", bold=True)
    resistor_h(f, 52, 168, inv[1], "R_in (1 kΩ)", "+0.50 mA →", ORANGE, -10)
    wire(f, [(168, inv[1]), inv], INK, 2.0)
    jdot(f, 168, inv[1], INDIGO)
    f.text(174, inv[1] - 13, "0.000 V", INDIGO, 8.4, "start", bold=True)

    # Feedback Rf above
    wire(f, [(168, inv[1]), (168, 138)], TEAL, 1.9)
    resistor_h(f, 168, 312, 138, "R_f (10 kΩ)", "+0.50 mA →", TEAL, -10)
    wire(f, [(312, 138), (312, out[1]), out], TEAL, 1.9)
    jdot(f, 312, out[1], TEAL)
    wire(f, [(312, out[1]), (344, out[1])], TEAL, 2.0)
    pin_dot(f, 344, out[1], TEAL)
    f.text(344, out[1] - 13, "−5.00 V!", TEAL, 8.8, "middle", bold=True)

    # (+) to GND
    wire(f, [non, (198, non[1]), (198, 246)], INK, 1.9)
    gnd(f, 198, 246)
    f.text(209, 284, "V_out = −(R_f / R_in) · V_in = −10 × 0.50 V = −5.00 V", TEAL, 8.6, "middle", bold=True)

    # Right card: 2-channel summing mixer
    f.rect(408, 72, 366, 224, TINT_SLATE, "#b7c7d1", 10)
    f.text(591, 93, "2. Zero-Bleed Studio Summing Mixer", INDIGO, 11.6, "middle", bold=True)
    f.text(591, 108, "Each channel sees 0.000 V ground → knobs never bleed!", MUTED, 8.6, "middle")

    inv2, non2, out2 = _opamp_tri(f, 626, 210, "", INDIGO)
    # Ch1 (+1.0 V -> 10k -> 0.10 mA) and Ch2 (+0.5 V -> 10k -> 0.05 mA)
    pin_dot(f, 434, 174, ORANGE)
    f.text(434, 162, "Ch1 +1.0 V", ORANGE, 8.2, "middle", bold=True)
    resistor_h(f, 434, 540, 174, "10 kΩ", "0.10 mA", ORANGE, -9)
    pin_dot(f, 434, 218, TEAL)
    f.text(434, 236, "Ch2 +0.5 V", TEAL, 8.2, "middle", bold=True)
    resistor_h(f, 434, 540, 218, "10 kΩ", "0.05 mA", TEAL, -9)

    wire(f, [(540, 174), (558, 174), (558, 218), (540, 218)], INK, 1.9)
    jdot(f, 558, inv2[1], INDIGO)
    wire(f, [(558, inv2[1]), inv2], INK, 2.0)

    # Feedback Rf above
    wire(f, [(558, inv2[1]), (558, 138)], INDIGO, 1.9)
    resistor_h(f, 558, 694, 138, "R_f (10 kΩ)", "0.15 mA total →", INDIGO, -10)
    wire(f, [(694, 138), (694, out2[1]), out2], INDIGO, 1.9)
    jdot(f, 694, out2[1], INDIGO)
    wire(f, [(694, out2[1]), (728, out2[1])], INDIGO, 2.0)
    pin_dot(f, 728, out2[1], INDIGO)
    f.text(728, out2[1] - 13, "−1.50 V!", INDIGO, 8.8, "middle", bold=True)

    # (+) to GND
    wire(f, [non2, (582, non2[1]), (582, 246)], INK, 1.9)
    gnd(f, 582, 246)
    f.text(591, 284, "I_total = 0.10 + 0.05 = 0.15 mA  →  −0.15 mA × 10 kΩ = −1.50 V", INDIGO, 8.4, "middle", bold=True)

    banner(
        f, 310,
        "Why Console Mixers Never Cross-Talk:  Every Channel Feeds the Same Immovable 0.000 V Virtual-Ground Node!",
        "Add 2, 8, or 32 channels — turning one channel up or muting it cannot push voltage back into its neighbors.",
    )
    f.diagram("opamp-virtual-ground-mixer")


def _draw_audio_cmrr_diff_amp():
    f = Figure(
        "Balanced XLR Differential Receiver: Why Resistor Matching Controls Hum Rejection (CMRR)",
        "Schematic of a unity-gain op-amp difference amplifier using four 10 kOhm resistors R1 through R4 driven by +1.000 V common-mode hum, comparing 0.1% precision matching against 5% mismatch.",
        356,
    )
    f.text(
        26, 56,
        "Equal hum arrives on both R1 and R3 — the op-amp subtracts them to 0.000 V ONLY when R2/R1 matches R4/R3!",
        MUTED, 11.4, "start",
    )

    f.rect(26, 72, 474, 216, TINT_TEAL, "#9ecfd4", 10)
    f.text(263, 93, "Unity-Gain Balanced Receiver (R1 = R2 = R3 = R4 = 10 kΩ)", TEAL, 11.4, "middle", bold=True)

    # Common-mode hum input splitting to R1 (top) and R3 (bottom)
    pin_dot(f, 70, 206, ORANGE)
    f.text(70, 186, "V_HUM", ORANGE, 8.8, "middle", bold=True)
    f.text(70, 198, "+1.000 V", ORANGE, 8.4, "middle", bold=True)
    wire(f, [(70, 206), (112, 206)], ORANGE, 2.0)
    jdot(f, 112, 206, ORANGE)

    inv, non, out = _opamp_tri(f, 326, 206, "Op-Amp", TEAL)

    # Top branch: R1 -> inv_n -> R2 -> bal_out
    wire(f, [(112, 206), (112, inv[1])], ORANGE, 2.0)
    resistor_h(f, 112, 236, inv[1], "R1 = 10 kΩ", "", INK, -10)
    wire(f, [(236, inv[1]), inv], INK, 2.0)
    jdot(f, 236, inv[1], INDIGO)
    wire(f, [(236, inv[1]), (236, 132)], TEAL, 1.9)
    resistor_h(f, 236, 404, 132, "R2 = 10 kΩ", "", TEAL, -10)
    wire(f, [(404, 132), (404, out[1]), out], TEAL, 1.9)
    jdot(f, 404, out[1], TEAL)
    wire(f, [(404, out[1]), (446, out[1])], TEAL, 2.2)
    pin_dot(f, 446, out[1], TEAL)
    f.text(446, out[1] - 13, "bal_out", TEAL, 9.0, "middle", bold=True)

    # Bottom branch: R3 -> noninv_n -> R4 -> GND
    wire(f, [(112, 206), (112, non[1])], ORANGE, 2.0)
    resistor_h(f, 112, 236, non[1], "R3 = 10 kΩ", "", INK, 16)
    wire(f, [(236, non[1]), non], INK, 2.0)
    jdot(f, 236, non[1], INDIGO)
    resistor_v(f, 236, non[1], 266, "R4", "10 kΩ (±tol)", ORANGE, "left")
    gnd(f, 236, 266)

    # Right summary card comparing tolerances
    f.rect(516, 72, 258, 216, TINT_SLATE, "#b7c7d1", 10)
    f.text(645, 93, "SPICE CMRR vs. R4 Tolerance", INDIGO, 11.4, "middle", bold=True)
    f.text(645, 108, "With +1.000 V hum on both pins:", MUTED, 8.6, "middle")

    rows = [
        (124, "5% Carbon (10.5 kΩ)", "24.4 mV hum leak → 32 dB", TINT_DANGER, DANGER),
        (178, "1% Metal Film (10.1 kΩ)", "4.98 mV hum leak → 46 dB", TINT_WARN, ORANGE),
        (232, "0.1% Matched (10.01 kΩ)", "0.50 mV hum leak → 66 dB!", TINT_TEAL, TEAL),
    ]
    for ry, t1, t2, bg, col in rows:
        stage_box(f, 530, ry, 230, 44, t1, t2, bg, col, col)

    banner(
        f, 302,
        "CMRR Formula:  20·log10(1 / (0.5 · ΔR/R))   ·   10× Tighter Resistor Tolerance Gives +20 dB Better Hum Rejection!",
        "Use 0.1% matched resistor arrays (or integrated INA163/THAT1240 receivers) for > 66–90 dB studio hum rejection.",
    )
    f.diagram("audio-cmrr-diff-amp")


def _draw_hybrid_tube_transistor_diagram():
    f = Figure(
        "Hybrid Amplifier Architecture: ECC83 Tube Warmth + Solid-State Speaker Muscle",
        "Signal chain of a hybrid guitar and HiFi amplifier pairing a +250 V ECC83 triode preamp, 1 uF DC-blocking capacitor, 470 kOhm JFET buffer, and ±15 V complementary NPN/PNP output stage driving an 8 ohm speaker with zero output transformer.",
        336,
    )
    f.text(
        26, 56,
        "Get creamy tube H2 harmonics up front and tight, lightweight solid-state bass damping at the speaker — with zero heavy iron!",
        MUTED, 11.4, "start",
    )

    # Top main chain card
    f.rect(26, 72, 748, 194, TINT_SLATE, "#b7c7d1", 10)
    f.text(42, 92, "Left-to-Right Hybrid Signal Flow (High-Voltage Tube Preamp → Low-Voltage Solid-State Power)", INK, 10.6, "start", bold=True)

    # Stage 1: Guitar -> ECC83 Tube Preamp
    stage_box(f, 40, 108, 102, 72, "Guitar In", "0.12 Vpk\n(1 kHz)", "white", INK, INK)
    f.arrow(142, 144, 162, 144, ORANGE, 2.0)
    stage_box(f, 164, 108, 134, 72, "ECC83 Tube", "+250 V B+\nWarm H2 glow!\n(Z_out ≈ 38 kΩ)", TINT_ORANGE, ORANGE, ORANGE)

    # Coupling cap symbol between Tube and JFET
    cap_h(f, 298, 356, 144, "Cc 1 µF", "blocks DC!", TEAL, -14)

    # Stage 2: JFET Buffer
    stage_box(f, 356, 108, 118, 72, "JFET Buffer", "470 kΩ input!\nProtects tube\nfrom loading", TINT_TEAL, TEAL, TEAL)
    f.arrow(474, 144, 494, 144, TEAL, 2.0)

    # Stage 3: Class AB Solid-State Power Stage
    stage_box(f, 496, 108, 168, 72, "Class AB BJT Output", "4 Bias Diodes + Drivers\nNPN/PNP + 0.33 Ω\n±15 V Split Rail", "white", INDIGO, INDIGO)
    f.arrow(664, 144, 684, 144, INDIGO, 2.0)

    # Speaker
    wire(f, [(686, 134), (700, 134)], INDIGO, 2.0)
    wire(f, [(686, 154), (700, 154)], INK, 1.9)
    speaker(f, 700, 144, "8 Ω")

    # Domain highlight bars beneath stages
    f.rect(164, 198, 134, 52, TINT_ORANGE, "#e7bfa9", 7)
    f.text(231, 217, "Tube Character Zone", ORANGE, 9.2, "middle", bold=True)
    f.text(231, 232, "Soft asymmetric clip", MUTED, 8.2, "middle")
    f.text(231, 244, "Rich warm H2 tone", MUTED, 8.2, "middle")

    f.rect(356, 198, 308, 52, TINT_TEAL, "#9ecfd4", 7)
    f.text(510, 217, "Solid-State Muscle Zone (Zero Output Transformer!)", TEAL, 9.2, "middle", bold=True)
    f.text(510, 232, "High damping factor · Flat 20 Hz–20 kHz · Lightweight ±15 V rails", MUTED, 8.2, "middle")
    f.text(510, 244, "Optional 1–2 Ω series resistor restores tube-like speaker bloom", MUTED, 8.2, "middle")

    banner(
        f, 282,
        "Best of Both Worlds:  1 µF Coupling Cap + 470 kΩ JFET Buffer Safely Bridge a +250 V Tube into a ±15 V Transistor Stage!",
        "Without the high-Z buffer, a low-impedance power stage would heavily load the ECC83 plate and collapse its gain.",
    )
    f.diagram("transistor-vs-tube-hybrid-amp")


def draw():
    _draw_transistor_amp_power_architecture()
    _draw_transistor_amp_class_ab_thermal()
    _draw_decibels_gain_staging_comparison()
    _draw_opamp_virtual_ground_mixer()
    _draw_audio_cmrr_diff_amp()
    _draw_hybrid_tube_transistor_diagram()


if __name__ == "__main__":
    draw()
