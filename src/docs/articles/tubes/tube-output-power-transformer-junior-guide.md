# Lab 19 Guide: Output & Power Transformers for Tube Amps (Real Iron, Bandwidth, Taps & `VA` Sizing)

[Open Interactive Lab 19](../../interactive/tube-output-power-transformer-lab.html) · [Start Here: Power Tubes Junior Guide & Lab](power-tubes-junior-guide.md) · [Compare: Transistor vs. Tube Audio Guide](../audio/transistor-vs-tube-audio-junior-guide.md) · [All 19 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 18: Cold-Clippers & Pre-EQ](tube-cold-clipper-pre-eq-junior-guide.md) · [Hear All 20 Amps in Studio →](tube-audio-wave-lab.md)

**Look inside any real vacuum-tube amplifier and the two heaviest, most
expensive parts by far aren't the tubes — they are the two massive blocks of
laminated silicon steel and enameled copper wire bolted to the chassis:**

1. **The Output Transformer (`OPT`):** Sits between the power tubes and the
   speaker jack. In [Lab 3](tube-transformer-junior-guide.md) we treated it as
   an ideal `Z = N² × R_spk` gearbox — now we open the iron hood to see why
   real `OPT`s limit **deep bass (`L_pri`)**, limit **treble (`L_leak` + `C_w`)**,
   need a **paper air gap** in Single-Ended amps, and wire **`4 Ω / 8 Ω / 16 Ω`**
   speaker taps!
2. **The Power Transformer (`PT`):** Plugs into the `120 V / 230 V` wall outlet
   and supplies **every rail** inside the amp — high-voltage `B+`, glowing
   `6.3 V` tube heaters, and isolated `5.0 V` rectifier filaments. In
   [Lab 8](tube-power-supply-sag-junior-guide.md) we started from ideal AC
   sources — now we learn why a **`30 W` tube amp needs a `~195 VA` power
   transformer**, why capacitor-input rectifiers hammer copper with **`1.6–1.8×`
   RMS current spikes**, and why running a `60 Hz` transformer on `50 Hz` mains
   overheats its iron core!

> **Explore both transformers live!** Open the offline
> [Lab 19 Interactive Workbench](../../interactive/tube-output-power-transformer-lab.html)
> to sweep real `OPT` primary inductance, leakage, winding cap, and SE vs. PP
> core saturation — then switch to the **Power Transformer Sizer** to build a
> complete `B+`, heater, and `VA` budget with live secondary current spikes!

---

## If You're Still Confused, Start With These Six Sentences

1. **A real output transformer (`OPT`) is not ideal wire.** It has winding
   resistance, leakage inductance between windings, magnetizing inductance, and
   inter-winding capacitance; each one limits a different part of the audio band.
2. **Primary inductance sets the low-frequency limit.** If the primary has too
   little inductance at `20–50 Hz`, it draws magnetizing current and rolls off
   bass; single-ended amps also need an air gap to prevent DC core saturation.
3. **Leakage inductance and winding capacitance set the high-frequency limit.**
   Interleaving primary and secondary windings minimizes leakage and keeps
   treble flat; a poor winding layout rolls off early and can ring.
4. **The power transformer (`PT`) must supply every rail and heater.** Count the
   `B+` high-voltage winding, `6.3 V` (and sometimes `5 V`) heater windings,
   rectifier/filter losses, and capacitor-input current spikes; `VA` must cover
   all of them with thermal margin.
5. **`50 Hz` vs. `60 Hz` changes core flux.** A transformer designed for `60 Hz`
   run at `50 Hz` sees about `20%` higher peak flux and can saturate/buzz/overheat;
   core size and primary turns must be chosen for the lowest mains frequency.
6. **Physical layout matters.** Keep power and output transformers separated or
   mounted `90°` apart to reduce magnetic hum; use proper insulation, fusing,
   earth bonding, and thermal clearance for high-voltage safety.

### What This Lab Is NOT

- **Not "more iron always means better sound."** Excessive leakage/capacitance
  or poor interleaving can hurt treble; the winding geometry matters as much as
  iron weight.
- **Not just a voltage ratio.** Transformer impedance ratio is `N²`, and
  bandwidth/phase behavior depend on inductances and capacitances; a power
  transformer also has to survive inrush and ripple current.
- **Not "a 50 VA transformer is plenty for a 30 W amp."** Capacitor-input
  rectifiers draw sharp current spikes; `VA` ratings, winding RMS current, and
  thermal rise determine whether it survives.
- **Not "any air gap will do."** Single-ended DC bias needs a carefully chosen
  gap; too small saturates, too large loses inductance and bass.
- **Not a license to ignore safety.** Mains primaries, high-voltage `B+`, and
  large capacitors can kill; use fuses, bleeders, insulation, and proper
  enclosure grounding.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Lift a classic `30 W` vacuum-tube guitar or HiFi amp and your lower back
immediately asks: **"Why does this box weigh 45 pounds?!"**

Open the lid and you'll spot the culprits right away: **two massive iron-and-copper
bricks** bolted to the metal chassis. Beginners often assume they are the same
kind of part — they aren't! One is a **bicycle gearbox for music**, and the
other is a **miniature neighborhood power substation**:

### Brick #1: The Output Transformer (`OPT`) = A Bicycle Gearbox for Music
- A vacuum tube is like a **tall, lanky sprinter** — it loves pushing **HUGE
  voltage (`250 V`)** with a **tiny trickle of current (`0.05 A`)**.
- Your `8 Ω` loudspeaker is like a **heavy concrete wheelbarrow** — it wants
  **LOW voltage (`10 V`)** pushed by a **HUGE shove of current (`1.25 A`)**!
- Hook a sprinter straight to a wheelbarrow without gears and nobody moves!
  The **Output Transformer (`OPT`)** is a silent magnetic gearbox (`25.5` turns
  of wire on the tube side for every `1` turn on the speaker side) that swaps
  tall voltage into muscular speaker current!
- **Why does a REAL `OPT` cost `$150` and weigh `8` pounds instead of `$5`?**
  Four physical realities live inside real iron and copper:
  1. **Deep Bass Needs a Heavy Iron Flywheel (`L_pri`):** Slow `20 Hz` pipe-organ
     notes take a long time per wiggle. A skimpy little iron core gives up early
     and leaks bass away (`73 Hz` cutoff), whereas a big `45 H` HiFi core carries
     thunder all the way down to `16 Hz`!
  2. **Crisp Treble Needs Tightly Interleaved Gears (`L_leak` & `C_w`):** If the
     tube wire and speaker wire sit far apart on the bobbin, magnetic field
     leaks out like a sloppy, rattling bike chain — killing treble above `3 kHz`!
     HiFi builders wind thin alternating **sandwich layers (`P-S-P-S-P`)** so
     the gears mesh seamlessly past `60 kHz`!
  3. **Single-Ended Amps Need a Sheet of Paper Inside the Steel (`Air Gap`):**
     In a 1-tube amp, steady DC current magnetizes the iron `75%` full *before*
     you play a single note — like a parking lot already packed full of parked
     cars! Slipping a **`0.2 mm` sheet of kraft paper** between the steel pieces
     creates extra magnetic "parking spaces" so loud bass notes don't smash the
     steel into fuzzy distortion!
  4. **Speaker Taps (`4 Ω / 8 Ω / 16 Ω`) = Switching Bike Gears:** Different
     speaker cabinets need different gear ratios — so the secondary wire has
     extra exit taps spaced at `1 : 1.414 : 2` turns so the tube *always* feels
     its favorite `5.2 kΩ` load!

### Brick #2: The Power Transformer (`PT`) = Your Amp's Private Electrical Substation
- Your wall socket supplies `120 V` (North America, `60 Hz`) or `230 V` (Europe,
  `50 Hz`). A tube amp needs **three totally different voltages** all at once:
  1. **High-voltage `+350 V` `B+`** to push electrons through the tubes.
  2. **Low-voltage `6.3 V` at big amps (`3.6–5 A`)** to heat every glowing
     orange filament (like tiny car headlights!).
  3. **An isolated `5.0 V` winding** if you use a glass rectifier tube (`5AR4`),
     because its filament floats live at `+360 V`!
