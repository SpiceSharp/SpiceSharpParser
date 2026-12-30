# Junior Guide & Lab: Power Tubes — Triodes, Pentodes & Output Transformers (Start Here!)

[Vacuum tubes](README.md) · [Open the Interactive Power-Tube Workbench](../../interactive/power-tubes-junior-lab.html) · [Heat, Heatsinks & Red-Plating Guide](../audio/audio-thermal-heat-management-junior-guide.md) · [How Triodes Work](triode-junior-guide.md) · [How Pentodes Work](pentode-junior-guide.md) · [Compare: Transistor vs. Tube Audio](../audio/transistor-vs-tube-audio-junior-guide.md) · [All 19 Tube Circuit Labs](tube-circuits-junior-labs.md) · [Output & Power Transformer Lab](tube-output-power-transformer-junior-guide.md)

**If the other tube guides still feel like static, read this one first.** We will
build the whole subject one sentence at a time, with no skipped steps:

> **The whole guide in one sentence:** A vacuum tube is a **voltage-controlled
> valve for electrons**; a **triode** has one control grid; a **power triode**
> is a big triode built to deliver watts; a **pentode** adds two helper grids so
> it can deliver more power efficiently; and the **output transformer (OPT)** is
> a gearbox that matches the tube's high voltage / small current to the
> speaker's low voltage / large current.

> **Safety first:** Real tube amplifiers use **300–500 V DC** and store deadly
> charge in their capacitors even after being unplugged. Everything in this
> lab is simulated in SpiceSharpParser. Do not poke around inside a live tube
> amp unless you are trained and supervised.

---

## The 60-Second Map (Read This If You Are Short on Time)

1. **A tube does not create energy.** It uses a small voltage on a wire mesh
   (the **grid**) to control a much larger current pulled from the **B+** power
   supply by the **plate**.
2. **Triode = 3 parts** (`P`, `G1`, `K`). **Pentode = 5 parts**
   (`P`, `G2`, `G1`, `K`, `G3`), but only 4 external pins because `G3` is wired
   to the cathode inside the glass.
3. **Power tube = big valve.** A small `ECC83` preamp triode handles `~1–2 mA`
   and makes **voltage gain**. A power triode like the `300B` handles `~60 mA`,
   survives `~18–40 W` of heat, has **low voltage gain** (`μ ≈ 4`) and **very low
   internal resistance** (`rp ≈ 709 Ω`) so it can push real current.
4. **The OPT gearbox trades volts for amps.** Its turns ratio is
   `N = √(Zp / Zs)`, and impedance scales by `N²`. A `3.5 kΩ : 8 Ω` transformer
   has `N = √(3500 / 8) ≈ 20.9 : 1`.
5. **Triode vs pentode vs push-pull in one line:** a single-ended triode (SET)
   is simple and H2-warm but low power; a pentode adds a steady screen grid for
   much more efficient power; ultra-linear is the 43% tap compromise; push-pull
   uses two opposite tubes to cancel even harmonics and roughly double power.

![Three side-by-side tube cards comparing an ECC83 small-signal triode, a 300B power triode, and an EL34 power pentode, followed by the signal chain from guitar pickup through an output transformer to an 8-ohm speaker.](../../figures/power-tubes-story-diagram.svg)

---

## If You're Still Confused, Start With These Six Sentences

1. **A power tube is a valve built to deliver watts, not just voltage gain.**
   It uses a high-voltage, low-current supply (`300–450 V`, tens to hundreds of
   milliamps) and a large plate structure that can handle heat.
2. **A triode has three electrodes (`P, G, K`) and a simple, warm curve.** A
   pentode adds a screen grid (`G2`) and suppressor grid (`G3`) so the plate can
   swing near the knee without the cathode losing its pull, giving more power
   and flatter curves.
3. **The output transformer is the gearbox between tube and speaker.** The tube
   sees a high reflected impedance (`Z_primary = N² × Z_speaker`), while the
   speaker gets low voltage and high current; the transformer matches the two.
4. **Bias sets the quiescent current and the class of operation.** Self-bias
   uses a cathode resistor; fixed bias uses a negative grid supply. `Class A`
   conducts all the time, `Class AB` conducts partly, and too cold a bias can
   notch; too hot can red-plate.
5. **A load line turns tube curves into a power design.** Its slope is set by
   the reflected speaker load; where it crosses your grid-voltage curve is the
   operating point. The available swing before cutoff or the knee sets clean
   output power.
6. **A real power amp is a system:** power transformer and rectifier, output
   transformer, bias network, coupling caps, negative feedback, and speaker
   impedance all interact. Changing one part changes power, heat, tone, and
   safety.

### What This Guide Is NOT

- **Not "tube watts are louder than transistor watts."** A clean watt is always
  `1 V × 1 A`; the perceived loudness difference usually comes from usable
  clipping headroom and speaker interaction, not a magical watt.
- **Not "you can skip the output transformer."** A normal high-`rp` power tube
  cannot drive an `8 Ω` speaker directly; the `OPT` is essential for useful
  power and safe plate loading.
- **Not "bigger tube = always better."** Power tubes differ in gain, current,
  heater power, socket type, and optimal load; the whole amp must be designed
  around the tube.
- **Not "Class A is always best."** Class A is simple and linear but inefficient
  and hot; push-pull Class AB delivers much more power per tube.
- **Not "unplugging the speaker is harmless."** An open speaker load on a tube
  amp can create dangerous flyback voltage across the `OPT`; always keep the
  correct load connected.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Ignore schematics for two minutes. Picture a **sealed glass bottle with all the
air pumped out**.

### 1. The electron fountain

At the bottom of the bottle is a small metal strip called the **cathode (`K`)**.
A heater makes it glowing orange. Hot metal boils off tiny negatively charged
particles called **electrons**.

At the top of the bottle is a metal ceiling called the **plate (`P`, or anode)**.
We connect it to a strong positive voltage (`+250 V` or `+300 V`, called **B+**).
Opposite charges attract, so the positive plate acts like a powerful vacuum
cleaner pulling electrons upward.

If that were the whole tube, it would just be a diode: always conducting
whenever the plate is positive. We need a **handle** to control the flow.

### 2. The bouncer at the door: control grid `G1`

Right above the cathode we place a very fine wire mesh: the **control grid
(`G1`)**. It sits extremely close to the hot cathode, so even a tiny voltage
change on that mesh has huge leverage over the electron stream:

- Make `G1` **strongly negative** → it pushes electrons back down. The valve is
  **OFF** (**cutoff**).
- Make `G1` **gently negative** → a smooth, steady stream passes through the
  gaps and reaches the plate. The valve is in its **Class A** sweet spot. Almost
  no electrons touch `G1`, so the grid draws essentially zero current
  (`Ig = 0`).
- Make `G1` **positive** → the valve floods open, and the grid itself starts
  catching electrons like a small diode. That is **grid-current clipping**.

That is a **triode**: *tri* = three electrodes → **Plate, Grid, Cathode**
(`P, G, K`).

### 3. Why a "power triode" is different from a preamp triode

A tiny `ECC83` (`12AX7`) triode is like a **fine perfume mister**: it can shape
a delicate `50 mV` guitar signal into several volts, but it only pushes a
trickle of current (`~1 mA`).

A **power triode** such as the `300B` is a **fire-hose valve**. It is built
with a much bigger hot cathode and a bigger plate that can soak up heat. It
happily passes `60 mA` or more, but it has **much lower voltage gain** and wants
a huge `±60 V` grid swing.

Think of it as a **sprinter** (ECC83: fast, high voltage leverage, tiny current)
versus a **tow truck** (300B: low speed, enormous pulling force). You use the
sprinter to build voltage, and the tow truck to drive the speaker.

### 4. Why power pentodes add two more wire meshes

A power triode has two headaches:

1. **It fights itself.** The plate both pulls electrons and swings up and down
   with the music. When plate voltage drops, its pulling power fades and the
   current sags early.
2. **It has low efficiency and high input capacitance.** There is a tiny
   capacitor between grid and plate (Miller effect), and the plate can only
   swing so far before current runs out.

Engineers fixed this by adding two more grids inside the same glass bottle:

- **Screen grid `G2`** sits between `G1` and `P`, connected to a steady
  `+250 V`. It acts like a **motorized conveyor belt**: it keeps pulling
  electrons steadily even when the plate dips down to `+60 V`. It also acts as
  a privacy shield between plate and control grid, cutting Miller capacitance.
  A small share of electrons hits `G2` (~2–13%), which is why screen current
  and screen power ratings exist.
