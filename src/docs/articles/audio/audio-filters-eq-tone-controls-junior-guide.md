# Analog Audio Filters, EQ & Tone Controls: Low-Pass, High-Pass, Shelves, Q & Crossovers (Junior Guide)

[Audio circuits](README.md) · [Audio Circuits Handbook](audio-circuits-spice-junior-handbook.md) · [Op-Amps, Active Filters & Baxandall EQ](opamp-audio-junior-guide.md) · [Speaker Impedance `Z(f)` & Crossovers](speaker-impedance-plots-junior-guide.md) · [Guitar Pedals & Diode Clipping](guitar-pedals-clipping-junior-guide.md) · [Audio Specs Decoder](audio-specs-decoder-junior-guide.md)

Every tone knob, graphic EQ, active filter, and speaker crossover answers the
same question: **how much of each frequency should pass?** A filter is simply a
frequency-dependent voltage divider built from resistors, capacitors, inductors,
and (sometimes) op-amps or transistors.

Once you can read its **corner frequency**, **slope in dB/octave**, **`Q`**,
and **phase**, you can predict what a tone control will do without guessing —
and you can spot why a "simple" EQ or crossover sometimes makes things sound
worse.

![Four-panel figure showing low-pass, high-pass, band-pass and notch curves around 1 kHz; second-order low-pass Q values 0.5, 0.707, 2 and 5; Baxandall-style bass and treble boost/cut shelves; and a 2.5 kHz two-way crossover with flat in-phase sum versus a deep reversed-polarity null.](../../figures/audio-filters-eq-plot.svg)

---

## If You're Still Confused, Start With These Six Sentences

1. **A filter is a frequency-dependent voltage divider.** Its **corner frequency**
   (`f_c`) is where a first-order filter is down `−3 dB` (`70.7%` voltage, half
   power); above or below it, the response rolls off gradually.
2. **Filter order sets the slope.** A first-order filter rolls off `6 dB per
   octave`; second-order is `12 dB/oct`, third is `18 dB/oct`, fourth is
   `24 dB/oct`. Steeper slopes separate bands faster but add phase shift,
   ringing, and parts.
3. **`Q` sets sharpness and resonance around the corner.** `Q = 0.707` gives a
   maximally flat Butterworth response; `Q = 0.5` is critically damped (a soft
   corner); `Q < 0.5` is overdamped; higher `Q` creates a peak and ringing.
4. **Filter families have distinct jobs.** Low-pass cuts treble, high-pass cuts
   bass, band-pass keeps one band, notch rejects a narrow band, shelves boost or
   cut broad bass/treble regions, and peaking EQ boosts or cuts around one center
   frequency.
5. **Tone controls are just filters with user-adjustable gain.** Passive tone
   stacks usually only cut and interact; active Baxandall-style controls can
   boost or cut around a flat `0 dB` midpoint because the op-amp buffers and
   amplifies the filter.
6. **Crossovers split the spectrum between drivers, and phase decides the
   sum.** At the crossover frequency, the low-pass and high-pass outputs must
   arrive in phase; wrong polarity or slope can produce a deep cancellation null
   instead of a seamless handoff.

### What This Guide Is NOT

- **Not "EQ adds missing detail."** Boosting a frequency raises everything in
  that band, including noise and distortion; it cannot recover information that
  was never recorded or was lost by clipping.
- **Not "steeper is always better."** A `24 dB/oct` crossover separates drivers
  better but has more phase shift and group delay than `6 dB/oct`; the right
  slope depends on the drivers, their overlap, and their acoustic response.
- **Not "flat electrical response = flat sound."** A speaker's acoustic response,
  room modes, directivity, and driver sensitivity sit after the electrical
  filter. The [Speaker Plots Guide](speaker-impedance-plots-junior-guide.md)
  shows what happens acoustically.
