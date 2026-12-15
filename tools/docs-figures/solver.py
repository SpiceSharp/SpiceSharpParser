"""Illustrate the solver loops and plot data observed during the article runs."""
import math

from plotting import (Figure, INK, TEAL, ORANGE, GRID, MUTED, LEFT, RIGHT,
                      legend, load, samples)

PALE = "#eff4f9"
SUCCESS = "#e3f5f2"
RETRY = "#fff1e5"


def node(f, center, top, width, heading, detail, color=INK, fill=PALE):
    f.rect(center - width / 2, top, width, 64, fill, color, 8)
    f.text(center, top + 25, heading, color, 17, bold=True)
    f.text(center, top + 48, detail, INK, 15)


def bias_loop():
    f = Figure("How an operating point reaches the output",
               "Set up the divider once. Load its equations, solve them and check the result. "
               "Repeat the load and solve if needed. Export the converged output voltage.", 364)
    node(f, 140, 62, 226, "Read the divider", "V1, R1 and R2")
    node(f, 400, 62, 226, "Choose unknowns", "V(IN), V(OUT), I(V1)")
    node(f, 660, 62, 226, "Bind devices", "Cache matrix locations")
    for x in (253, 513):
        f.arrow(x, 94, x + 34, 94)
    f.arrow(660, 126, 660, 167)
    node(f, 660, 167, 226, "Load", "Add device stamps")
    node(f, 400, 167, 226, "Solve", "Factor the matrix")
    node(f, 140, 167, 226, "Check", "Converged?")
    for x in (547, 287):
        f.arrow(x, 199, x - 34, 199)
    f.arrow(140, 231, 140, 281, TEAL)
    f.text(151, 261, "Yes", TEAL, 15, "start", True)
    node(f, 140, 281, 226, "Export", "V(OUT) = 4 V", TEAL, SUCCESS)
    f.line(222, 231, 222, 257, ORANGE, 2)
    f.line(222, 257, 660, 257, ORANGE, 2)
    f.arrow(660, 257, 660, 231, ORANGE)
    f.text(235, 250, "No", ORANGE, 15, "start", True)
    f.text(441, 280, "Reload using the new guess", ORANGE, 15, bold=True)
    f.text(287, 326, "6 V supply   ·   R1 = 1 kΩ   ·   R2 = 2 kΩ", MUTED, 16, "start")
    f.diagram("solver-bias")


def capacitor():
    f = Figure("One capacitor, three ways to load the circuit",
               "The same ideal capacitor is open at DC, contributes a complex admittance in AC "
               "and uses stored charge in a transient solve.", 372)
    node(f, 138, 160, 218, "C1 out 0 1u", "One capacitor entity")
    f.line(247, 192, 283, 192, INK, 2)
    f.line(283, 93, 283, 291, INK, 2)
    for i, (analysis, action, result) in enumerate([
        (".OP", "Find the steady state", "No current through C1"),
        (".AC", "Load at frequency f", "Admittance = j 2πf C"),
        (".TRAN", "Load at a candidate time", "Use C, step size and history"),
    ]):
        y = 93 + 99 * i
        f.arrow(283, y, 317, y)
        f.rect(317, y - 36, 449, 72, PALE, GRID, 6)
        f.text(378, y + 6, analysis, TEAL, 18, bold=True)
        f.line(442, y - 23, 442, y + 23, GRID, 2)
        f.text(465, y - 5, action, INK, 17, "start", True)
        f.text(465, y + 18, result, MUTED, 16, "start")
    f.diagram("solver-capacitor")


def step_loop():
    f = Figure("Two checks before time advances",
               "Propose a step. Solve at the candidate time and check the estimated integration error. "
               "Failure at either check leads to a shorter retry from the same accepted state.", 356)
    node(f, 141, 72, 222, "Propose a time", "Last accepted time + h")
    node(f, 400, 72, 222, "Newton solve", "Did it converge?")
    node(f, 659, 72, 222, "Error estimate", "Is the step accurate?")
    f.arrow(252, 104, 289, 104)
    f.arrow(511, 104, 548, 104, TEAL)
    f.text(529, 93, "Yes", TEAL, 14, bold=True)
    node(f, 659, 233, 222, "Accept", "Commit device history", TEAL, SUCCESS)
    f.arrow(704, 136, 704, 233, TEAL)
    f.text(716, 199, "Yes", TEAL, 15, "start", True)
    node(f, 264, 233, 326, "Retry with a shorter step", "Keep the last accepted history", ORANGE, RETRY)
    f.line(595, 136, 595, 187, ORANGE, 2)
    f.text(606, 168, "No", ORANGE, 15, "start", True)
    f.line(595, 187, 400, 187, ORANGE, 2)
    f.arrow(400, 136, 400, 233, ORANGE)
    f.text(388, 168, "No", ORANGE, 15, "end", True)
    f.line(101, 265, 55, 265, ORANGE, 2)
    f.arrow(55, 265, 55, 136, ORANGE)
    f.text(69, 179, "Smaller h", ORANGE, 15, "start", True)
    f.text(659, 330, "Export if in the time window", TEAL, 15, bold=True)
    f.diagram("solver-step")


