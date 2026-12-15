# BVDelay — Delayed voltage source

`BVDelay1 OUT 0 IN 0 2m` copies the voltage at `IN` to `OUT` 2 ms later.
Each voltage is measured relative to ground (`0`) in this example.
The output terminals come first, followed by the sensing terminals and
the delay in seconds.

```text
BVDelay<name> out+ out- in+ in- delay [RELTOL=value] [ABSTOL=value]
```

Write the delay directly after the input nodes. The reader accepts
`RELTOL` and `ABSTOL` assignments and ignores `M`.

## Measure propagation delay

```spice
Delay a pulse by 2 ms
V1 IN 0 PULSE(0 1 1m 10u 10u 4m 10m)
BVDelay1 OUT 0 IN 0 2m
R1 OUT 0 1k
.TRAN 1u 9m 0 1u
.SAVE V(IN) V(OUT)
.MEAS TRAN propagation TRIG V(IN) VAL=0.5 RISE=1 TARG V(OUT) VAL=0.5 RISE=1
.END
```

![The input pulse begins at 1 ms and the output pulse begins at 3 ms. Both edges shift by the same 2 ms.](../figures/voltage-delay-plot.svg)

The input first crosses 0.5 V at 1.005 ms. The output crosses at about
3.005 ms, so [`propagation`](meas.md) should be about **0.002 s**. Both
edges should appear in the [transient](tran.md) traces. Allow enough time
for the delayed edge to occur before the simulation stops.

## Related devices

Keep the full `BVDelay` prefix. A [behavioral source](behavioral-source.md)
uses a `B` name and an expression. A [voltage-controlled voltage source](vcvs.md)
applies a gain to a control voltage. For a bidirectional path with
characteristic impedance and reflections, use a [transmission line](transmission-line.md).
