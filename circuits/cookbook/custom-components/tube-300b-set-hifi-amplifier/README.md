# Single-Ended 300B Triode HiFi Amplifier (Class A SET)

This circuit is a classic zero-feedback single-ended triode (SET) HiFi audio
amplifier built around the directly-heated `300B` power triode. A decoupled
`ECC82` input stage and a `6SN7GT` low-impedance driver deliver wide, linear
voltage swing to the `300B` grid, which drives an 8 Ω speaker through a
critically-damped parafeed choke and an interleaved `3.5 kΩ : 8 Ω` output
transformer. With zero global negative feedback, it reproduces the iconic SET
harmonic signature: predominantly warm second-harmonic distortion (`H2 = 2.39%`)
with minimal `H3` (`0.38%`) and virtually zero higher-order harmonics.

| Property | Value |
| --- | --- |
| Requires | `SpiceSharpParser.CustomComponents` (`standard-analog.lib`) |
| Dialect | Portable SPICE with `.INCLUDE` |
| Analyses | OP, AC, TRAN, FOUR |
| Difficulty | Advanced |
| Tubes | `ECC82`, `6SN7GT`, `300B` |
| Verified with | SpiceSharpParser 3.4.x repository tests |
| External cross-check | Operating point matched to Western Electric 300B datasheet |

## Design Targets

| Target | Value |
| --- | ---: |
| Supply (`B+`) | 380 V |
| Speaker load | 8 Ω |
| Output transformer impedance | 3.5 kΩ : 8 Ω |
| Nominal input | 0.5 V peak at 1 kHz |
| `300B` quiescent bias | 300 V plate-to-cathode, −61 V grid, 60 mA (18 W) |
| Midband voltage gain at 1 kHz | 9 to 11.5 V/V (~20 dB) |
| Full −3 dB bandwidth | Below 10 Hz to above 35 kHz |
| 1 kHz THD at 1.6 W (`0.5 Vpk` input) | 1.5 to 3.5 percent, strongly `H2`-dominant |

## Schematic

![Single-ended 300B triode HiFi vacuum-tube amplifier schematic](schematic.svg)

Every displayed component ID and node matches
[`tube-300b-set-hifi-amplifier.cir`](tube-300b-set-hifi-amplifier.cir). The
signal flows cleanly left to right from `VIN` through `XPRE` (`ECC82`),
`XDRV` (`6SN7GT`), and `XOUT` (`300B`) into the parafeed choke (`LCHOKE`),
DC-blocking capacitor (`CC3`), and output transformer (`LP`/`LS`) driving
`RLOAD`.

## Runnable Netlist

The complete circuit is in
[`tube-300b-set-hifi-amplifier.cir`](tube-300b-set-hifi-amplifier.cir). The
three pure-triode stages are:

```spice
* Stage 1: Decoupled ECC82 input stage
RDEC1 bplus bpre 15k
CDEC1 bpre 0 47u
RP1 bpre p1 47k
RK1 k1 0 1.5k
XPRE p1 in1 k1 ECC82

* Stage 2: 6SN7GT linear driver stage
CC1 p1 g2 100n
RG2 g2 0 470k
RP2 bplus p2 22k
RK2 k2 0 1.2k
XDRV p2 g2 k2 6SN7GT

* Stage 3: 300B Class A single-ended triode output stage
CC2 p2 g3 220n
RG3 g3 0 220k
RK3 k3 0 1.0k
CK3 k3 0 220u
XOUT p3 g3 k3 300B
```

The checked-in file includes `standard-analog.lib`, the parafeed output
network (`RCHOKE`, `LCHOKE`, `CC3`, `LP`, `LS`, `KOUT`), and all `.OP`, `.AC`,
`.TRAN`, `.MEAS`, `.FOUR`, `.SAVE`, and `.PLOT` directives.

## How It Works

1. **Decoupled `ECC82` input stage (`XPRE`):** `RDEC1`/`CDEC1` isolates the
   input supply node (`bpre`) from the output stage. Leaving `RK1 = 1.5 kΩ`
   unbypassed adds local current feedback so the first stage provides linear
   gain (~`9.2 V/V`) with negligible distortion.