- **Not "Q is always bad."** `Q` is essential for band-pass and notch filters
  and for alignment choices such as Butterworth, Bessel, and Linkwitz-Riley.
  High `Q` is only a problem when it creates unwanted ringing or a harsh peak.
- **Not "boost at the end to fix gain."** Boosting before a stage with limited
  headroom causes clipping; cutting early and boosting later can be cleaner.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Picture four everyday things that behave like filters:

1. **A springy screen door = capacitor.** A capacitor blocks steady DC (the
   door held still) but lets fast AC wiggles through (push it back and forth
   quickly and it moves easily). Put a resistor in series and high frequencies
   get through while low frequencies are blocked: a **high-pass filter**. Put
   the capacitor to ground and high frequencies are shunted away while low
   frequencies pass: a **low-pass filter**.
2. **A heavy flywheel = inductor.** A coil resists sudden changes in current.
   Slow bass wiggles pass easily, while fast treble wiggles are choked off. An
   inductor in series is a natural low-pass element; an inductor to ground
   shunts bass and makes a high-pass. Speakers use inductors and capacitors
   together as passive crossovers.
3. **A playground swing = resonance (`Q`).** Push a swing at its natural rhythm
   and small pushes build a large motion — that is resonance. If the swing has
   good damping (`Q ≈ 0.707`), it returns smoothly without overshoot. If the
   damping is low (`Q = 5`), it rings and overshoots before settling. In a
   filter, high `Q` gives a peak at the corner and a longer ringing tail.
4. **Two traffic cops = a crossover.** A low-pass sends slow bass notes to the
   big woofer; a high-pass sends fast treble notes to the tiny tweeter. If the
   two cops wave traffic at different times (wrong phase or polarity), the
   handoff at the crossing point can create a traffic jam — a deep acoustic
   cancellation null right at the crossover frequency.

Every graph in this guide is just one of those four ideas with axes attached.

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

| Term | Plain-English meaning | What to watch for |
| --- | --- | --- |
| **`f_c` / `f_0`** | Cutoff or center frequency in Hz. | `f_c` is usually the `−3 dB` point; for crossovers it may be the `−6 dB` crossing. |
| **Passband / stopband** | Frequencies allowed through / rejected by the filter. | A filter's slope only describes the transition region; it is not a brick wall. |
| **`dB/oct`** | Decibels of attenuation per octave (doubling or halving frequency). | `6 dB/oct` = first order; `12` = second; `18` = third; `24` = fourth. |
| **Order** | Number of reactive elements (or poles) in the filter. | Higher order = steeper slope + more phase shift and ringing. |
| **`Q`** | Quality factor: center frequency divided by bandwidth, or resonance sharpness. | `0.707` = Butterworth; `0.5` = critically damped/soft; `< 0.5` = overdamped; `> 1` = peaked/ringing. |
| **Low-pass (LP)** | Passes low frequencies, rolls off above `f_c`. | Treble cut, tweeter crossover, anti-hiss, smoothing. |
| **High-pass (HP)** | Passes high frequencies, rolls off below `f_c`. | Rumble filter, coupling capacitor, tweeter protection, bass cut. |
| **Band-pass (BP)** | Passes a band around `f_0`. | Wah, tone filters, radio tuning, midrange focus. |
| **Notch** | Rejects a narrow band around `f_0`. | Hum removal, feedback control, room-mode cut. |
| **Shelf** | Boosts or cuts everything above or below a turnover point. | Bass/treble controls; broad tone shaping. |
| **Peak (bell) EQ** | Boosts or cuts around one center frequency with a chosen `Q`. | Parametric EQ, graphic EQ bands, surgical tone fixes. |
| **Baxandall tone control** | Active bass/treble network around an op-amp. | Boost or cut around flat `0 dB`; less interaction than passive stacks. |
| **Passive tone stack** | Resistor-capacitor network with no active gain. | Usually cut-only and interactive; has insertion loss. |
| **Crossover** | Filters that split audio between drivers (woofer/tweeter). | Watch slope, `f_c`, impedance, phase, and driver polarity. |
| **Polarity / phase** | Whether two signals rise and fall together or opposite. | Reversing one driver or filter changes whether outputs add or cancel. |
| **Ringing** | Continued oscillation after a sharp transient or step. | High `Q` and steep filters store energy and ring longer. |