- **Wait — why does a `30 W` amp need a gigantic `~195 VA` Power Transformer?!**
  Imagine trying to fill a bucket at a drinking fountain:
  - First, tube amps are only `~50%` efficient (`30 W` to speaker = `~75 W` of
    DC `B+` power!).
  - Second, rectifier diodes do **NOT** drink smoothly! They wait until the
    very tip-top of each AC sine wave and take **frantic, gigantic `636 mA`
    gulps** in just `2 milliseconds`! Because wire heating grows with the
    **SQUARE** of current (`I² × R`), those sharp gulps heat the copper wire
    nearly **`3×` hotter** than smooth current — forcing you to oversize the
    `B+` winding by **`1.6–1.8×`** (`~125 VA`)!
  - Third, add **`~36 VA`** of pure glowing heater heat plus **`20%`** safety
    margin so you can actually touch the transformer without burning your hand
    = **`~195 VA`**!
- **And why does a `60 Hz` US transformer overheat on `50 Hz` European power?**
  Because `50 Hz` waves stay positive **`20%` LONGER** each half-cycle than
  `60 Hz` waves! Imagine holding a garden hose open `20%` longer into a bucket
  that was already `90%` full: magnetic flux overflows the iron's `1.5 Tesla`
  limit, making the transformer buzz loudly and cook itself!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Keep this cheat sheet handy whenever a transformer symbol appears below:

| Symbol / Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **`OPT`** | **Output Transformer** — wideband audio gearbox connecting high-voltage tube plates to your `4/8/16 Ω` speaker. | A precision multi-speed bicycle gearbox. |
| **`PT`** | **Power Transformer** — `50/60 Hz` mains substation converting wall power into `B+`, `6.3 V` heaters, and `5 V` rectifier power. | The big gray power transformer on your neighborhood utility pole. |
| **`VA` (Volt-Amps)** | Apparent AC power rating (`V_rms × I_rms`). Always bigger than output watts because of efficiency loss, heaters, and spiky rectifier current! | The total groceries you carry home, including boxes and peelings — not just the cooked dinner weight. |
| **`N` (Turns Ratio)** | Primary wire turns divided by secondary turns (`N = N_pri ÷ N_sec`). Voltage scales by `N`; **impedance scales by `N²`**! | Gear ratio: `25.5` pedal turns per `1` wheel turn. |
| **`L_pri`** (Henrys, `H`) | **Primary inductance** of the `OPT` winding. Bigger `L_pri` (`45 H` vs. `10 H`) reaches deeper sub-bass (`16 Hz` vs. `73 Hz`). | Weight of a spinning flywheel keeping slow notes rolling smoothly. |
| **`L_leak`** (millihenrys, `mH`) | **Leakage inductance** — stray magnetic field that misses the secondary coil. Acts like a series treble blocker (`15 mH` HiFi vs. `300 mH` cheap). | Sloppy slack in a loose bicycle chain that ruins rapid sprinting. |
| **`C_w`** (picofarads, `pF`) | **Winding capacitance** — hidden capacitor formed between adjacent copper wire layers (`150–600 pF`). Pairs with `L_leak` to create a high-frequency resonance `f_res`. | Tiny rubber bungee between gear teeth. |
| **`k` (Coupling Factor)** | How much magnetic field successfully reaches the secondary (`0` = none, `1.0` = perfect). HiFi interleaved `OPT`s hit `k = 0.9997`! | Percentage of engine power reaching the wheels without slipping. |
| **`R_pri` / `R_sec` (`DCR`)** | **DC Copper Resistance** of the thin primary wire (`80–250 Ω`) and thick secondary wire (`0.2–0.6 Ω`). Turns `5–15%` of audio watts into warm copper (`η = 85–95%`). | Friction inside a mechanical transmission. |
| **`P-S-P-S-P` Interleaving** | Winding primary (`P`) and secondary (`S`) in thin alternating sandwich layers instead of two separate blobs — slashes `L_leak` by `10–20×`! | Shuffling two decks of cards tightly together so every red card touches a black card. |
| **`SE` Air Gap vs. `PP` `CT`** | **Single-Ended (`SE`)** tubes send one-way DC through the iron (needs a `0.1–0.3 mm` paper gap!); **Push-Pull (`PP`)** splits DC opposite ways from a **Center Tap (`CT`)** so DC magnetism cancels to ZERO! | One kid pushing a merry-go-round sideways (`SE`) vs. two equal kids pushing opposite sides (`PP`, balanced!). |
| **`B_max` (Tesla, `T`)** | Peak magnetic flux density packed into the silicon steel core. Silicon steel saturates near `~1.5 T` — go past it and iron turns into a fuzzy, buzzing heater! | How full a water bucket is before it splashes over the rim (`1.5 T` = full brim!). |
| **`A_core`** | Cross-sectional area of the steel center leg inside the bobbin. Bigger steel leg = lower `B_max` = handles louder, deeper bass cleanly! | Width of the water bucket. |
| **`Vrms` vs. `Vpk`** | `Vrms` is the steady-heat average wall voltage (`120 Vrms`); `Vpk` is the actual tall tip of the sine wave (`120 × 1.414 = 169.7 Vpk`). | Average sea depth (`Vrms`) vs. the tallest wave crest (`Vpk`). |
| **`I_rms` vs. `I_DC`** | `I_DC` is steady average load current (`150 mA`); `I_rms` measures **heating power** (`I_rms² × R`). Short tall spikes make `I_rms` `1.6–1.8×` bigger than `I_DC`! | Walking `3 mph` steadily vs. sprinting `12 mph` for 15 seconds then stopping — same distance, WAY more sweat! |
| **Choke-Input (`L` first)** | Putting a heavy iron inductor ("choke") right after the diodes instead of a giant cap — turns `636 mA` spikes into calm `150 mA` flat waves (`2.5×` cooler PT!). | A soft shock-absorbing funnel that turns sudden splashes into a smooth trickle. |
| **`90°` Orthogonal Mounting** | Bolting the `PT` and `OPT` cores at a **right angle (`90°`)** to each other on the chassis so `PT` stray hum cannot leak into the `OPT`! | Holding two magnets sideways so they stop pulling on each other. |
| **`.TRAN ... UIC` & `IC=340`** | SPICE shortcuts: `IC=340` pre-charges `C1` to `340 V` at time zero, and `UIC` ("Use Initial Conditions") skips the slow 1-second warm-up so simulation settles instantly! | Starting a video clip right when the music begins instead of watching 5 minutes of loading screen. |

</details>

---

## Visual Summary: How to Read the Transformer Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [OPT and PT schematic](../../figures/tube-lab-output-power-transformer-diagram.svg) | Real Steinmetz `OPT` with `Rpri`, `Lleak`, `Cw`, `Lpri`, and `4/8/16 Ω` taps beside a three-winding tube power transformer | Left: find each parasitic around the ideal transformer — resistance in series, leakage in series, capacitance across windings, magnetizing inductance across primary. Right: identify the mains primary and the separate `B+`, heater, and rectifier windings. |
| [Bandwidth and current plot](../../figures/tube-lab-output-power-transformer-plot.svg) | Left: real `OPT` Bode bandwidth for HiFi interleaved, guitar `10 H`, and un-interleaved `k = 0.990` designs. Right: power-transformer capacitor-input RMS current spikes versus choke input | Left: read log frequency horizontally and dB vertically; bass rolls off when `Lpri` is too small, treble rolls off when leakage/capacitance is too high. Right: compare RMS current bars — capacitor input draws sharp spikes far above DC load current. |
| [Transformer anatomy diagram](../../figures/tube-lab-output-power-transformer-anatomy-diagram.svg) | Interleaved P-S-P-S-P windings, single-ended paper air gap vs. push-pull E-I laminations, and `90°` PT-to-OPT mounting | Match the physical geometry to the parasitic model: interleaving reduces leakage; the air gap controls saturation in SE; orthogonal mounting reduces magnetic hum pickup. |

**How to read the OPT Bode plot:** the flat middle is the passband. The
left-hand roll-off is set by primary inductance and load resistance; the
right-hand roll-off is set by leakage inductance and winding capacitance.
Interleaving pushes the treble corner higher; more primary inductance pushes
the bass corner lower. **How to read the power-transformer current plot:** a
capacitor-input rectifier draws short high-current spikes near mains peaks, so
its RMS winding current (and heating) is much higher than the DC output
current; choke-input filters smooth that current and lower the required `VA`.

---

## 1. The Two Iron Blocks Analogy (Engine Gearbox vs. Main Power Substation)

Never confuse the two transformers on a tube-amp chassis — they are engineered
for completely opposite jobs:

