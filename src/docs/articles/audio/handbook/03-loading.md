# Lesson 3 · Find where the signal went

[← Lesson 2](02-filters.md) · [Handbook](../audio-circuits-spice-junior-handbook.md) · [Run this example](../audio-circuits-spice-junior-handbook.md#run-the-labs-in-c) · [Lesson 4 →](04-bias.md)

A source produces 1 V with nothing connected. Attach a 10 kΩ input to its 50 kΩ output resistance and you get only one sixth of that voltage. Can a stage with a voltage gain near one recover the signal?

Save the following as `03-loading.cir` and run `dotnet run -- 03-loading.cir` with the [handbook program](../audio-circuits-spice-junior-handbook.md#run-the-labs-in-c).

```spice
* Lab 3: Loading a 50 kOhm source directly and through a buffer
.SUBCKT OPAMP_BUF INP INM OUT
RIN INP INM 10MEG
E1 INT 0 INP INM 100k
ROUT INT OUT 50
.ENDS

* High-Z source (e.g. passive pickup + volume pot = 50 kOhm Zout)
V_SRC src 0 DC 0 AC 1

* CASE A: 10 kOhm load connected directly
R_ZOUT_A src direct_out 50k
R_LOAD_A direct_out 0 10k

* CASE B: 10 kOhm load driven by a voltage follower
R_ZOUT_B src buf_in 50k
XBUF buf_in buf_out buf_out OPAMP_BUF
R_LOAD_B buf_out 0 10k

.AC DEC 20 20 20k
.MEAS AC direct_1k FIND VM(direct_out) AT=1k
.MEAS AC buf_1k    FIND VM(buf_out)    AT=1k
.SAVE VM(direct_out) VM(buf_out)
.END
```

## Compare equal loads

| Path | Node | Expected magnitude at 1 kHz |
| --- | --- | ---: |
| Direct | `direct_out` | 0.1667 V |
| Through the buffer | `buf_out` | 0.99999 V |

In the direct path, the voltage divider gives `1 V × 10 / (50 + 10)`. The buffer draws very little input current and supplies the load current from its output. Its output follows the input because `XBUF` connects the output to the inverting input.

`.SUBCKT` defines the model once. The terminals on `XBUF` follow the order `INP INM OUT`. The controlled source inside the model supplies the energy. A physical amplifier needs a power supply and has limits on current, voltage swing and bandwidth. This model leaves those limits out.

## Change one thing

Change `R_LOAD_A` to `500k`. A load ten times the source resistance still loses about 9% of the voltage. Check for 0.909 V, or −0.83 dB. Decide whether that loss fits your application.

[Signal levels and impedance](../analog-audio-signal-chain-levels-junior-guide.md) · [Op-amp feedback](../opamp-audio-junior-guide.md)

---

[← Lesson 2](02-filters.md) · [Handbook](../audio-circuits-spice-junior-handbook.md) · [Run this example](../audio-circuits-spice-junior-handbook.md#run-the-labs-in-c) · [Lesson 4 →](04-bias.md)