</details>

---

## Visual Summary: How to Read the Four-Panel Filter Plot

| Panel | Axes | What it shows | What it means |
| --- | --- | --- | --- |
| **1. Four filter shapes** | Log frequency (`20 Hz–20 kHz`) vs. magnitude (`dB`), all with a `1 kHz` corner | Low-pass (teal), high-pass (orange dashed), band-pass `Q = 2` (indigo) and notch `Q = 3` (red) | The LP passes lows and falls above `1 kHz`; HP does the opposite; BP peaks at `1 kHz` and falls on both sides; the notch dives sharply at `1 kHz`. |
| **2. Q and resonance** | Log frequency (`200 Hz–10 kHz`) vs. gain (`dB`) for a second-order low-pass at `1 kHz` | `Q = 0.5` (soft), `Q = 0.707` (Butterworth, `−3 dB` at `1 kHz`), `Q = 2` (`+6.3 dB` peak), `Q = 5` (`+14 dB` peak) | Higher `Q` makes the corner sharper and taller, steepening the initial roll-off and increasing ringing. |
| **3. Bass and treble shelves** | Log frequency vs. gain (`±12 dB`) | Teal bass curves rise/cut below `~100 Hz`; orange treble curves rise/cut above `~10 kHz` | A shelf changes a whole region, not one narrow frequency. The flat midpoint is `0 dB`; boost needs headroom, while cut always has headroom. |
| **4. Crossover polarity** | Log frequency vs. `dB` for a `2.5 kHz` two-way crossover | LP and HP curves each `−6 dB` at `2.5 kHz`; green sum stays flat when acoustically in phase; red dashed sum makes a deep null with wrong polarity | At the crossover point, the two drivers must add in phase. Wrong polarity turns a smooth handoff into a hole right in the middle of the vocal range. |

> **Read the axes first:** horizontal is logarithmic frequency with ticks in
> ordinary units (`20`, `100`, `1k`, `10k`, `20k` Hz); vertical is gain or
> attenuation in `dB`. `0 dB` means unchanged; `−3 dB` means half power;
> `+6 dB` means `2×` voltage.

---

## 1. Frequency Response and the First-Order RC Filter

An octave is a doubling or halving of frequency:

- `20 Hz → 40 Hz → 80 Hz → 160 Hz → 320 Hz`
- `1 kHz → 2 kHz → 4 kHz → 8 kHz`

A first-order filter's slope is **`6 dB per octave`** (equivalently `20 dB per
decade`). A second-order filter is `12 dB/oct`, third order `18 dB/oct`, and
fourth order `24 dB/oct`.

For a single resistor and capacitor:

```text
f_c = 1 / (2π R C)

