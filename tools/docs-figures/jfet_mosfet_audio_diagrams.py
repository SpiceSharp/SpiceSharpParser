"""Color-coded schematic diagrams for the JFET & MOSFET Audio Circuits guide."""
from plotting import Figure, GRID, INK, MUTED, ORANGE, TEAL
from schematic_primitives import (
    TINT_ORANGE, TINT_SLATE, TINT_TEAL,
    banner, cap_h, cap_v, gnd, jdot, jfet, mosfet, pin_dot, rail,
    resistor_h, resistor_v, speaker, stage_box, triode, wire,
)


def _card(f, x, y, w, h, title, sub, fill, stroke, title_col):
    f.rect(x, y, w, h, fill, stroke, 10)
    f.text(x + 12, y + 19, title, title_col, 11.2, "start", bold=True)
    f.text(x + 12, y + 33, sub, MUTED, 8.3, "start")


def _draw_fetzer_card(f):
    _card(
        f, 26, 68, 366, 194,
        "1. JFET Common-Source / Fetzer Valve (9 V)",
        "J201 · 1 MΩ gate · ~16× gain · H2 3.82% / H3 0.02%",
        TINT_TEAL, "#9ecfd4", TEAL,
    )

    rail(f, 222, 128, "+9 V", ORANGE)
    resistor_v(f, 222, 128, 160, "RD", "22 kΩ", ORANGE, "right")
    jdot(f, 222, 160)
    gate, drain, source = jfet(f, 214, 182, "", INK)
    wire(f, [(222, 160), drain], INK, 1.9)

    pin_dot(f, 44, 186, INK)
    f.text(37, 190, "In", INK, 9.2, "end", bold=True)
    cap_h(f, 44, 110, 186, "Cin", "100 nF", TEAL)
    wire(f, [(110, 186), gate], INK, 1.9)
    jdot(f, 138, 186)
    resistor_v(f, 138, 186, 238, "RG", "1 MΩ", INK, "left")
    gnd(f, 138, 238)

    resistor_v(f, 222, 204, 238, "RS", "2.5 kΩ", INK, "left")
    wire(f, [(222, 204), (262, 204)], INK, 1.9)
    jdot(f, 222, 204)
    cap_v(f, 262, 204, 238, "CS", "1 µF", TEAL, "right")
    wire(f, [(222, 238), (262, 238)], INK, 1.9)
    gnd(f, 222, 238)

    cap_h(f, 222, 316, 160, "Cout", "100 nF", TEAL)
    pin_dot(f, 316, 160, TEAL)
    f.text(324, 164, "Out", TEAL, 9.2, "start", bold=True)
    f.text(324, 177, "1 MΩ load", MUTED, 7.8, "start")

    f.text(308, 214, "V_D 3.89 V", MUTED, 7.6, "start")
    f.text(308, 227, "I_D 0.23 mA", MUTED, 7.6, "start")
    f.text(308, 240, "Square-law → H2", TEAL, 7.6, "start", True)


def _draw_high_z_card(f):
    _card(
        f, 408, 68, 366, 194,
        "2. High-Z JFET Input Buffer (Guitar / Piezo)",
        "Gate current ≈ 0; R_G sets Z_in ≈ 1 MΩ",
        TINT_ORANGE, "#e7bfa9", ORANGE,
    )

    stage_box(f, 440, 132, 100, 48, "Pickup / Piezo", "R_s = 10 kΩ\nor C_s = 10 nF", "white", ORANGE, ORANGE)
    f.arrow(544, 156, 562, 156, ORANGE, 2.0)
    cap_h(f, 562, 614, 156, "Cin", "10 µF", TEAL)
    wire(f, [(614, 156), (672, 156)], INK, 1.9)
    jdot(f, 638, 156)
    resistor_v(f, 638, 156, 238, "RG", "1 MΩ", INK, "left")
    gnd(f, 638, 238)

    rail(f, 698, 128, "+12 V", ORANGE)
    jfet_gate, jfet_drain, jfet_source = jfet(f, 690, 152, "2N5457", INK)
    wire(f, [(698, 128), jfet_drain], INK, 1.9)
    wire(f, [(672, 156), jfet_gate], INK, 1.9)
    resistor_v(f, 698, 174, 234, "RS", "2.2 kΩ", INK, "right")
    gnd(f, 698, 234)
    jdot(f, 698, 180)
    wire(f, [(698, 180), (730, 180)], TEAL, 2.0)
    pin_dot(f, 730, 180, TEAL)
    f.text(738, 184, "Out", TEAL, 9.2, "start", bold=True)
    f.text(738, 197, "≈ 0.99×", MUTED, 7.8, "start")

    f.text(448, 204, "Z_in ≈ RG = 1 MΩ", TEAL, 8.5, "start", True)
    f.text(448, 218, "Gate current ≈ 0 keeps 0.990×", MUTED, 7.9, "start")
    f.text(448, 231, "of a 10 kΩ guitar pickup;", MUTED, 7.9, "start")
    f.text(448, 244, "a 15 kΩ BJT divider drops to 0.596×.", MUTED, 7.9, "start")


