# Junior Guide & Lab: Reading Speaker Plots, Impedance `Z(f)`, Phase, SPL & Crossovers

[Open Interactive Speaker Lab](../interactive/speaker-impedance-plots-lab.html) · [Next: Speaker & Headphone Response Plots →](speaker-headphone-response-junior-guide.md) · [Transistor Power Amps & Speakers](transistor-amp-speaker-power-junior-guide.md) · [Transistor vs. Tube Audio](transistor-vs-tube-audio-junior-guide.md) · [Tube Output Transformers (Lab 19)](tube-output-power-transformer-junior-guide.md)

**The back of your loudspeaker says `"8 Ω"`. Then you touch a multimeter to its
terminals and read `6.4 Ω`, look up its datasheet, and see a wild mountain
range climbing to `35 Ω` at `65 Hz` and `60+ Ω` at `20 kHz`!**

What happened to `8 Ω`? Nothing is broken — **a real loudspeaker is an
electro-mechanical motor, not a resistor!** Understanding how to read
**Impedance `|Z(f)|`**, **Phase `∠Z(f)`**, **Acoustic Frequency Response
(`SPL`)**, **Sensitivity (`dB/W/m`)**, **Zobel networks**, and **2-Way
Crossovers** lets you match speakers to tube or transistor amplifiers, build
accurate SPICE speaker models, and spot hard-to-drive speakers in 10 seconds.

> **Sweep a real speaker live!** Open the offline
> [Speaker Impedance, Phase & SPL Workbench](../interactive/speaker-impedance-plots-lab.html)
> to switch between **Sealed** and **Ported Bass-Reflex (double-hump!)**
> cabinets, toggle an exact **Zobel network (`C_z = L_e / R_e²`)** to flatten
> treble rise, design a **`2.5 kHz` 2-way crossover**, and test how sensitivity
> & phase angle (`EPDR`) stress your amplifier!

---

## 1. Anatomy of an "`8 Ω`" Loudspeaker: The 5-Part SPICE Equivalent Circuit

Inside a moving-coil woofer sits a coil of copper wire glued to a paper/poly
cone, suspended by a springy spider and surround inside a strong magnet. In
SPICE, all of that mechanical physics collapses into **just 5 electrical parts**
(the **Thiele-Small** equivalent circuit):

| SPICE Part | Typical `8 Ω` Woofer Value | Physical Meaning | What It Does to `Z(f)` |
| --- | :---: | --- | --- |
| **`R_e`** | **`6.4 Ω`** *(~`3.2 Ω` for `4 Ω`)* | Copper voice-coil DC resistance | Sets the floor at `0 Hz` (what your multimeter reads!) |
| **`L_e`** *(or `L_vc`)* | **`0.4 – 1.2 mH`** | Voice-coil magnetic inductance | Makes `|Z(f)|` climb steeply above `1 kHz` (`X_L = 2π f L_e`) |
| **`C_es`** | `~330 µF` | Moving **mass** (`M_ms`) of cone + air | Together with `L_es`, creates the bass resonance peak `f_s`! |
| **`L_es`** | `~18 mH` | Spring **compliance** (`C_ms`) of surround | `f_s = 1 / (2π √(L_es · C_es)) ≈ 65 Hz` |
| **`R_es`** | `~24 Ω` | Mechanical friction / suspension damping | Caps the height of the `f_s` impedance mountain (`Z_peak = R_e + R_es`) |

![Schematic showing the 5-part Thiele-Small electrical equivalent circuit of a real moving-coil woofer, a Zobel impedance-flattening network, a 2-way passive crossover, and series-parallel cabinet wiring.](../figures/speaker-equivalent-circuit-diagram.svg)

### The 1-Line SPICE Trick to Measure Any `Z(f)` Directly in Ohms!