R = 1 / (2π f_c C)
C = 1 / (2π f_c R)
```

| Filter | Series element | Shunt element (to ground) | Behavior |
| --- | --- | --- | --- |
| **RC low-pass** | Resistor `R` | Capacitor `C` | Passes DC and bass; rolls off treble above `f_c`. |
| **RC high-pass** | Capacitor `C` | Resistor `R` | Blocks DC; passes treble above `f_c`. |
| **RL low-pass** | Inductor `L` | Resistor `R` | Passes bass; rolls off treble above `f_c = R / (2π L)`. |
| **RL high-pass** | Resistor `R` | Inductor `L` | Passes treble; shunts bass below `f_c = R / (2π L)`. |

### Choosing RC values for a target corner

| Target `f_c` | With `R = 10 kΩ` | With `R = 1 kΩ` | With `C = 100 nF` |
| ---: | ---: | ---: | ---: |
| `20 Hz` | `C = 0.796 µF` (`0.82 µF` standard) | `C = 7.96 µF` | `R = 79.6 kΩ` |
| `100 Hz` | `C = 159 nF` (`150 nF`) | `C = 1.59 µF` | `R = 15.9 kΩ` |
| `1 kHz` | `C = 15.9 nF` | `C = 159 nF` | `R = 1.59 kΩ` |
| `10 kHz` | `C = 1.59 nF` | `C = 15.9 nF` | `R = 159 Ω` |

> **Worked Example 1 — A `1 kHz` Low-Pass:** Pick `R = 10 kΩ`. Then
>
> `C = 1 / (2π × 1000 × 10,000) = 15.9 nF`
>
> A standard `15 nF` capacitor gives `f_c ≈ 1.06 kHz`; a `10 nF` gives
> `1.59 kHz`; a `22 nF` gives `723 Hz`. At `10 kHz` (one decade above `1 kHz`),
> the first-order response is about `−20 dB`; at `20 kHz` (one octave above
> `10 kHz`) it is about `−26 dB`.

### SPICE check: first-order RC low-pass

```spice
* First-order RC low-pass around 1 kHz
V1 IN 0 AC 1
R1 IN OUT 1k
C1 OUT 0 159n
.AC DEC 20 10 20k
.PRINT AC VDB(OUT) VP(OUT)
.END
```

`VDB(OUT)` falls by `3 dB` at about `1 kHz` and then rolls off at `6 dB/octave`.
Swap `R1` and `C1` (put `159n` in series, `1k` to ground) to get a high-pass
with the same `1 kHz` corner and opposite phase slope.

**Phase matters too:** a first-order low-pass lags the input by `45°` at `f_c`
and approaches `90°` at high frequency; a high-pass leads by `45°` at `f_c` and
approaches `90°`. In a single filter this is usually inaudible, but when two
filtered signals sum — as in a crossover or parallel EQ path — phase decides
whether they add or cancel.

---

## 2. Q, Resonance, and Ringing

For a second-order filter, the response near the corner is shaped by `Q`:

- `Q = 0.5`: **critically damped**, soft corner, no peak; `Q < 0.5` is overdamped.
- `Q = 0.577`: **Bessel-like**, gentle corner, excellent transient/step response.
- `Q = 0.707`: **Butterworth**, maximally flat passband; `−3 dB` at `f_0`.
- `Q = 1`: slight peak, faster initial roll-off.
- `Q = 2`: about `+6.3 dB` peak; noticeably resonant.
- `Q = 5`: about `+14 dB` peak; rings for many cycles.

The formulas for a series RLC circuit are:

```text
f_0 = 1 / (2π √(L C))

Q = (1 / R) √(L / C)