- **Suppressor grid `G3`** sits right in front of the plate and is wired to the
  cathode (`0 V`) inside the tube. Fast electrons zoom past it into the plate;
  slow **splash-back** electrons knocked off the plate are pushed right back
  into the plate. Without `G3`, that splash-back creates the ugly **tetrode
  kink** whenever the plate drops below the screen voltage.

Many famous power tubes (`EL34`, `EL84`) are true **pentodes** (5 electrodes).
Others (`6V6GT`, `6L6GC`, `KT88`) are **beam power tetrodes**: instead of a
wire `G3`, they use solid beam-forming plates and carefully aligned grids to
focus electrons into beams that miss the screen wires. In SpiceSharpParser,
both families use the same 4-pin subcircuit pin order: `P, G2, G1, K`.

### 5. The missing piece: why the speaker needs a gearbox

Your tube is a **high-voltage, low-current** device: it likes `300 V` and
`60 mA`. Your loudspeaker is a **low-voltage, high-current** device: to make
`3 W` in `8 Ω`, it needs about `4.9 V RMS` and `0.61 A RMS` (with peaks well
above `1 A`).

If you hook an `8 Ω` speaker straight to the plate:

- the tube's own internal resistance (`~700 Ω` to several `kΩ`) eats almost all
  the voltage, so the speaker gets almost no power;
- the plate sits at hundreds of DC volts, which would burn the speaker voice
  coil and bias the magnet;
- the tube's current limit is wasted on a near-short-circuit.

The **Output Transformer (`OPT`)** solves all three jobs at once. It is a
**bicycle gearbox** made of iron and copper:

- It blocks DC from reaching the speaker (in a single-ended transformer, the
  primary carries DC, so the iron core uses a small air gap to avoid saturating).
- It trades **voltage down** by the turns ratio `N` and **current up** by the
  same ratio `N`.
- It multiplies impedance by `N²`, making the `8 Ω` speaker look like `3.5 kΩ`
  to the `300B` plate.

So the full chain is:

```text
[ Pickup: 50 mV ] → [ Preamp + Driver: ±60 V swing ] → [ Power tube: large current swing ]
                                                              │
                                                              ▼
[ 8 Ω speaker: cone moves! ] ← [ OPT: N : 1 gearbox, impedance × N² ] ←
```

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Keep this table beside you; every symbol in the rest of the guide is here:

| Term / Symbol | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **`P`**, **`Vp`**, **`Va`** | **Plate / anode**: positive metal electrode at the top that collects electrons. `Vp` is plate-to-cathode voltage. | The suction ceiling / delivery truck. |
| **`K`**, **`Vk`** | **Cathode**: heated electrode that boils off electrons. | The glowing campfire at the bottom. |
| **`G1`**, **`Vg1`**, **`Vgk`** | **Control grid**: wire mesh right above `K` that controls current. `Vgk = Vg1 − Vk`. | The faucet handle / bouncer. |
| **`G2`**, **`Vg2`** | **Screen grid**: steady `+` mesh between `G1` and `P` that accelerates electrons and shields `G1` from `P`. | Motorized conveyor belt + privacy wall. |
| **`G3`** | **Suppressor grid**: `0 V` mesh near `P`, tied to `K`, that repels slow secondary splash-back electrons. Hidden in the 4-pin pentode symbol. | Tennis backboard net in front of the plate. |
| **Beam plates** | Solid side plates tied to `K` in a beam tetrode (`6L6GC`, `6V6GT`, `KT88`), doing `G3`'s job with focused electron beams. | Focused water-jet side walls. |
| **`B+`** | High-voltage DC supply rail (`+250 V` to `+400 V`) that gives the tube its energy. | The water tower at the top of the hill. |
| **`Ip`**, **`Ig2`** | **Plate current** (useful electron stream) and **screen current** (electrons caught by `G2`). | Packages reaching the truck vs. snagged on the conveyor belt. |
| **`μ`** (`mu`) | **Amplification factor**: how many volts of plate swing one volt of grid swing can offset. A property of the tube, roughly constant. | Lever ratio / voltage leverage. |
| **`gm`** | **Transconductance**: how many milliamps of plate current change per volt of grid change (`mS = mA/V`). | Sensitivity of the gas pedal. |
| **`rp`** | **Plate resistance**: the tube's own internal resistance to plate-voltage changes (`Ω` or `kΩ`). Low `rp` = stiff, better at driving heavy loads. | Width of the tube's internal pipe. |
| **`μ = gm × rp`** | The **Golden Triangle** linking all three small-signal numbers. | Leverage = sensitivity × stiffness. |
| **`RK`**, **`CK`** | **Cathode resistor** and **bypass capacitor**: create self-bias by lifting `K` above ground; `CK` gives AC music a shortcut around `RK`. | A step-stool that sets the negative grid bias, plus an express elevator for AC. |
| **`OPT`** | **Output transformer**: iron gearbox matching plate impedance (`kΩ`) to speaker impedance (`Ω`). | Bicycle gearbox. |
| **`N`**, **`Zp`**, **`Zs`**, **`Zpp`** | Turns ratio `N = Npri / Nsec`, reflected primary load `Zp`, speaker load `Zs`, and push-pull plate-to-plate load `Zpp`. | Gear ratio and the load seen through it. |
| **`Class A` / `AB` / `B`** | How much of the wave a tube conducts: `A` = 100% (always on), `AB` = 50–100%, `B` = 50% (each half handled by a separate tube). | One person doing the whole job (`A`) vs. two people handing off (`AB`/`B`). |
| **`SET`** | **Single-Ended Triode**: one power triode amplifies the whole wave, biased Class A, through an air-gapped OPT. | One strong solo singer. |
| **`PP`** | **Push-Pull**: two tubes driven in opposite phase; their outputs combine in a center-tapped OPT. | Two people on a seesaw; one pushes while the other pulls. |
| **`UL`** | **Ultra-Linear**: connect `G2` to a `~43%` tap on the OPT primary, blending pentode power with triode damping. | Suspension set halfway between Sport and Comfort. |
| **Triode-strapped** | Wiring a pentode's `G2` directly to its plate (`X1 p p g 0 EL34`) so it behaves like a triode. | Locking the conveyor belt to the truck so they move together. |
| **`H2`, `H3`, `THD`** | 2nd harmonic (one octave up, warm), 3rd harmonic (harsher odd overtone), and Total Harmonic Distortion. | Warm octave shimmer vs. gritty distortion. |
| **`Pmax`, SOA** | Maximum safe **plate dissipation** in watts and the **Safe Operating Area** (`Vp × Ip` below the limit). | Engine redline / smoke detector. |
| **Directly vs. indirectly heated** | In a **directly heated** power triode (`300B`), the filament itself is the cathode. In an **indirectly heated** tube (`ECC83`, `EL34`), a separate heater warms a cathode sleeve. | Cooking directly on the fire vs. in a pot. |

</details>

---

## Visual Summary: How to Read the Power-Tube Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Power-tube story diagram](../../figures/power-tubes-story-diagram.svg) | Three tube cards (`ECC83`, `300B`, `EL34`) and the signal chain from guitar through OPT to `8 Ω` speaker | Compare the electrode structures and currents: small preamp triode vs. power triode vs. pentode. Then follow the signal path through the output transformer, which is the gearbox to the speaker. |
| [Load-line comparison plot](../../figures/power-tubes-loadline-plot.svg) | Power-stage plate curves and reflected-transformer load lines for `300B` triode and `EL34` pentode | Read plate voltage `Vp` horizontally and plate current `Ip` vertically. The straight load line's slope is `−1 / R_load`; where it crosses the chosen grid curve is the Q-point. Compare how the triode's sloping curves and pentode's flat plateau allow different voltage/current swings. |

**How to read any power-stage load line:** start from `(B+, 0)` on the
horizontal axis and draw a line with slope set by the reflected load
`Z_primary = N² × Z_speaker`. The intersection with the selected grid-voltage
curve is idle bias. Signal swings move up and down that line: downward toward
the knee/cutoff limits, upward toward the `B+`/dissipation limits. The largest
clean symmetric swing around the Q-point gives the most clean power before
clipping.

---

## 1. What Is a Triode? (The 3-Part Electron Faucet)

A triode has just three electrodes: **plate `P`**, **control grid `G1`**, and
**cathode `K`**. Its plate current is controlled by two voltages measured
relative to its own cathode:

- `Vpk = Vp − Vk`: how hard the plate pulls electrons upward.
- `Vgk = Vg1 − Vk`: how tightly the grid closes the faucet.

At the normal negative-grid operating point, `Vgk` is negative, `Ig = 0`, and
the tube behaves like a **voltage-controlled current source**: small changes in
`Vgk` make big changes in `Ip`. That is the whole secret of amplification.

