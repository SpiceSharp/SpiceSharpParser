"""Operating points, DC and AC sweeps, noise and Fourier reports."""
import math
from plotting import Figure, INK, ORANGE, TEAL, RIGHT, legend, load, samples, window


def diode_temperature():
    data = load("temp")
    f = Figure("Diode voltage at three temperatures",
               "The same diode drops 0.770 V at −40 °C, 0.657 V at 25 °C and 0.549 V at 85 °C.")
    temps = [-40, 25, 85]
    f.axes((-65, 110), temps, [0.5, 0.6, 0.7, 0.8], "V(OUT) in volts")
    for i, t in enumerate(temps):
        assert f"({t} Celsius)" in data["traces"][i]["Name"]
        v = samples(data, "V(OUT)", i)[0][1]
        f.dot(f.x(t), f.y(v))
        f.text(f.x(t), f.y(v) - 13, f"{v:.3f} V", TEAL, 17, bold=True)
    f.save("temp", "Operating temperature (°C)")


def monte_carlo():
    data = load("mc")
    outputs = [samples(data, "V(OUT)", i)[0][1] for i in range(len(data["traces"]))]
    # Fixed 20 mV bins cover the full range allowed by the component tolerance.
    edges = [mv / 1000 for mv in range(2920, 3081, 20)]
    counts = [sum(a <= v < b for v in outputs) for a, b in zip(edges, edges[1:])]
    assert sum(counts) == len(outputs) == 100
    f = Figure("100 trials with a ±5% resistor",
               f"Divider voltages range from {min(outputs):.3f} to {max(outputs):.3f} V. Each bar spans 20 mV.")
    ticks = {v: f"{v:.2f}" for v in edges}
    f.axes((edges[0], edges[-1]), ticks, range(0, max(counts) + 10, 5), "Number of trials")
    for a, b, count in zip(edges, edges[1:], counts):
        x = f.x((a + b) / 2)
        f.line(x, f.y(0), x, f.y(count), TEAL, f.x(b) - f.x(a) - 4)
        f.text(x, f.y(count) - 9, str(count), INK, 16, bold=True)
    f.save("mc", "Output voltage (V)")


def jfet():
    f = Figure("JFET transfer curve at a 5 V drain bias",
               "The drain current rises from nearly zero at −3 V to 11.87 mA at zero gate voltage.")
    f.axes((-4, 0), [-4, -3, -2, -1, 0], [0, 3, 6, 9, 12], "Drain current, −I(VDS) in mA")
    points = [(x, -1000 * v) for x, v in samples(load("jfet"), "I(VDS)")]
    f.curve(points)
    for x, current in points:
        f.dot(f.x(x), f.y(current))
        if x in (-2, 0):
            f.text(f.x(x) - 18, f.y(current) - (13 if x else -6),
                   f"{current:.2f} mA", INK, 16, "end", True)
    f.save("jfet", "Gate-to-source voltage (V)")


def hysteresis():
    f = Figure("The same control voltage can give two outputs",
               "At 2.5 V the switch is open on the rising sweep and closed on the falling sweep.", 437)
    for i, (name, label) in enumerate([("voltage-switch", "Rising control, 0 to 5 V"),
                                       ("switch-return", "Falling control, 5 to 0 V")]):
        top = 84 + 173 * i
        f.axes((0, 5), [i / 2 for i in range(11)], [0, 2.5, 5], f"{label}    ·    V(OUT) in volts",
               top, top + 108, show_x=bool(i))
        # A DC sweep gives samples on either side of the change, not a continuous ramp.
        points = samples(load(name), "V(OUT)")
        assert (points[0][0], points[-1][0]) == ((5, 0) if i else (0, 5))
        for x, v in points:
            f.dot(f.x(x), f.y(v), ORANGE if x == 2.5 else TEAL)
            if x == 2.5:
                value = f"{v:.2f} V" if v > 1 else f"{1000 * v:.2f} mV"
                f.text(f.x(x), f.y(2.5) + 5, f"At 2.5 V   ·   {value}", ORANGE, 16, bold=True)
    f.save("voltage-switch", "Control voltage (V)")