def _draw_follower_card(f):
    _card(
        f, 26, 272, 366, 220,
        "3. JFET Source Follower vs. Tube Cathode Follower",
        "Both: gain ≈ 1, 0°, high Z_in; Z_out ≈ 1 / g_m",
        TINT_SLATE, GRID, INK,
    )

    # Left: JFET source follower (2 MΩ / 2 MΩ gate divider, 4.7 kΩ source resistor)
    wire(f, [(74, 334), (128, 334)], ORANGE, 2.0)
    rail(f, 101, 334, "+24 V", ORANGE)
    jdot(f, 74, 334)
    jdot(f, 128, 334)
    wire(f, [(128, 334), (128, 354)], ORANGE, 2.0)
    jgate, jdrain, jsource = jfet(f, 120, 376, "2N5457", INK)
    resistor_v(f, 74, 334, 380, "2 MΩ", "", INK, "left")
    jdot(f, 74, 380)
    wire(f, [(74, 380), jgate], INK, 1.9)
    resistor_v(f, 74, 380, 460, "2 MΩ", "", INK, "left")
    pin_dot(f, 46, 380, INK)
    f.text(39, 384, "In", INK, 9.0, "end", bold=True)
    wire(f, [(46, 380), (74, 380)], INK, 1.9)
    resistor_v(f, 128, 408, 460, "4.7 kΩ", "", INK, "right")
    wire(f, [(128, 398), (128, 408)], INK, 1.9)
    wire(f, [(74, 460), (128, 460)], INK, 1.9)
    gnd(f, 101, 460)
    jdot(f, 128, 402)
    wire(f, [(128, 402), (160, 402)], TEAL, 2.0)
    pin_dot(f, 160, 402, TEAL)
    f.text(168, 406, "Out", TEAL, 9.0, "start", bold=True)
    f.text(168, 419, "0.945 → 0.665", MUTED, 7.6, "start")

    f.text(144, 342, "Z_out ≈ 252 Ω", TEAL, 8.2, "start", True)
    f.text(144, 354, "I_D = 2.6 mA", MUTED, 7.6, "start")

    # Right: ECC88 cathode follower (bootstrapped 470 kΩ grid, 220 Ω + 10 kΩ cathode)
    rail(f, 300, 334, "+220 V", ORANGE)
    wire(f, [(300, 334), (300, 342)], ORANGE, 2.0)
    tgrid, tplate, tcathode = triode(f, 300, 366, "ECC88", INK)
    pin_dot(f, 236, 366, INK)
    f.text(229, 370, "In", INK, 9.0, "end", bold=True)
    wire(f, [(236, 366), tgrid], INK, 1.9)
    jdot(f, 250, 366)
    resistor_v(f, 250, 366, 430, "RG", "470 kΩ", INK, "left")
    # Output tap cleanly ABOVE RK1!
    jdot(f, 300, 394)
    wire(f, [(300, 390), (300, 398)], INK, 1.9)
    wire(f, [(300, 394), (334, 394)], TEAL, 2.0)
    pin_dot(f, 334, 394, TEAL)
    f.text(342, 397, "Out", TEAL, 9.0, "start", bold=True)
    f.text(386, 410, "0.958→0.816", MUTED, 7.4, "end")
    resistor_v(f, 300, 398, 430, "RK1", "220 Ω", INK, "right")
    jdot(f, 300, 430)
    wire(f, [(250, 430), (300, 430)], INK, 1.9)
    resistor_v(f, 300, 430, 464, "RK2", "10 kΩ", INK, "right")
    gnd(f, 300, 464)

    f.text(322, 342, "Z_out ≈ 104 Ω", ORANGE, 8.2, "start", True)
    f.text(322, 354, "I_K = 10.7 mA", MUTED, 7.6, "start")


