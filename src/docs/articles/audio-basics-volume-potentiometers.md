# Volume Knobs & Potentiometers: Linear vs Audio Taper (Very Easy Audio Basics)

[All Very Easy Audio Basics](../index.md#very-easy-audio-basics) · [Audio Handbook](audio-circuits-spice-junior-handbook.md) · [Next: Phase, Polarity & Summing →](audio-basics-phase-polarity-summing.md)

> **One idea:** A volume potentiometer is just two resistors sharing one wiper. A **linear** pot splits resistance evenly with rotation; an **audio-taper** pot puts much less resistance near the bottom so the loudness change feels natural to your ears.

![Two-panel plot: volume pot rotation versus output level for linear and audio taper, and treble response at the midpoint of 10 kOhm and 100 kOhm pots driving a 1 nF cable.](../figures/audio-basics-volume-pot-plot.svg)

---

## If You're Still Confused, Start With These Six Sentences

1. **A volume potentiometer is two resistors in one package.** Turning the knob moves the wiper, changing how much resistance sits above and below the output.
2. **An unloaded pot divides voltage in proportion to the lower resistor.** At half rotation, a linear pot outputs half the input voltage, which is −6 dB.
3. **Human hearing is roughly logarithmic.** An audio-taper pot gives about −18 dB at half rotation, so the knob feels useful across its whole travel.
4. **The wiper has its own source resistance.** It peaks near mid-rotation at about `R_pot / 4`: roughly 2.5 kΩ for a 10 kΩ pot or 25 kΩ for a 100 kΩ pot.
5. **That source resistance forms a low-pass filter with cable capacitance.** A 100 kΩ pot with 1 nF of cable loses about 10 dB at 20 kHz; a 10 kΩ pot loses only 0.4 dB.
6. **The next stage must not load the pot.** Keep its input impedance at least `10×` the pot value (ideally `100×`), or level and taper both change.

---

<details>
<summary><strong>Plain-English word decoder (click to expand)</strong></summary>

| Word | Plain-English meaning | Why it matters here |
| --- | --- | --- |
| **Potentiometer (pot)** | A resistor with a movable contact called a **wiper**. | Turning the knob changes how much resistance is above and below the wiper. |
| **Linear taper** | Resistance changes evenly with rotation. | Half rotation gives half resistance and about −6 dB. |
| **Audio taper (log taper)** | Resistance rises slowly near the bottom of the rotation. | Half rotation is closer to −18 dB, which matches how ears hear loudness. |
| **Wiper output resistance** | The resistance seen looking back into the wiper with the input turned down to zero. | It is highest at mid-rotation and forms a low-pass filter with cable capacitance. |
| **Loading** | The next stage draws current from the wiper and lowers the voltage. | Keep the next stage's input impedance much higher than the pot value. |
| **dB** | A logarithmic ratio: −6 dB is half the voltage. | Volume controls are judged in dB, not in raw resistance. |

</details>

---

## 1. What Is Inside a Volume Pot?

A potentiometer has three terminals: **input**, **wiper** (the output), and **ground**. At any knob position `x` from `0` to `1`, the pot acts like two resistors in series (`R_TOP = R_pot × (1 − x)` above the wiper and `R_BOT = R_pot × x` below), and at mid-rotation its wiper presents `R_pot / 4` source resistance into any cable capacitance:

![Schematic of a volume potentiometer divider and its midpoint R_pot/4 source resistance driving cable capacitance and next-stage load.](../figures/audio-basics-volume-pot-diagram.svg)

If nothing loads the wiper, the two resistors make a simple divider:

```text
V_out = V_in × R_BOT / (R_TOP + R_BOT)
      = V_in × x
```

So a **linear** 10 kΩ pot at half rotation puts 5 kΩ above and 5 kΩ below the wiper. You get `0.5 × V_in`, which is **−6 dB**.

### Why Linear Pots Feel Wrong for Volume

Human loudness perception is roughly logarithmic. Moving from half voltage (−6 dB) to full voltage (0 dB) is a big jump; moving from one-tenth voltage (−20 dB) to one-fifth voltage (−14 dB) is a smaller, more natural step at the quiet end.

An audio-taper pot therefore has a curve like `R_BOT / R_pot = x³` (real commercial tapers vary, but the shape is similar):

| Knob rotation | Linear fraction | Linear level | Audio taper `x³` | Audio-taper level |
| ---: | ---: | ---: | ---: | ---: |
| 10% | 0.100 | −20.0 dB | 0.001 | −60.0 dB |
| 25% | 0.250 | −12.0 dB | 0.0156 | −36.1 dB |
| 50% | 0.500 | −6.0 dB | 0.125 | −18.1 dB |
| 75% | 0.750 | −2.5 dB | 0.4219 | −7.5 dB |
| 90% | 0.900 | −0.9 dB | 0.729 | −2.7 dB |

At half rotation the audio taper is 12 dB quieter than the linear pot, even though the knob is in the same physical position.

---

## 2. SPICE Check: Linear vs Audio Taper

```spice
* Volume pot: linear vs cube-law audio taper
.PARAM x=0.5 rpot=10k
VIN in 0 DC 1
RTL in out_lin {rpot*(1-x)}
RBL out_lin 0 {rpot*x}
RTA in out_log {rpot*(1-x*x*x)}
RBA out_log 0 {rpot*x*x*x}
.STEP PARAM x LIST 0.1 0.25 0.5 0.75 0.9
.OP
.MEAS OP lin_out MAX V(out_lin)
.MEAS OP log_out MAX V(out_log)
.SAVE V(out_lin) V(out_log)
.END
```

The `.STEP` runs the same circuit at five knob positions. Because each wiper is unloaded, `lin_out` is exactly `x` and `log_out` is exactly `x³`:

| `.STEP` position | `lin_out` | `log_out` |
| ---: | ---: | ---: |
| 0.10 | 0.100 V | 0.001 V |
| 0.25 | 0.250 V | 0.0156 V |
| 0.50 | 0.500 V | 0.125 V |
| 0.75 | 0.750 V | 0.422 V |
| 0.90 | 0.900 V | 0.729 V |

**Read the middle row:** at the same 50% setting, the linear pot gives 0.500 V and the audio-taper pot gives 0.125 V. That is the difference between a volume control that feels "all up front" and one that spreads useful adjustment across the rotation.

---

## 3. The Hidden Trap: A Pot Is Also a Resistor Source

At mid-rotation, a pot has `R_TOP = R_pot / 2` above the wiper and `R_BOT = R_pot / 2` below it. From the wiper's point of view, those two paths to ground are in parallel:

```text
R_wiper ≈ R_TOP || R_BOT
        ≈ R_pot / 4      (worst case, near mid-rotation)
```

A **10 kΩ pot** therefore looks like about **2.5 kΩ** at mid-rotation. A **100 kΩ pot** looks like about **25 kΩ**. Add a cable with `C = 1 nF` and you get a low-pass corner:

```text
f_c = 1 / (2π × R_wiper × C)
```

- 10 kΩ pot: `f_c ≈ 64 kHz` — safely above the audio band.
- 100 kΩ pot: `f_c ≈ 6.4 kHz` — starts rolling off audible treble.

### SPICE Check: Midpoint Treble Loss

```spice
* Midpoint volume pot with 1 nF cable and 1 MOhm load
.PARAM rpot=10k rload=1Meg ccab=1n
VIN in 0 DC 0 AC 1
R_TOP in out {rpot*0.5}
R_BOT out 0 {rpot*0.5}
R_LOAD out 0 {rload}
C_CABLE out 0 {ccab}
.STEP PARAM rpot LIST 10k 100k
.AC DEC 20 100 20k
.MEAS AC v_1k FIND VM(out) AT=1k
.MEAS AC v_20k FIND VM(out) AT=20k
.SAVE VM(out)
.END
```

| Pot value | `v_1k` | `v_20k` | Loss from 1 kHz to 20 kHz |
| ---: | ---: | ---: | ---: |
| 10 kΩ | 0.4987 V | 0.4760 V | −0.4 dB |
| 100 kΩ | 0.4822 V | 0.1516 V | −10.1 dB |

The 10 kΩ pot stays almost flat across the audio band. The 100 kΩ pot loses about **10 dB at 20 kHz** into just 1 nF of cable. A short, low-capacitance cable and a 10 kΩ pot (or a buffer after the pot) avoid this tone change.

### Loading by the Next Stage

Do not forget the input impedance of the next stage. At half rotation, a 100 kΩ pot driving a 10 kΩ input gives:

```text
R_BOT,loaded = 50 kΩ || 10 kΩ = 8.33 kΩ
V_out / V_in = 8.33 / (50 + 8.33) = 0.143   (−16.9 dB)
```

That is **much lower** than the expected 0.500, and the loudness curve gets bent at the same time. Keep the next stage's input impedance at least `10×` the pot value (ideally `100×`):

- 10 kΩ pot → 100 kΩ or higher input impedance.
- 100 kΩ pot → 1 MΩ input impedance.
- For a guitar with a passive 250 kΩ or 500 kΩ volume pot, use a 1 MΩ instrument input.

---

## 4. Try It Yourself

1. Change `R_TOP` and `R_BOT` in the first netlist from `x` to `x³` for the linear channel. Which knob position now gives −6 dB?
2. Change `rpot` in the second netlist to `1Meg`. At what frequency does the treble response fall by 3 dB?
3. Add `R_LOAD out 0 10k` to the 100 kΩ midpoint circuit. How much does the 1 kHz output drop?

## 5. Remember This

- A pot is a variable voltage divider; **linear** means `x`, **audio taper** means roughly `x³` in this guide.
- Audio taper spreads useful volume adjustment across the knob; linear feels loud too early.
- Mid-rotation wiper resistance is about **R_pot / 4**, so high-value pots are sensitive to cable capacitance.
- Keep the next stage's input impedance much larger than the pot value, or loading changes both level and taper.
- If a volume control dulls the treble, check the pot value, cable capacitance, and input impedance before blaming the amplifier.

## Where to Go Next

- [Analog Audio Signal Chain, Levels & Impedance](analog-audio-signal-chain-levels-junior-guide.md) — why `10×` impedance bridging matters everywhere.
- [Decibels & Gain Staging](decibels-gain-staging-junior-guide.md) — read −6 dB and −18 dB without a calculator.
- [Audio Circuits with SPICE Handbook](audio-circuits-spice-junior-handbook.md) — start from Lab 1 if you are new to netlists.
- [Phase, Polarity & Summing](audio-basics-phase-polarity-summing.md) — what happens when two signals meet.
