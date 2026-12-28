# Lab 8 Guide: Power Supply, Rectifier "Sag" & `100/120 Hz` Hum Filtering

[Open Interactive Lab 8](../interactive/tube-power-supply-sag-lab.html) · [All 18 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 7 Guide](tube-phase-splitter-junior-guide.md) · [Lab 9 Guide →](tube-volume-bright-cap-junior-guide.md)

**In beginner SPICE netlists, we always cheat on line 1 by writing `VB b 0 350`
— pretending a magical, infinitely stiff `350 V` battery powers our amplifier.**

Real vacuum-tube amplifiers don't run on `350 V` batteries! They plug into an
AC wall outlet (`50 Hz` in Europe / `60 Hz` in North America), step that voltage
up through a power transformer, convert AC to pulsing DC with a **Rectifier**,
and smooth those pulses with big **Filter Capacitors** (`CRC` or `CLC` filter).
And surprisingly, **how you build that power supply changes the sound and feel
of the entire amp!**

> **Play while you read!** Open the offline
> [Lab 8 Interactive Animation](../interactive/tube-power-supply-sag-lab.html)
> to swap Silicon vs. `5AR4` vs. `5U4GB` rectifiers, click **Strum Loud Chord!**
> to watch `B+` physically sag, and shrink `C1` to hear why old dried-out caps
> cause loud `100/120 Hz` hum!

---

## 1. The Water-Tower & Sponge Analogy