def _draw_power_card(f):
    _card(
        f, 408, 272, 366, 220,
        "4. Power MOSFET Class AB Output Stage (±20 V, 8 Ω)",
        "98 mA idle · gate current = 0 · 8.84 W · 0.54% THD",
        TINT_TEAL, "#9ecfd4", TEAL,
    )

    stage_box(f, 420, 354, 78, 56, "Gate drive", "±14 Vpk\n±3.05 V bias", "white", ORANGE, ORANGE)
    # Two distinct Class AB gate bias rails (+3.05 V to NMOS, -3.05 V to PMOS)
    wire(f, [(498, 366), (514, 366), (514, 354), (538, 354)], ORANGE, 1.9)
    f.text(512, 347, "+3.05 V", ORANGE, 7.4, "middle", bold=True)
    wire(f, [(498, 398), (514, 398), (514, 438), (538, 438)], ORANGE, 1.9)
    f.text(509, 421, "−3.05 V", ORANGE, 7.4, "end", bold=True)

    rail(f, 564, 330, "+20 V", ORANGE)
    nmos_gate, nmos_drain, nmos_source = mosfet(f, 556, 354, False, "NMOS", INK)
    wire(f, [(564, 330), nmos_drain], INK, 1.9)

    pmos_gate, pmos_source, pmos_drain = mosfet(f, 556, 438, True, "PMOS", INK)
    wire(f, [pmos_drain, (564, 464)], INK, 1.9)
    rail(f, 564, 464, "−20 V", ORANGE, up=False)

    # Individual 0.22 Ohm source ballast resistors meeting at Out (y=396)
    resistor_v(f, 564, nmos_source[1], 396, "", "", INK, "right")
    f.text(576, 388, "0.22 Ω", MUTED, 7.4, "start", bold=True)
    resistor_v(f, 564, 396, pmos_source[1], "", "", INK, "right")
    f.text(576, 411, "0.22 Ω", MUTED, 7.4, "start", bold=True)
    jdot(f, 564, 396, TEAL)

    wire(f, [(564, 396), (656, 396), (656, 386)], TEAL, 2.2)
    f.text(628, 388, "Out", TEAL, 9.0, "middle", bold=True)
    speaker(f, 656, 396, "8 Ω")
    wire(f, [(656, 406), (656, 418)], INK, 1.9)
    gnd(f, 656, 418)

    f.text(620, 448, "Gate current = 0 (DC)", TEAL, 8.1, "start", True)
    f.text(620, 461, "AB: 98 mA · 8.84 W · 0.54%", INK, 7.8, "start")
    f.text(620, 474, "η ≈ 46% · Class B 13.8% THD", MUTED, 7.7, "start")
    f.text(420, 434, "Class A: 1.2 A idle", MUTED, 7.6, "start")
    f.text(420, 447, "→ 1.83 W · 0.48% THD", MUTED, 7.6, "start")
    f.text(420, 460, "→ efficiency ≈ 8%", MUTED, 7.6, "start")


def _draw_jfet_mosfet_audio_diagram():
    f = Figure(
        "Inside JFET & MOSFET Audio Circuits: High-Z Input, Buffer & Power Stage",
        "Four cards: a 9 V J201 Fetzer-style common-source stage; a 1 MOhm JFET input buffer for guitar and piezo pickups; a 2N5457 source follower compared with an ECC88 cathode follower; and a complementary Class AB power MOSFET output stage with zero gate current.",
        560,
    )
    f.text(
        26, 56,
        "JFETs bring 1 MΩ inputs and square-law H2 warmth; power MOSFETs add zero gate current and stable Class AB output.",
        MUTED, 10.3, "start",
    )
    _draw_fetzer_card(f)
    _draw_high_z_card(f)
    _draw_follower_card(f)
    _draw_power_card(f)
    banner(
        f, 504,
        "Solid-State Bridge:  JFET 1 MΩ+ in  ·  Unity buffer ≈ 1/g_m  ·  Power MOSFET AB = 0 gate current, 8.84 W into 8 Ω",
        "JFET square law favors even H2; push-pull cancels H2; lateral MOSFETs self-limit thermally, while BJTs need emitter ballast and bias tracking.",
    )
    f.diagram("jfet-mosfet-audio")


def draw():
    _draw_jfet_mosfet_audio_diagram()


if __name__ == "__main__":
    draw()
