# Junior Guide & Lab: Transistor Amps, Speakers & Powering Them Without Transformers

[Open Interactive Workbench](../interactive/transistor-amp-speaker-power-lab.html) · [← Previous: Transistor Preamps Lab](transistor-preamp-junior-guide.md) · [BJT Device Guide](bjt.md) · [BJT Audio Preamp Cookbook](../../../circuits/cookbook/pure-spice/bjt-audio-preamplifier/README.md) · [Compare: Tube Output & Power Transformers (Lab 19)](tube-output-power-transformer-junior-guide.md)

**If you just came from vacuum-tube amplifiers (like [Lab 3](tube-transformer-junior-guide.md)
and [Lab 19](tube-output-power-transformer-junior-guide.md)), you saw two
massive blocks of iron bolted to every chassis: a heavy Output Transformer
(`OPT`) to drive the `8 Ω` speaker and a heavy `50/60 Hz` Power Transformer
(`PT`) plugged into the wall.**

Open a modern transistor guitar amp, HiFi receiver, car stereo, or portable
Bluetooth speaker and **both giant iron blocks are often completely gone!**
How can a pair of tiny silicon transistors drive an `8 Ω` or `4 Ω` loudspeaker
directly — and how do you safely power them from a single `12 V` battery, a
`24 V` laptop brick, USB-C, or a split-rail supply without heavy iron?

> **Experiment live!** Open the offline
> [Transistor Amp & Power Workbench](../interactive/transistor-amp-speaker-power-lab.html)
> to switch between **Single-Supply Cap-Coupled**, **Split-Rail Direct OTL**,
> **Bridge-Tied Load (`BTL` — `4×` power!)**, and **Class B vs. Class AB**
> speaker stages — then flip to the **Power Supply & Thermal Sizer** to see why
> solid-state amps need `10,000 µF` filter caps, how isolated `SMPS` bricks
> replace `60 Hz` iron safely, and why transistors run hottest at **`40.5%`
> volume**, not full blast!

---

## 1. Why Transistors Don't Need an Output Transformer (`OPT`)

Vacuum tubes are **high-voltage, low-current** valves (`250–450 V`, `50–100 mA`,
plate resistance `r_p ≈ 1–40 kΩ`). Connecting an `8 Ω` speaker directly to a
tube plate is like putting a bicycle in 21st gear on a vertical cliff — the
tube barely moves any power without an impedance-matching transformer
(`Z = N² × 8 Ω`).

**Transistors (`BJT`s and `MOSFET`s) flip the physics upside down:**

| Property | Vacuum-Tube Power Stage (`EL34`, `EL84`) | Transistor Power Stage (`TIP31/32`, `2SC5200/2SA1943`) |
| --- | --- | --- |
| **Operating regime** | High voltage (`250–450 V`), low current (`50–150 mA`) | Low voltage (`12–60 V`), **high current (`1–15 A`!)** |
| **Complementary polarity?** | **No!** Electrons only flow cathode → plate (`N`-type only) | **Yes!** Matched **`NPN` + `PNP`** (or `N-MOS` + `P-MOS`) pairs |
| **Native output impedance** | `700 Ω – 40 kΩ` (needs `OPT` gearbox) | **`0.05 – 0.3 Ω`** as an Emitter Follower (`< 0.02 Ω` with NFB!) |
| **Output Transformer (`OPT`)?** | **Required** (except exotic multi-tube OTLs) | **Not needed!** Direct-coupled or single coupling cap |
| **Damping Factor (`R_spk / R_out`)** | `2 – 20` (warm, looser bass) | **`50 – 500+`** (iron grip on speaker cone!) |

### Why You Still Can't Wire a Speaker Straight to a Single Common-Emitter Transistor

