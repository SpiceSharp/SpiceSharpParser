# Active Baxandall Audio Bass and Treble Tone Control

This circuit is a classic active inverting Baxandall shelving equalizer built
around a `10 MHz` gain-bandwidth op-amp macromodel. Separate bass (`CB1`, `CB2`)
and treble (`CT1`, `CT2`) RC feedback branches deliver independent low-frequency
and high-frequency shelves (`+13.6 dB` at `20 Hz`, `−1.5 dB` at `1 kHz`, and
`+8.8 dB` at `20 kHz`) with clean `0.057%` midband distortion.

| Property | Value |
| --- | --- |
| Requires | `SpiceSharp-Parser` |
| Dialect | Portable-style SPICE |
| Analyses | OP, AC, TRAN, FOUR |
| Difficulty | Medium |
| Verified with | SpiceSharpParser repository tests |

## Design Targets

| Target | Value |
| --- | ---: |
| Op-amp open-loop GBW | `10 MHz` (`100 dB` DC gain) |
| Load impedance | `10 kΩ` |
| Nominal input | `1 V` peak at `1 kHz` (`100 Ω` source) |
| Bass shelf (`20–40 Hz`) | `+12 to +14 dB` boost (`4.0 to 5.2 V/V`) |
| Midband (`1 kHz`) | Near unity (`0.78 to 0.92 V/V`) |
| Treble shelf (`10–20 kHz`) | `+7 to +10 dB` boost (`2.2 to 3.1 V/V`) |
| Midband `1 kHz` THD | Below `0.15%` |

## Schematic

![Active Baxandall audio bass and treble tone control schematic](schematic.svg)

All 18 netlist components and node names match
[`opamp-baxandall-tone-control.cir`](opamp-baxandall-tone-control.cir). The
upper branch (`R1`, `RBP1/2`, `CB1/2`, `R2`, `R3`) shapes the bass shelf, while
the lower branch (`CT1`, `RTP1/2`, `CT2`) shapes the treble shelf around the
virtual-ground summing node `inv`.

## Runnable Netlist

The complete netlist is in
[`opamp-baxandall-tone-control.cir`](opamp-baxandall-tone-control.cir). The
dual-shelf tone network around the inverting node `inv` is:

```spice
R1 in bn1 10k
RBP1 bn1 bw 10k
RBP2 bw bn2 90k
CB1 bn1 bw 22n
CB2 bw bn2 22n
R2 bn2 out 10k
R3 bw inv 10k
CT1 in tn1 2.2n
RTP1 tn1 inv 10k
RTP2 inv tn2 90k
CT2 tn2 out 2.2n
```

## How It Works

Because the op-amp's non-inverting input is grounded, negative feedback pins
node `inv` at `0.000 V` (virtual ground). Any current pushed into `inv` from
the input must be cancelled by equal and opposite current returned from `out`.

- **Bass shelf (`20–100 Hz`):** `CB1` and `CB2` (`22 nF`) act nearly open at
  low frequencies, so the wiper setting (`RBP1 = 10 kΩ` on the input side vs.
  `RBP2 = 90 kΩ` on the feedback side) forces `out` to swing roughly `5×` larger
  to balance `inv` (`+13.6 dB` boost at `20 Hz`).
- **Midband (`1 kHz`):** `CB1` and `CB2` bypass the bass potentiometer while
  `CT1` and `CT2` (`2.2 nF`, reactance `72 kΩ`) have not yet taken over,
  returning gain near unity (`0.84 V/V`).
- **Treble shelf (`10–20 kHz`):** `CT1` and `CT2` drop to `3.6–7.2 kΩ`, bringing
  the asymmetric treble potentiometer (`RTP1 = 10 kΩ` input vs. `RTP2 = 90 kΩ`
  feedback) into play for `+8.8 dB` boost at `20 kHz`.

## Design Calculations

At very low frequency (`f → 0`), ignoring `CT1`/`CT2` and `CB1`/`CB2`, the bass
shelf gain approaches the ratio of feedback-side to input-side resistance:

$$
|A_{v,\text{bass}}| \approx \frac{R_2 + R_{\text{BP2}}}{R_1 + R_{\text{BP1}}} = \frac{10\text{ k}\Omega + 90\text{ k}\Omega}{10\text{ k}\Omega + 10\text{ k}\Omega} = 5.0\text{ V/V}\ (+14.0\text{ dB})
$$

The bass turnover corner set by `RBP2` and `CB2` is:

$$
f_{\text{bass}} = \frac{1}{2\pi \cdot 90\text{ k}\Omega \cdot 22\text{ nF}} \approx 80\text{ Hz}
$$

The treble capacitor `CT1 = CT2 = 2.2 nF` transitions against the `10 kΩ` input
tap around:

$$
f_{\text{treble}} = \frac{1}{2\pi \cdot 10\text{ k}\Omega \cdot 2.2\text{ nF}} \approx 7.2\text{ kHz}
$$

## Simulation Setup

`.OP` verifies that virtual ground `inv` and output `out` sit at `0.000 V DC`.
`.AC` sweeps `10 Hz` to `100 kHz` (`40` points/decade) with a `1 V` AC input to
measure the full bass, midrange, and treble response. `.TRAN` simulates `10 ms`
of a `1 V` peak `1 kHz` sine (`5 µs` maximum timestep) and `.FOUR 1k V(out)`
checks linear harmonic distortion.

![Verified Active Baxandall Bass and Treble Tone Control response summary](response.svg)

## Verified Measurements

| Measurement | Expected range | Verified result |
| --- | ---: | ---: |
| Inverting node DC (`inv_dc`) | −5 to +5 mV | 0.000 mV |
| Output DC (`out_dc`) | −5 to +5 mV | 0.000 mV |
| Gain at 20 Hz (`gain_20hz`) | 4.4 to 5.2 V/V | 4.781 V/V |
| Gain at 40 Hz (`gain_40hz`) | 4.0 to 4.7 V/V | 4.313 V/V |
| Gain at 100 Hz (`gain_100hz`) | 2.6 to 3.2 V/V | 2.863 V/V |
| Gain at 1 kHz (`gain_1khz`) | 0.78 to 0.92 V/V | 0.843 V/V |
| Gain at 10 kHz (`gain_10khz`) | 2.2 to 2.7 V/V | 2.429 V/V |
| Gain at 20 kHz (`gain_20khz`) | 2.5 to 3.1 V/V | 2.770 V/V |
| Settled 1 kHz output swing (`out_pp`) | 1.55 to 1.85 V | 1.700 V |
| Settled 1 kHz DC average (`out_avg`) | −25 to +25 mV | −10.26 mV |

The `.FOUR` analysis reports **0.057% THD** at `1 kHz`.

## Experiments

- **Flat response check:** Set `RBP1 = RBP2 = 50k` and `RTP1 = RTP2 = 50k` and
  confirm the response flattens to `1.00 V/V` (`0.0 dB`) from `20 Hz` to `20 kHz`.
- **Bass/treble cut:** Swap `RBP1` (`90k`) and `RBP2` (`10k`), and `RTP1`
  (`90k`) and `RTP2` (`10k`), to produce mirror-image `−13 dB` bass cut and
  `−9 dB` treble cut.
- **GBW headroom test:** Increase `CPOLE` by `10×` (lowering GBW to `1 MHz`) and
  observe high-frequency phase lag and treble roll-off near `20 kHz`.

## Model Boundary

The op-amp is represented by a single-pole `10 MHz` GBW linear macromodel
(`EGAIN`, `RPOLE`, `CPOLE`, `EOUT`) without supply-rail clipping, slew-rate
limiting, or input noise. In physical hardware using an `NE5532` or `TL072`,
add `±12 V` to `±15 V` supply rails with `100 nF` decoupling caps, DC-blocking
coupling capacitors if upstream stages carry DC bias, and a low-impedance
buffer ahead of the tone network.

## Running and Testing

Run the automated cookbook verification test from the repository root:

```powershell
dotnet test src\SpiceSharpParser.Tests\SpiceSharpParser.Tests.csproj --filter "FullyQualifiedName~CircuitCookbookTests"
```