![Power-stage plate curves and load lines comparing a 300B triode and an EL34 pentode with reflected transformer load lines.](../../figures/power-tubes-loadline-plot.svg)

Look at the left half of the figure: each curve is one fixed grid voltage. When
you wiggle the grid between two curves, the operating point moves up and down
and the plate voltage swings through the load line. The tube never creates that
swing; it **steers current from B+** through the reflected speaker load.

### The Golden Triangle: `μ = gm × rp`

Every triode datasheet lists `μ`, `gm`, and `rp`. They are not independent:

```text
μ  =  gm × rp
```

- `gm` tells you how touchy the grid is (`mA` of plate current per volt of grid
  change).
- `rp` tells you how much the tube resists changes in plate voltage (`Ω`).
- `μ` tells you the maximum voltage leverage (`V` of plate swing per volt of
  grid swing).

A high-`μ` small-signal triode can boost voltage enormously. A low-`rp` power
triode can push current stubbornly. You generally cannot have both maxima in
one tube, because the geometry that makes a grid sensitive (`gm`) and a plate
stiff (`low rp`) pulls in different directions.

---

## 2. What Makes a Triode a POWER Triode?

Nothing magical — a power triode is still a triode (`P, G, K`). It is simply
**scaled and ruggedized** to pass large current and survive watts of heat. Here
is the built-in `SpiceSharpParser` comparison:

| Property | `ECC83` / `12AX7` small-signal triode | `300B` power triode | Why the difference matters |
| --- | ---: | ---: | --- |
| Electrodes | `P, G1, K` | `P, G1, K` | Same physics; very different size |
| Amplification factor `μ` | `≈ 100` | `≈ 3.9` | Power triode trades voltage gain for current |
| Transconductance `gm` | `≈ 1.6 mS` | `≈ 5.46 mS` | Bigger cathode and plate can move more current |
| Plate resistance `rp` | `≈ 61 kΩ` | `≈ 709 Ω` | Power triode is ~86× stiffer |
| Typical idle current | `~1–2 mA` | `~59 mA` | ~30–60× more current |
| Typical grid bias `Vgk` | `−1.5 V` | `−61 V` | Low `μ` means it needs a big grid voltage to steer |
| Typical plate heat | `< 1 W` | `~18 W` (`40 W` max) | Bigger plate built to radiate heat |
| Heating | Indirectly heated (separate heater + cathode) | Directly heated (`300B` filament is the cathode) | Power triodes need special hum balance |
| Best job | Voltage gain in a preamp | Driving a speaker through an OPT | Sprinter vs. tow truck |

> **Worked Example 1 — Why can't an `ECC83` drive an `8 Ω` speaker?**
> Even if an `ECC83` could swing `100 V` (it cannot comfortably do that into a
> speaker), its `~60 kΩ` plate resistance limits it to `~1 mA`. Into `8 Ω`,
> `P = I²R` for `1 mA` is only `0.000008 W` — inaudible! The `300B` passes
> `60 mA` and has `rp ≈ 709 Ω`; through a `3.5 kΩ : 8 Ω` transformer it can
> deliver several watts. The `ECC83` is a **voltage** amplifier; the `300B` is
> a **power** amplifier.

> **Worked Example 2 — The `300B` idle heat check:**
> With `300 V` across the tube and `59.3 mA` of idle current:
> `P = V × I = 300 V × 0.0593 A = 17.8 W`.
> That is `44%` of the `300B`'s `40 W` maximum plate dissipation — a safe,
> classic operating point. Raise plate voltage to `350 V` **without changing
> the `−61 V` bias** and the same model draws `145 mA` → `50.8 W`! That is
> above the `40 W` limit and would glow the plate red in real life. **Power
> tubes are not self-protecting; bias is everything.**

> **Why does a `300B` need `−61 V` bias when an `ECC83` only needs `−1.5 V`?**
> Roughly, the plate voltage divided by `μ` sets the grid voltage needed to
> cancel the plate's pull: `Vg ≈ −Vp / μ`. For the `ECC83`, `250 / 100 = 2.5 V`;
> for the `300B`, `300 / 4 ≈ 75 V` (the `−61 V` point sits comfortably inside
> that). A power triode therefore needs a **driver stage** that can swing tens
> of volts cleanly — a preamp triode or a beefy `6SN7GT`/`ECC82` driver.

---

## 3. Why Power Tubes Need an Output Transformer (The Bicycle Gearbox)

Let's make the gearbox concrete. A transformer has `Npri` primary turns and
`Nsec` secondary turns. Define the turns ratio `N = Npri / Nsec`. For an
ideal transformer:

- **Voltage** scales by `N`: `Vpri = N × Vsec`.
- **Current** scales by `1/N`: `Isec = N × Ipri`.
- **Impedance** scales by `N²`: `Zp = N² × Zs`.

So to make an `8 Ω` speaker look like `Zp = 3500 Ω` to a `300B`:

```text
N = √(Zp / Zs) = √(3500 / 8) = √437.5 ≈ 20.9 : 1
```

That is the **20.9 : 1** number all over 300B datasheets and schematics. If
the plate swings `210 V peak`, the speaker sees `210 / 20.9 ≈ 10 V peak`; if
the plate current swings `60 mA peak`, the speaker sees `60 mA × 20.9 ≈ 1.25 A
peak`. The power is roughly the same on both sides (minus `5–15%` iron and
copper loss).

| Amplifier | Reflected primary load | Speaker | Turns ratio `N` | What it means |
| --- | ---: | ---: | ---: | --- |
| `300B` SET | `3.5 kΩ` (single-ended) | `8 Ω` | `20.9 : 1` | Classic `300B` HiFi gearbox |
| `EL34` single-ended | `2.5 kΩ` (single-ended) | `8 Ω` | `17.7 : 1` | Classic British rock/HiFi value |
| `EL34` push-pull | `4.0 kΩ` plate-to-plate | `8 Ω` | `22.4 : 1` | Each half of primary sees `1.0 kΩ` |
| `EL84` / `6BQ5` | `5.2 kΩ` (single-ended) | `8 Ω` | `25.5 : 1` | See [Output Transformer Lab](tube-output-power-transformer-junior-guide.md) |

### What happens if you plug a `4 Ω` speaker into the `8 Ω` tap?

The transformer's turns ratio is fixed, so the tube now sees:

```text
Zp = N² × Zs = (20.9)² × 4 Ω ≈ 1.75 kΩ   (half the 3.5 kΩ design load!)
```

The load line becomes twice as steep: the tube tries to push twice as much
current for the same voltage swing, heat rises, and distortion increases. It is
like shifting a bicycle into the wrong gear on a hill — you might survive, but
the gears are working harder than designed. Use the matching speaker tap (or
re-bias/re-design the stage) instead.

### Why can't I just hook `8 Ω` straight to the plate?

1. **DC danger:** The plate sits at `+300 V` DC. The speaker voice coil is a
   near-short at DC and would overheat instantly.
2. **Terrible mismatch:** Without the `N²` impedance step-up, the tube sees an
   `8 Ω` load while its own `rp` is `709 Ω` (and the stage is designed for
   `3.5 kΩ`). Most of the signal is lost inside the tube.
3. **Nobody to turn current into voltage:** The tube's current change must
   flow through a large reflected resistance to create a large plate-voltage
   swing. `V = I × R`; the transformer supplies that large AC `R` without
   dropping DC.

### Two practical OPT details

- **Single-ended OPTs need an air gap** because the primary carries the full
  `~60 mA` DC plate current; without an air gap, the iron saturates and the
  inductance collapses.
- **Push-pull OPTs use a center tap** at `B+`. The two tubes' DC currents flow
  in opposite directions through the core, cancelling the DC magnetisation, so
  the core can be smaller and more efficient. That is one reason push-pull
  amplifiers deliver much more power per kilogram of iron.

---

## 4. Power Pentodes & Beam Tetrodes: Fixing the Triode's Two Headaches

A power triode is simple and linear, but it has two limitations when you ask
for more than a few watts:

1. **The plate fights itself.** Because the plate voltage is the only thing
   pulling electrons across the tube, dropping `Vp` to get a big output swing
   reduces plate current. You run out of drive early.
2. **High Miller capacitance.** `Cgp` between grid and plate gets multiplied by
   the inverting gain, loading the driver and rolling off treble.

A **pentode** inserts two extra grids to break both compromises:

### Screen grid `G2`: the steady conveyor belt

`G2` is held at a constant positive voltage (for example `+250 V`) and sits
between `G1` and `P`.

