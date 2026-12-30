# Heat in Tube & Transistor Audio Circuits: Power Dissipation, Heatsinks, Red-Plating & Thermal Runaway (Junior Guide)

[All Audio Guides](README.md) · [Interactive Thermal & Heatsink Lab](../../interactive/audio-thermal-heat-lab.html) · [Transistor Power Amps & Speakers](transistor-amp-speaker-power-junior-guide.md) · [JFET & MOSFET Audio Circuits](jfet-mosfet-audio-circuits-junior-guide.md) · [Tube SOA & Red-Plating (Lab 10)](../tubes/tube-soa-dissipation-junior-guide.md) · [Power Tubes Guide](../tubes/power-tubes-junior-guide.md)

> **One idea:** Every watt pulled from a power supply that does **not** reach the loudspeaker turns into **heat** (`P_heat = P_supply − P_speaker`). Silicon transistors die silently above `150 °C` unless their heat escapes through a low-resistance thermal stack (`T_J = T_A + P × R_θJA`), while vacuum tubes radiate heat through glass at `250 °C+` — and **Class AB amplifiers actually run HOTTEST around `40%` output power**, NOT at full volume!

> **Play while you read!** Open the offline [Thermal, Heatsink & Red-Plating Workbench](../../interactive/audio-thermal-heat-lab.html) to size heatsinks, compare dry mica vs. thermal paste, sweep Class A/AB/D heat curves across volume, watch an `EL84` / `EL34` / `300B` visibly red-plate, and test BJT vs. MOSFET thermal runaway live.

