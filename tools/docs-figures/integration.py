"""Hand calculations from the integration guide. No simulator samples are used."""

from math import exp, isclose

from plotting import Figure, INK, LEFT, ORANGE, RIGHT, TEAL, legend


def current_balance():
    # The matrix example uses a 1 kΩ resistor and a 1 µF capacitor.
    # Work in volts, milliseconds, millisiemens and milliamperes.
    supply, previous = 5, 2
    resistance_kohm, capacitance_uf, step_ms = 1, 1, 1
    g_r = 1 / resistance_kohm
    g_c = capacitance_uf / step_ms
    voltage = (g_r * supply + g_c * previous) / (g_r + g_c)
    current = g_r * (supply - voltage)
    assert isclose(current, g_c * (voltage - previous))

    f = Figure("Where the resistor and capacitor currents balance",
               "One 1 ms backward Euler step from 2 V. Both currents equal 1.5 mA at 3.5 V.", 363)
    legend(f, [("R1 into the node", INK, True), ("C1 to ground", TEAL, False)], x=394, spacing=204)
    ticks = [2 + i / 2 for i in range(7)]
    f.axes((2, 5), ticks, [i / 2 for i in range(7)], "Current (mA)", bottom=295)
    f.curve([(v, g_r * (supply - v)) for v in ticks], INK, True)
    f.curve([(v, g_c * (v - previous)) for v in ticks])
    x, y = f.x(voltage), f.y(current)
    f.line(LEFT, y, x, y, ORANGE, 1.6, True)
    f.line(x, y, x, f.y(0), ORANGE, 1.6, True)
    f.line(x, y, x, y - 40, ORANGE, 1.5)
    f.dot(x, y, ORANGE)
    f.text(x, y - 49, f"{voltage:g} V  ·  {current:g} mA", ORANGE, 17, bold=True)
    f.save("integration-balance", "Candidate voltage at out (V)")


def _sampled_curve(f, points, color):
    f.curve(points, color)
    for t, v in points[1:]:
        f.dot(f.x(t), f.y(v), color)


def charging():
    # For a constant source the error from the final voltage decays by a
    # fixed factor per step. The trapezoidal rule uses the initial RC slope.
    supply, initial, tau, step = 5, 2, 1, 1  # V and ms
    ratio = step / tau
    times = [k * step for k in range(5)]

    def exact(t):
        return supply + (initial - supply) * exp(-t / tau)

    def approximate(factor):
        return [(t, supply + (initial - supply) * factor**k) for k, t in enumerate(times)]

    euler = approximate(1 / (1 + ratio))
    trap = approximate((2 - ratio) / (2 + ratio))
    assert isclose(euler[1][1], 3.5) and isclose(trap[1][1], 4)
    f = Figure("Charging a capacitor in fixed 1 ms steps",
               "From 2 V toward 5 V, the first backward Euler result is 396 mV below "
               "the exact curve. Trapezoidal is 104 mV above it.", 490)
    legend(f, [("Exact", INK, True)], x=279)
    legend(f, [("Backward Euler", ORANGE, False), ("Trapezoidal", TEAL, False)], x=396, spacing=202)
    f.axes((0, 4), times, [2, 2.5, 3, 3.5, 4, 4.5, 5], "Voltage (V)", 78, 243, False)
    f.curve([(t / 100, exact(t / 100)) for t in range(401)], INK, True)
    _sampled_curve(f, euler, ORANGE)
    _sampled_curve(f, trap, TEAL)

    f.axes((0, 4), times, [-400, -200, 0, 200], "Calculated voltage minus exact voltage (mV)", 294, 422)
    for points, color in [(euler, ORANGE), (trap, TEAL)]:
        for t, v in points[1:]:
            error = (v - exact(t)) * 1000
            x, y = f.x(t), f.y(error)
            f.line(x, f.y(0), x, y, color, 3)
            f.dot(x, y, color)
            label = f"{error:+.0f}".replace("-", "−")
            f.text(x - 9, y - 6, label, color, 15, "end", True)
    f.save("integration-charging", "Elapsed time (ms)")


