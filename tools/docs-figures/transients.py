"""Time-domain plots, including comparisons between the worked circuits."""
from plotting import (Figure, INK, ORANGE, TEAL, RIGHT, crossing, interpolate,
                      legend, load, samples, window)


def time_constant(name, title, signal, scale, units, measurement):
    data = load(name)
    cap = name == "capacitor"
    points = samples(data, signal, scale=scale)
    gain = 1 if cap else 1000
    points = [(x, y * gain) for x, y in points]
    tau = 1 if cap else 100
    value = data["measurements"][measurement] * gain
    assert abs(interpolate(points, tau) - value) < 0.001
    time_label = "ms" if cap else "µs"
    label = f"{tau} {time_label}   ·   {value:.2f} {units}"
    f = Figure(title, f"After one time constant, {signal} is {value:.2f} {units}.")
    f.axes((0, tau * 5), range(0, tau * 6, tau), range(6) if cap else range(0, 101, 20),
           f"{signal} ({units})")
    f.curve(points)
    f.line(f.x(tau), f.y(0), f.x(tau), f.y(value), ORANGE, 1.6, True)
    f.dot(f.x(tau), f.y(value), ORANGE)
    f.text(f.x(tau) + 17, f.y(value) + (-10 if cap else 20), label, ORANGE, 17, "start", True)
    f.save(name, f"Time ({time_label})")


