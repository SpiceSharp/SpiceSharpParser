# Op-Amps, Active Filters & Baxandall Tone Controls: A Junior Guide & Interactive Lab

[Audio circuits](README.md)

Open almost any audio mixer, guitar pedal, studio preamp, or headphone amplifier and you will find little black 8-pin chips called **operational amplifiers (op-amps)** — classics like the **NE5532**, **TL072**, **OPA2134**, or **LM4562**.

At first glance, an op-amp schematic looks intimidating because of all the wires looping from the output back to the input. In reality, op-amps are **easier** to design with than single transistors! Once you learn the **Two Golden Rules of Negative Feedback**, you can read 90% of all modern audio schematics in seconds.

> **Interactive workbench & cookbook:** Open [opamp-audio-lab.html](../../interactive/opamp-audio-lab.html) right in your browser (works 100% offline) to experiment with inverting/non-inverting gain, live virtual-ground summing, a real-time Bass & Treble Baxandall EQ curve, and a Gain-Bandwidth (`GBW`) treble-rolloff visualizer — or run the standalone [Active Baxandall Tone Control Cookbook](../../../../circuits/cookbook/pure-spice/opamp-baxandall-tone-control/README.md).

![Op-Amp Audio Topologies Diagram](../../figures/opamp-topologies-diagram.svg)

---

## If You're Still Confused, Start With These Six Sentences

1. **An op-amp is a very high-gain differential amplifier.** With negative
   feedback, it automatically adjusts its output so the two input pins stay at
   almost the same voltage; ideal inputs draw almost no current.
2. **Two resistor ratios set the gain.** Inverting and non-inverting
   configurations use feedback around the op-amp; a buffer (follower) has `1×`
   voltage gain but very low output impedance.
3. **Active filters and Baxandall tone controls use feedback networks.** RC
   networks connected around the op-amp give frequency-dependent gain, while
   the op-amp's low output impedance lets the filter drive long cables without
   losing its response.
4. **Real op-amps have limits.** The gain-bandwidth product (`GBW`) makes open-
   loop gain fall with frequency; slew rate limits how fast the output can
   move; supply rails and output current limit the maximum swing into a load.
5. **Noise, bias current, decoupling, and layout matter.** A quiet op-amp can
   still hum or oscillate if the supply is poorly decoupled, the input is
   floating, or the feedback path picks up interference.
6. **Baxandall tone controls are boost/cut around a flat midpoint.** Unlike a
   passive tone stack that only cuts and interacts, an active Baxandall network
   can boost or cut bass and treble around `0 dB`, with turnover points set by
   the RC components.

### What This Lab Is NOT

- **Not an ideal infinite-bandwidth device.** Every real op-amp has finite
  `GBW`, slew rate, output current, and rail limits; those limits shape audio
  headroom and stability.
- **Not "the op-amp has a sound."** The circuit around it (gain, filters,
  supplies, loading) determines the tone; a transparent op-amp can also be
  pushed into clipping or slew limiting.
- **Not only a gain block.** Op-amps are buffers, active filters, mixers,
  integrators, tone controls, and virtual-ground references.
- **Not a replacement for a power amp.** A line-level op-amp cannot drive an
  `8 Ω` speaker directly; it needs a current buffer/power stage.
- **Not automatically stable.** Capacitive loads, poor layout, and missing
  decoupling can make a high-speed op-amp oscillate.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Forget those scary triangle symbols and spaghetti wires for two minutes. Let's explain how an op-amp works using **one super-eager helper robot** and **one playground seesaw**!

Picture a tiny, ultra-strong **helper robot** living inside that little black 8-pin chip. The robot has just **two eyes** — one marked **`+`** (Non-Inverting) and one marked **`−`** (Inverting) — and **one strong arm** marked **`OUT`**. And it only knows ONE obsessive rule in its entire life:

> *"Stare at my `+` eye and my `−` eye. If `+` is even a millionth of a volt higher than `−`, push my `OUT` arm UP as fast as I can! If `−` is even a hair higher than `+`, yank my `OUT` arm DOWN as fast as I can!"*

Now watch what happens when you give this robot **Negative Feedback** — simply connecting a wire or resistor from its own **`OUT` arm** back to its **`−` eye**:

1. **The Unity Buffer (Copycat Arm):** Tie `OUT` straight to the `−` eye! Now put `2.00 V` on the `+` eye. The robot sees `+` (`2.00 V`) is higher than `−` (`0 V`), so it shoves its `OUT` arm upward. The *microsecond* `OUT` reaches `2.00 V`, the `−` eye ALSO sees `2.00 V` and shouts *"STOP — WE MATCH!"* So `OUT` copies `+` with `100%` accuracy (`1×` gain), while using its own power supply muscles to drive heavy cables without loading your delicate guitar pickup!
2. **The Non-Inverting Amplifier (Sneaky 10-to-1 Shrink Ray!):** Instead of letting the `−` eye see all of `OUT`, put a resistor voltage divider in the way so the `−` eye only sees **one-tenth (`1/10`)** of `OUT`! Now put `1.00 V` on `+`. The robot pushes `OUT` up to `1 V` → `−` only sees `0.1 V` ("Keep pushing!"). It pushes `OUT` up to `5 V` → `−` only sees `0.5 V` ("Still too low!"). Only when `OUT` hits **`10.0 V`** does the `−` eye finally see `1.00 V` and yell *"MATCH!"* By tricking the robot with a simple resistor pair, you get razor-accurate **`10×` amplification**!
3. **The Inverting Amplifier & Summing Mixer (The Magic Seesaw!):** Tie the `+` eye straight to `0 V` ground. Now the robot will move its `OUT` arm to whatever voltage keeps its `−` eye locked at **`0.000 V`** — like a playground seesaw whose center pivot is glued in mid-air (**virtual ground**)! Push the left end (`V_in`) **UP** by `+1.0 V` through a short board (`R_in = 1 kΩ`), and the right end (`OUT`) on a 10× longer board (`R_f = 10 kΩ`) MUST swing **DOWN** to **`−10.0 V`** to keep the pivot balanced at `0.000 V`! Even better, you can attach 2, 8, or 32 separate channel boards to that exact same immovable `0.000 V` pivot — turning one `$0.60` chip into a pro studio **Summing Mixer** where turning up the drums NEVER bleeds into the vocals!
4. **Why `GBW` Matters (The Shopping-Budget Rule):** Every op-amp comes with a fixed **speed budget** (`GBW`, say `10 MHz`). Ask one chip for huge gain (`1000×`), and it blows almost its whole speed budget on gain — leaving only `10 kHz` of treble speed (`10 MHz ÷ 1000 = 10 kHz`)! Split the job across **two** polite chips (`31.6×` each), and both chips cruise effortlessly at `316 kHz` with crystal-clear highs!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Keep this decoder right beside you — every symbol and abbreviation in this guide explained in plain human words:

