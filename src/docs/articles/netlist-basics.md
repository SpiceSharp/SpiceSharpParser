# Reading and writing a SPICE netlist

How much of a 6 V supply appears between two resistors? A **netlist**
describes the circuit in text. A **node** is a connection shared by
component terminals. Here the node named `OUT` is the junction where
we want to measure the voltage.

![A 6 V source drives R1 of 1 kΩ and R2 of 2 kΩ in series. OUT is the junction above R2.](../figures/netlist-basics-schematic.svg)

Save the following as `divider.cir` and use the [operating point
program](op.md#c-api) to print the output. Expect **4 V**.

```spice
Six-volt divider
* The two resistors share the OUT node.
V1 IN 0 6
R1 IN OUT 1k
R2 OUT 0 2k
.OP
.SAVE V(OUT)
+ I(V1)
.END
```

## Trace the circuit

### Read a component line

Each field of `R1 IN OUT 1k` has a job.

| Field | Meaning |
| --- | --- |
| `R1` | The first letter selects a resistor. The full name identifies this particular resistor. |
| `IN` and `OUT` | The two ends of the resistor. Repeating `OUT` on the `R2` line joins the two resistors. |
| `1k` | Its resistance in ohms. Here `k` multiplies the number by 1,000. |

`V1 IN 0 6` sets the voltage at `IN` to 6 V above ground. On a
[voltage source](voltage-source.md), the first node is the positive
terminal and the second is the negative terminal. Give each component
in the same circuit or subcircuit its own name.

### Read the surrounding lines

- **First line.** The parser uses it as a title by default, even if it
  looks like a component. Lines starting with `*` are comments.
- **Lines starting with a dot.** [`.OP`](op.md) asks for the steady
  voltages and currents. [`.SAVE`](save.md) selects the signals to read.
- **Lines starting with `+`.** The line continues the preceding statement.
  Here the two lines mean `.SAVE V(OUT) I(V1)`.
- **Last line.** `.END` closes the circuit. Inside the file, `.ENDS`
  closes a [subcircuit](subckt.md) and `.ENDL` closes a named
  [library section](lib.md).

### Check the answer

1. The resistors are in series, so their resistances add to 3 kΩ.
2. The same current flows through both. Divide 6 V by 3 kΩ to get 2 mA.
3. `OUT` is one end of `R2` and ground is the other. The voltage across
   `R2` is 2 mA × 2 kΩ = **4 V**.

**Why is `I(V1)` negative?** SPICE counts current entering a source's
positive terminal as positive. Here current leaves that terminal to
supply the resistors, so the reading is **−0.002 A**. To see it, change
the export name in the C# program to `I(V1)` and the printed unit to amperes.

## Read the values

The component determines the unit. For instance, `1m` on an inductor is
1 mH and `1m` on a resistor is 1 mΩ. Use a decimal point in the netlist.

| Scale | Suffix | Example | Value in base units |
| --- | --- | --- | ---: |
| Tera | `T` | `1T` | `1e12` |
| Giga | `G` | `1G` | `1e9` |
| Mega | `MEG` | `2.2MEG` | `2.2e6` |
| Kilo | `k` | `4.7k` | `4700` |
| Milli | `m` or `M` | `1M` | `0.001` |
| Micro | `u` | `10u` | `1e-5` |
| Nano | `n` | `47n` | `4.7e-8` |
| Pico | `p` | `22p` | `2.2e-11` |
| Femto | `f` | `1f` | `1e-15` |

**Use `1MEG` for one million.** Writing `1M` instead changes a value by a
factor of a billion.

Use the ASCII letter `u` for micro, as in `1uF`. The characters `µ` and
`μ` are not recognized as scale factors. For a one-farad capacitor, write
`C1 IN 0 1`. In `C1 IN 0 1F`, the parser reads `F` as femto.

## Try a change

Change `R2` to `1k` and run the same program again. Equal resistors give
3 V at `OUT`. To compare several loads in one run, replace the fixed
resistance with a [parameter](param.md) and add a [`.STEP` sweep](step.md).

If the first device is missing, check the title. If a node has an unexpected
voltage, check its spelling, the terminal order and the DC path to `0`.
For compiler messages, look up the code in the [diagnostic
reference](../diagnostics.md).

---

**[Beginner path · 1 of 7](../learning-paths.md#beginner)** · [Run a simulation →](intro.md)
