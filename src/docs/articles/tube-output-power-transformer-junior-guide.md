# Lab 19 Guide: Output & Power Transformers for Tube Amps (Real Iron, Bandwidth, Taps & `VA` Sizing)

[Open Interactive Lab 19](../interactive/tube-output-power-transformer-lab.html) · [All 19 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 18: Cold-Clippers & Pre-EQ](tube-cold-clipper-pre-eq-junior-guide.md) · [Hear All 20 Amps in Studio →](tube-audio-wave-lab.md)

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
> [Lab 19 Interactive Workbench](../interactive/tube-output-power-transformer-lab.html)
> to sweep real `OPT` primary inductance, leakage, winding cap, and SE vs. PP
> core saturation — then switch to the **Power Transformer Sizer** to build a
> complete `B+`, heater, and `VA` budget with live secondary current spikes!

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

![Lab 19 side-by-side schematics of a real Steinmetz OPT with Rpri, Lleak, Cw, Lpri, and 4/8/16-ohm taps alongside a 3-winding tube power transformer.](../figures/tube-lab-output-power-transformer-diagram.svg)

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

![Lab 19 plot showing real output transformer Bode bandwidth across HiFi interleaved, guitar 10 H, and un-interleaved k=0.990 designs on the left, and power transformer capacitor-input RMS current spikes versus choke-input current on the right.](../figures/tube-lab-output-power-transformer-plot.svg)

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

![Physical transformer construction guide showing interleaved P-S-P-S-P windings, single-ended paper air gaps versus push-pull interleaved E-I laminations, and 90-degree orthogonal PT to OPT chassis mounting.](../figures/tube-lab-output-power-transformer-anatomy-diagram.svg)

## 4. Guided Exercises in Interactive Lab 19

Open [tube-output-power-transformer-lab.html](../interactive/tube-output-power-transformer-lab.html)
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

Compare `spk_20k` across the three `.STEP` runs: with **`300 mH`** un-interleaved
leakage, `20 kHz` plunges by roughly **`−14 dB`** (`f_high ≈ 4.1 kHz`!); with
**`15 mH`** interleaved HiFi windings, `20 kHz` stays within **`< 0.5 dB`** of
`1 kHz`!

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

Notice how `bplus_avg` settles near **`~340 V DC`**, `heater_rms` holds near
**`~6.0 Vrms`** under full `3.6 A` load (demonstrating real primary+secondary
copper regulation!), and `hv_half_peak` spikes far above the `~150 mA` DC load!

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

---

## 6. Quick Junior FAQ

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
- **Where can I see real transformer-coupled tube amps in this repository?**
  Inspect the interleaved push-pull output stage in
  [EL34 Push-Pull HiFi Cookbook](../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md),
  the `300B` parafeed transformer in
  [300B SET HiFi Cookbook](../../../circuits/cookbook/custom-components/tube-300b-set-hifi-amplifier/README.md),
  and ideal impedance matching in [Lab 3](tube-transformer-junior-guide.md) +
  rectifier sag in [Lab 8](tube-power-supply-sag-junior-guide.md)!
- **Want to see how transistor amplifiers drive `8 Ω` speakers WITHOUT an Output Transformer or heavy `50/60 Hz` iron?**
  Continue to the
  [Transistor Amps, Speakers & Transformerless Power Junior Guide & Lab](transistor-amp-speaker-power-junior-guide.md)
  ([interactive workbench](../interactive/transistor-amp-speaker-power-lab.html)).