Bandwidth = f_0 / Q
```

> **Worked Example 2 — RLC Values for a `1.59 kHz` Low-Pass:** Choose
> `L = 100 mH` and `C = 100 nF`.
>
> `f_0 = 1 / (2π √(0.1 × 100×10⁻⁹)) = 1591.5 Hz`
>
> `√(L / C) = √(0.1 / 100×10⁻⁹) = 1000 Ω`
>
> - For `Q = 0.707` (Butterworth): `R = 1000 / 0.707 = 1414 Ω`.
> - For `Q = 2`: `R = 1000 / 2 = 500 Ω`.
> - For `Q = 5`: `R = 1000 / 5 = 200 Ω`.
>
> Lower series resistance means less damping and a taller resonance peak. That
> is why high-Q filters need tight component tolerances and careful layout:
> small resistance changes can shift peak height and ringing.

### SPICE check: second-order RLC low-pass

```spice
* Second-order low-pass across C: f0 = 1.59 kHz, Q = 0.707
V1 IN 0 AC 1
R1 IN N1 1.414k
L1 N1 OUT 100m
C1 OUT 0 100n
.AC DEC 30 100 10k
.PRINT AC VDB(OUT)
.END
```

`VDB(OUT)` is `−3 dB` at about `1.59 kHz` and falls at `12 dB/octave` above it.
Change `R1` to `200` and the peak jumps to about `+14 dB` (`Q = 5`); change it
to `2.8k` and the corner becomes soft (`Q = 0.35`).

### Why Q affects the time domain

A high-Q filter stores energy. Feed it a step or a short click and it rings at
`f_0` before decaying:

```text
Q ≈ 0.707  → quick, controlled settling
Q ≈ 2      → visible overshoot and a few ringing cycles
Q ≈ 5      → sharp peak and a long ringing tail
```

This is the same trade-off in speaker crossovers (high-Q electrical filters can
ring with the driver), parametric EQ (narrow high-Q boosts can ring on
transients), and resonant sensors. Use high `Q` only when you actually want a
narrow band or resonance.

---

## 3. Filter Families and What They Are Used For

| Filter type | Shape | Typical audio use | Watch out for |
| --- | --- | --- | --- |
| **Low-pass (LP)** | Passes low frequencies, cuts highs | Tweeter crossover, anti-hiss, smoothing a harsh source | Too low a corner dulls vocals/cymbals; too shallow a slope lets highs into a tweeter |
| **High-pass (HP)** | Passes high frequencies, cuts lows | Rumble filter, coupling cap, bass cut, tweeter protection | Too high a corner thins bass; too steep a slope can ring |
| **Band-pass (BP)** | Passes a band around `f_0` | Midrange focus, wah, radio/telephone effect | Narrow `Q` removes body; wide `Q` sounds like a tone control |
| **Notch** | Rejects a narrow band at `f_0` | Hum removal, feedback suppression, room-mode cut | Deep notches can be audible on music; frequency may drift |
| **Low shelf** | Boosts/cuts all frequencies below a turnover point | Bass tone control, loudness compensation | Boosting bass eats headroom and speaker excursion |
| **High shelf** | Boosts/cuts all frequencies above a turnover point | Treble tone control, "air" or warmth | Boosting treble also boosts hiss and can sound harsh |
| **Peaking/bell** | Boost/cut around one center frequency with `Q` | Parametric EQ, corrective room/speaker EQ | High-Q boosts ring and are easy to overdo |
| **All-pass** | Keeps magnitude flat but shifts phase | Phase alignment, delay/reverb networks | Invisible on a magnitude plot but changes how summed signals cancel |

### How a tone stack works

A classic guitar amp tone stack (Bass/Mid/Treble) is a **passive RC network**:
the controls are potentiometers that bleed different frequency bands to ground.
Because there is no active gain in the stack itself, it is mostly **cut-only**
and the controls interact — turning down Treble can make Mid seem louder, and
the whole stack has insertion loss.

An **active Baxandall** tone control places the RC network inside an op-amp's
feedback loop:

- The op-amp buffers the input and output, so the control does not load the
  previous stage.
- The network can **boost** or **cut** bass and treble around `0 dB` at the
  midpoint.
- Bass and treble controls interact much less because each network sits in a
  separate part of the feedback path.

See the [Op-Amps, Active Filters & Baxandall EQ Guide](opamp-audio-junior-guide.md)
for the actual op-amp circuit and interactive workbench.

### Tone control placement matters

- **Before distortion:** an EQ boost pushes the distortion stage harder, adding
  more clipping and harmonics at that frequency. This is why some guitar pedals
  put a bass/mid cut *before* clipping and a tone control *after*.
- **After distortion:** EQ shapes the already-generated harmonics, but boosting
  a band also boosts noise and hiss in that band.
- **In a mixer or hi-fi chain:** cut first, boost later. Cutting a resonant peak
  saves headroom; boosting a dip spends headroom and raises noise.

> **Worked Example 3 — Headroom Cost of a `+6 dB` Boost:** A signal normally
> peaks at `1.0 V RMS`. Boosting one band by `+6 dB` multiplies that band by
> `2×`; if the boosted band contains `0.8 V` of the peak, the new peak can reach
> `1.6 V` or more.
>
> An op-amp running from `±2 V` rails might have only `~1.5 V` of clean peak
> swing — so the `+6 dB` boost clips even though the unboosted signal looked
> fine. Cutting the opposite band or lowering gain earlier usually sounds
> cleaner than boosting.

---

## 4. Crossovers: Splitting Bass and Treble Without a Hole

A two-way speaker sends lows to the woofer through a low-pass and highs to the
tweeter through a high-pass. The crossover frequency `f_c` is where the two
responses cross; the **slope** and **phase** around that point determine whether
the two drivers blend smoothly.

| Slope | Order | Typical behavior | Trade-off |
| ---: | ---: | --- | --- |
| `6 dB/oct` | First order | Gentle; drivers overlap over a wide range | Simple, low phase shift; tweeter may receive too much bass if crossed low |
| `12 dB/oct` | Second order | Common two-way crossover slope | More separation; needs polarity/phase check |
| `18 dB/oct` | Third order | Steeper separation | More phase shift and component count |
| `24 dB/oct` | Fourth order | Strong separation; common active/studio crossovers | Can ring; needs careful phase/delay alignment |

### First-order passive crossover values into `8 Ω`

For a first-order filter working into a resistive `R = 8 Ω` at `f_c = 2.5 kHz`:

```text
Woofer low-pass inductor:
L = R / (2π f_c) = 8 / (2π × 2500) = 0.509 mH

