"""Hand calculations from the solver chapters, independent of engine traces."""
from math import exp, expm1, isclose, log10, sqrt

from plotting import Figure, INK, LEFT, ORANGE, RIGHT, TEAL, legend


def square_root_guesses():
    """Solve v² − 2 = 0 from v = 1 without rounding the intermediate guesses."""
    guesses = [1.0]
    for _ in range(4):
        v = guesses[-1]
        guesses.append(v - (v * v - 2) / (2 * v))
    assert isclose(guesses[2], 17 / 12) and isclose(guesses[3], 577 / 408)
    return guesses


def first_step(guesses):
    start, next_guess = guesses[:2]
    root = sqrt(2)
    f = Figure("The first Newton step for v² − 2",
               "Starting at (1, −1), the tangent meets zero at 1.5. "
               "The curve crosses zero earlier, near 1.414. At 1.5 the residual is 0.25.", 400)
    f.axes((0.9, 1.7), [i / 10 for i in range(9, 18)], [-1.5, -1, -0.5, 0, 0.5, 1],
           "Residual", bottom=330)
    legend(f, [("v² − 2", TEAL, False), ("First tangent", ORANGE, True)], x=430, spacing=143)
    f.curve([(v, v * v - 2) for v in (i / 100 for i in range(90, 171))])
    f.curve([(v, 2 * start * (v - next_guess)) for v in (0.9, 1.7)], ORANGE, True)
    f.dot(f.x(start), f.y(-1))
    f.text(f.x(start) + 12, f.y(-1) + 20, "Start at (1, −1)", INK, 15, "start", True)

    # The tangent and the original curve have different zeros.
    f.line(f.x(1.33), f.y(0.28), f.x(root), f.y(0), TEAL, 1.5)
    f.dot(f.x(root), f.y(0))
    f.text(f.x(1.33), f.y(0.28) - 7, "Root ≈ 1.414", TEAL, 16, "end", True)
    f.line(f.x(next_guess), f.y(0), f.x(next_guess), f.y(0.25), INK, 2)
    f.dot(f.x(next_guess), f.y(0.25))
    f.dot(f.x(next_guess), f.y(0), ORANGE)
    f.text(f.x(next_guess), f.y(0) + 32, "Next guess   1.5", ORANGE, 16, bold=True)
    f.text(f.x(next_guess), f.y(0.25) - 34, "f(1.5) = 0.25", INK, 15, "end", True)
    f.save("newton-step", "Trial value, v")


def convergence(guesses):
    errors = [abs(v * v - 2) for v in guesses]
    assert errors[3] > 1e-6 > errors[4]
    f = Figure("How quickly does the residual shrink?",
               "For v² − 2, the absolute residual falls from 1 to 0.25, 0.00694, "
               "about 6 millionths and finally about 4.5 trillionths. "
               "Only the last point meets the example target of 0.000001.", 372)
    f.axes((-0.32, 4.32), range(5), [-12, -9, -6, -3, 0],
           "Logarithm of the absolute residual (base 10)", bottom=302)
    f.line(LEFT, f.y(-6), RIGHT, f.y(-6), ORANGE, 2, True)
    f.text(LEFT + 10, f.y(-6) - 12, "Example target   0.000001", ORANGE, 15, "start", True)
    points = [(k, log10(error)) for k, error in enumerate(errors)]
    f.curve(points)
    labels = [f"{value:.3g}" for value in errors[:3]]
    labels += [f"{errors[3] * 1e6:.2f} × 10⁻⁶", f"{errors[4] * 1e12:.2f} × 10⁻¹²"]
    for (k, y), offset in zip(points, [27, 30, 32, -24, 5]):
        f.dot(f.x(k), f.y(y))
        if k == 4:
            f.text(f.x(k) - 16, f.y(y) + offset, labels[k], INK, 16, "end", True)
        else:
            f.text(f.x(k), f.y(y) + offset, labels[k], INK, 16, bold=True)
    f.save("newton-residual", "Newton updates since the initial guess")