- `G2` accelerates electrons and controls the stream together with `G1`.
- Because `G2` stays at `+250 V`, the plate voltage can drop far down toward
  `+60 V` without choking the current. The plate curves become flat plateaus
  out to high `Vp`.
- `G2` shields `G1` from `P`, cutting Miller capacitance from `~15 pF` (a 300B)
  down to `~1 pF` (an EL34).
- Not every electron misses the wires: some hit `G2`. That is the **screen
  current `Ig2`**. It does not help the speaker, so it is a small efficiency
  tax; in real amps a `470 Ω–1 kΩ` **screen-stopper resistor** limits surge
  current and suppresses VHF oscillation.

Check the model numbers (fixed grid bias, same `EL34`):

| Condition | Plate current `Ip` | Screen current `Ig2` | Screen share |
| --- | ---: | ---: | ---: |
| `EL34` pentode: `Vp = 250 V`, `Vg2 = 250 V`, `Vg1 = −15 V` | `83.2 mA` | `12.4 mA` | `13.0%` |
| `EL34` pentode: `Vp = 150 V`, `Vg2 = 250 V`, `Vg1 = −15 V` | `74.3 mA` | `12.4 mA` | `14.3%` |
| `EL34` pentode: `Vp = 100 V`, `Vg2 = 250 V`, `Vg1 = −15 V` | `64.5 mA` | `12.4 mA` | `16.1%` |
| `300B` triode: `Vp = 300 V`, `Vg1 = −61 V` | `59.2 mA` | — | — |
| `300B` triode: `Vp = 150 V`, `Vg1 = −61 V` | `~0 mA` | — | — |

Look at that contrast: when the plate sags by `150 V`, the `300B` triode's
current collapses because its own plate was the only accelerator. The `EL34`
pentode's steady `+250 V` screen keeps pulling, so it still passes `~64 mA`
even with its plate at `100 V`. That is the entire reason power pentodes can
deliver more clean watts from the same supply.

### Suppressor grid `G3`: stopping the splash-back

When the plate is hit by electrons accelerated through `+250 V`, it knocks loose
slow **secondary electrons** — like rain splashing up off a sidewalk. If the
plate voltage dips below `G2`'s `+250 V`, those slow electrons get pulled
backwards into the more-positive `G2`, carving a dip in the plate curves called
the **tetrode kink** (this is what a 4-electrode **tetrode** does).

The fix is `G3`, a coarse wire mesh placed near the plate and connected to the
cathode (`0 V`) inside the glass:

- Fast incoming electrons fly right through the wide gaps and hit the plate.
- Slow splash-back electrons are repelled by `G3` and pushed back into the
  plate.
- Result: **pentode** (5 electrodes) — flat, smooth curves with no kink.

**Beam power tetrodes** (`6V6GT`, `6L6GC`, `KT88`) solve the same problem without
a fine suppressor mesh: two solid beam-forming plates tied to `K` and aligned
`G1`/`G2` wires funnel electrons into dense beams that miss the `G2` wires and
strike the plate directly. That is why a `KT88` gets only `~2.1%` screen current
share compared with `~13%` for an `EL34`, even though both appear as 4-pin
pentode subcircuits in SPICE.

> **Wait — why does the SpiceSharpParser pentode have only 4 pins?**
> The physical 5th electrode (`G3`) is permanently wired to `K = 0 V` inside
> the glass, and beam-forming plates are also tied to `K`. So the external pins
> are always **`P, G2, G1, K`** — plate, screen, control grid, cathode.

> **Why is a pentode's `rp` so high (`~15–18 kΩ`) if it is a "better" power
> tube?** Because "flat curves" means plate current barely changes when plate
> voltage changes — and by definition `rp = ΔVp / ΔIp` is large. That makes the
> pentode a good current source (high power for a given supply) but a poor
> voltage source for damping a speaker unless you add negative feedback or use
> ultra-linear/triode wiring.

---

## 5. One EL34, Three Wiring Modes (Pentode vs. Ultra-Linear vs. Triode-Strapped)

A power pentode's screen grid `G2` does not have to be nailed to a fixed supply.
Where you connect it completely changes the tube's personality. This is one of
the most useful tricks in tube audio.

| Wiring mode | Where `G2` goes | SPICE example (`EL34`) | Typical `rp` (EL34 model) | Power (push-pull pair, ~400 V B+) | Personality |
| --- | --- | --- | ---: | ---: | --- |
| **Pentode** | Steady `+250 V` supply | `X1 p s g 0 EL34` | `≈ 15.1 kΩ` | `≈ 40 W` | Maximum power, flat curves, punch; needs global NFB for damping |
| **Ultra-Linear (`UL`)** | `~43%` tap on OPT primary | `X1 p tap g 0 EL34` | `≈ 2.1 kΩ` | `≈ 32 W` | Goldilocks: keeps ~80% of pentode power, drops `rp` ~7× |
| **Triode-strapped** | Directly to plate `P` | `X1 p p g 0 EL34` | `≈ 0.9 kΩ` | `≈ 18 W` | Warm, lowest distortion, low `rp`; needs more input drive |

> The `40 W / 32 W / 18 W` figures are typical full-power push-pull results at
> `~400 V` B+ from the existing [Pentode Guide](pentode-junior-guide.md).
> `rp` depends on the bias point: the table's `15.1 kΩ / 2.1 kΩ / 0.9 kΩ` values
> are at the textbook `−13.5 V` point, while the cooler `−15 V` lab point gives
> roughly `18 kΩ / 2.1 kΩ / 0.96 kΩ`.
> The interactive lab lets you compare the same single-ended load at the same
> grid drive to see why triode-strapped has much lower distortion and much lower
> power: at `250 V`, `−15 V` bias, `2.5 kΩ`, and `12 V` peak drive, the lab's
> textbook load-line model gives roughly `8.7 W / 10.6% THD` in pentode mode,
> `3.7 W / 2.5% THD` in ultra-linear, and `1.5 W / 0.7% THD` in
> triode-strapped mode.

How can wiring one pin change the physics so much?

- In **pentode mode**, `Vg2` is fixed, so plate voltage has little effect on
  current → high `rp`, high gain, high power, but poor damping and more
  distortion.
- In **ultra-linear mode**, the screen tap feeds back `~43%` of the plate's AC
  swing to `G2`. That local feedback lowers `rp` and distortion while keeping
  most of the pentode's power. It is the classic HiFi compromise.
- In **triode-strapped mode**, `G2` moves exactly with the plate. The screen
  sees `G1`'s signal with inverted plate feedback, so plate current becomes
  much more sensitive to plate voltage → low `rp`, low distortion, triode-like
  curves, but lower voltage gain and power.

> **Can I triode-strap any pentode?** Electronically yes, by tying `G2` to `P`
> through a small stopper resistor. But the tube's screen grid was not designed
> to sit at full plate voltage all the time, so check the datasheet/screen
> dissipation and don't exceed ratings. It behaves *triode-like*; it is not
> identical to a real `300B`.

---

## 6. Single-Ended vs. Push-Pull (Why H2 Cancels)

There are two classic ways to build a tube output stage.

### Single-ended (SET when using a triode)

One tube amplifies the **entire** 360° audio wave. It is biased Class A, so it
conducts continuously; the OPT primary carries its DC current and needs an air
gap. Signal path is as simple as it gets:

```text
input → [one power tube] → OPT → speaker
```

**Pros:** simple, no phase splitter, no crossover distortion, gentle H2-rich
clipping, magical midrange. **Cons:** low efficiency (class A transformer
stage is theoretically ≤50%, real SETs often `15–30%`), low power, transformer
DC current limits iron, and single-ended stages cannot cancel even harmonics or
power-supply hum.

### Push-pull (PP)

Two matched tubes are driven **180° out of phase**: when tube A's grid goes
positive, tube B's grid goes negative. Their primary half-windings are arranged
so the AC signals add in the output transformer, while their DC currents cancel
in the core.

```text
             ┌── [Tube A +] ──┐
input → phase splitter         ├── OPT (center-tapped, DC cancels) → speaker
             └── [Tube B −] ──┘
```

**Why even harmonics vanish:** a nonlinear transfer curve can be written as a
fundamental plus a 2nd-harmonic bump plus a 3rd-harmonic wiggle, etc. Driving
the second tube upside-down makes its **even-harmonic bumps opposite** (`+H2`
vs. `−H2`), so the output transformer subtracts them to nearly zero. **Odd
harmonics** (`H3`, `H5`) have the same sign in both halves and survive. That is
why push-pull curves are symmetric and why a push-pull amp typically needs
**negative feedback** to clean up the remaining H3/H5 and lower output
impedance.

**Class A vs. Class AB vs. Class B in push-pull:**

