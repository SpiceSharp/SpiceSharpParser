"""Four-card vector diagram for Heat in Tube & Transistor Audio Circuits."""
from plotting import Figure, INK, MUTED, ORANGE, TEAL
from schematic_primitives import (
    DANGER,
    INDIGO,
    TINT_DANGER,
    TINT_ORANGE,
    TINT_SLATE,
    TINT_TEAL,
    TINT_WARN,
    banner,
    bjt,
    diode_v,
    gnd,
    jdot,
    rail,
    resistor_h,
    resistor_v,
    stage_box,
    wire,
)


def _card(f, x, y, w, h, title, sub, fill, stroke, accent):
    f.rect(x, y, w, h, fill, stroke, 10)
    f.text(x + 12, y + 18, title, accent, 10.6, "start", bold=True)
    f.text(x + 12, y + 32, sub, MUTED, 8.2, "start")


def _draw_thermal_stack_card(f):
    _card(
        f, 26, 68, 366, 200,
        "1. Ohm's Law of Heat: Silicon Stack vs. Vacuum Tube",
        "T_J = T_A + P × (R_θJC + R_θCS + R_θSA)  ·  Tubes radiate via glass",
        TINT_TEAL, "#9ecfd4", TEAL,
    )

    # Top row: Silicon thermal resistor chain (left -> right)
    f.rect(38, 114, 52, 30, TINT_DANGER, "#e2a29d", 6)
    f.text(64, 128, "Die T_J", DANGER, 8.2, "middle", True)
    f.text(64, 139, "15 W", MUTED, 7.4, "middle")

    resistor_h(f, 90, 152, 129, "R_θJC", "1.2", INK, -11)
    resistor_h(f, 152, 218, 129, "R_θCS", "0.3 paste", ORANGE, -11)
    resistor_h(f, 218, 286, 129, "R_θSA", "1.5 fin", TEAL, -11)

    f.rect(286, 114, 92, 30, "white", "#9ecfd4", 6)
    f.text(332, 127, "Room Air T_A", INK, 8.1, "middle", True)
    f.text(332, 139, "25 °C → T_J 70 °C", TEAL, 7.3, "middle", True)

    # Dry mica fault warning bar
    f.rect(38, 160, 340, 22, TINT_WARN, "#e7bfa9", 5)
    f.text(208, 174, "Dry mica (2.8 °C/W) + small fin (4.5 °C/W) → T_J = 151.7 °C (> 150 °C limit!)", DANGER, 7.5, "middle", True)

    # Bottom row: Vacuum tube radiative cooling comparison
    f.rect(38, 194, 108, 60, "white", "#c2d4e0", 8)
    f.text(92, 210, "EL84 Vacuum Tube", ORANGE, 8.3, "middle", True)
    f.text(92, 224, "Plate: 10.4 W (IR)", INK, 7.6, "middle")
    f.text(92, 236, "Screen: 1.2 W", INK, 7.6, "middle")
    f.text(92, 248, "Heater: 4.8 W (6.3 V)", MUTED, 7.4, "middle")

    wire(f, [(146, 224), (178, 224)], ORANGE, 2.0, "4 3")
    f.text(162, 216, "IR", ORANGE, 7.5, "middle", True)

    f.rect(178, 194, 200, 60, TINT_ORANGE, "#e7bfa9", 8)
    f.text(278, 210, "No Heatsink — Radiates via Glass", ORANGE, 8.3, "middle", True)
    f.text(278, 224, "Bulb runs 200–250 °C normally (16.3 W)", INK, 7.6, "middle")
    f.text(278, 237, "Needs chimney airflow to keep nearby", MUTED, 7.4, "middle")
    f.text(278, 249, "electrolytic filter caps below 65 °C!", MUTED, 7.4, "middle")


