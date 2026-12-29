"""Rebuild article plots from DocsFigures simulation samples. Python 3.11+, standard library."""
import math

import analog_audio_guides
import audio_article_diagrams
import audio_essentials_guides
import audio_specs_guide
import audio_thermal_diagrams
import audio_thermal_guides
import audio_handbook_guide
import characteristics
import easy_audio_basics_diagrams
import easy_audio_basics_guides
import html_explorer
import integration
import jfet_mosfet_audio_diagrams
import jfet_mosfet_audio_guides
import koren_guide
import matrices
import newton
import pentode_guide
import power_tubes_guide
import solver
import solver_lab_diagrams
import solver_labs_guide
import speaker_headphone_response_guide
import speaker_plots_guide
import transistor_amp_guide
import transistor_diagrams
import transistor_extra_figures
import transistor_preamp_guide
import transistor_vs_tube_guide
import transients
import triode_guide
import tube_extra_figures
import tube_lab_diagrams
import tube_labs_guide
import tube_topology_diagrams
import tube_topology_guides
import tubes
from plotting import Figure, OUTPUT, TEAL, ORANGE, INK, RIGHT, crossing, load, samples


def frequency():
    ticks = dict(enumerate(["1", "10", "100", "1k", "10k", "100k", "1M"]))
    data = load("ac")
    f = Figure("RC low-pass response", "At the 159 Hz cutoff the gain is −3 dB and phase lag is 45 degrees.", 460)
    cutoff = math.log10(1 / (2 * math.pi * 1e3 * 1e-6))
    for phase in (False, True):
        if phase:
            f.axes((0, 6), ticks, [-90, -60, -30, 0], "Phase (degrees)", 258, 392)
            points = [(math.log10(x), math.degrees(v)) for x, v in samples(data, "VP(OUT)")]
            mark, label = -45, "−45°"
        else:
            f.axes((0, 6), ticks, [-80, -60, -40, -20, 0], "Gain (dB)", 78, 212, False)
            points = [(math.log10(x), 20 * math.log10(v)) for x, v in samples(data, "VM(OUT)")]
            mark, label = -10 * math.log10(2), "159 Hz  ·  −3.01 dB"
        f.line(f.x(cutoff), f.y(points[-1][1]), f.x(cutoff), f.y(0), ORANGE, 1.6, True)
        f.curve(points)
        f.dot(f.x(cutoff), f.y(mark), ORANGE)
        f.text(f.x(cutoff) + 20, f.y(mark) - (10 if phase else 19), label, ORANGE, 16, "start", True)
    f.save("ac", "Frequency (Hz, logarithmic scale)")

    data = load("filter-sweep")
    f = Figure("Two resistor values, one capacitor", "With 1 µF, doubling R from 1 kΩ to 2 kΩ halves the cutoff.")
    f.axes((0, 6), ticks, [0, 0.25, 0.5, 0.75, 1], "Output magnitude (V)")
    for i, color in enumerate([TEAL, ORANGE]):
        trace = data["traces"][i]
        assert f"load={(i + 1) * 1000}" in trace["Name"]
        f.curve([(math.log10(x), v) for x, v in samples(data, "VM(OUT)", i)], color, i == 1)
        x = 515 + i * 139
        f.line(x, 58, x + 36, 58, color, 3, i == 1)
        f.text(x + 43, 63, f"{i + 1} kΩ", color, 16, "start", True)
    f.save("filter-sweep", "Frequency (Hz, logarithmic scale)")


def charging(measure):
    name = "meas" if measure else "tran"
    data = load(name)
    points = samples(data, "V(OUT)", scale=1e3)
    f = Figure("Measuring rise time" if measure else "Charging a 1 µF capacitor",
               "The output rises from 1 V to 9 V in 21.97 ms." if measure else
               "The output reaches about 6.32 V at 10 ms and approaches 10 V.")
    f.axes((0, 50), range(0, 51, 10), range(0, 11, 2), "V(OUT) in volts")
    f.curve(points)
    if measure:
        t1, t2 = (crossing(points, level) for level in [1, 9])
        duration = data["measurements"]["rise_time"] * 1000
        assert abs(t2 - t1 - duration) < 0.001
        for t, level, label in [(t1, 1, "TRIG"), (t2, 9, "TARG")]:
            x, y = f.x(t), f.y(level)
            f.line(x, y, x, f.y(4), ORANGE, 1.6, True)
            f.dot(x, y, ORANGE)
            f.text(x + 16, y + (26 if level == 9 else 6), f"{label}   {level} V", ORANGE, 15, "start", True)
        f.line(f.x(t1), f.y(4), f.x(t2), f.y(4), ORANGE, 2)
        f.text(f.x(14), f.y(4) - 12, f"{duration:.2f} ms", ORANGE, 16, bold=True)
    else:
        t, value = min(points, key=lambda p: abs(p[0] - 10))
        f.line(f.x(t), f.y(0), f.x(t), f.y(value), ORANGE, 1.6, True)
        f.dot(f.x(t), f.y(value), ORANGE)
        f.text(f.x(t) + 20, f.y(value) + 17, f"10 ms   ·   {value:.2f} V", ORANGE, 16, "start", True)
        f.dot(f.x(50), f.y(points[-1][1]))
        f.text(RIGHT - 10, f.y(8), f"50 ms   ·   {points[-1][1]:.2f} V", TEAL, 16, "end", True)
    f.save(name, "Time (ms)")