| Feature | Output Transformer (`OPT`) | Power Transformer (`PT`) |
| --- | --- | --- |
| **Job** | Impedance gearbox: high-`V` tube plate → low-`Z` speaker | Mains substation: `120/230 V` wall AC → `B+`, `6.3 V` heaters, `5 V` rect |
| **Operating frequency** | Wideband audio: **`20 Hz – 20+ kHz`** (1,000:1 span!) | Single fixed mains frequency: **`50 Hz`** or **`60 Hz`** |
| **Winding layout** | **Interleaved** primary/secondary sandwiches (kills leakage!) | Separate isolated bobbins (safety insulation `> 1,500 V`) |
| **DC bias current** | **SE:** 50–100 mA DC (needs air gap!) · **PP:** DC cancels in CT | Pure AC on primary; pulsed charging current on HV secondary |
| **Main failure mode** | Unplugged speaker → inductive flyback arc; cheap iron → no bass/fizz | Undersized `VA` or `60 Hz` iron on `50 Hz` → hot, buzzing, shorted turns |

![Lab 19 side-by-side schematics of a real Steinmetz OPT with Rpri, Lleak, Cw, Lpri, and 4/8/16-ohm taps alongside a 3-winding tube power transformer.](../../figures/tube-lab-output-power-transformer-diagram.svg)

---

## 2. Inside a Real Output Transformer (`OPT`): The Four Parasitics

An ideal transformer (`K = 1.0`, infinite `L_pri`) has flat frequency response
from `0.001 Hz` to `100 MHz`. A **real** output transformer is modeled by the
**Steinmetz equivalent circuit** — just four real-world parts wrapped around
the ideal `N : 1` turns ratio:

1. **Primary Inductance `L_pri` → Bass Cutoff (`f_low`):**
   At low frequencies, the primary winding's inductive reactance
   `X_L = 2π f L_pri` drops and shunts audio current away from the speaker.
   Because the tube's internal plate resistance `r_p` sits in parallel with the
   reflected load `Z_p`, the effective driving resistance is `R_eq = r_p || Z_p`:
   ```text
   f_low (-3 dB)  =  R_eq / (2π · L_pri)    where  R_eq = (r_p × Z_p) / (r_p + Z_p)
   ```
   - **Pentode `EL84`** (`r_p ≈ 38 kΩ`, `Z_p = 5.2 kΩ` → `R_eq ≈ 4.57 kΩ`):
     - Budget `10 H` guitar `OPT` → **`f_low ≈ 73 Hz`** (tight, punchy guitar bass!).
     - Big `45 H` HiFi `OPT` → **`f_low ≈ 16 Hz`** (deep pipe-organ sub-bass!).
   - **Triode `300B`** (`r_p ≈ 700 Ω`, `Z_p = 3.0 kΩ` → `R_eq ≈ 568 Ω`): needs
     `8×` *less* inductance (`~5 H`) to reach `18 Hz` — low-`r_p` triodes make
     bass much easier!

2. **Leakage Inductance `L_leak` & Winding Capacitance `C_w` → Treble Roll-Off (`f_high`):**
   Not 100% of the primary magnetic field passes through the secondary coil.
   The stray flux acts like a series inductor **`L_leak = (1 − k²) · L_pri`**,
   forming a 2nd-order low-pass filter with the inter-winding capacitance `C_w`
   (`150–600 pF`):
   ```text
   f_high (leakage)  ≈  (r_p + Z_p) / (2π · L_leak)    |    f_res  =  1 / (2π √(L_leak · C_w))
   ```
   - **Why HiFi `OPT`s are interleaved:** Splitting the primary and secondary
     into alternating layers (`P-S-P-S-P`) raises coupling from `k = 0.990`
     (`L_leak ≈ 300 mH`, treble dead by `~3 kHz`!) to **`k = 0.9997`**
     (`L_leak ≈ 27 mH`, flat past **`60 kHz`**!). Wide ultrasonic bandwidth is
     essential when using global negative feedback ([Lab 6](tube-nfb-damping-junior-guide.md))
     so phase shift doesn't turn feedback into ultrasonic oscillation!

3. **Copper Winding Resistance (`R_pri`, `R_sec`) → Insertion Loss (`η`):**
   Thin primary wire has `R_pri ≈ 80–250 Ω` and thick secondary wire has
   `R_sec ≈ 0.2–0.6 Ω`. Together they burn **`5–15%`** of your output watts as
   warmth (`η ≈ 85–95%`).

4. **Single-Ended (`SE`) Air Gap vs. Push-Pull (`PP`) Flux Cancellation:**
   - **Single-Ended (`EL84`, `300B`):** The tube's `50–90 mA` DC idle current
     flows *one way* through the primary, magnetizing the iron core toward
     saturation! Builders stack all `E` laminations on one side and all `I`
     laminations on the other with a **`0.1–0.3 mm` insulating paper gap** to
     prevent DC saturation — at the cost of a heavier core for the same `L_pri`.
   - **Push-Pull (`EL34`, `6L6GC`):** DC current enters the **Center Tap (`CT`)**
     and splits in **opposite directions** through the two primary halves. Their
     DC magnetic fields **cancel to zero**, so `PP` cores use interleaved `E-I`
     laminations with **no air gap** — yielding huge inductance from compact iron!
   - **Faraday's Bass Saturation Rule:** Core flux density scales inversely with
     frequency (**`B_max ∝ V_rms / (f · N · A_core)`**). Loud low notes
     (`40–82 Hz`) push magnetic flux highest — which is why small vintage guitar
     `OPT`s gently saturate on heavy bass riffs ("iron bloom")!

> **Everyday Intuition & Worked Real-World Examples — Why Good Tube Transformers Weigh 10 Pounds!**
> * **Why a Single-Ended `OPT` Needs a Paper Air Gap = Leaving Room in a Full Parking Lot:** In a 1-tube Class-A amp, `70 mA` of steady DC magnetizes the steel core almost full *before* a single musical note arrives! Slipping a **`0.2 mm` sheet of kraft paper** into the iron path stores magnetic energy inside the paper gap so loud bass notes don't saturate the steel into fuzzy mush!
> * **Why a `30 W` Tube Amp Needs a `~195 VA` Power Transformer (Worked Budget!):**
>   Beginners often ask: *"If the speaker only gets `30 W`, why is the power transformer rated near `200 VA`?!"* Add up what the wall plug actually feeds:
>   1. **Efficiency + DC heat (`~50%` Class AB):** `30 W` audio needs `~60–75 W` of DC `B+` power.
>   2. **Capacitor-input charging spikes (`×1.6–1.8` RMS factor!):** Rectifier diodes only conduct in brief, sharp gulps near the sine peak, heating the copper wire `1.7×` harder → **`~120 VA`** just for the `B+` winding!
>   3. **Glowing tube heaters (`6.3 V` @ `4–5 A` + `5 V` rectifier @ `3 A`):** Adds **`~45 VA`** of pure filament heat!
>   4. **`20%` thermal safety margin:** Total ≈ **`~195 VA`** — the real reason boutique tube amps feel like lifting a bowling ball!

### Multi-Tap Secondaries (`4 Ω / 8 Ω / 16 Ω`)

Because reflected impedance scales with **`N²`** (`Z_p = N² × R_spk`), keeping
the exact same primary impedance across `4 Ω`, `8 Ω`, and `16 Ω` cabinets simply
scales secondary turns by **`1 : √2 : 2`** — and SPICE secondary inductance by
**`1 : 2 : 4`**:

| Speaker Tap | Turns Ratio (vs. `4 Ω`) | SPICE `L_sec` (for `Z_p = 5.2 kΩ`, `L_pri = 20 H`) |
| :---: | :---: | :---: |
| **`4 Ω`** | `1.000×` (`N = 36.1`) | `20 H ÷ 1300 = 15.38 mH` |
| **`8 Ω`** | `1.414×` (`N = 25.5`) | `20 H ÷ 650 = 30.77 mH` *(2× the `4 Ω` inductance)* |
| **`16 Ω`** | `2.000×` (`N = 18.0`) | `20 H ÷ 325 = 61.54 mH` *(4× the `4 Ω` inductance)* |

![Lab 19 plot showing real output transformer Bode bandwidth across HiFi interleaved, guitar 10 H, and un-interleaved k=0.990 designs on the left, and power transformer capacitor-input RMS current spikes versus choke-input current on the right.](../../figures/tube-lab-output-power-transformer-plot.svg)

