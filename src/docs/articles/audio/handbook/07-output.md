# Lesson 7 · Supply current to a low resistance

[← Lesson 6](06-clipping.md) · [Handbook](../audio-circuits-spice-junior-handbook.md) · [Run this example](../audio-circuits-spice-junior-handbook.md#run-the-labs-in-c) · [Lesson 8 →](08-system.md)

A preamp with 1 kΩ of output resistance can produce 5 V peak with no load. What happens when the load is only 8 Ω? Compare a direct connection with a complementary transistor pair driven by the same signal.

Save the following as `07-output.cir` and run `dotnet run -- 07-output.cir` with the [handbook program](../audio-circuits-spice-junior-handbook.md#run-the-labs-in-c).

```spice
* Lab 7: Why Speakers Need a Power Stage — 1 kOhm Preamp vs. Class-AB Push-Pull into 8 Ohms
.MODEL QPWR_N NPN(IS=1e-13 BF=100 VAF=80 RB=1 RC=0.2 RE=0.1)
.MODEL QPWR_P PNP(IS=1e-13 BF=100 VAF=80 RB=1 RC=0.2 RE=0.1)
.MODEL D1N4148 D(IS=2.52n N=1.752 RS=0.568)

V_POS vpos 0 DC 12
V_NEG vneg 0 DC -12
VIN src 0 SIN(0 5 1k)

* CASE A: Preamp (1 kOhm Zout) tries to drive an 8 Ohm speaker directly
R_PRE src direct_spk 1k
R_SPK_A direct_spk 0 8

* CASE B: Complementary Class-AB Push-Pull Output Stage (2 bias diodes + 0.33 Ohm ballast)
R_BP vpos b_top 1k
D_B1 b_top src D1N4148
D_B2 src b_bot D1N4148
R_BN b_bot vneg 1k

Q_N vpos b_top e_n QPWR_N
Q_P vneg b_bot e_p QPWR_P
R_EN e_n ab_spk 0.33
R_EP e_p ab_spk 0.33
R_SPK_B ab_spk 0 8

.TRAN 10u 6m 0 10u
.MEAS TRAN direct_pk MAX V(direct_spk) FROM=3m TO=6m
.MEAS TRAN ab_pk     MAX V(ab_spk)     FROM=3m TO=6m
.FOUR 1k V(ab_spk)
.SAVE V(direct_spk) V(ab_spk)
.END
```

## Compare voltage and current

The direct path gives `5 × 8 / (1000 + 8) ≈ 0.0397 V` peak. The transistor stage delivers about **4.58 V peak**, or `4.58 / 8 ≈ 0.57 A` peak. Its simulated THD is about 0.22%.

The two output transistors draw energy from the ±12 V supplies. One supplies most of the current for positive swings and the other for negative swings. The bias diodes reduce the gap near zero where both devices would otherwise conduct very little. The two 0.33 Ω emitter resistors produce a voltage drop as current increases.

For a nearly sinusoidal voltage into a resistance, `P ≈ Vpeak² / (2R)` gives about 1.31 W. A loudspeaker's impedance varies with frequency. This test uses an 8 Ω resistor, so it cannot predict acoustic loudness, device temperatures or protection limits.

## Change one thing

Change only `R_SPK_A` to `16`. The direct peak should rise to about 79 mV. Check that `ab_pk` stays the same and explain which branch changed.

[Output stages](../transistor-amp-speaker-power-junior-guide.md) · [Speaker impedance](../speaker-impedance-plots-junior-guide.md)

---

[← Lesson 6](06-clipping.md) · [Handbook](../audio-circuits-spice-junior-handbook.md) · [Run this example](../audio-circuits-spice-junior-handbook.md#run-the-labs-in-c) · [Lesson 8 →](08-system.md)