def dc_loads():
    voltage = samples(load("diode"), "I(V1)")
    counts = load("diode-loads")
    assert len(voltage) == len(counts) == 201 and min(counts) > 0
    f = Figure("One DC output can take several matrix loads",
               "The diode sweep produces one current per voltage. The lower plot counts matrix loads "
               "up to each export, including initialization at the first point.", 445)
    ticks = [-1, -0.5, 0, 0.5, 1]
    f.axes((-1, 1), ticks, [0, 100, 200, 300], "Diode current (mA)", 82, 206, False)
    f.curve([(v, -1000 * i) for v, i in voltage])
    f.text(f.x(-0.94), f.y(200), "201 points   ·   10 mV per step", INK, 16, "start")
    f.axes((-1, 1), ticks, range(6), "Matrix loads per DC point", 264, 380)
    # Use a staircase to keep the discrete load counts readable at page width.
    for i, ((v, _), n) in enumerate(zip(voltage, counts)):
        if i:
            prev = f.x(voltage[i - 1][0])
            f.line(prev, f.y(counts[i - 1]), f.x(v), f.y(counts[i - 1]), TEAL, 3)
            if n != counts[i - 1]:
                f.line(f.x(v), f.y(counts[i - 1]), f.x(v), f.y(n), TEAL, 3)
    f.dot(f.x(-1), f.y(counts[0]), ORANGE)
    f.text(f.x(-1) + 15, f.y(counts[0]) + 6, f"First point   ·   {counts[0]} loads", ORANGE, 15, "start", True)
    f.save("solver-dc", "Swept voltage (V)")


def ac_plane():
    data = load("ac")
    # Convert the two exports of the same sweep back to rectangular coordinates.
    points = []
    for (hz, mag), (freq, phase) in zip(samples(data, "VM(OUT)"), samples(data, "VP(OUT)"), strict=True):
        assert hz == freq
        v = mag * complex(math.cos(phase), math.sin(phase))
        assert abs(v - 1 / (1 + 2j * math.pi * hz * 1e-3)) < 1e-8
        points.append((v.real, v.imag))
    f = Figure("An AC sweep in the complex plane",
               "As frequency increases, the output moves from 1 + j0 through 0.5 − j0.5 towards zero. "
               "The radius from the origin gives the magnitude.", 476)
    # Use the same pixel scale on both axes to preserve phase angles.
    f.axes((0, 1), [0, 0.25, 0.5, 0.75, 1], [-0.5, -0.375, -0.25, -0.125, 0],
           "Imaginary part of V(OUT) in volts", 78, 412)
    f.curve(points)
    for x, y in points:
        f.dot(f.x(x), f.y(y))
    f.line(f.x(0), f.y(0), f.x(0.5), f.y(-0.5), ORANGE, 2, True)
    f.dot(f.x(0.5), f.y(-0.5), ORANGE)
    f.text(f.x(0.5) + 12, f.y(-0.5) - 25, "159 Hz cutoff", ORANGE, 16, "start", True)
    f.text(f.x(0.5), f.y(-0.22), "0.707 V at −45°", ORANGE, 17, bold=True)
    f.text(f.x(0.10), f.y(-0.045), "1 MHz", INK, 15, "start", True)
    f.text(f.x(0.96), f.y(-0.045), "1 Hz", INK, 15, "end", True)
    f.arrow(f.x(0.66), f.y(-0.09), f.x(0.34), f.y(-0.09), MUTED)
    f.text(f.x(0.5), f.y(-0.09) - 12, "Increasing frequency", MUTED, 15)
    f.save("solver-ac", "Real part of V(OUT) in volts")