---

## 3. Inside a Real Power Transformer (`PT`): Windings, `VA` Sizing & The `1.6×` Trap

A beginner designing a **`30 W` push-pull `EL34` amplifier** often asks: *"My
amp outputs 30 watts, so can I buy a 50 VA power transformer?"*
**No — a 50 VA transformer would melt inside 15 minutes!** Here are the four
rules that determine the real power transformer rating:

### Rule 1: Count All Three Secondary Windings
1. **High-Voltage (`HV`) `B+` Secondary:** e.g. **`280–0–280 Vrms`** (center-tapped
   for full-wave tube rectifier or 2 silicon diodes) or **`280 Vrms`** (for a
   4-diode bridge).
2. **`6.3 Vrms` Heater Winding:** Powers every tube filament in parallel! Add
   every tube's datasheet heater current (`I_f`):
   - `2 × ECC83` (`0.3 A` each = `0.6 A`) + `2 × EL34` (`1.5 A` each = `3.0 A`) = **`3.6 A`** (`22.7 VA` → specify a **`6.3 V / 4.5 A`** winding!).
   - Many `PT`s include a **`3.15–0–3.15 V` center tap** grounded to the
     chassis (or elevated to `+40 V DC`) so `50/60 Hz` AC heater hum cancels out!
3. **`5.0 Vrms` Rectifier Filament Winding *(when using `5AR4` / `5U4GB`)*:**
   Directly-heated tube rectifiers have their cathode connected straight to the
   heater, so that `5 V` winding floats live at **`+360 V DC`**! It MUST be an
   independent, high-voltage-insulated winding (`5 V / 2–3 A`) — **never**
   share it with the `6.3 V` heaters!

### Rule 2: Capacitor-Input Current Spikes Multiply Required `VA` by `1.6–1.8×`!
Look at the right panel of the figure above. In a **capacitor-input** supply
(`C1` right after the rectifier diodes), the diodes stay OFF for most of the
AC sine wave and slam ON only during brief peaks — gulping **`~636 mA` spikes**
just to sustain a steady `150 mA` DC load!

Copper heating depends on **`I_rms² × R`**, not average DC current. Those narrow
charging gulps push the HV winding's RMS current up to **`1.6–1.8× I_DC`**:

| Rectifier Topology | Loaded `V_DC` (approx.) | HV Winding `I_AC_rms` | Required HV `VA` Multiplier |
| --- | :---: | :---: | :---: |
| **Full-Wave Center-Tap (Cap Input)** | `~1.25–1.35 × V_half` | `~1.2 × I_DC` *(per half)* | **`~1.6–1.8 × (V_DC × I_DC)`** |
| **Full-Wave Bridge (Cap Input)** | `~1.25–1.35 × V_sec` | `~1.6–1.8 × I_DC` | **`~1.6–1.8 × (V_DC × I_DC)`** |
| **Full-Wave Choke-Input (`L` first)** | `~0.85–0.90 × V_sec` | **`~1.0 × I_DC`** | **`~1.11 × (V_DC × I_DC)`** *(coolest!)* |

### Rule 3: Worked `VA` Budget for a `30 W` Push-Pull `EL34` Amplifier
- **DC `B+` Load** (`360 V × 0.21 A` full-power AB1 average): `P_DC = 75.6 W` →
  Cap-input `HV` transformer **`VA_HV ≈ 1.65 × 75.6 ≈ 125 VA`** (`280–0–280 V @ 220 mA`).
- **`6.3 V` Heaters** (`3.6 A`, rated with margin at `4.1 A`): **`26 VA`**.
- **`5.0 V` `5AR4` Rectifier Filament** (`1.9 A`): **`10 VA`**.
- **Subtotal:** `161 VA` + **20% thermal headroom** = **`~195 VA` Power Transformer**!

### Rule 4: `50 Hz` vs. `60 Hz` Mains & Core Flux (`B_max`)
By Faraday's induction law, peak magnetic flux density inside the laminated iron
core is:

```text
B_max  =  V_rms / (4.44 · f_mains · N_pri · A_core)
```

Notice `f_mains` is in the **denominator**! Running a vintage **`60 Hz`-only**
North American transformer on **`50 Hz`** European mains increases core flux by
**`60 ÷ 50 = +20%`**, often pushing silicon steel past its **`~1.5 T` saturation
knee** — causing loud mechanical hum, spiked idle magnetizing current, and
dangerous overheating! Conversely, a `50/60 Hz`-rated transformer runs **`17%`
cooler in flux** on `60 Hz` mains.

---

## Slow-Motion Freeze-Frame: Follow ONE Musical Note in the `OPT` & ONE `60 Hz` Cycle in the `PT`!

Let's slow time down and walk through **every single multiplication and
subtraction** inside BOTH iron bricks — zero skipped steps!

### Part A — Freeze-Frame Inside the Real `OPT` (`5.2 kΩ : 8 Ω`, `N = 25.5`)

Watch three different musical notes — a midrange guitar note (`1,000 Hz`), a
deep pipe-organ pedal (`20 Hz`), and a sparkling cymbal shimmer (`20,000 Hz`) —
try to cross our real Steinmetz Output Transformer!

```text
Frame 1 — CLEAN MIDRANGE NOTE (1,000 Hz, 100 Vrms at Tube Plate, 20 H / 15 mH Interleaved OPT):
  Step 1 (Is L_pri big enough not to leak 1,000 Hz away?):
    Inductive reactance X_Lpri = 2 × 3.1416 × 1,000 Hz × 20 H = 125,664 Ω (125.7 kΩ!)
    Compare 125.7 kΩ shunt vs. 5.2 kΩ speaker load -> 24x bigger! Almost ZERO loss!

  Step 2 (Does leakage L_leak = 15 mH block 1,000 Hz?):
    Series reactance X_Lleak = 2 × 3.1416 × 1,000 Hz × 0.015 H = 94.2 Ω!
    Compare 94.2 Ω vs. 5,200 Ω load -> tiny 1.8% nudge! Music glides right through!

  Step 3 (Gearbox Voltage-Down / Current-Up Magic, N = 25.5):
    Ideal secondary voltage = 100.0 V ÷ 25.5 = 3.92 Vrms.
    Subtract copper resistance losses (R_pri = 120 Ω + R_sec = 0.25 Ω -> ~9% warm copper loss):
      Speaker receives ~3.70 Vrms!
    Speaker current:  3.70 V ÷ 8 Ω = 0.463 A  (463 mA muscular shove!)
    Tube current:     0.463 A ÷ 25.5 = 0.0181 A (only 18.1 mA tiny trickle from the tube!)

Frame 2 — DEEP BASS NOTE (20 Hz) ON EL84 (r_p = 38 kΩ, Z_p = 5.2 kΩ): 10 H Guitar vs. 45 H HiFi!
  Step 1 (Find combined parallel source/load resistance R_eq = r_p || Z_p):
    R_eq = (38,000 × 5,200) ÷ (38,000 + 5,200) = 197,600,000 ÷ 43,200 = 4,574 Ω (~4.57 kΩ).

  Step 2 (Compare 10 H Guitar OPT at 20 Hz):
    X_Lpri(20 Hz) = 2 × 3.1416 × 20 × 10 = 1,257 Ω!
    Uh-oh! 1,257 Ω is MUCH smaller than 4,574 Ω — L_pri shorts most 20 Hz bass to ground!
    Exact -3 dB bass cutoff:  f_low = 4,574 ÷ (2 × 3.1416 × 10) = 72.8 Hz (~73 Hz)!

  Step 3 (Upgrade to 45 H HiFi OPT at 20 Hz):
    X_Lpri(20 Hz) = 2 × 3.1416 × 20 × 45 = 5,655 Ω!
    Now 5,655 Ω is BIGGER than 4,574 Ω — full 20 Hz thunder sails cleanly into your woofer!
    Exact -3 dB bass cutoff:  f_low = 4,574 ÷ (2 × 3.1416 × 45) = 16.2 Hz (~16 Hz)!

Frame 3 — HIGH CYMBAL TREBLE (20,000 Hz, r_p = 2.5 kΩ, Z_p = 5.2 kΩ -> R_total = 7.7 kΩ):
  • Cheap Un-Interleaved OPT (L_leak = 300 mH = 0.300 H):
      X_Lleak(20 kHz) = 2 × 3.1416 × 20,000 × 0.300 = 37,699 Ω (37.7 kΩ giant brick wall in series!)
      Cutoff frequency:  f_high ≈ 7,700 ÷ (2 × 3.1416 × 0.300) = 4,085 Hz (~4.1 kHz)!
      At 20 kHz, treble has plummeted roughly -14 dB (80% of cymbal air GONE!).
  • Interleaved P-S-P-S-P HiFi OPT (L_leak = 15 mH = 0.015 H, C_w = 220 pF):
      X_Lleak(20 kHz) = 2 × 3.1416 × 20,000 × 0.015 = 1,885 Ω (small compared to 7,700 Ω!)
      At 20 kHz, treble stays within < 0.5 dB of 1 kHz — razor flat!
      Check ultrasonic resonance: f_res = 1 ÷ (2π × √(0.015 × 220e-12)) = 87.6 kHz (safely above hearing!).
```

