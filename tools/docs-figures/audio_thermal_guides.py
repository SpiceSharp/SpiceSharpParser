"""Four-panel SPICE-verified plot for Heat in Tube & Transistor Audio Circuits."""
import math

from analog_audio_guides import _Panel
from plotting import Figure, INK, MUTED, ORANGE, TEAL
from schematic_primitives import DANGER, INDIGO, TINT_DANGER, TINT_TEAL, TINT_WARN


def _halo_text(f, x, y, text, color, size=8.0, anchor="start", bold=False):
    f.text(x, y, text, color, size, anchor, bold)


def _draw_class_ab_hump(f):
    p = _Panel(
        f, (72, 128, 372, 276), (0.0, 20.0), (0.0, 26.0),
        [0, 5, 10, 15, 20], [0, 6, 12, 18, 24],
        "1. Class AB '40% Volume' Heat Trap (±20 V)",
        "Output-stage heat P_heat (W) vs. sine drive V_pk",
        "Input drive amplitude V_pk (V)",
    )
    p.draw_grid()

    # Exact Class AB theoretical + SPICE-anchored curves for 8 Ohm and 4 Ohm on +/-20 V
    # Push-pull DC power = (2*Vcc*V_eff)/(pi*RL), load power = V_eff^2/(2*RL), plus idle floor 2.88 W
    vcc = 20.0
    for rl, col, dash, k_eff in [(8.0, TEAL, "", 0.945), (4.0, ORANGE, "", 0.905)]:
        pts = []
        for i in range(101):
            vpk = 18.5 * i / 100.0
            v_eff = vpk * k_eff
            p_spk = (v_eff ** 2) / (2.0 * rl)
            p_active = (2.0 * vcc * v_eff) / (math.pi * rl)
            p_sup = math.sqrt(2.88 ** 2 + p_active ** 2)
            p_heat = p_sup - p_spk
            pts.append((vpk, p_heat))
        p.curve(pts, col, 2.5, dash)

    # Plot verified SPICE dots for 8 Ohm (SPICE Check 2) and 4 Ohm peak (SPICE Check 4)
    for vpk, val in [(0.05, 2.88), (6.0, 7.22), (12.7, 10.08), (18.0, 9.42)]:
        p.dot(vpk, val, TEAL, r=3.5)
    p.dot(12.7, 19.85, ORANGE, r=3.8)

    p.vline(12.73, MUTED, 1.2, "4 4")
    _halo_text(f, p.fx(12.2), p.fy(23.6), "4 Ω: 19.9 W (1.97×!)", ORANGE, 7.8, "end", True)
    _halo_text(f, p.fx(13.2), p.fy(12.6), "8 Ω peak: 10.1 W", TEAL, 7.8, "start", True)
    _halo_text(f, p.fx(19.5), p.fy(6.0), "18 Vpk: 9.4 W", TEAL, 7.5, "end", True)
    return p


def _draw_class_a_vs_ab(f):
    p = _Panel(
        f, (462, 128, 756, 276), (0.0, 14.0), (0.0, 50.0),
        [0, 3.5, 7.0, 10.5, 14.0], [0, 10, 20, 30, 40, 50],
        "2. Class A vs. Class AB Heat (±15 V, 8 Ω)",
        "Class A cools with music; Class AB idles cool",
        "Input drive amplitude V_pk (V)",
    )
    p.draw_grid()

    # Verified SPICE Check 3 points
    a_pts = [(0.05, 43.15), (5.0, 41.62), (9.5, 37.64), (13.0, 33.77)]
    ab_pts = [(0.05, 1.18), (5.0, 4.26), (9.5, 5.63), (13.0, 5.58)]

    p.curve(a_pts, ORANGE, 2.7)
    p.curve(ab_pts, TEAL, 2.7)
    for x, y in a_pts:
        p.dot(x, y, ORANGE, r=3.5)
    for x, y in ab_pts:
        p.dot(x, y, TEAL, r=3.5)

    _halo_text(f, p.fx(0.4), p.fy(46.2), "Class A idle: 43.2 W (hottest!)", ORANGE, 7.8, "start", True)
    _halo_text(f, p.fx(12.8), p.fy(28.5), "Loud: 33.8 W", ORANGE, 7.8, "end", True)
    _halo_text(f, p.fx(7.0), p.fy(10.8), "Class AB: 1.2 W idle → 5.6 W peak", TEAL, 7.8, "middle", True)
    return p