Every beginner tries this once: take the [Common-Emitter amplifier](bjt.md#typical-usage),
swap the `4.7 kΩ` collector resistor for an `8 Ω` speaker, and expect loud
music. **Three things go wrong immediately:**

1. **DC Current Bakes the Speaker Cone:** Steady DC bias current (`0.5–1.5 A`)
   flows continuously through the `8 Ω` voice coil, pushing the paper cone
   permanently forward (asymmetrical clipping!) and heating the coil even when
   no music is playing.
2. **Terrible Efficiency (`< 8%` to `25%`):** A single Class A transistor with
   a resistive pull-up wastes most of the power supply's energy as constant
   heat.
3. **Gain Collapse:** A Common-Emitter stage's voltage gain is roughly
   `A_v ≈ −R_load / r_e`. Loading its collector with `8 Ω` collapses gain and
   forces huge quiescent current just to swing a few volts.

**The real solution splits the job into two specialized teams:**
- **Voltage Gain Stage (Preamp / `VAS`):** Small-signal transistors operating
  at `1–10 mA` amplify a tiny `0.1 V` guitar/line signal up to full speaker
  voltage swing (`±5 V` to `±30 V`), where load impedance is high (`kΩ`).
- **Complementary Emitter-Follower Output Stage (Current Buffer):** A matched
  **`NPN` + `PNP`** pair wired in **Common-Collector** configuration gives
  voltage gain `A_v ≈ 0.98×` (no voltage boost!) while multiplying current by
  **`β ≈ 50–150×`** — presenting a rock-solid **`< 0.1 Ω`** source directly to
  your `8 Ω` speaker!

---

## 2. Three Transformerless Ways to Connect & Drive a Speaker

Once you have a complementary `NPN/PNP` emitter follower, there is only one
rule left: **never let steady DC voltage sit across the speaker voice coil.**
There are three classic transformerless (`OTL` = *Output TransformerLess*) ways
to achieve `0 V DC` across the speaker:

| Topology | Supply Required | Output Cap `C_out`? | Clean `8 Ω` Power (`V_drop ≈ 1.8 V`/rail) | Best Use Case |
| --- | :---: | :---: | :---: | --- |
| **1. Single-Supply Cap-Coupled** | Single **`+Vcc`** (`12–24 V`) | **Yes** (`1,000–2,200 µF`) | `((Vcc/2) − 1.8)² / 16`<br>*`12 V → ~1.1 W` · `24 V → ~6.5 W`* | Simple bench amps, vintage portable radios, single wall-wart |
| **2. Split-Rail Direct-Coupled** | Dual **`±V`** (`±15` to `±45 V`) | **None!** (`0 V` midpoint) | `(V − 1.8)² / 16`<br>*`±15 V → ~10.9 W` · `±24 V → ~30.8 W`* | Home HiFi receivers, studio monitors, big solid-state guitar amps |
| **3. Bridge-Tied Load (`BTL`)** | Single **`+Vcc`** (`5–24 V`) | **None!** (`Vcc/2 − Vcc/2 = 0 V`) | `(Vcc − 3.6)² / 16` (**`~4×`!**)<br>*`12 V → ~4.4 W` · `24 V → ~26.0 W`* | Car stereos (`12–14.4 V`), Bluetooth speakers (`3.7–5 V`), laptop-brick HiFi amps! |

### Topology 1: Single-Supply Capacitor-Coupled OTL (`+Vcc` + Big `C_out`)

You only have ONE power rail (say `+12 V` or `+24 V`). You bias the `NPN/PNP`
midpoint halfway up at **`+Vcc / 2`** so the output can swing equally up toward
`+Vcc` and down toward `0 V`. Then you place a large electrolytic capacitor
**`C_out`** in series with the speaker:

- **At DC (`0 Hz`):** `C_out` charges to `+Vcc / 2` and blocks `100%` of the DC
  current from reaching the speaker.
- **At audio (`20 Hz – 20 kHz`):** `C_out` acts like a wire, passing AC music
  straight into the `8 Ω` voice coil!
- **Bass Cutoff Formula:** `C_out` and `R_spk` form a high-pass filter:
  ```text
  f_low (-3 dB)  =  1 / (2π · R_spk · C_out)
  ```
  - `C_out = 100 µF` into `8 Ω` → **`f_low = 199 Hz`** (tinny, zero bass!).
  - `C_out = 470 µF` into `8 Ω` → **`f_low = 42.3 Hz`** (compact bookshelf).
  - `C_out = 2,200 µF` into `8 Ω` → **`f_low = 9.0 Hz`** (full deep bass — use
    `4,700 µF` for a `4 Ω` speaker!).
- **Trade-offs:** That big `2,200 µF` capacitor creates a loud **"turn-on
  thump"** as it initially charges to `Vcc / 2` through the speaker, and its
  reactance reduces bass damping below `50 Hz`.

### Topology 2: Split-Rail Direct-Coupled OTL (`±V`, Zero Output Cap!)

Give the `NPN` collector **`+V`** and the `PNP` collector **`−V`**. Now the
idle midpoint sits naturally at **`0.00 V DC`** — the exact same DC potential
as ground! Connect the speaker straight from the output emitters to `0 V` with
**no output transformer AND no output capacitor**:

- **Frequency response reaches all the way to DC (`0 Hz`)** with zero cap phase
  shift or turn-on charging surge.
- **Safety Warning:** Because there is no coupling capacitor or transformer
  blocking DC, if an output transistor fails short-circuited, the full `+30 V`
  rail connects straight to your speaker and burns the voice coil in seconds!
  Real split-rail HiFi amps always add a **DC-offset speaker-protection relay**
  (and output fuses) that disconnects the speaker within milliseconds if DC
  offset exceeds `±1.5 V`.

### Topology 3: Bridge-Tied Load (`BTL`) — `4×` Power From ONE Rail & NO Cap!

How does a `12 V` car stereo produce `15–20 W` per channel without a bulky
output transformer or a `±25 V` split rail, and how does a `5 V` USB speaker
sound loud without a huge `2,200 µF` capacitor? **Bridge-Tied Load (`BTL`)!**

- Build **two identical single-supply amplifiers** (Amp A and Amp B), both
  idling at `+Vcc / 2`.
- Feed Amp A the normal signal (`+V_in`) and Amp B the inverted mirror image
  (`−V_in`).
- Wire the speaker **floating between Output A and Output B** (neither speaker
  wire touches ground!):
  1. **Zero DC, Zero Cap:** At idle, `V_A = +Vcc / 2` and `V_B = +Vcc / 2`, so
     `V_spk = V_A − V_B = 0.00 V` automatically!
  2. **`2×` Voltage Swing = `4×` Power!** When `V_A` swings up near `+Vcc`
     while `V_B` swings down near `0 V`, the speaker sees **twice the peak
     voltage** (`2 × V_pk`). Since `P = V² / (2 · R_spk)`, doubling voltage
     **quadruples output power (`4×`)**!
  3. **Watch the Effective Load:** Because each amplifier pushes the full
     speaker current while only swinging half the total speaker voltage, each
     half effectively sees **`R_spk / 2`** (`8 Ω` bridged draws current like
     `4 Ω` single-ended; `4 Ω` bridged acts like a brutal **`2 Ω`** load!).

![Three transformerless OTL transistor speaker output topologies side-by-side: Single-Supply Cap-Coupled, Split-Rail Direct OTL, and Bridge-Tied Load (BTL, 4x power, no output cap).](../figures/transistor-amp-otl-topologies-diagram.svg)

![Transistor amplifier clean 8-ohm output power across Single-Supply Cap-Coupled, BTL (4x power), and Split-Rail OTL topologies on the left, and Class AB worst-case 40.5% heat dissipation versus Class D on the right.](../figures/transistor-amp-speaker-power-plot.svg)

---

## 3. Inside the Complementary Class AB Stage: Crossover Distortion, Thermal Runaway & Zobel Networks

### Class B's `±0.65 V` Dead Zone (Crossover Distortion)

A silicon `NPN` base-emitter junction does not start conducting until
`V_be ≈ +0.65 V`; a `PNP` stays completely OFF until `V_eb ≈ +0.65 V`. If you
tie the `NPN` and `PNP` bases directly together (**pure Class B**), the input
must cross a **`~1.3 V` wide dead zone** around zero where **BOTH**
transistors are completely OFF!

Every time the music crosses zero, the output flattens into a jagged horizontal
step (**crossover distortion**) — sounding harsh and buzzy, and getting *worse*
as you turn the volume *down*!

### The Fix: Class AB Biasing (2 Diodes or a `V_be` Multiplier)

Place **two forward-biased silicon diodes** (`D1`, `D2`, dropping `~1.3 V`)
between the `NPN` base and `PNP` base — or better yet, an adjustable
**`V_be` multiplier** (one transistor + two resistors acting as a tunable
`1.2–2.0 V` voltage spreader). Now both output transistors sit gently pre-opened
at a small idle current (**`I_q ≈ 20–50 mA`**):

- One transistor smoothly hands the baton to the other right through `0 V` —
  slashing crossover THD by **`10×–50×`**!

### Thermal Runaway & Emitter Ballast Resistors (`0.22–0.47 Ω`)

A silicon transistor's turn-on voltage `V_be` **drops by `−2 mV` for every
`+1 °C` it heats up!** If the bias diodes stay cool on the PCB while the power
transistors heat up by `+50 °C`, their `V_be` requirement drops by `100 mV` —
which exponentially multiplies idle current `I_q`, making them even hotter,
which drops `V_be` further, until the transistors **self-destruct (thermal
runaway)**!

Two simple hardware rules completely prevent thermal runaway:
1. **Thermally couple the bias diodes / `V_be` multiplier transistor directly
   onto the power heatsink** so the bias spread drops by `−2 mV/°C` in lockstep
   with the output transistors!
2. **Add Emitter Ballast Resistors (`R_e = 0.22–0.47 Ω`, `2–5 W`)** in series
   with each output emitter. If current tries to surge, the voltage drop
   `I_e × R_e` rises and automatically pinches `V_be` back down (local thermal
   negative feedback!).

### Real Speakers Aren't Pure `8 Ω` Resistors: Voice-Coil Inductance & Zobel Networks

A real `8 Ω` speaker voice coil is a coil of copper wire wrapped around a
magnet: it has DC resistance **`R_e ≈ 6.4 Ω`**, a mechanical bass resonance
peak around **`40–90 Hz`**, and series voice-coil inductance **`L_vc ≈
0.3–1.0 mH`**. Above `20 kHz`, `X_L = 2π f L_vc` makes the speaker look like an
open circuit (`> 50 Ω`), which can destabilize global negative feedback!

That's why nearly every transistor power amp puts a tiny **Zobel (Boucherot)
network (`10 Ω` in series with `100 nF`)** directly across the amplifier output
to ground — keeping the load neatly resistive above `50 kHz` so the amp never
breaks into ultrasonic oscillation!

![Schematic showing a heatsink-mounted Vbe multiplier preventing thermal runaway, 0.33-ohm emitter ballast resistors, a 10-ohm plus 100-nF Zobel stability network, and a real speaker voice-coil model.](../figures/transistor-amp-speaker-zobel-diagram.svg)

---

## 4. How to Power Transistor Amps — With AND Without a Heavy Iron Transformer

Now comes the second half of the puzzle: **where do the DC rails (`+12 V`,
`+24 V`, or `±25 V`) come from?**

> **CRITICAL SAFETY RULE — NEVER USE AN UN-ISOLATED MAINS "TRANSFORMERLESS" SUPPLY FOR AUDIO!**
>
> Beginners sometimes search "transformerless power supply" and find **capacitive
> droppers** or **direct-rectified `120/230 V` wall mains** used inside sealed
> LED light bulbs. **NEVER build one for an audio amplifier!** Without galvanic
> isolation, your amplifier's `0 V` ground sits **live at lethal `120/230 V`
> mains voltage** — touching a guitar string, `3.5 mm` AUX plug, metal volume
> knob, or speaker terminal can be **fatal** (and will explode any phone or
> laptop plugged into it)!
>
> When engineers power modern audio amps **"without a heavy transformer"**,
> they ALWAYS use either an **isolated high-frequency `SMPS`** (which shrinks
> the transformer `100×` while keeping `3,000 V` safety isolation!) or
> **low-voltage batteries / USB-C PD**!

### Four Safe Ways to Power a Transistor Amp

| Power Architecture | Heavy `50/60 Hz` Iron? | Output Rails | Filter Caps Needed | Pros & Trade-Offs |
| --- | :---: | :---: | :---: | --- |
| **1. Linear Iron `PT` + Bridge + Caps** | Yes (`2–6 kg`) | Easy **`±V`** (center tap!) | **Huge (`4,700–22,000 µF`)** | Dead-quiet RF noise, huge peak surge current, simple & repairable; heavy & bulky |
| **2. Isolated `SMPS` Brick / USB-C PD** | **No!** (Tiny `100 kHz` ferrite) | Usually single **`+12..48 V`** (or dual `±V` open-frame) | Small (`470–2,200 µF` local decoupling) | **10× lighter & cheaper**, regulated rails, universal `100–240 V` input; pair with **BTL** or **Cap-Coupled**; keep switching noise away from sensitive mic preamps |
| **3. Batteries (`Li-ion`, `12 V` Car/SLA)** | **No!** | Single `3.7 / 12 / 24 V` (or `2×` packs for `±V`) | Local `470–1,000 µF` | **Zero `50/60 Hz` hum**, portable; pair with **`BTL`** (or Class D) to maximize watts per volt |
| **4. Isolated DC-DC Boost / Inverter** | **No!** (`100+ kHz` toroid) | Converts `12 V` → **`±35 V`**! | Medium (`1,000–4,700 µF`) | How car amps get `100–500 W` from a single `12 V` battery! |

### Why Linear Solid-State Amps Need `10,000 µF` Caps (While Tube Amps Use `47 µF`!)

Remember the reservoir-capacitor ripple formula from [Lab 8](tube-power-supply-sag-junior-guide.md):

```text
C_filter  ≈  I_load / (2 · f_mains · V_ripple_pp)
```

Compare a `30 W` tube amp (`360 V @ 0.15 A`) against a `30 W` transistor amp
(`±24 V @ 2.0 A`):

- **Tube amp (`0.15 A`, `120 Hz`):** `47 µF` gives `~26 Vpp` (only `7%` of
  `360 V`, then filtered by RC/choke!).
- **Transistor amp (`2.0 A`, `120 Hz`):** `1,000 µF` would suffer a brutal
  **`~12–16 Vpp` sawtooth ripple** (`50%+` of the `+24 V` rail!) — causing loud
  `120 Hz` buzz and collapsing headroom! Stepping up to **`10,000 µF` per rail**
  cuts ripple to **`~1.5 Vpp`** (`~6%`) so the amp stays punchy and silent!

![Zoomed speaker waveform comparing pure Class B crossover distortion against 2-diode Class AB on the left, and solid-state 120 Hz power-rail ripple across 1000 uF, 4700 uF, 10000 uF, and regulated SMPS on the right.](../figures/transistor-amp-crossover-ripple-plot.svg)

### How `SMPS` Bricks Eliminate Heavy Iron Safely (Faraday's Law Trick!)

In [Lab 19](tube-output-power-transformer-junior-guide.md) we met Faraday's
transformer core equation: **`A_core ∝ V / (f · N · B_max)`**. A wall-powered
linear transformer is stuck at **`f = 50/60 Hz`**, so it needs kilograms of
laminated iron steel.

An **isolated Switch-Mode Power Supply (`SMPS`)** — like a `24 V / 4 A` laptop
brick or `20 V` USB-C PD charger — rectifies mains to DC first, chops it with a
MOSFET at **`f = 100,000 Hz`** (`~1,700×` faster!), and passes it through a
**thumb-sized ferrite safety transformer** with `3 kV` reinforced insulation!
Plug a **`24 V / 3 A` isolated SMPS brick** into a **`BTL` amplifier** and you
get **`~26 W RMS` into `8 Ω`** with:
- **Zero Output Transformer (`OPT`)**,
- **Zero bulky `2,200 µF` output capacitor**, and
- **Zero heavy `50/60 Hz` iron power transformer!**

![Three safe ways to power a transistor amplifier comparing a linear 50/60 Hz iron PT with 10,000 uF caps, an isolated 100 kHz SMPS brick with BTL, and battery power, plus a safety warning against un-isolated mains droppers.](../figures/transistor-amp-power-options-diagram.svg)

### How to Get `±V` Split Rails From a Single Battery or SMPS Brick

1. **Best choice for speakers (`> 2 W`):** **Don't make split rails at all!**
   Use **Bridge-Tied Load (`BTL`)** (`4×` power, no output cap!) or
   **Single-Supply Cap-Coupled** (`C_out`).
2. **Two identical batteries/bricks in series:** Wire two isolated `12 V`
   batteries (or two *fully isolated* floating `12 V` SMPS bricks) in series
   and call their middle junction **`0 V` Ground** → instant rock-solid
   **`±12 V`**!
3. **Buffered Virtual Ground (Headphones & Preamps ONLY — `< 100 mA`):** A
   `10 kΩ / 10 kΩ` resistor divider buffered by an op-amp/rail-splitter IC
   (`TLE2426`) or complementary BJT buffer creates a synthetic `Vcc/2` ground
   for `32–300 Ω` headphones. **Never** use a bare resistor divider as a
   speaker ground — pulling `1 A` of speaker current through `10 kΩ` instantly
   collapses the virtual ground!

### Efficiency & The `40.5%` Worst-Case Heat Surprise

Never size a Class AB heatsink from full-power clipping! Look at the right
panel of the figure above:
- **Idle (`0 W` out):** Both transistors carry only `~35 mA` → cool (`~1.7 W`).
- **Peak Heat (`~40.5%` of max ideal sine power, `V_pk = (2/π) · V_rail`):**
  The transistor is dropping big voltage *while* carrying heavy current! Total
  heat across the pair hits its mathematical maximum:
  ```text
  P_diss_max (both transistors)  =  2 · V_rail² / (π² · R_spk)  ≈  0.405 × P_max_ideal
  ```
  On `±24 V` into `8 Ω`, peak heat is **`~14.6 W` total** (`~7.3 W` per
  transistor) right around **`~14.6 W` output** (`50%` efficiency)!
- **Full clean volume (`~30 W` out):** Efficiency climbs toward **`π/4 = 78.5%`**
  so heat actually *drops* to `~11.8 W`!
- **Heatsink rule:** Keep silicon junction temperature `T_j` safely below
  `120 °C` (absolute max is typically `150 °C`):
  ```text
  T_j  =  T_ambient + P_per_transistor × (R_θJC + R_θCS + R_θSA)
  ```
- **Why Class D runs tiny & cool:** Instead of acting like variable resistors
  (Class AB), **Class D** switches MOSFETs fully ON (`R_ds(on) < 0.05 Ω`) or
  fully OFF at `300–500 kHz` (PWM) and smooths the pulses with a tiny `10–22 µH`
  LC filter — hitting **`88–93%` efficiency** (`< 3.8 W` heat at `30 W` out!)
  so it runs off small `24 V` bricks or battery packs with almost no heatsink!

---

## 5. Guided Exercises in the Interactive Workbench

Open [transistor-amp-speaker-power-lab.html](../interactive/transistor-amp-speaker-power-lab.html)
and click through all five guided stories:

1. **Class B Crossover Notch vs. Class AB (`Story 1`):** Start on `±15 V`
   Direct OTL in **Pure Class B** and watch the ugly flat dead-zone step carve
   every zero crossing (`THD > 6%`). Click **Class AB (2-Diode Bias)** and
   watch the wave snap glass-smooth!
2. **Single-Supply `12 V` Cap-Coupled Bass Limit (`Story 2`):** Switch to
   **Single-Supply (`+12 V`) + `C_out`**. Drag `C_out` from `2,200 µF` down to
   `100 µF` and watch deep `50 Hz` bass vanish as `f_low` climbs to `199 Hz`!
3. **`BTL` Magic — `4×` Power on ONE `24 V` Brick (`Story 3`):** Switch to
   **Bridge-Tied Load (`BTL`)** on `+24 V`. Watch Amp A and Amp B push-pull in
   opposite phase so the speaker gets **`~26 W RMS`** with **`0.00 V DC`** and
   **no output capacitor**!
4. **Why Solid-State Amps Need `10,000 µF` Caps (`Story 4`):** Open Tab 2
   (**Power & Thermal Sizer**) on **Linear Iron `PT`** (`±24 V` at `2 A`). Drop
   `C_filter` from `10,000 µF` to `1,000 µF` and watch brutal `120 Hz` sawtooth
   ripple crush the DC rail!
5. **The `40.5%` Class AB Heat Trap vs. `SMPS` + Class D (`Story 5`):** Sweep
   output loudness across `0–30 W` on `±24 V` Class AB — watch junction
   temperature peak at **halfway volume (`~14.6 W` out)**, then switch to
   **Isolated `SMPS` + Class D** and watch heat plummet `4×`!

---

## 6. Run All Four Circuits in SPICE & C#

Every netlist below uses **pure standard SPICE** (core `SpiceSharp-Parser`, no
extra packages needed) and is automatically verified in the repository test
suite.

### A. Pure Class B vs. 2-Diode Class AB Direct-Coupled OTL (`±15 V` into `8 Ω`, No OPT, No Cap!)

Compares two side-by-side complementary emitter followers driving `8 Ω`
speakers directly on `±15 V` rails: `out_b` ties both bases together (pure
Class B crossover notch), while `out_ab` adds two bias diodes (`D1`, `D2`) and
emitter ballast resistors (`0.33 Ω`):

```spice
Class B vs Class AB Complementary OTL Speaker Stage (+/-15 V, 8 Ohm)
* Symmetric split power rails (+15 V and -15 V -> 0 V midpoint, no OPT, no Cout!)
VP vcc 0 15
VN 0 vee 15
VIN in 0 SIN(0 6 1k)

* --- Stage 1: Pure Class B (bases tied together -> +/-0.65 V dead-zone notch!) ---
QNB vcc in eb_n QN_PWR
QPB vee in eb_p QP_PWR
REB1 eb_n out_b 0.33
REB2 eb_p out_b 0.33
RSPK_B out_b 0 8

* --- Stage 2: Diode-Biased Class AB (2 silicon diodes + 0.33 Ohm ballast) ---
RBIAS1 vcc b_top 330
D1 b_top in DBIAS
D2 in b_bot DBIAS
RBIAS2 b_bot vee 330
QNA vcc b_top ea_n QN_PWR
QPA vee b_bot ea_p QP_PWR
REA1 ea_n out_ab 0.33
REA2 ea_p out_ab 0.33
RSPK_AB out_ab 0 8

.MODEL QN_PWR NPN(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05 CJE=80p CJC=40p TF=10n)
.MODEL QP_PWR PNP(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05 CJE=80p CJC=40p TF=10n)
.MODEL DBIAS  D(IS=1e-12 N=1.0 RS=0.5)

.TRAN 10u 5m 0 10u
.FOUR 1k V(out_b) V(out_ab)
.MEAS TRAN vrms_b  RMS V(out_b)  FROM=2m TO=5m
.MEAS TRAN vrms_ab RMS V(out_ab) FROM=2m TO=5m
.MEAS TRAN dc_ab   AVG V(out_ab) FROM=2m TO=5m
.END
```

Expect `dc_ab ≈ 0.00 V` (zero DC across the speaker with no capacitor or
transformer!), `vrms_ab ≈ 3.99 Vrms` (`~2.0 W` into `8 Ω`), and look at `.FOUR`:
pure Class B produces **`~6.46%` THD** (sharp odd crossover harmonics), while
adding just two cheap diodes slashes Class AB distortion down to **`~0.03%`
THD** — more than a **`200×` reduction**!

### B. Single-Supply (`+12 V`) Cap-Coupled OTL — Sweeping `C_out` Bass Cutoff (`.STEP` + `.AC`)

Biases a complementary Class AB emitter follower at `+6.0 V` (`Vcc / 2`) on a
single `+12 V` rail, then sweeps `C_out` through `100 µF`, `470 µF`, and
`2,200 µF` into an `8 Ω` speaker:

```spice
Single-Supply (+12 V) Cap-Coupled OTL Bass Cutoff Sweep
.PARAM cout=470u
VCC vcc 0 12
VIN in 0 DC 0 AC 1

* Symmetric bias network sets idle midpoint at exactly +6.0 V (Vcc / 2)
RBIAS1 vcc b_top 470
D1 b_top mid_b DBIAS
D2 mid_b b_bot DBIAS
RBIAS2 b_bot 0 470
CIN in mid_b 100u

* Complementary emitter-follower buffer
Q1 vcc b_top e1 QN_PWR
Q2 0   b_bot e2 QP_PWR
RE1 e1 amp_out 0.33
RE2 e2 amp_out 0.33

* Output coupling capacitor blocks +6.0 V DC while passing audio to 8 Ohm speaker
COUT amp_out spk {cout}
RSPK spk 0 8

.MODEL QN_PWR NPN(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05)
.MODEL QP_PWR PNP(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05)
.MODEL DBIAS  D(IS=1e-12 N=1.0 RS=0.5)

.STEP PARAM cout LIST 100u 470u 2200u
.AC DEC 25 5 20k
.MEAS AC spk_1k   FIND VM(spk) AT=1k
.MEAS AC spk_40hz FIND VM(spk) AT=40
.END
```

Compare `spk_40hz` against the `1 kHz` midband gain (`~0.86 V/V`) across the
three `.STEP` runs: with `100 µF` (`f_low ≈ 199 Hz`), `40 Hz` bass is crushed
down to **`~0.19 V/V` (`−13 dB`!)**; with `470 µF` (`f_low ≈ 42 Hz`) it sits
right near the **`−3 dB` corner (`~0.61 V/V`)**; and with `2,200 µF`
(`f_low ≈ 9 Hz`), `40 Hz` stays full-strength at **`~0.82 V/V` (`−0.4 dB`)**!

### C. Single-Supply `+12 V` Cap-Coupled vs. Bridge-Tied Load (`BTL` — `4×` Power, Zero Cap!)

Compares two outputs powered from the **exact same single `+12 V` battery** at
`3.5 Vpk` drive: a single-ended cap-coupled `8 Ω` speaker (`spk_se`) vs. a
`BTL` `8 Ω` speaker wired directly between opposing outputs `btl_a` and `btl_b`:

```spice
Single-Supply (+12 V) Cap-Coupled vs Bridge-Tied Load (BTL, 4x Power!)
VCC vcc 0 12

* Opposite-phase audio drives centered at +6.0 V (Vcc / 2)
VDRIVE_P in_p 0 SIN(6 3.5 1k)
VDRIVE_N in_n 0 SIN(6 -3.5 1k)

* --- Single-Ended Cap-Coupled Stage (needs 2200 uF Cout!) ---
RS1 vcc bs_t 150
DS1 bs_t in_p DBIAS
DS2 in_p bs_b DBIAS
RS2 bs_b 0 150
QS1 vcc bs_t es1 QN_PWR
QS2 0   bs_b es2 QP_PWR
RES1 es1 se_out 0.33
RES2 es2 se_out 0.33
COUT se_out spk_se 2200u IC=6
RSPK_SE spk_se 0 8

* --- Bridge-Tied Load (BTL) Half A (+drive) & Half B (-drive), NO Cout! ---
RA1 vcc ba_t 150
DA1 ba_t in_p DBIAS
DA2 in_p ba_b DBIAS
RA2 ba_b 0 150
QA1 vcc ba_t ea1 QN_PWR
QA2 0   ba_b ea2 QP_PWR
REA1 ea1 btl_a 0.33
REA2 ea2 btl_a 0.33

RB1 vcc bb_t 150
DB1 bb_t in_n DBIAS
DB2 in_n bb_b DBIAS
RB2 bb_b 0 150
QB1 vcc bb_t eb1 QN_PWR
QB2 0   bb_b eb2 QP_PWR
REB1 eb1 btl_b 0.33
REB2 eb2 btl_b 0.33

* Speaker floats directly between btl_a and btl_b (0 V DC, zero output cap!)
RSPK_BTL btl_a btl_b 8

.MODEL QN_PWR NPN(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05)
.MODEL QP_PWR PNP(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05)
.MODEL DBIAS  D(IS=1e-12 N=1.0 RS=0.5)

.TRAN 10u 5m 0 10u UIC
.MEAS TRAN se_vrms  RMS V(spk_se)        FROM=2m TO=5m
.MEAS TRAN btl_vrms RMS V(btl_a, btl_b)  FROM=2m TO=5m
.MEAS TRAN btl_dc   AVG V(btl_a, btl_b)  FROM=2m TO=5m
.END
```

Check the numbers: `btl_dc ≈ 0.00 V` (zero DC across the bridged speaker with
no output cap!), `se_vrms ≈ 2.30 Vrms` (`~0.66 W`), and `btl_vrms ≈ 4.36 Vrms`
(`~2.37 W`) — delivering **`~3.6×` the output power** (`4×` ideal minus the
extra drop across each half's `0.33 Ω` emitter ballast under `2×` current!)
from the exact same `+12 V` rail!

### D. Linear Split-Rail Power Supply Ripple (`18–0–18 Vrms` → `±24 V` at `2 A` Load, `.STEP` `C_filter`)

Simulates a classic center-tapped `18–0–18 Vrms` (`60 Hz`) bridge rectifier
powering a `±24 V` transistor amplifier drawing `~2 A` per rail (`12 Ω` load
each) and sweeps the filter capacitors across `1,000 µF`, `4,700 µF`, and
`10,000 µF`:

```spice
Split-Rail Transistor Amp PSU (+/-24 V @ 2 A): Why You Need 10,000 uF Filter Caps!
.PARAM cfilt=4700u
* 18-0-18 Vrms (25.46 Vpk per half) center-tapped transformer secondary + 0.25 Ohm copper DCR
VSEC1 ac_a 0 SIN(0 25.46 60)
VSEC2 0 ac_b SIN(0 25.46 60)
RSEC1 ac_a br_a 0.25
RSEC2 ac_b br_b 0.25

* Full-wave bridge produces simultaneous +V (vp) and -V (vn) rails around center-tap 0 V!
D1 br_a vp DRECT
D2 br_b vp DRECT
D3 vn br_a DRECT
D4 vn br_b DRECT

* Reservoir filter capacitors + ~2 A steady load on each rail
CP vp 0 {cfilt} IC=22
CN 0 vn {cfilt} IC=22
RLP vp 0 12
RLN vn 0 12

.MODEL DRECT D(IS=1e-8 RS=0.05 N=1.5)
.STEP PARAM cfilt LIST 1000u 4700u 10000u
.TRAN 0.2m 100m 50m 0.2m UIC
.MEAS TRAN vp_avg    AVG V(vp)    FROM=50m TO=100m
.MEAS TRAN vn_avg    AVG V(vn)    FROM=50m TO=100m
.MEAS TRAN vp_ripple PP  V(vp)    FROM=50m TO=100m
.MEAS TRAN sec_peak  MAX I(RSEC1) FROM=50m TO=100m
.END
```

Watch `vp_ripple` collapse as you add capacitance: at `1,000 µF`, the `~2 A`
load carves a huge **`~8.6 Vpp` sawtooth ripple** (`120 Hz` buzz!); at
`4,700 µF` it drops to **`~2.25 Vpp`**; and at **`10,000 µF`** it settles down
to a tight **`~1.07 Vpp`** while `vp_avg ≈ +21.9 V` and `vn_avg ≈ −21.9 V`!

### C# Quickstart: Verify Class B vs. Class AB Crossover THD in 20 Lines

```csharp
using System;
using System.Linq;
using SpiceSharpParser;

const string netlist = """
    Class B vs Class AB Crossover Check
    VP vcc 0 15
    VN 0 vee 15
    VIN in 0 SIN(0 6 1k)
    QNB vcc in eb_n QN_PWR
    QPB vee in eb_p QP_PWR
    REB1 eb_n out_b 0.33
    REB2 eb_p out_b 0.33
    RSPK_B out_b 0 8
    RBIAS1 vcc b_top 330
    D1 b_top in DBIAS
    D2 in b_bot DBIAS
    RBIAS2 b_bot vee 330
    QNA vcc b_top ea_n QN_PWR
    QPA vee b_bot ea_p QP_PWR
    REA1 ea_n out_ab 0.33
    REA2 ea_p out_ab 0.33
    RSPK_AB out_ab 0 8
    .MODEL QN_PWR NPN(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05)
    .MODEL QP_PWR PNP(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05)
    .MODEL DBIAS  D(IS=1e-12 N=1.0 RS=0.5)
    .TRAN 10u 5m 0 10u
    .FOUR 1k V(out_b) V(out_ab)
    .END
    """;

var result = SpiceCompiler.CompileText(netlist);
foreach (var sim in result.Model.Simulations)
    sim.Execute(result.Model.Circuit);

foreach (var report in result.Model.FourierAnalyses)
    Console.WriteLine($"{report.SignalName}: THD = {report.TotalHarmonicDistortionPercent:F2}%");
```

---

## 7. Quick Junior FAQ

- **Why does plugging a `4 Ω` speaker into an `8 Ω`-only transistor amp overheat or shut it down?**
  With no output transformer to re-gear impedance, halving `R_spk` from `8 Ω`
  to `4 Ω` **doubles peak output current (`I = V / R`)** and **doubles power
  supply draw and transistor heat (`P_diss_max ∝ 1 / R_spk`)**! Tube amps
  mostly just mismatch gently on a `4 Ω` tap, whereas transistor amps act like
  stiff voltage sources and will happily push `2×` the current until thermal
  shutdown, blown fuses, or shorted output transistors intervene.
- **Can I power a transistor speaker amp from a `19 V` laptop charger or `20 V` USB-C PD bank?**
  **Yes — it's one of the best beginner setups!** Both are **safety-isolated
  `SMPS` bricks** with zero heavy `50/60 Hz` iron. Pair a `19–24 V / 3–4 A`
  laptop brick with a **`BTL`** Class AB or Class D amp (`TPA3116`, `TDA7297`,
  or discrete BJT bridge) and you get **`15–25 W` clean into `8 Ω`** with zero
  output transformer and zero output coupling cap! Just add `470–1,000 µF` of
  local low-ESR decoupling capacitance right at the amplifier's power pins.
- **Can I create `±12 V` from a single `24 V` brick using two `1 kΩ` resistors as a virtual ground?**
  **No — not for a speaker amp!** A `1 kΩ` voltage divider has a `500 Ω`
  Thévenin impedance. The instant your `8 Ω` speaker asks for `1 A` of bass
  current, the "virtual ground" swings wildly right along with the rail and
  crushes the output! Resistor-divider virtual grounds only work when buffered
  for tiny milliamps (preamps / `32–300 Ω` headphones). For speakers on a
  single `+24 V` brick, use **Cap-Coupled** (`C_out`) or **`BTL`** instead.
- **Why does a single-supply cap-coupled amp make a loud "THUMP!" when switched on?**
  At `t = 0`, the big `2,200 µF` output capacitor `C_out` is empty (`0 V`),
  while the amplifier midpoint jumps immediately to `+Vcc / 2` (`+6 V` or
  `+12 V`). All the charging current (`C · dV/dt`) rushes straight through the
  speaker cone for a fraction of a second! Real amps cure this with a
  **soft-start bias ramp** or a **2-second speaker-connect delay relay**.
- **Why do solid-state transistor amps sound harsher when clipped than vacuum-tube amps?**
  High-gain transistor amps wrap **huge global negative feedback** (`30–60 dB`)
  around the output stage, keeping distortion near `0.01%` right up to `99%` of
  the supply rail — and then slamming **brick-wall flat** into the `±V` rail
  with sharp corners full of high-order odd harmonics (`H5`, `H7`, `H9`, `H11`)!
  Guitarists who want warm transistor overdrive intentionally add **soft diode
  clippers** or **JFET/MOSFET stages** ahead of the clean power amp rather than
  clipping the final `NPN/PNP` power rails.