def sweeps():
    f = Figure("Current through the voltage source", "A 10 Ω resistor draws 1 A at +10 V. The source reports −1 A.")
    f.axes((-10, 10), range(-10, 11, 5), [-1, -0.5, 0, 0.5, 1], "I(V1) in amperes")
    points = samples(load("dc"), "I(V1)")
    f.curve(points)
    for x, y in points:
        f.dot(f.x(x), f.y(y))
    f.text(f.x(-2), f.y(0.76), "Source current enters the + terminal", INK, 15, "start")
    f.text(f.x(2), f.y(-0.8), "Source current leaves the + terminal", INK, 15, "end")
    f.save("dc", "Swept voltage (V)")

    f = Figure("Forward conduction of the 1N914 model", "The diode current is the negative of the saved source current.")
    f.axes((-1, 1), [-1, -0.5, 0, 0.5, 1], [0, 100, 200, 300], "Diode current, −I(V1) in mA")
    points = [(x, -1000 * v) for x, v in samples(load("diode"), "I(V1)")]
    f.curve(points)
    last = points[-1][1]
    f.dot(RIGHT, f.y(last), ORANGE)
    f.text(RIGHT - 22, f.y(last) + 7, f"{last:.0f} mA at +1 V", ORANGE, 16, "end", True)
    f.save("diode", "Anode-to-cathode voltage (V)")

    data = load("step")
    f = Figure("Voltage divider with three loads", "Increasing the lower resistor raises the output from 3 to 5 volts.")
    ticks = {0: "1 kΩ", 1: "2 kΩ", 2: "5 kΩ"}
    f.axes((-0.65, 2.65), ticks, range(7), "V(OUT) in volts")
    for i, load_ohms in enumerate((1000, 2000, 5000)):
        assert f"load={load_ohms}" in data["traces"][i]["Name"]
        value = samples(data, "V(OUT)", i)[0][1]
        f.line(f.x(i), f.y(0), f.x(i), f.y(value), TEAL, 88)
        f.text(f.x(i), f.y(value) - 10, f"{value:g} V", INK, 17, bold=True)
    f.save("step", "Lower resistance R2")


def timing(name, title, desc, signals, stop, spacing, high, unit):
    data = load(name)
    f = Figure(title, desc, 101 + 123 * len(signals))
    for i, signal in enumerate(signals):
        top = 72 + 123 * i
        f.axes((0, stop), range(0, stop + 1, spacing), [0, high], f"{signal} in volts",
               top, top + 81, i == len(signals) - 1)
        f.curve(samples(data, signal, scale=1e9 if unit == "ns" else 1e3),
                TEAL if i == len(signals) - 1 else INK)
        if name == "a-devices" and i == 2:
            for t, key in [(20, "q_after_set"), (40, "q_after_reset")]:
                value = data["measurements"][key]
                f.dot(f.x(t), f.y(value), ORANGE)
                f.text(f.x(t), f.y(2.1), f"{abs(value):.0f} V", ORANGE, 16, bold=True)
    if name == "voltage-delay":
        t1, t2 = (crossing(samples(data, s, scale=1e3), 0.5) for s in signals)
        assert abs((t2 - t1) / 1000 - data["measurements"]["propagation"]) < 1e-8
        f.line(f.x(t1), 112, f.x(t1), 163, ORANGE, 1.6, True)
        f.line(f.x(t2), 163, f.x(t2), 235, ORANGE, 1.6, True)
        f.line(f.x(t1), 163, f.x(t2), 163, ORANGE, 2)
        f.text(f.x((t1 + t2) / 2), 187, f"{t2 - t1:g} ms", ORANGE, 16, bold=True)
    f.save(name, f"Time ({unit})")


if __name__ == "__main__":
    OUTPUT.mkdir(exist_ok=True)
    frequency()
    charging(False)
    charging(True)
    sweeps()
    transients.draw()
    characteristics.draw()
    matrices.draw()
    newton.draw()
    integration.draw()
    solver.draw()
    tubes.draw()
    koren_guide.draw()
    triode_guide.draw()
    pentode_guide.draw()
    power_tubes_guide.draw()
    tube_labs_guide.draw()
    tube_lab_diagrams.draw()
    tube_extra_figures.draw()
    solver_labs_guide.draw()
    solver_lab_diagrams.draw()
    transistor_amp_guide.draw()
    transistor_preamp_guide.draw()
    transistor_diagrams.draw()
    transistor_extra_figures.draw()
    transistor_vs_tube_guide.draw()
    audio_specs_guide.draw()
    analog_audio_guides.draw()
    speaker_plots_guide.draw()
    speaker_headphone_response_guide.draw()
    audio_essentials_guides.draw()
    audio_article_diagrams.draw()
    audio_handbook_guide.draw()
    easy_audio_basics_diagrams.draw()
    easy_audio_basics_guides.draw()
    jfet_mosfet_audio_diagrams.draw()
    jfet_mosfet_audio_guides.draw()
    audio_thermal_diagrams.draw()
    audio_thermal_guides.draw()
    tube_topology_diagrams.draw()
    tube_topology_guides.draw()
    html_explorer.generate()
    timing("voltage-delay", "A pulse delayed by 2 ms", "The rising and falling edges shift by the same amount.",
           ["V(IN)", "V(OUT)"], 9, 1, 1, "ms")
    timing("mosfet", "CMOS inverter", "The output is low while the input is high, and high while the input is low.",
           ["V(IN)", "V(OUT)"], 40, 5, 3.3, "ns")
    timing("a-devices", "Set, hold and reset", "Q stays high after the set pulse ends. Reset returns Q to zero.",
           ["V(set)", "V(reset)", "V(q)"], 45, 5, 5, "ns")
