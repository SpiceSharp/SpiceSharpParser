# Lab 15 Guide: Oversampling (`1×` / `2×` / `4×`) & Aliasing — Why Tube Harmonics Fold Into "Digital Fizz"

[Open Interactive Lab 15](../interactive/tube-aliasing-oversampling-lab.html) · [All 18 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 14: Blocking Distortion](tube-blocking-distortion-junior-guide.md) · [Lab 16: Schur MNA Trick →](tube-schur-mna-junior-guide.md)

**Almost every beginner in digital audio asks this question at least once:**
*"Human ears can only hear up to `20 kHz`, and a `48 kHz` soundcard already
captures everything up to `24 kHz`. So why on earth would running SPICE `.TRAN`
at `96 kHz` (`2×`) or `192 kHz` (`4×`) make a `3.5 kHz` guitar note sound
cleaner?!"*

The answer is **nonlinear harmonic folding (aliasing)** — the #1 culprit behind
harsh, metallic "digital fizz" in naive amp simulators!

> **See & hear it live!** Open the offline
> [Lab 15 Interactive Playground](../interactive/tube-aliasing-oversampling-lab.html),
> drag the pitch slider, and click **🔊 Hear High Bend Sweep** at `1×` vs. `4×`!

---

## 1. The Racquetball Wall Analogy (`f_Nyquist = fs ÷ 2`)

Linear circuits (resistors, capacitors, EQ filters) **never invent new
frequencies** — put a `3.5 kHz` sine wave in, and only `3.5 kHz` comes out.

A **nonlinear vacuum tube** is completely different! When an `ECC83` clips a
high `3.5 kHz` electric guitar bend, it manufactures a whole staircase of
overtones (`H2`, `H3`, `H4`, `H5`, ...):
- `H1 = 3.5 kHz`, `H2 = 7.0 kHz`, `H3 = 10.5 kHz`, ..., `H6 = 21.0 kHz` — all
  safely below `48 kHz`'s **`24.0 kHz` Nyquist speed limit**!
- **Wait — what happens to `H7`, `H8`, `H9`, `H10`, `H11`?!**
  In a real glass vacuum tube, `H7 (24.5 kHz)` and `H9 (31.5 kHz)` simply float
  harmlessly above human hearing (`> 20 kHz`).
  **In a `48 kHz` digital simulation, `24 kHz` acts like a hard concrete
  racquetball wall!** Every harmonic above `24 kHz` **bounces backward** into
  your audible `0–20 kHz` hearing range:

```text
f_aliased  =  | 48 kHz - f_true |

  H7  = 24.5 kHz  -->  bounces back to  23.5 kHz
  H8  = 28.0 kHz  -->  bounces back to  20.0 kHz  (audible!)
  H9  = 31.5 kHz  -->  bounces back to  16.5 kHz  (loud & out of tune!)
  H10 = 35.0 kHz  -->  bounces back to  13.0 kHz  (clashes with your chord!)
  H11 = 38.5 kHz  -->  bounces back to   9.5 kHz  (right in your ear's peak sensitivity!)
```

Even worse: when you bend your guitar string **up** in pitch (`3.5 → 3.7 kHz`),
the true harmonics move **up**, while the bounced alias ghosts move **down**
(`16.5 → 14.7 kHz`) — creating an unmistakable, metallic **"laser-siren fizz"**
underneath your note!

![Lab 15 plot showing true teal tube harmonics versus folded orange alias spikes for a clipped 3.5 kHz note at 48 kHz on the left, and showing over 45 dB of audible fizz suppression with 2x and 4x oversampling on the right.](../figures/tube-lab-aliasing-oversampling-plot.svg)

![Lab 15 signal-flow diagram comparing 48 kHz aliasing foldback against 4x oversampled 192 kHz tube clipping with anti-alias filtering.](../figures/tube-lab-aliasing-oversampling-diagram.svg)

---

## 2. How `2×` (`96 kHz`) and `4×` (`192 kHz`) Oversampling Cures Fizz

Oversampling pushes that Nyquist racquetball wall **far out into ultrasonic
space** before downsampling back to your `48 kHz` headphones:

1. **Step SPICE `.TRAN` at `2×` (`96 kHz`, `dt = 10.42 µs`) or `4×` (`192 kHz`,
   `dt = 5.21 µs`):**
   - At `4×` (`192 kHz`), Nyquist is all the way out at **`96 kHz`**!
   - Now `H7 (24.5 kHz)`, `H9 (31.5 kHz)`, all the way up to **`H27 (94.5 kHz)`**
     never hit the wall at all — and by `H28`, the tube's smooth `C¹` curve and
     `1.6 pF` Miller capacitance (`CGP`) have naturally rolled harmonics down
     into silence!
2. **Low-Pass Filter at `~20 kHz` (Anti-Alias Decimation Filter):**
   Shave off everything above `20 kHz` *while still at `192 kHz`*.
3. **Keep Every `4th` Sample (`192 kHz → 48 kHz`):**
   Nothing is left above `24 kHz` to fold back — leaving **pure, silky-smooth
   analog tube harmonics**!

| Live `.TRAN` Rate Mode in `TubeAudioStudio` | Internal SPICE Step `dt` | Nyquist Wall | Audible Alias Fizz (`3.5 kHz` bend) | 3-Tube Crunch CPU (`DK-MNA`) |
| --- | --- | --- | --- | --- |
| **`¼× Eco` / `½× Safe` (`12 / 24 kHz`)** | `83.3 / 41.7 µs` | `6 / 12 kHz` | Economy / pure `SpiceSharp` 5-tube fallback | `~3% / ~6%` |
| **`1× Native` (`48 kHz`)** | `20.83 µs` | `24 kHz` | `~ −27 dBc` *(audible on high bends)* | `~10–11%` |
| **`Auto / 2× Hi-Res` (`96 kHz`)** | `10.42 µs` | `48 kHz` | `~ −51 dBc` *(clean studio default!)* | `~19%` |
| **`4× Ultra` (`192 kHz`)** | `5.21 µs` | `96 kHz` | **`< −74 dBc` *(virtually alias-free!)* ** | `~36–37%` |

---

## 3. Guided Exercises in Interactive Lab 15

Open [tube-aliasing-oversampling-lab.html](../interactive/tube-aliasing-oversampling-lab.html)
and try these four experiments:

1. **Watch aliases move backward:** Select **`1× (48 kHz)`** and slowly drag
   **Note Fundamental Pitch `f₀`** from `2,500 Hz` up to `4,500 Hz`. Watch the
   teal true harmonics march right while the orange `H8↩`, `H9↩`, `H10↩` stems
   march *left* across your spectrum!
2. **Take the blind ear test:** Click **Story 1 (`1×`)** → **🔊 Hear High Bend
   Sweep**. Hear that descending robotic whistle underneath the upward pitch
   bend? Now click **Story 3 (`4× 192 kHz`)** → **🔊 Hear High Bend Sweep** —
   the robotic whistle is **100% gone**!
3. **Check low bass notes:** Click **Story 4 (`330 Hz`)**. Even at `1×`, `H20`
   is only `6.6 kHz`, explaining why aliasing mostly bites high lead notes and
   cymbal/treble transients.

---

## 4. Run It Yourself in SPICE (`.TRAN` + `.FOUR` Harmonic Roll-Off Check)

Notice how `ECC83`'s built-in Miller capacitance (`CGP = 1.6 pF` × gain ≈
`100 pF` input Miller cap) plus a `68 kΩ` grid stopper naturally tames ultrasonic
harmonics when simulated at `192 kHz` (`dt = 5.208 µs`):

```spice
High-note 3.5 kHz ECC83 overdrive simulated at 4x Ultra (192 kHz) FixedTrap
.INCLUDE "standard-analog.lib"
.OPTIONS METHOD=FIXEDTRAP
VB b 0 250
VIN in 0 SIN(0 2.5 3500)
RSTOP in g 68k
RP b p 100k
RK k 0 1.5k
CK k 0 22u
X1 p g k ECC83
.TRAN 5.208u 4m
.FOUR 3500 V(p)
.MEAS TRAN p_pp PP V(p) FROM=2m TO=4m
.END
```

---

## 5. Beginner FAQ

- **Does a `4.5 kHz` guitar speaker cabinet filter AFTER a `48 kHz` clipper remove aliasing?**
  **No!** Once `H9 (31.5 kHz)` has already folded backward to `16.5 kHz` (or
  `H13 = 45.5 kHz` has folded all the way down to **`2.5 kHz`** right inside the
  speaker's passband!), no filter afterward can ever separate the folded fake
  tone from your real music. You must prevent folding *inside* the nonlinear
  step by oversampling first!