How do you plot complex impedance **`Z(f) = V / I`** in SPICE without writing
division formulas? **Drive the speaker with a `1 A` AC current source
(`I1 0 spk DC 0 AC 1`)!** By Ohm's law:
```text
V(spk)  =  I × Z(f)  =  (1 A) × Z(f)  =  Z(f)
```
- **`VM(spk)`** reads **`|Z(f)|`** directly in **Ohms (`Ω`)**!
- **`VP(spk)`** reads electrical **Phase `∠Z(f)`** directly in radians/degrees!

---

## 2. How to Read a Real Impedance (`|Z(f)|`) & Phase (`∠Z(f)`) Plot

Scan any speaker datasheet's impedance sweep from left (`20 Hz`) to right
(`20 kHz`) and look for **five classic landmarks**:

1. **DC Resistance (`R_e`):** Always **`~75–80%`** of the nominal rating
   (`6.0–6.8 Ω` for an `8 Ω` speaker, `3.0–3.5 Ω` for a `4 Ω` speaker).
2. **Sealed-Box Resonance Peak (`f_s` / `f_c`, `40–85 Hz`):** At resonance, the
   cone bounces effortlessly, generating huge back-EMF that opposes amplifier
   current — so impedance shoots up to **`25–50 Ω`** while electrical phase
   flips sharply from **`+45°` inductive → `0°` right at the peak → `−45°`
   capacitive**!
3. **Ported (Bass-Reflex) Double-Hump (`f_L`, `f_B`, `f_H`):** Cutting a tuned
   air vent/port into the cabinet adds a second resonant mass (the air plug in
   the tube!). That splits the single `f_s` mountain into **two peaks** (`f_L`
   below and `f_H` above) with a deep **saddle valley right at the port tuning
   frequency `f_B`** (`~45–55 Hz`), where the port air does all the acoustic
   work while the woofer cone sits nearly still!
4. **Minimum Impedance (`Z_min`, `150–400 Hz`):** Right above resonance sits
   the lowest valley (`~6.5–8.0 Ω` on an `8 Ω` speaker) — this is the number
   that defines the speaker's "nominal" rating (IEC rule: `Z_min ≥ 0.8 ×
   Z_nom`).
5. **Voice-Coil Inductance Climb (`> 1 kHz`):** Above `1 kHz`, inductive
   reactance `X_L = 2π f L_e` takes over, driving `|Z|` up to **`20–75 Ω`**
   at `20 kHz` with phase climbing toward **`+70° – +80°`**!

![Log-frequency speaker impedance magnitude comparing sealed box, ported bass-reflex double-hump, and Zobel-flattened woofer on the left, alongside electrical phase angle on the right.](../figures/speaker-impedance-phase-plot.svg)

### Why Phase Angle Matters: `EPDR` (The Hidden Amp Killer!)

Look at the right panel above right after the bass peak (`~80–120 Hz`):
impedance magnitude `|Z|` is falling back toward `8–10 Ω` **at the exact same
frequency where electrical phase hits `−45°`!**

Because voltage and current are out of phase, a Class AB transistor conducts
heavy speaker current *while* dropping large voltage across itself! Audio
engineers measure this extra thermal stress as **`EPDR` (Equivalent Peak
Dissipation Resistance)**: an "`8 Ω`" speaker with a `5.5 Ω` dip at `−45°`
phase heats up a transistor amp as hard as a **`~3 Ω` pure resistor**!

---

## 3. Reading Acoustic Frequency Response (`SPL`), Roll-Off & Sensitivity

While `Z(f)` tells you how the speaker looks **electrically** to the amplifier,
the **Frequency Response (`SPL` in `dB` vs. `log f`)** tells you what reaches
your **ears**:

1. **Usable Bandwidth (`±3 dB` Window):** A spec like **`52 Hz – 20 kHz
   (±3 dB)`** means acoustic output stays within `±3 dB` across that span
   (`−3 dB` = half acoustic power, the standard cutoff definition).
2. **Sealed (`−12 dB/oct`) vs. Ported (`−24 dB/oct`) Bass Roll-Off:**
   - **Sealed box:** Acts like a 2nd-order high-pass filter — rolls off gently
     at **`−12 dB/octave`** below `f_c`, giving tight, punchy transient bass
     and natural cone protection against sub-bass over-excursion!
   - **Ported (Bass-Reflex) box:** Uses port air resonance to extend bass lower
     (`~1/2` octave deeper!), then plunges steeply at **`−24 dB/octave`**
     below `f_B` (4th-order).
3. **Why a `12"` Guitar Speaker Rolls Off at `~5 kHz` (While HiFi Goes to `20 kHz`):**
   A big `12"` guitar cone gets too heavy to follow `10 kHz` vibrations —
   creating a natural **presence bump around `2–3 kHz`** followed by a steep
   drop past **`5 kHz`**. That natural mechanical low-pass filter is what melts
   harsh `8–15 kHz` guitar overdrive fizz into creamy rock tone! HiFi speakers
   add a tiny, featherweight **`1"` dome tweeter** + a **2-way crossover** to
   stay flat all the way to `20 kHz`.