def _draw_class_heat_card(f):
    _card(
        f, 408, 68, 366, 200,
        "2. Where Heat Happens: Class A vs. Class AB",
        "P_heat = P_supply − P_speaker  ·  Class AB peaks at ~40% power",
        TINT_ORANGE, "#e7bfa9", ORANGE,
    )

    # Class A block flow
    f.text(422, 118, "Class A (±15 V, 1.5 A)", ORANGE, 8.5, "start", True)
    stage_box(f, 422, 126, 94, 42, "Silence (0 W out)", "43.2 W HEAT!", TINT_DANGER, DANGER, DANGER)
    wire(f, [(516, 147), (546, 147)], ORANGE, 2.0)
    stage_box(f, 546, 126, 98, 42, "Loud (9.8 W spk)", "33.8 W heat", TINT_WARN, ORANGE, ORANGE)
    f.text(656, 142, "Cools down", TEAL, 8.2, "start", True)
    f.text(656, 155, "as music plays!", MUTED, 7.6, "start")

    # Class AB block flow
    f.text(422, 189, "Class AB (±20 V, 8 Ω)", TEAL, 8.5, "start", True)
    stage_box(f, 422, 197, 86, 44, "Idle (0 W)", "2.9 W cool", TINT_TEAL, TEAL, TEAL)
    wire(f, [(508, 219), (528, 219)], TEAL, 1.9)
    stage_box(f, 528, 197, 110, 44, "64% Swing (9 W)", "10.1 W PEAK!", TINT_DANGER, DANGER, DANGER)
    wire(f, [(638, 219), (658, 219)], TEAL, 1.9)
    stage_box(f, 658, 197, 102, 44, "Full (16.6 W)", "9.4 W cooler", "white", TEAL, INK)

    f.text(422, 257, "Formula: P_heat,max ≈ 0.203 × V_CC² / R_L  (halving 8 Ω → 4 Ω doubles heat!)", INK, 7.5, "start", True)


def _draw_runaway_card(f):
    _card(
        f, 26, 282, 366, 206,
        "3. Stopping BJT Thermal Runaway (Tracking + Ballast)",
        "Fixed V_BE climbs ×35 (25→125 °C); tracked + 0.33 Ω holds ×1.08",
        TINT_SLATE, "#c2d4e0", INDIGO,
    )

    # Left: Runaway feedback loop box
    f.rect(38, 326, 134, 146, TINT_DANGER, "#e2a29d", 8)
    f.text(105, 343, "Fixed-V_BE Trap", DANGER, 8.6, "middle", True)
    f.text(105, 362, "1. Temp rises +ΔT", INK, 7.8, "middle")
    f.text(105, 378, "↓  V_BE drops −2 mV/°C", DANGER, 7.4, "middle", True)
    f.text(105, 394, "2. Collector I_C surges", INK, 7.8, "middle")
    f.text(105, 410, "↓  P = V_CE × I_C jumps", DANGER, 7.4, "middle", True)
    f.text(105, 426, "3. Even hotter!", INK, 7.8, "middle")
    f.text(105, 447, "21.6 mA → 762 mA", DANGER, 8.2, "middle", True)
    f.text(105, 461, "(×35.2 runaway!)", MUTED, 7.4, "middle")

    # Right: Stabilized schematic with thermal coupling on shared heatsink
    rail(f, 288, 338, "+20 V", ORANGE)
    wire(f, [(224, 338), (288, 338)], ORANGE, 1.9)
    jdot(f, 288, 338, ORANGE)
    resistor_v(f, 224, 338, 368, "R_B", "330 Ω", INK, "left")
    wire(f, [(224, 368), (224, 380)], INK, 1.9)
    jdot(f, 224, 380)
    diode_v(f, 224, 380, 418, True, "D_trk", TEAL, "left")
    wire(f, [(224, 418), (224, 434)], INK, 1.9)
    gnd(f, 224, 434)

    wire(f, [(224, 380), (272, 380)], TEAL, 1.9)
    b, c, e = bjt(f, 284, 380, False, "Q_out", INK)
    wire(f, [(288, 338), c], INK, 1.9)
    wire(f, [e, (288, 418)], INK, 1.9)
    resistor_v(f, 288, 418, 450, "R_E", "0.33 Ω", TEAL, "right")
    gnd(f, 288, 450)

    # Clean heatsink coupling frame enclosing D_trk and Q_out without touching any text
    f.rect(180, 370, 178, 46, "none", TEAL, 6)
    f.text(358, 363, "Same Heatsink", TEAL, 7.6, "end", True)
    f.text(288, 475, "115 → 124 mA (×1.08) · MOSFET −26%", TEAL, 7.6, "middle", True)