Imagine filling a rooftop water tower with a pump that only pushes water in
**120 short gulps per second** (full-wave rectified `60 Hz` AC = `120 Hz`; in
`50 Hz` countries it's `100 Hz`):
- **The Reservoir Capacitor (`C1`, e.g. `47 µF`)** is the water tower itself.
  Between pump gulps, the tubes drink from `C1`, causing its voltage to dip
  slightly in a **sawtooth ripple (`V_ripple ≈ I ÷ (f_ripple × C1)`)**.
- **The CRC Preamp Filter (`R_filt + C2`)** is a second narrow pipe + calm
  tank feeding the sensitive `ECC83` preamp tubes. Even if the main tower has
  `3 Vpp` of ripple, the second tank scrubs it down to **`0.08 Vpp`** — whisper
  quiet!
- **The Rectifier Resistance (`R_rect`)** is the width of the inlet pipe from
  the pump:
  - **Silicon diodes (`1N4007`, `~15 Ω`):** Wide firehose! Even during a huge
    bass chord, the tank barely drops (`−3 V`) → tight, crisp, snappy attack!
  - **Vintage Vacuum-Tube Rectifier (`5U4GB`, `~180 Ω`):** Narrower hose! When
    power tubes suddenly gulp `260 mA` on a loud chord, the tank voltage sags
    down by **`−30 V`** and slowly bounces back as the chord rings out!

![Lab 8 plot showing 3.1 Vpp 120 Hz B+1 sawtooth ripple scrubbed to 0.08 Vpp at preamp B+2 on the left, and B+ voltage sag during a loud guitar chord across Silicon, 5AR4, and 5U4GB rectifiers on the right.](../figures/tube-lab-power-supply-plot.svg)

![Lab 8 schematic showing a full-wave tube rectifier with sag resistance, reservoir cap C1, choke, and decoupled B+1, B+2, and B+3 rails.](../figures/tube-lab-power-supply-diagram.svg)

---

## 2. Ripple Math & Why Preamp Tubes Need Extra Filtering

For full-wave rectification (`f_ripple = 120 Hz` on `60 Hz` mains, or `100 Hz`
on `50 Hz` mains):

```text
V_ripple_B1  ≈  I_load  ÷  (f_ripple × C1)
```

With `I_load = 100 mA` (`0.1 A`) and `C1 = 47 µF`:
- `V_ripple_B1 ≈ 0.1 ÷ (120 × 47×10⁻⁶) ≈ 17.7 V` worst-case, or **`~3.1 Vpp`**
  at realistic push-pull Class AB idle + transformer impedance!
- Why doesn't `3 Vpp` of ripple on `B+1` ruin a Push-Pull power stage? Remember
  [Lab 2](tube-push-pull-junior-guide.md): the center-tapped output transformer
  **cancels out** identical ripple entering both push-pull tubes!
- **BUT** a single-ended `ECC83` preamp tube does NOT cancel ripple — and its
  output gets amplified `100×` by every stage after it! So we add a decoupling
  stage (`R_filt = 1 kΩ`, `C2 = 47 µF`, corner frequency `f_c = 3.4 Hz`), which
  slashes `120 Hz` hum by another **`~35×` (`−31 dB`)**, down to `< 0.1 Vpp`!

### Bonus Benefit: Preventing "Motorboating"!

Every tube stage shares the same power supply. Without `R_filt + C2` isolating
each preamp rail (`B+2`, `B+3`), a bass note pulling `B+1` down slightly feeds
right back into Stage 1's plate — turning the whole amp into a slow `"putt-putt-putt"`
low-frequency oscillator called **motorboating**! Decoupling stages break that
hidden feedback path.

---

![Transient B+1 voltage sag plot comparing stiff silicon 1N4007 diodes against 5AR4 and 5U4GB vacuum rectifiers during a power-chord burst on the left, and B+1 to B+3 120 Hz hum rejection bars on the right.](../figures/tube-lab-power-supply-sag-comparison-plot.svg)

## 3. Rectifier Cheat Sheet: Silicon vs. `5AR4` vs. `5U4GB`

| Rectifier | Internal Drop | Chord Sag (`100 → 260 mA`) | Feel & Classic Amp Examples |
| --- | ---: | ---: | --- |
| **Silicon (`1N4007`)** | `~1.4 V` (`~15 Ω`) | **`−3 V`** (rock solid) | Tight, punchy, crisp transients — **HiFi, Modern Metal, Marshall JCM800**. |
| **Tube `5AR4` / `GZ34`** | `~12 V` (`~65 Ω`) | **`−12 V`** (gentle bloom) | Warm soft start + slight bounce — **Vox AC30, Marshall JTM45, classic HiFi**. |
| **Tube `5U4GB` / `5Y3`** | `~26 V` (`~180 Ω`) | **`−31 V`** (big chewy sag!) | Natural "compression" that softens sharp pick attack and blooms on sustain — **Fender Tweed Twin, vintage Blues amps**. |

---

## 4. Guided Exercises in Interactive Lab 8

Open [tube-power-supply-sag-lab.html](../interactive/tube-power-supply-sag-lab.html)
and test all four scenarios:

1. **Tight Silicon HiFi (`Story 1`):** Click **Strum Loud Chord!** Watch the
   bottom green trace barely dip (`−3 to −4 V`) — instant crisp HiFi power.
2. **Vintage `5U4GB` Blues Sag (`Story 2`):** Click **Story 2** and hit **Strum
   Loud Chord!** Watch `B+1` plunge by `~30 V` on the pick attack and gently
   rebound over `~0.4 seconds`! That smooth voltage dip acts like a built-in
   compressor.
3. **Dried-Out Vintage Filter Caps (`Story 3`):** Shrink `C1` to `10 µF` (what
   happens to 40-year-old electrolytic caps!). Watch `B+1` explode into huge
   jagged sawtooth waves (`> 14 Vpp`) and notice `B+2` jump into audible hum!
4. **Whisper-Quiet Preamp (`Story 4`):** Raise `C1` and `C2` to `100 µF` with
   `R_filt = 1.0 kΩ`. Watch `B+2` flatten into a pure razor-straight DC line
   (`< 0.02 Vpp`)!

---

## 5. Run It Yourself in SPICE (Full-Wave Rectifier + CRC Filter + Sag Surge!)

Copy this standalone SpiceSharpParser netlist to simulate real `120 Hz` ripple
AND a `260 mA` guitar-chord current surge right on your PC:

```spice
Full-wave rectifier + CRC preamp filter + chord sag transient test
* Center-tapped 280 Vrms (396 Vpk) 60 Hz power transformer secondary
VSEC1 sec1 0 SIN(0 396 60)
VSEC2 0 sec2 SIN(0 396 60)

* Swap RRECT: 15 Ohm = Silicon 1N4007 | 65 Ohm = 5AR4 | 180 Ohm = 5U4GB sag!
D1 sec1 rect_raw DRECT
D2 sec2 rect_raw DRECT
RRECT rect_raw b1 180

* Main reservoir cap C1 + CRC preamp decoupling filter (R_filt + C2)
C1 b1 0 47u IC=350
RFILT b1 b2 1k
C2 b2 0 47u IC=345

* Power stage load: 100 mA idle, jumps to 260 mA at t = 100 ms (loud chord!)
ILOAD b1 0 PULSE(0.10 0.26 100m 2m 2m 150m 1)
RPRE b2 0 68k

.MODEL DRECT D(IS=1e-9 RS=1 N=1.5)
.TRAN 0.5m 350m 0 0.5m UIC
.PRINT TRAN V(b1) V(b2)
.END
```

---

## 6. Quick Junior FAQ

- **Why is power-supply hum `120 Hz` (or `100 Hz`) instead of `60 Hz` (or `50 Hz`)?**
  Because a **full-wave** rectifier flips the negative half of every AC sine
  cycle upward, creating **two** positive voltage bumps per AC cycle (`2 × 60 Hz
  = 120 Hz`, `2 × 50 Hz = 100 Hz`)! If you hear pure `60/50 Hz` hum instead,
  it's usually heater AC wiring or a ground loop rather than main filter caps.
- **Can I put a gigantic `1000 µF` cap right after a tube rectifier for zero hum?**
  **NEVER!** Vacuum-tube rectifiers have a strict **maximum first capacitor**
  datasheet limit (typically `40 – 60 µF` for `5U4GB`/`5AR4`). Too large a `C1`
  pulls a massive current spike on startup that causes bright blue arcing
  inside the rectifier tube and destroys it! Put extra capacitance *after*
  `R_filt` (or a choke) instead.
- **How do I size the actual Power Transformer (`VA`, `6.3 V` heaters, `5 V` filament, `50/60 Hz` flux)?**
  Continue to [Lab 19: Output & Power Transformers](tube-output-power-transformer-junior-guide.md)
  for a complete multi-winding SPICE Power Transformer netlist and interactive
  `VA` & current-spike sizer!
- **What is a "choke" (`CLC` filter)?**
  Replace `R_filt` (`1 kΩ` resistor) with a heavy iron-core inductor (`5–10 H`
  choke). The choke blocks `120 Hz` AC hum like a `~4 kΩ` resistor while passing
  DC current with only `~100 Ω` of voltage loss — giving ultra-low hum without
  wasting `B+` voltage as heat!
