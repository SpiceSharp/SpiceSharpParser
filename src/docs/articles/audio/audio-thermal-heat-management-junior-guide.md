# Heat in audio amplifiers

[Audio guides](README.md) · [Interactive thermal lab](../../interactive/audio-thermal-heat-lab.html) · [Amplifier classes](audio-amplifier-classes-junior-guide.md)

Which operating point heats an amplifier most? A Class A stage may dissipate the most power near idle. In a complementary Class AB stage, the highest loss can occur well before clipping. Work out the loss in watts first, then estimate the junction temperature.

For the first five examples, [run each netlist separately](audio-circuits-spice-junior-handbook.md#run-the-labs-in-c). The [EL84 example](#6-check-the-plate-and-screen-separately) also needs the tube library. These are simulations. The models omit protection circuits, construction details and failure mechanisms.

## Key ideas

- A heat sink and a transistor junction can have very different temperatures. Each part of the heat path adds a temperature rise.
- For a resistive load, average load power is `V_rms² / R`. With a reactive load, average the instantaneous product of voltage and current.
- A change in bias current with temperature is one part of thermal feedback. You also need to know how much the resulting power heats the device.

## 1. Estimate the junction temperature

A transistor dissipates 15 W in 25 °C air. Heat flows from junction to case, through an interface and from the sink to the air. In this single-path model, the steady temperature is

`T_j = T_air + P × (R_jc + R_cs + R_sa)`.

For thermal resistances of 1.2, 0.3 and 1.5 °C/W, the junction reaches **70 °C**. The sink reaches only **47.5 °C**. For several devices on one sink, use their combined dissipation for the sink rise and each device’s own power for its case and interface rise. [TI’s thermal metrics guide](https://www.ti.com/lit/an/spra953d/spra953d.pdf) explains how the measurement conditions affect these ratings.

<details>
<summary>How to simulate a heat path with an electrical circuit</summary>

| Electrical quantity | Thermal interpretation |
| --- | --- |
| 1 V | 1 °C in this analogy |
| 1 A | 1 W flowing into the junction |
| 1 Ω | 1 °C/W of thermal resistance |
| 1 F | 1 J/°C of heat capacity |

The capacitors start with zero voltage relative to ambient. `UIC` uses those initial conditions so the model warms up from 25 °C. With no heat capacity, the model would jump straight to its steady temperature.

</details>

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

| Heat path | Junction at 60 s | Junction at 1,200 s | Sink at 1,200 s |
| --- | ---: | ---: | ---: |
| Lower resistance | 53.7 °C | 70.0 °C | 47.5 °C |
| Higher resistance | 97.5 °C | 151.7 °C | 91.7 °C |

The second path changes the interface, the sink resistance and the heat capacity. Its steady limit is `25 + 15 × 8.5 = 152.5 °C`. The remaining difference after 20 minutes is the effect of stored heat. For a real device, compare with its own ratings and allow for uncertainty in airflow, mounting and ambient temperature.

## 2. Find the drive level with the largest loss

Start with an ideal Class B pair on symmetric rails of magnitude `V_s`. It drives a sine of peak voltage `V_p` into `R`. Each supply conducts for half a cycle. The total average power drawn is `2 V_s V_p / (π R)`. Subtract the load power `V_p² / (2 R)` to get the loss.

The maximum occurs at `V_p = 2 V_s / π`, about **63.7% of the rail voltage**. Squaring the ratio gives **40.5% of the ideal maximum sine power**. A volume knob has no fixed correspondence to either number. See the [power dissipation calculation in TI’s OPA1622 datasheet](https://www.ti.com/lit/ds/symlink/opa1622.pdf#page=15).

Now test a diode-biased Class AB pair on ±20 V rails. The parameter `drive` sets the peak at the input of the follower. Measure the actual output across `RLOAD`.

```spice
Class AB heat versus peak output voltage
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

Use `20 × (abs(i_pos_avg) + abs(i_neg_avg))` for the collector rail power and subtract `vrms_spk² / 8`.

| Input peak | Output RMS | Load power | Collector rail power | Estimated stage loss |
| ---: | ---: | ---: | ---: | ---: |
| 0.05 V | 0.03 V | <0.01 W | 2.88 W | 2.88 W |
| 6.0 V | 4.01 V | 2.01 W | 9.24 W | 7.22 W |
| 12.7 V | 8.49 V | 9.02 W | 19.10 W | **10.08 W** |
| 18.0 V | 11.53 V | 16.62 W | 26.04 W | 9.42 W |

The 12.7 V row has the largest loss **among the four tested points**. At 18 V more of the power goes to the load. The zero-volt current probes omit the bias branches and driver power. The estimate includes emitter resistor losses and cannot give the dissipation of one transistor.

## 3. Compare a constant-current Class A stage

This stage uses ±15 V rails and a 1.5 A sink. Estimate the power drawn as `15 × (abs(ia_avg) + 1.5)`. Subtract the total 8 Ω load power, including any DC component.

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

| Input peak | Estimated Class A loss including sink | Estimated Class AB loss |
| ---: | ---: | ---: |
| 0.05 V | 43.15 W | 1.18 W |
| 5.0 V | 41.62 W | 4.26 W |
| 9.5 V | 37.64 W | 5.63 W |
| 13.0 V | 33.77 W | 5.58 W |

The current sink keeps the Class A supply draw nearly constant. As the load takes more power, less remains to heat the stage. The directly coupled emitter follower also puts a DC offset on the resistor. Its RMS reading therefore includes a small load power even near silence. Inspect the waveform before treating a large drive point as clean audio.

## 4. Halve the load resistance

At fixed output voltage, halving resistance would double the load current. Keep the **input** at 12.7 V peak and test how closely the output stage holds its voltage.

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

The 8 Ω load receives 9.02 W. The 4 Ω load receives 16.38 W. The stage loss estimate rises from **10.08 W to 19.85 W**. The follower has finite output impedance, so the load voltage falls. A loudspeaker also changes impedance and phase with frequency. See [speaker impedance curves](speaker-impedance-plots-junior-guide.md).

## 5. Measure bias sensitivity to temperature

`.TEMP` prescribes the temperature for each operating point. Each transistor starts at a different current, so compare the fractional change within each column.

```spice
Bias current versus prescribed temperature
VCC vcc 0 20

* --- 1. Fixed-VBE BJT (no tracking, negligible ballast) ---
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

* --- 3. Level 1 MOSFET at V_GS = 4.0 V ---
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

| Temperature | Fixed base voltage | Diode bias and 0.33 Ω emitter resistor | MOSFET at 4 V gate bias |
| ---: | ---: | ---: | ---: |
| 25 °C | 21.6 mA | 115.1 mA | 680.0 mA |
| 65 °C | 163.3 mA | 118.9 mA | 593.3 mA |
| 100 °C | 466.8 mA | 121.9 mA | 535.6 mA |
| 125 °C | 762.3 mA | 124.0 mA | 501.8 mA |

The fixed-bias BJT current increases about 35 times. The diode and emitter resistor together reduce the change to about 8%. This experiment assumes the same temperature for both the diode and transistor. It does not simulate their thermal contact or self-heating.

Thermal runaway requires feedback from increased dissipation to temperature and back to dissipation. The falling current of this MOSFET applies to one model and bias point. For a real part, check its linear-mode safe operating area at the intended voltage, current, duration and case temperature. [Infineon’s application note](https://www.infineon.com/assets/row/public/documents/24/42/infineon-applicationnote-linear-mode-operation-safe-operation-diagram-mosfets-applicationnotes-en.pdf#page=9) explains why local heating can still cause failure.

## 6. Check the plate and screen separately

For this simulation, follow the [tube library setup](../tubes/README.md#running-the-examples). The second circuit forces the control grid to +10 V relative to ground to illustrate a bias fault. It omits the physical leakage path. **Do not reproduce this fault on hardware.**

```spice
EL84 Vacuum Tube Plate Screen and Red-Plating Heat Budget
.INCLUDE "standard-analog.lib"
VB bplus 0 DC 250

* --- 1. Reference cathode-biased EL84 (150 Ohm cathode resistor, R_g2 = 1 kOhm) ---
VSP_OK bplus p_ok DC 0
RG2_OK bplus g2_ok 1k
RG1_OK g1_ok 0 220k
RK_OK k_ok 0 150
X_OK p_ok g2_ok g1_ok k_ok EL84

* --- 2. Fault model with control grid forced to +10 V DC ---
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

Subtract the cathode voltage from each electrode voltage before multiplying by current. The screen current follows from the 1 kΩ resistor drop, `(250 − V_g2) / 1000`.

| Condition | Plate current | Plate dissipation | Screen dissipation |
| --- | ---: | ---: | ---: |
| Reference bias | 42.71 mA | 10.37 W | 1.17 W |
| Forced grid voltage | 80.24 mA | 18.98 W | 2.11 W |

The [JJ EL84 datasheet](https://www.jj-electronic.com/images/stories/product/power_tubes/pdf/el84.pdf#page=1) lists limits of 12 W at the plate, 2 W at the screen and 65 mA cathode current. The fault exceeds all three. The heater adds about `6.3 × 0.760 = 4.79 W` to the enclosure budget. These DC examples cannot predict visible plate temperature or peak stress under signal.

## Reading the diagrams

![Heat paths, amplifier power flow, temperature feedback and tube limits](../../figures/audio-thermal-heat-management-diagram.svg)

Follow each heat path from the device to the air. A lower sink temperature can coincide with a hotter junction if the interface has high resistance.

![Stage loss against drive and load, warm-up over time and bias current against imposed temperature](../../figures/audio-thermal-heat-management-plot.svg)

Read the horizontal axis before comparing curves. The warm-up plot follows one circuit through time. The bias plot compares separate operating points at prescribed temperatures.

## Try It Yourself

1. Change only `R_CS_G` from 0.3 to 2.8. The steady junction temperature should rise by 37.5 °C. What happens to the sink temperature?
2. Add 11, 12, 13 and 14 V to the drive sweep. Find the largest estimated loss and record the actual output voltage there.
3. In the temperature sweep, change only `RE_FIX` to 0.33 Ω. Compare the fractional change in current before and after the edit.

## Remember This

Check several drive levels and loads. For each device, separate its own dissipation from the heat shared by the sink. Verify the operating point against the part’s ratings and the assumptions behind the model.

## Where to Go Next

- [Trace the output current in a transistor power stage](transistor-amp-speaker-power-junior-guide.md).
- [Compare JFET and MOSFET bias points](jfet-mosfet-audio-circuits-junior-guide.md).
- [Check tube limits under signal](../tubes/tube-soa-dissipation-junior-guide.md).