Tweeter high-pass capacitor:
C = 1 / (2π f_c R) = 1 / (2π × 2500 × 8) = 7.96 µF
```

> **Worked Example 4 — `2.5 kHz` First-Order Crossover:** Use a `0.51 mH`
> inductor in series with the `8 Ω` woofer and an `8.0 µF` capacitor in series
> with the `8 Ω` tweeter. Both are `−3 dB` at about `2.5 kHz` and roll off at
> `6 dB/oct`.
>
> **Reality check:** a real loudspeaker is not `8 Ω` at every frequency. Its
> impedance peak near resonance and rising voice-coil inductance change the
> actual crossover response. Use the driver's real impedance curve or measure
> the acoustic result; this calculation is a starting point, not a final design.

### Linkwitz-Riley and polarity

A common 12 dB/oct crossover alignment is **Linkwitz-Riley second order
(LR2)**. Each driver is `−6 dB` at `f_c` rather than `−3 dB`, and the slopes
sum to a flat magnitude when the drivers are acoustically in phase. Because the
second-order low-pass and high-pass have a `180°` phase difference at `f_c`,
the tweeter is often wired with **reversed polarity** relative to the naive
same-polarity connection to make the acoustic outputs align.

- **Acoustically in phase:** the two driver outputs add; the crossover sum is
  flat through `f_c`.
- **One driver reversed relative to the required alignment:** the two outputs
  cancel around `f_c`, creating a deep null.

This is exactly what Panel 4 of the plot shows: same-level LP and HP curves sum
to a flat line when the acoustic outputs are aligned, but the wrong polarity
creates a deep notch right at `2.5 kHz`. In other words, for a typical LR2
design the tweeter is *supposed* to be wired reversed relative to the woofer to
compensate for the filter's electrical phase; leaving both in the same
electrical polarity can produce the null. Always follow the driver/acoustic
measurement rather than a wiring slogan, and check polarity and acoustic phase
when designing or troubleshooting a crossover.

### Active vs. passive crossovers

| Type | Where it sits | Advantages | Drawbacks |
| --- | --- | --- | --- |
| **Passive (speaker-level)** | After the power amp, inside the speaker | Simple, no extra active stages or power rails | Lossy, interacts with speaker impedance, bulky inductors/capacitors, hard to tune |
| **Active (line-level)** | Before separate power amps per driver | Precise slopes, easy tuning, no speaker-level loss, can include delay/limiting | Needs multiple amps/channels and power supplies |

---

## 5. A Practical Filter Design Checklist

| Goal | Start with | Then check |
| --- | --- | --- |
| **Remove subsonic rumble** | Second-order high-pass at `20–30 Hz` | Does it remove useful bass? Does it ring? |
| **Reduce hiss above hearing** | Low-pass at `15–18 kHz` | Does it dull cymbals? Is the slope enough? |
| **Bass/treble tone control** | Shelves around `100 Hz` and `10 kHz` | Headroom when boosting; interaction between bands |
| **Guitar mid focus** | Peaking EQ around `700–1000 Hz`, `Q ≈ 0.7–1.5` | Does it sound nasal? Does a boost push the next stage into clipping? |
| **Notch out a fixed hum or feedback** | Narrow notch at exact frequency | Is the frequency stable? Does it remove musical content? |
| **Two-way speaker crossover** | LR2/LR4 around `2–3 kHz` (depends on drivers) | Measure acoustic sum and phase; verify polarity; check driver impedance |
| **Anti-alias / reconstruction** | Steep low-pass below Nyquist | Passband ripple, group delay, stopband attenuation |

### Reading filter specs without being fooled

- **`f_c` alone is not enough:** ask whether it is the `−3 dB` point or the
  `−6 dB` crossover point.
- **A "24 dB/oct" filter can still pass some signal at `10 kHz`** — slopes are
  gradual; calculate `−24 dB` per octave from the corner.
- **A higher-order filter is not automatically cleaner:** it can ring and
  shift phase more. Match the order to the job.
- **Boost curves need headroom:** a `+12 dB` EQ boost can clip an amp even when
  the final volume knob is low. Check levels at every stage.
- **Passive tone controls interact:** changing one knob changes the load seen by
  the others; active Baxandall or DSP EQ is more predictable.

---

## 6. One-Page Cheat Sheet

| Task | Formula or rule | Quick example |
| --- | --- | --- |
| RC corner | `f_c = 1 / (2π R C)` | `10 kΩ` + `15.9 nF` = `1 kHz` |
| Filter slope | `6 dB/oct` per order | 1st `6`, 2nd `12`, 3rd `18`, 4th `24 dB/oct` |
| RLC resonance | `f_0 = 1 / (2π √(L C))`; `Q = (1/R) √(L/C)` | `100 mH` + `100 nF` = `1.59 kHz`; `R = 1.414 kΩ` → `Q = 0.707` |
| Bandwidth from Q | `BW = f_0 / Q` | `Q = 5` at `1 kHz` → `200 Hz` bandwidth |
| First-order crossover into `R` | `L = R / (2π f_c)`; `C = 1 / (2π f_c R)` | `8 Ω`, `2.5 kHz` → `0.509 mH`, `7.96 µF` |
| Boost headroom | `+6 dB = 2×` voltage; `+12 dB = 4×`; `+20 dB = 10×` | Cut another band before boosting if headroom is tight |
| Design rule | Cut before boosting; check phase and polarity when signals sum | A `180°` error can turn a flat crossover into a deep null |

## 7. 30-Second Sanity Check (Predict Before Peeking!)

1. **Puzzle 1:** You need a first-order low-pass with `f_c = 2 kHz` using a
   `10 kΩ` resistor. What capacitor do you choose?
   <details><summary>Peek at the answer</summary>
   `C = 1 / (2π × 2000 × 10,000) =` <strong>`7.96 nF`</strong> (use `8.2 nF`,
   giving about `1.94 kHz`).
   </details>

2. **Puzzle 2:** A second-order low-pass has a `+14 dB` peak at `1 kHz`. What
   `Q` is that approximately, and what time-domain behavior goes with it?
   <details><summary>Peek at the answer</summary>
   About <strong>`Q = 5`</strong> (`20 log10(5) ≈ 14 dB`). It is underdamped and
   <strong>rings</strong> after transients; it is not a flat Butterworth
   alignment (`Q = 0.707`).
   </details>

3. **Puzzle 3:** A `2.5 kHz` first-order passive crossover drives an `8 Ω`
   woofer. What series inductance gives the low-pass corner?
   <details><summary>Peek at the answer</summary>
   `L = R / (2π f_c) = 8 / (2π × 2500) =` <strong>`0.509 mH`</strong> (about
   `0.51 mH`). The tweeter high-pass needs `C = 1 / (2π × 2500 × 8) = 7.96 µF`.
   </details>

4. **Puzzle 4:** Two identical `2.5 kHz` crossover branches each produce
   `0.5 V RMS` at `2.5 kHz`, but one is wired reversed relative to correct phase
   alignment. What happens?
   <details><summary>Peek at the answer</summary>
   They cancel to approximately <strong>`0 V`</strong> at `2.5 kHz` — a deep
   null. At other frequencies the phase difference varies, but around the
   crossover the missing midrange is obvious. Correct polarity restores the sum.
   </details>

---

## 8. Wait, I'm Still Confused! (FAQ)

- **What is the difference between a filter and an EQ?** An EQ is a set of
  filters with adjustable gain/frequency/Q; a fixed filter simply has one
  response. A tone control is a filter with a knob.
- **Why does my EQ sound "phasey" or hollow when I boost one band?** Narrow
  high-Q filters ring and shift phase; if the boosted band is summed with an
  unboosted parallel path, cancellation can occur. Use gentle Q and cut rather
  than boost when possible.
- **Why does turning down the tone knob sometimes make the sound louder
  overall?** Passive tone stacks can interact and have insertion loss; active
  controls may have make-up gain. Check the actual circuit and nominal levels.
- **What does "Q = 0.707" mean on a speaker spec?** It usually describes the
  electrical or mechanical resonance damping of the driver or filter. `0.707`
  is maximally flat; higher Q means a peak near resonance and more ringing.
- **Can I use an active filter at speaker level?** No — active filters run at
  line level before the power amp. Speaker-level crossovers are passive
  (unless you use specialized active/digital speaker systems with separate
  amplifiers per driver).
- **Does a crossover frequency mean the tweeter is silent below it?** No. A
  `12 dB/oct` slope means the tweeter is still `12 dB` down one octave below
  `f_c` and `24 dB` down two octaves below. Filters overlap; that is why phase
  and driver limits matter.
- **Why not just use a 24 dB/oct crossover everywhere?** Steep slopes separate
  drivers well but add phase shift, group delay, and potentially ringing.
  Driver acoustic behavior and time alignment often dominate the decision.

---

## Where to Go Next

- **Build active filters and Baxandall EQ:** [Op-Amps, Active Filters & Baxandall EQ](opamp-audio-junior-guide.md)
- **See crossovers with real speaker impedance:** [Speaker Plots, Impedance `Z(f)` & Crossovers](speaker-impedance-plots-junior-guide.md)
- **Connect filters to the rest of the chain:** [Analog Audio Signal Chain, Levels & Impedance](analog-audio-signal-chain-levels-junior-guide.md)
- **Use EQ safely in gain staging:** [Decibels, `dBu/dBV/dBFS` & Gain Staging](decibels-gain-staging-junior-guide.md)
- **Understand clipping and harmonics before boosting:** [Guitar Pedals & Diode Clipping](guitar-pedals-clipping-junior-guide.md)
- **Hunt noise and distortion after EQ:** [Audio Noise, Hiss, Hum & Distortion Troubleshooter](audio-noise-distortion-troubleshooter-junior-guide.md)
