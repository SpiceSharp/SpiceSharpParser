# Lab 9 Guide: Signal Levels, Volume Pots & Treble Bleed ("Bright Cap")

[Open Interactive Lab 9](../interactive/tube-volume-bright-cap-lab.html) · [All 18 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 8 Guide](tube-power-supply-sag-junior-guide.md) · [Lab 10 Guide →](tube-soa-dissipation-junior-guide.md)

**Have you ever turned your guitar amp's Volume knob down from `10` to `5` —
and noticed the sound didn't just get quieter, it suddenly turned dark and
muddy like someone threw a thick blanket over the speaker?**

That isn't your ears playing tricks! A volume potentiometer isn't a magic
lossless dimmer — halfway down, a `1 MΩ` pot secretly turns into a **`250 kΩ`
series resistor** feeding right into the next `ECC83`'s **`100 pF` Miller
capacitance** (from [Lab 5](tube-coupling-bandwidth-junior-guide.md)), cutting
off your treble! And the legendary Fender **"Bright Switch"** fixes it using
a single tiny capacitor (`100 pF – 1000 pF`) soldered across two lugs of the
volume knob!

> **Play while you read!** Open the offline
> [Lab 9 Interactive Animation](../interactive/tube-volume-bright-cap-lab.html)
> to turn the volume knob from `100%` to `50%`, watch `R_th` peak right at
> halfway, and test a `120 pF` neutral Treble Bleed vs. a `1000 pF` Fender
> Bright Switch!

---

## 1. First: Why Do Some Amps Need 1 Tube Stage While Others Need 3?

Before you even reach the volume knob, notice how wildly different real audio
sources are in voltage! Every tube power stage (`EL34` / `EL84` / `300B`)
typically needs **`~10 – 25 V`** of AC swing on its grid to reach full power:

| Audio Source | Typical Voltage (`Vrms`) | Gain Needed to Hit `15 V` | Preamp Stages Required |
| --- | ---: | ---: | --- |
| **Vinyl Phono Cartridge (MM)** | **`~5 mV`** | **`~3,000×` (`~70 dB`!)** | 2–3 `ECC83` stages + RIAA EQ ([Lab 11](tube-riaa-phono-junior-guide.md)) |
| **Dynamic Microphone** | **`~10 mV`** | **`~1,500×` (`~64 dB`)** | Step-up transformer + 2 `ECC83` stages |
| **Electric Guitar Pickup** | **`~150 mV`** | **`~100×` (`~40 dB`)** | 1–2 `ECC83` stages (3–4 stages for high-gain rock!) |
| **HiFi DAC / CD / Phone Line-Out** | **`~1.0 – 2.0 V`** | **`~10×` (`~20 dB`)** | Just **1** clean triode stage (`12AU7` / `ECC83`)! |

*Junior takeaway:* Plugging a `1 V` HiFi DAC straight into a high-gain guitar
input slams the very first `ECC83` into immediate clipping — while plugging a
`5 mV` turntable into a `1 V` Line input is practically silent!

![Lab 9 schematic showing a 1 MOhm volume pot feeding Stage 2 Miller capacitance with a Bright Cap leaping over R_top to restore treble.](../figures/tube-lab-volume-bright-diagram.svg)

---

## 2. Why Halfway Volume (`50%`) Is the Worst Treble Killer!

A Volume knob is just **one resistor split into two halves** by a moving wiper:
- **`R_top = (1 − α) × R_pot`** (between input and wiper).
- **`R_bot = α × R_pot`** (between wiper and ground).

When you look backward from the next tube's grid into the wiper, the pot's
effective source resistance (**Thevenin resistance**) is `R_top` in parallel
with `R_bot`:

```text
R_th  =  R_top ∥ R_bot  =  α × (1 − α) × R_pot
```

Check three knob positions on a **`1 MΩ` (`1000 kΩ`)** guitar volume pot:
- **At `100%` (Volume on 10):** `R_top = 0 Ω` → **`R_th = 0 Ω`**! Zero treble
  loss — full sparkle!
- **At `50%` (Halfway!):** `R_top = 500 kΩ`, `R_bot = 500 kΩ` → **`R_th = 250 kΩ`
  (MAXIMUM!)** Driving an `ECC83`'s `100 pF` Miller input capacitance creates a
  low-pass filter right at:
  ```text
  f_high  =  1 ÷ (2π × 250 kΩ × 100 pF)  =  6.37 kHz!
  ```
  By `10 kHz`, your bright guitar shimmer has already plunged **`−5.4 dB`**!
- **Why HiFi preamps use `50 kΩ` or `100 kΩ` pots instead of `1 MΩ`:**
  At `50%` rotation, a **`100 kΩ`** HiFi pot peaks at only **`25 kΩ`** — pushing
  `f_high` all the way out to **`63.7 kHz`** (`10×` higher, dead flat across
  all human hearing!).

![Lab 9 plot showing pot Thevenin resistance peaking at 250 kOhm for a 1 MOhm guitar pot versus 25 kOhm for a 100 kOhm HiFi pot on the left, and normalized treble response with 0 pF, 100 pF bleed, and 680 pF bright cap on the right.](../figures/tube-lab-volume-bright-plot.svg)