| Symbol or Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **Op-Amp (`NE5532`, `TL072`)** | **Operational Amplifier** — a tiny chip containing 20–40 matched transistors acting as one super-clean voltage amplifier. | A pre-built Lego engine block so you don't have to carve every gear by hand! |
| **`+` / `−` / `OUT` Pins** | **`+`** = Non-Inverting input (output moves the *same* way). **`−`** = Inverting input (output moves the *opposite* way). **`OUT`** = Amplified output pin. | Target dial (`+`), speedometer feedback sensor (`−`), and gas pedal (`OUT`). |
| **`A_OL` (Open-Loop Gain)** | The op-amp's raw, untamed internal gain with NO feedback wire (`~100,000×` or `+100 dB`). | A sports car engine revving wide open with no cruise control! |
| **Negative Feedback** | Feeding part of `OUT` back into the **`−`** input so the op-amp self-corrects and locks its gain precisely to your external resistors. | Cruise control checking the speedometer every microsecond to hold exact speed. |
| **Virtual Ground (`vg`)** | A wire that is **NOT** physically soldered to ground, yet the op-amp actively holds it at **`0.000 V`** (matching the grounded `+` pin). | The center balance point of a seesaw held effortlessly steady at zero height. |
| **`R_f`, `R_g`, `R_in`** | **`R_f`** = Feedback resistor (`OUT` to `−`). **`R_g`** = Ground-leg resistor (`−` to ground in non-inverting). **`R_in`** = Input resistor (signal to `−` in inverting). | The two arms of a lever — their ratio sets your exact amplification! |
| **`Z_in` (`MΩ`, `TΩ`)** | **Input Impedance** — how lightly the circuit sips current from your guitar or mic. **`1 MΩ`** = `1,000,000 Ω`; **`1 TΩ`** = `1,000,000,000,000 Ω`! | Sipping water through a microscopic needle (high `Z_in` = zero load on a pickup). |
| **Phase Inversion (`180°`)** | Flipping a wave upside-down (`+1 V` becomes `−1 V`). Sounds 100% identical to human ears by itself; only matters when mixing two signals together! | Turning a photograph upside down — every detail is still crisp and identical. |
| **Baxandall EQ (`wb`)** | Active bass/treble tone control sitting *inside* the feedback loop so it can cleanly **boost** (`+15 dB`), stay **flat** (`0 dB`), OR **cut** (`−15 dB`). `wb` = knob position (`0` to `1`). | A balanced balance-scale: move the slider right to boost bass, left to cut bass, center = dead flat! |
| **`GBW` (Gain-Bandwidth)** | The op-amp's fixed speed budget (`Gain × Bandwidth = GBW`). Double the gain → cut top frequency in half! | Stretching a piece of pizza dough: make it taller (more gain) and it gets narrower (less treble bandwidth). |
| **`f_-3dB`** | The high-frequency cutoff where voltage drops to `70.7%` (half power = `−3 dB`). Should stay well above `20 kHz` for clean audio! | The edge of a spotlight beam where brightness gently fades to half. |
| **Slew Rate (`V/µs`) & `TIM`** | Maximum speed (`Volts per microsecond`) the output pin can swing. Too slow (`LM741`) turns fast loud sine waves into harsh triangles (**Transient Intermodulation Distortion**). | A heavy freight truck trying to zig-zag through tight racing cones — it cuts the corners into triangles! |
| **Dual Rails (`±15 V`)** | A studio power supply with `+15 V`, `0 V` (middle ground), and `−15 V` so music swings freely positive and negative around `0 V`. | A swimming pool with water floating at `0` — waves splash equally above AND below `0`! |
| **Single Supply (`+9 V`) & `Vref`** | Running an op-amp off one `+9 V` battery by creating a fake midpoint floor at **`Vref = +4.5 V`** so waves can swing up (`+7.7 V`) and down (`+1.3 V`) without hitting `0 V`! | Raising the floor to the 2nd story (`+4.5 V`) so you have room to jump UP *and* drop DOWN! |
| **Coupling & Bypass Caps** | **Coupling cap:** blocks DC bias (`+4.5 V`) from leaking out while letting AC music pass. **Bypass cap (`100 nF`):** tiny local energy tank right next to chip power pins to stop oscillation! | Coupling cap = one-way screen door for music; bypass cap = water bottle right on your desk so you don't run to the kitchen! |
| **`TL072` (JFET) vs `NE5532` (BJT)** | Two iconic `$0.60` dual audio op-amps: `TL072` = ultra-high `TΩ` input for guitars; `NE5532` = ultra-low noise & muscle for mics/mixers! | `TL072` = featherlight touch for fragile guitar pickups; `NE5532` = quiet studio weightlifter! |
| **`.SUBCKT` / `.PARAM` / `.STEP`** | SPICE shortcuts: **`.SUBCKT`** = reusable custom mini-chip block; **`.PARAM`** = named variable knob (like `wb`); **`.STEP`** = automatically re-run the simulation across several knob settings! | `.SUBCKT` = recipe card; `.PARAM` = ingredient amount; `.STEP` = baking 3 test batches automatically! |

</details>

---

## Visual Summary: How to Read the Op-Amp & Baxandall Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Op-amp topologies diagram](../../figures/opamp-topologies-diagram.svg) | Inverting, non-inverting, buffer, active filter, and Baxandall tone-control schematics | For each circuit, identify the feedback path from output to inverting input. The input network and feedback network set the gain; in filters/tone controls, capacitors make that gain frequency-dependent. |
| [Baxandall and GBW plot](../../figures/opamp-baxandall-gbw-plot.svg) | Left: Baxandall bass/treble boost and cut curves around `0 dB`. Right: op-amp open-loop gain falling with frequency and the `GBW` limit | Left: read log frequency horizontally and dB vertically; `0 dB` is flat, upper curves are boost, lower curves are cut. Right: the open-loop gain line slopes down; where it meets the desired closed-loop gain sets the usable bandwidth. |

**How to read the Baxandall curves:** the midpoint `0 dB` line is the neutral
setting; turning Bass affects the low-frequency end and Treble affects the high-
frequency end, with relatively little interaction in the middle. **How to read
the GBW plot:** a closed-loop gain of `×10` (`20 dB`) stays flat until the
open-loop curve crosses it; beyond that frequency the op-amp runs out of loop
gain and the response rolls off. That is why high-gain stages have less
bandwidth than buffers.

---

## 1. The Two Golden Rules of Op-Amps (In Plain English)

Inside an 8-pin op-amp chip are 20 to 40 tiny matched transistors acting as one gigantic differential amplifier with an open-loop voltage gain of **100,000× (`+100 dB`)** or more. It multiplies the tiny voltage difference between its **Non-Inverting (`+`)** pin and its **Inverting (`−`)** pin:

$$V_{\text{out}} = A_{\text{OL}} \cdot (V_{+} - V_{-})$$

Without feedback, even a 1 mV whisper would slam the output straight into the power-supply rail. The magic happens when you wire a resistor from the output back to the **`−` input** (**negative feedback**). As long as the output is not clipped against its power rails, the op-amp automatically obeys **Two Golden Rules**:

1. **Zero Input Current:** Almost zero current flows into the `+` or `−` pins (their input impedance is megaohms to teraohms).
2. **Zero Voltage Difference (`V− = V+`):** The output drives itself to whatever voltage makes the `−` pin match the `+` pin.

Those two rules unlock the four core building blocks of almost every audio circuit:

| Topology | Voltage Gain | Input Impedance ($Z_{\text{in}}$) | Phase | Where You See It in Audio |
| --- | --- | --- | --- | --- |
| **Unity Buffer** | $1\times$ (`0.0 dB`) | Very High (`MΩ–TΩ`) | In-phase (`0°`) | Guitar pedal buffers, tone-stack isolators, output drivers |
| **Non-Inverting Amp** | $1 + \dfrac{R_f}{R_g}$ | Very High (`MΩ–TΩ`) | In-phase (`0°`) | Hi-Z guitar/mic preamps, hi-fi line gain stages |
| **Inverting Amp** | $-\dfrac{R_f}{R_{\text{in}}}$ | Equal to $R_{\text{in}}$ | Inverted (`180°`) | Mixers, active EQs, attenuation stages (can go below `1×`!) |
| **Summing Mixer** | $-\left(\dfrac{R_f}{R_1}V_1 + \dfrac{R_f}{R_2}V_2\right)$ | $R_1$, $R_2$ per channel | Inverted (`180°`) | Studio console mix buses, stereo-to-mono summers |

### Why "Virtual Ground" Makes Mixers Possible
In an inverting amplifier, the `+` pin is tied to `0 V` ground. By Golden Rule #2, the op-amp holds the `−` pin at **`0.000 V`**, even though it is **not** wired to ground! That node is called a **virtual ground**.

Because the summing node sits pinned at `0 V`, turning Channel 1's volume fader up or down **cannot leak into Channel 2**. Each channel simply turns its voltage into a current $I_k = V_k / R_k$, all currents add cleanly at the virtual ground, and Golden Rule #1 forces their total sum through $R_f$ to create the mixed output voltage.

> **Everyday Intuition — The Autopilot Cruise-Control Analogy:**
> Think of an op-amp with negative feedback like **car cruise control**:
> * The **`+` pin** is your target speed (`60 mph`).
> * The **`−` pin** is the speedometer reading.
> * Even going up a steep hill (heavy load!) or swapping engines (different chip `β`), the cruise controller instantly adjusts the gas pedal (`V_out`) until `Speedometer (V−) == Target (V+)`!
>
> **Worked Example — Designing a Clean `+20 dB` (`10×`) Guitar Boost Pedal in 10 Seconds:**
> You want `+20 dB` (`10×`) with high input impedance for a guitar pickup, so pick a **Non-Inverting Amp** (`Gain = 1 + R_f / R_g`):
> * Set `R_g = 10 kΩ`, so we need `R_f / 10 kΩ = 9` → **`R_f = 90 kΩ`** (or standard **`91 kΩ`** → `10.1×`!).
> * Feed in a `100 mV` guitar chord → output jumps cleanly to **`1.01 V`** with zero phase flip and multi-megaohm input impedance!

---

## 2. Active Baxandall Tone Controls vs. Passive Tone Stacks

If you have ever tweaked a passive guitar amp EQ (like a Fender or Marshall tone stack), you know that passive RC filters can **only cut** — they typically throw away **15 to 20 dB** of signal just to give you adjustment range, and turning the Bass knob slightly changes the Treble too.

In 1952, Peter Baxandall solved both problems by putting the bass and treble pots **inside an inverting op-amp's negative-feedback network**:

* When the wiper sits in the **center**, the input-side impedance equals the feedback-side impedance, so the gain is a razor-flat **`0.0 dB`** across the entire audio band (`20 Hz–20 kHz`).
* Turning the pot toward the **output** increases feedback impedance at low (or high) frequencies — creating **true active boost** (up to `+15 dB`) without needing a makeup gain stage!
* Turning the pot toward the **input** increases input impedance — creating a perfectly mirrored **active cut** (down to `−15 dB`).

![Baxandall EQ and Op-Amp GBW Plot](../../figures/opamp-baxandall-gbw-plot.svg)

---

## 3. The Secret Trap: Gain-Bandwidth Product (`GBW`) & Slew Rate

Many beginners read an op-amp datasheet that says **`GBW = 10 MHz`** (typical for an NE5532) and think: *"Awesome! 10 MHz is 500× higher than 20 kHz audio — I can ask one chip for `+60 dB` (`1000×`) of mic-preamp gain!"*

Here is the catch: **Gain × Bandwidth is a fixed budget:**

$$f_{-3\text{ dB}} = \frac{\text{GBW}}{\text{Closed-Loop Gain (linear)}}$$

* At **`+20 dB` (`10×`)**, a `10 MHz` op-amp gives you `10 MHz / 10 = 1.0 MHz` of bandwidth — ruler-flat at `20 kHz` with tons of leftover loop gain to crush distortion.
* At **`+60 dB` (`1000×`)**, that exact same `10 MHz` op-amp gives you only **`10 MHz / 1000 = 10 kHz`** of bandwidth! Your treble is already down **`−3 dB` at `10 kHz`** and **`−7 dB` at `20 kHz`**!
* **The Pro Fix:** Split `+60 dB` into **two cascaded `+30 dB` (`31.6×`) stages**. Each stage now has `10 MHz / 31.6 = 316 kHz` of bandwidth, staying flat all the way past `20 kHz` with dramatically lower high-frequency distortion.

> **Slew Rate check:** Also check how fast the output voltage can swing (`V/µs`). A `10 V` peak sine wave at `20 kHz` needs $2\pi \cdot 20\text{ kHz} \cdot 10\text{ V} = 1.26\text{ V/\textmu s}$. An ancient `LM741` (`0.5 V/µs`) turns loud `20 kHz` sine waves into harsh triangles (**TIM / slew-rate limiting**). A `TL072` (`13 V/µs`) or `NE5532` (`9 V/µs`) handles it effortlessly.

---

## 4. Dual Rails (`±15 V`) vs. Single Supply (`+9 V` Pedal Bias)

Audio waveforms swing **both positive and negative**. How do you power an op-amp?

* **Studio Dual-Rail (`+15 V`, `0 V`, `−15 V`):** The signal swings around `0 V` ground. You can swing up to `±12 V` peak (`+20 dBu` headroom!) and barely need coupling capacitors.
* **Single-Supply (`+9 V` Battery / Guitar Pedal):** There is no negative rail! If you reference the signal to `0 V`, the entire negative half of your guitar waveform gets chopped off.
  * **Fix:** Create a fake "midpoint ground" called **`Vref = +4.5 V`** using two equal resistors (`10 kΩ + 10 kΩ`) bypassed by a big `47 µF–100 µF` capacitor to ground (to keep power-supply hum out of `Vref`), and add input/output **DC-blocking coupling capacitors** so `+4.5 V` DC never leaks into your guitar pickups or next pedal!

---

## Slow-Motion Freeze-Frame: Follow ONE Musical Note Pin-by-Pin!

Let's freeze time and trace **ONE real musical note** (`0.500 V` peak `1 kHz` tone) through **Lab 1's Inverting Amplifier (`R_in = 1 kΩ`, `R_f = 10 kΩ`, powered by `±15 V` dual rails)** and the **2-Channel Summing Mixer** using tiny baby-step arithmetic — NO skipped steps and NO memorized formulas!

![Two-panel schematic showing op-amp virtual ground in a -10x inverting amplifier (+0.50 V to -5.00 V) and a 2-channel zero-bleed summing mixer (+1.0 V and +0.5 V summing to -1.50 V).](../../figures/opamp-virtual-ground-mixer-diagram.svg)