![Four-card diagram of heat in audio amplifiers: thermal Ohm's law stack for a transistor on a heatsink beside a radiating vacuum tube, Class A vs. Class AB heat flow, BJT thermal runaway vs. V_BE-tracked bias with emitter ballast, and tube red-plating vs. silicon junction limits.](../../figures/audio-thermal-heat-management-diagram.svg)

---

## If You're Still Confused, Start With These Six Sentences

1. **Heat is simply the leftover watts.** If your power supply feeds `30 W` into an amplifier and `10 W` goes into the loudspeaker, the other **`20 W` becomes heat** inside the output transistors or power tubes.
2. **Temperature follows Ohm's Law.** Just like `V = I × R`, junction temperature rise is **`ΔT = Power (W) × Thermal Resistance (°C/W)`**, so `T_J = T_ambient + P × (R_θJC + R_θCS + R_θSA)`.
3. **Class A is hottest in silence; Class AB is hottest near half volume.** A Class A amp burns peak heat when no music is playing and *cools down* as audio leaves for the speaker. A Class AB amp idles cool, hits its **worst-case transistor heat peak at `64%` voltage swing (`~40%` power)**, and then cools slightly at full blast!
4. **Halving speaker ohms (`8 Ω → 4 Ω`) nearly doubles transistor heat.** Driving `4 Ω` pulls roughly twice the collector/drain current at the same voltage swing, doubling heat stress unless the heatsink and supply were sized for `4 Ω`.
5. **BJTs can run away thermally; tubes and high-bias MOSFETs don't — for totally different reasons.** A BJT's `V_BE` drops `−2 mV/°C`, so heat causes *more* current unless a heatsink-mounted diode/`V_BE` multiplier and emitter ballast stabilize it. Above their ZTC point, MOSFETs self-limit as carrier mobility drops; vacuum tubes have no semiconductor junction to run away, though leaky coupling caps can still push a tube into **red-plating**.
6. **You can simulate degrees Celsius directly in SPICE.** Represent heat flow (`W`) as a current source (`A`), thermal resistance (`°C/W`) as a resistor (`Ω`), thermal mass (`J/°C`) as a capacitor (`F`), and ambient air (`°C`) as a voltage source (`V`) — SPICE solves your warm-up curve in seconds!

---

<details>
<summary><strong>Plain-English thermal word decoder (click to expand)</strong></summary>

| Word / Symbol | Plain-English meaning | Everyday analogy |
| --- | --- | --- |
| **`P_diss` (Watts)** | Heat generated inside a transistor (`V_CE × I_C`) or tube plate (`V_pk × I_p`). | The wattage of a space heater sitting inside your amp chassis. |
| **`T_J` / `T_J,max`** | Silicon junction temperature inside the transistor chip (typically `150 °C` absolute max; aim for `≤ 100–110 °C` for long life). | Engine coolant temperature — `110 °C` is safe cruising, `150 °C` blows the head gasket. |
| **`T_A` (Ambient)** | Air temperature surrounding the heatsink — often **`40–50 °C` inside a closed chassis**, NOT `25 °C` room air! | Summer traffic jam temperature under the hood, not the cool breeze outside. |
| **`R_θJC` (`°C/W`)** | Thermal resistance from the tiny silicon die to the metal mounting tab (fixed inside the transistor package). | How wide the hallway is from the hot kitchen to the front door. |
| **`R_θCS` (`°C/W`)** | Thermal resistance across the insulating pad/mica washer and thermal paste between package and heatsink. | A screen door vs. a thick winter blanket — dry mica without paste traps huge heat! |
| **`R_θSA` (`°C/W`)** | Thermal resistance from heatsink fins into moving air (`~60 °C/W` bare TO-220, `1.0–2.0 °C/W` big audio fin, `0.3 °C/W` fan-cooled). | Radiator size: smaller `°C/W` means a **bigger, better** heatsink! |
| **`C_th` (`J/°C`)** | Thermal capacitance (how much heat energy a metal heatsink absorbs before rising `1 °C`). | A heavy cast-iron pan heats slowly; thin foil scorches in two seconds. |
| **Crest factor** | Ratio of peak music level to average RMS level (`3 dB` for a test sine wave, **`10–14 dB`** for real music). | Sprinting briefly during a soccer game vs. holding a full sprint for 60 minutes straight. |
| **Thermal runaway** | Self-reinforcing heat loop: hotter BJT → lower `V_BE` → more `I_C` → even hotter → silent destruction. | Rolling a snowball downhill until it turns into an avalanche. |
| **`V_BE` multiplier** | A small sensing transistor bolted straight onto the main heatsink that lowers bias voltage by `−2 mV/°C` per junction as the heatsink warms up. | A thermostat wired to the same radiator so it turns the furnace down automatically. |
| **Red-plating** | Vacuum tube anode exceeding `P_a,max` until the steel plate glows cherry-orange (`> 650 °C`) inside the vacuum bulb. | Leaving an empty steel skillet on high flame until it glows dull red. |
| **Heater / filament watts** | Constant `6.3 V × I_f` power needed just to warm a tube's glowing cathode (`4.8 W` per `EL84`, `9.5 W` per `EL34`). | Pilot lights and oven preheat that burn power even when you aren't playing a note! |

</details>

---

## Visual Summary: How to Read the Diagram and Four Graphs

- **Diagram ([audio-thermal-heat-management-diagram.svg](../../figures/audio-thermal-heat-management-diagram.svg)):**
  1. **Top-left — Ohm's Law of Heat (`T_J = T_A + P · R_θJA`):** shows the three thermal resistors in series for a power transistor (`R_θJC`, `R_θCS` paste/mica, `R_θSA` heatsink) beside a vacuum tube that has no heatsink and radiates heat through glass (`~200–250 °C` bulb) plus constant `6.3 V` filament heat.
  2. **Top-right — Where Heat Lives (Class A vs. Class AB):** Class A dumps full power as heat at silence and sends part of it to the speaker when playing; Class AB idles cool (`~45 mA`), peaks in heat at `~64%` voltage swing (`40%` power), and delivers high efficiency near full swing.
  3. **Bottom-left — Stopping BJT Thermal Runaway:** compares an unstabilized fixed-`V_BE` stage (runaway) against a heatsink-coupled diode / `V_BE` multiplier plus `0.33 Ω` emitter ballast resistors that lock bias steady from `25 °C` to `125 °C`.
  4. **Bottom-right — Two Failure Modes (Silicon vs. Glass):** silicon dies fail quietly past `150 °C` (or via secondary breakdown), while vacuum tubes warn you visually by **red-plating** past `P_a,max` (`12 W` for `EL84`, `25 W` for `EL34`) — and still need airflow to protect nearby electrolytic capacitors.

- **Plot ([audio-thermal-heat-management-plot.svg](../../figures/audio-thermal-heat-management-plot.svg)):** four SPICE-verified panels:
  1. **Class AB 40% Volume Heat Trap:** total output-stage heat vs. sine drive amplitude into `8 Ω` and `4 Ω`, highlighting the unmistakable hump near `64%` rail swing (`12.7 Vpk` on `±20 V`) and the `~2×` jump when moving from `8 Ω` to `4 Ω`.
  2. **Class A vs. Class AB Heat vs. Volume:** Class A starts scorching hot at idle and drops steadily with music drive, crossing below Class AB only when pushed hard.
  3. **SPICE RC Heatsink Warm-Up (`0–20 min`):** transient junction temperature `T_J(t)` from SPICE's electrical-thermal analog comparing a proper `1.5 °C/W` greased heatsink (`70.0 °C` safe) against an undersized `4.5 °C/W` dry-mica build (`152.5 °C` — meltdown!).
  4. **Thermal Stability Across `25–125 °C`:** SPICE `.TEMP` comparison showing fixed-`V_BE` BJT runaway vs. thermally-tracked + ballasted BJT vs. self-limiting MOSFET (`V_GS = 4.0 V`).

![Four-panel SPICE plot: Class AB 40% volume worst-case heat peak into 8 Ohm and 4 Ohm; Class A vs. Class AB heat vs. drive; SPICE RC thermal warm-up comparing safe heatsink vs. dry-mica meltdown; and fixed-VBE BJT runaway vs. diode-tracked BJT and self-limiting MOSFET across 25 to 125 C.](../../figures/audio-thermal-heat-management-plot.svg)

---

## 1. Ohm's Law of Heat: Sizing Heatsinks Without Guessing

Heat flows from hot silicon to cool room air the exact same way electrical current flows through series resistors:

```text
T_J  =  T_A  +  P_diss × (R_θJC + R_θCS + R_θSA)
```

| Thermal Quantity | Electrical Equivalent in SPICE | Unit | Typical Audio Example |
| --- | --- | --- | --- |
| Temperature `T` | Node voltage `V` | `°C` (`1 V = 1 °C`) | `T_A = 25 °C` (open) or `45 °C` (closed box) |
| Heat power `P_diss` | Current source `I` | `W` (`1 A = 1 W`) | `15 W` per output transistor |
| Thermal resistance `R_θ` | Resistor `R` | `°C/W` (`1 Ω = 1 °C/W`) | `R_θJC = 1.2`, `R_θCS = 0.3`, `R_θSA = 1.5` |
| Thermal mass `C_th` | Capacitor `C` | `J/°C` (`1 F = 1 J/°C`) | `0.5 J/°C` (package) + `120 J/°C` (extrusion) |

### Typical Real-World Thermal Resistance Lookup

| Mounting / Heatsink Hardware | Typical `R_θ` | Good for how many continuous watts? (`T_A = 40 °C`, `T_J ≤ 110 °C`) |
| --- | ---: | ---: |
| Bare TO-92 small-signal transistor | `~200 °C/W` (`R_θJA`) | `≤ 0.3 W` |
| Bare TO-220 power package in free air (no heatsink) | `~62 °C/W` (`R_θJA`) | `≤ 1.1 W` (gets painfully hot at `1.5 W`!) |
| Small stamped clip-on TO-220 heatsink | `12–20 °C/W` (`R_θSA`) | `3–5 W` |
| Medium extruded fin heatsink (`~100 × 75 mm`) | `1.5–3.0 °C/W` (`R_θSA`) | `15–25 W` |
| Large Class AB / Class A chassis side fin | `0.4–1.0 °C/W` (`R_θSA`) | `40–80 W` |
| Forced-air fan tunnel heatsink | `0.15–0.4 °C/W` (`R_θSA`) | `100 W+` |
| **Interface trap:** Greased mica / aluminum-oxide pad | `0.2–0.5 °C/W` (`R_θCS`) | Safe — keeps transistor tab close to heatsink temp |
| **Interface trap:** Dry mica washer (forgot thermal paste!) | **`2.5–4.0 °C/W`** (`R_θCS`) | **Danger!** Adds `+45 °C` to `+60 °C` at `15 W`! |

### SPICE Check 1: Simulating Heatsink Warm-Up & the Dry-Mica Trap in SPICE

You don't need a special thermal simulator to check warm-up time and steady-state junction temperature! Wire `1 A = 1 W`, `1 Ω = 1 °C/W`, `1 F = 1 J/°C`, and `25 V = 25 °C` ambient air, then watch `15 W` heat two identical power transistors over `20 minutes` (`1200 s`):

```spice
SPICE Thermal RC Network and Dry Mica Fault
* Electrical-thermal analogy: 1 V = 1 C, 1 A = 1 W, 1 Ohm = 1 C/W, 1 F = 1 J/C
VAMB amb 0 DC 25

* --- Good build: 15 W, R_JC=1.2, greased mica R_CS=0.3, medium heatsink R_SA=1.5 ---
I_GOOD amb tj_good DC 15
C_DIE_G tj_good amb 0.5 IC=0
R_JC_G tj_good tc_good 1.2
R_CS_G tc_good ts_good 0.3
C_HS_G ts_good amb 120 IC=0
R_SA_G ts_good amb 1.5

* --- Fault build: 15 W, R_JC=1.2, DRY mica R_CS=2.8, undersized heatsink R_SA=4.5 ---
I_BAD amb tj_bad DC 15
C_DIE_B tj_bad amb 0.5 IC=0
R_JC_B tj_bad tc_bad 1.2
R_CS_B tc_bad ts_bad 2.8
C_HS_B ts_bad amb 60 IC=0
R_SA_B ts_bad amb 4.5

.TRAN 2 1200 0 2 UIC
.MEAS TRAN tj_good_60s FIND V(tj_good) AT=60
.MEAS TRAN tj_good_300s FIND V(tj_good) AT=300
.MEAS TRAN tj_good_final FIND V(tj_good) AT=1200
.MEAS TRAN ts_good_final FIND V(ts_good) AT=1200
.MEAS TRAN tj_bad_60s FIND V(tj_bad) AT=60
.MEAS TRAN tj_bad_final FIND V(tj_bad) AT=1200
.MEAS TRAN ts_bad_final FIND V(ts_bad) AT=1200
.END
```

| Build (`15 W` per transistor, `25 °C` air) | `T_J` at `1 min` | `T_J` at `5 min` | Final `T_J` (`20 min`) | Final Heatsink `T_S` | Verdict |
| --- | ---: | ---: | ---: | ---: | --- |
| **Proper heatsink (`1.5 °C/W`) + paste (`0.3 °C/W`)** | `53.7 °C` | `65.7 °C` | **`70.0 °C`** | `47.5 °C` *(warm to touch)* | **Safe** (`80 °C` margin below `150 °C`!) |
| **Small heatsink (`4.5 °C/W`) + dry mica (`2.8 °C/W`)** | `97.5 °C` | `130.0 °C` | **`151.7 °C`** | `91.7 °C` *(blistering!)* | **Dead silicon!** Crosses `150 °C` limit! |

Notice the sneaky trap in row 2: **at `1 minute`, the die is already near `100 °C` even though the heatsink still feels manageable**, because `R_θJC + R_θCS = 4.0 °C/W` immediately creates a `60 °C` temperature cliff right inside the package before the slow aluminum heatsink (`τ = R_θSA × C_HS = 270 s`) even finishes warming up!

---

## 2. The #1 Amplifier Paradox: Class AB's "40% Volume" Worst-Case Heat Peak

Ask most newcomers when a Class AB transistor amplifier gets hottest, and they guess *"at maximum volume!"* **That is false — and sizing your heatsink at full volume will burn up your amp at moderate volume!**

Why? Because transistor heat is `P_Q = V_CE × I_C`:
- **At silence (`V_out = 0`):** `V_CE` is huge (`20 V`), but `I_C` is tiny (`~45 mA` idle) → **low heat**.
- **At full blast (`V_pk ≈ V_CC`):** `I_C` is huge, *but right when current peaks, the transistor is nearly saturated (`V_CE ≈ 1–2 V`)*, so most power leaves into the loudspeaker (`η → 78.5%` theoretical)!
- **At moderate volume (`V_pk = (2/π) · V_CC ≈ 63.7%` of rail, which is `(2/π)² ≈ 40.5%` of max power):** BOTH `V_CE` and `I_C` are large at the exact same instant! The theoretical worst-case total heat for a complementary Class AB stage into load `R_L` is:

```text
P_heat,max (both transistors combined)  =  2 × V_CC² / (π² × R_L)  ≈  0.2026 × V_CC² / R_L
```

On `±20 V` rails into `8 Ω`, that predicts **`P_heat,max ≈ 0.2026 × 400 / 8 ≈ 10.1 W`** right near `V_pk ≈ 12.7 V` (`~10 W` into the speaker) — and **less** heat when you crank it up to `18 Vpk` (`~20 W` into the speaker)!

### SPICE Check 2: Proving the `40%` Volume Heat Hump in a `±20 V` Class AB Stage

```spice
Class AB 40 Percent Volume Worst-Case Heat Peak
.PARAM drive=12.7
VCC vcc 0 20
VEE vee 0 -20
VUNIT raw 0 SIN(0 1 1k)
EDRV input 0 raw 0 {drive}
RBIAS1 vcc b_top 220
D1 b_top input DBIAS
D2 input b_bot DBIAS
RBIAS2 b_bot vee 220
VSN vcc c_n DC 0
VSP c_p vee DC 0
Q1 c_n b_top e_n QPOWER_N
Q2 c_p b_bot e_p QPOWER_P
RE1 e_n speaker 0.33
RE2 speaker e_p 0.33
RLOAD speaker 0 8
.MODEL DBIAS D(IS=1e-13 N=1.00 RS=0.2 CJO=10p)
.MODEL QPOWER_N NPN(IS=1e-13 BF=120 VAF=80 RB=1 RC=0.1 RE=0.05 CJE=40p CJC=20p TF=15n)
.MODEL QPOWER_P PNP(IS=1e-13 BF=120 VAF=80 RB=1 RC=0.1 RE=0.05 CJE=40p CJC=20p TF=15n)
.STEP PARAM drive LIST 0.05 6.0 12.7 18.0
.TRAN 5u 6m 0 5u
.MEAS TRAN vrms_spk RMS V(speaker) FROM=4m TO=6m
.MEAS TRAN i_pos_avg AVG I(VSN) FROM=4m TO=6m
.MEAS TRAN i_neg_avg AVG I(VSP) FROM=4m TO=6m
.END
```

Compute `P_supply = 20 V × (I_pos_avg + I_neg_avg)`, `P_speaker = V_rms² / 8 Ω`, and **`P_heat = P_supply − P_speaker`** from the SPICE table:

| Sine Drive `V_pk` | Output `V_rms` | Speaker Power `P_spk` | Supply Power `P_sup` | **Output Stage Heat `P_heat`** | Efficiency `η` |
| ---: | ---: | ---: | ---: | ---: | ---: |
| `0.05 V` *(idle)* | `0.03 V` | `0.00 W` | `2.88 W` | `2.88 W` | `0%` |
| `6.0 V` *(low)* | `4.01 V` | `2.01 W` | `9.24 W` | `7.22 W` | `22%` |
| **`12.7 V` *(64% swing / ~40% power)*** | `8.49 V` | `9.02 W` | `19.10 W` | **`10.08 W` *(PEAK HEAT!)*** | `47%` |
| `18.0 V` *(near full blast)* | `11.53 V` | **`16.62 W`** | `26.04 W` | **`9.42 W` *(COOLER!)*** | **`64%`** |

**Read those last two rows twice:** raising speaker power by `1.84×` (from `9.02 W` to `16.62 W`) actually made the output transistors run **cooler** (`10.08 W → 9.42 W`)! Always size Class AB heatsinks for the `64%` drive hump (`0.203 × V_CC² / R_L`), not just idle or full clip.

> **Music Crest Factor Bonus:** A continuous sine wave has a crest factor of only `3 dB` (`P_avg = 0.5 × P_peak`), whereas real music has a **`10–14 dB` crest factor** (`P_avg ≈ 1/8` to `1/10` of peak). That is why home hi-fi amps often get away with smaller heatsinks than `1/3`-power sine FTC torture tests — *unless* you play heavily compressed EDM, bass test tones, or distorted electric guitar sustain!

---

## 3. Class A vs. Class AB: Why Class A Cools Down When You Play Loud

A **Class A** single-ended stage biases its output device at a huge constant DC current (`I_Q`) so it never turns off. At silence, `100%` of `V_rail × I_Q` becomes heat! When music plays, every watt sent into the loudspeaker is **subtracted directly from the transistor's heat**:

### SPICE Check 3: Class A vs. Class AB Heat Across Drive (`±15 V`, `8 Ω`)

```spice
Class A vs Class AB Heat Dissipation vs Drive
.PARAM drive=9.5
VCC vcc 0 15
VEE vee 0 -15
VUNIT raw 0 SIN(0 1 1k)
EDRV in 0 raw 0 {drive}

* --- Class A: single-ended NPN emitter follower biased with 1.5 A constant-current sink ---
VS_A vcc c_a DC 0
QA c_a in out_a QPOWER_N
ISINK out_a vee DC 1.5
RLOAD_A out_a 0 8

* --- Class AB: complementary diode-biased follower ---
RBIAS1 vcc bt 330
D1 bt in DBIAS
D2 in bb DBIAS
RBIAS2 bb vee 330
VS_ABN vcc cn_ab DC 0
VS_ABP cp_ab vee DC 0
Q1 cn_ab bt en_ab QPOWER_N
Q2 cp_ab bb ep_ab QPOWER_P
RE1 en_ab out_ab 0.33
RE2 out_ab ep_ab 0.33
RLOAD_AB out_ab 0 8

.MODEL DBIAS D(IS=1e-13 N=1.00 RS=0.2 CJO=10p)
.MODEL QPOWER_N NPN(IS=1e-13 BF=120 VAF=80 RB=1 RC=0.1 RE=0.05)
.MODEL QPOWER_P PNP(IS=1e-13 BF=120 VAF=80 RB=1 RC=0.1 RE=0.05)
.STEP PARAM drive LIST 0.05 5.0 9.5 13.0
.TRAN 5u 6m 0 5u
.MEAS TRAN vrms_a RMS V(out_a) FROM=4m TO=6m
.MEAS TRAN ia_avg AVG I(VS_A) FROM=4m TO=6m
.MEAS TRAN vrms_ab RMS V(out_ab) FROM=4m TO=6m
.MEAS TRAN iab_p AVG I(VS_ABN) FROM=4m TO=6m
.MEAS TRAN iab_n AVG I(VS_ABP) FROM=4m TO=6m
.END
```

| Drive `V_pk` (`±15 V`, `8 Ω`) | Class A `P_spk` | **Class A Total Heat (`Q_A` + sink)** | Class AB `P_spk` | **Class AB Output Heat** |
| ---: | ---: | ---: | ---: | ---: |
| `0.05 V` *(silence)* | `0.09 W` | **`43.15 W`** *(peak heat!)* | `0.00 W` | **`1.18 W`** *(cool!)* |
| `5.0 V` | `1.62 W` | `41.62 W` | `1.38 W` | `4.26 W` |
| `9.5 V` *(AB hump)* | `5.61 W` | `37.64 W` | `4.99 W` | **`5.63 W`** *(AB peak)* |
| `13.0 V` *(loud)* | `9.83 W` | **`33.77 W`** *(coolest!)* | `8.09 W` | `5.58 W` |

**Design takeaway:** A Class A amplifier must survive **infinite idle** with no music playing (`45 W` of continuous room-heater dissipation here for `< 10 W` max speaker output!). That is why Class A power amps have massive finned chassis sides — and why **Class D** switching stages (which keep output MOSFETs either fully OFF with `I = 0` or fully ON with `V_DS = I · R_DS(on) ≈ 0.1 V`) achieve `85–93%` efficiency and barely get lukewarm.

---

## 4. Speaker Load Halving (`8 Ω → 4 Ω`): Double the Heat Stress

Plugging two `8 Ω` cabinets in parallel (creating a `4 Ω` load) into a solid-state amp rated for `8 Ω` is one of the fastest ways to cook an output stage: at the same volume-knob setting (`V_pk`), speaker current **doubles** — and so does worst-case transistor heat (`0.203 × V_CC² / R_L`)!

### SPICE Check 4: Halving Load Impedance From `8 Ω` to `4 Ω`

```spice
Speaker Load Halving 8 Ohm vs 4 Ohm Heat Stress
.PARAM rload=8
VCC vcc 0 20
VEE vee 0 -20
VIN input 0 SIN(0 12.7 1k)
RBIAS1 vcc b_top 220
D1 b_top input DBIAS
D2 input b_bot DBIAS
RBIAS2 b_bot vee 220
VSN vcc c_n DC 0
VSP c_p vee DC 0
Q1 c_n b_top e_n QPOWER_N
Q2 c_p b_bot e_p QPOWER_P
RE1 e_n speaker 0.33
RE2 speaker e_p 0.33
RLOAD speaker 0 {rload}
.MODEL DBIAS D(IS=1e-13 N=1.00 RS=0.2 CJO=10p)
.MODEL QPOWER_N NPN(IS=1e-13 BF=120 VAF=80 RB=1 RC=0.1 RE=0.05)
.MODEL QPOWER_P PNP(IS=1e-13 BF=120 VAF=80 RB=1 RC=0.1 RE=0.05)
.STEP PARAM rload LIST 8 4
.TRAN 5u 6m 0 5u
.MEAS TRAN vrms_spk RMS V(speaker) FROM=4m TO=6m
.MEAS TRAN i_pos_avg AVG I(VSN) FROM=4m TO=6m
.MEAS TRAN i_neg_avg AVG I(VSP) FROM=4m TO=6m
.END
```

| Speaker Load `R_L` (`12.7 Vpk`, `±20 V`) | Speaker Power | Supply Power | **Output Stage Heat** | Heatsink Temp Rise (`1.5 °C/W`) |
| ---: | ---: | ---: | ---: | ---: |
| **`8 Ω`** | `9.02 W` | `19.10 W` | **`10.08 W`** | `+15.1 °C` |
| **`4 Ω`** | `16.38 W` | `36.23 W` | **`19.85 W`** *(**1.97×** hotter!)* | **`+29.8 °C`** |

---

## 5. Thermal Runaway: Fixed-`V_BE` BJT vs. Tracked BJT vs. MOSFET

A silicon BJT needs about **`2 mV` LESS base-emitter voltage per `°C`** to pass the same collector current. If its bias network holds `V_BE` fixed:

```text
Temperature rises  →  I_C increases  →  P_diss = V_CE × I_C increases  →  Temperature rises faster  →  RUNAWAY!
```

To break the runaway loop cleanly in a BJT amplifier, engineers combine **two defenses**:
1. **Thermal bias tracking:** bolt the bias diodes (or a `V_BE`-multiplier transistor) *directly onto the output heatsink* so bias voltage drops by `−2 mV/°C` right alongside the output transistors!
2. **Emitter ballast resistors (`0.22–0.47 Ω`):** any leftover current increase raises `I_E · R_E`, creating instant local negative feedback that pushes `V_BE` back down.

### SPICE Check 5: Four-Point Temperature Sweep (`25 °C` to `125 °C`)

```spice
Thermal Runaway Comparison Across Temperature
VCC vcc 0 20

* --- 1. Unstabilized fixed-VBE BJT (no tracking, negligible ballast) ---
VBE_FIX bf 0 DC 0.68
VS_FIX vcc cf DC 0
Q_FIX cf bf ef QPOWER_N
RE_FIX ef 0 0.01

* --- 2. Thermally-tracked diode bias + 0.33 Ohm emitter ballast ---
RBIAS vcc bt 330
D_TRACK bt 0 DTRACK
VS_TRK vcc ct DC 0
Q_TRK ct bt et QPOWER_N
RE_TRK et 0 0.33

* --- 3. Power MOSFET biased above ZTC (V_GS = 4.0 V, self-limiting) ---
VGS_M gm 0 DC 4.0
VS_MOS vcc dm DC 0
M_PWR dm gm 0 0 NMOS_PWR

.MODEL DTRACK D(IS=1e-13 N=1.05 RS=0.5)
.MODEL QPOWER_N NPN(IS=1e-13 BF=100 RB=1 RC=0.1 RE=0.05)
.MODEL NMOS_PWR NMOS(LEVEL=1 VTO=2.5 KP=0.5 LAMBDA=0.01)
.TEMP 25 65 100 125
.OP
.MEAS OP i_bjt_fix FIND I(VS_FIX) AT=0
.MEAS OP i_bjt_trk FIND I(VS_TRK) AT=0
.MEAS OP i_mos_pwr FIND I(VS_MOS) AT=0
.END
```

| Junction Temp `T` | Fixed-`V_BE` BJT (`I_C`) | Tracked + `0.33 Ω` BJT (`I_C`) | Power MOSFET `4.0 V` (`I_D`) |
| ---: | ---: | ---: | ---: |
| `25 °C` | `21.6 mA` | `115.1 mA` | `680.0 mA` |
| `65 °C` | `163.3 mA` | `118.9 mA` | `593.3 mA` |
| `100 °C` | `466.8 mA` | `121.9 mA` | `535.6 mA` |
| **`125 °C`** | **`762.3 mA` (`×35.2` runaway!)** | **`124.0 mA` (`×1.08`, steady!)** | **`501.8 mA` (`−26%` self-limiting!)** |

Look at the electro-thermal stability condition: a stage is unconditionally safe against runaway whenever the thermal loop gain **`S = (dP_diss / dT) × R_θJA < 1`**. Bolting the `V_BE` sensor onto the heatsink plus `0.33 Ω` ballast drops `dI_C/dT` by more than **`65×`**!

---

## 6. Vacuum Tube Heat: Plate Watts, Screen Watts, Constant Filaments & Red-Plating

Vacuum tubes handle heat completely differently from silicon:
- **No heatsinks!** A power tube's metal anode sits inside a vacuum and dumps heat by **infrared radiation** through the glass bulb (`180–260 °C` glass surface is normal for an `EL84`/`EL34` — painful to touch, completely healthy for glass!).
- **Constant heater/filament load:** Every tube has an internal `6.3 V` glowing heater that burns continuous watts even on standby with zero plate voltage:
  - `ECC83` (12AX7): `6.3 V × 0.30 A = 1.89 W`
  - `EL84`: `6.3 V × 0.76 A = 4.79 W`
  - `6L6GC`: `6.3 V × 0.90 A = 5.67 W`
  - `EL34`: `6.3 V × 1.50 A = 9.45 W`
  - `300B`: `5.0 V × 1.20 A = 6.00 W`
- **No semiconductor thermal runaway, BUT real grid-fault red-plating:** If a leaky interstage coupling capacitor leaks `+5 V` DC onto a power tube's control grid (`g1`), the grid loses its negative brake voltage — plate current doubles and **the anode exceeds `P_a,max` and glows cherry-red!**

### SPICE Check 6: `EL84` Safe Class A Budget vs. Leaky-Cap Red-Plating

```spice
EL84 Vacuum Tube Plate Screen and Red-Plating Heat Budget
.INCLUDE "standard-analog.lib"
VB bplus 0 DC 250

* --- 1. Healthy cathode-biased EL84 (150 Ohm cathode resistor, R_g2 = 1 kOhm) ---
VSP_OK bplus p_ok DC 0
RG2_OK bplus g2_ok 1k
RG1_OK g1_ok 0 220k
RK_OK k_ok 0 150
X_OK p_ok g2_ok g1_ok k_ok EL84

* --- 2. Faulty EL84: leaky coupling cap pulls control grid to +10 V DC! ---
VSP_BAD bplus p_bad DC 0
RG2_BAD bplus g2_bad 1k
VLEAK g1_bad 0 DC 10.0
RK_BAD k_bad 0 150
X_BAD p_bad g2_bad g1_bad k_bad EL84

.OP
.MEAS OP ia_ok FIND I(VSP_OK) AT=0
.MEAS OP vk_ok FIND V(k_ok) AT=0
.MEAS OP vg2_ok FIND V(g2_ok) AT=0
.MEAS OP ia_bad FIND I(VSP_BAD) AT=0
.MEAS OP vk_bad FIND V(k_bad) AT=0
.MEAS OP vg2_bad FIND V(g2_bad) AT=0
.END
```

| `EL84` Condition (`B+ = 250 V`, `P_a,max = 12 W`) | `V_pk` | Plate Current `I_a` | **Plate Heat `P_a`** | Screen Heat `P_g2` | Heater (`6.3 V`) | **Total Bulb Heat** |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| **Healthy Class A (`R_K = 150 Ω`)** | `242.9 V` | `42.71 mA` | **`10.37 W` (`86%` safe)** | `1.17 W` | `4.79 W` | **`16.33 W`** |
| **Leaky coupling cap (`V_g1 = +10 V`)** | `236.6 V` | `80.24 mA` | **`18.98 W` (`158%` RED-PLATE!)** | `2.11 W` *(over `2 W`!)* | `4.79 W` | **`25.88 W` (DESTRUCTIVE!)** |

> **Hidden Chassis Killer in Tube Amps:** Even when the tubes themselves love `220 °C`, **electrolytic filter capacitors do NOT!** An electrolytic capacitor's lifespan halves for every **`+10 °C`** rise (Arrhenius rule: a `2000 hr @ 105 °C` cap lasts `~16,000 hr` at `75 °C`, or only `~2,000 hr` parked right next to a hot `EL34`!). Always keep filter caps away from power tubes and provide bottom-intake / top-exhaust chimney airflow.

For deep tube-only SOA curves (`ECC83` through `300B`), continue to [Lab 10: Safe Operating Area & Plate Dissipation](../tubes/tube-soa-dissipation-junior-guide.md).

---

## 7. Practical Bench Checklist: Designing & Verifying Cool, Reliable Audio Amps

| Check | Rule of Thumb | Why it prevents smoke |
| --- | --- | --- |
| **Target junction temp `T_J`** | Keep `T_J ≤ 100–110 °C` at worst-case ambient (`40–45 °C` inside box) | Leaves `40 °C` safety margin below `150 °C` silicon failure and extends life `5–10×` |
| **Heatsink orientation** | Mount fins **vertically** with unobstructed air gap top & bottom | Horizontal fins trap stagnant hot air and worsen `R_θSA` by `30–50%` |
| **Thermal compound** | Paper-thin smear of silicone/zinc-oxide paste (never a thick glob, never dry mica!) | Paste fills microscopic air voids; a thick layer *increases* `R_θCS` |
| **Class AB worst-case sizing** | Size heatsink for `P_heat,max ≈ 0.203 × V_CC² / R_L,min` (with `R_L,min = 4 Ω` if `4 Ω` rated) | Covers the `64%` drive hump instead of under-sizing at idle or full clip |
| **BJT bias tracking** | Bolt `V_BE` multiplier transistor or bias diodes **physically to the same heatsink** as the output pair | Prevents `−2 mV/°C` thermal runaway |
| **Tube bias target** | `≤ 70%` of `P_a,max` for Class AB push-pull; `≤ 90%` for Class A single-ended | Leaves margin for `+10%` high mains voltage (`125 V` / `240 V`) and tube aging |
| **IR thermometer / finger test** | `50 °C` = uncomfortably hot to hold for `5 s`; `65 °C` = instant pull-away; `> 80 °C` heatsink = verify `T_J` immediately! | Never guess silicon die temperature from a briefly touched chassis lid |

---

## Try It Yourself

1. **Test ambient box heating.** In SPICE Check 1, raise `VAMB` from `25` (`25 °C` open bench) to `45` (`45 °C` closed rack enclosure). How hot does `tj_good_final` climb, and what heatsink `R_θSA` keeps it under `95 °C`?
2. **Find the exact Class AB heat peak.** In SPICE Check 2, add `10.0` and `15.0` to `.STEP PARAM drive LIST ...` and confirm that `12.7 Vpk` (`≈ (2/π) × 20 V`) sits right on top of the heat dome.
3. **Break the BJT thermal tracker.** In SPICE Check 5, change `RE_TRK` from `0.33` to `1.0` and compare drift from `25 °C` to `125 °C`. What trade-off does a larger emitter ballast resistor make on output voltage swing and damping factor?
4. **Check `4 Ω` Class A vs. Class AB.** Change `RLOAD_A` and `RLOAD_AB` in SPICE Check 3 from `8` to `4` — which class needs more idle current to avoid clipping into `4 Ω`?
5. **Rescue the red-plating `EL84`.** In SPICE Check 6, replace `VLEAK = 4.0` with `0.0` and test `RK_OK = 130 Ω` vs. `180 Ω` to dial `P_a` cleanly to `75–85%` of the `12 W` limit.
6. **Explore interactively.** Open the [Thermal, Heatsink & Red-Plating Workbench](../../interactive/audio-thermal-heat-lab.html) and try all 5 guided scenarios!

---

## Remember This

- **Heat = `P_supply − P_speaker`.** Efficiency directly determines how big your heatsink or chassis ventilation must be.
- **Thermal Ohm's Law (`T_J = T_A + P · R_θJA`)** governs every transistor; forgetting thermal paste on a dry mica washer can add `+45 °C` and silently kill a chip.
- **Class A peaks in silence; Class AB peaks around `64%` voltage swing (`~40%` power).** Never size a Class AB heatsink only at idle or full clip.
- **Halving speaker impedance (`8 Ω → 4 Ω`) nearly doubles transistor heat.**
- **Fixed-`V_BE` BJTs run away with temperature (`×20+`);** heatsink-coupled bias tracking plus `0.22–0.47 Ω` emitter ballast holds bias rock-steady, while high-current MOSFETs self-limit.
- **Vacuum tubes radiate `200 °C+` safely through glass** (plus constant `6.3 V` filament watts), but leaky coupling caps or mis-set bias push them into glowing **red-plating** — and stray tube heat ages nearby electrolytic capacitors!

---

## Where to Go Next

- [Interactive Thermal, Heatsink & Red-Plating Workbench](../../interactive/audio-thermal-heat-lab.html) — hands-on 4-tab simulator for heatsinks, Class A/AB/D heat curves, tube red-plating, and thermal runaway.
- [Tube SOA & Red-Plating (Lab 10)](../tubes/tube-soa-dissipation-junior-guide.md) — deep dive into vacuum-tube `V_p × I_p` hyperbolas for six classic tubes (`ECC83` through `300B`).
- [Transistor Power Amps & Speakers](transistor-amp-speaker-power-junior-guide.md) — Class AB output stages, crossover distortion, and speaker damping.
- [JFET & MOSFET Audio Circuits](jfet-mosfet-audio-circuits-junior-guide.md) — MOSFET zero-temperature-coefficient (ZTC) bias and Class AB/A power stages.
- [Audio Amplifier Classes & Topologies](audio-amplifier-classes-junior-guide.md) — compare Class A, AB, B, G/H, and D efficiency and distortion side by side.
- [Complementary BJT Class AB Cookbook Recipe](../../../../circuits/cookbook/pure-spice/bjt-class-ab-audio-amplifier/README.md) — standalone verified pure-SPICE `±15 V` Class AB power stage.
