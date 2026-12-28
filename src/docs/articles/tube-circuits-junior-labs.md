# Nineteen Hands-On Junior Vacuum-Tube & Real-Time SPICE Labs

[Koren Beginner Guide](koren-tube-model-guide.md) · [How Triodes Work](triode-junior-guide.md) · [How Pentodes Work](pentode-junior-guide.md) · [Hear Your Tubes (`.WAVE` & Live WASAPI)](tube-audio-wave-lab.md) · [17 Under-the-Hood Solver Labs](spicesharp-under-the-hood-junior-labs.md)

Once you know how a single triode or pentode works, **Labs 1–11** explain the
classic analog building blocks inside every real HiFi amp, guitar amp, and vinyl
phono preamp — and **Labs 12–19** pull back the curtain on **how real-time
48–192 kHz SPICE `.TRAN` audio, Newton-Raphson native tube stamps, blocking
distortion bloom, oversampling, Schur matrix reduction, Ultra-Linear / SRPP
stages, SLO cold-clippers / Dumble Miller snubbers, and real-world Output &
Power Transformer iron work under the hood!**

![Master block map showing how all 19 junior tube labs fit together across the analog audio path, iron power supply, and real-time SPICE audio engine.](../figures/tube-amp-master-map-diagram.svg)

| Lab | Big Beginner Question | Full Junior Guide | Interactive Offline Lab |
| --- | --- | --- | --- |
| **Lab 1: Self-Bias & `CK`** | *"Where did the negative grid battery go in real amps?"* | [Read Lab 1 Guide](tube-self-bias-junior-guide.md) | [Open Lab 1 →](../interactive/tube-self-bias-lab.html) |
| **Lab 2: Push-Pull & Class AB** | *"Why do big amps pair two tubes — and how does `H2` vanish?"* | [Read Lab 2 Guide](tube-push-pull-junior-guide.md) | [Open Lab 2 →](../interactive/tube-push-pull-lab.html) |
| **Lab 3: Output Transformer** | *"Why can't I plug an 8 Ω speaker straight to a tube plate?"* | [Read Lab 3 Guide](tube-transformer-junior-guide.md) | [Open Lab 3 →](../interactive/tube-transformer-lab.html) |
| **Lab 4: Overdrive & Tone Stack** | *"How do guitar tubes clip and why do tone knobs scoop mids?"* | [Read Lab 4 Guide](tube-guitar-overdrive-junior-guide.md) | [Open Lab 4 →](../interactive/tube-guitar-overdrive-lab.html) |
| **Lab 5: Coupling & Bandwidth** | *"How do two stages connect without `+172 V` frying Stage 2?"* | [Read Lab 5 Guide](tube-coupling-bandwidth-junior-guide.md) | [Open Lab 5 →](../interactive/tube-coupling-bandwidth-lab.html) |
| **Lab 6: Negative Feedback & Presence** | *"How does one resistor cut THD 4×, tighten bass, and make Presence?"* | [Read Lab 6 Guide](tube-nfb-damping-junior-guide.md) | [Open Lab 6 →](../interactive/tube-nfb-damping-lab.html) |
| **Lab 7: Phase Splitters (LTP / Cathodyne)** | *"How do push-pull amps split 1 signal into 2 mirror-image waves?"* | [Read Lab 7 Guide](tube-phase-splitter-junior-guide.md) | [Open Lab 7 →](../interactive/tube-phase-splitter-lab.html) |
| **Lab 8: Power Supply & Rectifier Sag** | *"Why isn't real B+ a battery — what causes 120 Hz hum and blues sag?"* | [Read Lab 8 Guide](tube-power-supply-sag-junior-guide.md) | [Open Lab 8 →](../interactive/tube-power-supply-sag-lab.html) |
| **Lab 9: Volume Pots & Bright Caps** | *"Why does halfway volume kill treble — and how does a Bright Cap fix it?"* | [Read Lab 9 Guide](tube-volume-bright-cap-junior-guide.md) | [Open Lab 9 →](../interactive/tube-volume-bright-cap-lab.html) |
| **Lab 10: Safe Operating Area (SOA)** | *"SPICE has no smoke detector — how do I keep from red-plating tubes?"* | [Read Lab 10 Guide](tube-soa-dissipation-junior-guide.md) | [Open Lab 10 →](../interactive/tube-soa-dissipation-lab.html) |
| **Lab 11: Vinyl Phono & RIAA EQ** | *"Why does vinyl sound tinny without a phono preamp (3180 / 318 / 75 µs)?"* | [Read Lab 11 Guide](tube-riaa-phono-junior-guide.md) | [Open Lab 11 →](../interactive/tube-riaa-phono-lab.html) |
| **Lab 12: Real-Time `.TRAN` & `FIXEDTRAP`** | *"How does SPICE solve capacitors 48,000×/sec without calculus or PWL stalls?"* | [Read Lab 12 Guide](tube-realtime-tran-junior-guide.md) | [Open Lab 12 →](../interactive/tube-realtime-tran-lab.html) |
| **Lab 13: Newton-Raphson & Native Koren** | *"How does SPICE solve a nonlinear tube in 3 guesses — and why is native C# 3× faster?"* | [Read Lab 13 Guide](tube-newton-koren-junior-guide.md) | [Open Lab 13 →](../interactive/tube-newton-koren-lab.html) |
| **Lab 14: Blocking Distortion & Bloom** | *"Why does full `.TRAN` bloom on hard guitar strums while static LUTs stay frozen?"* | [Read Lab 14 Guide](tube-blocking-distortion-junior-guide.md) | [Open Lab 14 →](../interactive/tube-blocking-distortion-lab.html) |
| **Lab 15: Oversampling (`2×`/`4×`) & Fizz** | *"If ears stop at 20 kHz, why does `192 kHz` `.TRAN` cure metallic fizz on bends?"* | [Read Lab 15 Guide](tube-aliasing-oversampling-junior-guide.md) | [Open Lab 15 →](../interactive/tube-aliasing-oversampling-lab.html) |
| **Lab 16: Schur-Complement MNA Reduction** | *"How do you shrink a 30-node amp into a `2×2` puzzle with `6 µs` live knob turns?"* | [Read Lab 16 Guide](tube-schur-mna-junior-guide.md) | [Open Lab 16 →](../interactive/tube-schur-mna-lab.html) |
| **Lab 17: `43%` Ultra-Linear & `SRPP` OTL** | *"How does a `43%` tap give pentode W + triode damping, and how does `SRPP` drive headphones?"* | [Read Lab 17 Guide](tube-ultralinear-srpp-junior-guide.md) | [Open Lab 17 →](../interactive/tube-ultralinear-srpp-lab.html) |
| **Lab 18: Cold-Clippers & Pre-EQ (`SLO`/`Dumble`)** | *"Why does a `39 kΩ` cathode tighten metal gain, and how does a `22–180 pF` Miller snubber melt fizz?"* | [Read Lab 18 Guide](tube-cold-clipper-pre-eq-junior-guide.md) | [Open Lab 18 →](../interactive/tube-cold-clipper-pre-eq-lab.html) |
| **Lab 19: Output & Power Transformers** | *"Why do real OPTs limit bass/treble and need air gaps — and why does a `30 W` amp need a `~195 VA` PT?"* | [Read Lab 19 Guide](tube-output-power-transformer-junior-guide.md) | [Open Lab 19 →](../interactive/tube-output-power-transformer-lab.html) |