def discharge():
    # Intentionally coarse, uniform steps on V' = -V/tau. One backward
    # Euler step supplies the second initial value for order-two Gear.
    initial, tau, step = 5, 1, 4  # V and ms
    ratio = step / tau
    times = [k * step for k in range(6)]
    trap = [initial]
    gear = [initial, initial / (1 + ratio)]
    for _ in times[1:]:
        trap.append(trap[-1] * (2 - ratio) / (2 + ratio))
    for _ in times[2:]:
        gear.append((4 * gear[-1] - gear[-2]) / (3 + 2 * ratio))
    assert isclose(trap[1], -5 / 3) and isclose(gear[2], -1 / 11)
    f = Figure("Why a coarse step can reverse the calculated voltage",
               "Fixed 4 ms steps for a 1 ms time constant. Trapezoidal alternates in "
               "sign. Gear starts at 1 V after one step, then dips slightly below zero.", 395)
    legend(f, [("Exact", INK, True), ("Gear", ORANGE, False), ("Trapezoidal", TEAL, False)],
           x=345, spacing=127)
    f.axes((0, 20), times, range(-2, 6), "Voltage (V)", 78, 327)
    f.curve([(i / 20, initial * exp(-i / 20 / tau)) for i in range(401)], INK, True)
    _sampled_curve(f, list(zip(times, gear)), ORANGE)
    _sampled_curve(f, list(zip(times, trap)), TEAL)
    f.text(f.x(step) + 10, f.y(gear[1]) - 14, "1 V after Euler step", ORANGE, 16, "start", True)
    f.text(f.x(step) + 14, f.y(trap[1]) + 6, "−1.67 V", TEAL, 16, "start", True)
    f.text(RIGHT - 12, f.y(4.5) + 6, "Step size    4 ms", INK, 16, "end")
    f.text(RIGHT - 12, f.y(3.5) + 6, "Time constant    1 ms", INK, 16, "end")
    f.save("integration-discharge", "Elapsed time (ms)")


def nonlinear_current():
    # Charge in µC, time in ms, voltage in V and current in mA.
    previous, guess, step = 2, 3, 1

    def charge(v):
        return v + 0.1 * v**2

    def current(v):
        return (charge(v) - charge(previous)) / step

    slope = (1 + 0.2 * guess) / step
    intercept = current(guess) - slope * guess
    assert isclose(intercept, -3.3) and isclose(current(guess), 1.5)
    f = Figure("A Newton approximation for one capacitor step",
               "The backward Euler current and its tangent agree at 3 V and 1.5 mA. "
               "The tangent crosses the current axis at −3.3 mA.", 466)
    legend(f, [("Charge model", TEAL, False), ("Newton tangent", INK, True)], x=375, spacing=189)
    volts = [k / 50 for k in range(301)]
    f.axes((0, 6), range(7), range(-4, 9, 2), "Current (mA)", 78, 248, False)
    f.curve([(v, current(v)) for v in volts])
    f.curve([(v, slope * v + intercept) for v in (0, 6)], INK, True)
    f.dot(LEFT, f.y(intercept), ORANGE)
    f.text(LEFT + 29, f.y(intercept) + 10, "−3.3 mA", ORANGE, 15, "start", True)
    x, y = f.x(guess), f.y(current(guess))
    f.line(x, y - 42, x, y, ORANGE, 1.5)
    f.dot(x, y, ORANGE)
    f.text(x, y - 52, "3 V  ·  1.5 mA", ORANGE, 16, bold=True)
    f.axes((0, 6), range(7), [0, 0.3, 0.6, 0.9], "Model current minus tangent current (mA)", 300, 398)
    f.curve([(v, current(v) - (slope * v + intercept)) for v in volts], ORANGE)
    f.dot(x, f.y(0), ORANGE)
    f.save("integration-tangent", "Candidate capacitor voltage (V)")


def draw():
    current_balance()
    charging()
    discharge()
    nonlinear_current()