---

## 3. How a Tiny "Bright Cap" (`C_bright`) Solves It (and Creates Fender Sparkle!)

Solder one tiny capacitor **`C_bright`** directly across the top half of the
volume pot (`R_top`, from input lug to wiper lug):
- **Bass & mids** ignore `C_bright` and obey the regular volume divider.
- **High treble** jumps right *over* `R_top` through `C_bright`, counteracting
  the `C_load` treble loss on the bottom half!

### The Magic Exact-Flat Formula (Compensated Divider)

When the RC time constant of the top equals the RC time constant of the bottom:

```text
R_top × C_bright  =  R_bot × C_load     →     C_bright  =  C_load × α ÷ (1 − α)
```

- **At `50%` (`α = 0.5`) with `C_load = 100 pF`:** Picking **`C_bright = 100 pF`**
  makes the volume pot **100% frequency-flat (`0.0 dB` from `20 Hz` to `40 kHz`!)**
  just like a calibrated `10×` oscilloscope probe!
- **Make `C_bright` bigger (`500 – 1000 pF`):** Now treble jumps *ahead* of
  bass whenever you turn the volume down below `7`, creating a **`+8` to `+12 dB`**
  high-end sparkle boost — the exact secret behind the famous **Fender Twin
  Reverb "Bright Switch"** and **Marshall "Bright Channel"**!

---

## 4. Guided Exercises in Interactive Lab 9

Open [tube-volume-bright-cap-lab.html](../interactive/tube-volume-bright-cap-lab.html)
and test all four stories:

1. **Volume on 10 (`Story 1`):** Notice `R_th ≈ 0 Ω` and the treble line stays
   flat at `0.0 dB`.
2. **Halfway Muddy Loss (`Story 2`):** Set Volume to `50%` on a `1 MΩ` pot with
   `C_bright = 0 pF`. Watch `R_th` hit **`250 kΩ`** and the `10 kHz` treble
   meter drop to **`−5.4 dB`**! *(Bonus: slide `R_pot` down to `100 kΩ` like a
   HiFi preamp and watch the mud vanish immediately!)*
3. **Neutral Treble Bleed (`Story 3`):** Keep Volume at `50%` (`1 MΩ` pot) and
   add **`C_bright = 100 – 120 pF`**. Watch the teal Bode line snap right back
   to **ruler-flat `0.0 dB`**!
4. **Fender Bright Switch (`Story 4`):** Turn Volume down to `30%` and flip
   `C_bright` up to **`1000 pF`**. Watch the curve shoot up `+10 dB` above
   `1 kHz` — instant glassy clean sparkle at bedroom volumes! Now turn Volume
   back up toward `100%` and watch the bright boost automatically fade away as
   `R_top` shrinks to `0 Ω`!

---

## 5. Run It Yourself in SPICE (Compare `0 pF` vs. `100 pF` vs. `680 pF`!)

```spice
Volume pot at 50% (1 MOhm) driving ECC83 Miller input (100 pF)
VIN in 0 AC 1

* Pot split at 50%: RTOP = 500k, RBOT = 500k
RTOP in wiper 500k
RBOT wiper 0  500k

* Try swapping CBRIGHT: 0.01p (off) | 100p (flat bleed!) | 680p (Bright Switch!)
CBRIGHT in wiper 100p

* Next ECC83 tube's Miller input capacitance (~100 pF)
CMILLER wiper 0 100p

.AC DEC 25 20 40k
.PRINT AC VDB(wiper)
.END
```

---

## 6. Quick Junior FAQ

- **Why do guitar amps use `1 MΩ` volume pots if `100 kΩ` loses less treble?**
  Because a passive guitar pickup (or a high-impedance `ECC83` tone stack from
  [Lab 4](tube-guitar-overdrive-junior-guide.md)) has a high source impedance
  itself (`50–250 kΩ`). Putting a low `50 kΩ` pot directly behind a guitar
  pickup loads down the pickup's resonant peak and kills output level — so
  guitar amps use `500 kΩ – 1 MΩ` pots and fix the treble loss with bright caps!
- **Why do real volume knobs use "Audio / Log Taper" (`A500K`) instead of Linear (`B500K`)?**
  Human ears hear loudness **logarithmically**! A linear pot jumps from quiet
  to almost full blast between `0` and `2` on the dial, leaving `3` through `10`
  feeling barely louder. An Audio-taper pot stays around `10–15%` resistance at
  halfway rotation so every notch on the dial sounds smoothly louder!
- **Why does my bright switch sound harsh/ice-picky at volume `2`, then disappear at volume `9`?**
  Because at low volume (`α = 0.2`), `C_bright` is much bigger than the flat
  balance value `C_load × 0.2/0.8`, giving a huge `+12 dB` treble boost. Near
  full volume (`α = 0.95`), `R_top` is tiny and shorts right across `C_bright`,
  so the bright cap turns itself off automatically!