### Freeze-Frame (a): Silence / Idle (`t = 0.00 ms`, `V_in = 0.000 V`)
1. The `+` pin is wired straight to `0.000 V` ground.
2. By **Golden Rule #2**, the op-amp adjusts its output so the `−` pin (`inv_sum`) ALSO sits at **`0.000 V`**.
3. Voltage across `R_in`: `0.000 V − 0.000 V = 0.000 V` → current = `0.000 mA`.
4. Since `0.000 mA` flows through `R_f`, the drop across `R_f` is `0.000 mA × 10 kΩ = 0.000 V`.
5. Therefore `inv_out` rests calmly at **`0.000 V`** — total silence!

### Freeze-Frame (b): Positive Wave Peak (`V_in = +0.500 V`)
Now the musical note peaks at **`+0.500 V`** at wire `in1`:
1. The `+` pin is STILL wired to `0.000 V`, so the op-amp immediately works to hold wire `inv_sum` (`−` pin) rock-steady at **`0.000 V`** (**Virtual Ground**!).
2. Find the voltage pushed across `R_in = 1 kΩ` (`1,000 Ω`):
   `V_Rin = +0.500 V − 0.000 V = +0.500 V`.
3. Use Ohm's law (`I = V ÷ R`) to find current flowing left-to-right through `R_in`:
   `I_in = +0.500 V ÷ 1,000 Ω = +0.0005 A =` **`+0.500 mA`**!
4. Now pause right at the T-junction (`inv_sum`): where does that `+0.500 mA` go? By **Golden Rule #1**, the `−` input pin is like a brick wall (`0.000 mA` enters the chip!). So **100% of that `+0.500 mA`** has NO choice except to keep flowing right through the feedback resistor `R_f = 10 kΩ` (`10,000 Ω`)!
5. Calculate the voltage dropped across `R_f` (`V = I × R`):
   `V_Rf = 0.0005 A × 10,000 Ω =` **`5.00 V`**!
6. Because current always flows **downhill** (from higher voltage to lower voltage), and it is flowing from `inv_sum` (`0.000 V`) toward `inv_out`, `inv_out` MUST sit `5.00 V` **BELOW** `0.000 V`:
   `V_out = 0.000 V − 5.00 V =` **`−5.00 V`**!!
7. Look what just happened: `+0.500 V` went IN, **`−5.00 V`** came OUT! Exact `−10×` gain, with ZERO magic!

### Freeze-Frame (c): Negative Wave Valley (`V_in = −0.500 V`)
Half a millisecond later, the musical wave dips down to **`−0.500 V`**:
1. Wire `inv_sum` STILL sits pinned at **`0.000 V`**!
2. Now `inv_sum` (`0.000 V`) is HIGHER than `in1` (`−0.500 V`), so current flows **backward** (right-to-left) through `R_in`:
   `I_in = (0.000 V − (−0.500 V)) ÷ 1,000 Ω = 0.500 V ÷ 1,000 Ω =` **`0.500 mA` flowing left**!
3. Where must that `0.500 mA` come from? Since ZERO current can come out of the `−` pin, it MUST flow from `inv_out` through `R_f = 10 kΩ` (`0.0005 A × 10,000 Ω = 5.00 V`)!
4. To push current downhill into `0.000 V`, `inv_out` MUST swing `5.00 V` **ABOVE** `0.000 V`:
   `V_out = 0.000 V + 5.00 V =` **`+5.00 V`**!!

### Bonus 10-Second Freeze-Frame: Lab 1's 2-Channel Summing Mixer!
Same exact math (see Panel 2 of the virtual-ground diagram above) — add a second wire (`in2 = +0.500 V`) feeding the SAME `0.000 V` virtual ground (`mix_sum`) through `R2 = 10 kΩ` alongside `in1 = +1.000 V` through `R1 = 10 kΩ`, with `R_f = 10 kΩ`:
- Channel 1 pushes `+1.000 V ÷ 10 kΩ = +0.100 mA` and Channel 2 pushes `+0.500 V ÷ 10 kΩ = +0.050 mA` into `mix_sum`.
- Both currents merge (`+0.150 mA` total) through `R_f = 10 kΩ`, dropping `1.500 V` so `V(mix_out) = −1.500 V`!
Notice why Channel 1 NEVER leaks backward into Channel 2: because `mix_sum` stays locked at `0.000 V`, turning Channel 1's knob up or down changes ONLY Channel 1's current — Channel 2's current stays `0.500 V ÷ 10 kΩ = 0.050 mA` untouched!

---

## What If I Change a Part? (4 Concrete Everyday Scenarios & What You Actually Hear)

### Scenario 1 — The Healthy Sweet Spot (Two Cascaded `+30 dB` `NE5532` Stages on `±15 V` Rails)
* **Parts:** Two `10 MHz` `NE5532` stages set to `+30 dB` (`31.6×`, `R_f = 30.6 kΩ`, `R_g = 1 kΩ`) each, powered by `±15 V` with `100 nF` decoupling caps right next to the power pins.
* **What happens electrically:** Total gain = `31.6 × 31.6 = 1,000×` (`+60 dB` mic preamp!), yet each stage keeps a huge `10 MHz ÷ 31.6 = 316 kHz` bandwidth — measuring **`0.996 V` (`−0.03 dB`) at `20 kHz`**!
* **What you actually hear:** Crisp, airy cymbals, whisper-quiet background noise, effortless `+20 dBu` headroom, and zero harshness.

### Scenario 2 — Beginner Mistake #1: Asking ONE `10 MHz` Op-Amp for All `+60 dB` (`1000×`) Gain!
* **What goes wrong:** You think *"Why use two chips when `R_f = 999 kΩ` and `R_g = 1 kΩ` gives `1000×` in one stage?"* Now the Gain-Bandwidth budget shrinks to `10 MHz ÷ 1000 =` **`10 kHz`**! By `20 kHz`, output collapses from `1.00 V` down to **`0.451 V` (`−6.92 dB`!)**, AND almost all leftover negative feedback disappears in the treble so distortion climbs dramatically! Plus that giant `999 kΩ` resistor adds extra hiss (thermal noise)!
* **What you actually hear:** **Dull, muffled, "blanket-over-the-microphone" cymbals** combined with slightly gritty, brittle upper vocals!
* **The 1-Step Fix:** Use **both halves** of a dual `NE5532` chip — `+30 dB` (`30.6 kΩ / 1 kΩ`) in Stage 1 followed by `+30 dB` in Stage 2! Full `20 kHz` sparkle snaps right back!

### Scenario 3 — Beginner Mistake #2: Powering a Guitar Pedal From a `+9 V` Battery Without the `+4.5 V` `Vref` Midpoint!
* **What goes wrong:** You wire `+9 V` to `V+`, `0 V` to `V−`, and tie the op-amp's `+` input to `0 V` ground. When your guitar wave swings **positive**, the op-amp amplifies it normally. The instant your guitar wave tries to swing **negative**, the op-amp hits its `0 V` floor — it literally CANNOT go below `0 V`, so the **entire bottom half of every note gets sliced clean off!**
* **What you actually hear:** **Horrible, raspy, spluttering "ripped-speaker" buzz** that completely cuts out as notes fade!
* **The 1-Step Fix:** Create a `+4.5 V` fake ground using two `10 kΩ` resistors (`+9 V` → `10 kΩ` → `Vref` → `10 kΩ` → `0 V`) bypassed with a `47 µF` capacitor to ground, reference your op-amp's `+` input to `Vref`, and place `100 nF–1 µF` DC-blocking coupling caps at the pedal input and output!

