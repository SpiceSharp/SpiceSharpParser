# Tube lab 16 · Reducing a linear network around nonlinear tubes

[Open lab 16](../../interactive/tube-schur-mna-lab.html) · [All labs](tube-circuits-junior-labs.md) · [← Lab 15: Aliasing & Oversampling](tube-aliasing-oversampling-junior-guide.md) · [Lab 17: Ultra-Linear & SRPP →](tube-ultralinear-srpp-junior-guide.md)

## First experiment

Use the two-stage transient as a reference waveform. Identify which nodes connect to nonlinear devices before considering any matrix reduction.

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

```spice
Two-stage ECC83 preamp with RC coupling in FixedTrapezoidal .TRAN
.INCLUDE "standard-analog.lib"
.OPTIONS METHOD=FIXEDTRAP
VB b 0 280
VIN in 0 SIN(0 0.25 440)
RIN in g1 10k
RG1 g1 0 1MEG
RP1 b p1 100k
RK1 k1 0 1.5k
CK1 k1 0 2.2u
X1 p1 g1 k1 ECC83
CC1 p1 g2 22n
RGAIN g2 0 220k
RP2 b p2 100k
RK2 k2 0 1.5k
CK2 k2 0 22u
X2 p2 g2 k2 ECC83
COUT p2 out 47n
RLOAD out 0 470k
.TRAN 20.83u 6m
.MEAS TRAN out_pp PP V(out) FROM=2m TO=6m
.END
```

**Expected result** — The measured output swing is about 191 V peak to peak over the specified window. The actual circuit is two RC-coupled stages. It contains no three-control tone stack.

## Key ideas

Partition the linearized system as `A x + B y = f` and `C x + D y = g`. If the eliminated block `A` is invertible, solving for `x` leaves `(D − C A⁻¹ B)y = g − C A⁻¹ f`. In code, use linear solves rather than forming an explicit inverse. Reuse a factorization only while that block stays unchanged.

## Reading the circuit and plots

Follow one path from an input to a tube port through the linear network. Eliminating its internal variables must preserve the relationship between the voltage and current at that port. Compare a reconstructed output against the full solution.

![Lab 16 plot comparing full MNA matrix size N against reduced nonlinear tube port count M across five amplifiers on the left, and showing 1.7% to 12.4% live 48 kHz CPU load on the right.](../../figures/tube-lab-schur-mna-plot.svg)

![Lab 16 matrix diagram showing Schur-complement reduction collapsing a 30-node amplifier matrix into a pre-factored linear block plus a 2x2 tube port.](../../figures/tube-lab-schur-mna-diagram.svg)

## Try the interactive lab

[Open lab 16](../../interactive/tube-schur-mna-lab.html). Read the original and reduced matrix dimensions in presets 1 and 2. Preset 3 adds a tone stack. Identify why the number of linear variables and the number of tube ports can grow at different rates.

## Check your understanding

Does the netlist demonstrate a speedup?

<details>
<summary>Answer (click to expand)</summary>

No. It establishes a reference output. Compare the reduced algorithm and full solver with identical inputs, steps and tolerances, then measure runtime separately. Changing a component or timestep can invalidate cached coefficients.

</details>

## Related resources

- [FastKorenMnaTranSolver.cs](../../../../samples/tube-audio-studio/FastKorenMnaTranSolver.cs)