### Part B — Freeze-Frame Inside the `120 V / 60 Hz` Power Transformer (`PT`) Across ONE `16.67 ms` Cycle!

Now freeze time inside Netlist B (`120 Vrms` mains → `280–0–280 Vrms` HV +
`6.3 Vrms` heaters) and see **with your own eyes** where the `636 mA` current
spikes and the `~195 VA` budget actually come from!

```text
Frame 1 — QUIET VALLEY BETWEEN WALL PEAKS (Time = 0 ms to 3 ms):
  • Wall mains is rising from 0 V toward +120 V, so HV winding hv_a is only at +200 V.
  • Meanwhile reservoir capacitor C1 (47 µF) is STILL charged up to +340 V DC!
  • Look across diode D1:  Left leg = +200 V,  Right leg = +340 V.
  • Since 200 V < 340 V, diode D1 is SLAMMED SHUT (I = 0.000 A!).
  • Your amplifier tubes keep sipping a steady 150 mA out of C1, slowly draining B+ down to ~336 V.

Frame 2 — THE VIOLENT 2-MILLISECOND CHARGING GULP (Time ≈ 4.17 ms, Top of 60 Hz Peak!):
  • Wall voltage hits its peak:  120 Vrms × 1.414 = 169.7 Vpk!
  • HV winding multiplies that by N = 280 ÷ 120 = 2.333:
      hv_a open-circuit peak = 169.7 V × 2.333 = +396.0 V!
  • The moment hv_a climbs past 337 V, diode D1 SLAMS WIDE OPEN!
  • Driving voltage difference = 396 V - 340 V = 56 V pushing through ~88 Ω total winding/diode resistance:
      Peak current spike  ≈  56 V ÷ 88 Ω  ≈  0.636 A  (636 mA — over 4x BIGGER than your 150 mA DC load!)

  WAIT — CHECK THE COPPER HEATING MATH (THE 1.6-1.8x VA TRAP!):
  • If 150 mA flowed smoothly all cycle:
      Copper heat = (0.150 A)² × 55 Ω = 0.0225 × 55 = 1.24 Watts.
  • Because 636 mA arrives in narrow 2 ms gulps, its true heating current is I_rms ≈ 1.7 × 0.150 = 0.255 A:
      Copper heat = (0.255 A)² × 55 Ω = 0.0650 × 55 = 3.58 Watts  (ALMOST 3x HOTTER COPPER!)
  • That is WHY a capacitor-input HV winding MUST be rated ~1.65x bigger in VA!

Frame 3 — OPPOSITE HALF-CYCLE (Time ≈ 12.5 ms) & THE STEADY 6.3 V HEATER BUS:
  • Now hv_a drops to -396 V (D1 shuts) while the other center-tapped half hv_b climbs to +396 V!
  • Diode D2 delivers the second 636 mA gulp — creating 120 Hz full-wave ripple on B+.
  • Meanwhile, the separate 6.3 V heater winding (N = 6.3 ÷ 120 = 0.0525) feeds pure resistive filaments
    (1.75 Ω -> 3.6 A smooth sine wave, ZERO spikes!).
  • Tiny copper drop across RHTR_DCR (0.08 Ω):  3.6 A × 0.08 Ω = 0.29 V  ->  6.3 V - 0.29 V ≈ 6.0 Vrms!

Frame 4 — BABY-STEP CHECK OF THE 195 VA BUDGET & 50 Hz OVERFLUX:
  1. B+ DC power (30 W Class AB1 amp):       360 V × 0.21 A      =  75.6 W DC
  2. Multiply by 1.65x cap-input RMS factor:  75.6 × 1.65        = 124.7 VA  (~125 VA)
  3. 6.3 V heaters (with margin at 4.1 A):    6.3 V × 4.1 A      =  25.8 VA  (~26 VA)
  4. 5.0 V 5AR4 rectifier filament (1.9 A):   5.0 V × 1.9 A      =   9.5 VA  (~10 VA)
  5. Add all three windings together:         125 + 26 + 10      = 161 VA
  6. Add 20% thermal cooling safety margin:   161 × 1.20         = 193.2 VA  (~195 VA Power Transformer!)

  AND CHECK 60 Hz CORE PLUGGED INTO 50 Hz MAINS:
  • Designed flux at 60 Hz:  B_max = 1.35 Tesla (safely below 1.50 T silicon-steel knee).
  • Plugged into 50 Hz:      1.35 T × (60 ÷ 50) = 1.35 × 1.20 = 1.62 Tesla! (OVER 1.50 T -> BUZZ & HEAT!)
```

---

## What If I Change a Part? (4 Concrete Everyday Scenarios & What You Actually Hear/See/Smell!)

### Scenario 1 — The Healthy Sweet Spot: Interleaved `OPT` + `195 VA` `50/60 Hz` `PT` Mounted `90°` Apart
- **What's happening:** The `OPT` has healthy `L_pri` for your music style
  (`10–20 H` guitar or `45 H` HiFi) and interleaved windings (`k ≥ 0.999`), the
  `PT` stays cool (`~45 °C` warm to the touch after 2 hours!) thanks to its
  `195 VA` rating, and `90°` orthogonal mounting keeps magnetic hum dead silent.
- **What you actually hear:** Dead-quiet background silence between songs,
  authoritative bass notes that hit cleanly without mush, and sparkling,
  effortless cymbals!

### Scenario 2 — Beginner Mistake #1: Turning On a Tube Amp With NO Speaker Plugged In (`R_spk = ∞ Ω`)!
- **What goes wrong:** You finish wiring your amp, flip the power and standby
  switches, and strum a guitar chord *without plugging a speaker cabinet or
  `8 Ω` dummy load into the speaker jack*!
- **What you actually see & hear:** First, dead silence from the room — then
  **CRACK! SNAP!** Bright purple lightning sparks jump inside your `EL34`/`KT88`
  tube sockets or burn straight through the `OPT`'s internal varnish! Why?
  Because an inductor's voltage equals **`V = L × (dI / dt)`**: with no speaker
  to absorb the magnetic energy stored in `L_pri`, the collapsing field kicks
  the plate voltage from `350 V` straight up past **`1,500–3,000 V`** in a
  millisecond!
- **The 1-step fix:** **NEVER** power up a tube amp without a real speaker or
  high-wattage `8 Ω` dummy load connected (and many smart builders wire a
  `100 Ω / 5 W` safety cliff-jack resistor across the speaker jack so an
  unplugged cable never leaves an open circuit!).

### Scenario 3 — Beginner Mistake #2: Buying a `50 VA` Power Transformer for a `30 W` Amp (or Running `60 Hz` Iron on `50 Hz` Mains!)
- **What goes wrong:** You think *"30 watts out, so a 50 VA transformer leaves
  20 VA to spare!"* — OR you import a vintage `1965` US `60 Hz`-only amp and
  plug it into `50 Hz` European power via a voltage step-down transformer (which
  fixes volts to `120 V`, **NOT** frequency from `50 Hz` back to `60 Hz`!).
- **What you actually hear, feel & smell:** A loud, angry **mechanical
  `50/60 Hz` rattle-buzz** vibrating right through the chassis, weak saggy
  volume, a transformer case too scorching hot to touch within `10 minutes`,
  the unmistakable sweet-acrid **smell of melting wax and copper varnish**, and
  finally a blown mains fuse (or a permanently shorted, dead transformer!).