### Scenario 4 — Beginner Mistake #3: Wiring a Passive Guitar Directly Into a `1 kΩ` Inverting Amp (OR Using an Ancient `LM741` at High Level!)
* **Mistake 4A (`1 kΩ` Inverting Input on a `10 kΩ` Guitar Pickup):** An inverting amp's input impedance equals `R_in` (`1 kΩ`). Together with your guitar pickup's `10 kΩ` coil + `3 H` inductance, it forms a brutal voltage divider that throws away **`91%` of your guitar signal (`−21 dB`)** and kills all treble!
  * **What you actually hear:** **Weak, dull, lifeless, underwater guitar tone.**
  * **The 1-Step Fix:** Put a **Unity Buffer** (or Non-Inverting `TL072` stage with a `1 MΩ` ground resistor) right at the input jack!
* **Mistake 4B (Dropping a Vintage `LM741` Into a High-Level Hi-Fi Stage):** Its `0.5 V/µs` slew rate is less than half the `1.26 V/µs` needed for a `10 Vpk` `20 kHz` wave — bending sharp transients into ugly triangular waves!
  * **What you actually hear:** **Harsh, glassy, ear-fatiguing sizzle** whenever loud cymbals or bright synth chords hit!
  * **The 1-Step Fix:** Replace it with a modern `$0.60` `NE5532` (`9 V/µs`) or `TL072` (`13 V/µs`) — instant smooth clarity!

---

## 5. Interactive Lab Guided Exercises

Open [opamp-audio-lab.html](../../interactive/opamp-audio-lab.html) and try these four hands-on experiments:

1. **Test the Virtual Ground:** Switch to the **Topologies & Mixer** mode. Set Channel 1 to `1.0 V` (`10 kΩ`) and Channel 2 to `0.5 V` (`10 kΩ`) with `Rf = 10 kΩ`. Notice the output is `−1.50 V` while the `−` summing node stays locked at `0.000 V`.
2. **Sculpt a Baxandall Curve:** Switch to the **Baxandall Tone Control** tab. Sweep Bass from `0%` to `100%` while leaving Treble at `50%`. Watch the `20 Hz–100 Hz` shelf swing symmetrically from `−15 dB` to `+15 dB` while `1 kHz` barely moves!
3. **Break an Op-Amp's Bandwidth:** In the **GBW & Slew Rate** tab, pick a `10 MHz` NE5532 and raise closed-loop gain from `20 dB` (`10×`) up to `60 dB` (`1000×`). Watch the `−3 dB` marker slide right into the audible `10 kHz` band — then toggle **2-Stage Split (`30 dB + 30 dB`)** to watch the full `20 kHz` brilliance snap back!
4. **Watch Single-Supply Clipping:** Compare `±15 V` dual rails against a `+9 V` battery with `Vref = 4.5 V` and see how maximum clean output peak shrinks from `~12 Vpk` down to `~3.2 Vpk`.

---

## 6. Runnable SPICE Labs (Verified in SpiceSharpParser)

Every netlist below is pure SPICE and runs directly in `SpiceSharpParser` (no external packages required).

### Lab 1 — Four Core Op-Amp Topologies (Buffer, Non-Inverting, Inverting & Summing Mixer)

```spice
* Op-Amp Core Topologies: Buffer, Non-Inverting (+11x), Inverting (-10x), 2-Ch Mixer
.SUBCKT OPAMP_IDEAL INP INM OUT
RIN INP INM 10MEG
E1 INT 0 INP INM 100k
ROUT INT OUT 50
.ENDS

VIN1 in1 0 DC 0 AC 1
VIN2 in2 0 DC 0 AC 0.5

* 1. Unity Buffer: Gain = 1.000x (0.00 dB)
XBUF in1 buf buf OPAMP_IDEAL
RL_BUF buf 0 10k

* 2. Non-Inverting Amp: Gain = 1 + 10k/1k = 11.00x (+20.83 dB)
XNI in1 ni_fb ni_out OPAMP_IDEAL
RF_NI ni_out ni_fb 10k
RG_NI ni_fb 0 1k

* 3. Inverting Amp: Gain = -10k/1k = -10.00x (+20.00 dB, 180 deg)
XINV 0 inv_sum inv_out OPAMP_IDEAL
RIN_I in1 inv_sum 1k
RF_I inv_sum inv_out 10k

* 4. Two-Channel Virtual-Ground Summing Mixer: Vout = -(1.0 + 0.5) = -1.500 V
XMIX 0 mix_sum mix_out OPAMP_IDEAL
RCH1 in1 mix_sum 10k
RCH2 in2 mix_sum 10k
RF_MIX mix_sum mix_out 10k

.AC DEC 20 20 20k
.MEAS AC buf_1k  FIND VM(buf)     AT=1k
.MEAS AC ni_1k   FIND VM(ni_out)  AT=1k
.MEAS AC inv_1k  FIND VM(inv_out) AT=1k
.MEAS AC mix_1k  FIND VM(mix_out) AT=1k
.MEAS AC vg_1k   FIND VM(mix_sum) AT=1k
.SAVE VM(buf) VM(ni_out) VM(inv_out) VP(inv_out) VM(mix_out) VM(mix_sum)
.END
```

**What to observe:**
* `VM(buf)` = **`1.000 V`** (`0.00 dB`) — unity gain, high input impedance.
* `VM(ni_out)` = **`11.00 V`** (`+20.83 dB`) — exact match to $1 + R_f/R_g$.
* `VM(inv_out)` = **`10.00 V`** with `VP(inv_out)` ≈ **`±180°`** — exact phase inversion.
* `VM(mix_out)` = **`1.500 V`** while the virtual-ground node `VM(mix_sum)` sits at **`~15 µV`** (virtually zero!).

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Lab 1) (click to expand)</strong></summary>