def step_responses():
    # The RC and RL examples have equal time constants but different units.
    for name, title, signal, units, factor, top in [
        ("rc-step", "Capacitor voltage after a 5 V step", "V(out)", "V", 1, 5),
        ("rl-ramp", "Inductor current after a 5 V step", "I(L1)", "mA", 1000, 500),
    ]:
        data = load(name)
        points = [(t, factor * v) for t, v in samples(data, signal, scale=1e3)]
        value = interpolate(points, 1)
        f = Figure(title, f"After 1 ms, {signal} reaches 63% of its final value of {top} {units}.")
        f.axes((0, 5), range(6), range(0, top + 1, top // 5), f"{signal} ({units})")
        f.curve(points)
        f.line(f.x(1), f.y(0), f.x(1), f.y(value), ORANGE, 1.6, True)
        f.dot(f.x(1), f.y(value), ORANGE)
        f.text(f.x(1) + 18, f.y(value) + 22, f"1 ms   ·   {value:.3g} {units}", ORANGE, 16, "start", True)
        f.text(RIGHT - 8, f.y(top * 0.56), f"Final value   {top} {units}", INK, 16, "end")
        f.save(name, "Time (ms)")


def propagation():
    for name, title, source, output, unit, scale, level, xmax, step in [
        ("meas-timing", "Propagation delay through an RC filter", "V(IN)", "V(MID)", "µs", 1e6, 2.5, 30, 5),
        ("transmission-line", "A pulse on a matched 50 Ω line", "V(LINE_IN)", "V(LINE_OUT)", "ns", 1e9, 0.25, 8, 1),
    ]:
        data = load(name)
        a = samples(data, source, scale=scale)
        b = samples(data, output, scale=scale)
        t1, t2 = crossing(a, level), crossing(b, level)
        delay = t2 - t1
        if name == "meas-timing":
            assert abs(delay - data["measurements"]["tpd"] * scale) < 0.001
        label = f"{delay:.2f} {unit}"
        f = Figure(title, f"At {level} V the rising edges of {source} and {output} are {label} apart.")
        f.axes((0, xmax), range(0, xmax + 1, step), [i * level * 0.4 for i in range(6)], "Voltage (V)")
        legend(f, [(source, INK, True), (output, TEAL, False)], x=398, spacing=178)
        f.curve(window(a, 0, xmax), INK, True)
        f.curve(window(b, 0, xmax))
        y = f.y(level)
        f.line(f.x(t1), y, f.x(t2), y, ORANGE, 2)
        for t in (t1, t2):
            f.dot(f.x(t), y, ORANGE)
        f.text(f.x(t2) + 24, y + 20, f"{label} delay at {level} V", ORANGE, 16, "start", True)
        f.save(name, f"Time ({unit})")


def fast_pulse():
    data = load("rc-pulse")
    f = Figure("The first nanosecond of a pulse", "The source reaches 5 V at 101 ns while the capacitor is still below 2 V.")
    f.axes((99, 107), range(99, 108), range(6), "Voltage (V)")
    legend(f, [("V(in)", INK, True), ("V(out)", TEAL, False)], x=500, spacing=140)
    a, b = [samples(data, s, scale=1e9) for s in ("V(in)", "V(out)")]
    f.curve(window(a, 99, 107), INK, True)
    f.curve(window(b, 99, 107))
    v = interpolate(b, 101)
    f.dot(f.x(101), f.y(v), ORANGE)
    f.text(f.x(101) + 20, f.y(v) + 6, f"101 ns   ·   {v:.2f} V", ORANGE, 16, "start", True)
    f.save("rc-pulse", "Time (ns)")


def ringing():
    f = Figure("Ringing after a 1 µs pulse", "The output oscillates about zero. Successive positive peaks fall from 4.41 V to 3.12 V to 2.21 V.")
    f.axes((0, 50), range(0, 51, 5), [-4, -2, 0, 2, 4, 6], "V(out) in volts")
    points = window(samples(load("rlc-ringing"), "V(out)", scale=1e6), 0, 50)
    f.curve(points)
    peaks = [p for a, p, b in zip(points, points[1:], points[2:]) if a[1] < p[1] > b[1]]
    for t, value in peaks[:3]:
        f.dot(f.x(t), f.y(value), ORANGE)
        f.text(f.x(t), f.y(value) - 13, f"{value:.2f} V", ORANGE, 15, bold=True)
    f.text(RIGHT - 4, f.y(4) + 5, "Trapezoidal integration", INK, 15, "end")
    f.save("rlc-ringing", "Time (µs)")


def rectifier():
    data = load("rectifier")
    f = Figure("How a capacitor smooths a rectified sine wave",
               "The capacitor recharges near each positive peak. Current flows through the diode in short bursts.", 456)
    ticks = range(0, 101, 10)
    legend(f, [("V(ac)", INK, True), ("V(out)", TEAL, False)], x=500, spacing=140)
    f.axes((0, 100), ticks, [-12, -6, 0, 6, 12], "Voltage (V)", 78, 230, False)
    f.curve(samples(data, "V(ac)", scale=1000), INK, True)
    f.curve(samples(data, "V(out)", scale=1000))
    f.axes((0, 100), ticks, [0, 100, 200, 300, 400], "Diode current (mA)", 275, 392)
    f.curve([(t, amps * 1000) for t, amps in samples(data, "I(D1)", scale=1000)], ORANGE)
    f.save("rectifier", "Time (ms)")


def nonlinear():
    for name, reference, title, signal, derivative, factor, units, upper, lower, label, slope_unit in [
        ("charge", "rc-step", "Charging a nonlinear capacitor", "V(out)", "@C1[capacitance]",
         1e6, "V", range(6), [1, 1.25, 1.5, 1.75, 2], "Incremental capacitance", "µF"),
        ("flux", "rl-ramp", "Current in a nonlinear inductor", "I(L1)", "@L1[inductance]",
         1e3, "A", [0, 0.1, 0.2, 0.3, 0.4, 0.5], [8.5, 9, 9.5, 10], "Incremental inductance", "mH"),
    ]:
        data = load(name)
        f = Figure(title, f"Compare {signal} with the constant component, then follow the changing slope of the nonlinear model.", 450)
        f.axes((0, 5), range(6), upper, f"{signal} ({units})", 78, 225, False)
        legend(f, [("Nonlinear", TEAL, False), ("Constant", INK, True)], x=443, spacing=168)
        f.curve(samples(data, signal, scale=1e3))
        f.curve(samples(load(reference), signal, scale=1e3), INK, True)
        slope = [(t, v * factor) for t, v in samples(data, derivative, scale=1e3)]
        f.axes((0, 5), range(6), lower, f"{label} ({slope_unit})", 270, 385)
        f.curve(slope, ORANGE)
        f.dot(f.x(5), f.y(slope[-1][1]), ORANGE)
        f.text(RIGHT - 14, f.y(slope[-1][1]) + (24 if name == "charge" else -14),
               f"{slope[-1][1]:.2f} {slope_unit}", ORANGE, 16, "end", True)
        f.save(name, "Time (ms)")


def draw():
    time_constant("capacitor", "Discharging a 1 µF capacitor", "V(OUT)", 1e3, "V", "voltage")
    time_constant("inductor", "Current building in a 1 mH inductor", "I(L1)", 1e6, "mA", "current")
    step_responses()
    propagation()
    fast_pulse()
    ringing()
    rectifier()
    nonlinear()