def frequency_response():
    for name, title, description, ticks, values, units, gain, marker in [
        ("bjt", "Common-emitter amplifier response",
         "A 1 mV input produces about 4.61 mV at 1 kHz. The response falls at both ends of the sweep.",
         ["10", "100", "1k", "10k", "100k", "1M", "10M"], [0, 1, 2, 3, 4, 5], "mV", 1000, 1000),
        ("laplace-examples", "Sensor filter with a gain of two",
         "The 2 V passband level falls to 1.414 V at 10 kHz, then to about 0.20 V at 100 kHz.",
         ["10", "100", "1k", "10k", "100k", "1M"], [0, 0.5, 1, 1.5, 2], "V", 1, 10000),
    ]:
        f = Figure(title, description)
        f.axes((1, len(ticks)), dict(enumerate(ticks, 1)), values, f"Output magnitude ({units})")
        points = [(math.log10(x), v * gain) for x, v in samples(load(name), "VM(OUT)")]
        f.curve(points)
        x, v = min(points, key=lambda p: abs(p[0] - math.log10(marker)))
        assert math.isclose(x, math.log10(marker))
        f.line(f.x(x), f.y(0), f.x(x), f.y(v), ORANGE, 1.5, True)
        f.dot(f.x(x), f.y(v), ORANGE)
        label = f"{marker // 1000} kHz   ·   {v:.3g} mV" if name == "bjt" else f"10 kHz   ·   {v:.3f} V"
        f.text(f.x(x) + (-16 if name == "laplace-examples" else 16), f.y(v) + 23,
               label, ORANGE, 16, "end" if name == "laplace-examples" else "start", True)
        f.save(name, "Frequency (Hz, logarithmic scale)")


def noise():
    f = Figure("How an RC filter shapes resistor noise",
               "The input-referred density stays flat. At 1 kHz the output density is about one fortieth as large.")
    data = load("noise")
    f.axes((-0.5, 2.5), {0: "10", 1: "100", 2: "1000"}, range(0, 21, 5), "Noise density (10⁻¹⁸ V²/Hz)")
    for i, (name, label, color) in enumerate([("input", "Input-referred", INK), ("output", "Output", TEAL)]):
        f.line(456 + i * 172, 58, 476 + i * 172, 58, color, 12)
        f.text(484 + i * 172, 63, label, color, 15, "start", True)
        readings = samples(data, name)
        assert [round(hz) for hz, _ in readings] == [10, 100, 1000]
        for hz, density in readings:
            x = f.x(math.log10(hz) - 1) + (i - 0.5) * 64
            v = density * 1e18
            f.line(x, f.y(0), x, f.y(v), color, 56)
            f.text(x, f.y(v) - 8, f"{v:.2f}", color, 15, bold=True)
    f.save("noise", "Frequency (Hz)")


def harmonics():
    for name, title, description in [
        ("four", "Two tones in one cycle", "A 1 V fundamental and a 0.1 V second harmonic give about 10% distortion."),
        ("square", "Which harmonics make a square wave?",
         "The third, fifth, seventh and ninth harmonics stand out. The even harmonics are much smaller."),
    ]:
        data = load(name)
        spectrum, = data["spectra"]
        f = Figure(title, description, 487)
        f.axes((9, 10), [9, 9.25, 9.5, 9.75, 10], [-1, 0, 1], "Final cycle (V)", 78, 195)
        if name == "four":
            legend(f, [("V(A)", INK, True), ("V(OUT)", TEAL, False)], x=488, spacing=140)
            f.curve(window(samples(data, "V(A)", scale=1e3), 9, 10), INK, True)
        f.curve(window(samples(data, "V(OUT)", scale=1e3), 9, 10))
        f.text(424, 241, "Time (ms)", INK, 16, bold=True)
        f.axes((0.4, 9.6), range(1, 10), [0, 0.5, 1, 1.5], "Harmonic magnitude (V)", 285, 420)
        f.text(RIGHT, 272, f"THD   {spectrum['thd']:.2f}%", ORANGE, 16, "end", True)
        for i, value in enumerate(spectrum["magnitudes"][1:], 1):
            f.line(f.x(i), f.y(0), f.x(i), f.y(value), ORANGE if i == 1 else TEAL, 34)
            if value > 0.01:
                f.text(f.x(i), f.y(value) - 8, f"{value:.3f}", INK, 15, bold=True)
        f.save(name, "Frequency (kHz)")


def draw():
    diode_temperature()
    monte_carlo()
    jfet()
    hysteresis()
    frequency_response()
    noise()
    harmonics()