- **Class A:** both tubes conduct all the time; most linear, least efficient.
- **Class AB:** both conduct around zero and each turns off gently near its
  opposite peak; much higher efficiency, small overlap region; the standard
  guitar/HiFi compromise. Bias too cold → **crossover notch** at zero crossing.
- **Class B:** each tube conducts only half the cycle; efficient but a dead
  zone around zero creates harsh crossover distortion unless corrected.

### Verified examples from the repository

The checked-in cookbook recipes use the exact models in this repository:

| Amplifier | Input drive | Verified output | Verified distortion |
| --- | ---: | ---: | --- |
| [300B SET HiFi](../../../../circuits/cookbook/custom-components/tube-300b-set-hifi-amplifier/README.md) | `0.5 Vpk` | `1.62 W` into `8 Ω` | `2.42% THD`; `H2 = 2.39%`, `H3 = 0.38%` (H2-dominant) |
| [EL34 push-pull HiFi](../../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md) | `0.5 Vpk` (global NFB) | `~5.3 W` into `8 Ω` | `< 0.15% THD`; `H2 < 0.02%` (cancelled), H3 dominant |
| Same EL34 push-pull | `0.75 Vpk` (global NFB) | `> 11.5 W` into `8 Ω` | `< 0.25% THD` |

The `300B` number above is at a gentle drive level (`1.62 W`), not maximum
power; its H2 grows as you push it. The push-pull EL34 has ~`28 dB` of global
negative feedback in that recipe, which is why its distortion is so low even
though its open-loop triode/pentode curves are nonlinear.

---

## 7. How to Read Plate Curves & Load Lines in 5 Minutes

Every power-tube design boils down to drawing two things on the same graph:

1. **The tube's plate curves:** for each fixed grid voltage, how much plate
   current `Ip` flows at each plate voltage `Vp`. The tube model gives these
   curves.
2. **The load line:** the constraint imposed by the supply and the reflected
   OPT speaker load. In a transformer-coupled Class A stage, the AC load line
   passes through the idle point `(Vp_idle, Ip_idle)` with slope
   `−1 / Rac`:

```text
Ip = Ip_idle + (Vp_idle − Vp) / Rac
```

Where the load line intersects the grid-voltage curve for your bias is your
**Q-point (quiescent operating point)**. When the music swings the grid, the
Q-point slides along the load line. Read off:

- **Output voltage swing** `ΔVp` → speaker voltage is `ΔVp / N`.
- **Output power** `P = Vrms² / Rac = (Vpeak²) / (2 × Rac)`.
- **Plate dissipation** `Pp = Vp × Ip`; keep the average below `Pmax`
  (`40 W` for `300B`, `25 W` for `EL34`).
- **Efficiency** `η = Pout / Pdc`, where `Pdc` comes from B+ supply power.

### Worked load-line example — 300B SET

- Idle: `Vp = 300 V`, `Vg = −61 V`, `Ip = 59.2 mA` → `Pp = 17.8 W`.
- Reflected load: `Rac = 3.5 kΩ` (`3.5 kΩ : 8 Ω`, `N = 20.9 : 1`).
- Grid drive: `±60 V` peak (so `Vg` swings from `−121 V` to `−1 V`; staying
  negative avoids grid current).
- The `300B` model gives a plate swing of roughly `+162 V / −205 V` peak; the
  larger downward swing happens because the triode pulls harder when the grid
  is closer to zero. This asymmetry is mostly **H2**.
- Approximate output power: `~5 W`; open-loop THD `~6%`, mostly H2. (With the
  gentler `45 V` drive used in Lab D below and the real coupling/OPT network,
  SPICE gives `2.97 W` and `4.04% THD`; the `~3 W` figure in the interactive
  lab matches that within a fraction of a watt.)
- At `5 W` out from `~17.8 W` DC input, efficiency is roughly `28%`; the rest
  becomes heat in the tube and transformer.

### Worked load-line example — EL34 pentode

- Idle: `Vp = 250 V`, `Vg2 = 250 V`, `Vg1 = −15 V`, `Ip = 83.2 mA`,
  `Ig2 = 12.4 mA` → plate heat `20.8 W` (83% of the `25 W` max), screen heat
  `3.10 W` (39% of the `8 W` max).
- Reflected load: `Rac = 2.5 kΩ` (`2.5 kΩ : 8 Ω`, `N = 17.7 : 1`).
- The knee is at `~59 V`: above `~59 V` the plate curves are nearly flat
  (pentode plateau); below it, `atan(Vp / KVB)` falls sharply and the plate
  current sags.
- In a single-ended pentode at `12 V` peak drive, the same load-line model gives
  `~8.7 W` and `~10.6% THD` open-loop (mostly H3), with `~36%` efficiency.
- In a push-pull pair, each tube uses half the primary (`Zpp/4`) and the two
  opposite halves cancel H2, producing much more power with low distortion once
  negative feedback is added.

> **Memory hook:** **Triode = sloping curves (low `rp`, self-damping). Pentode =
> flat curves (high `rp`, high power).** The load line turns current into
> voltage: steeper load line = lower impedance = more current, more heat.

---

## 8. Slow-Motion Freeze-Frame: Follow ONE Note Through Both Power Stages

Let's play a `1 kHz` sine note and freeze five moments.

### A. 300B Single-Ended Triode (`B+ ≈ 360 V`, self-bias `RK = 1 kΩ`, `3.5 kΩ : 8 Ω`)

At rest (silence):

1. Cathode sits at `Vk ≈ 60.9 V` because `60.9 mA` flows through `RK = 1 kΩ`.
2. Grid is held at `0 V` through a `220 kΩ` grid-leak resistor, so
   `Vgk = 0 − 60.9 = −60.9 V`.
3. Plate-to-cathode voltage is `Vpk ≈ 300.8 V`; plate dissipation is
   `300.8 × 60.9 mA = 18.3 W`.
4. `G1` is negative enough that `Ig = 0`; the tube is in Class A.
5. Output transformer primary carries the `60.9 mA` DC current; its reflected
   `3.5 kΩ` AC load awaits the music.

Positive grid peak (the input wave drives `G1` upward by `+45 V`):

1. `Vgk` becomes `−60.9 + 45 = −15.9 V` (less negative → faucet opens wider).
2. Plate current tries to rise above `60.9 mA`.
3. That extra current must flow through the reflected `3.5 kΩ` AC load, so the
   plate voltage `Vp` **falls**.
4. The primary voltage step is divided by `20.9`, pushing the speaker cone
   **outward**.
5. Because the triode's grid curves are not perfectly spaced, the upward plate
   swing and downward plate swing are not equal — this creates warm **2nd
   harmonic (`H2`)**.

Negative grid peak (input drives `G1` down by `−45 V`):

1. `Vgk` becomes `−105.9 V` (more negative → closer to cutoff).
2. Plate current drops; the choke/OPT magnetic field collapses, kicking the
   plate voltage **upward**.
3. Speaker cone moves inward.

In the checked-in 300B SET cookbook, at `0.5 Vpk` drive the whole amp delivers
`1.62 W` with `2.42% THD` (`H2 = 2.39%`, `H3 = 0.38%`); in the simple single-stage
Lab D below with `45 Vpk` grid drive, the speaker gets `2.97 W` with `4.04% THD`
(`H2 = 4.00%`, `H3 = 0.55%`). Both show the same signature: **H2-dominant
warmth**, very little H3 until the tube is pushed near grid current or cutoff.

### B. EL34 Power Pentode (`Vp = 250 V`, `Vg2 = 250 V`, `Vg1 = −15 V`, `2.5 kΩ : 8 Ω`)

At rest:

1. Plate current `Ip = 83.2 mA`, screen current `Ig2 = 12.4 mA` → cathode current
   is `95.6 mA`.
2. `G2` is steady at `+250 V`, pulling electrons across regardless of plate
   voltage.
3. `G3` (`0 V`) quietly bounces slow splash-back electrons back into the plate.
4. Plate heat `= 250 V × 83.2 mA = 20.8 W` (safe under `25 W`), screen heat
   `= 250 V × 12.4 mA = 3.10 W` (under `8 W`).

Positive grid peak (`G1` moves up by `+12 V` to `−3 V`):

1. The electron stream swells; plate current wants to jump to `~130 mA`.
2. Through the `2.5 kΩ` reflected load, plate voltage drops sharply — but
   `G2` stays at `+250 V`, so electron acceleration barely weakens.
3. The plate can swing all the way down toward the `~59 V` knee while still
   catching electrons; the bottom of the wave stays rounded instead of sagging
   early.
4. Some extra current splashes into `G2` (and some slow electrons bounce off
   the plate); `G3` / beam plates keep the splash-back under control.
