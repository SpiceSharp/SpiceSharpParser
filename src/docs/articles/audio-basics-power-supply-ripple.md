# Clean Power for Audio: Rectifier, Ripple, Reservoir & PSRR (Very Easy Audio Basics)

[All Very Easy Audio Basics](../index.md#very-easy-audio-basics) · [Previous: Negative Feedback ←](audio-basics-negative-feedback.md) · [Next: Microphones & Pickups →](audio-basics-microphones-pickups.md)

> **One idea:** An audio circuit needs steady DC, but the wall gives AC. A rectifier turns AC into pulses, a reservoir capacitor fills the gaps, and the remaining wiggle — **ripple** — is reduced further by bigger capacitance, filtering, regulation, and the circuit's own **power-supply rejection ratio (PSRR)**.

![Two-panel plot: full-wave ripple voltage versus reservoir capacitance with SPICE points at 47, 220 and 1000 microfarads, and output ripple after 0, 20, 40 and 60 dB of supply rejection.](../figures/audio-basics-power-supply-plot.svg)

---

## If You're Still Confused, Start With These Six Sentences

1. **An audio circuit runs on steady DC, but the wall gives AC.** A transformer, rectifier, and reservoir capacitor convert AC into DC.
2. **The bridge rectifier sends both AC halves in the same direction.** The result is a pulse train, not a flat battery voltage.
3. **The reservoir capacitor fills the gaps between pulses.** The leftover sag is ripple, and it repeats at 100 Hz for 50 Hz mains or 120 Hz for 60 Hz mains.
4. **Ripple falls as capacitance rises.** Roughly, `V_ripple ≈ I_load / (2 × f_line × C)`: double the capacitance for half the ripple.
5. **Filtering and PSRR reduce what remains.** A post-filter removes tens of dB, and `PSRR` says how much rail ripple reaches the circuit output.
6. **Layout and safety still matter.** Keep charging pulses away from sensitive grounds, put small decoupling capacitors near chips, and never disconnect mains safety earth.

---

> **Mains safety first:** This article models a low-voltage secondary circuit. Real mains wiring is dangerous. Never work on a live supply, never lift the safety-earth pin to cure hum, and use an enclosed, fused, properly rated transformer or certified power adapter. If you are not trained for mains work, buy a ready-made DC supply.

---

<details>
<summary><strong>Plain-English word decoder (click to expand)</strong></summary>

| Word | Plain-English meaning | Why it matters here |
| --- | --- | --- |
| **Transformer** | Two coils on a magnetic core that step AC voltage up or down and isolate the secondary from mains. | A 12 V transformer secondary is much safer to model than 230 V mains. |
| **Bridge rectifier** | Four diodes that steer both halves of the AC wave into the same DC direction. | Produces a pulsating DC output with a 100 Hz or 120 Hz pulse rate. |
| **Reservoir (filter) capacitor** | A large capacitor after the rectifier that stores charge between pulses. | Larger capacitance means less voltage droop, therefore less ripple. |
| **Ripple** | The small periodic voltage wiggle left on a DC rail. | At 50 Hz mains, full-wave ripple is 100 Hz; at 60 Hz mains it is 120 Hz. |
| **Bulk capacitance** | The large `µF` or `mF` capacitors that store energy for the whole circuit. | Supplies low-frequency current and reduces ripple. |
| **Decoupling capacitor** | A small capacitor placed right next to an integrated circuit's power pins. | Supplies fast local current pulses and helps prevent oscillation. |
| **PSRR** | Power-Supply Rejection Ratio: how many dB of rail ripple the circuit removes from its output. | `60 dB` means the output sees 1/1000 of the rail ripple. |
| **Linear regulator** | An active circuit that holds its output at a fixed DC voltage while wasting excess voltage as heat. | Reduces ripple and holds voltage steady, but needs input voltage headroom. |

</details>

---

## 1. From Wall AC to a Quiet DC Rail

A simple linear audio supply has three jobs — step down and isolate the AC secondary, rectify both halves, and smooth the ripple into a quiet DC rail:

![Schematic of a linear audio power supply with 12 V AC secondary, 4-diode bridge rectifier, reservoir capacitor, RC post-filter, and stage-by-stage ripple waveforms.](../figures/audio-basics-power-supply-diagram.svg)

Suppose the transformer secondary is **12 V RMS at 50 Hz**. The peak voltage is:

```text
V_peak = 12 V × √2 = 16.97 V
```

The bridge has two diode drops in series with the load, so the capacitor charges to roughly `16.97 V − 1.4 V ≈ 15.6 V`. Between charging pulses, the load drains the capacitor and the voltage sags. That sag is **ripple**.

For a full-wave rectifier, a quick estimate is:

```text
V_ripple(peak-to-peak) ≈ I_load / (2 × f_line × C)
```

where `f_line` is the mains frequency (`50 Hz` or `60 Hz`). At 50 Hz, the ripple repeats at `2 × 50 = 100 Hz`; at 60 Hz it repeats at `120 Hz`.

---

## 2. SPICE Check 1: Does a Bigger Capacitor Help?

```spice
* Full-wave bridge rectifier with three reservoir capacitors
.PARAM cfilter=220u
V_SEC src sec_b SIN(0 16.97 50)
R_SEC src sec_a 0.5
D1 sec_a out DBRIDGE
D2 sec_b out DBRIDGE
D3 0 sec_a DBRIDGE
D4 0 sec_b DBRIDGE
C_FILT out 0 {cfilter}
R_LOAD out 0 1k
.MODEL DBRIDGE D(IS=1e-9 N=1.2 RS=0.05 CJO=10p)
.STEP PARAM cfilter LIST 47u 220u 1000u
.OPTIONS reltol=1e-3 method=gear itl4=100
.TRAN 20u 1.2 0 20u
.MEAS TRAN v_avg AVG V(out) FROM=1.1 TO=1.2
.MEAS TRAN v_pp PP V(out) FROM=1.1 TO=1.2
.SAVE V(out)
.END
```

The `.STEP` changes only the reservoir capacitor. `R_SEC` and `RS` represent small winding and diode resistances, which keep the model realistic and help the simulator converge during the brief charging pulses.

| Reservoir capacitor | SPICE average DC | SPICE ripple `v_pp` | Estimate `I / (100 × C)` |
| ---: | ---: | ---: | ---: |
| 47 µF | 14.74 V | **2.46 V** | 3.3 V |
| 220 µF | 15.53 V | **0.61 V** | 0.70 V |
| 1,000 µF | 15.64 V | **0.14 V** | 0.15 V |

The estimate is conservative at 47 µF because the load current and capacitor discharge path are not constant and the capacitor recharges for part of every cycle. The direction is clear: going from 47 µF to 1,000 µF cuts ripple by about **18×** and raises the average DC voltage closer to the peak.

**What changes what:**

- **Bigger C** → less ripple, but more inrush current at turn-on and a larger physical part.
- **Lighter load** → less ripple for the same capacitor.
- **Higher mains frequency / full-wave rectification** → ripple repeats at 100 Hz or 120 Hz instead of 50 Hz or 60 Hz.
- **More diode drop** → slightly lower DC output and more heat under heavy load.

---

## 3. SPICE Check 2: Filtering the Ripple After the Rectifier

A large capacitor is not the only tool. A small series resistor followed by another capacitor makes a low-pass filter for the rail. This is the same `RC` filter used for audio signals, just aimed at 100 Hz ripple instead of music:

```spice
* RC post-filter for 100 Hz rail ripple
V_RAIL dirty 0 DC 12 AC 1
R_FILT dirty clean 100
C_FILT clean 0 1000u
R_LOAD clean 0 1k
.AC LIN 1 100 100
.MEAS AC ripple_in FIND VM(dirty) AT=100
.MEAS AC ripple_out FIND VM(clean) AT=100
.END
```

At 100 Hz, the 1,000 µF capacitor has reactance:

```text
X_C = 1 / (2π × 100 Hz × 1000 µF) ≈ 1.59 Ω
```

Together with the 100 Ω resistor, the AC divider gives `ripple_out / ripple_in ≈ 0.0159`, or **−36 dB**. SPICE reports `0.015913 V` at `clean` for a `1 V` AC test on `dirty`.

The DC drop is the price: about 10.9 mA flowing through 100 Ω loses about **1.09 V** of DC headroom. This works well for a preamp drawing a few milliamps; a power amplifier drawing amps would waste far too much power and heat in a 100 Ω resistor. Real high-current supplies use a regulator, capacitance multiplier, or switching converter after the bulk capacitor.

---

## 4. SPICE Check 3: PSRR — How Much Ripple Reaches the Output?

Even a clean-looking rail can carry millivolts of ripple. PSRR tells you how much the circuit attenuates it:

```text
PSRR (dB) = 20 × log10(V_ripple_on_rail / V_ripple_at_output)

V_out,ripple = V_rail,ripple / 10^(PSRR / 20)
```

A tiny amplifier model with a `10×` audio gain and an intentionally adjustable supply-coupling term makes the arithmetic visible:

```spice
* Output ripple versus power-supply rejection ratio
.PARAM psrr=20
VIN in 0 AC 0
V_RAIL rail 0 DC 12 AC 0.1
E_AMP out 0 VALUE={10*V(in)+V(rail)/(10**(psrr/20))}
R_LOAD out 0 10k
.STEP PARAM psrr LIST 0 20 40 60
.AC LIN 1 100 100
.MEAS AC v_out FIND VM(out) AT=100
.END
```

The `0.1 V AC` source on `rail` represents **100 mV of 100 Hz ripple**. The `.STEP` sweeps the rejection ratio:

| PSRR | Output ripple `v_out` | Reduction |
| ---: | ---: | ---: |
| 0 dB | 100 mV | none |
| 20 dB | 10 mV | 10× |
| 40 dB | 1 mV | 100× |
| 60 dB | 0.1 mV | 1,000× |

A circuit with 60 dB PSRR does not need a perfect rail: `100 mV` of ripple becomes `0.1 mV` at the output. A circuit with only 20 dB PSRR can turn a tolerable supply into audible 100 Hz hum. Modern audio op-amps and regulators often provide strong PSRR, but it falls with frequency, so local decoupling still matters.

---

## 5. Bulk vs Local Decoupling

A power supply is not finished at the reservoir capacitor. Real audio circuits need **both** slow energy storage and fast local charge:

| Capacitor | Typical value | Job |
| --- | ---: | --- |
| Transformer-side reservoir | 1,000–10,000 µF | Holds up the rail between 100/120 Hz pulses and supplies low-frequency current. |
| Rail RC or regulator capacitor | 100–1,000 µF | Filters ripple after the bulk stage and lowers the rail's AC impedance. |
| Local decoupling | 100 nF–10 µF | Sits right next to an op-amp or transistor supply pin and supplies fast current spikes. |

Without local decoupling, a high-speed op-amp can see a long, inductive path back to the reservoir capacitor and oscillate. Put the small capacitor close to the chip, with a short return to the same ground reference.

### Grounding Still Counts

A big charging pulse returns to the transformer through the rectifier and reservoir capacitor. If a sensitive preamp shares that same ground wire, the pulse voltage drop becomes hum even if the capacitors are huge. Route charging-current returns separately and join them at one reference point — the **star ground** described in the [Grounding & Balanced XLR Guide](audio-grounding-balanced-hum-junior-guide.md). Never fix hum by disconnecting the mains safety earth.

---

## 6. Try It Yourself

1. Change the mains frequency in the first netlist from `50` to `60`. Does the ripple frequency become 120 Hz, and what happens to `v_pp`?
2. Change the load from `1k` to `2k`. How much does the ripple fall? Compare with the estimate `I / (100 C)`.
3. Set `psrr` in the third netlist to `30` and `50`. What output ripple do you predict before running?

## 7. Remember This

- **Rectifier** turns AC into pulses; **reservoir capacitor** fills the gaps.
- Full-wave ripple repeats at twice the mains frequency: **100 Hz at 50 Hz**, **120 Hz at 60 Hz**.
- Ripple falls roughly as `1 / C`; double the capacitance for half the ripple, up to the limits of the real circuit.
- A post-filter resistor and capacitor can remove tens of dB of ripple, but drop DC voltage under load.
- PSRR tells you how much rail ripple survives inside the circuit; `20 dB` is 10× smaller, `60 dB` is 1,000× smaller.
- Bulk capacitance and local decoupling have different jobs; place small decoupling capacitors close to the chip.
- Keep mains safety earth connected. Solve hum with layout, balanced wiring, or signal isolation.

## Where to Go Next

- [Audio Circuits with SPICE Handbook](audio-circuits-spice-junior-handbook.md) — Chapter 10 puts a supply behind a real speaker amplifier.
- [Transistor Preamps: Quiet Rails](transistor-preamp-junior-guide.md) — an RC decoupler and PSRR in a discrete preamp.
- [Audio Noise, Hiss, Hum & Distortion](audio-noise-distortion-troubleshooter-junior-guide.md) — trace 100/120 Hz hum from rail to speaker.
- [Microphones & Pickups in SPICE](audio-basics-microphones-pickups.md) — the next basics article, including 48 V phantom power.