* **`.SUBCKT OPAMP_IDEAL INP INM OUT`** ... **`.ENDS`**: Builds a reusable mini-chip named `OPAMP_IDEAL` with 3 pins: **`INP`** (`+` pin), **`INM`** (`−` pin), and **`OUT`**! Inside it live just 3 parts:
  * **`RIN INP INM 10MEG`**: `10,000,000 Ω` (`10 MΩ`) between `+` and `−` so almost zero input current enters (Golden Rule #1!).
  * **`E1 INT 0 INP INM 100k`**: A **Voltage-Controlled Voltage Source (`E`)** — the "helper robot"! It measures `(V(INP) − V(INM))`, multiplies it by **`100,000`** (`100k`), and drives internal wire `INT`!
  * **`ROUT INT OUT 50`**: Realistic `50 Ω` output resistance inside the op-amp chip.
* **`VIN1 in1 0 DC 0 AC 1`** and **`VIN2 in2 0 DC 0 AC 0.5`**: Two AC audio test signals: Channel 1 = `1.0 V`, Channel 2 = `0.5 V`.
* **`XBUF in1 buf buf OPAMP_IDEAL`** + **`RL_BUF buf 0 10k`**: Circuit #1 (**Unity Buffer**)! Every subcircuit call starts with `X`. Look at the 3 pins: `INP = in1`, `INM = buf`, `OUT = buf` — literally wiring `OUT` straight back to `−`! `RL_BUF` is a `10 kΩ` load resistor.
* **`XNI in1 ni_fb ni_out OPAMP_IDEAL`** + **`RF_NI ni_out ni_fb 10k`** + **`RG_NI ni_fb 0 1k`**: Circuit #2 (**Non-Inverting Amp**)! `in1` goes into `+`, while `RF_NI` (`10 kΩ`) and `RG_NI` (`1 kΩ`) divide `ni_out` down by `11×` to feed `ni_fb` (`−` pin) → exact gain `1 + 10k/1k = 11.00×`!
* **`XINV 0 inv_sum inv_out OPAMP_IDEAL`** + **`RIN_I in1 inv_sum 1k`** + **`RF_I inv_sum inv_out 10k`**: Circuit #3 (**Inverting Amp**)! Notice pin 1 (`+`) is tied to **`0` (ground)**! `in1` feeds `inv_sum` (`−`) through `1 kΩ`, and `10 kΩ` feeds back from `inv_out` → exact gain `−10k/1k = −10.00×`!
* **`XMIX 0 mix_sum mix_out OPAMP_IDEAL`** + **`RCH1` / `RCH2` / `RF_MIX` (`10k` each)**: Circuit #4 (**2-Channel Summing Mixer**)! Both `in1` (`1.0 V`) and `in2` (`0.5 V`) sum cleanly at virtual ground `mix_sum` (`~15 µV`!) to produce `−(1.0 + 0.5) = −1.500 V`!
* **`.AC DEC 20 20 20k`**, **`.MEAS AC ... AT=1k`**, **`.SAVE ...`**, **`.END`**: Sweeps `20 Hz–20 kHz`, measures every output (and virtual ground!) right at `1 kHz`, saves those voltages, and finishes the netlist.

</details>

---

### Lab 2 — Active Baxandall Bass Control (`.STEP` Cut / Flat / Boost)

```spice
* Active Baxandall Bass Control: Cut (wb=0), Flat (wb=0.5), Boost (wb=1.0)
.SUBCKT OPAMP_IDEAL INP INM OUT
RIN INP INM 10MEG
E1 INT 0 INP INM 100k
ROUT INT OUT 50
.ENDS

.PARAM wb=0.5

VIN in 0 DC 0 AC 1
R1 in b_left 10k
R2 b_right out 10k
Rb1 b_left vg {47k * (1 - wb) + 100}
Rb2 vg b_right {47k * wb + 100}
Cb b_left b_right 47n

XEQ 0 vg out OPAMP_IDEAL
RL out 0 10k

.STEP PARAM wb LIST 0 0.5 1
.AC DEC 20 20 20k
.MEAS AC bass_40hz FIND VM(out) AT=40
.MEAS AC mid_1k    FIND VM(out) AT=1k
.MEAS AC treb_10k  FIND VM(out) AT=10k
.SAVE VM(out)
.END
```

**What to observe:**
* At **`wb = 0.5` (Flat):** `VM(out)` stays **`1.000 V` (`0.00 dB`)** from `20 Hz` all the way to `20 kHz`.
* At **`wb = 1.0` (Max Bass Boost):** `40 Hz` boosts by **`+13.9 dB`** while `10 kHz` remains right at **`0.0 dB`**.
* At **`wb = 0.0` (Max Bass Cut):** `40 Hz` cuts by **`−13.9 dB`** — a textbook mirror image of the boost curve!

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Lab 2) (click to expand)</strong></summary>

* **`.SUBCKT OPAMP_IDEAL ... .ENDS`**: The exact same reusable clean op-amp block from Lab 1.
* **`.PARAM wb=0.5`**: Creates a named knob variable called **`wb`** (for "wiper of bass pot") starting dead-center at `0.5` (`50%` = flat!).
* **`VIN in 0 DC 0 AC 1`**: A steady `1.0 V` AC test signal entering wire `in`.
* **`R1 in b_left 10k`** & **`R2 b_right out 10k`**: Two matching `10 kΩ` end-stop resistors — one on the input side (`in` → `b_left`) and one on the feedback side (`b_right` → `out`).
* **`Rb1 b_left vg {47k * (1 - wb) + 100}`** & **`Rb2 vg b_right {47k * wb + 100}`**: These two lines model **ONE single `47 kΩ` Bass potentiometer knob** split at its center wiper (`vg`, virtual ground)!
  * Curly braces `{...}` tell SPICE *"Calculate this arithmetic formula before running!"*
  * At **`wb = 0.5` (center):** BOTH halves equal `23.6 kΩ` → input side matches feedback side → razor-flat **`0.00 dB`**!
  * At **`wb = 1.0` (full boost):** `Rb1` shrinks to `100 Ω` (input side easy!) while `Rb2` grows to `47.1 kΩ` (feedback side huge!) → deep bass boosts by `~5×` (`+13.9 dB`)!
  * At **`wb = 0.0` (full cut):** Exact mirror flip → `Rb1 = 47.1 kΩ`, `Rb2 = 100 Ω` → deep bass cuts `−13.9 dB`!
  * *(Why `+ 100`? So SPICE never sees a `0 Ω` resistor when the knob hits `0` or `1`!)*
* **`Cb b_left b_right 47n`**: The **`47 nF` (`0.047 µF`) Bass Bypass Capacitor** bridging straight across the pot! At high treble (`10 kHz`), `Cb` acts like a tiny `339 Ω` short wire bypassing the entire Bass knob — so turning Bass NEVER messes up your `10 kHz` treble (`0.00 dB`!)!
* **`XEQ 0 vg out OPAMP_IDEAL`** & **`RL out 0 10k`**: The op-amp holding the Bass knob's wiper (`vg`) at `0.000 V` virtual ground and driving a `10 kΩ` load.
* **`.STEP PARAM wb LIST 0 0.5 1`**: Tells SPICE: *"Automatically run THREE complete sweeps — Cut (`0`), Flat (`0.5`), and Boost (`1`) — in one single click!"*
* **`.AC DEC 20 20 20k`**, **`.MEAS AC ...`**, **`.SAVE`**, **`.END`**: Sweeps `20 Hz–20 kHz` and checks bass (`40 Hz`), mids (`1 kHz`), and treble (`10 kHz`) at all three knob positions.

</details>

---

### Lab 3 — Finite Op-Amp `GBW = 10 MHz`: Single `+60 dB` Stage vs. Cascaded `30 dB + 30 dB`

```spice
* Finite 10 MHz GBW Op-Amp: Single +60 dB Stage vs. Two Cascaded +30 dB Stages
.SUBCKT OPAMP_10M INP INM OUT
RIN INP INM 10MEG
G1 0 pole INP INM 1
RP pole 0 100k
CP pole 0 15.91549n
EOUT int 0 pole 0 1
ROUT int OUT 50
.ENDS

VIN in 0 DC 0 AC 1m

* Case A: Single +20 dB (10x) stage -> f_-3dB = 1.0 MHz (flat at 20 kHz!)
XA in fa out_20db OPAMP_10M
RFA out_20db fa 9k
RGA fa 0 1k

* Case B: Single +60 dB (1000x) stage -> f_-3dB = 10 kHz (loses treble at 20 kHz!)
XB in fb out_60db_1stg OPAMP_10M
RFB out_60db_1stg fb 999k
RGB fb 0 1k

* Case C: Two cascaded +30 dB (31.623x each) stages -> total +60 dB, flat at 20 kHz!
XC1 in fc1 mid_30db OPAMP_10M
RFC1 mid_30db fc1 30.623k
RGC1 fc1 0 1k

XC2 mid_30db fc2 out_60db_2stg OPAMP_10M
RFC2 out_60db_2stg fc2 30.623k
RGC2 fc2 0 1k

.AC DEC 25 20 200k
.MEAS AC g20_20k     FIND VM(out_20db)      AT=20k
.MEAS AC g60_1s_100  FIND VM(out_60db_1stg) AT=100
.MEAS AC g60_1s_20k  FIND VM(out_60db_1stg) AT=20k
.MEAS AC g60_2s_100  FIND VM(out_60db_2stg) AT=100
.MEAS AC g60_2s_20k  FIND VM(out_60db_2stg) AT=20k
.SAVE VM(out_20db) VM(out_60db_1stg) VM(out_60db_2stg)
.END
```

