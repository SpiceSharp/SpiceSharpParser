# How to compare audio specifications

[Audio circuits](README.md) · [Decibels](decibels-gain-staging-junior-guide.md) · [Speaker impedance](speaker-impedance-plots-junior-guide.md)

Two amplifiers both claim 100 W. One specifies the load, bandwidth, number of driven channels and allowed distortion. The other gives only a peak value. Which one can you size for an 8 Ω speaker?

## First calculation

Start with a 10 W sine wave into 8 Ω. What voltage and current must the amplifier deliver?

Use `V_rms = √(P × R) = 8.94 V` and `I_rms = V_rms / R = 1.12 A`. An undistorted sine needs 12.65 V peak. Compare this with the [output stage experiment](handbook/07-output.md), then ask whether its peak voltage is sufficient.

## Key ideas

“RMS power” on an audio specification usually means average power calculated from RMS voltage into a resistive load. Look for the test frequency, distortion threshold and duration. For noise, also check the reference level and measurement bandwidth.

## Model limits

The comparisons use example specifications. A single THD, SNR or power figure cannot establish audibility or predict the result with a different load.

<details>
<summary>Terms and symbols</summary>

| Term | Plain-English meaning | What to watch for |
| --- | --- | --- |
| **RMS power** | Continuous average power from a sine wave into a stated load (`P = V_rms² / R`). | The most comparable watt rating — **only if** load, bandwidth, and THD limit are stated. |
| **Peak / music power** | Instantaneous or marketing-oriented power, often `2×` or more above RMS. | Do not compare directly with RMS watts. |
| **`THD`** | Total Harmonic Distortion: combined energy of harmonics `H2, H3, ...` as a percentage of the fundamental. | Check the test power, frequency, and load; also check which harmonics dominate. |
| **`THD+N`** | Total Harmonic Distortion plus Noise: everything that is not the test tone. | Noise-dominated at low levels, distortion-dominated at high levels. |
| **`SNR`** | Signal-to-Noise Ratio: how far the nominal signal sits above the noise floor (dB). | Check whether it is A-weighted and measured at a stated output level/gain. |
| **`Headroom`** | Margin between nominal signal level and the onset of clipping. | Digital `0 dBFS` is a hard ceiling; analog amps also have supply-rail ceilings. |
| **`dBV` / `dBu`** | Voltage reference levels: `0 dBV = 1 V RMS`, `0 dBu ≈ 0.775 V RMS`. | A `+4 dBu` pro line level is about `1.23 V RMS`; `−10 dBV` consumer is `0.316 V RMS`. |
| **`dBFS`** | Decibels relative to digital full scale (`0 dBFS` = maximum code). | `0 dBFS` is not a loudness; the same digital signal can play at any SPL. |
| **Frequency response** | Gain/loss versus frequency, usually written as a range and tolerance (`20 Hz–20 kHz ±0.5 dB`). | Question the tolerance and test load; `±3 dB` is much looser than `±0.5 dB`. |
| **Output impedance (`Z_out`)** | The amp's internal AC resistance seen by the speaker/headphone. | Low `Z_out` = tight grip and flat response; high `Z_out` = speaker-dependent voicing. |
| **Damping factor (`DF`)** | Nominal ratio `8 Ω / Z_out`. | Depends on nominal impedance; read it with the speaker's real impedance curve. |
| **Sensitivity / efficiency** | How loud a speaker/headphone gets for a given input (`dB/W/m`, `dB/mW`, `dB/V`). | Speaker and headphone sensitivity use different references. |

</details>

## Reading the plots

![Four-panel audio specification plot showing frequency response flat vs bass/treble roll-off, THD rising past a clipping knee, SNR and headroom bars between noise floor and clipping, and speaker bass lift versus amplifier output impedance.](../../figures/audio-specs-decoder-plot.svg)

| Panel | Axes | What it shows | What it means |
| --- | --- | --- | --- |
| **1. Frequency response** | Log frequency (`20 Hz–20 kHz`) vs. relative level (dB) | Flat line = even gain; dashed orange = bass roll-off; dashed indigo = treble roll-off | A small coupling cap or high-pass filter bends the left end down; excessive capacitance or a tone network bends the right end down. Read the tolerance: `±0.5 dB` is much flatter than `±3 dB`. |
| **2. THD vs. output power** | Output power into `8 Ω` (W) vs. THD (%) | Low THD in the clean region, then a steep rise at the clipping knee | The "usable clean power" is the power just before THD crosses the rated limit. A soft knee rises gradually (tube-like); a sharp knee rises suddenly (rail-limited/high-feedback). |
| **3. SNR & headroom** | Relative level (dB) with noise floor, nominal signal, and clipping lines | A teal SNR bar from noise floor to nominal, and an orange headroom bar from nominal to clipping | SNR is how far the music is above hiss; headroom is how far peaks are below clipping. Raising gain moves the nominal level up and shrinks headroom. |
| **4. Output impedance & damping** | Amplifier `Z_out` (Ω) vs. `65 Hz` bass lift relative to `400 Hz` (dB) | Orange curve rising with `Z_out`; teal dot at `0.05 Ω` (`+0.05 dB`), orange dot at `2.5 Ω` (`+2.15 dB`) | A high-`Z_out` tube amp forms a divider with the speaker's `65 Hz` impedance peak and lifts the bass; a low-`Z_out` transistor amp stays flat. |