---

## Lab 1: Self-Bias & Cathode Bypass Capacitor (`RK` & `CK`)

> **Deep dive & live lab:** Read the full
> [Lab 1 Junior Guide](tube-self-bias-junior-guide.md) (step-stool analogy,
> 10-second `RK`/`CK` rules, C# quickstart & FAQ) or open
> [tube-self-bias-lab.html](../interactive/tube-self-bias-lab.html).

Real tube amplifiers almost never include a separate negative grid battery.
Instead, they tie **Grid `G` to `0 V`** through a large resistor (`1 MΩ`) and
put a small resistor **`RK` (`1.5 kΩ`)** under **Cathode `K`**. As tube current
flows through `RK`, Ohm's law automatically lifts `K` to **`+1.32 V`**, making
`Vgk = 0 − 1.32 = −1.32 V` for free!

Adding a **Cathode Bypass Capacitor `CK`** across `RK` creates an AC shortcut:
- **`CK` connected (`22 µF`):** Full voltage gain (`~61×`) all the way down to
  20 Hz.
- **`CK` small (`1 µF`):** Creates a bass shelf (guitar amps use `0.68–2.2 µF`
  on purpose to tighten muddy lows!).
- **`CK` removed (unbypassed):** Cathode `K` wiggles up and down in phase with
  the input signal — creating **local negative feedback** that halves gain
  (`~32×`) while slashing `H2` distortion dramatically!

![Lab 1 self-bias plot comparing CK = 22 uF, CK = 1 uF bass shelf, and unbypassed RK frequency response on the left, and the gain versus H2 distortion tradeoff on the right.](../figures/tube-lab-self-bias-plot.svg)

```spice
Self-Biased ECC83 (no negative battery!)
.INCLUDE "standard-analog.lib"
VB b 0 250
RP b p 100k
RG g 0 1MEG
VIN g 0 DC 0 AC 1
RK k 0 1.5k
CK k 0 22u
X1 p g k ECC83
.OP
.AC DEC 20 10 20k
.SAVE V(k) V(p)
.PRINT AC VM(p)
.END
```

---

## Lab 2: Push-Pull & Class A / AB / B (`Twin EL34`)

> **Deep dive & live lab:** Read the full
> [Lab 2 Junior Guide](tube-push-pull-junior-guide.md) (2-line `H2`
> cancellation proof, Class A/AB/B table, C# quickstart & FAQ) or open
> [tube-push-pull-lab.html](../interactive/tube-push-pull-lab.html).

To get `25–100 W` cleanly, power amplifiers pair **two matched tubes** fed with
opposite-phase copies of the music (`+Vin` on Tube A, `−Vin` on Tube B) into a
center-tapped output transformer that outputs their difference **`IA − IB`**:

- **Class A (`−14 V`):** Both tubes stay ON 100% of the time (ultra-clean,
  runs hot).
- **Class AB1 (`−22 V`):** The HiFi & rock sweet spot — both tubes idle gently,
  hand off smoothly near zero, and deliver high efficiency and big power.
- **Cold Class B (`−38 V`):** Both tubes shut completely OFF near zero, carving
  a jagged **crossover notch** right into the center of the wave!
- **Even-harmonic cancellation magic:** Because both tubes distort identically
  in opposite directions, subtracting `IA − IB` cancels **`H2` and `H4` down to
  `0.00%`** — unless the two tubes are mismatched! (See the full
  [Push-Pull EL34 HiFi Cookbook](../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md).)

![Lab 2 push-pull plot contrasting smooth Class AB1 against a cold Class B crossover notch on the left, and showing single-tube versus matched push-pull H2/H4 cancellation to 0.00% on the right.](../figures/tube-lab-push-pull-plot.svg)

---

## Lab 3: Output Transformer & Speaker Matching (`Z = N² × 8 Ω`)

> **Deep dive & live lab:** Read the full
> [Lab 3 Junior Guide](tube-transformer-junior-guide.md) (bicycle-gearbox
> analogy, `N²` impedance rules, SPICE `K1` transformer recipe & C# quickstart)
> or open [tube-transformer-lab.html](../interactive/tube-transformer-lab.html).

Vacuum tubes are **high-voltage, low-current** devices (`~250 V`, `~50–100 mA`),
while loudspeakers are **low-voltage, high-current** loads (`8 Ω`). Plug an
`8 Ω` speaker straight to an `EL84` plate (`N = 1`) and the load line stands
almost dead vertical — producing barely **`0.01 W`**!

An **output transformer** with turns ratio **`N`** (primary turns ÷ secondary
turns) steps voltage down by `N` and current up by `N`, which multiplies the
impedance seen by the tube by **`N²`**:

```text
Z_primary  =  N² × R_speaker
Example (EL84):  25.5² × 8 Ω  =  5,202 Ω  (5.2 kΩ!)
```

On an `EL34`, sweeping `Z_primary` also reveals a famous real-world curiosity:
near **`1.45 kΩ`**, knee compression balances cutoff curvature so **2nd-harmonic
`H2` plunges through a sharp null near `0%`!**

![Lab 3 transformer plot showing EL84 load lines for direct 8 ohm, 2 kOhm, and 5.2 kOhm on the left, and EL34 output power and H2 null at 1.45 kOhm versus reflected load on the right.](../figures/tube-lab-transformer-plot.svg)

---

## Lab 4: Guitar Overdrive & Classic Passive Tone Stack

> **Deep dive & live lab:** Read the full
> [Lab 4 Junior Guide](tube-guitar-overdrive-junior-guide.md) (cutoff vs.
> grid-diode clipping, FMV passive tone-stack secrets, C# clamping test & FAQ)
> or open [tube-guitar-overdrive-lab.html](../interactive/tube-guitar-overdrive-lab.html).

Real guitar tube distortion comes from **two completely different clipping
mechanisms** inside `ECC83`:

1. **Bottom half (Cutoff rounding):** As `Vg` swings negative toward cutoff,
   Koren's Softplus curve gently compresses the wave, creating **warm even
   `H2`**.
2. **Top half (Positive-grid diode clipping):** When `Vg` swings above `0 V`,
   `BGRID` (`IG1 * Vgk^1.5`) turns on through the grid stopper resistor
   (`100–220 kΩ`), clamping the positive peak flat and unleashing **crunchy odd
   `H3` & `H5`**!

Between stages sits a **passive RC Tone Stack** (just 3 capacitors and 3 pots).
Because passive parts only subtract signal and share nodes, all three knobs
interact — producing the iconic **`~500 Hz` mid-scoop valley** that defines
Fender and Marshall guitar amps!

![Lab 4 guitar lab plot showing ECC83 clean, blues crunch, and flat grid-diode lead clipping waveforms on the left, and exact Marshall/Fender passive FMV tone-stack curves with the 500 Hz mid-scoop on the right.](../figures/tube-lab-overdrive-tone-plot.svg)

---

## Lab 5: Coupling Capacitor & the `20 Hz – 20 kHz` Audio Window

> **Deep dive & live lab:** Read the full
> [Lab 5 Junior Guide](tube-coupling-bandwidth-junior-guide.md) (rubber-drumhead
> analogy, bass & Miller treble cutoff formulas, C# quickstart & FAQ) or open
> [tube-coupling-bandwidth-lab.html](../interactive/tube-coupling-bandwidth-lab.html).

Stage 1's plate sits way up at **`+172 V DC`**, while Stage 2's grid needs to
sit near **`0 V DC`**. Putting a **Coupling Capacitor `Cc`** in between blocks
the `+172 V` wall completely while passing the AC audio wiggle straight across
to Stage 2's grid-leak resistor `Rg`!

Together, two simple RC corners define your amplifier's usable audio bandwidth:
- **Bass limit (High-pass):** `f_low = 1 / (2π · (R_out1 + Rg) · Cc)` — too
  small a `Cc` (`2 nF`) strips out all deep bass!
- **Treble limit (Low-pass):** `f_high = 1 / (2π · R_drive · Cin_stage2)` —
  combining a large grid stopper (`120 kΩ`) with an `ECC83`'s `99 pF` Miller
  capacitance dulls treble around `10 kHz`, whereas driving a `12BH7A` Cathode
  Follower (`3 pF`) opens bandwidth well past **`150 kHz`**!

![Lab 5 coupling plot showing +172 V DC stripped off by Cc on the left, and the full 2 Hz to 200 kHz audio bandwidth Bode plot comparing HiFi, tiny 2 nF bass loss, and ECC83 Miller treble roll-off on the right.](../figures/tube-lab-coupling-bandwidth-plot.svg)

---

## Lab 6: Global Negative Feedback (NFB), Damping Factor & Presence

> **Deep dive & live lab:** Read the full
> [Lab 6 Junior Guide](tube-nfb-damping-junior-guide.md) (cruise-control
> analogy, Damping Factor, Presence cap, positive-feedback oscillation warning)
> or open [tube-nfb-damping-lab.html](../interactive/tube-nfb-damping-lab.html).

Feeding a small fraction of the speaker output backward through one resistor
(`R_nfb`) trades spare open-loop gain (`40 dB → 28 dB`) to divide distortion
AND output impedance by `4×` — tightening floppy bass cone ringing (`DF: 0.8 →
3.2`)! Shunting the NFB ground leg with a small **Presence capacitor (`C_pres`)**
removes feedback ONLY in the highs to add sparkling guitar presence, while
accidentally reversing the transformer leads turns NFB into howling oscillation!

![Lab 6 plot comparing open-loop, 12 dB flat HiFi negative feedback, and guitar Presence boost on the left, alongside damped versus ringing bass speaker cone motion on the right.](../figures/tube-lab-nfb-damping-plot.svg)

---

## Lab 7: Phase Splitters — Cathodyne vs. Long-Tailed Pair (LTP)

> **Deep dive & live lab:** Read the full
> [Lab 7 Junior Guide](tube-phase-splitter-junior-guide.md) (seesaw analogy,
> Cathodyne `0.0%` auto-balance vs. LTP `~29×` gain, `Rp2` trim trick, C# quickstart)
> or open [tube-phase-splitter-lab.html](../interactive/tube-phase-splitter-lab.html).

Push-pull output tubes need two mirror-image inputs (`+` and `−`) whose sum
stays flat at `0 V`. A **Cathodyne** uses just one triode with equal `56 kΩ`
plate and cathode resistors for automatic `0.0%` balance (`0.97×` gain), while
a **Long-Tailed Pair (LTP)** pairs two triodes over a shared tail resistor
`R_tail` for massive `~29×` drive swing — balanced down to `0.0%` by trimming
`Rp2` slightly larger (`~109 kΩ` vs. `100 kΩ`) or using a huge tail resistor!

![Lab 7 plot showing balanced ±29 V Long-Tailed Pair outputs summing to 0 V on the left, and LTP balance error versus tail resistor for equal versus trimmed plate resistors on the right.](../figures/tube-lab-phase-splitter-plot.svg)

---

## Lab 8: Power Supply, Rectifier "Sag" & `100/120 Hz` Hum Filtering

> **Deep dive & live lab:** Read the full
> [Lab 8 Junior Guide](tube-power-supply-sag-junior-guide.md) (water-tower
> analogy, `120 Hz` ripple formula, Silicon vs. `5AR4` vs. `5U4GB` sag table,
> SPICE transient netlist) or open
> [tube-power-supply-sag-lab.html](../interactive/tube-power-supply-sag-lab.html).

Real `B+` rails come from rectifying wall AC into big reservoir capacitors
(`C1`) followed by `CRC` decoupling (`R_filt + C2`) that scrubs `3.1 Vpp` of
`120 Hz` sawtooth hum down to `< 0.08 Vpp` for sensitive `ECC83` preamps.
Swapping stiff **Silicon diodes** (`−3 V` chord dip) for a vintage **`5U4GB`
vacuum-tube rectifier** (`−31 V` chord sag!) creates the chewy, breathing
natural compression loved by blues guitarists!

![Lab 8 plot showing 3.1 Vpp 120 Hz B+1 sawtooth ripple scrubbed to 0.08 Vpp at preamp B+2 on the left, and B+ voltage sag during a loud guitar chord across Silicon, 5AR4, and 5U4GB rectifiers on the right.](../figures/tube-lab-power-supply-plot.svg)

---

## Lab 9: Signal Levels, Volume Pots & Treble Bleed ("Bright Cap")

> **Deep dive & live lab:** Read the full
> [Lab 9 Junior Guide](tube-volume-bright-cap-junior-guide.md) (audio signal
> ladder from `5 mV` phono to `1 V` line, why `R_th` peaks at `50%`, bright-cap
> balance formula & SPICE `.AC` test) or open
> [tube-volume-bright-cap-lab.html](../interactive/tube-volume-bright-cap-lab.html).

At `50%` rotation, a `1 MΩ` volume knob creates a peak `250 kΩ` Thevenin
source resistance driving the next `ECC83`'s `100 pF` Miller capacitance —
rolling off treble right at `6.4 kHz` (`−5.4 dB` at `10 kHz`)! Adding a `100 pF`
**Treble Bleed** cap across the pot's upper leg restores dead-flat response,
while a larger `680–1000 pF` cap creates the sparkling **Fender Bright Switch**!

![Lab 9 plot showing pot Thevenin resistance peaking at 250 kOhm for a 1 MOhm guitar pot versus 25 kOhm for a 100 kOhm HiFi pot on the left, and normalized treble response with 0 pF, 100 pF bleed, and 680 pF bright cap on the right.](../figures/tube-lab-volume-bright-plot.svg)

---

## Lab 10: Safe Operating Area (SOA) & Plate Dissipation

> **Deep dive & live lab:** Read the full
> [Lab 10 Junior Guide](tube-soa-dissipation-junior-guide.md) (frying-pan
> analogy, `70%` Class AB rule, 6-tube datasheet limits, screen & heater
> warnings, C# & SPICE `.MEAS` smoke-detector checks) or open
> [tube-soa-dissipation-lab.html](../interactive/tube-soa-dissipation-lab.html).

SPICE won't stop you from pushing `59 W` into a `25 W` `EL34` — in hardware,
that melts the tube in seconds (**"red-plating"**)! Learn the `Vp × Ip = P_max`
hyperbola, bias Class AB power tubes at **`<= 70%` of `P_max`** (`~17.5 W`
for `EL34`), and drop a 1-line `.MEAS OP plate_watts` smoke detector into every
netlist you simulate!

![Lab 10 plot showing EL34 plate curves with the shaded red danger zone above 25 W and 70% safe dashed curve on the left, and maximum plate dissipation ratings across six tubes from 300B to ECC83 on the right.](../figures/tube-lab-soa-dissipation-plot.svg)

---

## Lab 11: Vinyl Phono Preamp & RIAA Equalization (`3180 / 318 / 75 µs`)

> **Deep dive & live lab:** Read the full
> [Lab 11 Junior Guide](tube-riaa-phono-junior-guide.md) (tiny-groove analogy,
> `50 / 500 / 2122 Hz` corners, dual-`ECC83` passive RIAA topology, `MM` vs.
> `MC` FAQ & SPICE `.AC` netlist) or open
> [tube-riaa-phono-lab.html](../interactive/tube-riaa-phono-lab.html).

Vinyl records cut bass by `−20 dB` (so needles stay in the groove!) and boost
treble by `+20 dB` (to bury surface hiss). Two `ECC83` gain stages plus a
precision 4-part RC network tuned to **`3180 / 318 / 75 µs`** apply the exact
mirror image — lifting a `5 mV` turntable cartridge to a flat, audiophile
`0.5 V` HiFi line signal!

![Lab 11 plot showing vinyl recording cut, ECC83 RIAA playback mirror curve, and dead-flat 0 dB combined output on the left, plus RIAA accuracy errors when bass or treble capacitors drift on the right.](../figures/tube-lab-riaa-phono-plot.svg)

---

## Lab 12: Real-Time SPICE `.TRAN` (`METHOD=FIXEDTRAP` & Breakpoint-Free `Wave`)

> **Deep dive & live WebAudio lab:** Read the full
> [Lab 12 Junior Guide](tube-realtime-tran-junior-guide.md) (flipbook companion
> resistor formula `G = 2C/dt`, why `PWL` breakpoints choked audio, and C# `Wave`
> quickstart) or open
> [tube-realtime-tran-lab.html](../interactive/tube-realtime-tran-lab.html).

At a fixed audio step `dt = 20.83 µs` (`48 kHz`), `.OPTIONS METHOD=FIXEDTRAP`
replaces every capacitor with a constant resistor `R_eq = dt / (2C)` plus one
memory current source `I_hist` — preserving exact treble resonance Q while
breakpoint-free `O(1)` `Wave` speeds up WAV re-amping **`6.5×`**!

![Lab 12 plot comparing exact analog 5 kHz audio resonance against FixedTrapezoidal and artificially damped FixedEuler at 48 kHz on the left, and showing the 6.5x speedup of breakpoint-free Wave plus FixedTrap on the right.](../figures/tube-lab-realtime-tran-plot.svg)

---

## Lab 13: Newton-Raphson & Native `KorenTriode` / `KorenPentode` Stamps

> **Deep dive & live matrix X-ray:** Read the full
> [Lab 13 Junior Guide](tube-newton-koren-junior-guide.md) (laser-pointer tangent
> analogy, quadratic convergence table, and `r.UseCustomComponents()` C#
> quickstart) or open
> [tube-newton-koren-lab.html](../interactive/tube-newton-koren-lab.html).

Analytic partial derivatives (`gm`, `gp`, `gpg2`, `g2m`) shoot a straight
tangent onto the load line so SPICE converges to `< 1 µV` in **2–3 guesses**
(1–2 guesses when warm-started from the previous audio sample!). Compiling tubes
into native C# `KorenTriode` / `KorenPentode` components eliminates 8–11
sub-entities and internal `X`/`E1` nodes, running pure `SpiceSharp` `.TRAN`
**`3.1×` faster**!

![Lab 13 plot showing three Newton-Raphson tangent shots converging onto the ECC83 100 kOhm load-line operating point on the left, and comparing 11 behavioral subcircuit entities against 1 native C# KorenPentode component on the right.](../figures/tube-lab-newton-koren-plot.svg)

---

## Lab 14: Static Waveshaper + FIR vs. Live Full `.TRAN` (Blocking Distortion & Bloom)

> **Deep dive & WebAudio bloom test:** Read the full
> [Lab 14 Junior Guide](tube-blocking-distortion-junior-guide.md) (`CC` diode
> charging physics, Tweed vs. modern rock time constants & `.TRAN` netlist) or
> open [tube-blocking-distortion-lab.html](../interactive/tube-blocking-distortion-lab.html).

When a hard guitar strum pushes Stage 2's grid positive, `IG1` grid current
charges coupling capacitor `CC` negative — sliding DC bias colder during the
attack and blooming back open over `τ = RG × CC` (`10–50 ms`), something no
frozen memoryless lookup-table waveshaper can reproduce!

![Lab 14 plot showing coupling capacitor CC charging negatively during a 4.5 Vpk guitar pick burst and blooming back over 25 ms on the left, and showing the resulting horizontal bias shift of the ECC83 transfer curve on the right.](../figures/tube-lab-blocking-distortion-plot.svg)

---

## Lab 15: Oversampling (`1×` / `2×` / `4×`) & Nyquist Harmonic Aliasing

> **Deep dive & blind bend ear test:** Read the full
> [Lab 15 Junior Guide](tube-aliasing-oversampling-junior-guide.md) (racquetball
> Nyquist mirror math, why post-cabinet filters cannot undo aliasing & `192 kHz`
> `.FOUR` netlist) or open
> [tube-aliasing-oversampling-lab.html](../interactive/tube-aliasing-oversampling-lab.html).

Overdriven tube harmonics above `24 kHz` (`48 kHz ÷ 2`) bounce backward into the
audible band as out-of-tune metallic "digital fizz" that moves *down* when you
bend a string *up*! Running SPICE `.TRAN` at `2×` (`96 kHz`) or `4×` (`192 kHz`)
pushes Nyquist out to `48–96 kHz`, suppressing audible fizz by **`> 45 dB`**!

![Lab 15 plot showing true teal tube harmonics versus folded orange alias spikes for a clipped 3.5 kHz note at 48 kHz on the left, and showing over 45 dB of audible fizz suppression with 2x and 4x oversampling on the right.](../figures/tube-lab-aliasing-oversampling-plot.svg)

---

## Lab 16: The Schur-Complement Trick — Shrinking a 30-Node Amp into a `2×2` Puzzle

> **Deep dive & live MNA knob projection:** Read the full
> [Lab 16 Junior Guide](tube-schur-mna-junior-guide.md) (Thévenin black-box
> projection `Z_pp = Pᵀ A⁻¹ P`, `stackalloc` Newton loop & `6 µs` live pot
> updates) or open
> [tube-schur-mna-lab.html](../interactive/tube-schur-mna-lab.html).

Because all resistors, pots, and `2C/dt` capacitors are linear, pre-projecting
`A⁻¹` onto just the `M` nonlinear tube ports (`M = 2..12`) shrinks a `34×34`
amplifier solve to a stack-allocated port system — matching `SpiceSharp` to
**`89–126 dB`** at **`1.7%–12.4%` CPU** @ `48 kHz`!

![Lab 16 plot comparing full MNA matrix size N against reduced nonlinear tube port count M across five amplifiers on the left, and showing 1.7% to 12.4% live 48 kHz CPU load on the right.](../figures/tube-lab-schur-mna-plot.svg)

---

## Lab 17: `43%` Ultra-Linear Screen Taps (`KT88`) & `SRPP` Totem-Pole (`ECC88`)

> **Deep dive & continuous tap morpher:** Read the full
> [Lab 17 Junior Guide](tube-ultralinear-srpp-junior-guide.md) (`0% → 43% → 100%`
> Blumlein/Hafler screen tap table, transformerless `ECC88 SRPP` headphone OTL
> & elevated-heater tip) or open
> [tube-ultralinear-srpp-lab.html](../interactive/tube-ultralinear-srpp-lab.html).

Tapping an output transformer at **`43%`** for Screen Grid `G2` keeps `~88%` of
pentode wattage while slashing distortion and output impedance like a triode —
while stacking two `ECC88` triodes in **`SRPP`** drives `300–600 Ω` studio
headphones directly without an output transformer!

![Lab 17 plot sweeping KT88 screen transformer tap from 0% pentode through the 43% Ultra-Linear sweet spot to 100% triode on the left, and comparing ECC88 SRPP totem-pole gain against a single common-cathode stage into 300 Ohm headphones on the right.](../figures/tube-lab-ultralinear-srpp-plot.svg)

---

## Lab 18: Cold-Clippers (`SLO 39 kΩ`) & Pre-EQ vs. Post-EQ (`Dumble` Snubbers)

> **Deep dive & WebAudio voicing workbench:** Read the full
> [Lab 18 Junior Guide](tube-cold-clipper-pre-eq-junior-guide.md) (`39 kΩ`
> asymmetric cutoff shelf, Pre-EQ vs. Post-EQ feel, and `59×` Miller snubber
> comparison) or open
> [tube-cold-clipper-pre-eq-lab.html](../interactive/tube-cold-clipper-pre-eq-lab.html).

Parking an unbypassed **`39 kΩ`** cathode resistor under `ECC83` Stage 3 pushes
its idle bias right next to the `300 V` cutoff rail (`Vgk ≈ −3.1 V`) for tight,
even-harmonic-rich metal sustain — while moving the tone stack *before*
clipping and adding a Plate-to-Grid **Miller snubber (`22–180 pF`)** turns raw
fizz into silky vocal fusion lead!

![Lab 18 plot contrasting the asymmetric SLO 39 kOhm cold-clipper plate waveform against a 1.5 kOhm hot stage on the left, and comparing Plate-to-Cathode versus Plate-to-Grid Miller snubber frequency response on the right.](../figures/tube-lab-cold-clipper-pre-eq-plot.svg)

---

## Lab 19: Output & Power Transformers (`OPT` Real Iron & `PT` `VA` Sizing)

> **Deep dive & dual interactive workbench:** Read the full
> [Lab 19 Junior Guide](tube-output-power-transformer-junior-guide.md) (Steinmetz
> `L_pri`/`L_leak`/`C_w` model, SE air-gap vs. PP DC cancellation, `4/8/16 Ω`
> taps, multi-winding `PT` SPICE netlist, `1.6×` cap-input `VA` rule & `50/60 Hz`
> flux!) or open
> [tube-output-power-transformer-lab.html](../interactive/tube-output-power-transformer-lab.html).

Real **Output Transformers (`OPT`)** add finite primary inductance (`L_pri` bass
cutoff), leakage inductance + winding capacitance (`L_leak` + `C_w` treble limit
cured by interleaving!), and SE air gaps to stop DC saturation — while real
**Power Transformers (`PT`)** must supply `HV B+` (derated `~1.6–1.8×` for narrow
capacitor-input current spikes!), `6.3 V` heaters, and isolated `5 V` rectifier
filaments without saturating on `50 Hz` mains!

![Lab 19 plot showing real output transformer Bode bandwidth across HiFi interleaved, guitar 10 H, and un-interleaved k=0.990 designs on the left, and power transformer capacitor-input RMS current spikes versus choke-input current on the right.](../figures/tube-lab-output-power-transformer-plot.svg)

---

## Where to Go Next

- **Listen to real vacuum-tube `.WAVE` audio (and re-amp your own `.wav`/`.mp3` guitar tracks or play live via WASAPI!):**
  [.NET 10 WPF Tube Audio Studio GUI](../../../samples/tube-audio-studio/README.md) ·
  [Hear Your Tubes! Stereo `.WAVE` Audio Lab](tube-audio-wave-lab.md) ·
  [Runnable Stereo `.WAVE` Demo Netlist](../../../circuits/vacuum-tubes/tube-sound-wave-demo.cir)
- **Complete runnable tube cookbook circuits with schematics, verified plots & xUnit tests:**
  [Dual-ECC83 Passive RIAA Phono Preamp](../../../circuits/cookbook/custom-components/tube-riaa-phono-preamp/README.md) ·
  [ECC83 Guitar Overdrive + FMV Tone Stack](../../../circuits/cookbook/custom-components/tube-guitar-overdrive-preamp/README.md) ·
  [300B Single-Ended Triode HiFi Cookbook](../../../circuits/cookbook/custom-components/tube-300b-set-hifi-amplifier/README.md) ·
  [EL34 Push-Pull HiFi Cookbook](../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md) ·
  [Single-Ended EL84 Netlist](../../../circuits/vacuum-tubes/ecc83-el84-single-ended.cir)
- **All 12 tube curves & `.FOUR` tables:**
  [Vacuum Tube Characteristics and Curves](vacuum-tube-characteristics.md) ·
  [Full 12-Tube Animated Explorer](../interactive/vacuum-tubes-explorer.html)
