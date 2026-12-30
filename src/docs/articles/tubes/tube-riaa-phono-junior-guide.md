# Tube lab 11 · Reading a phono equalization curve

[Open lab 11](../../interactive/tube-riaa-phono-lab.html) · [All labs](tube-circuits-junior-labs.md) · [← Lab 10 Guide](tube-soa-dissipation-junior-guide.md) · [Lab 12: Real-Time `.TRAN` →](tube-realtime-tran-junior-guide.md)

## First experiment

The AC source is 5 mV. Inspect the printed output at 20 Hz and 20 kHz and predict which end is attenuated more.

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

```spice
Passive RIAA network driven by ECC83 Stage 1 (R_out of first stage in series with R1)
.INCLUDE "standard-analog.lib"

* Stage 1: ECC83 phono input stage (47 kOhm input load)
VB b 0 250
VIN in 0 AC 5m
RIN in 0 47k
RK1 k1 0 1.5k
CK1 k1 0 100u
RP1 b p1 100k
X1 p1 in k1 ECC83

* Coupling cap + 4-part passive RIAA network (tuned for Stage 1 Rout ~ 38 kOhm)
CC1 p1 r_in 470n
R1 r_in r_out 200k     ; R1 + Rout (~38k) sets main bass/treble charging impedance
R2 r_out r_mid 26.1k   ; Forms 318 us midband zero with C1
C1 r_mid 0 12.2n       ; Sets 3180 us bass pole + 318 us mid zero
C2 r_out 0 3.3n        ; Contributes to the treble roll-off
RLOAD r_out 0 1Meg     ; Stage 2 ECC83 grid-leak resistor

.AC DEC 25 20 20k
.PRINT AC VDB(r_out)
.END
```

**Expected result** — The output is about −13.04 dBV at 20 Hz and −50.31 dBV at 20 kHz. These are levels relative to 1 V. Subtract the input level, about −46.02 dBV, to obtain voltage gain in dB.

## Key ideas

Playback equalization changes gain with frequency. The [nominal RIAA time constants](https://www.analog.com/media/en/technical-documentation/data-sheets/op27.pdf#page=16) of 3180, 318 and 75 µs correspond to roughly 50, 500 and 2122 Hz. This example includes the first stage’s output resistance and a 1 MΩ load. For a shape comparison, subtract the response at 1 kHz from every point and compare with the target curve.

## Reading the circuit and plots

Compare the response with the target at 1 kHz first. Then inspect the bass and treble departures. A constant difference in dB across the band represents an overall gain error, while a varying difference changes the tonal balance.

![Lab 11 plot showing vinyl recording cut, ECC83 RIAA playback mirror curve, and dead-flat 0 dB combined output on the left, plus RIAA accuracy errors when bass or treble capacitors drift on the right.](../../figures/tube-lab-riaa-phono-plot.svg)

![Lab 11 schematic of a dual-ECC83 vinyl phono preamp with a 47 kOhm cartridge input and passive 3180/318/75 us RIAA equalization network.](../../figures/tube-lab-riaa-phono-diagram.svg)

![Log-frequency RIAA mirror diagram showing how the vinyl lathe cutting curve and the complementary tube phono playback curve sum to a flat 0 dB audio response from 20 Hz to 20 kHz.](../../figures/tube-lab-riaa-eq-curve-diagram.svg)

## Try the interactive lab

[Open lab 11](../../interactive/tube-riaa-phono-lab.html). Compare playback with and without equalization in presets 1 and 2. In preset 3, increase the bass capacitor by 50% and find the frequency range with the largest deviation from the target.

## Check your understanding

Can those two endpoints prove compliance?

<details>
<summary>Answer (click to expand)</summary>

No. Measure deviations throughout the band, including the turnover frequencies. The circuit models one stage and a passive network. Cartridge loading and noise need separate tests.

</details>

## Related resources

- [EL34 Push-Pull HiFi Amplifier Cookbook](../../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md)