def adaptive():
    data = load("rc-train")
    points = samples(data, "V(out)", scale=1e3)
    steps = load("rc-train-steps")
    assert [s["time"] * 1e3 for s in steps if s["accepted"]] == [t for t, _ in points[1:]]
    f = Figure("Where the solver places its samples",
               "A 5 V pulse changes every millisecond. Accepted samples cluster at the edges and spread out between them.")
    f.axes((0, 5), range(6), range(6), "Voltage (V)")
    legend(f, [("V(in)", INK, True), ("V(out)", TEAL, False)], x=488, spacing=140)
    source = samples(data, "V(in)", scale=1e3)
    f.curve(source, INK, True)
    f.curve(points)
    for t, v in points:
        f.dot(f.x(t), f.y(v))
    f.save("solver-samples", "Time (ms)")

    # Plot by step number so that sub-nanosecond intervals remain distinguishable.
    durations = [(i, (p[0] - q[0]) * 1e6) for i, (p, q) in enumerate(zip(points[1:], points), 1)]
    f = Figure("From picoseconds to microseconds in one run",
               "The RC pulse train uses short steps at each pulse edge and larger steps between edges. "
               "The vertical axis uses a logarithmic scale.", 398)
    x = lambda i: LEFT + (RIGHT - LEFT) * i / len(durations)
    y = lambda ns: 77 + (5 - math.log10(ns)) * 34
    f.text(LEFT + 10, 60, "Step duration (log scale)", INK, 15, "start", True)
    for n, label in enumerate(["100 µs", "10 µs", "1 µs", "100 ns", "10 ns", "1 ns", "100 ps", "10 ps"]):
        pos = y(10 ** (5 - n))
        f.text(LEFT - 9, pos + 5, label, MUTED, 15, "end")
        f.line(LEFT, pos, RIGHT, pos)
    for i in range(0, len(durations) + 1, 25):
        f.text(x(i), 340, str(i))
        f.line(x(i), 77, x(i), 315)
    f.x, f.y = x, y
    f.curve(durations)
    for i, ns in durations:
        f.rect(x(i) - 2, y(ns) - 2, 4, 4, TEAL)
    index, ns = next((i, ns) for i, ns in durations if source[i][1] < source[i - 1][1])
    f.dot(x(index), y(ns), ORANGE)
    f.text(x(index) + 14, y(ns) + 21, "First falling edge", ORANGE, 15, "start", True)
    f.save("solver-adaptive", "Accepted step number")


def retries():
    attempts = load("rectifier-steps")
    first = next(i for i, step in enumerate(attempts) if not step["accepted"])
    selected = attempts[first:first + 4]
    assert [p["accepted"] for p in selected] == [False, True, False, True]
    start = attempts[first - 1]["time"] * 1e6
    f = Figure("A retry starts at the last accepted time",
               "A trial to 101.50 µs is rejected. The solver tries again from 64 µs and accepts 81.36 µs. "
               "Only accepted times become starting points for later steps.", 365)
    x = lambda t: 170 + (t - 60) * 11.6
    for t in range(60, 111, 10):
        f.line(x(t), 73, x(t), 287)
        f.text(x(t), 311, str(t))
    for j, p in enumerate(selected):
        y = 98 + 53 * j
        end = p["time"] * 1e6
        accepted = p["accepted"]
        color = TEAL if accepted else ORANGE
        f.text(26, y + 5, f"Try {first + j + 1}", INK, 15, "start", True)
        f.text(86, y + 5, "Accept" if accepted else "Reject", color, 15, "start", True)
        f.line(x(start), y, x(end), y, color, 3)
        f.dot(x(start), y, INK)
        if accepted:
            f.dot(x(end), y, TEAL)
        else:
            for d in (-6, 6):
                f.line(x(end) - 6, y - d, x(end) + 6, y + d, color, 3)
        f.text(x(end) + 13, y + 5, f"{end:.2f}", color, 16, "start", True)
        if j % 2 == 0:
            f.line(x(start), y + 6, x(start), y + 47, INK, 1.5, True)
            f.text(x(start), y - 13, f"{start:.2f}", INK, 15, bold=True)
        if accepted:
            start = end
    f.save("solver-retry", "Simulation time (µs)")


def draw():
    bias_loop()
    capacitor()
    step_loop()
    dc_loads()
    ac_plane()
    adaptive()
    retries()