4. **Sensitivity (`dB @ 1 W / 1 m`) — The Most Underrated Spec in Audio!**
   Because decibels are logarithmic, every **`+3 dB`** of speaker sensitivity
   equals **doubling your amplifier's wattage**:
   - `87 dB/W/m` compact bookshelf on **`80 W`** = `106 dB`
   - `93 dB/W/m` efficient floorstander on **`20 W`** = `106 dB`
   - `99 dB/W/m` horn / guitar cab on **`5 W`** = `106 dB`!
   That is why low-wattage `5–10 W` tube amps (`EL84`, `300B`) sound shockingly
   loud through `96–100 dB` speakers!

![Acoustic SPL frequency response comparing sealed 12 dB/oct, ported 24 dB/oct, and 12-inch guitar cabinet roll-off on the left, and a 2.5 kHz 2-way passive crossover sum on the right.](../figures/speaker-spl-crossover-plot.svg)

---

## 4. Taming `Z(f)` With Zobel Networks & 2-Way Crossovers

### The Zobel Impedance-Flattening Network (`R_z + C_z`)

A passive 2-way low-pass crossover (`L_lp`) calculates its cutoff frequency
assuming the woofer is a flat `8 Ω` resistor. In reality, at `2.5 kHz`, a
woofer's voice-coil inductance `L_e` might already lift its impedance to
`12–18 Ω` — shifting the crossover frequency wildly upward and causing a peaky,
honky splice!

Putting a **Zobel (Boucherot) network** across the woofer terminals cancels
`L_e` mathematically! Choose:

```text
R_z  =  R_e          and          C_z  =  L_e / R_e²
```

For our `R_e = 6.4 Ω`, `L_e = 0.6 mH` woofer: `R_z = 6.4 Ω` and `C_z = 0.6 mH ÷
6.4² = 14.65 µF`. Above `500 Hz`, the woofer + Zobel combination becomes a
**razor-flat `6.4 Ω` pure resistor (`∠Z ≈ 0°`) all the way past `20 kHz`**!

### 2-Way Passive Crossover (`2.5 kHz` Example)

- **Woofer Low-Pass (`L_lp` in series, optional shunt `C_lp`):** Passes bass
  straight through (`X_L ≈ 0 Ω` at DC) while blocking treble (`> 2.5 kHz`).
- **Tweeter High-Pass (`C_hp` in series, optional shunt `L_hp`):** Passes crisp
  treble (`> 2.5 kHz`) while **blocking high-power bass** that would destroy a
  delicate `1"` tweeter coil in seconds!