def _draw_rc_warmup(f):
    p = _Panel(
        f, (72, 366, 372, 510), (0.0, 20.0), (20.0, 170.0),
        [0, 5, 10, 15, 20], [25, 60, 100, 150],
        "3. SPICE RC Heatsink Warm-Up (15 W)",
        "Junction temp T_J(t) over 20 min (25 °C air)",
        "Elapsed time (minutes)",
    )
    p.draw_grid()

    # 150 C silicon danger line
    p.hline(150.0, DANGER, 1.4, "5 4")
    _halo_text(f, p.fx(0.4), p.fy(155.0), "150 °C silicon meltdown limit", DANGER, 7.6, "start", True)

    # Exact two-pole RC warm-up curves matching SPICE Check 1:
    # Good: T_A=25, P=15, R_die=1.5 (tau~0.75s -> +22.5 C fast), R_sa=1.5, C_hs=120 (tau=180s = 3.0 min -> +22.5 C)
    # Bad:  T_A=25, P=15, R_die=4.0 (tau~2s -> +60.0 C fast), R_sa=4.5, C_hs=60 (tau=270s = 4.5 min -> +67.5 C)
    good_pts = []
    bad_pts = []
    for i in range(121):
        t_min = 20.0 * i / 120.0
        t_s = t_min * 60.0
        tj_g = 25.0 + 22.5 * (1.0 - math.exp(-t_s / 1.0)) + 22.5 * (1.0 - math.exp(-t_s / 180.0))
        tj_b = 25.0 + 60.0 * (1.0 - math.exp(-t_s / 2.0)) + 67.5 * (1.0 - math.exp(-t_s / 270.0))
        good_pts.append((t_min, tj_g))
        bad_pts.append((t_min, tj_b))

    p.curve(good_pts, TEAL, 2.6)
    p.curve(bad_pts, DANGER, 2.6)

    # Verified SPICE Check 1 dots (1 min, 5 min, 20 min)
    for t_m, val in [(1.0, 53.7), (5.0, 65.7), (20.0, 70.0)]:
        p.dot(t_m, val, TEAL, r=3.5)
    for t_m, val in [(1.0, 97.5), (5.0, 130.0), (20.0, 151.7)]:
        p.dot(t_m, val, DANGER, r=3.5)

    _halo_text(f, p.fx(19.5), p.fy(135.5), "Dry mica + small fin: 151.7 °C", DANGER, 7.6, "end", True)
    _halo_text(f, p.fx(19.5), p.fy(80.0), "Paste + 1.5 °C/W fin: 70.0 °C", TEAL, 7.6, "end", True)
    return p


def _draw_temp_runaway(f):
    p = _Panel(
        f, (462, 366, 756, 510), (25.0, 125.0), (1.0, 3.1),
        [25, 65, 100, 125], [1, 2, 3],
        "4. Thermal Stability Across 25–125 °C",
        "Idle current in mA (log scale) from SPICE .TEMP",
        "Junction temperature (°C)",
        ytick_labels={1: "10", 2: "100", 3: "1000"},
    )
    p.draw_grid()

    temps = [25.0, 65.0, 100.0, 125.0]
    bjt_fix = [21.63, 163.30, 466.81, 762.33]
    bjt_trk = [115.13, 118.87, 121.93, 124.02]
    mos_4v = [680.01, 593.30, 535.60, 501.83]

    for vals, col, dash in [
        (bjt_fix, DANGER, ""),
        (bjt_trk, TEAL, ""),
        (mos_4v, INDIGO, "6 3"),
    ]:
        pts = [(t, math.log10(v)) for t, v in zip(temps, vals)]
        p.curve(pts, col, 2.6, dash)
        for t, v in pts:
            p.dot(t, v, col, r=3.5)

    f.rect(562, 444, 188, 58, TINT_WARN, "#e7bfa9", 6)
    f.text(656, 458, "Fixed-V_BE BJT: ×35.2 runaway!", DANGER, 7.4, "middle", True)
    f.text(656, 472, "Tracked + 0.33 Ω BJT: ×1.08 steady", TEAL, 7.4, "middle", True)
    f.text(656, 486, "MOSFET 4 V: −26% self-limiting", INDIGO, 7.4, "middle", True)
    return p


def draw():
    f = Figure(
        "Heat in Tube & Transistor Audio Circuits: Four SPICE-Checked Views",
        "Four SPICE-verified panels: Class AB 40% volume worst-case heat hump into 8 Ohm and 4 Ohm; Class A vs Class AB heat across volume; 20-minute SPICE RC heatsink warm-up comparing paste vs dry mica; and 25 to 125 C thermal runaway comparison.",
        570,
    )
    f.text(
        26, 56,
        "Verified SpiceSharpParser thermal checks: Class AB peaks at 64% swing, 4 Ω doubles heat, dry mica cooks silicon, and bias tracking stops runaway.",
        MUTED, 10.3, "start",
    )
    _draw_class_ab_hump(f)
    _draw_class_a_vs_ab(f)
    _draw_rc_warmup(f)
    _draw_temp_runaway(f)
    f.save("audio-thermal-heat-management", "")


if __name__ == "__main__":
    draw()
