# JFET Fetzer Valve 9 V Guitar Preamp

This circuit models the classic **Fetzer Valve** (popularized by Runoff Groove):
a `9 V` self-biased `J201` N-channel JFET common-source stage tuned to emulate a
`12AX7` vacuum-triode preamp. Its `1 MΩ` gate resistor preserves guitar pickup
sparkle, its `1 µF` source bypass capacitor tightens sub-bass like a Fender
cathode cap, and its parabolic square-law transfer curve bends positive and
negative swings asymmetrically (`+1.490 V` vs. `−1.644 V`) to create **`3.82%`
warm second-harmonic (`H2`) richness** with almost zero harsh `H3`.

| Property | Value |
| --- | --- |
| Requires | `SpiceSharp-Parser` |
| Dialect | Portable-style SPICE |
| Analyses | OP, AC, TRAN, FOUR |
| Difficulty | Simple |
| Verified with | SpiceSharpParser repository tests |

## Design Targets

| Target | Value |
| --- | ---: |
| Supply rail | `+9 V` battery (single-supply) |
| Input impedance | `1 MΩ` (zero-load magnetic & piezo pickup input) |
| Drain DC operating point (`V_D`) | `3.6 to 4.2 V` (`~43%` of `9 V` for clean headroom) |
| Midband voltage gain (`1 kHz`) | `14.5 to 17.0 V/V` (`+23.2 to +24.6 dB`) |
| Bass tightening shelf (`40 Hz`) | `5.8 to 7.1 V/V` (`1 µF` source bypass roll-off) |
| Harmonic profile (`0.10 Vpk`, `1 kHz`) | `3.2% to 4.4%` THD (dominated by warm even `H2`) |

## Schematic

![JFET Fetzer Valve 9 V guitar preamp schematic](schematic.svg)

All 10 netlist components and node names match
[`jfet-fetzer-valve-preamp.cir`](jfet-fetzer-valve-preamp.cir). `CIN` and `RG`
provide AC coupling and `1 MΩ` gate bias, `RD = 22 kΩ` sets voltage gain and
drain bias, and `RS = 2.5 kΩ` bypassed by `CS = 1 µF` establishes self-bias and
midband AC gain.

## Runnable Netlist

The complete netlist is in
[`jfet-fetzer-valve-preamp.cir`](jfet-fetzer-valve-preamp.cir). Its `J201`
common-source core is:

```spice
CIN in gate 100n
RG gate 0 1Meg
RD vdd drain 22k
RS source 0 2.5k
CS source 0 1u
J1 drain gate source J201_M
COUT drain out 100n
RLOAD out 0 1Meg
.MODEL J201_M NJF(VTO=-1.2 BETA=0.6m LAMBDA=2m)
```

## How It Works

An N-channel JFET is a **depletion-mode**, voltage-controlled device whose drain
current in saturation follows a pure square law:

$$
I_D = \beta \left(V_{GS} - V_{TO}\right)^2 \left(1 + \lambda V_{DS}\right)
$$

- **Zero-current `1 MΩ` input:** Because the gate-channel junction stays reverse
  biased (`V_GS = −0.580 V`), DC gate current is essentially zero (`V_gate ≈ 4.5 µV`),
  so `RG = 1 MΩ` directly sets input impedance.
- **Self-biasing via `RS`:** Quiescent current `I_D = 0.232 mA` flowing through
  `RS = 2.5 kΩ` lifts the source to `+0.580 V`, making `V_GS = −0.580 V` without
  a negative bias supply.
- **Asymmetric square-law warmth:** With `CS = 1 µF` holding the source steady at
  `1 kHz`, a `+0.10 V` input peak pushes `V_GS` toward `−0.48 V` (steeper slope →
  larger current increase → deeper `−1.644 V` negative output swing), while a
  `−0.10 V` input valley moves `V_GS` toward `−0.68 V` (flatter slope → gentler
  `+1.490 V` positive output swing). That `154 mV` asymmetry produces `3.82%`
  even-order `H2` and virtually zero odd `H3`.
- **Tube-like bass tightening:** `CS = 1 µF` bypasses `RS` cleanly above `~200 Hz`,
  while allowing local source degeneration below `100 Hz` (`6.44 V/V` at `40 Hz`)
  to prevent flubby guitar low end.

## Design Calculations

Solving self-bias `I_D = β(−I_D R_S − V_TO)²` for `β = 0.6 mA/V²`, `V_TO = −1.2 V`,
and `R_S = 2.5 kΩ` yields `I_D ≈ 0.232 mA` (`V_S = 0.580 V`, `V_GS = −0.580 V`),
landing the drain at:

$$
V_D = V_{DD} - I_D R_D = 9.0\text{ V} - (0.232\text{ mA})(22\text{ k}\Omega) \approx 3.895\text{ V}
$$