- **Polarity Trick on 2nd-Order (`12 dB/oct`) Crossovers:** A 2nd-order low-pass
  shifts phase `−90°` at `f_x` while a 2nd-order high-pass shifts `+90°`
  (`180°` total difference → deep null!). Wiring the **tweeter with inverted
  polarity (`+` and `−` swapped)** flips `180°` back to `0°`, producing the
  razor-flat **`0 dB` Linkwitz-Riley sum** in the plot above!

---

## 5. Guided Exercises in the Interactive Speaker Lab

Open [speaker-impedance-plots-lab.html](../interactive/speaker-impedance-plots-lab.html)
and click through all five guided stories:

1. **Anatomy of an `8 Ω` Woofer (`Story 1`):** Inspect `R_e = 6.4 Ω`, the
   `65 Hz` resonance peak (`30.4 Ω`), the `±48°` phase S-curve, and the treble
   `L_e` climb past `75 Ω`!
2. **Sealed vs. Ported Double-Hump (`Story 2`):** Switch enclosure mode to
   **Ported Bass-Reflex** and watch the single `65 Hz` peak split into twin
   peaks around the `55 Hz` port-tuning saddle valley!
3. **Zobel Treble Flattening (`Story 3`):** Toggle **Zobel Network ON**
   (`6.4 Ω + 14.7 µF`) — watch `|Z(20 kHz)|` drop from `75 Ω` straight down to
   a laser-flat **`6.4 Ω`** and treble phase snap from `+85°` to **`0°`**!
4. **`2.5 kHz` 2-Way Crossover (`Story 4`):** Switch to **2-Way Crossover**
   mode and toggle tweeter polarity — watch an ugly `−20 dB` cancellation notch
   at `2.5 kHz` snap flat to `0.0 dB`!
5. **Sensitivity & Amp-Power Matching (`Story 5`):** Sweep speaker sensitivity
   from `85` to `99 dB/W/m` and see the exact amplifier watts needed to hit
   `105 dB` SPL!

---

## 6. Run All Three Speaker Circuits in SPICE & C#

Every netlist below uses **pure standard SPICE** (core `SpiceSharp-Parser`, no
extra packages needed) and is verified automatically in the repository test
suite.

### A. Sealed `8 Ω` Woofer `|Z(f)|` & Phase Sweep + Exact Zobel Flattening (`.AC` with `1 A` Source)

Drives two identical `8 Ω` woofers (`R_e = 6.4 Ω`, `L_e = 0.6 mH`, `f_s = 65 Hz`)
with `1 A` AC current sources so `VM(node)` reads `|Z(f)|` directly in Ohms:
`spk_raw` has no Zobel, while `spk_zob` adds `R_z = 6.4 Ω + C_z = 14.65 µF`:

```spice
Real 8-Ohm Sealed Woofer Impedance Z(f) & Exact Zobel Flattening (1 A AC Test)
* Driving with 1 A AC means VM(node) = |Z(f)| in Ohms directly!

* --- 1. Bare 8-Ohm Woofer (Re=6.4, Le=0.6mH, Resonance fs=65.3 Hz) ---
I_RAW 0 spk_raw DC 0 AC 1
RE_R  spk_raw n1_r 6.4
LE_R  n1_r    n2_r 0.6m
RES_R n2_r    0    24
LES_R n2_r    0    18m
CES_R n2_r    0    330u

* --- 2. Same Woofer + Exact Zobel Network (Rz = Re = 6.4 Ohm, Cz = Le/Re^2 = 14.65 uF) ---
I_ZOB 0 spk_zob DC 0 AC 1
RZ    spk_zob z_mid 6.4
CZ    z_mid   0     14.65u
RE_Z  spk_zob n1_z  6.4
LE_Z  n1_z    n2_z  0.6m
RES_Z n2_z    0     24
LES_Z n2_z    0     18m
CES_Z n2_z    0     330u

.AC DEC 50 20 20k
.MEAS AC z_peak_65  FIND VM(spk_raw) AT=65
.MEAS AC z_mid_300  FIND VM(spk_raw) AT=300
.MEAS AC z_raw_20k  FIND VM(spk_raw) AT=20k
.MEAS AC z_zob_20k  FIND VM(spk_zob) AT=20k
.END
```

