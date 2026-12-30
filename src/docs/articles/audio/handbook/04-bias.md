# Lesson 4 · Center a signal on a single supply

[← Lesson 3](03-loading.md) · [Handbook](../audio-circuits-spice-junior-handbook.md) · [Run this example](../audio-circuits-spice-junior-handbook.md#run-the-labs-in-c) · [Lesson 5 →](05-preamp.md)

A sine wave swings between −1 and +1 V. A stage powered from 0 to 9 V needs room to handle both halves. Use two equal resistors to set the resting voltage at 4.5 V and a capacitor to connect the source.

Save the following as `04-bias.cir` and run `dotnet run -- 04-bias.cir` with the [handbook program](../audio-circuits-spice-junior-handbook.md#run-the-labs-in-c).

```spice
* Lab 4: Biasing and AC coupling on a 9 V supply
V_BAT vcc 0 DC 9
VIN in 0 SIN(0 1 1k)

* Set the midpoint to 4.5 V with two 10 kOhm resistors
R_TOP vcc mid 10k
R_BOT mid 0   10k

* Input coupling cap lifts the +/-1 V AC wave onto +4.5 V DC
C_IN in mid 2.2u

* Output coupling cap strips +4.5 V DC back off so output swings around 0 V
C_OUT mid out 2.2u
R_LOAD out 0 10k

.TRAN 20u 10m 0 20u
.MEAS TRAN mid_avg AVG V(mid) FROM=5m TO=10m
.MEAS TRAN mid_max MAX V(mid) FROM=5m TO=10m
.MEAS TRAN mid_min MIN V(mid) FROM=5m TO=10m
.MEAS TRAN out_avg AVG V(out) FROM=5m TO=10m
.MEAS TRAN out_max MAX V(out) FROM=5m TO=10m
.SAVE V(in) V(mid) V(out)
.END
```

## Read two voltages separately

| Node | Average | Range or peak |
| --- | ---: | --- |
| `mid` | 4.49 V | About 3.49 to 5.49 V |
| `out` | About −0.009 V | Positive peak near 0.993 V |

`R_TOP` and `R_BOT` establish the DC bias. `C_IN` passes the changing part of the source voltage while allowing `mid` to sit at a different DC level. `C_OUT` does the same for the load. `R_LOAD` gives `out` a DC path to ground.

The sample averages need only be close to the ideal DC values. The finite window includes a small settling transient. This passive network demonstrates biasing. It has no active device that can clip against supply rails.

## Change one thing

Set `R_TOP` to `20k`. Predict the new bias using `9 × 10 / (20 + 10)`. Check that `mid_avg` moves close to 3 V while `out_avg` stays close to zero. A lower bias gives less room for a negative excursion in a following single-supply stage.

[How capacitors store charge](../../capacitor.md) · [Measure an average](../../meas-statistics.md)

---

[← Lesson 3](03-loading.md) · [Handbook](../audio-circuits-spice-junior-handbook.md) · [Run this example](../audio-circuits-spice-junior-handbook.md#run-the-labs-in-c) · [Lesson 5 →](05-preamp.md)