- **The 1-step fix:** Always calculate the real `VA` budget (`1.65 × P_DC` for
  cap-input + all heater `VA` + `20%` margin → `~195 VA` for a `30 W` amp), and
  always buy a **`50/60 Hz`-rated** power transformer if you live in (or tour
  in) `50 Hz` countries!

### Scenario 4 — Beginner Mistake #3: Bolting the `PT` and `OPT` Parallel Side-by-Side (or Using an Ungapped `PP` Core in a Single-Ended Amp!)
- **What goes wrong (Two classic chassis/core traps):**
  - *Trap A (Parallel Mounting):* You bolt both transformers neatly lined up in
    the exact same direction because it looks tidy on the chassis.
    - **What you actually hear:** A stubborn, loud **`50/60 Hz` background hum**
      blaring from your speaker — **even when you turn the amp's Volume knob
      all the way to `0`!** (Because `PT` magnetic hum jumps straight across
      empty air into the `OPT` coils!)
    - **The 1-step fix:** Rotate the `OPT` **`90°` orthogonal** to the `PT`
      (before drilling chassis holes, power just the `PT` primary and plug
      headphones into the `OPT` secondary while rotating the `OPT` until the
      hum completely vanishes into silence!).
  - *Trap B (No Air Gap in a Single-Ended `EL84`/`300B` `OPT`):* You reuse a
    push-pull `OPT` (interleaved `E-I` laminations, zero air gap) on a 1-tube
    Single-Ended amp carrying `70 mA` DC.
    - **What you actually hear:** Weak, thin, **fuzzy, buzzy bass distortion**
      even at bedroom volume — because `70 mA` of one-way DC already saturated
      the ungapped steel core solid!
    - **The 1-step fix:** Single-Ended amps MUST use a **gapped SE output
      transformer** (`0.1–0.3 mm` insulating paper gap between all-`E` and all-`I`
      stacks) rated for at least your tube's idle DC mA!

---

![Physical transformer construction guide showing interleaved P-S-P-S-P windings, single-ended paper air gaps versus push-pull interleaved E-I laminations, and 90-degree orthogonal PT to OPT chassis mounting.](../../figures/tube-lab-output-power-transformer-anatomy-diagram.svg)

## 4. Guided Exercises in Interactive Lab 19

Open [tube-output-power-transformer-lab.html](../../interactive/tube-output-power-transformer-lab.html)
and explore all five guided stories:

1. **HiFi Interleaved `OPT` (`Story 1`):** `L_pri = 45 H`, `k = 0.9997`, `C_w = 220 pF`.
   Watch the Bode plot stay razor-flat from **`~16 Hz` past `60 kHz`**!
2. **Vintage Guitar `OPT` (`Story 2`):** `L_pri = 10 H`, `k = 0.996`, `C_w = 450 pF`.
   Watch bass roll off cleanly near **`~73 Hz`** while treble rounds off around
   `11 kHz` — natural speaker-friendly voicing!
3. **SE Air Gap vs. PP Core Saturation (`Story 3`):** Toggle **Single-Ended (No Gap)**
   vs. **Single-Ended (Gapped)** vs. **Push-Pull (CT)**. Watch `70 mA` DC bias
   shove the ungapped SE operating point hard into the flat core saturation cliff!
4. **`30 W` EL34 Power Transformer Sizer (`Story 4`):** Switch to **Power Transformer**
   mode, compare **Cap-Input** (`~636 mA` narrow spikes, `1.8×` RMS heating!)
   against **Choke-Input** (calm `±150 mA` square wave, `2.5×` less copper heat!),
   and read the full `HV + 6.3 V + 5 V` `VA` budget!
5. **`60 Hz` Transformer on `50 Hz` Mains (`Story 5`):** Flip mains from `60 Hz`
   to `50 Hz` on a `60 Hz`-only core — watch peak flux `B_max` jump `+20%` from
   `1.35 T` into the **`1.62 T` red saturation zone**!

---

## 5. Run Both Transformers in SPICE & C#

### A. Real Output Transformer Bandwidth & Leakage Sweep (`.STEP` + `.AC`)

Uses the classic Steinmetz equivalent model (`RPRI`, explicit leakage `LLEAK`,
winding capacitance `CW`, primary/secondary coupled inductors `LPRI`/`LSEC` with
`N = 25.5` for `5.2 kΩ : 8 Ω`, and secondary copper `RSEC`):

```spice
Real Output Transformer Bandwidth: Primary Inductance, Leakage & Winding Cap
.PARAM lpri=20 lleak=15m cw=220p
* Driven by Ultra-Linear / triode output stage (rp=2.5k) into 5.2 kOhm : 8 Ohm (N=25.5 -> Lsec=Lpri/650)
VIN in 0 DC 0 AC 1
RS in p_dcr 2.5k
RPRI p_dcr p_leak 120
LLEAK p_leak pri {lleak}
CW pri 0 {cw}
LPRI pri 0 {lpri}
LSEC sec 0 {lpri/650}
K1 LPRI LSEC 0.9999
RSEC sec spk 0.25
RSPK spk 0 8
.STEP PARAM lleak LIST 300m 60m 15m
.AC DEC 25 10 200k
.MEAS AC spk_1k   FIND VM(spk) AT=1k
.MEAS AC spk_20hz FIND VM(spk) AT=20
.MEAS AC spk_20k  FIND VM(spk) AT=20k
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Netlist A: Real Steinmetz `OPT`) (click to expand)</strong></summary>

| Line | SPICE Code | Plain-English Translation |
| :---: | :--- | :--- |
| **1** | `Real Output Transformer Bandwidth...` | **Title line.** Names our Steinmetz `OPT` test bench. |
| **2** | `.PARAM lpri=20 lleak=15m cw=220p` | **Three tunable iron knobs:** `20 H` primary inductance, `15 mH` leakage inductance, and `220 pF` winding capacitance! |
| **3** | `* Driven by Ultra-Linear...` | **Human comment** reminding us why `Lsec = Lpri ÷ 650` (check baby math: `5,200 Ω ÷ 8 Ω = 650`, and `√650 = 25.5 = N`!). |
| **4** | `VIN in 0 DC 0 AC 1` | **Test tone generator** sweeping a steady `1.0 V` AC sine wave from `10 Hz` to `200 kHz`. |
| **5** | `RS in p_dcr 2.5k` | **Represents our power tube's internal plate resistance (`r_p = 2.5 kΩ`)** — matching a `43%` Ultra-Linear `KT88`! |
| **6** | `RPRI p_dcr p_leak 120` | **Primary thin copper wire resistance (`120 Ω`)** — models real winding insertion loss. |
| **7** | `LLEAK p_leak pri {lleak}` | **Explicit series leakage inductor (`L_leak`)!** Sits right in the audio path, blocking high treble if the windings aren't interleaved! |
| **8** | `CW pri 0 {cw}` | **Winding capacitance (`220 pF`)** across the primary coil — forms the high-frequency resonant peak `f_res` with `LLEAK`. |
| **9** | `LPRI pri 0 {lpri}` | **Primary magnetizing inductance (`20 H`)** — sets our deep bass cutoff `f_low`! |
| **10** | `LSEC sec 0 {lpri/650}` | **Secondary speaker winding (`20 H ÷ 650 = 30.77 mH`)** — automatically locks `N² = 650` (`5.2 kΩ : 8 Ω`)! |
| **11** | `K1 LPRI LSEC 0.9999` | **Magnetic iron core coupling `LPRI` and `LSEC` tightly (`k = 0.9999`)** — we put nearly-ideal `0.9999` here because we already modeled real leakage explicitly with `LLEAK`! |
| **12** | `RSEC sec spk 0.25` | **Thick secondary copper wire resistance (`0.25 Ω`).** |
| **13** | `RSPK spk 0 8` | **Our `8 Ω` loudspeaker** connected between wire `spk` and ground `0`! |
| **14** | `.STEP PARAM lleak LIST 300m 60m 15m` | **Runs 3 back-to-back builds:** cheap un-interleaved (`300 mH`), budget guitar (`60 mH`), and interleaved HiFi (`15 mH`)! |
| **15** | `.AC DEC 25 10 200k` | **Sweeps frequency from `10 Hz` all the way to `200 kHz`** (`25` points per decade) so we see both deep bass and ultrasonic resonance! |
| **16–18** | `.MEAS AC spk_1k`, `spk_20hz`, `spk_20k` | **Measures exact speaker voltage** at midrange (`1 kHz`), sub-bass (`20 Hz`), and high treble (`20 kHz`) for each run! |
| **19** | `.END` | **End of netlist.** |

Compare `spk_20k` across the three `.STEP` runs: with **`300 mH`** un-interleaved
leakage, `20 kHz` plunges by roughly **`−14 dB`** (`f_high ≈ 4.1 kHz`!); with
**`15 mH`** interleaved HiFi windings, `20 kHz` stays within **`< 0.5 dB`** of
`1 kHz`!

</details>

### B. Complete Multi-Winding Tube Amp Power Transformer (`120 V` → `280–0–280 V B+` + `6.3 V` Heaters)

Simulates a real 3-winding iron power transformer from wall mains through copper
DCR into BOTH a full-wave rectified `B+` rail AND a `3.6 A` `6.3 V` heater bus —
measuring the exact **`I_rms`** and **peak current spikes** in the HV secondary!

```spice
Tube Amp Power Transformer: 120 Vrms Mains -> 280-0-280 V B+ & 6.3 V Heaters
* 120 Vrms (169.7 Vpk) 60 Hz wall mains + primary copper DCR (2.5 Ohm)
VMAINS mains 0 SIN(0 169.7 60)
RPRI mains p_in 2.5
LPRI p_in 0 10