Check the exact simulated Ohms:
- `z_peak_65 = 30.08 Ω` (mechanical resonance mountain at `65 Hz`!)
- `z_mid_300 = 6.54 Ω` (`Z_min` nominal dip!)
- `z_raw_20k = 75.65 Ω` (steep `L_e` inductive treble climb!)
- `z_zob_20k = 6.40 Ω` (**Zobel flattens `20 kHz` straight down to `R_e`!**)

### B. Ported Bass-Reflex Cabinet Double-Hump `Z(f)` Sweep (`.AC`)

Models a bass-reflex enclosure with twin resonant impedance peaks (`~34 Hz` and
`~88 Hz`) framing a deep tuning saddle valley right at the port frequency
`f_B ≈ 55 Hz`:

```spice
Ported Bass-Reflex Speaker Double-Hump Impedance Sweep (f_B = 55 Hz Saddle)
I_PORT 0 spk_p DC 0 AC 1
RE_P   spk_p n1 6.4
LE_P   n1    n2 0.6m

* Lower box/port resonance peak (~34 Hz)
RM1 n2 n3 22
LM1 n2 n3 28m
CM1 n2 n3 780u

* Upper driver/box resonance peak (~88 Hz)
RM2 n3 0 26
LM2 n3 0 13m
CM2 n3 0 250u

.AC DEC 50 20 500
.MEAS AC z_peak_low  FIND VM(spk_p) AT=34
.MEAS AC z_saddle_fb FIND VM(spk_p) AT=55
.MEAS AC z_peak_high FIND VM(spk_p) AT=88
.END
```

Notice the iconic bass-reflex signature: `z_peak_low = 28.64 Ω` at `34 Hz`,
plunging into the port-tuning saddle `z_saddle_fb = 9.96 Ω` at `55 Hz`, then
climbing right back up to `z_peak_high = 32.52 Ω` at `88 Hz`!

### C. 2-Way Passive Crossover (`2.5 kHz`) With Zobel-Compensated Woofer & Tweeter (`.AC`)

Splits a `1 V` amplifier signal at `2.5 kHz` into a Zobel-flattened `6.4 Ω`
woofer (`L_lp = 0.81 mH`, `C_lp = 4.97 µF` — 2nd-order Linkwitz-Riley!) and a
`6.4 Ω` tweeter (`C_hp = 4.97 µF`, `L_hp = 0.81 mH`):

```spice
2-Way Passive Linkwitz-Riley Crossover (2.5 kHz, Zobel-Flattened Woofer + Tweeter)
VAMP amp_in 0 DC 0 AC 1

* --- Woofer 2nd-Order Low-Pass (fc = 2.5 kHz, R = 6.4 Ohm -> L = R/(pi*fc) = 0.815 mH, C = 1/(4*pi*fc*R) = 4.97 uF) ---
L_LP amp_in woof 0.815m
C_LP woof   0    4.97u
* Real woofer voice coil (Re=6.4, Le=0.6mH) flattened by exact Zobel (6.4 Ohm + 14.65 uF)!
RZ_W woof   zw_m 6.4
CZ_W zw_m   0    14.65u
RE_W woof   lw_m 6.4
LE_W lw_m   0    0.6m

* --- Tweeter 2nd-Order High-Pass (fc = 2.5 kHz -> blocks dangerous bass!) ---
C_HP amp_in twt  4.97u
L_HP twt    0    0.815m
RTWT twt    0    6.4

.AC DEC 40 50 20k
.MEAS AC woof_200hz FIND VM(woof) AT=200
.MEAS AC woof_2500  FIND VM(woof) AT=2500
.MEAS AC woof_10k   FIND VM(woof) AT=10k
.MEAS AC twt_200hz  FIND VM(twt)  AT=200
.MEAS AC twt_2500   FIND VM(twt)  AT=2500
.MEAS AC twt_10k    FIND VM(twt)  AT=10k
.END
```