def _draw_limits_card(f):
    _card(
        f, 408, 282, 366, 206,
        "4. Two Failure Modes: Silicon Die vs. Tube Red-Plating",
        "Silicon fails silently past 150 °C; tubes glow cherry-red past P_a,max",
        TINT_TEAL, "#9ecfd4", TEAL,
    )

    # Left meter bar: Silicon Junction Temperature
    f.text(476, 334, "Silicon BJT / MOSFET", INK, 8.6, "middle", True)
    f.rect(448, 344, 56, 34, TINT_DANGER, DANGER, 4)
    f.text(476, 364, "150 °C", DANGER, 8.2, "middle", True)
    f.rect(448, 378, 56, 36, TINT_WARN, ORANGE, 4)
    f.text(476, 399, "110 °C", ORANGE, 8.2, "middle", True)
    f.rect(448, 414, 56, 46, TINT_TEAL, TEAL, 4)
    f.text(476, 440, "70 °C", TEAL, 8.2, "middle", True)
    f.text(512, 362, "Dead (silent)", DANGER, 7.6, "start", True)
    f.text(512, 398, "Audio target", ORANGE, 7.6, "start", True)
    f.text(512, 439, "Healthy fin", TEAL, 7.6, "start", True)

    # Right meter bar: EL84 Tube Anode Power
    f.text(650, 334, "EL84 Anode (P_max = 12 W)", INK, 8.6, "middle", True)
    f.rect(612, 344, 62, 34, TINT_DANGER, DANGER, 4)
    f.text(643, 364, "19.0 W", DANGER, 8.2, "middle", True)
    f.rect(612, 378, 62, 36, TINT_WARN, ORANGE, 4)
    f.text(643, 399, "12.0 W", ORANGE, 8.2, "middle", True)
    f.rect(612, 414, 62, 46, TINT_TEAL, TEAL, 4)
    f.text(643, 440, "10.4 W", TEAL, 8.2, "middle", True)
    f.text(682, 358, "RED-PLATE!", DANGER, 7.6, "start", True)
    f.text(682, 370, "(+10 V leak)", MUTED, 7.1, "start")
    f.text(682, 398, "100% limit", ORANGE, 7.6, "start", True)
    f.text(682, 439, "86% Class A", TEAL, 7.6, "start", True)

    f.text(591, 476, "Rule: bias tubes ≤ 70% (AB) / ≤ 90% (A) · keep silicon T_J ≤ 110 °C", INK, 7.7, "middle", True)


def draw():
    f = Figure(
        "Heat in Tube & Transistor Audio Circuits: Dissipation, Heatsinks & Runaway",
        "Four cards showing thermal Ohm's law for a transistor on a heatsink beside a radiating vacuum tube, Class A vs Class AB heat vs volume, BJT thermal runaway vs diode-tracked emitter ballast stability, and silicon 150 C junction limits vs EL84 red-plating.",
        560,
    )
    f.text(
        26, 55,
        "Every supply watt that misses the speaker becomes heat: size heatsinks for Class AB's 40% hump, track BJT V_BE, and guard tube anodes.",
        MUTED, 10.2, "start",
    )
    _draw_thermal_stack_card(f)
    _draw_class_heat_card(f)
    _draw_runaway_card(f)
    _draw_limits_card(f)
    banner(
        f, 502,
        "Thermal Engineering Summary:  T_J = T_A + P·R_θJA  ·  Class AB peaks @ 64% swing  ·  4 Ω = 2× heat",
        "Good paste + vertical fins keep silicon cool; heatsink-mounted V_BE tracking stops BJT runaway; check tube bias & leaky coupling caps.",
    )
    f.diagram("audio-thermal-heat-management")


if __name__ == "__main__":
    draw()