> **Read every panel with its test conditions in mind.** Panel 2's clipping
> knee depends on the load impedance and power-supply rails; Panel 4's bass
> lift depends on the speaker model (`R_e=6.4 Ω`, `L_vc=0.6 mH`, `65 Hz`
> resonance). A spec without conditions is only a slogan.

## 1. Watts and Impedance: What `10 W into 8 Ω` Actually Means

For a resistive load, calculate average power from RMS voltage or current. The peak conversions here assume a sine wave centered on zero.

```text
P = V_rms × I_rms = V_rms² / R = I_rms² × R

For 10 W average into an 8 Ω resistor:
  V_rms = √(P × R) = √80 = 8.94 V RMS
  V_pk  = 8.94 × 1.414 = 12.65 V peak
  I_rms = V_rms / R = 8.94 / 8 = 1.12 A RMS
  I_pk  = 12.65 / 8 = 1.58 A peak
```

Those numbers explain why an amplifier needs both voltage swing and current
capability. A `4 Ω` speaker at the same `10 W` needs:

```text
V_rms = √(10 × 4) = 6.32 V RMS
I_rms = 6.32 / 4 = 1.58 A RMS  (√2 times more current than 8 Ω!)
```

A 4 Ω load needs more current for the same power. The effect on heating depends on the output stage and its supply. Check the amplifier’s minimum load, current limit and thermal rating.

> **Worked Example 1 — Compare Two "50 W" Amps:**
> - **Amp A:** "50 W RMS, 8 Ω, 20 Hz–20 kHz, THD < 0.1%."
> - **Amp B:** "50 W peak music power, 8 Ω, 1 kHz, THD 10%."
>
> Amp A promises `50 W` continuous across the full audio band with low
> distortion; Amp B's number is a short-term/peak rating at one frequency and
> allows `10%` distortion. They are not the same amplifier class of claim. To
> compare fairly, ask for both amps' **RMS power at the same load, bandwidth,
> and THD limit**.

## 2. THD and the Clipping Knee: Reading Distortion Percentages

`THD` combines the harmonic components created by nonlinearity:

```text
THD ≈ √(H2² + H3² + H4² + ...) / H1 × 100%
```

If a `1 kHz` test tone produces `H2 = 5%` and `H3 = 3%`, the THD is about
`√(25 + 9) = √34 ≈ 5.8%` of the fundamental. A single sine is periodic. Its harmonics fall at multiples of the test frequency. With a 1 kHz input, look at 2 kHz for `H2` and 3 kHz for `H3`. A signal containing several tones can also create [intermodulation products](audio-noise-distortion-troubleshooter-junior-guide.md).

In panel 2, the **clipping knee** is where distortion starts rising rapidly as the output approaches a limit. Two amplifiers can both be sold as 50 W models even if one reaches 0.1% THD at 45 W and another reaches 0.1% at 25 W. Compare them at the same distortion threshold.

A single THD value cannot identify which harmonics dominate or whether a listener will hear them. For a worked example, [change the drive and inspect the spectrum](handbook/06-clipping.md).

## 3. SNR, Noise Floor and Headroom: The Two Walls

Every audio chain has a quiet floor and a loud ceiling:

```text
Noise floor  ----------------  (thermal noise, hum, hiss)
                  ↑ SNR
Nominal signal ---------------  (average music level)
                  ↑ Headroom
Clipping ceiling -------------  (0 dBFS, or supply rail / bias limit)
```

Using the example in Panel 3:

```text
Nominal signal = −20 dB relative to clipping
Noise floor    = −90 dB relative to clipping
SNR            = −20 − (−90) = 70 dB
Headroom       = 0 − (−20) = 20 dB
```

- **SNR** tells you how quiet the background is relative to the music. `70 dB`
  is good for many playback systems; `90–100 dB` is excellent.
