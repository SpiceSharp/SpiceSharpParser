# Lab 11 Guide: Vinyl Phono Preamp & RIAA Equalization (`3180 / 318 / 75 µs`)

[Open Interactive Lab 11](../interactive/tube-riaa-phono-lab.html) · [All 18 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 10 Guide](tube-soa-dissipation-junior-guide.md) · [Lab 12: Real-Time `.TRAN` →](tube-realtime-tran-junior-guide.md)

**Plug a vinyl turntable directly into a normal HiFi "AUX / Line" input and two
terrible things happen at once: first it's almost completely silent (`5 mV`
instead of `1000 mV`!), and second, when you crank the volume all the way up,
it sounds razor-thin, tinny, and screechy with ZERO bass!**

Why? Because **vinyl grooves are physically impossible to cut flat!** Every
vinyl record ever pressed since 1954 deliberately shrinks bass by **`−20 dB`**
and boosts treble by **`+20 dB`** using a worldwide standard called the **RIAA
curve** — and a tube **Phono Preamp** uses two `ECC83` gain stages plus a
famous 4-part RC filter to mirror that curve right back to **dead-flat `0.0 dB`
HiFi music!**

> **Play while you read!** Open the offline
> [Lab 11 Interactive Animation](../interactive/tube-riaa-phono-lab.html) to
> watch the spinning vinyl groove turn flat music into the RIAA curve, click
> **Bypass RIAA** to hear why a raw turntable sounds tinny, and detune `T1 /
> T2 / T3` to see how even a small capacitor drift tilts your sound!

---

## 1. The Tiny-Groove Analogy (Why Vinyl Has to Cheat!)

Think of a microscopic diamond needle riding inside a tiny plastic canyon:
1. **The Bass Problem (`20 – 100 Hz`):** Deep bass notes have HUGE physical
   wiggles! If you cut full-volume bass into a record, each groove would swing
   so wide that a 12-inch LP could only hold **3 minutes of music** — AND the
   needle would literally jump right out of the groove!
   - **Solution at the record factory:** Shrink bass by **`−20 dB`** (`10×`
     narrower groove!) during cutting.
2. **The Treble Problem (`2 – 20 kHz`):** Tiny plastic dust and surface friction
   create constant high-frequency hiss/crackle.
   - **Solution at the record factory:** Boost treble by **`+20 dB`** (`10×`
     louder!) while cutting the master disc. When your phono preamp turns
     treble back **down** by `−20 dB` on playback, **the vinyl surface hiss gets
     turned down by `−20 dB` along with it!** (Genius noise reduction from 1954!)

![Lab 11 plot showing vinyl recording cut, ECC83 RIAA playback mirror curve, and dead-flat 0 dB combined output on the left, plus RIAA accuracy errors when bass or treble capacitors drift on the right.](../figures/tube-lab-riaa-phono-plot.svg)

![Lab 11 schematic of a dual-ECC83 vinyl phono preamp with a 47 kOhm cartridge input and passive 3180/318/75 us RIAA equalization network.](../figures/tube-lab-riaa-phono-diagram.svg)

---

## 2. The Three Magic RIAA Numbers (`3180 / 318 / 75 µs`)

You don't need complicated math to understand the entire RIAA standard — it is
built from just **three RC time constants (`τ = R × C`)** that set **three
corner frequencies (`f = 1 ÷ (2π × τ)`)**:

| RIAA Constant | Time Constant (`τ`) | Corner Frequency (`f`) | What it does during **Playback** |
| --- | ---: | ---: | --- |
| **`T1` (Bass Pole)** | **`3180 µs`** | **`50.05 Hz`** | Levels off the `+20 dB` deep bass boost below `50 Hz` so sub-sonic rumble doesn't explode. |
| **`T2` (Mid Zero)** | **`318 µs`** | **`500.5 Hz`** | Creates a gentle flat shelf through the middle vocal octave (`500 Hz – 2.1 kHz`). |
| **`T3` (Treble Pole)** | **`75 µs`** | **`2122 Hz`** | Smoothly rolls treble back down by `−20 dB` up to `20 kHz` — scrubbing out record hiss! |

Multiply the vinyl recording curve by the playback RIAA curve:

```text
Vinyl Cut (dB)  +  Phono Preamp RIAA (dB)  =  0.0 dB Dead-Flat Music!
```

And at `1 kHz` (the reference `0 dB` point), a typical Moving-Magnet (MM) phono
preamp provides **`~40 dB` (`100×`) of gain** so a `5 mV` cartridge becomes a
strong **`0.5 V`** line-level signal ready for your main amplifier!

---

![Log-frequency RIAA mirror diagram showing how the vinyl lathe cutting curve and the complementary tube phono playback curve sum to a flat 0 dB audio response from 20 Hz to 20 kHz.](../figures/tube-lab-riaa-eq-curve-diagram.svg)

## 3. Classic Dual-`ECC83` Passive RIAA Architecture

Why do audiophiles love a **two-stage `ECC83` passive RIAA preamp**? Look how
cleanly it ties together everything you learned in Labs 1–10:

