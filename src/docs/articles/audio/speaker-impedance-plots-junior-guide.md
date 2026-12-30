# Reading speaker impedance and crossover plots

[Audio circuits](README.md) · [Interactive plots](../../interactive/speaker-impedance-plots-lab.html) · [Speaker and headphone response](speaker-headphone-response-junior-guide.md)

An 8 Ω loudspeaker can measure 30 Ω at one frequency and less than 7 Ω
at another. What current will the amplifier have to supply? Start with a
[sealed speaker](#measure-impedance-with-a-current-source), then compare
a [ported box](#compare-a-ported-box) and a [two-way crossover](#divide-the-signal-between-two-drivers).

## Measure impedance with a current source

A 1 A AC test current makes the terminal voltage magnitude in volts
numerically equal to the impedance magnitude in ohms. This is a linear
simulation with a convenient scale. Run the [file example](../../../../PROJECT_GUIDE.md#quick-example)
and compare the bare driver with a copy that has an extra resistor and
capacitor across it.

```spice
Real 8-Ohm Sealed Woofer Impedance Model and Zobel Compensation (1 A AC Test)
* Driving with 1 A AC means VM(node) = |Z(f)| in Ohms directly

* --- 1. Bare 8-Ohm Woofer (Re=6.4, Le=0.6mH, Resonance fs=65.3 Hz) ---
I_RAW 0 spk_raw DC 0 AC 1
RE_R  spk_raw n1_r 6.4
LE_R  n1_r    n2_r 0.6m
RES_R n2_r    0    24
LES_R n2_r    0    18m
CES_R n2_r    0    330u

* --- 2. Same Woofer + Voice-coil Zobel network (Rz = Re = 6.4 Ohm, Cz = Le/Re^2 = 14.65 uF) ---
I_ZOB 0 spk_zob DC 0 AC 1
RZ    spk_zob z_mid 6.4
CZ    z_mid   0     14.65u
RE_Z  spk_zob n1_z  6.4
LE_Z  n1_z    n2_z  0.6m
RES_Z n2_z    0     24
LES_Z n2_z    0     18m
CES_Z n2_z    0     330u

.AC DEC 50 20 20k
.MEAS AC z_peak_65  FIND VM(spk_raw) AT=65
.MEAS AC z_mid_300  FIND VM(spk_raw) AT=300
.MEAS AC z_raw_20k  FIND VM(spk_raw) AT=20k
.MEAS AC z_zob_20k  FIND VM(spk_zob) AT=20k
.END
```

| Frequency | Bare model | What to look for |
| --- | ---: | --- |
| 65 Hz | 30.08 Ω | A peak near resonance |
| 300 Hz | 6.54 Ω | A low impedance near the coil's DC resistance |
| 20 kHz | 75.65 Ω | The rise due to coil inductance |

At 20 kHz, the compensated branch reads **6.40 Ω**. At a fixed amplifier
voltage, lower impedance means higher current magnitude. For example,
8 V RMS at 300 Hz requires about `8 / 6.54 = 1.22 A RMS`. At 65 Hz
it requires only 0.266 A RMS.

## Key ideas

![Equivalent circuit showing the resistance and inductance of the coil followed by a parallel resonant branch.](../../figures/speaker-equivalent-circuit-diagram.svg)

- `RE_R` is the 6.4 Ω coil resistance. The nominal 8 Ω label describes
  a load class. It cannot replace `Z(f)` in a frequency sweep.
- `LE_R` models the coil inductance. Its reactance `2πfL` reaches about
  75.4 Ω at 20 kHz.
- `RES_R`, `LES_R` and `CES_R` form a parallel resonant branch representing
  the effect of diaphragm motion on electrical impedance. Its nominal
  resonance is `1 / (2π√(LC)) ≈ 65.3 Hz`.

## Reading the plots

![Sealed and ported impedance curves, phase and the compensated high-frequency load.](../../figures/speaker-impedance-phase-plot.svg)

Read magnitude and phase at the **same frequency**. Positive impedance
phase means voltage leads current. Negative phase means current leads.
For a sine wave, average real power is `Vrms × Irms × cos(phase)`.
Even a load with modest real power can demand large peak current.

To inspect phase in the first simulation, add `.PRINT AC VP(spk_raw)`
before `.END`. The test current has zero phase, so the voltage phase is
also the impedance phase. [`VP`](../ac.md) returns radians. Multiply by
`180 / π` for degrees.

### What the Zobel network corrects

A series resistor and capacitor in parallel with the driver give current
a second path at high frequencies. For a series resistance `Re` and
inductance `Le`, choose `Rz = Re` and `Cz = Le / Re²`. With 6.4 Ω and
0.6 mH that is 14.65 µF.

<details>
<summary>Why does the formula work?</summary>

Write `x = jωLe / Re`. The voice-coil branch has admittance
`1 / (Re × (1 + x))`. With the chosen values, the compensation branch
has admittance `x / (Re × (1 + x))`. Adding them gives `1 / Re`.
The full speaker also has the motional branch, so this cancellation is
exact only for the simplified series RL load. It does not remove a
mechanical resonance or prove that sound pressure is flat.

</details>

## Compare a ported box

Run the second netlist and locate the two peaks. This circuit uses two
parallel RLC groups in series to mimic the shape of the impedance curve.

```spice
Ported Bass-Reflex Speaker Double-Hump Impedance Sweep (f_B = 55 Hz Saddle)
I_PORT 0 spk_p DC 0 AC 1
RE_P   spk_p n1 6.4
LE_P   n1    n2 0.6m

* Lower box/port resonance peak (~34 Hz)
RM1 n2 n3 22
LM1 n2 n3 28m
CM1 n2 n3 780u

* Upper driver/box resonance peak (~88 Hz)
RM2 n3 0 26
LM2 n3 0 13m
CM2 n3 0 250u

.AC DEC 50 20 500
.MEAS AC z_peak_low  FIND VM(spk_p) AT=34
.MEAS AC z_saddle_fb FIND VM(spk_p) AT=55
.MEAS AC z_peak_high FIND VM(spk_p) AT=88
.END
```

| Frequency | Impedance | Position |
| --- | ---: | --- |
| 34 Hz | 28.64 Ω | Near the lower peak |
| 55 Hz | 9.96 Ω | Between the peaks |
| 88 Hz | 32.52 Ω | Near the upper peak |

These are three samples. For a precise minimum or peak, inspect the full
sweep. The electrical approximation alone cannot predict port noise,
cone excursion or room response.

## Divide the signal between two drivers

A crossover directs lower frequencies to the woofer and higher frequencies
to the tweeter. Here both filters see approximately 6.4 Ω. The simplified
woofer retains the voice coil and its compensation network. The tweeter
is a resistor.

```spice
2-Way Passive Linkwitz-Riley Crossover (2.5 kHz, Zobel-Flattened Woofer + Tweeter)
VAMP amp_in 0 DC 0 AC 1

* --- Woofer 2nd-Order Low-Pass (fc = 2.5 kHz, R = 6.4 Ohm -> L = R/(pi*fc) = 0.815 mH, C = 1/(4*pi*fc*R) = 4.97 uF) ---
L_LP amp_in woof 0.815m
C_LP woof   0    4.97u
* Series RL voice-coil model (Re=6.4, Le=0.6mH) flattened by exact Zobel (6.4 Ohm + 14.65 uF)
RZ_W woof   zw_m 6.4
CZ_W zw_m   0    14.65u
RE_W woof   lw_m 6.4
LE_W lw_m   0    0.6m

* --- Tweeter 2nd-Order High-Pass (fc = 2.5 kHz -> blocks dangerous bass) ---
C_HP amp_in twt  4.97u
L_HP twt    0    0.815m
RTWT twt    0    6.4

.AC DEC 40 50 20k
.MEAS AC woof_200hz FIND VM(woof) AT=200
.MEAS AC woof_2500  FIND VM(woof) AT=2500
.MEAS AC woof_10k   FIND VM(woof) AT=10k
.MEAS AC twt_200hz  FIND VM(twt)  AT=200
.MEAS AC twt_2500   FIND VM(twt)  AT=2500
.MEAS AC twt_10k    FIND VM(twt)  AT=10k
.END
```

| Frequency | Woofer voltage | Tweeter voltage |
| --- | ---: | ---: |
| 200 Hz | 0.994 V | 0.0064 V |
| 2.5 kHz | 0.500 V | 0.500 V |
| 10 kHz | 0.0589 V | 0.941 V |

![Crossover roll-off, phase and an illustrative combined speaker response.](../../figures/speaker-spl-crossover-plot.svg)

At the 2.5 kHz crossover, each branch is about −6 dB relative to the 1 V
input. The ideal second-order Linkwitz–Riley outputs differ by 180°.
For coincident drivers with matched responses, reversing one polarity
makes the two contributions add. Actual summation depends on driver phase,
sensitivity and relative acoustic delay. See [Siegfried Linkwitz on LR2
filters and mounted drivers](https://www.linkwitzlab.com/filters.htm).

## Repeat the 20 kHz measurement in C#

Use the [console setup](../intro.md#installation) and replace `Program.cs`.
This smaller check uses a coarser sweep and keeps the same upper endpoint.

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.Common;

const string netlist = """
    Zobel Flattening Quick Check
    I_RAW 0 spk_raw DC 0 AC 1
    RE_R spk_raw n1r 6.4
    LE_R n1r n2r 0.6m
    RES_R n2r 0 24
    LES_R n2r 0 18m
    CES_R n2r 0 330u
    I_ZOB 0 spk_zob DC 0 AC 1
    RZ spk_zob zm 6.4
    CZ zm 0 14.65u
    RE_Z spk_zob n1z 6.4
    LE_Z n1z n2z 0.6m
    RES_Z n2z 0 24
    LES_Z n2z 0 18m
    CES_Z n2z 0 330u
    .AC DEC 40 20 20k
    .MEAS AC z_raw_20k FIND VM(spk_raw) AT=20k
    .MEAS AC z_zob_20k FIND VM(spk_zob) AT=20k
    .END
    """;

var result = SpiceCompiler.CompileText(netlist);
if (!result.Success)
    throw new InvalidOperationException(string.Join(Environment.NewLine, result.Diagnostics));

foreach (var sim in result.Model.Simulations)
    sim.Execute(result.Model.Circuit);

foreach (var group in result.Model.Measurements.Values)
    foreach (var m in group)
        if (!m.Success)
            throw new InvalidOperationException($"Measurement failed for {m.Name} in {m.SimulationName}");

Console.WriteLine($"20 kHz |Z|: Bare Woofer = {result.Model.Measurements["z_raw_20k"].Single().Value:F2} Ω | With Zobel = {result.Model.Measurements["z_zob_20k"].Single().Value:F2} Ω");
```

## Check your understanding

In the crossover model, remove both `RZ_W` and `CZ_W`. Will the woofer
still present the same load near 2.5 kHz?

<details>
<summary>Estimate the change</summary>

The coil's reactance at 2.5 kHz is roughly 9.42 Ω. With 6.4 Ω resistance,
its magnitude is now about 11.4 Ω. The low-pass filter no longer sees the
resistive load assumed in the calculation. Check `woof_2500` again.

</details>

Continue with [speaker response](speaker-headphone-response-junior-guide.md),
[power-amplifier loading](transistor-amp-speaker-power-junior-guide.md),
[output resistance](transistor-vs-tube-audio-junior-guide.md) or
[transformer matching](../tubes/tube-output-power-transformer-junior-guide.md).
