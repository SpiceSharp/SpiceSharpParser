# Vacuum Tube Characteristics and Curves

This guide collects simulated characteristic plots for the twelve vacuum-tube
models in [`standard-analog.lib`](../../SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib).
Every curve below comes directly from `SpiceSharpParser` `.DC`, `.OP`, and
1 Hz small-signal `.AC` simulations executed by
[`TubeCapture.cs`](../../../tools/docs-figures/TubeCapture.cs).

- **New to vacuum tubes or the Koren model?** Start with the illustrated
  [Beginner's Visual Guide to the Koren Vacuum-Tube Model](koren-tube-model-guide.md)
  (plain-English dictionary, diagrams, knob charts, and C# quickstart) or drag
  live knobs in the offline
  [Koren Junior Interactive Playground](../interactive/koren-junior-playground.html).
- **Interactive animated explorer:** Open
  [vacuum-tubes-explorer.html](../interactive/vacuum-tubes-explorer.html)
  locally in any browser (fully offline, no external CDN) for live Class A
  load-line animations, adjustable `B+` / `R_L` / bias / drive sliders,
  synchronized waveforms, grid-vs-plate curves, animated `.TRAN` amplifier
  playback, and the 12-tube datasheet scorecard.
- **Model equations, C# API and amplifier netlists:** See
  [Analog Special-Function Subcircuit Library](analog-subcircuits.md#vacuum-triodes).

## How to Read These Charts (Beginner Cheat Sheet)

If these graph labels look unfamiliar, keep this 30-second decoder handy:

| On the chart | Plain-English meaning |
| --- | --- |
| **`Va` / `Vp` (Plate voltage)** | The high voltage at the tube's top pin (output side). |
| **`Vg` / `Vg1` (Grid voltage)** | The small negative control voltage (`−1 V` to `−60 V`). More negative pinches the tube off. |
| **`Ia` / `Ip` (Plate current)** | How many milliamps (`mA`) flow through the tube from plate to cathode. |
| **Orange dot (Operating / Q-point)** | The tube's standard resting point from Philips / Mullard / RCA datasheets — a quick sanity check that the model matches real hardware. |
| **DC Load Line** | A straight Ohm's-law line (`Ia = (B+ − Va) / Rp`) set by the plate resistor. Your output voltage can only slide along this line. |
| **`gm`, `rp`, `μ`** | Three ways to measure strength: `gm` = grid sensitivity (`mA` per grid volt), `rp` = internal resistance, `μ` = maximum voltage boost (`μ = gm × rp`). |
| **`H2`, `H3`, `THD`** | Extra overtones added when a sine wave bends slightly (`H2` = gentle octave "warmth"; `H3` = symmetric crunch/clipping; `THD` = total combined). |

## ECC83 (12AX7) Detailed Characteristics

**Plain English:** `ECC83` (also known as `12AX7`) is the classic high-gain
preamp tube used in almost every guitar and HiFi preamp. A tiny `1 V` wiggle on
its grid swings its plate by ~`60 V`!

A single triode datasheet summarizes behavior across four complementary views:

1. **Plate voltage vs. grid voltage ($V_a$ vs. $V_g$)** for a common-cathode
   gain stage ($B^+ = 250\text{ V}$) with plate loads of $47\text{ k}\Omega$,
   $100\text{ k}\Omega$ and $220\text{ k}\Omega$. The slope
   $-dV_a/dV_g$ gives the inverting small-signal voltage gain across cutoff,
   the linear Class A region, and knee saturation.
2. **Constant-current contours ($V_g$ vs. $V_a$)** at fixed plate currents
   $I_a = 0.2, 0.5, 1.0, 1.5, 2.0$ and $3.0\text{ mA}$. Because
   $\mu = -\left(\partial V_a / \partial V_g\right)_{I_a}$, the nearly
   parallel lines verify $\mu \approx 100$ visually across the operating plane.
3. **DC load line and plate dissipation limit** showing $B^+ = 250\text{ V}$,
   $R_p = 100\text{ k}\Omega$ (operating point $V_a = 172.3\text{ V}$,
   $I_a = 0.78\text{ mA}$ at $V_g = -1.5\text{ V}$) together with the
   $P_a = 1.2\text{ W}$ maximum dissipation hyperbola.
4. **Small-signal parameters vs. plate current** at $V_a = 250\text{ V}$,
   extracted via 1 Hz `.AC` perturbations on grid and plate. At the
   $1.2\text{ mA}$ datasheet bias point the model gives
   $g_m = 1.64\text{ mS}$, $r_p = 61.3\text{ k}\Omega$, and $\mu = 100.5$.

![Four ECC83 characteristic panels: common-cathode plate voltage versus grid voltage for 47k, 100k and 220k loads, constant-current Vg versus Va contours, a 100 kΩ DC load line with the 1.2 W dissipation limit, and small-signal gm, rp and μ versus plate current.](../figures/ecc83-characteristics-plot.svg)

To sweep a common-cathode stage's plate voltage against grid voltage in a
standalone netlist, place `standard-analog.lib` beside the circuit and run:

```spice
ECC83 plate voltage versus grid voltage
.INCLUDE "standard-analog.lib"
VB bplus 0 250
RP bplus plate 100k
VG grid 0 -1.5
X1 plate grid 0 ECC83
.DC VG -4 1 0.05
.SAVE V(plate)
.END
```

## Transfer Characteristics ($I_a$ vs. $V_g$)

**Plain English:** Think of these curves as a **"faucet opening" graph** —
horizontal is the grid knob (`Vg`, moving left shuts the faucet off), and
vertical is how much current (`Ia`) flows out. Steeper curves mean a more
sensitive tube.

Sweeping control-grid voltage at several fixed plate voltages (or screen
voltages $V_{g2}$ on a pentode) shows cutoff voltage, linearity, and how
strongly plate voltage shifts the transfer curve — strongly on low-$\mu$
triodes such as `300B` and `ECC82`, and primarily through $V_{g2}$ on
pentodes such as `EL34`. Orange markers sit at each tube's typical datasheet
operating point.

![Transfer curves plotting plate current versus control-grid voltage across swept plate voltages for ECC83, ECC82, ECC81, ECC88 and 300B, and across swept screen voltages for EL34.](../figures/tube-transfer-curves-plot.svg)

## Triode Family Comparison

**Plain English:** Not all triodes do the same job — `ECC83` gives huge
voltage boost for tiny signals, medium tubes (`ECC82`, `6SN7GT`, `12BH7A`)
handle bigger swings cleanly, and `300B` is a powerhouse built to drive a
speaker. For the full illustrated story and live electron animation, see
[How Triodes Work](triode-junior-guide.md) and the
[Animated Triode Junior Lab](../interactive/triode-junior-animation.html).

Putting the built-in triodes on shared axes highlights their design roles:

- **Common-cathode $V_a$ vs. $V_g$:** High-$\mu$ `ECC83` swings nearly the
  entire supply over about $2\text{ V}$ of grid change, while medium-$\mu$
  drivers (`ECC82`, `6SN7GT`, `12BH7A`) handle $10$–$16\text{ V}$ of grid
  swing cleanly.
- **Constant-current $V_g$ vs. $V_a$:** Shallower downward slopes correspond
  to higher $\mu$ (`ECC83` $\approx 100$, `ECC81` $\approx 61$,
  `ECC88` $\approx 34$, `6SN7GT` $\approx 20$, `ECC82` / `12BH7A` $\approx 17$).
- **Transconductance $g_m$ vs. $I_a$:** Frame-grid `ECC88` reaches
  $12.6\text{ mS}$ at $15\text{ mA}$ (90 V), whereas `ECC83` operates around
  $1.64\text{ mS}$ at $1.2\text{ mA}$ (250 V).
- **Positive grid conduction ($V_g > 0$):** All presets model smooth
  grid-current onset via $I_g = I_{g1}\cdot\max(V_{gk}, 0)^{1.5}$, zero for
  negative bias and rising predictably when overdriven.

![Four-panel triode comparison showing common-cathode plate versus grid voltage, constant-current Vg versus Va contours, transconductance gm versus plate current with datasheet dots, and positive grid current above 0 V.](../figures/triode-comparison-plot.svg)

## Power Pentodes and Beam Tetrodes

**Plain English:** Pentodes add a second mesh (the **screen grid `G2`**, held
at a steady `250 V`) so they can push big speaker currents (`45–140 mA`) cleanly
even while the plate voltage swings wildly up and down. Wire `G2` to `P`
(**triode-strapped**) and they behave like classic triodes again! For the full
illustrated story and live electron animation, see
[How Pentodes Work](pentode-junior-guide.md) and the
[Animated Pentode Junior Lab](../interactive/pentode-junior-animation.html).

All five power tubes share `KOREN_PENTODE` (`P, G2, G1, K`) — see
[Pentode model and accuracy](analog-subcircuits.md#pentode-model-and-accuracy)
for the updated Koren equations (split low-`Vg2` contact-potential roll-off and
tie-continuous softplus transition):

- **Plate and screen currents ($I_a$, $I_{g2}$ vs. $V_{g1}$):** Screen current
  tracks the same space-charge law as plate current at each tube's datasheet
  ratio (`EL34`: $99.3\text{ mA}$ plate / $14.79\text{ mA}$ screen; `EL84`:
  $48.2\text{ mA}$ / $5.53\text{ mA}$ at $V_a = V_{g2} = 250\text{ V}$).
- **Screen-voltage scaling:** Varying $V_{g2}$ from $150\text{ V}$ to
  $300\text{ V}$ on `EL34` at fixed $V_{g1} = -13.5\text{ V}$ scales plate
  current dramatically while keeping the flat pentode slope above the knee.
- **Triode-strapped mode (`G2 = P`):** Tying screen to plate on all five
  power tubes lowers plate resistance sharply and produces classic low-$\mu$
  triode curves without switching subcircuits.
- **Transconductance $g_m$ vs. $I_a$:** Exact 1 Hz `.AC` sweeps pass through
  every power tube's typical datasheet $g_m$ marker.

![Four-panel power-tube comparison showing EL34 and EL84 plate and screen currents versus Vg1, EL34 plate current across screen voltage Vg2, triode-strapped curves for all five power tubes at −10 V, and transconductance gm versus plate current.](../figures/pentode-screen-and-parameters-plot.svg)

## Harmonic Distortion Analysis (`.FOUR`)

**Plain English:** When a pure musical note passes through a gently curved
tube, it picks up quiet overtones called **harmonics**. Triodes mostly add
**`H2`** (one octave higher — perceived as musical "warmth"), while pushing a
tube hard into clipping adds **`H3`** (crunchier overdrive). Pairing two tubes
in **push-pull** cancels `H2` almost completely!

Using SpiceSharpParser's built-in [`.FOUR`](four.md) statement over a 1 kHz
steady-state `.TRAN` window (`2 µs` max timestep) verifies how the Koren
triode and pentode models reproduce classic tube distortion behavior:

- **Triodes are strongly second-harmonic (`H2`) dominant:** At ~40% Class A
  bias drive, every triode produces primarily `H2` (`1.65%`–`4.09%`) with
  tiny `H3` (`0.05%`–`0.31%`) and negligible `H4`/`H5` (`< 0.01%`). `6SN7GT`
  (`1.65% H2`) and `300B` (`2.35% H2`, `0.15% H3`) stand out for clean
  even-order spectra.
- **`ECC83` drive scaling and grid-current overdrive:** Below $V_g = 0\text{ V}$
  ($0.05$–$1.5\text{ V}_{\text{pk}}$ around $-1.5\text{ V}$ bias), `H2` scales
  linearly with drive (`0.23%` $\to$ `7.29%`) while `H3` grows quadratically
  (`0.00%` $\to$ `3.26%`). Above $1.5\text{ V}_{\text{pk}}$, positive-grid
  conduction (`IG1`) through a $100\text{ k}\Omega$ grid stopper clips the
  positive half-cycle alongside cutoff compression, causing `H3` (`13.29%` at
  $2.2\text{ V}_{\text{pk}}$) to overtake `H2` (`4.05%`).
- **`EL34` pentode `H2` null and 180° phase flip vs. load $R_L$:** Sweeping
  plate load $R_L$ from $1\text{ k}\Omega$ to $5\text{ k}\Omega$ at
  $V_a = V_{g2} = 250\text{ V}$, $V_{g1} = -13.5\text{ V}$,
  $V_{\text{in}} = 8\text{ V}_{\text{pk}}$, pentode `H2` drops from `2.28%`
  ($0^\circ$ phase) through a sharp null (`0.13%` near $R_L = 1.45\text{ k}\Omega$,
  where knee compression balances cutoff curvature) and flips $180^\circ$ to
  rise toward `16.8%` at $5\text{ k}\Omega$. Triode-strapped (`G2 = P`)
  operation keeps `THD` below `0.8%` across the same sweep at lower power.
- **Balanced push-pull cancels even harmonics:** Driving two matched `EL34`
  sections out of phase at $R_L = 2.5\text{ k}\Omega$ cancels `H2` from
  `6.071%` down to `0.0003%` ($\approx -86\text{ dB}$) and `H4` from `0.314%`
  to `0.0001%`, leaving `H3 = 3.83%` unchanged.
- **Local cathode feedback & full amplifiers:** Leaving `RK = 1.5 kΩ`
  unbypassed on an `ECC83` at ~30 Vpp output cuts both `H2` (`0.840%` $\to$
  `0.415%`) and `H3` (`0.077%` $\to$ `0.039%`) in half. In
  [ecc83-el84-single-ended.cir](../../../circuits/vacuum-tubes/ecc83-el84-single-ended.cir),
  speaker distortion rises from `1.71% H2 / 0.47% H3` at `0.42 W` (`50 mVpk`)
  to `8.37% H2 / 7.24% H3 / 11.1% THD` at `4.25 W` (`200 mVpk`) into `8 Ω`.

![Four-panel .FOUR 1 kHz harmonic analysis: H2 versus H3 bars across all twelve tubes, ECC83 H2/H3/H4/THD versus input drive showing positive-grid onset, EL34 pentode versus triode-strapped distortion across plate load RL with the H2 null at 1.45 kΩ, and single-ended versus balanced push-pull EL34 harmonic cancellation.](../figures/tube-harmonics-plot.svg)

Run `.FOUR 1k` directly on any tube stage netlist to measure its harmonics:

```spice
ECC83 Class A harmonic check
.INCLUDE "standard-analog.lib"
VB b 0 250
RP b p 100k
RG src g 100k
VG src 0 DC -1.5 SIN(-1.5 0.5 1k)
X1 p g 0 ECC83
.TRAN 2u 3m 0 2u
.FOUR 1k V(p)
.END
```

Expect about `2.36%` `H2`, `0.30%` `H3` and `2.38%` `THD` at `58.9 Vpp` output.

## Reproducing the Figures and HTML Explorer

Run the documentation figure pipeline from the repository root to regenerate
all SVG figures and the offline interactive explorer:

```powershell
dotnet run --project tools/docs-figures -p:GeneratePackageOnBuild=false -- .
python tools/docs-figures/plots.py
```

See [Generating the article figures](../../../tools/docs-figures/README.md) for
details.