Check the splice: at `200 Hz` the woofer carries `~0.99 V` while the tweeter
blocks bass down to **`~0.006 V` (`−44 dB`!)**; at `2.5 kHz` **both drivers
meet right at `~0.50 V` (`−6.0 dB` Linkwitz-Riley crossover point!)**; and at
`10 kHz` the tweeter carries `~0.94 V` while the woofer rolls off to
`~0.06 V` (`−24 dB`)!

### C# Quickstart: Sweep Speaker Impedance & Verify Zobel Flattening in 20 Lines

```csharp
using System;
using System.Linq;
using SpiceSharpParser;

const string netlist = """
    Zobel Flattening Quick Check
    I_RAW 0 spk_raw DC 0 AC 1
    RE_R spk_raw n1r 6.4
    LE_R n1r n2r 0.6m
    RES_R n2r 0 24
    LES_R n2r 0 18m
    CES_R n2r 0 330u
    I_ZOB 0 spk_zob DC 0 AC 1
    RZ spk_zob zm 6.4
    CZ zm 0 14.65u
    RE_Z spk_zob n1z 6.4
    LE_Z n1z n2z 0.6m
    RES_Z n2z 0 24
    LES_Z n2z 0 18m
    CES_Z n2z 0 330u
    .AC DEC 40 20 20k
    .MEAS AC z_raw_20k FIND VM(spk_raw) AT=20k
    .MEAS AC z_zob_20k FIND VM(spk_zob) AT=20k
    .END
    """;

var result = SpiceCompiler.CompileText(netlist);
foreach (var sim in result.Model.Simulations)
    sim.Execute(result.Model.Circuit);

Console.WriteLine($"20 kHz |Z|: Bare Woofer = {result.Model.Measurements["z_raw_20k"].Single().Value:F2} Ω | With Zobel = {result.Model.Measurements["z_zob_20k"].Single().Value:F2} Ω");
```

---

## 7. Quick Junior FAQ

- **Why does my multimeter read `6.3 Ω` on a brand-new "`8 Ω`" speaker?**
  A multimeter only measures **DC (`0 Hz`) copper wire resistance (`R_e`)**,
  which is normally `75–80%` of the rated nominal AC impedance (`~6.0–6.6 Ω`
  for `8 Ω` speakers, `~3.0–3.5 Ω` for `4 Ω` speakers). A `6.3 Ω` reading means
  your voice coil is 100% healthy!
- **What happens if I wire two `8 Ω` speakers in parallel to one amp channel?**
  `8 Ω || 8 Ω = 4 Ω`. On a **transistor amp**, current draw and heat double
  (make sure the amp is rated for `4 Ω`!). On a **tube amp**, move the speaker
  cable to the **`4 Ω` OPT tap**!
- **Does a speaker's `65 Hz` impedance peak mean the speaker gets louder at `65 Hz`?**
  On a stiff **transistor amp (`DF > 100`)**, **NO!** The high impedance simply
  draws *less* current from the amp while voltage stays constant — mechanical
  resonance actually cancels back-EMF so acoustic SPL stays flat! On a high-`Z`
  **tube amp (`DF ≈ 3`)**, the impedance peak *does* lift voltage slightly
  (`+1.5` to `+2.5 dB`), adding warm bass emphasis.
- **Why do crossover capacitors have to be NON-POLARIZED (bipolar or film)?**
  Audio music swings both **positive and negative (`±20 V`)** across the
  crossover capacitor! A normal polarized electrolytic cap wired in series with
  a tweeter will reverse-bias on every negative half-cycle, distort heavily, and
  eventually overheat or burst. Always use **polypropylene film caps** (or
  **non-polarized bipolar audio electrolytics** for large `> 22 µF` values).