Small-signal transconductance at `V_GS = −0.580 V` is:

$$
g_m = 2\beta (V_{GS} - V_{TO}) = 2(0.6\text{ mA/V}^2)(0.620\text{ V}) = 0.744\text{ mS}
$$

With `r_o ≈ 1 / (λ I_D) ≈ 2.15 MΩ` and `R_L = 1 MΩ`, the bypassed midband gain is:

$$
|A_v| \approx g_m (R_D \parallel R_{\text{load}} \parallel r_o) \approx (0.744\text{ mS})(21.3\text{ k}\Omega) \approx 15.8\text{ V/V}\ (+24.0\text{ dB})
$$

The source-bypass corner where AC gain transitions from unbypassed
(`≈ g_m R_D / (1 + g_m R_S) ≈ 5.6×`) to full midband gain (`15.96×`) sits near:

$$
f_S \approx \frac{1}{2\pi C_S (R_S \parallel 1/g_m)} \approx \frac{1}{2\pi (1\ \mu\text{F})(874\ \Omega)} \approx 182\text{ Hz}
$$

## Simulation Setup

`.OP` verifies the DC operating point (`drain_dc`, `source_dc`, `gate_dc`). `.AC`
sweeps `20 Hz` to `50 kHz` (`40` points/decade) to capture the `1 µF` source-bypass
bass shelf and flat `15.7–16.0×` midband response. `.TRAN` simulates `12 ms` of a
`0.10 Vpk` `1 kHz` guitar sine wave (`5 µs` max timestep) and measures settled
peak-to-peak and asymmetric positive/negative swings from `8 ms` to `12 ms`.
`.FOUR 1k V(out)` extracts harmonic distortion.

![Verified JFET Fetzer Valve response summary](response.svg)

## Verified Measurements

| Measurement | Expected range | Verified result |
| --- | ---: | ---: |
| Drain DC bias (`drain_dc`) | 3.6 to 4.2 V | 3.895 V |
| Source DC bias (`source_dc`) | 0.50 to 0.65 V | 0.580 V |
| Gate DC bias (`gate_dc`) | −10 to +10 mV | 0.0045 mV |
| AC voltage gain at 40 Hz (`gain_40hz`) | 5.8 to 7.1 V/V | 6.438 V/V |
| AC voltage gain at 100 Hz (`gain_100hz`) | 8.4 to 9.9 V/V | 9.119 V/V |
| AC voltage gain at 1 kHz (`gain_1khz`) | 14.5 to 17.0 V/V | 15.734 V/V |
| AC voltage gain at 20 kHz (`gain_20khz`) | 14.8 to 17.2 V/V | 15.959 V/V |
| Output peak-to-peak swing (`out_pp`) | 2.9 to 3.4 V | 3.134 V |
| Positive output peak (`out_pos_peak`) | 1.35 to 1.65 V | +1.490 V |
| Negative output peak (`out_neg_peak`) | −1.80 to −1.50 V | −1.644 V |

The `.FOUR` analysis verifies **3.823% THD** at `1 kHz`, dominated almost purely
by musical second-harmonic (`H2`) asymmetry.

## Experiments

- **Simulate real `J201` part-to-part spread:** Change `VTO` from `-1.2` to `-0.8`
  and `-1.8` in `.MODEL J201_M` to see why real Fetzer Valve PCBs replace `RD`
  with a `25–50 kΩ` trimpot so every transistor can be dialed near `V_D ≈ 4.5 V`.
- **Full-range flat bass:** Increase `CS` from `1u` to `22u` to move the bypass
  corner down to `~8 Hz` for bass guitar or acoustic piezo preamps.
- **Unbypassed clean boost:** Remove `CS` to engage local source feedback — gain
  drops to `~5.5×` while THD drops below `1%`.
- **Interactive exploration:** Open the offline
  [JFET & MOSFET Audio Workbench](../../../../src/docs/interactive/jfet-mosfet-audio-lab.html)
  or read the full
  [JFET & MOSFET Audio Circuits Junior Guide](../../../../src/docs/articles/audio/jfet-mosfet-audio-circuits-junior-guide.md).

## Model Boundary

This recipe uses a fixed nominal `J201` SPICE model (`VTO = -1.2 V`,
`BETA = 0.6 mA/V²`) without junction capacitances (`CGS`, `CGD`) or flicker noise.
Real discrete `J201` parts span wide `V_P` and `I_DSS` tolerances (`3:1` is
common), so physical builds almost always include a drain bias trimpot and an
optional input RF stopper resistor (`10–33 kΩ`) before `gate`.

## Running and Testing

Run the automated cookbook verification test from the repository root:

```powershell
dotnet test src\SpiceSharpParser.Tests\SpiceSharpParser.Tests.csproj --filter "FullyQualifiedName~CircuitCookbookTests"
```