5. Primary voltage is divided by `17.7` to drive the speaker.

Negative grid peak (`G1` moves down to `−27 V`):

1. Plate current falls toward cutoff; the OPT's magnetic field collapses and the
   plate voltage swings **above** `B+`.
2. Because the pentode's transfer curve is nearly a straight horizontal
   plateau, the positive and negative plate excursions are more symmetric than a
   triode's at similar output — less H2, but the remaining nonlinearity is
   mostly odd **H3**.
3. `G3` keeps the high plate swing free of secondary-emission kinks.

---

## What If I Change a Part? (5 Concrete Scenarios & What You Actually Hear)

1. **Scenario 1 — You plug a `4 Ω` speaker into the `8 Ω` tap of a `300B` SET.**
   - **What changes:** Reflected load drops from `3.5 kΩ` to `1.75 kΩ` (see
     `Zp = N² × Zs`). The load line becomes twice as steep; plate current swing
     increases, power may rise briefly, but plate heat and distortion climb.
   - **What you hear/see:** Slightly louder or muddier midbass, more distortion
     at volume, and — in a real amp — a hotter tube/OPT. Fix by using the
     matching `4 Ω` tap (which has a **higher** primary-to-secondary ratio,
     `N = √(3500 / 4) ≈ 29.6 : 1`, because it has fewer secondary turns) or by
     not exceeding the stage's ratings.

2. **Scenario 2 — You remove the cathode bypass capacitor `CK` on a power tube.**
   - **What changes:** AC signal current now flows through `RK` instead of
     bypassing it, creating local negative feedback (cathode degeneration). The
     stage's effective gain drops and its effective plate resistance rises; the
     bias point stays the same at DC.
   - **What you hear:** Lower volume, often cleaner/more controlled overdrive
     and slightly tighter damping. Guitar amps sometimes do this on purpose;
     HiFi amps generally keep `CK` to preserve full gain.

3. **Scenario 3 — You omit the `470 Ω–1 kΩ` screen-stopper resistor on `EL34 G2`.**
   - **What changes:** `G2` is a delicate wire mesh; when `Vp` dips below the
     knee, screen current can surge. Without a stopper, the screen can exceed
     its `~8 W` rating and the stage may oscillate at VHF.
   - **What you smell/hear:** After a while, a hot/burning smell and a glowing
     screen grid; in SPICE, `screen_watts` climbs above `8 W`. Always include
     the stopper and check both plate and screen dissipation.

4. **Scenario 4 — You increase `B+` from `300 V` to `350 V` on a `300B` without changing the `−61 V` bias.**
   - **What changes:** In our model, `Ip` jumps from `59.2 mA` to `145 mA`; plate
     heat jumps from `17.8 W` to `50.8 W`, over the `40 W` limit.
   - **What you see:** In real life the plate turns dull red, the glass gets
     hot, and the tube's life drops to minutes/hours. Re-bias more negatively
     (`Vg ≈ −70 V` or lower) and verify `Vp × Ip` before applying power. In the
     lab, watch the **Idle plate heat** meter turn red.

5. **Scenario 5 — You pull out a `300B` and plug in an `EL34` without changing anything else.**
   - **What changes:** They are not pin- or bias-compatible. The `EL34` has a
     screen grid `G2` that needs its own `+250 V` supply and stopper resistor;
     the `300B` has none. The `EL34` also wants a much smaller negative grid
     bias (`~−13 V`), a different load (`~2.5 kΩ`), and a different heater
     supply (`6.3 V` vs. `5 V` for a classic `300B`).
   - **What you see:** Smoke, blown fuses, or no sound. **Never swap tube types
     without checking pinout, heater, screen supply, bias, and OPT impedance.**

---

## Guided Exercises in the Interactive Workbench

Open the offline
[Power Tubes Junior Workbench](../../interactive/power-tubes-junior-lab.html) in
your browser. It uses the same Koren equations as SpiceSharpParser; nothing
leaves your computer.

1. **Exercise 1 — Meet the valve:** Click **1. Meet the Electron Valve**. You
   are inside a `300B` at `300 V` / `−61 V`. Verify the meters show `Ip ≈ 59 mA`,
   `Pd ≈ 17.8 W`, `rp ≈ 709 Ω`. Then click **ECC83 preamp** and compare: current
   collapses to a few mA while `μ` jumps to `~100`. Drag `Vg1` positive and
   watch grid current appear (orange particles).
2. **Exercise 2 — Why `G2` beats plate sag:** Click **2. Why G2 Beats Plate Sag**
   (`EL34`, `Vp = 100 V`, `Vg2 = 250 V`, `Vg1 = −15 V`). Confirm `Ip ≈ 64.5 mA`
   even though the plate is only `100 V`. Slide `Vp` down below `59 V` and watch
   the knee warning appear. Turn `G3` OFF to see the illustrative splash-back
   kink; turn it back ON to make it vanish.
3. **Exercise 3 — 300B SET load line:** Click **3. 300B SET Power Triode**. Leave
   the defaults (`300 V`, `−61 V`, `3.5 kΩ : 8 Ω`). Drag **Grid drive Vpk** from
   `0` to `60 V`. Watch output power climb from `0` to `~5 W`, H2 grow, and the
   plate-swing band widen until it nearly hits cutoff. Try `−50 V` bias instead
   — the idle heat rises and the warning turns red sooner.
4. **Exercise 4 — The OPT gearbox:** Click **4. The OPT Gearbox**. Note the
   turns ratio `20.9 : 1` for `3.5 kΩ : 8 Ω`. Click the matching **4 Ω** speaker
   tap and watch the turns ratio rise to `29.6 : 1` (the 4 Ω secondary needs
   *fewer* turns, so primary/secondary `N` is larger); the reflected load stays
   `3.5 kΩ`. Switch to `16 Ω` and the required ratio drops to `14.8 : 1` while
   the reflected load still stays `3.5 kΩ`. In contrast, using the old `20.9 : 1`
   tap with a `4 Ω` speaker would leave the tube seeing only `1.75 kΩ`.
5. **Exercise 5 — One EL34, three modes:** Click **5. EL34: Pentode / UL / Triode**
   and compare the **EL34 Pentode SE**, **Ultra-Linear**, and **Triode-strapped**
   chips at the same `12 V` drive. Watch output power fall while THD drops and
   `rp` changes from ~`18 kΩ` to ~`2.1 kΩ` to ~`0.96 kΩ`. Notice how the plate
   curves change shape.
6. **Exercise 6 — Push-pull H2 cancellation:** Click **6. Push-Pull Cancels H2**.
   Compare the harmonic bars with single-ended pentode: H2 drops to `~0%`, H3
   remains, and the left canvas shows two tube currents working opposite halves
   of the wave. Click `4 Ω` and see how the plate-to-plate reflected load
   changes.

> **Predict-before-you-click check:** In Exercise 4, if the `300B` stage is
> designed for `3.5 kΩ` from an `8 Ω` speaker, what turns ratio does it need
> for a `4 Ω` speaker to keep seeing the same `3.5 kΩ`?  
> <details><summary>Peek</summary>
> `N = √(3500 / 4) = √875 ≈ 29.6 : 1` — more primary turns per secondary turn,
> which is exactly what a `4 Ω` tap on a real OPT provides (fewer secondary
> turns). Check the lab: choosing the matching `4 Ω` tap reports `29.6 : 1`
> while the reflected impedance stays `3.5 kΩ`; if the transformer stayed fixed
> at `20.9 : 1` (the old `8 Ω` tap), the tube would see only `1.75 kΩ`.
> </details>

---

## Run It Yourself: Verified SPICE Labs & C# Quickstart

All SPICE snippets below are compiled and simulated by the repository test
suite (`PowerTubesJuniorGuideTests`) — no hand-waving numbers.

### Lab A — Power triode vs. small-signal triode operating point

```spice
Power triode vs small-signal triode operating point
.INCLUDE "standard-analog.lib"
VP1 p1 0 250
VG1 g1 0 -1.5
X1 p1 g1 0 ECC83
VP2 p2 0 300
VG2 g2 0 -61
X2 p2 g2 0 300B
.OP
.MEAS OP ecc83_ma PARAM {-I(VP1) * 1000}
.MEAS OP ecc83_watts PARAM {-I(VP1) * V(p1)}
.MEAS OP p300b_ma PARAM {-I(VP2) * 1000}
.MEAS OP p300b_watts PARAM {-I(VP2) * V(p2)}
.END
```

**What SPICE measures (unloaded curve-point test):**