- **Headroom** tells you how much transient space remains before peaks clip.
  `20 dB` of headroom is generous for live music; `3 dB` means loud transients
  are already close to the ceiling.
- **Gain staging** is the art of placing nominal level so both margins are
  healthy. Raising input gain improves SNR only until the noise floor rises
  with it; after that it just eats headroom. Lowering gain protects headroom
  but lets hiss become more noticeable.

**Digital vs. analog references:** `0 dBFS` is the maximum digital sample
value, regardless of playback volume. `+4 dBu` is a professional analog line
reference; `−10 dBV` is a consumer reference. Do not add `dBFS` and `dBu`
numbers as if they share a zero.

## 4. Frequency Response: Flat, Within What Tolerance?

A frequency-response spec has three parts:

1. **Range:** e.g. `20 Hz–20 kHz`
2. **Tolerance:** e.g. `±0.5 dB` or `±3 dB`
3. **Conditions:** load, output power, gain setting, and sometimes source
   impedance.

Examples:

- **"20 Hz–20 kHz ±0.5 dB into 8 Ω at 1 W"** — genuinely flat across the audio
  band under a defined load and level.
- **"20 Hz–20 kHz ±3 dB into 8 Ω at 1 W"** — the endpoints may be `3 dB` down;
  that is audible (roughly half power at the extremes).
- **"10 Hz–100 kHz −3 dB"** — a bandwidth claim, not a flatness claim; it says
  where the response falls `3 dB`, not how flat it is in the middle.
- **"1 kHz ±0.1 dB"** — almost meaningless for music; it checks one point.

**Why response curves bend:**

- Coupling capacitors and output transformers limit **bass** (high-pass).
- Miller capacitance, cables, and transformer leakage limit **treble**
  (low-pass).
- Tone controls, speaker crossovers, and cabinet filters intentionally shape
  the curve.
- A high output impedance interacting with a real speaker impedance curve adds
  **frequency-dependent voicing** (see Panel 4).

## 5. Output Impedance, Damping Factor and Real Speakers

`Damping factor` is defined against a nominal `8 Ω` load:

```text
DF = 8 Ω / Z_out
  Z_out = 0.05 Ω → DF = 160
  Z_out = 2.5 Ω  → DF = 3.2
```

A real speaker's impedance is not `8 Ω` at every frequency. Using the model
from the [Transistor vs. Tube Audio Guide](transistor-vs-tube-audio-junior-guide.md):

| Frequency | Speaker `\|Z\|` | Transistor `Z_out = 0.05 Ω` | Tube `Z_out = 2.5 Ω` |
| --- | ---: | ---: | ---: |
| `400 Hz` midrange | `≈ 6.47 Ω` | `99.2%` of amp voltage | `72.1%` of amp voltage |
| `65 Hz` bass resonance | `≈ 30.4 Ω` | `99.8%` (`+0.05 dB`) | `92.4%` (`+2.15 dB`) |

These numbers approximate the load as resistive at each point. Relative to 400 Hz, the voltage at 65 Hz rises by **+2.15 dB** with the 2.5 Ω source and **+0.05 dB** with the 0.05 Ω source. That difference follows from the divider. For a reactive speaker, use the magnitude of the **complex** ratio `Z_load / (Z_out + Z_load)`. Acoustic response also depends on the driver and enclosure.

For headphones, `Z_out ≤ Z_headphone / 8` is a starting point for limiting voltage loss. Check the lowest impedance across the band, especially for multi-driver earphones.

## 6. Classic Spec-Sheet Traps

| Spec claim | What it may hide | Better question |
| --- | --- | --- |
| **"100 W"** | Peak/music power, `10%` THD, `1 kHz` only, or one channel driven | "RMS per channel, both channels, `8 Ω`, `20 Hz–20 kHz`, at what THD?" |
| **"0.01% THD"** | Measured at `1 W` or `1 kHz`, not at full power or across the band | "THD at rated power and at low/high frequencies?" |
| **"95 dB SNR"** | A-weighted, at full output, or with inputs shorted | "Unweighted SNR at nominal gain/level?" |
| **"20 Hz–20 kHz"** | No tolerance stated, or `±3 dB` at low power | "What tolerance, load, and output level?" |
| **"High damping factor"** | Computed at `8 Ω` nominal; real speaker impedance varies | "What is `Z_out`, and how does it behave with my speaker?" |
| **"Class D = digital"** | Marketing confusion; Class D is analog switching | "What switching frequency, filter, and distortion at `4 Ω`?" |
| **"200 W PMPO"** | Peak music power, not continuous power | Ignore for engineering comparisons; use RMS specs. |

