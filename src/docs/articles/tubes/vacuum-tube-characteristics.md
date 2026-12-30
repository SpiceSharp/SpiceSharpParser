# Vacuum Tube Characteristics and Curves

[Vacuum tubes](README.md)

This guide collects simulated characteristic plots for the twelve vacuum-tube
models in [`standard-analog.lib`](../../../SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib).
Every curve below comes directly from `SpiceSharpParser` `.DC`, `.OP`, and
1 Hz small-signal `.AC` simulations executed by
[`TubeCapture.cs`](../../../../tools/docs-figures/TubeCapture.cs).

- **New to vacuum tubes or the Koren model?** Start with the illustrated
  [Beginner's Visual Guide to the Koren Vacuum-Tube Model](koren-tube-model-guide.md)
  (plain-English dictionary, diagrams, knob charts, and C# quickstart) or drag
  live knobs in the offline
  [Koren Junior Interactive Playground](../../interactive/koren-junior-playground.html).
- **Interactive animated explorer:** Open
  [vacuum-tubes-explorer.html](../../interactive/vacuum-tubes-explorer.html)
  locally in any browser (fully offline, no external CDN) for live Class A
  load-line animations, adjustable `B+` / `R_L` / bias / drive sliders,
  synchronized waveforms, grid-vs-plate curves, animated `.TRAN` amplifier
  playback, and the 12-tube datasheet scorecard.
- **Model equations, C# API and amplifier netlists:** See
  [Analog Special-Function Subcircuit Library](../analog-subcircuits.md#vacuum-triodes).

---

## If You're Still Confused, Start With These Six Sentences

1. **A tube characteristic chart is a map of allowed behavior.** Horizontal
   axis = plate voltage (`Va` or `Vp`); vertical axis = plate current (`Ia` or
   `Ip`); each curve is one fixed grid voltage (`Vg`).
2. **The slope of a plate curve tells you the tube's internal resistance.**
   A steep curve changes current a lot for a small voltage change (low `rp`); a
   flat curve changes little (high `rp`).
3. **The spacing between grid curves tells you transconductance (`gm`).**
   If a small `Vg` step moves the curve up by a big current step, the grid is
   touchy and `gm` is high.
4. **Amplification factor is `μ = gm × rp`.** It is the tube's maximum
   open-circuit voltage leverage; real stage gain is lower because the plate
   load and tube resistance form a voltage divider.
5. **A load line turns curves into a circuit design.** Draw the straight line
   from `(B+, 0)` to `(0, B+ / R_load)`; where it crosses the chosen `Vg` curve
   is the DC operating point, and the signal swings along that line.
6. **Heat and distortion are limits on the map.** The dissipation hyperbola
   `P = Va × Ia` marks the thermal ceiling, and the harmonic plots show how
   asymmetric/asymmetric clipping fills `H2`, `H3`, and higher products.

### What These Charts Are NOT

- **Not exact for every tube of a given type.** Real tubes vary by brand and
  sample; these curves represent typical SpiceSharpParser model behavior.
- **Not constants.** `gm`, `rp`, and `μ` change with plate current and voltage;
  the values in tables are measured/calculated at one operating point.
- **Not "higher current means better."** Every tube has a dissipation limit and
  a suitable load; a `300B` and an `ECC83` are built for completely different
  jobs.
- **Not just voltage gain.** The charts also reveal current capability, grid
  current, screen current, heater/power limits, and distortion behavior.
- **Not a replacement for listening and speaker measurements.** The curves
  describe the tube; the transformer, speaker impedance, and cabinet shape the
  final sound.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Have you ever opened a vacuum-tube datasheet, seen four pages packed with
swooping spider-web graphs, and immediately thought *"Nope, way too complicated
for me"*? Let's demystify **every single graph on this page** in 60 seconds!

Imagine you are shopping for a car and want to know how its engine behaves. One
photo isn't enough — you'd look at it from **four simple camera angles**:

1. **Camera Angle 1 — Plate Curves (`Ia` vs. `Va`) = The Horsepower Dyno & Redline:**
   Shows how hard the tube pulls current (`Ia`, vertical) at every plate voltage
   (`Va`, horizontal) for different gas-pedal positions (`Vg`). The curved red
   line (`1.2 W` on `ECC83`, `25 W` on `EL34`) is the **engine tachometer
   redline**: stay below and to the left of that curve so the metal plate never
   overheats!
2. **Camera Angle 2 — Transfer Curve (`Ia` vs. `Vg`) = The Gas-Pedal Curve:**
   Shows how sensitive the tube is to your input music (`Vg` across the bottom,
   current `Ia` going up). A steep cliff (`ECC83`) is a jumpy sports-car gas
   pedal — tiny tap, huge jump! A gentle wide ramp (`ECC82`, `300B`) lets you
   push way farther before hitting the floor.
3. **Camera Angle 3 — Output-vs-Input (`Va` vs. `Vg`) = The Clean Ramp & Clipping Map:**
   Literally shows **"music in on the bottom → amplified music out on the
   left!"** Wherever the line is straight and tilted, your music comes out
   clean and loud; wherever it bends flat at the top or bottom, your wave gets
   rounded off into guitar overdrive!
4. **Camera Angle 4 — `.FOUR` Harmonics (`H2`, `H3`, `THD`) = The Ear's Taste-Tester:**
   Feed a pure single musical flute note (`1,000 Hz`) into the tube and listen
   to what extra quiet overtones appear:
   - **`H2` (`2,000 Hz`, one octave higher)** tastes like **warm honey** — mild
     lopsidedness that makes notes sound fuller and richer.
   - **`H3` (`3,000 Hz`, an octave + fifth higher)** tastes like **spicy
     pepper** — happens when both tops and bottoms of a loud wave get squashed
     into rock crunch!

**That's all these graphs are!** Nothing magical, nothing hidden — just four
friendly X-ray photos of the exact same 12 glass tubes!

</details>

---

<details>
<summary><strong>How to Read These Charts (Plain-English Symbol &amp; Word Decoder) (click to expand)</strong></summary>

If any chart label, Greek letter, or SPICE command looks unfamiliar, keep this
complete kitchen-table decoder right beside you:

| On the chart / formula | Plain-English meaning | Everyday analogy |
| --- | --- | --- |
| **`Va` / `Vp` (Plate voltage)** | The high voltage at the tube's top output pin (`a` = anode, `p` = plate — exact same pin!). | Height of the waterfall at the top of the tube. |
| **`Vg` / `Vg1` (Grid voltage)** | Small negative control voltage (`−1 V` to `−60 V`). More negative pinches the tube off. | How far you twist the garden-hose valve shut. |
| **`Vg2` (Screen voltage)** | Steady high `+` voltage (`~250 V`) on a pentode's second wire mesh. | The motorized conveyor belt pulling electrons forward. |
| **`Ia` / `Ip` (Plate current)** | Milliamps (`mA`) flowing through the tube from plate to cathode. | Gallons per minute flowing through the pipe. |
| **`Ig` / `Ig2` (Grid / Screen current)** | Electrons caught by control grid (`0` when `Vg <= 0`!) or screen grid (`~3–15 mA` on power pentodes). | Drops hitting the wire fence instead of passing through. |
| **Orange dot (Operating / Q-point)** | The tube's quiet resting spot from Philips / Mullard / RCA datasheets — proves our model matches real glass! | A car idling smoothly in the driveway before you hit the gas. |
| **DC Load Line (`Rp` / `RL`)** | Straight Ohm's-law line (`Ia = (B+ − Va) / Rp`) set by the plate resistor. Your circuit can *only* slide along this line. | A railroad track the tube's voltage and current must ride on. |
| **`P_a` (Plate dissipation, Watts)** | Heat power turning into warmth inside the plate: **`P_a = Va × Ia`**! Must stay below `P_max` (`1.2 W` on `ECC83`). | How hot a frying pan gets — cross the redline and the metal glows red! |
| **`gm`, `rp`, `μ`** | The three tube vitals: `gm` = grid sensitivity (`mS` = `mA/V`), `rp` = internal resistance (`kΩ`), `μ` = max voltage leverage (`μ = gm × rp`). | Touchy gas pedal (`gm`), pipe narrowness (`rp`), and crowbar leverage (`μ`). |
| **`−dVa/dVg` and `−(∂Va/∂Vg)`** | Calculus shorthand for **"slope!"** Literally: *"how many volts `Va` moves when you nudge `Vg` by `1 V`"* (holding current constant for `∂`). | Checking how steeply a hill rises for every 1 step forward. |
| **`Vpk` vs. `Vpp`** | **`Vpk`** = height from middle to ONE peak (`0.5 Vpk`); **`Vpp`** = full bottom-to-top height (`2 × Vpk = 1.0 Vpp`, or `58.9 Vpp` out!). | Measuring a wave from sea level to crest (`Vpk`) vs. trough to crest (`Vpp`). |
| **`H2`, `H3`, `H4`, `THD`** | Extra overtones (% of main note): `H2` = 2× freq (warm octave); `H3` = 3× freq (crunch); `THD` = total combined (`sqrt(H2² + H3² + ...)`). | Adding warm octave shimmer (`H2`) vs. gritty buzz (`H3`) to a pure flute note. |
| **`−86 dB` (Decibels)** | Audio scale for huge ratios: every `−20 dB` cuts a signal by `10×`! So `−86 dB` means `H2` got shrunk by **`20,000×`**! | Shrinking a megaphone shout down to a tiny whisper in another room. |
| **`.DC`, `.OP`, `.AC`, `.TRAN`, `.FOUR`** | Five SPICE test modes: `.OP` = quiet DC idle, `.DC` = turn a DC knob slowly, `.AC` = tiny 1 Hz wiggle test, `.TRAN` = play real time-moving waves, `.FOUR` = measure `H2`/`H3`/`THD`! | Five lab instruments: multimeter (`.OP`), curve tracer (`.DC`), gain meter (`.AC`), oscilloscope (`.TRAN`), spectrum analyzer (`.FOUR`). |

> **Everyday Intuition — Read Tube Curves Like a Car's Engine Dyno Chart:**
> * **Plate Curves (`Ia` vs. `Va`) = Horsepower Curves** at different gas-pedal positions (`Vg = 0 V` is foot-to-the-floor; `Vg = −4 V` is foot off the gas!).
> * **The Curved Red `1.2 W` / `25 W` Dissipation Line = The Tachometer Redline!** Stay **below and to the left** of that curve (`Va × Ia < P_max`), and your tube runs happily for years. Cross above it for too long, and the metal plate glows cherry-red (**red-plating**) and melts!
>
> **Worked Example — `ECC83` vs. `ECC82` Facing the Exact Same `±4 V` Signal:**
> Glance at the Triode Comparison plot below:
> * Feed a big **`±4 V`** pedal signal into an **`ECC83`** (which cuts off around `−3.5 V`): it slams straight into cutoff on one side and grid clipping on the other → **thick rock overdrive!**
> * Feed that exact same **`±4 V`** signal into an **`ECC82`** biased at `−8.5 V`: it barely uses half its linear travel (`−4.5 V` to `−12.5 V`) → **razor-clean HiFi headroom!** That is why guitar preamps put `ECC83` up front and HiFi line stages love `ECC82` and `6SN7GT`!

</details>

---

## Visual Summary: How to Read the Characteristic Charts

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [ECC83 four-panel chart](../../figures/ecc83-characteristics-plot.svg) | Plate `Va` vs. `Vg` for `47k/100k/220k` loads; constant-current `Vg` contours; `100 kΩ` DC load line with `1.2 W` limit; `gm`, `rp`, `μ` vs. `Ip` | Use the load-line panel to find the Q-point; read `gm/rp/μ` from the bottom-right panel at that current. Changing load resistance changes output swing and gain. |
| [Transfer curves](../../figures/tube-transfer-curves-plot.svg) | `Ip` vs. `Vg` for `ECC83`, `ECC82`, `ECC81`, `ECC88`, `300B`, and `EL34` screen sweep | Vertical axis current, horizontal axis grid voltage. The horizontal spacing/shape shows cutoff and grid-current onset; `EL34` screen sweep shows how `Vg2` shifts the family. |
| [Triode comparison](../../figures/triode-comparison-plot.svg) | Four panels: plate-vs-grid, constant-current contours, `gm` vs. `Ip` with datasheet dots, and positive grid current | Compare slopes: higher `gm` means a steeper transfer curve; the positive-grid panel shows grid current turning on above `0 V`. |
| [Pentode comparison](../../figures/pentode-screen-and-parameters-plot.svg) | `EL34/EL84` plate and screen current vs. `Vg1`, `EL34` screen-voltage sweep, triode-strapped curves for all five power tubes, and `gm` vs. `Ip` | Read plate vs. screen current split, see how `G2` shifts plate current, and compare pentode vs. triode-strapped slopes. |
| [Harmonic analysis](../../figures/tube-harmonics-plot.svg) | Four `.FOUR` panels: `H2/H3` bars across 12 tubes, `ECC83` harmonics vs. drive, `EL34` pentode vs. triode distortion across load, and single-ended/push-pull comparison | Read bar height as % of fundamental; watch `H2` grow as drive enters positive grid; read the `H2` null and distortion tradeoff across load. |

**How to read any chart in this article:** pick a grid-voltage curve, pick a
plate voltage on the x-axis, and read plate current on the y-axis. Then lay a
straight load line across the family to see where your resistor or transformer
will park the tube. Check the dissipation hyperbola and the grid-current region
before calling the operating point safe.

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

![Four ECC83 characteristic panels: common-cathode plate voltage versus grid voltage for 47k, 100k and 220k loads, constant-current Vg versus Va contours, a 100 kΩ DC load line with the 1.2 W dissipation limit, and small-signal gm, rp and μ versus plate current.](../../figures/ecc83-characteristics-plot.svg)

> **Put Your Finger on Each Panel (30-Second Visual Guided Tour):**
> - **Top-Left (`Va` vs. `Vg`):** Trace along the bottom axis to **`−1.5 V`**, then look straight up to the middle orange `100 kΩ` curve — you hit **`172.3 V`**! Notice how the steeper `220 kΩ` curve drops faster (higher gain!), while the gentler `47 kΩ` curve stays flatter (cleaner headroom!).
> - **Top-Right (`Vg` vs. `Va` constant-current lines):** Pick any tilted line (say `1.0 mA`). Move right by `100 V` on `Va` and notice `Vg` only needs to drop by `1 V` to hold current constant — that `100 V ÷ 1 V = 100` ratio IS literally **`μ ≈ 100`**!
> - **Bottom-Left (DC Load Line + `1.2 W` Redline):** See the straight tilted line running from `(0 V, 2.5 mA)` down to `(250 V, 0 mA)`? That's `Ia = (250 − Va) / 100 kΩ`! Notice the orange resting dot sits way below the dashed red `1.2 W` danger curve (`0.134 W` vs `1.2 W` — super cool!).
> - **Bottom-Right (`gm`, `rp`, `μ` vs. `Ia`):** Slide right along the bottom to `Ia = 1.2 mA` — notice how **`μ`** stays almost dead flat near `100`, while **`gm`** rises (`1.64 mS`) and **`rp`** falls (`61.3 kΩ`) as current increases! That's why biasing a tube a tiny bit hotter gives slightly lower `rp` and stronger drive!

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

**Line-by-Line Plain-English SPICE Decoder (Plot 1 Sweep):**
- `ECC83 plate voltage versus grid voltage` — Title line (human label).
- `.INCLUDE "standard-analog.lib"` — Loads the built-in `ECC83` tube model.
- `VB bplus 0 250` — Main `B+` power supply: **`+250 V`** between wire `bplus` and ground `0`.
- `RP bplus plate 100k` — **`100 kΩ`** (`100,000 Ω`) plate resistor connecting `bplus` down to the tube's `plate` wire.
- `VG grid 0 -1.5` — Input grid voltage source wired between `grid` and ground `0`, resting at `−1.5 V` (swept automatically by `.DC` below!).
- `X1 plate grid 0 ECC83` — Drops in our `ECC83` triode in **`P, G, K`** pin order: Plate → `plate`, Grid → `grid`, Cathode → `0` (ground).
- `.DC VG -4 1 0.05` — Turns knob `VG` smoothly from **`−4 V`** (cutoff) up to **`+1 V`** (overdrive) in tiny **`0.05 V`** steps (`101` points total!) to draw the exact orange `100 kΩ` curve in Panel 1 above.
- `.SAVE V(plate)` — Saves the plate voltage at every single step so you can plot `Va` vs. `Vg`!
- `.END` — Marks the end of the circuit.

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

![Transfer curves plotting plate current versus control-grid voltage across swept plate voltages for ECC83, ECC82, ECC81, ECC88 and 300B, and across swept screen voltages for EL34.](../../figures/tube-transfer-curves-plot.svg)

## Triode Family Comparison

**Plain English:** Not all triodes do the same job — `ECC83` gives huge
voltage boost for tiny signals, medium tubes (`ECC82`, `6SN7GT`, `12BH7A`)
handle bigger swings cleanly, and `300B` is a powerhouse built to drive a
speaker. For the full illustrated story and live electron animation, see
[How Triodes Work](triode-junior-guide.md) and the
[Animated Triode Junior Lab](../../interactive/triode-junior-animation.html).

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

![Four-panel triode comparison showing common-cathode plate versus grid voltage, constant-current Vg versus Va contours, transconductance gm versus plate current with datasheet dots, and positive grid current above 0 V.](../../figures/triode-comparison-plot.svg)

## Power Pentodes and Beam Tetrodes

**Plain English:** Pentodes add a second mesh (the **screen grid `G2`**, held
at a steady `250 V`) so they can push big speaker currents (`45–140 mA`) cleanly
even while the plate voltage swings wildly up and down. Wire `G2` to `P`
(**triode-strapped**) and they behave like classic triodes again! For the full
illustrated story and live electron animation, see
[How Pentodes Work](pentode-junior-guide.md) and the
[Animated Pentode Junior Lab](../../interactive/pentode-junior-animation.html).

All five power tubes share `KOREN_PENTODE` (`P, G2, G1, K`) — see
[Pentode model and accuracy](../analog-subcircuits.md#pentode-model-and-accuracy)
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

![Four-panel power-tube comparison showing EL34 and EL84 plate and screen currents versus Vg1, EL34 plate current across screen voltage Vg2, triode-strapped curves for all five power tubes at −10 V, and transconductance gm versus plate current.](../../figures/pentode-screen-and-parameters-plot.svg)

## Harmonic Distortion Analysis (`.FOUR`)

**Plain English:** When a pure musical note passes through a gently curved
tube, it picks up quiet overtones called **harmonics**. Triodes mostly add
**`H2`** (one octave higher — perceived as musical "warmth"), while pushing a
tube hard into clipping adds **`H3`** (crunchier overdrive). Pairing two tubes
in **push-pull** cancels `H2` almost completely!

Using SpiceSharpParser's built-in [`.FOUR`](../four.md) statement over a 1 kHz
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
  [ecc83-el84-single-ended.cir](../../../../circuits/vacuum-tubes/ecc83-el84-single-ended.cir),
  speaker distortion rises from `1.71% H2 / 0.47% H3` at `0.42 W` (`50 mVpk`)
  to `8.37% H2 / 7.24% H3 / 11.1% THD` at `4.25 W` (`200 mVpk`) into `8 Ω`.

![Four-panel .FOUR 1 kHz harmonic analysis: H2 versus H3 bars across all twelve tubes, ECC83 H2/H3/H4/THD versus input drive showing positive-grid onset, EL34 pentode versus triode-strapped distortion across plate load RL with the H2 null at 1.45 kΩ, and single-ended versus balanced push-pull EL34 harmonic cancellation.](../../figures/tube-harmonics-plot.svg)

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

**Line-by-Line Plain-English SPICE Decoder (`.FOUR` Harmonics Check):**
- `ECC83 Class A harmonic check` — Title line.
- `.INCLUDE "standard-analog.lib"` — Loads the `ECC83` tube model.
- `VB b 0 250` — Main `B+` supply: **`+250 V`** between `b` and ground `0`.
- `RP b p 100k` — **`100 kΩ`** plate load resistor from `b` down to plate `p`.
- `RG src g 100k` — **`100 kΩ`** grid-stopper resistor between the signal source `src` and the tube's grid pin `g`. While `g` stays negative (`Ig = 0`), zero current flows through `RG` so it doesn't shrink the signal at all! Once `src` pushes above `0 V` (loud overdrive), `RG` turns grid current into soft peak clipping!
- `VG src 0 DC -1.5 SIN(-1.5 0.5 1k)` — Our input source! For `.OP` resting setup it sits at `DC -1.5 V`; for `.TRAN` time playback it generates a smooth sine wave centered at **`−1.5 V`**, wiggling **`±0.5 V`** peak (`1.0 Vpp`), at **`1,000 Hz` (`1k`)**!
- `X1 p g 0 ECC83` — Connects the `ECC83` (`P = p`, `G = g`, `K = 0`).
- `.TRAN 2u 3m 0 2u` — Plays the circuit forward in real time for **`3 ms`** (`3` complete waves of a `1 kHz` note, since `1 / 1000 s = 1 ms` per wave!), saving points every **`2 µs`** (`0.000002 s`) with max timestep **`2 µs`** so curves stay razor-accurate!
- `.FOUR 1k V(p)` — Tells SPICE: *"Take the last full `1 ms` cycle of `V(p)` (1 full `1,000 Hz` wave), run a Fourier recipe breakdown, and print the exact `%` of `H2` (`2 kHz`), `H3` (`3 kHz`), `H4`, `H5`, and total `THD`!"*
- `.END` — Marks the end of the file.

---

## Slow-Motion Freeze-Frame: Follow ONE `1 kHz` Note Into `.FOUR` Harmonics!

Ever wondered where **`2.36% H2`**, **`0.30% H3`**, and **`2.38% THD`** in
that exact `.FOUR` netlist actually come from? Let's freeze one complete
`1.00 ms` wave of that `1,000 Hz` sine note at **three instants** and watch the
harmonics appear right in front of our eyes!

```text
Circuit: B+ = 250.0 V,  Rp = 100 kΩ (1.00 mA drops 100.0 V!),  RG = 100 kΩ,  K = 0 V

Freeze-Frame A — SILENCE / WAVE CROSSING ZERO (t = 0.00 ms):
  1. Source VG = -1.50 V.  Because grid is negative, Ig = 0 mA -> drop across RG = 0.0 V!
  2. Grid pin g = -1.50 V.  ECC83 draws Ia = 0.777 mA (0.78 mA).
  3. Drop across Rp (100 kΩ) = 0.777 mA × 100 kΩ = 77.7 V.
  4. Plate output Va = 250.0 V - 77.7 V = 172.3 V.
  5. Heat check (Redline safety!):
     P_a = Va × Ia = 172.3 V × 0.000777 A = 0.134 W!
     Compare to the red 1.2 W hyperbola: 0.134 W ÷ 1.2 W = 11% -> super cool & safe!

Freeze-Frame B — POSITIVE NOTE PEAK (t = 0.25 ms, quarter-cycle):
  1. Source VG = -1.50 V + 0.50 V = -1.00 V.  Still negative -> Ig = 0 -> grid g = -1.00 V!
  2. Faucet opens wider: Ia rises to 1.085 mA (1.09 mA).
  3. Drop across Rp = 1.085 mA × 100 kΩ = 108.5 V.
  4. Plate output Va = 250.0 V - 108.5 V = 141.5 V.
  5. Downward swing from idle = 141.5 - 172.3 = -30.8 V!

Freeze-Frame C — NEGATIVE NOTE VALLEY (t = 0.75 ms, three-quarter cycle):
  1. Source VG = -1.50 V - 0.50 V = -2.00 V.  Grid g = -2.00 V!
  2. Faucet pinches tighter: Ia drops to 0.497 mA (0.50 mA).
  3. Drop across Rp = 0.497 mA × 100 kΩ = 49.7 V.
  4. Plate output Va = 250.0 V - 49.7 V = 200.3 V.
  5. Upward swing from idle = 200.3 - 172.3 = +28.0 V!

THE "AHA!" MOMENT — HOW .FOUR CALCULATES H2 AND THD FROM THOSE TWO NUMBERS:
  - Total peak-to-peak swing = 200.3 V - 141.5 V = 58.8 Vpp (~58.9 Vpp in .TRAN!)
  - Bottom half swung 30.8 V, while top half only swung 28.0 V!
  - Difference between the two halves = 30.8 - 28.0 = 2.8 V lopsided!
  - Average half-swing = (30.8 + 28.0) ÷ 2 = 29.4 V.
  - Classic 2nd-harmonic shortcut: H2 ≈ (30.8 - 28.0) ÷ (4 × 29.4) = 2.8 ÷ 117.6 = 2.38%!
    (.FOUR computes the exact Fourier integral and finds H2 = 2.36%, H3 = 0.30%!)
  - Check Total Harmonic Distortion (Pythagorean combination of harmonics!):
    THD = sqrt(H2² + H3²) = sqrt(2.36² + 0.30²) = sqrt(5.57 + 0.09) = sqrt(5.66) = 2.38%!
```

Look at that: **`2.38%`** matches SPICE's exact `.FOUR` readout down to the
hundredth of a percent — using nothing harder than subtraction and a square
root!

---

## What If I Change a Part? (4 Concrete Everyday Chart & Sound Scenarios)

1. **Scenario 1 — Healthy Sweet Spot (`ECC83`, `Rp = 100 kΩ`, `0.5 Vpk` drive):**
   - **On the chart:** Sits dead-center on the straight part of the `100 kΩ` load line (`172.3 V`, `0.134 W` heat), never touching cutoff or `Vg = 0 V`.
   - **What you actually hear:** Clean, lush, full-bodied boost (`58.9 Vpp`) with a subtle `2.36% H2` golden octave shimmer and virtually zero harshness (`0.30% H3`).
2. **Scenario 2 — Beginner Mistake: Slamming a Loud `2.2 Vpk` Pedal Into the Same `ECC83` Stage!**
   - **On the chart:** The positive peak (`−1.5 + 2.2 = +0.7 V`) slams straight past `0 V`, waking up `BGRID` through the `100 kΩ` grid stopper `RG`, while the negative valley (`−1.5 − 2.2 = −3.7 V`) hits cutoff! On the `.FOUR` plot, **`H3` skyrockets from `0.30%` to `13.29%`**, overtaking `H2` (`4.05%`)!
   - **What you actually hear:** Clean HiFi sparkle suddenly turns into **thick, crunchy, buzzy rock guitar distortion**!
   - **Simple 1-step fix (if you wanted clean HiFi):** Either turn input volume down below `1.0 Vpk`, OR swap in a wider-headroom triode like **`ECC82`** or **`6SN7GT`** biased at `−8 V`!
3. **Scenario 3 — Choosing `EL34` Transformer Load `RL` (`1.45 kΩ` Null vs. `5.0 kΩ` Saturation):**
   - **On the chart:** Glance at Panel 3 of the `.FOUR` figure above! At `RL = 1.45 kΩ`, `EL34`'s pentode `H2` plunges through a magic notch right down to **`0.13%`** because knee rounding at the bottom perfectly cancels cutoff squeezing at the top! Crank `RL` up to `5.0 kΩ`, and `H2` explodes to **`16.8%`**!
   - **What you actually hear:** Near `1.5–2.5 kΩ`, crisp, balanced power-amp punch; at `5.0 kΩ`, thick, syrupy, heavily compressed vintage roar (or flip to **Triode-Strapped** for `< 0.8%` ultra-clean HiFi at lower wattage!).
4. **Scenario 4 — Leaving `RK = 1.5 kΩ` Unbypassed (or Pairing Two `EL34`s in Push-Pull):**
   - **What happens:** Leaving `RK = 1.5 kΩ` unbypassed on an `ECC83` immediately slices **both** `H2` (`0.840% → 0.415%`) and `H3` (`0.077% → 0.039%`) in **half** via local negative feedback! And pairing two matched `EL34`s in balanced push-pull annihilates `H2` from **`6.071%` down to `0.0003%` (`−86 dB`!)** while leaving `H3 = 3.83%` untouched!
   - **What you actually hear:** Unbypassed `RK` and balanced push-pull sound **tighter, cleaner, drier, and studio-accurate** — whereas single-ended Class A (`300B` or `EL84`) sounds **warmer, bloomier, and sweeter** because `H2` stays intact!

---

## Wait, I'm Still Confused! (6 Honest Beginner Curve & Harmonics Questions)

- **Wait — why is `P_a = 1.2 W` curved like a ski slope (a hyperbola) instead of a straight line?**
  Because power is **`Va × Ia`**! If `Va` is huge (`300 V`), you can only allow
  `4 mA` (`300 × 0.004 = 1.2 W`). If `Va` is smaller (`100 V`), you can safely
  allow `12 mA` (`100 × 0.012 = 1.2 W`). Connecting `(300 V, 4 mA)`,
  `(200 V, 6 mA)`, and `(100 V, 12 mA)` draws a smooth curved ski slope!
- **Why does `ECC83` say `1.64 mS` for `gm` — what even IS a "milliSiemen (`mS`)"?**
  Don't let the fancy German surname scare you! **`1 mS` literally just means
  `1 mA per Volt`!** So `gm = 1.64 mS` simply says: *"If you nudge the grid up
  by `+1 V`, plate current jumps by about `+1.64 mA`!"* (Old 1950s American
  datasheets called it `1,640 µmho` — "ohm" spelled backwards! Same number!)
- **Why did the `.FOUR` test run for `3 ms` (`3` full cycles) instead of just `1 ms` (`1` cycle)?**
  Just like a pendulum needs a moment to settle into a smooth rhythm, running
  `3 ms` lets any tiny startup hiccup die out so `.FOUR` measures a rock-steady
  final `1 ms` wave!
- **How can balanced push-pull cancel `H2` (`6.071% → 0.0003%`) without canceling my actual music?!**
  Great catch! Think of two singers holding identical distorting megaphones,
  except Singer B sings upside-down (`−Music`), and the transformer subtracts
  `A − B`:
  - The real music adds up **double**: `(+Music) − (−Music) = +2 × Music`!
  - The lopsided `H2` bump points the *same* direction on both tubes (`+H2` on
    both!), so subtracting kills it: `(+H2) − (+H2) = 0`!
- **Wait — if `THD = 2.38%` sounds "warm," why do modern solid-state amps brag about `0.001% THD`?**
  Human ears are surprisingly forgiving of gentle **even-order `H2`** (`1%–3%`
  sounds rich and lush, because an octave overtone blends harmoniously with
  every musical note!), whereas even `0.5%` of harsh high-order **odd
  clipping (`H5, H7, H9`)** sounds abrasive and gritty. That's why **which**
  harmonics you have matters even more than the single `THD` number!
- **Why did `1 Hz` get used for the `.AC` sweeps of `gm`, `rp`, and `μ`?**
  At `1 Hz` (super slow!), the tube's tiny internal picofarad capacitors
  (`CGP`, `CGK`, `CPK`) act completely invisible, letting SPICE measure pure
  textbook `gm`, `rp`, and `μ` without high-frequency roll-off!

---

## 30-Second Sanity Check (Predict Before Peeking!)

Guess each one before clicking the answer!

1. **Puzzle 1 (Redline Math):** An `ECC83` (max plate heat `1.2 W`) is idling at `Va = 200 V` and `Ia = 1.0 mA` (`0.001 A`). How many watts of heat is its plate making — safe or melting?
   <details><summary>Click to peek at the answer</summary>
   `P_a = Va × Ia = 200 V × 0.001 A =` **`0.20 W`** — way below `1.2 W` (only 17% of the redline), super cool and safe!
   </details>

2. **Puzzle 2 (Spotting `H2` vs. `H3`):** You measure a `1,000 Hz` guitar note coming out of an amp and see a strong extra tone at **`2,000 Hz`** and almost nothing at `3,000 Hz`. Is that **`H2` (warm octave)** or **`H3` (crunch)**?
   <details><summary>Click to peek at the answer</summary>
   **`H2`!** `2 × 1,000 Hz = 2,000 Hz` (2nd harmonic, one musical octave up — warm single-ended triode character!). `3,000 Hz` (`3 × 1,000 Hz`) is `H3`.
   </details>

3. **Puzzle 3 (Clean Headroom Picker):** You have a hot studio synth putting out a huge `±4.0 V` signal and want it boosted **cleanly with almost zero distortion**. From our Triode Comparison chart, should you pick `ECC83` (`−1.5 V` bias) or `6SN7GT` (`−8.0 V` bias)?
   <details><summary>Click to peek at the answer</summary>
   **`6SN7GT`**! A `±4.0 V` wave around `−8.0 V` swings cleanly from `−4.0 V` to `−12.0 V` without ever touching `0 V` or cutoff, whereas `ECC83` would clip violently on both sides!
   </details>

4. **Puzzle 4 (Push-Pull Mystery):** Two perfectly matched `EL34` tubes run in a balanced push-pull HiFi amp. One single `EL34` alone makes `6.07% H2` and `3.83% H3`. Roughly what `H2` and `H3` will the balanced pair produce?
   <details><summary>Click to peek at the answer</summary>
   **`H2 ≈ 0.00%` (`0.0003%`)** (canceled out!) and **`H3 ≈ 3.83%`** (unchanged, because odd harmonics are symmetric and don't cancel in push-pull!).
   </details>

## Reproducing the Figures and HTML Explorer

Run the documentation figure pipeline from the repository root to regenerate
all SVG figures and the offline interactive explorer:

```powershell
dotnet run --project tools/docs-figures -p:GeneratePackageOnBuild=false -- .
python tools/docs-figures/plots.py
```

See [Generating the article figures](../../../../tools/docs-figures/README.md) for
details.
