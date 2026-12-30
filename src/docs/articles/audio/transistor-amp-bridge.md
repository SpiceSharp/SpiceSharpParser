# Bridge drive and the fourfold power estimate

[Power amplifiers](transistor-amp-speaker-power-junior-guide.md) · Part 3 of 4 · [Previous — Coupling](transistor-amp-coupling.md) · [Next — Supply and heat](transistor-amp-supply.md)

What if one speaker terminal moves up by 3 V while the other moves down
by 3 V? The speaker sees 6 V. A bridge-tied load (BTL) uses this difference
to get more signal swing from one supply.

## Measure across the load

Run the [transient simulation](../tran.md) with the [file example](../../../../PROJECT_GUIDE.md#quick-example).
The single-ended branch uses the capacitor from lesson 2. The bridge
uses two output stages with opposite input signals centered on 6 V.
Both speaker terminals are driven. Keep `RSPK_BTL` between `btl_a` and
`btl_b` and measure `V(btl_a,btl_b)`.

```spice
Single-Supply (+12 V) Cap-Coupled vs Bridge-Tied Load (BTL)
VCC vcc 0 12

* Opposite-phase audio drives centered at +6.0 V (Vcc / 2)
VDRIVE_P in_p 0 SIN(6 3.5 1k)
VDRIVE_N in_n 0 SIN(6 -3.5 1k)

* --- Single-ended stage with a 2200 uF coupling capacitor ---
RS1 vcc bs_t 150
DS1 bs_t in_p DBIAS
DS2 in_p bs_b DBIAS
RS2 bs_b 0 150
QS1 vcc bs_t es1 QN_PWR
QS2 0   bs_b es2 QP_PWR
RES1 es1 se_out 0.33
RES2 es2 se_out 0.33
COUT se_out spk_se 2200u IC=6
RSPK_SE spk_se 0 8

* --- Bridge-Tied Load (BTL) Half A (+drive) & Half B (-drive), NO Cout ---
RA1 vcc ba_t 150
DA1 ba_t in_p DBIAS
DA2 in_p ba_b DBIAS
RA2 ba_b 0 150
QA1 vcc ba_t ea1 QN_PWR
QA2 0   ba_b ea2 QP_PWR
REA1 ea1 btl_a 0.33
REA2 ea2 btl_a 0.33

RB1 vcc bb_t 150
DB1 bb_t in_n DBIAS
DB2 in_n bb_b DBIAS
RB2 bb_b 0 150
QB1 vcc bb_t eb1 QN_PWR
QB2 0   bb_b eb2 QP_PWR
REB1 eb1 btl_b 0.33
REB2 eb2 btl_b 0.33

* Measure between the two driven speaker terminals
RSPK_BTL btl_a btl_b 8

.MODEL QN_PWR NPN(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05)
.MODEL QP_PWR PNP(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05)
.MODEL DBIAS  D(IS=1e-12 N=1.0 RS=0.5)

.TRAN 10u 5m 0 10u UIC
.MEAS TRAN se_vrms  RMS V(spk_se)        FROM=2m TO=5m
.MEAS TRAN btl_vrms RMS V(btl_a, btl_b)  FROM=2m TO=5m
.MEAS TRAN btl_dc   AVG V(btl_a, btl_b)  FROM=2m TO=5m
.END
```

| Configuration | Measured RMS | Average power in 8 Ω |
| --- | ---: | ---: |
| Single-ended | 2.299 V | 0.661 W |
| Bridge | 4.356 V | 2.372 W |

The ratio is `(4.356 / 2.299)² ≈ 3.59`. The average differential voltage
`btl_dc` is within a microvolt of zero for these matched models. Real
offsets and startup transients can differ. The single-ended branch starts
with `COUT` already charged because the simulation uses `UIC` and `IC=6`.

## Reading the power estimate

![Output paths and the two active terminals of a bridge.](../../figures/transistor-amp-power-architecture-diagram.svg)

In an ideal bridge, both halves keep the same swing they would have
individually into the load. Twice the RMS voltage across the same
resistance gives four times the average power. [TI derives this relation for
the TPA4861](https://www.ti.com/lit/ds/symlink/tpa4861.pdf#page=13).

Each half must now supply the current associated with the **full**
differential swing. Under balanced drive an 8 Ω bridge loads each half
like 4 Ω. The emitter resistors and transistor voltage drops reduce
the available swing in this example. The comparison also includes the
single-ended coupling network.

## Check your understanding

In the [workbench](../../interactive/transistor-amp-speaker-power-lab.html),
compare both output modes at one supply voltage. Which voltage would a
measurement from `btl_a` to ground miss?

<details>
<summary>Follow one instant</summary>

Suppose `btl_a` is at 9 V and `btl_b` is at 3 V. The speaker sees
`9 − 3 = 6 V`. A measurement of the first terminal alone includes its
DC bias and misses the opposite terminal's contribution.

</details>

Continue to [supply ripple and heat](transistor-amp-supply.md). Compare
this method of driving a load with the impedance transformation in a
[tube output stage](../tubes/tube-transformer-junior-guide.md).