## 7. Worked Example 2 — Read These Three Amps Side by Side

| Spec | Amp A | Amp B | Amp C |
| --- | --- | --- | --- |
| Power | `2 × 50 W RMS`, `8 Ω`, `20 Hz–20 kHz`, `<0.05% THD` | `2 × 100 W peak`, `8 Ω`, `1 kHz`, `10% THD` | `1 × 30 W RMS`, `8 Ω`, `20 Hz–20 kHz`, `<0.5% THD` |
| SNR | `100 dB` (A-weighted) | `80 dB` | `95 dB` |
| Output impedance | `<0.05 Ω` (`DF > 160`) | `0.2 Ω` (`DF = 40`) | `2.5 Ω` (`DF = 3.2`) |
| Frequency response | `20 Hz–20 kHz ±0.2 dB` | `20 Hz–20 kHz ±1 dB` | `20 Hz–20 kHz ±0.5 dB` |

- **Amp A** has the strongest clean-power specification: continuous RMS across
  the full band with very low distortion and low output impedance. Good HiFi /
  studio baseline.
- **Amp B**'s `100 W` is a peak rating at one frequency with `10%` distortion;
  its continuous clean power is likely far below A's `50 W`. The lower SNR and
  higher output impedance also mean more hiss and speaker interaction.
- **Amp C** has lower power and higher output impedance: expect `+2.15 dB` of
  `65 Hz` bass lift on our model speaker. That may be exactly the "warm" voicing
  you want for a tube-style system, but it is not flat reproduction. Choose
  based on the job, not a single number.

> **Worked Example 3 — Check Speaker Power Demand:**
> Suppose you want `100 dB SPL` at `2 m` from a speaker rated `88 dB/W/m`. At
> `2 m`, distance loss is about `−6 dB`, so you need `~106 dB/W` equivalent:
> `106 − 88 = 18 dB` above `1 W`. Since `+3 dB` is `2×` power, `18 dB` is
> `10^(18/10) = 63 W` (roughly; ignoring room gain). That is why a `30 W` amp
> can be plenty with `95 dB/W/m` speakers, while an `84 dB/W/m` speaker may need
> hundreds of watts for the same loudness. Sensitivity matters as much as amp
> watts.

## 8. Troubleshooting Checklist: Which Spec Does My Symptom Match?

1. **Hiss at idle:** check SNR, gain staging, noisy first stage, grounding, and
   power-supply decoupling. Does the hiss change with volume? (If yes, it comes
   before/at the volume control; if no, it comes after.)
2. **Distortion only at loud volume:** look at the THD-vs-power knee and whether
   the amp is clipped; check supply sag, speaker impedance (`4 Ω` vs. `8 Ω`),
   and heat.
3. **Muddy bass / thin bass:** check coupling-cap corners, output-transformer
   inductance, speaker impedance, and coupling between stages.
4. **Dull treble:** check Miller capacitance, long cables, source impedance,
   volume-pot value, and output/transformer leakage.
5. **Bass sounds bloated on a tube amp:** check output impedance and speaker
   `65 Hz` resonance; try a lower-`Z_out` amp or speakers with a flatter
   impedance curve.
6. **Hum, not hiss:** look at power-supply ripple (`100/120 Hz`) and ground
   loops (`50/60 Hz` or harmonics) — see [Audio Grounding & Hum Hunting](audio-grounding-balanced-hum-junior-guide.md).

## Common questions

- **Why does the same amplifier quote different power into `4 Ω` and `8 Ω`?**
  Power depends on both voltage swing and current limit. Into `4 Ω`, the same
  voltage would deliver `2×` the power and demand `2×` the current; many amps
  current-limit or overheat before doubling. Always read power *into the load
  you actually own*.
- **Why is THD measured at `1 kHz`?** It is a convenient midband test tone that
  avoids power-supply hum and extreme speaker/OPT roll-off. But an amp can have
  higher distortion at `20 Hz` or `20 kHz`, so full-band specs are stronger.
- **What is "THD+N"?** It measures all deviation from a pure test tone,
  including noise. At low level, THD+N is usually dominated by hiss; at high
  level, it is dominated by clipping distortion.
- **Why does a tube amp with higher THD sometimes sound cleaner?** Its
  distortion may be dominated by low-order `H2/H3`, while a solid-state amp with
  lower total THD might have high-order odd products or crossover artifacts at
  low levels. Also, at low listening levels neither may be near its THD test
  level.
- **What does a higher damping factor predict?** Lower source impedance generally reduces electrical response variation with load impedance. It cannot predict bass response by itself. Cable resistance, the crossover, driver and enclosure also matter.