* Center-tapped HV secondary: 280-0-280 Vrms (N = 280/120 = 2.333 -> L = 10 * N^2 = 54.44 H each)
LHV1 hv_a 0 54.44
LHV2 0 hv_b 54.44
RHV1 hv_a d1_in 55
RHV2 hv_b d2_in 55

* 6.3 Vrms heater winding (N = 6.3/120 = 0.0525 -> L = 27.56 mH) driving 3.6 A of tube filaments
LHTR htr_raw 0 27.56m
RHTR_DCR htr_raw htr_out 0.08
RHEATERS htr_out 0 1.75

* Shared laminated iron core coupling (all 6 winding pairs, k = 0.996)
K1 LPRI LHV1 0.996
K2 LPRI LHV2 0.996
K3 LPRI LHTR 0.996
K4 LHV1 LHV2 0.996
K5 LHV1 LHTR 0.996
K6 LHV2 LHTR 0.996

* Full-wave rectifier + 47 uF reservoir cap + ~150 mA B+ load
D1 d1_in bplus DRECT
D2 d2_in bplus DRECT
C1 bplus 0 47u IC=340
RLOAD bplus 0 2.3k

.MODEL DRECT D(IS=1e-9 RS=1 N=1.5)
.TRAN 0.2m 100m 50m 0.2m UIC
.MEAS TRAN bplus_avg    AVG V(bplus)   FROM=50m TO=100m
.MEAS TRAN bplus_ripple PP  V(bplus)   FROM=50m TO=100m
.MEAS TRAN heater_rms   RMS V(htr_out) FROM=50m TO=100m
.MEAS TRAN hv_half_rms  RMS I(RHV1)    FROM=50m TO=100m
.MEAS TRAN hv_half_peak MAX I(RHV1)    FROM=50m TO=100m
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Netlist B: Complete Multi-Winding `PT`) (click to expand)</strong></summary>

| Lines | SPICE Code | Plain-English Translation |
| :---: | :--- | :--- |
| **1–2** | Title & `* 120 Vrms...` | **Title + comment:** Remember SPICE `SIN()` wants **peak** voltage, and `120 Vrms × 1.414 = 169.7 Vpk`! |
| **3** | `VMAINS mains 0 SIN(0 169.7 60)` | **The North American wall outlet!** `60 Hz` sine wave swinging `±169.7 V` peak (`120 Vrms`). |
| **4–5** | `RPRI mains p_in 2.5` & `LPRI p_in 0 10` | **Primary wall winding:** `2.5 Ω` copper resistance in series with a `10 H` primary coil. |
| **6–8** | `LHV1 hv_a 0 54.44` & `LHV2 0 hv_b 54.44` | **Center-tapped `280–0–280 V` HV secondary!** Notice `LHV2` is wired `0` → `hv_b` (**opposite polarity** to `hv_a` → `0`!), so when `hv_a` swings `+396 V`, `hv_b` swings `−396 V`! Check the inductance math: `N = 280 ÷ 120 = 2.333`, so `L = 10 H × 2.333² = 54.44 H`! |
| **9–10** | `RHV1 hv_a d1_in 55` & `RHV2 hv_b d2_in 55` | **HV winding copper resistance (`55 Ω` per half)** — limits peak surge spikes and models real transformer voltage sag under load! |
| **11–14** | `LHTR`, `RHTR_DCR`, `RHEATERS` | **Separate `6.3 V` heater winding!** `N = 6.3 ÷ 120 = 0.0525` → `L = 10 H × 0.0525² = 27.56 mH`, thick copper wire (`0.08 Ω`), powering `3.6 A` of tube filaments (`6.3 V ÷ 3.6 A = 1.75 Ω`)! |
| **15–21** | `K1` through `K6` (`0.996`) | **Shared iron core linking ALL 4 coils!** In SPICE, when `4` coils share one physical core (`LPRI`, `LHV1`, `LHV2`, `LHTR`), you list all `6` pairwise combinations (`(4 × 3) ÷ 2 = 6`) so magnetism flows cleanly between every winding! |
| **22–25** | `D1`, `D2`, `C1` (`IC=340`), `RLOAD` | **Full-wave rectifier + power rail!** `D1` & `D2` turn alternating AC into one-way DC pulses; `C1` (`47 µF`, pre-charged to `340 V` via `IC=340`) smooths the pulses; `RLOAD = 2.3 kΩ` draws `340 V ÷ 2,300 Ω ≈ 148 mA` (`~150 mA`) like real power tubes! |
| **26** | `.MODEL DRECT D(...)` | **Realistic silicon rectifier diode recipe** (`1 Ω` forward series resistance). |
| **27** | `.TRAN 0.2m 100m 50m 0.2m UIC` | **Runs `100 ms` (`6` full `60 Hz` wall cycles)** with `0.2 ms` steps; `50m` tells SPICE to skip recording the first `3` warm-up cycles, and `UIC` starts right from `C1 = 340 V`! |
| **28–32** | Five `.MEAS TRAN` lines | **Your digital bench multimeters!** Measures steady DC `B+` (`~340 V`), ripple hum (`PP`), loaded heater voltage (`~6.0 Vrms`), copper-heating `hv_half_rms`, and violent `hv_half_peak` charging spikes! |
| **33** | `.END` | **End of netlist.** |

Notice how `bplus_avg` settles near **`~340 V DC`**, `heater_rms` holds near
**`~6.0 Vrms`** under full `3.6 A` load (demonstrating real primary+secondary
copper regulation!), and `hv_half_peak` spikes far above the `~150 mA` DC load!

</details>

### C# Quickstart: Measure Interleaved vs. Un-Interleaved `OPT` Treble Loss at `20 kHz`

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;