**What to observe:**
* Both `+60 dB` amplifiers deliver **`~1.00 V`** at `100 Hz` from the `1 mV` input.
* By **`20 kHz`**, the single `+60 dB` stage collapses to **`0.451 V` (`−6.92 dB` treble loss!)**, whereas the two-stage `+30 dB + +30 dB` cascade still delivers **`0.996 V` (`−0.03 dB` — completely flat!)**.

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Lab 3) (click to expand)</strong></summary>

* **`.SUBCKT OPAMP_10M INP INM OUT`** ... **`.ENDS`**: Upgrades our ideal op-amp into a **realistic `10 MHz` `NE5532`-style op-amp** with real speed limits!
  * **`G1 0 pole INP INM 1`**: A voltage-to-current converter (`1 A/V`) pumping current into wire `pole` proportional to `(V+ − V−)`.
  * **`RP pole 0 100k`**: `100,000 Ω` resistor giving exact DC open-loop gain `1 × 100,000 = 100,000×` (`+100 dB`!).
  * **`CP pole 0 15.91549n`**: A tiny `15.915 nF` internal speed-limit capacitor! Its `-3 dB` open-loop corner is `1 ÷ (2π × 100k × 15.915n) =` **`100 Hz`** — and `100,000 gain × 100 Hz =` **`10,000,000 Hz` (`10 MHz` exact GBW!)**!
  * **`EOUT int 0 pole 0 1`** & **`ROUT int OUT 50`**: Buffers `pole` cleanly to the chip's `OUT` pin through `50 Ω`.
* **`VIN in 0 DC 0 AC 1m`**: A tiny **`1 mV` (`0.001 V`)** microphone signal!
* **Case A (`XA`, `RFA = 9k`, `RGA = 1k`):** Single `+20 dB` (`1 + 9k/1k = 10×`) stage → `10 MHz ÷ 10 = 1.0 MHz` bandwidth (totally flat at `20 kHz`!).
* **Case B (`XB`, `RFB = 999k`, `RGB = 1k`):** Single greedy **`+60 dB`** (`1 + 999k/1k = 1000×`) stage → bandwidth crashes to `10 MHz ÷ 1000 = 10 kHz`, dropping `20 kHz` all the way down to **`0.451 V` (`−6.92 dB`)**!
* **Case C (`XC1` + `XC2`, each `30.623k / 1k`):** Two polite **`+30 dB`** (`1 + 30.623 = 31.623×`) stages chained one after the other (`in` → `mid_30db` → `out_60db_2stg`)! Check total gain: `31.623 × 31.623 = 1,000×` (`+60 dB`!), while each stage runs at `316 kHz` bandwidth → **`0.996 V` (`−0.03 dB`) at `20 kHz`**!
* **`.AC DEC 25 20 200k`**, **`.MEAS AC ...`**, **`.SAVE`**, **`.END`**: Sweeps all the way past audio (`20 Hz–200 kHz`) and compares `100 Hz` vs. `20 kHz` across all three designs.

</details>

---

## 7. Running This in C# (`SpiceSharpParser`)

```csharp
using System;
using System.Linq;
using SpiceSharpParser;

var result = SpiceCompiler.CompileText(netlistText);
foreach (var sim in result.Model.Simulations)
    sim.Execute(result.Model.Circuit);

double gain100 = result.Model.Measurements["g60_1s_100"].Single().Value;
double gain20k = result.Model.Measurements["g60_1s_20k"].Single().Value;
Console.WriteLine($"Single-stage 20 kHz droop = {20.0 * Math.Log10(gain20k / gain100):F2} dB");
```

---

## 8. Junior FAQ

* **Do "boutique" `$15` op-amps automatically sound better than a `$0.60` NE5532?**
  Usually no! In a properly designed circuit with adequate supply bypassing (`100 nF` ceramic right next to the power pins) and reasonable resistor values (`1 kΩ–20 kΩ`), an NE5532 already achieves `< 0.0005%` THD and noise below `-110 dBu`. Swapping in a super-fast `100 MHz` video op-amp on a messy breadboard often makes it *worse* by oscillating at `20 MHz`!
* **Why do audio designers choose `TL072` (JFET-input) vs. `NE5532` (BJT-input)?**
  `TL072` has `TΩ` input impedance and virtually zero input bias current — ideal for **high-impedance guitar pickups and `1 MΩ` volume pots**. `NE5532` has lower voltage noise (`5 nV/√Hz` vs. `18 nV/√Hz`) and drives heavy `600 Ω` studio loads cleanly — ideal for **low-impedance mic preamps, mixers, and line outputs**.
* **Why should I never leave an unused op-amp half floating in a dual `TL072`?**
  A floating op-amp can rail, draw extra current, or oscillate and inject buzz into the *other* half on the same chip. Always tie an unused half as a **unity buffer** (`out` → `−` pin) with its `+` pin connected to `0 V` (dual rail) or `Vref` (single supply).

---

## Wait, I'm Still Confused! (6 Honest Beginner Questions)

1. **"Wait — if `V_out = 100,000 × (V+ − V−)` AND Golden Rule #2 says `V− = V+`, doesn't `V+ − V− = 0`, which means `100,000 × 0 = 0 V`?! How does anything come out?!"**
   That is the #1 smartest question every beginner asks — give yourself a high-five! The secret is that `V+` and `V−` are **NOT *literally* equal to infinite decimal places** — they are equal to **within a tiny microscopic hair (`0.00001 V`)**!
   Look at Lab 1's Summing Mixer (`V_out = −1.500 V`): divide `1.500 V` by the op-amp's `100,000` gain → **`0.000015 V` (`15 µV`!)**. That's why SPICE measured `VM(mix_sum) = 15 µV`! `15 µV` is so ridiculously close to `0.000 V` (less than `0.002%` of the signal!) that calling it `"0 V"` gives you `99.99%` accurate circuit math in your head!

2. **"Wait — why does a Non-Inverting Amp have `1 +` in `Gain = 1 + R_f / R_g`? Does that mean it can NEVER turn a signal DOWN below `1×`?"**
   Exactly right! Imagine shrinking `R_f` all the way down to `0 Ω` (a plain wire, making a Unity Buffer!). Plug `R_f = 0` into the formula: `1 + (0 ÷ R_g) = 1 + 0 = 1.0×`! Because the input signal goes straight into `+` and the feedback can at most return 100% of `OUT` back to `−`, a non-inverting op-amp can NEVER have gain smaller than `1×`. Whenever you need attenuation (like `0.5×` = `−6 dB`), use an **Inverting Amp** (`−R_f / R_in` with `R_f < R_in`) or a passive volume knob first!