| Measurement | Value | Meaning |
| --- | ---: | --- |
| `ecc83_ma` | `2.125 mA` | Tiny preamp current at `250 V`, `−1.5 V` |
| `ecc83_watts` | `0.531 W` | Small plate heat |
| `p300b_ma` | `59.246 mA` | Big power-triode current at `300 V`, `−61 V` |
| `p300b_watts` | `17.774 W` | Classic safe `300B` idle heat |

Notice the `−` sign trick in `.MEAS`: SPICE reports current leaving a voltage
source's `+` terminal as negative, so `−I(VP)` is the positive current flowing
into the plate.

### Lab B — EL34 pentode operating point, screen share, and heat

```spice
EL34 power pentode operating point and screen heat
.INCLUDE "standard-analog.lib"
VP p 0 250
VS s 0 250
VG g 0 -15
X1 p s g 0 EL34
.OP
.MEAS OP plate_ma PARAM {-I(VP) * 1000}
.MEAS OP screen_ma PARAM {-I(VS) * 1000}
.MEAS OP screen_share_pct PARAM {(-I(VS)) / (-I(VP) - I(VS)) * 100}
.MEAS OP plate_watts PARAM {-I(VP) * V(p)}
.MEAS OP screen_watts PARAM {-I(VS) * V(s)}
.END
```

**What SPICE measures:**

| Measurement | Value | Check against ratings |
| --- | ---: | --- |
| `plate_ma` | `83.16 mA` | Useful plate current |
| `screen_ma` | `12.39 mA` | Caught by screen grid `G2` |
| `screen_share_pct` | `12.96%` | ~`13%` screen tax |
| `plate_watts` | `20.79 W` | `83%` of `25 W` max — safe |
| `screen_watts` | `3.10 W` | `39%` of `8 W` max — safe |

At the datasheet-style `−13.5 V` bias point, the currents rise to `99.3 mA`
plate and `14.8 mA` screen (`24.8 W` plate — right at the `25 W` limit). That is
why `−15 V` is used here for a little thermal headroom.

### Lab C — Pentode vs. triode-strapped when the plate sags to 100 V

```spice
EL34 pentode vs triode-strapped when plate sags to 100 V
.INCLUDE "standard-analog.lib"
VP1 p1 0 100
VS1 s1 0 250
VG1 g1 0 -13.5
X1 p1 s1 g1 0 EL34
VP2 p2 0 100
VG2 g2 0 -13.5
X2 p2 p2 g2 0 EL34
.OP
.MEAS OP pentode_plate_ma PARAM {-I(VP1) * 1000}
.MEAS OP pentode_screen_ma PARAM {-I(VS1) * 1000}
.MEAS OP triodestrap_total_ma PARAM {-I(VP2) * 1000}
.END
```

**What SPICE measures:**

| Measurement | Value | Meaning |
| --- | ---: | --- |
| `pentode_plate_ma` | `76.99 mA` | `G2` still at `+250 V` keeps pulling even at `Vp = 100 V` |
| `pentode_screen_ma` | `14.79 mA` | Screen catches its steady share |
| `triodestrap_total_ma` | `0.059 mA` | Tying `G2` to the sagging `100 V` plate leaves the tube essentially OFF |

This one experiment explains why power pentodes took over high-power amps:
the pentode's current does not collapse when the plate voltage swings down to
make a loud note.

### Lab D — Complete 300B SET output stage (`3.5 kΩ : 8 Ω` OPT)

```spice
Single-ended 300B power triode output stage (3.5 kOhm : 8 Ohm OPT)
.INCLUDE "standard-analog.lib"
VB bplus 0 380
VIN g 0 DC 0 SIN(0 45 1k)
RG g 0 220k
RK k 0 1k
CK k 0 220u
XOUT p g k 300B
RCHOKE bplus ch_in 300
LCHOKE ch_in p 30
CC p pri_ac 33u
LP pri_ac 0 28
LS speaker 0 64m
KOUT LP LS 0.9998
RLOAD speaker 0 8
.OP
.MEAS OP plate_bias FIND V(p,k) AT=0
.MEAS OP cathode_bias FIND V(k) AT=0
.MEAS OP plate_ma PARAM {I(RCHOKE) * 1000}
.MEAS OP plate_watts PARAM {V(p,k) * I(RCHOKE)}
.TRAN 5u 8m 0 5u
.MEAS TRAN spk_pp PP V(speaker) FROM=6m TO=8m
.MEAS TRAN spk_rms RMS V(speaker) FROM=6m TO=8m
.MEAS TRAN spk_watts PARAM {spk_rms * spk_rms / 8}
.FOUR 1k V(speaker)
.END
```

**What SPICE measures:**

| Measurement | Value | Plain-English meaning |
| --- | ---: | --- |
| `plate_bias` | `300.82 V` | `Vp − Vk` across the `300B` at rest |
| `cathode_bias` | `60.91 V` | `1 kΩ × 60.9 mA` sets the self-bias |
| `plate_ma` | `60.91 mA` | Idle plate current through the choke |
| `plate_watts` | `18.32 W` | Idle plate heat (`46%` of `40 W` max) |
| `spk_pp` | `13.69 Vpp` | Speaker output swing |
| `spk_rms` | `4.87 V` | Speaker RMS voltage |
| `spk_watts` | `2.97 W` | Power into `8 Ω` |
| `.FOUR 1k V(speaker)` | `4.04% THD` (`H2 = 4.00%`, `H3 = 0.55%`) | Warm H2-dominant distortion |

**Plain-English line-by-line notes for Lab D:**

- `VIN g 0 DC 0 SIN(0 45 1k)` — a `1 kHz` test tone with `45 V` peak amplitude,
  riding on `0 V` DC. The grid leak `RG` holds the DC grid at ground; `RK` lifts
  the cathode to `+61 V`, making `Vgk = −61 V` automatically.
- `RK k 0 1k` + `CK k 0 220u` — cathode self-bias resistor plus bypass
  capacitor: `RK` sets DC bias, `CK` lets AC music bypass `RK` so gain does not
  drop.
- `XOUT p g k 300B` — triode pin order is **Plate, Grid, Cathode**.
- `RCHOKE` + `LCHOKE` + `CC` + `LP` + `LS` + `KOUT` — a **parafeed** output:
  choke feeds DC to the plate, `CC` blocks DC from the transformer primary
  (`LP`), and `LP`/`LS` couple the audio to the `8 Ω` load with `k = 0.9998`.
  The `LP = 28 H` and `LS = 64 mH` ratio gives `28 H / 64 mH = 437.5`, i.e.
  `N = √437.5 = 20.92 : 1`, reflecting `8 Ω × 437.5 = 3.5 kΩ` to the plate.
- `.TRAN 5u 8m 0 5u` — simulate `8 ms` with a `5 µs` maximum timestep. The
  small `tmax` is essential with large capacitors (`CK = 220 µF`) and audio
  waveforms; it keeps the solver from stepping over a whole cycle.
- `.MEAS TRAN ... FROM=6m TO=8m` — measure after the first `6 ms` so startup
  transients have settled, over two full `1 kHz` cycles.

> **Where is the full amplifier?** Lab D is only the power output stage driven
> by an ideal `45 Vpk` source. For the complete 300B amplifier with `ECC82`
> input, `6SN7GT` driver, negative feedback and real coupling, see the
> [300B SET HiFi cookbook recipe](../../../../circuits/cookbook/custom-components/tube-300b-set-hifi-amplifier/README.md).
> For a complete push-pull EL34 with phase splitter and global NFB, see the
> [EL34 Push-Pull HiFi recipe](../../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md).

### C# Quickstart — verify the 300B idle point in 15 lines

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();
var circuit = new Circuit(
    new VoltageSource("VP", "p", "0", 300.0),
    new VoltageSource("VG", "g", "0", -61.0));
analog.Add300B(circuit, "X1", "p", "g", "0");