foreach (var (label, lLeak) in new[] { ("Un-interleaved (300 mH)", 0.300), ("HiFi Interleaved (15 mH)", 0.015) })
{
    var ckt = new Circuit(
        new VoltageSource("VIN", "in", "0", 0.0).SetParameter("acmag", 1.0),
        new Resistor("RS", "in", "p_dcr", 2_500.0),
        new Resistor("RPRI", "p_dcr", "p_leak", 120.0),
        new Inductor("LLEAK", "p_leak", "pri", lLeak),
        new Capacitor("CW", "pri", "0", 250e-12),
        new Inductor("LPRI", "pri", "0", 20.0),
        new Inductor("LSEC", "sec", "0", 20.0 / 650.0),
        new MutualInductance("K1", "LPRI", "LSEC", 0.9999),
        new Resistor("RSEC", "sec", "spk", 0.25),
        new Resistor("RSPK", "spk", "0", 8.0));

    var ac = new AC("ac", new DecadeSweep(10.0, 200_000.0, 20));
    var vSpk = new ComplexVoltageExport(ac, "spk");
    double mag1k = 0, mag20k = 0;
    foreach (int _ in ac.Run(ckt))
    {
        if (Math.Abs(ac.Frequency - 1000.0) < 60.0) mag1k = vSpk.Value.Magnitude;
        if (Math.Abs(ac.Frequency - 20_000.0) < 1200.0) mag20k = vSpk.Value.Magnitude;
    }

    double dropDb = 20.0 * Math.Log10(mag20k / mag1k);
    Console.WriteLine($"{label} -> 20 kHz vs 1 kHz: {dropDb:F2} dB");
}
```

> **Plain-English C# Walkthrough:** This tiny loop builds the exact same
> Steinmetz `OPT` circuit twice — once with sloppy `0.300 H` (`300 mH`) leakage
> and once with interleaved `0.015 H` (`15 mH`) leakage. `MutualInductance("K1",
> "LPRI", "LSEC", 0.9999)` is the C# twin of SPICE's `K1` iron core! Then
> `DecadeSweep(10.0, 200_000.0, 20)` sweeps frequencies, grabs speaker loudness
> near `1 kHz` (`mag1k`) and `20 kHz` (`mag20k`), and prints the treble loss in
> decibels (`20 × log10(mag20k / mag1k)`) — instantly proving why interleaved
> HiFi transformers sound open and airy!

---

## 6. Wait, I'm Still Confused! (Honest Beginner Questions & Quick Junior FAQ)

- **Why must the Power Transformer and Output Transformer be mounted `90°` apart on the chassis?**
  The Power Transformer leaks a strong `50/60 Hz` magnetic field around its
  lamination stack. If the Output Transformer's coils sit parallel to it, the
  `OPT` acts like a giant pickup antenna and injects loud, un-mutable `50/60 Hz`
  hum straight into the speaker — even with the volume knob at zero! Rotating
  the `OPT` **`90°` orthogonal** to the `PT` (and testing with headphones before
  drilling mounting holes!) cancels that magnetic pickup by `> 20 dB`.
- **Why does an `OPT` rated for `15 W` at `50 Hz` weigh much more than one rated `15 W` at `100 Hz`?**
  Because Faraday's law (`B_max ∝ V / (f · N · A_core)`) means halving the
  lowest full-power frequency from `100 Hz` to `50 Hz` requires **twice the
  magnetic core cross-section (`A_core`)** to avoid bass saturation! That's why
  true `20 Hz` HiFi `OPT`s are gigantic compared to `80 Hz` guitar `OPT`s of
  the same wattage.
- **What happens if I plug a `16 Ω` cabinet into the `8 Ω` tap (or vice versa)?**
  A `16 Ω` speaker on an `8 Ω` tap doubles the reflected primary impedance
  (`2 × Z_p`), lowering power slightly and increasing plate voltage swing (safe
  short-term on most amps, though watch for screen/plate flyback spikes on
  pentodes!). Running `4 Ω` on a `16 Ω` tap cuts reflected impedance `4×` —
  pushing power tubes into heavy current and overheating. Never run an amp
  with **no speaker (`∞ Ω`)** connected!
- **Wait — why did the multi-tap table scale turns by `1 : 1.414 : 2` (`√2`) for `4 Ω / 8 Ω / 16 Ω`, instead of `1 : 2 : 4`?!**
  Remember the golden impedance rule: **`Z_primary = N² × R_speaker`**!
  Because `N` is **SQUARED**, doubling the speaker from `4 Ω` to `8 Ω` only
  needs `N` to shrink by **`√2 = 1.414`** (`1.414² = 2.000`!). And quadrupling
  the speaker from `4 Ω` to `16 Ω` only needs `N` to shrink by **`√4 = 2.000`**
  (`2² = 4`)! Meanwhile, inductance `L` ALREADY scales with `turns²`, which is
  why SPICE `L_sec` scales cleanly as `1 : 2 : 4` (`15.38 mH → 30.77 mH →
  61.54 mH`)!
- **Why can't I just power a `5AR4` rectifier tube's `5.0 V` heater from my `6.3 V` winding using a dropping resistor?**
  **Extreme shock & fire hazard — NEVER do this!** Inside a directly-heated
  `5AR4` / `5U4GB` rectifier tube, the glowing `5.0 V` filament **IS** the
  cathode outputting **`+360 V DC`**! If you wired it to your `6.3 V` preamp
  heaters (which sit near `0 V` ground!), you would instantly dead-short
  `+360 V` straight to ground in a shower of sparks and destroy your power
  transformer! That is why every tube-rectified `PT` has a **separate,
  high-voltage-insulated `5.0 V` winding**!
- **Wait — in Netlist B, why did we write `6` `K` lines (`K1`–`K6`) instead of just `3` (`K1`–`K3` from `LPRI`)?**
  Because ALL four coils wrap around the **exact same stack of iron**! If you
  only linked `LPRI` to each secondary (`K1`–`K3`) and left `LHV1`, `LHV2`, and
  `LHTR` unlinked (`k = 0` between each other!), the coupling matrix becomes
  physically impossible (non-positive-definite) and SPICE either crashes or
  computes fake magnetic energy! Linking all `6` pairs (`0.996`) models one
  real shared iron core accurately!
- **Where can I see real transformer-coupled tube amps in this repository?**
  Inspect the interleaved push-pull output stage in
  [EL34 Push-Pull HiFi Cookbook](../../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md),
  the `300B` parafeed transformer in
  [300B SET HiFi Cookbook](../../../../circuits/cookbook/custom-components/tube-300b-set-hifi-amplifier/README.md),
  and ideal impedance matching in [Lab 3](tube-transformer-junior-guide.md) +
  rectifier sag in [Lab 8](tube-power-supply-sag-junior-guide.md)!
- **Want to see how transistor amplifiers drive `8 Ω` speakers WITHOUT an Output Transformer or heavy `50/60 Hz` iron?**
  Continue to the
  [Transistor Amps, Speakers & Transformerless Power Junior Guide & Lab](../audio/transistor-amp-speaker-power-junior-guide.md)
  ([interactive workbench](../../interactive/transistor-amp-speaker-power-lab.html)).

---

## 30-Second Sanity Check (Predict Before Peeking!)

Cover the answers, guess out loud, then peek!

1. **Puzzle 1:** You design a **`10 W`** Class-A tube amp whose `B+` rail draws
   `300 V × 0.08 A = 24 W` DC (into a capacitor-input rectifier), plus `15 VA`
   of `6.3 V` tube heaters. Roughly what `VA` Power Transformer should you buy
   (including `20%` thermal margin)?
   - *Peek:* HV winding = `24 W × 1.65 ≈ 40 VA`. Add heaters = `40 + 15 =
     55 VA`. Add `20%` margin = `55 × 1.20` = **`~66 VA`** (buy a `70–75 VA`
     transformer — **`7×` bigger than `10 W` audio**, yet it will run cool for
     decades!).
2. **Puzzle 2:** Your `OPT` has `L_pri = 20 H` and an **`8 Ω` tap** with
   `L_sec = 30.77 mH`. What `L_sec` does its **`16 Ω` tap** need so the tube
   still sees the exact same `5.2 kΩ` primary impedance?
   - *Peek:* Double the speaker impedance (`8 Ω → 16 Ω`) = **double `L_sec`**:
     `30.77 mH × 2` = **`61.54 mH`**!
3. **Puzzle 3:** Why does a **Push-Pull (`PP`)** output transformer NOT need a
   paper air gap, even when BOTH `EL34` power tubes draw `45 mA` of idle DC
   current (`90 mA` total)?
   - *Peek:* Because `B+` enters the **Center Tap (`CT`)** and splits `45 mA`
     going UP through one half and `45 mA` going DOWN through the other half —
     their steady DC magnetic fields push in exact opposite directions and
     **cancel out to `0.0 Tesla`**!
4. **Puzzle 4:** You test a finished tube amp and hear a loud `60 Hz` hum from
   the speaker even when you turn the Volume knob all the way down to **`0`**.
   Both iron transformers are bolted parallel side-by-side. What is the first
   thing to check?
   - *Peek:* **Magnetic hum pickup from `PT` → `OPT`!** Rotate the `OPT` **`90°`
     orthogonal** to the `PT` to cancel that stray `60 Hz` magnetic field by
     `> 20 dB`!
5. **Puzzle 5:** A vintage `60 Hz`-only North American power transformer runs at
   peak core flux `B_max = 1.35 T` at `60 Hz`. You run it on `50 Hz` mains at
   the same voltage. What is its new `B_max`, and is it safe (`< 1.50 T`)?
   - *Peek:* `1.35 T × (60 ÷ 50) = 1.35 × 1.20` = **`1.62 T`** — **UNSAFE!**
     Past silicon steel's `1.50 T` saturation knee, so it will buzz loudly and
     overheat!