def correction():
    f = Figure("Why the slope alone gives the wrong current",
               "At 2 V the square-law current is 4 A. The slope alone predicts 8 A. "
               "Shifting that line down by 4 A makes it tangent at 2 V.", 402)
    f.axes((0, 2.5), [0, 0.5, 1, 1.5, 2, 2.5], range(-4, 11, 2),
           "Current (A)", bottom=332)
    legend(f, [("V²", TEAL, False), ("4V", INK, True), ("4V − 4", ORANGE, True)],
           x=425, spacing=108)
    f.curve([(v, v * v) for v in (i / 40 for i in range(101))])
    f.curve([(0, 0), (2.5, 10)], INK, True)
    f.curve([(0, -4), (2.5, 6)], ORANGE, True)
    f.line(f.x(2), f.y(8), f.x(2), f.y(4), ORANGE, 2)
    f.dot(f.x(2), f.y(8), INK)
    f.dot(f.x(2), f.y(4))
    f.text(f.x(2) - 14, f.y(8) - 6, "8 A", INK, 16, "end", True)
    f.text(f.x(2) + 14, f.y(6) - 1, "−4 A", ORANGE, 16, "start", True)
    f.text(f.x(2) + 14, f.y(4) + 22, "4 A", TEAL, 16, "start", True)
    f.dot(f.x(0), f.y(-4), ORANGE)
    f.text(f.x(0.38), f.y(-4) - 9, "Intercept at −4 A", ORANGE, 15, "start", True)
    f.save("newton-correction", "Output voltage (V)")


def diode():
    # Current in mA, conductance in mS. A 1 V supply drives a 1 kΩ resistor.
    saturation = 1e-11
    thermal = 0.026

    def current(v):
        return saturation * expm1(v / thermal)

    def equivalent(v):
        slope = saturation * exp(v / thermal) / thermal
        return slope, current(v) - slope * v

    v0 = 0.610
    slope, offset = equivalent(v0)
    # Solve slope * v + offset = 1 - v for each new guess.
    v1 = (1 - offset) / (1 + slope)
    bias = v1
    for _ in range(4):
        g, i = equivalent(bias)
        bias = (1 - i) / (1 + g)
    assert abs(current(bias) - (1 - bias)) < 1e-10
    assert round(v1 * 1000, 2) == 643.89 and round(bias * 1000, 2) == 632.51

    f = Figure("The diode and resistor must carry the same current",
               "The tangent at 610 mV meets the resistor line at 643.89 mV. "
               "The diode curve meets it at 632.51 mV and about 0.3675 mA.", 420)
    f.axes((590, 650), range(590, 651, 10), [0, 0.2, 0.4, 0.6, 0.8],
           "Current (mA)", bottom=350)
    legend(f, [("Diode", TEAL, False), ("Resistor", INK, False), ("Tangent", ORANGE, True)],
           x=330, spacing=146)
    f.curve([(mv, current(mv / 1000)) for mv in (i / 2 for i in range(1180, 1301))])
    f.curve([(mv, 1 - mv / 1000) for mv in (590, 650)], INK)
    f.curve([(mv, slope * mv / 1000 + offset) for mv in (590, 650)], ORANGE, True)
    f.dot(f.x(v0 * 1000), f.y(current(v0)))
    f.text(f.x(610), f.y(current(v0)) + 30, "Start at 610 mV", INK, 15, "middle", True)
    f.line(f.x(620), f.y(0.57), f.x(bias * 1000), f.y(current(bias)), TEAL, 1.5)
    f.dot(f.x(bias * 1000), f.y(current(bias)))
    f.text(f.x(620), f.y(0.57) - 8, f"Solution   {bias * 1000:.2f} mV", TEAL, 16, "end", True)
    f.line(f.x(v1 * 1000), f.y(1 - v1), f.x(v1 * 1000), f.y(0.17), ORANGE, 1.5)
    f.dot(f.x(v1 * 1000), f.y(1 - v1), ORANGE)
    f.text(f.x(v1 * 1000) + 10, f.y(0.17) + 21, f"Next guess   {v1 * 1000:.2f} mV",
           ORANGE, 16, "end", True)
    f.save("newton-diode", "Diode voltage (mV)")


def draw():
    guesses = square_root_guesses()
    first_step(guesses)
    convergence(guesses)
    correction()
    diode()