```text
5 mV Cartridge (47 kΩ load)
   → ECC83 Stage #1 (+35 dB raw gain, Lab 1 self-bias!)
   → 4-Part Passive RIAA RC Filter (R1, R2, C1, C2 — drops ~20 dB at 1 kHz!)
   → ECC83 Stage #2 (+28 dB recovery gain → ~40–43 dB total at 1 kHz!)
   → 0.5 V Line Output (into your HiFi Volume Pot from Lab 9!)
```

- **Why TWO `ECC83` stages?** Because the passive RIAA filter throws away
  `~20 dB` (`10×`) of gain at `1 kHz` in order to leave `+20 dB` of headroom
  for boosting `20 Hz` bass! Stage 1 supplies `+35 dB`, the RIAA filter loses
  `−20 dB` at `1 kHz` (`0 dB` at `20 Hz`), and Stage 2 adds `+28 dB` back →
  landing right around **`+40 to +43 dB`** at `1 kHz` (`+60 dB` at `20 Hz`!).
- **Why `±1%` precision capacitors & resistors matter:** Look at Panel 2 of the
  plot above! Using sloppy `±20%` ceramic caps can bend bass or treble off by
  `2–4 dB`, completely changing the tonal balance of every record you own.
  Audiophile phono preamps use `±1%` metal-film resistors and `±1–2%`
  polypropylene/polystyrene capacitors to stay inside **`±0.2 dB`** from
  `20 Hz` to `20 kHz`!

---

## 4. Guided Exercises in Interactive Lab 11

Open [tube-riaa-phono-lab.html](../interactive/tube-riaa-phono-lab.html) and
run all four experiments:

1. **Exact RIAA Match (`Story 1`):** Notice the orange Vinyl Cut curve and teal
   RIAA Preamp curve form a perfect X crossing right at `1 kHz` — and their sum
   (thick navy line) stays razor-flat at **`±0.0 dB`**!
2. **No RIAA Preamp (`Story 2`):** Check **Bypass RIAA EQ** (simulating
   plugging a turntable straight into a normal Line input!). Watch the navy
   combined output drop **`−20 dB` in the bass** and spike **`+20 dB` in the
   treble** — instant tinny megaphone sound!
3. **Wrong Bass Cap (`Story 3`):** Push `T1` up by `+50%` (`4770 µs`). Watch
   the navy playback line hump up **`+2.9 dB`** at `20 Hz` — boomy, muddy vinyl
   bass!
4. **Wrong Treble Cap (`Story 4`):** Double `T3` from `75 µs` → `150 µs`. Watch
   highs drop **`−4.1 dB` at `20 kHz`** (and notice the whole curve tilts by
   `6 dB` from bass to treble!) — dull, lifeless cymbals!

---

## 5. Run It Yourself in SPICE (Verify Exact Passive RIAA Transfer in `.AC`!)

Run this compact SpiceSharpParser netlist to measure your passive RIAA filter's
exact `dB` gain at `20 Hz`, `1 kHz`, and `20 kHz` — and check whether it hits
the official **`+19.3 dB` (`20 Hz`) / `0.0 dB` (`1 kHz`) / `−19.6 dB` (`20 kHz`)**
RIAA targets!

```spice
Passive RIAA network driven by ECC83 Stage 1 (R_out ~ 38 kOhm included in R1!)
.INCLUDE "standard-analog.lib"

* Stage 1: ECC83 phono input stage (47 kOhm standard MM cartridge load!)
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
C2 r_out 0 3.3n        ; Sets 75 us treble roll-off!
RLOAD r_out 0 1Meg     ; Stage 2 ECC83 grid-leak resistor

.AC DEC 25 20 20k
.PRINT AC VDB(r_out)
.END
```

---

## 6. Quick Junior FAQ

- **What is the difference between a `MM` (Moving Magnet) and `MC` (Moving Coil) phono cartridge?**
  - **MM (`~3 – 6 mV`, `47 kΩ` load):** Standard hi-fi cartridge — needs
    `~40 dB` gain (two `ECC83` stages handle this easily!).
  - **MC (`~0.2 – 0.5 mV`, `100 Ω` load):** Ultra-low output audiophile
    cartridge — `10×` quieter than MM! Needs an extra **`1:10` step-up
    transformer** (or an ultra-quiet `JFET`/triode head amp) in front of the
    `ECC83` phono stage so tube hiss doesn't drown out the music.
- **Why does my vinyl phono preamp need a `47 kΩ` input resistor instead of `1 MΩ`?**
  Moving-Magnet cartridges are tiny electromagnetic coils with huge inductance
  (`~500 mH`). Every MM cartridge manufacturer tunes its stylus + coil resonance
  to sound flat specifically when loaded by **`47 kΩ` in parallel with
  `100–250 pF`** (tonearm cable + `ECC83` Miller capacitance)!
- **Congratulations — you finished all 11 core analog vacuum-tube labs!**
  Continue into **Labs 12–18** starting with
  [Lab 12: Real-Time `.TRAN` & `FIXEDTRAP`](tube-realtime-tran-junior-guide.md)
  to learn how real-time `48–192 kHz` SPICE audio, native Koren stamps,
  blocking bloom, Schur MNA reduction, Ultra-Linear/SRPP, and SLO/Dumble
  voicing work — or head back to the
  [18 Junior Labs Hub](tube-circuits-junior-labs.md) and our full-amp
  [EL34 Push-Pull HiFi Amplifier Cookbook](../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md)!