3. **"Wait — if an Inverting Amp flips my music `180°` upside-down, will it sound backwards or weird?"**
   Not at all! Your eardrum cannot hear the absolute polarity of a single stereo track played through both speakers together — an upside-down guitar chord sounds **100% identical** to a right-side-up guitar chord! The ONLY time `180°` phase inversion matters is if you **blend** an inverted path and a non-inverted path of the *exact same signal* back together (they'll cancel each other out!), or if you invert just ONE speaker of a stereo pair (which makes center bass vanish!).

4. **"Wait — why do studio engineers bother building expensive `±15 V` Dual-Rail power supplies instead of just running everything off one cheap `+9 V` battery?"**
   One word: **HEADROOM!**
   * On a single **`+9 V`** battery with `Vref = +4.5 V`, a typical `TL072` stops about `1.3 V` short of each power rail — so its maximum clean wave swings between `+1.3 V` and `+7.7 V` (**`±3.2 V` peak** = `+9.3 dBu`!). Hit it with a hot studio mixer or punchy drum transient and it clips immediately!
   * On **`±15 V`** dual rails, the exact same chip swings cleanly up to **`±13.0 V` peak** (`+21.5 dBu`!) — over **`+12 dB` (4× bigger voltage, 16× more headroom power!)**, AND you don't need giant DC-blocking capacitors between every stage!

5. **"Wait — what actually happens if I FORGET the tiny `$0.05` `100 nF` bypass capacitors next to the op-amp's power pins?"**
   The long wires running back to your power supply act like tiny inductors. When the op-amp suddenly grabs a fast sip of current to reproduce a crisp drum snap, the voltage right at the chip's power pins wobbles — and that wobble leaks right back into the chip, turning your audio preamp into a **silent `5 MHz` radio transmitter (oscillator)**! You can't hear `5 MHz` directly, but the chip runs hot and your audible music suddenly sounds fuzzy, noisy, and harsh. Always solder a tiny `100 nF` ceramic cap right next to `+V` and `−V` to ground!

6. **"Wait — why did Lab 3's `OPAMP_10M` use `15.91549 nF`? Where on earth did `15.91549` come from?!"**
   Look closely at `1 ÷ (2 × π)`: `1 ÷ 6.283185 = 0.1591549`! Because an RC filter's cutoff formula is `f = 1 ÷ (2π × R × C)`, choosing `R = 100 kΩ` and `C = 0.1591549 ÷ (100,000 × 100 Hz) = 15.91549 nF` places the open-loop corner at **literally `100.000 Hz`** — so `100,000 gain × 100 Hz =` **`10.000 MHz` exact GBW**!

---

## 30-Second Sanity Check (Predict Before Peeking!)

Predict each answer in your head before opening the spoiler!

**Puzzle 1 (Pick Your Resistor!):** You want to build a **Non-Inverting** guitar booster with **`5×` voltage gain** (`+14 dB`), and you already soldered **`R_g = 10 kΩ`** to ground. What exact value should **`R_f`** be?

<details>
<summary>Peek at the gentle step-by-step answer</summary>

Use the Non-Inverting formula: `Gain = 1 + (R_f ÷ R_g)`!
1. We want `1 + (R_f ÷ 10 kΩ) = 5`.
2. Subtract `1` from both sides: `R_f ÷ 10 kΩ = 4`.
3. Multiply by `10 kΩ`: `R_f = 4 × 10 kΩ =` **`40 kΩ`** (standard resistor: `39 kΩ` → `4.9×`, or two `20 kΩ` in series!).
*(Watch out for the classic trap: picking `50 kΩ` would give `1 + 5 = 6×`, NOT `5×`!)*

</details>

**Puzzle 2 (Trace the Virtual-Ground Mixer!):** An **Inverting Summing Mixer** has `R_f = 20 kΩ`. Channel 1 feeds **`+0.5 V`** through `R1 = 10 kΩ`, and Channel 2 feeds **`+1.0 V`** through `R2 = 20 kΩ`. What is the exact voltage at **`V_out`**?

<details>
<summary>Peek at the gentle step-by-step answer</summary>

Do it with currents — zero guesswork!
1. Channel 1 current into `0 V` virtual ground: `0.5 V ÷ 10,000 Ω = 0.050 mA`.
2. Channel 2 current into `0 V` virtual ground: `1.0 V ÷ 20,000 Ω = 0.050 mA`.
3. Total current forced through `R_f = 20 kΩ`: `0.050 mA + 0.050 mA = 0.100 mA` (`0.0001 A`).
4. Voltage drop across `R_f`: `0.0001 A × 20,000 Ω = 2.00 V`!
5. Since it flows away from `0 V`, `V_out = 0 V − 2.00 V =` **`−2.00 V`**!

</details>

**Puzzle 3 (Check Your Bandwidth Budget!):** You have a budget **`3 MHz` `TL072`** op-amp and wire a single stage for **`100×` (`+40 dB`)** gain. What is its **`f_-3dB`** treble cutoff — is it safe for `20 kHz` audio?

<details>
<summary>Peek at the gentle step-by-step answer</summary>

Use `f_-3dB = GBW ÷ Linear Gain`:
* `3,000,000 Hz ÷ 100 =` **`30,000 Hz` (`30 kHz`)**!
At `20 kHz` it's already drooping by `~−1.6 dB` and loop gain is razor-thin (`1.5×`). Splitting it into **two `10×` (`+20 dB`) stages** lifts each stage's bandwidth to **`300 kHz`** (`10×` cleaner highs!).

</details>

**Puzzle 4 (Check the Slew Rate!):** A `10 V` peak sine wave at `20 kHz` requires `1.26 V/µs`. What happens if you drop a vintage **`0.5 V/µs` `LM741`** into that socket, and which `$0.60` chip fixes it?

<details>
<summary>Peek at the gentle step-by-step answer</summary>

Because `0.5 V/µs` is slower than `1.26 V/µs`, the `LM741` literally cannot swing fast enough — turning the smooth `20 kHz` sine wave into a jagged **triangle wave** (`TIM` / harsh metallic glare!). Dropping in an **`NE5532` (`9 V/µs`)** or **`TL072` (`13 V/µs`)** gives `7×` to `10×` extra speed margin!

</details>

---

## Next Steps
* Ready to intentionally push an op-amp into musical overdrive? Continue to **[Guitar Pedals & Diode Clipping: Soft vs. Hard Overdrive](guitar-pedals-clipping-junior-guide.md)**.
* Want to kill `60 Hz` hum on cables connecting your op-amp circuits? Read **[Audio Cables, Ground Loops, Balanced XLR & Hum Hunting](audio-grounding-balanced-hum-junior-guide.md)**.
* Need to pick the right gain for every stage without hiss or clipping? See **[Decibels (`dB`), `dBu/dBV/dBFS`, Gain Staging & Headroom](decibels-gain-staging-junior-guide.md)**.
* Compare op-amp stages with discrete single-transistor preamps in **[Transistor Preamps: A Junior Guide & Interactive Lab](transistor-preamp-junior-guide.md)**.
