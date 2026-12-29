# Audio Transformers for Beginners: Turns Ratio, Impedance & Isolation (Very Easy Audio Basics)

[All Very Easy Audio Basics](../index.md#very-easy-audio-basics) · [Previous: Microphones & Pickups ←](audio-basics-microphones-pickups.md)

> **One idea:** An audio transformer couples AC from one coil to another through a magnetic core, with no wire connection between them. It steps voltage up or down by the **turns ratio**, steps impedance by the **square** of that ratio, and can break a ground loop while passing the audio signal.

![Two-panel plot: reflected primary impedance versus transformer turns ratio for an 8 Ohm load, and bass response for 2 H, 10 H and 50 H primary inductance with equal 2.5 kOhm source and reflected load.](../figures/audio-basics-audio-transformers-plot.svg)

---

## If You're Still Confused, Start With These Six Sentences

1. **A transformer couples AC through a magnetic core.** Primary and secondary are not electrically connected, so DC does not pass.
2. **Voltage ratio equals the turns ratio.** With `n = N_primary / N_secondary`, the secondary voltage is `1/n` of the primary voltage.
3. **Current ratio is the inverse.** A step-down transformer steps current up by the same factor, so ideal power stays constant.
4. **Impedance scales by the square of the turns ratio.** An 8 Ω speaker looks like about 2.5 kΩ at the primary of a 17.68:1 transformer.
5. **Finite primary inductance sets the bass limit.** Low-frequency response rolls off around `(R_source || R_load) / (2π L_primary)`; leakage inductance and winding capacitance limit treble.
6. **Isolation transformers can break signal ground loops.** They pass audio magnetically, but you must never disconnect the mains safety earth.

---

<details>
<summary><strong>Plain-English word decoder (click to expand)</strong></summary>

| Word | Plain-English meaning | Example in this guide |
| --- | --- | --- |
| **Primary winding** | The coil driven by the source or amplifier. | A tube plate drives a 2.5 kΩ primary. |
| **Secondary winding** | The coil connected to the load. | An 8 Ω speaker connects to the secondary. |
| **Turns ratio (`n`)** | Primary turns divided by secondary turns: `N_p / N_s`. | `n = 17.68` means 17.68 primary turns for every secondary turn. |
| **Reflected impedance** | The load seen at the primary after the secondary load is scaled by `n²`. | An 8 Ω speaker becomes `17.68² × 8 Ω ≈ 2,500 Ω`. |
| **Magnetizing inductance (`L_p`)** | The inductance of the primary winding with the secondary open. | Too little `L_p` rolls off bass and distorts low notes. |
| **Leakage inductance** | Tiny inductance caused by magnetic flux that does not link both windings perfectly. | Limits high-frequency response and adds phase shift. |
| **Insertion loss** | The small signal loss across a real transformer, usually quoted in dB. | A good line transformer might lose 0.5–1 dB. |
| **Isolation transformer** | A 1:1 transformer used to pass audio while keeping two ground systems separate. | A DI box's signal-side "ground lift" uses one. |

</details>

---

## 1. Turns Ratio in Three Lines

![Two-panel schematic of a 17.68:1 output transformer reflecting an 8 ohm speaker to 2.5 kOhm at the primary, plus the primary inductance bass-limit model and 1:1 ground-loop isolation.](../figures/audio-basics-audio-transformers-diagram.svg)

For an ideal transformer driven by AC:

```text
V_secondary / V_primary = N_s / N_p = 1 / n

I_secondary / I_primary = N_p / N_s = n

Z_primary = n² × Z_secondary
```

where `n = N_p / N_s` is the primary-to-secondary turns ratio. Power is conserved:

```text
V_primary × I_primary = V_secondary × I_secondary
```

### Worked Example: Matching an 8 Ω Speaker to a 2.5 kΩ Tube Stage

Suppose a tube stage wants to see a `2.5 kΩ` load and must drive an `8 Ω` speaker. The required turns ratio is:

```text
n = √(2,500 Ω / 8 Ω) = √312.5 = 17.68
```

With `1 V RMS` on the primary:

```text
V_secondary = 1 V / 17.68 = 56.6 mV RMS
I_secondary = 56.6 mV / 8 Ω = 7.07 mA RMS
I_primary   = 7.07 mA / 17.68 = 0.400 mA RMS
Z_primary   = 1 V / 0.400 mA = 2,500 Ω
```

The transformer did not create power. It traded **high voltage and low current** on the primary for **low voltage and high current** on the secondary.

---

## 2. SPICE Check 1: Confirm the Turns Ratio and Reflected Load

```spice
* 17.68:1 output transformer driving an 8 Ohm load
.PARAM n=17.68 lp=100
VIN in 0 AC 1
R_SRC in pri 0.01
L_PRI pri 0 {lp}
L_SEC out 0 {lp/(n*n)}
K_XFMR L_PRI L_SEC 1
R_LOAD out 0 8
.AC LIN 1 1k 1k
.MEAS AC v_sec FIND VM(out) AT=1k
.END
```

`L_PRI` and `L_SEC` are the winding inductances. The inductance ratio is `L_PRI / L_SEC = n²`, so SPICE's coupled inductors give the same turns ratio. `K_XFMR` couples them with coefficient `1` in this simplified model. `R_SRC = 0.01 Ω` is only a tiny series resistance so an ideal voltage source is not connected directly across an ideal inductor at DC.

SPICE reports:

| Quantity | Expected | SPICE |
| --- | ---: | ---: |
| Secondary voltage for 1 V RMS primary | 56.56 mV | **0.05656 V** |
| Reflected primary load with 8 Ω secondary | 2,500 Ω | `n² × 8 Ω = 2,500 Ω` |

The secondary voltage is the turns ratio at work. The 8 Ω speaker is what makes the tube see 2.5 kΩ.

---

## 3. Why Real Transformers Have a Bass Limit

A real transformer does not have infinite primary inductance. The primary winding is an inductor `L_p`; at low frequency its reactance `X_L = 2π f L_p` gets small and steals signal current instead of transferring it to the secondary.

With a source resistance `R_s` and a reflected secondary load `R_ref`:

```text
R_parallel ≈ R_s || R_ref

f_-3dB ≈ R_parallel / (2π × L_p)
```

For `R_s = 2.5 kΩ` and `R_ref = 2.5 kΩ`, `R_parallel = 1.25 kΩ`.

```spice
* Real output transformer bass limit from finite magnetizing inductance
.PARAM lp=10
VIN in 0 AC 1
R_SRC in pri 2.5k
L_PRI pri 0 {lp}
L_SEC out 0 {lp/(17.68*17.68)}
K_XFMR L_PRI L_SEC 1
R_LOAD out 0 8
.STEP PARAM lp LIST 2 10 50
.AC DEC 20 20 20k
.MEAS AC v_20h FIND VM(out) AT=20
.MEAS AC v_1k FIND VM(out) AT=1k
.END
```

The source resistance and reflected load divide the input by two before the turns ratio, so the midband secondary voltage is about `0.5 V / 17.68 = 28.3 mV`, not `56.6 mV`. What matters for the bass limit is how much the 20 Hz output falls compared with 1 kHz:

| Primary inductance `L_p` | `v_20h` | `v_1k` | 20 Hz relative to 1 kHz | Predicted `f_-3dB` |
| ---: | ---: | ---: | ---: | ---: |
| 2 H | 5.57 mV | 28.15 mV | **−14.1 dB** | 99.5 Hz |
| 10 H | 20.05 mV | 28.28 mV | **−3.0 dB** | 19.9 Hz |
| 50 H | 27.74 mV | 28.28 mV | **−0.2 dB** | 4.0 Hz |

A 2 H primary inductance rolls off hard across the bass range. 10 H reaches the −3 dB point right at 20 Hz. 50 H is essentially flat across the audio band. Real output transformers use large, expensive cores and many turns to get enough `L_p`; this is one reason tube amplifiers with output transformers are heavy.

---

## 4. What Else Real Transformers Do

| Real effect | Electrical cause | What you notice |
| --- | --- | --- |
| **Treble roll-off** | Leakage inductance and winding capacitance form a low-pass filter. | Cymbals lose air; square waves get rounded; phase shifts at high frequency. |
| **Insertion loss** | Copper winding resistance and core losses. | Output is slightly lower than the ideal turns ratio predicts. |
| **Core saturation** | Too much magnetic flux, especially from DC current. | Bass distorts or disappears at high level. A single-ended output transformer needs an air gap; push-pull cancels DC flux in the core. |
| **Frequency-dependent load reflection** | A speaker's impedance changes with frequency, not a constant 8 Ω. | The primary impedance moves too, so the amplifier sees a different load at bass resonance and in the treble. |
| **Hum pickup** | The core and windings can pick up magnetic fields from power transformers and dimmers. | Distance, orientation, and shielding matter. |

A transformer is therefore a **band-limited impedance and voltage converter**, not a perfect mathematical ratio. Check its turns ratio, reflected impedance, bass inductance, insertion loss, maximum level, and frequency response together.

### Isolation Transformers and Ground Loops

A **1:1 isolation transformer** is wired between two audio devices to pass the signal magnetically while keeping their signal grounds separate. This can break a ground loop that causes 60/50 Hz hum. In a DI box, the ground-lift switch disconnects the **signal-side** ground while the mains safety earth stays connected.

- Use a transformer rated for the signal level and impedance (for example, a `600 Ω : 600 Ω` line transformer).
- Never disconnect or "lift" the mains safety earth to solve hum. Follow the [Grounding & Balanced XLR Guide](audio-grounding-balanced-hum-junior-guide.md).
- Isolation transformers also have a bass limit; a small cheap transformer may have weak low-frequency response even when its turns ratio is 1:1.

---

## 5. Try It Yourself

1. In the first netlist, change `n` to `10` and keep the 8 Ω load. What primary impedance does the source see, and what secondary voltage do you expect for a 1 V RMS input?
2. In the second netlist, try `lp = 20`. Predict the 20 Hz output from `R_parallel / (2π L_p)` before running.
3. Add a 4 Ω speaker in place of `R_LOAD`. What turns ratio would reflect it to 2.5 kΩ? Which tap of a real output transformer would you use?

## 6. Remember This

- Voltage ratio is `n`, current ratio is `n`, impedance ratio is `n²`.
- A `17.68:1` transformer reflects an 8 Ω speaker as about `2.5 kΩ` at the primary.
- More primary turns help at low frequency, but increase size, cost, and winding capacitance.
- Real transformers add leakage inductance, winding capacitance, insertion loss, and saturation limits.
- Isolation transformers can break signal ground loops; mains safety earth must stay connected.

## Where to Go Next

- [Output & Power Transformers for Tube Amps](tube-output-power-transformer-junior-guide.md) — a deeper tube-amplifier transformer tour.
- [Audio Amplifier Classes & Topologies](audio-amplifier-classes-junior-guide.md) — why tubes use output transformers and most transistors do not.
- [Audio Cables, Ground Loops & Balanced XLR](audio-grounding-balanced-hum-junior-guide.md) — DI boxes, isolation, and safe ground lifting.
- [All Very Easy Audio Basics](../index.md#very-easy-audio-basics) — return to the series index.