- **How does speaker sensitivity change the amp watt I need?** A `3 dB` higher
  sensitivity (`dB/W/m`) is like doubling amplifier power for the same SPL.
  A `95 dB` speaker needs far less power than an `85 dB` speaker for the same
  loudness.
- **When does a linear output stage get hottest?** In an ideal Class B pair driving a sine into a resistor, maximum loss occurs at about 40.5% of the maximum ideal **load power**. A Class AB stage also draws idle current. [Sweep the drive and compare the results](audio-thermal-heat-management-junior-guide.md#2-find-the-drive-level-with-the-largest-loss).

- **Can I compare headphone specs directly with speaker specs?** No. Headphones
  are measured at the eardrum against ear-gain targets (`dB/mW`, `dB/V`),
  speakers at a distance in SPL (`dB/W/m`); see [Speaker & Headphone Response
  Plots](speaker-headphone-response-junior-guide.md).

## Check your understanding

1. **Puzzle 1 (RMS or peak?):** Amp A says `50 W RMS, 20 Hz–20 kHz, 0.1% THD`;
   Amp B says `100 W peak music power, 1 kHz, 10% THD`. Which is more likely to
   deliver more clean continuous power into an `8 Ω` speaker?
   <details><summary>Peek at the answer</summary>
   <strong>Amp A!</strong> Its rating is continuous RMS across the full band at
   low distortion; Amp B's peak number uses a much looser definition at one
   frequency and high distortion.
   </details>

2. **Compare the spectra.** Amp X has 5% THD dominated by `H2`. Amp Y has 2% THD dominated by `H7/H9`. Which has more total harmonic RMS voltage at the same fundamental level? Which will sound harsher?

   <details>
   <summary>Check your answer</summary>

   Amp X has 2.5 times the total harmonic RMS voltage. The two percentages cannot establish a listening preference. Check the individual harmonics, frequency, level and measurement bandwidth before comparing.

   </details>

3. **Puzzle 3 (SNR/headroom):** A digital signal sits at `−18 dBFS`, the noise
   floor is `−96 dBFS`, and clipping is `0 dBFS`. What are the SNR and headroom?
   <details><summary>Peek at the answer</summary>
   SNR = `−18 − (−96) =` <strong>`78 dB`</strong>; headroom = `0 − (−18) =`
   <strong>`18 dB`</strong>. Raising the signal by `6 dB` improves SNR to `84 dB`
   but cuts headroom to `12 dB`.
   </details>

4. **Puzzle 4 (Impedance):** An amp rated `100 W into 8 Ω` drives a `4 Ω`
   speaker at the same output voltage. Ignoring limits, how do power and current
   change, and what should you check?
   <details><summary>Peek at the answer</summary>
   Current doubles and power doubles (`P = V²/R`), so heat and current stress
   roughly double. Check the amp's `4 Ω` rating, output-device SOA, power-supply
   current, and ventilation.
   </details>

5. **Puzzle 5 (Damping):** On our model speaker, `Z_out = 0.05 Ω` gives
   `+0.05 dB` at `65 Hz` relative to `400 Hz`; `Z_out = 2.5 Ω` gives `+2.15 dB`.
   Which amp will sound flatter into the speaker, and which is more likely to
   have a warm bass bump?
   <details><summary>Peek at the answer</summary>
   The <strong>`0.05 Ω` transistor-style amp</strong> is flatter; the
   <strong>`2.5 Ω` tube-style amp</strong> produces the `+2.15 dB` bass bump
   because its output impedance forms a larger divider with the speaker's
   `30.4 Ω` resonance peak.
   </details>

## Where to Go Next

- **Understand the signal chain:** [Audio Handbook](audio-circuits-spice-junior-handbook.md)
- **Master dB and gain staging:** [Decibels, dBu/dBV/dBFS & Gain Staging](decibels-gain-staging-junior-guide.md)
- **Read speaker impedance and response plots:** [Speaker Plots & Impedance `Z(f)`](speaker-impedance-plots-junior-guide.md) and [Speaker & Headphone Response Plots](speaker-headphone-response-junior-guide.md)
- **See why tube and transistor amps differ:** [Transistor vs. Tube Audio](transistor-vs-tube-audio-junior-guide.md)
- **Explore tube amp stages and output transformers:** [Power Tubes Junior Guide](../tubes/power-tubes-junior-guide.md) and [Output & Power Transformers](../tubes/tube-output-power-transformer-junior-guide.md)
- **Troubleshoot hum and noise:** [Audio Cables, Ground Loops & Balanced XLR](audio-grounding-balanced-hum-junior-guide.md)