var op = new OP("op");
var vp = new RealVoltageExport(op, "p");
var ip = new RealPropertyExport(op, "VP", "i");
foreach (int _ in op.Run(circuit))
{
    double current = -ip.Value;           // source current is negative
    double watts = vp.Value * current;
    Console.WriteLine($"300B Ip = {current * 1000:F1} mA, Pd = {watts:F1} W");
}
// Expected: 300B Ip = 59.2 mA, Pd = 17.8 W
```

The equivalent direct text netlist is simply:

```spice
300B operating point in C#-free SPICE
.INCLUDE "standard-analog.lib"
VP p 0 300
VG g 0 -61
X1 p g 0 300B
.OP
.END
```

The important rule is **relative voltage**: the tube only cares about
`Vp − Vk` and `Vg − Vk`. In the C# example both cathode and ground are `0`, so
the source voltages are already relative to the cathode. In a real self-bias
circuit, `Vk` rises to `+61 V` and the grid stays at `0 V`; the model sees the
same `Vgk = −61 V`.

---

## First-Day Troubleshooting Table

| Symptom in simulation or real amp | Most likely cause | What to check / change |
| --- | --- | --- |
| Plate current is `0 mA` or tiny | Grid too negative (`Vgk` below cutoff), no B+, or `G2` missing in a pentode | Sweep `Vg1`; verify `Vg2` supply and pin order `P, G2, G1, K` |
| Plate current far too high, `Pd` above max | Bias too positive, wrong `RK`, or B+ raised without re-bias | Make `Vg1` more negative; add/adjust self-bias `RK`; check SOA |
| `screen_watts` over `8 W` or screen glows | Screen voltage too high or plate dipping below the knee | Add `470 Ω–1 kΩ` screen stopper; lower `Vg2` or reduce drive |
| Output is very quiet even though tube draws current | Speaker impedance mismatch / wrong OPT tap, or no drive to power grid | Check `N² × Zs = Zp`; remember a `300B` needs tens of volts of grid drive |
| Crackly/harsh clipping only when driven loudly | Grid driven positive (`Vg1 > 0`) | Reduce input drive or re-bias; power stages are normally Class A1/AB1 (no grid current) |
| Push-pull amp has a notch at zero crossing | Bias too cold (Class B) or tubes badly mismatched | Bias into Class AB; match tube pair; check phase splitter balance |
| Loud 50/60 Hz or 100/120 Hz hum | Heater wiring, missing cathode bypass, ground loop, worn filter caps | Twist heater wires, elevate/balance filament, check `CK`/PSU filtering |
| Forgot to connect a speaker to a tube amp | Open secondary causes huge flyback voltage and can arc the OPT | **Never run a tube amp without a speaker/dummy load connected** |

---

## Wait, I'm Still Confused! (Honest Beginner Q&A)

- **Is a pentode "five times stronger" because it has five parts?**
  No. The extra grids do not supply power. They shape the electron stream so
  the same B+ supply can produce a larger, more efficient plate-voltage swing.
  You still need a physically large tube with a big cathode/plate and a suitable
  supply to make watts.
- **Why do pentodes have high `rp` if they are power tubes?**
  `rp` describes how flat the plate curves are, not how much current the tube
  can pass. Flat curves mean plate current barely changes when plate voltage
  changes — great for turning a current swing into a voltage swing through a
  high load, but poor for holding the speaker tightly controlled. Negative
  feedback or ultra-linear/triode wiring lowers the effective output impedance.
- **What does "ultra-linear 43%" actually mean?**
  The screen grid `G2` is connected to a tap `~43%` of the way along the OPT
  primary. As the plate swings, `G2` sees a scaled-down copy of that swing.
  That local feedback gives most of a pentode's power with much lower `rp` and
  distortion.
- **Why does a push-pull amp cancel H2 but not H3?**
  An even harmonic (`H2`, `H4`) is symmetric in the same direction in both
  tubes; driving the tubes 180° apart makes the two even-harmonic components
  opposite, so the output transformer subtracts them. Odd harmonics (`H3`,
  `H5`) have the same phase relationship and add instead.
- **Do I always need an output transformer with tubes?**
  For speakers, essentially yes with conventional power tubes: tubes want high
  voltage and low current; speakers want low voltage and high current, and the
  plate sits at high DC voltage. OTL (output-transformerless) tube amps exist
  using many parallel low-`rp` tubes and high-current supplies (or special
  headphones), but they are exceptions; see
  [SRPP / Ultra-Linear Lab](tube-ultralinear-srpp-junior-guide.md).
- **Why does the 300B have a `−61 V` grid bias while the EL34 uses `−15 V`?**
  Bias scales roughly with the grid voltage needed to overcome the plate's
  pull, which depends on `μ` and plate voltage. Low-`μ` power triodes need big
  negative grid volts; higher-`μ` pentodes need less.
- **What is the difference between a real `300B` and a triode-strapped `EL34`?**
  A `300B` is designed from the start as a directly heated power triode with a
  large directly heated cathode and `40 W` plate rating. An `EL34` is a pentode
  whose screen was not designed to sit at full plate voltage continuously, and
  its heater/cathode and electrode geometry are different. Triode-strapping
  gives triode-like curves, not identical behavior or ratings.
- **Why do tube amps sound "warm" or "soft" when clipped?**
  Triodes and single-ended stages have gentle, asymmetric transfer curves with
  lots of low-order H2. Push-pull pentodes have flatter, more symmetric curves
  with odd-order H3/H5, which many players describe as tighter or harsher when
  overdriven. Speakers and output transformers also roll off extreme
  frequencies and add their own coloration.

---

## 30-Second Sanity Check (Predict Before Peeking!)

1. **Which tube is the power triode, and which is the preamp triode?**
   `ECC83` (`μ ≈ 100`, `~1–2 mA`) or `300B` (`μ ≈ 3.9`, `~59 mA`)?
   <details><summary>Peek</summary>
   The <strong>300B</strong> is the power triode; the <strong>ECC83</strong> is the small-signal preamp triode.
   </details>

2. **Turns ratio:** An `EL34` single-ended stage wants `2.5 kΩ` reflected from an `8 Ω` speaker. What turns ratio `N` does the OPT need?
   <details><summary>Peek</summary>
   <code>N = √(2500 / 8) = √312.5 ≈ 17.7 : 1</code>. If you instead connect a
   <code>16 Ω</code> speaker to that same `8 Ω` tap, the reflected load
   <code>Zp = 17.7² × 16 ≈ 5 kΩ</code> — double the design load!
   </details>

3. **Plate sag:** An `EL34` pentode has `Vg2 = +250 V`, `Vg1 = −15 V`, and
   `Vp` falls from `250 V` to `150 V`. Does plate current fall to nearly zero
   or stay around `74 mA`? What if you triode-strap `G2` to the sagging plate
   (core thought experiment)?
   <details><summary>Peek</summary>
   In pentode mode it stays around <strong>74 mA</strong> because G2 is still at
   +250 V. If G2 were tied to a plate that sagged to 150 V (with the same −15 V
   bias), it would fall much more — the screen would no longer be accelerating
   electrons independently. The exact triode-strapped current depends on the
   new bias point; with a fixed −13.5 V bias at 100 V it was essentially zero.
   </details>

4. **Mode choice:** You want about `80%` of an EL34 amp's pentode power, lower
   output resistance for tighter bass, and lower distortion without global
   negative feedback. Which wiring mode?
   <details><summary>Peek</summary>
   <strong>Ultra-Linear</strong> — connect G2 to the ~43% OPT tap. Pentode
   gives max power, triode-strapped gives lowest power/distortion.
   </details>

5. **Push-pull harmonic test:** A push-pull output shows `H2 ≈ 0%` but
   `H3 ≈ 5%`. Is something broken?
   <details><summary>Peek</summary>
   <strong>No — that is exactly what push-pull does.</strong> Even harmonics
   cancel between the opposite-phase halves; odd harmonics such as H3 remain
   and are usually reduced with negative feedback.
   </details>

6. **Bias resistor and heat:** You want a `300B` at `Vgk = −60 V` and
   `Ip = 60 mA`. What cathode resistor `RK` do you need, and how much idle plate
   heat does the tube make?
   <details><summary>Peek</summary>
   <code>RK = |Vgk| / Ik = 60 V / 0.060 A = 1 kΩ</code> (the exact cookbook value
   is <code>1.0 kΩ</code>, giving <code>60.9 V</code> and <code>60.9 mA</code>).
   Plate heat: <code>300 V × 0.060 A = 18 W</code> — safe under the
   <code>40 W</code> limit.
   </details>

---

## Where to Go Next

- **Play:** [Power Tubes Junior Workbench](../../interactive/power-tubes-junior-lab.html)
- **Visual deep dives:** [How Triodes Work](triode-junior-guide.md) · [How Pentodes Work](pentode-junior-guide.md)
- **Model math:** [Koren Vacuum-Tube Model Beginner Guide](koren-tube-model-guide.md)
- **Real transformers:** [Output & Power Transformer Lab (Lab 19)](tube-output-power-transformer-junior-guide.md)
- **Full amplifiers:** [300B SET HiFi](../../../../circuits/cookbook/custom-components/tube-300b-set-hifi-amplifier/README.md) · [EL34 Push-Pull HiFi](../../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md) · [All 19 Tube Circuit Labs](tube-circuits-junior-labs.md)
- **Same style for transistors:** [Transistor Amps, Speakers & Transformerless Power](../audio/transistor-amp-speaker-power-junior-guide.md)