2. **`6SN7GT` high-swing driver (`XDRV`):** A `300B` requires roughly `±60 Vpk`
   of clean grid drive at full output and presents ~`72 pF` of Miller input
   capacitance ($C_{gk} + C_{gp}(1 + A_{v3})$). The unbypassed `6SN7GT`
   (`RP2 = 22 kΩ`, `RK2 = 1.2 kΩ`) provides ~`7.3 V/V` of linear gain and a
   low output impedance (~`6 kΩ`), driving the `300B` grid cleanly across the
   entire audio band.
3. **`300B` Class A output stage (`XOUT`):** Self-bias cathode resistor
   `RK3 = 1.0 kΩ` bypassed by `CK3 = 220 µF` sets the `300B` grid at
   `−60.9 V` relative to its cathode (`Ia = 60.9 mA`, `Va-k = 300.8 V`,
   `Pa = 18.3 W`), matching Western Electric's standard `300 V / −61 V / 60 mA`
   operating point.
4. **Critically-damped parafeed output (`LCHOKE`, `CC3`, `LP`, `LS`):**
   `LCHOKE` (`30 H`, `300 Ω` DC resistance) supplies the 60.9 mA DC plate
   current while `CC3` (`33 µF`) blocks DC from the output transformer `LP`/`LS`
   (`3.5 kΩ : 8 Ω`). Because the `300B`'s low plate resistance (`709 Ω`) damps
   the `LCHOKE`/`CC3` network directly, `33 µF` places the subsonic roll-off
   near `5.8 Hz` with only `+0.17 dB` of bass lift.

## Design Calculations

### `300B` DC self-bias and supply headroom

Targeting the Western Electric `300B` datasheet operating point
(`Va-k = 300 V`, `Vg = −61 V`, `Ia = 60 mA`) with `RCHOKE = 300 Ω`:

$$
R_{K3} = \frac{|V_g|}{I_a} = \frac{61\ \text{V}}{60\ \text{mA}} \approx 1.0\ \text{k}\Omega
$$

$$
B^+ = V_{ak} + V_{k3} + I_a R_{\text{choke}}
= 300 + 61 + (0.060 \times 300) = 379\ \text{V} \approx 380\ \text{V}
$$

Simulated values (`Va-k = 300.8 V`, `Vk3 = 60.9 V`, `Ia = 60.9 mA`) match
the target within 1.5%.

### Output stage gain and transformer ratio

For a `3.5 kΩ : 8 Ω` output transformer:

$$
N = \sqrt{\frac{3500}{8}} = 20.92,
\qquad
\frac{L_P}{L_S} = N^2 = 437.5
$$

With `LP = 28 H`, `LS = 28 / 437.5 = 64 mH`, and interleaved coupling
`KOUT = 0.9998`, primary leakage inductance is
$(1 - 0.9998^2) \times 28\text{ H} \approx 11.2\text{ mH}$, giving an upper
−3 dB cutoff near:

$$
f_H \approx \frac{R_L + r_p}{2\pi L_{\text{leak}}}
= \frac{3500 + 709}{2\pi \times 0.0112} \approx 60\ \text{kHz}
$$

Including Miller capacitance and driver source impedance lowers the complete
amplifier's measured upper −3 dB point to `47.7 kHz`.

The `300B` stage gain from grid to speaker is:

$$
A_{v3,\text{spk}} = \frac{\mu R_L}{(R_L + r_p) N}
= \frac{3.87 \times 3500}{(3500 + 709) \times 20.92} = 0.154\ \text{V/V}
$$

Combined with the `ECC82` + `6SN7GT` front end (~`67 V/V`), overall midband
gain is `10.30 V/V` (`20.26 dB`). At `0.5 Vpk` input (`10.18 Vpp` = `5.09 Vpk`
into `8 Ω`), delivered speaker power is `1.62 W`.

## Simulation Setup

`.OP` verifies the quiescent operating points of `ECC82`, `6SN7GT`, and
`300B`. `.AC` sweeps 1 Hz to 500 kHz at 40 points per decade to check bass
damping and transformer high-frequency roll-off. `.TRAN` simulates 10 cycles
at 1 kHz (`2 µs` maximum timestep) and measures settled speaker swing and DC
average from `6 ms` to `10 ms`. `.FOUR 1k V(speaker)` extracts harmonics
`H2`–`H9` and `THD` over the final cycle.

![Verified single-ended 300B triode HiFi amplifier response](response.svg)

## Verified Measurements

| Measurement | Expected range | Verified result |
| --- | ---: | ---: |
| `ECC82` plate bias (`pre_plate_bias`) | 130 to 165 V | 148.21 V |
| `6SN7GT` driver plate bias (`drv_plate_bias`) | 215 to 255 V | 235.64 V |
| `300B` plate-to-cathode (`out_plate_bias`) | 290 to 312 V | 300.82 V |
| `300B` cathode bias (`out_cathode_bias`) | 57 to 65 V | 60.91 V |
| `300B` idle plate current (`out_plate_current`) | 57 to 65 mA | 60.91 mA |
| Gain at 20 Hz (`gain_20hz`) | 9.5 to 11.5 V/V | 10.47 V/V |
| Gain at 1 kHz (`gain_1khz`) | 9.0 to 11.5 V/V | 10.30 V/V |
| Gain at 20 kHz (`gain_20khz`) | 8.5 to 10.8 V/V | 9.61 V/V |
| Lower −3 dB frequency (`lower_3db`) | 3.5 to 9 Hz | 5.82 Hz |
| Upper −3 dB frequency (`upper_3db`) | 35 to 65 kHz | 47.73 kHz |
| Settled 1 kHz speaker swing (`speaker_pp`) | 9.5 to 11.0 V p-p | 10.18 V p-p |
| Settled speaker DC offset (`speaker_avg`) | −60 to +60 mV | −24.65 mV |

The `.FOUR 1k V(speaker)` analysis measures **2.421% THD** at 1.62 W into
8 Ω, dominated by **H2 = 2.391%** (−32.4 dBc) with **H3 = 0.379%**
(−48.4 dBc, `H2/H3 = 6.3×`), **H4 = 0.008%**, and **H5 = 0.004%**.

## Experiments

- Increase `VIN` to `0.85 Vpk` (~`4.5 W`) and `1.0 Vpk` (~`5.8 W`) to watch
  `H2` climb smoothly before `300B` grid current (`Vg > 0`) introduces `H3`.
- Reduce `CC3` from `33 µF` to `4.7 µF` to observe the underdamped parafeed
  bass peak near `20 Hz`.
- Reduce `KOUT` from `0.9998` to `0.9985` to see how higher transformer
  leakage inductance pulls the upper −3 dB corner down into the audio band.
- Add a global feedback resistor from `speaker` to `k1` (verify transformer
  polarity first!) and compare THD and output impedance against zero-feedback
  operation.
- Contrast this `H2`-dominant SET spectrum against the balanced
  [push-pull EL34 HiFi amplifier](../tube-push-pull-hifi-amplifier/README.md).

## Model Boundary

The parafeed output topology separates DC choke current from the AC mutual
inductance to avoid a known SpiceSharp 3.2.3 transient startup impulse on
DC-biased `MutualInductance` elements (see `discoveries.md`, Discovery 8).

The `300B` directly-heated triode model omits filament hum/DC balance,
power-supply ripple, transformer core saturation/hysteresis, thermal limits,
and reactive loudspeaker impedance.

## Running and Testing

Set up the [cookbook console program](../../../README.md#run-a-circuit)
once, then run this command from the repository root:

```powershell
dotnet run --project artifacts/CookbookDemo -- "$PWD/circuits/cookbook/custom-components/tube-300b-set-hifi-amplifier/tube-300b-set-hifi-amplifier.cir" --custom
```

This netlist uses portable SPICE `.INCLUDE` syntax, so it runs identically
with or without `--custom`. After editing this recipe, run the
[cookbook checks](../../../README.md#verify-the-cookbook).
