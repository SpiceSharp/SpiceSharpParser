# How the Koren tube equations produce current

[Tube bias checks and coefficients](analog-tube-models.md) · [Illustrated introduction](tubes/koren-tube-model-guide.md) · [Interactive controls](../interactive/koren-junior-playground.html)

At 250 V on the plate and −2 V on the grid, the ECC83 preset draws about **1.195 mA**. This page works through the calculation and explains why the power tube model needs a separate screen voltage.

The equations follow [Norman Koren’s model](https://www.normankoren.com/Audio/Tubemodspice_article.html) with the contact potential and numerical adjustments in [`standard-analog.lib`](../../SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib). Use volts and amperes throughout. Every electrode voltage here is measured relative to the cathode, so `Vpk = V(P) − V(K)`. A positive cathode voltage lowers the effective grid voltage.

## Triode current

A simple triode approximation raises the positive part of `Vpk / MU + Vgk + VCT` to a power. A sharp cutoff would force all smaller currents to zero. The library uses a smooth function of the grid and plate voltages instead.

```text
x   = KP * (1/MU + (Vgk + VCT) * (KVB + Vpk²)^(-0.5))
sp  = ln(1 + exp(min(30, x))) + max(x - 30, 0)
Ip  = (2/KG1) * (max(Vpk, 0) * sp / KP)^EX
Ig  = IG1 * max(Vgk, 0)^1.5
```

- `x` describes how far the device is into conduction. `KVB` keeps the denominator finite near zero plate voltage for the supplied presets.
- `sp` is a bounded-exponential implementation of softplus. It approaches zero for large negative inputs and follows `x` for large positive inputs.
- `Ip` is the modeled plate current. `Ig` adds grid loading when the grid becomes positive. The 1 TΩ leakage paths also carry tiny currents.

## Check the ECC83 result

Take `MU=105.6`, `EX=1.356`, `KG1=1381`, `KP=665`, `KVB=3288` and `VCT=0.421` from the [preset table](analog-tube-models.md#triode-model-and-accuracy). Hold `Vpk` at 250 V and calculate both grid biases.

| Intermediate value | `Vgk = −2 V` | `Vgk = −4 V` |
| --- | ---: | ---: |
| `sqrt(KVB + Vpk²)` | 256.49 V | 256.49 V |
| `x` | 2.20351 | −2.98184 |
| `sp` | 2.30825 | 0.04946 |
| `E1 = Vpk × sp / KP` | 0.86776 V | 0.01859 V |
| `Ip = 2 × E1^EX / KG1` | 1.19483 mA | 6.517 µA |

Change `VGA ga 0 -2` to `VGA ga 0 -4` in the [triode check](analog-tube-models.md#vacuum-triodes). The magnitude of `I(VPA)` should fall by a factor of about 183. The supply still delivers current, hence the negative sign in the output table.

## Pentode current

The screen controls most of the electron flow. The plate voltage mainly shapes the low-voltage knee. Keep `G1` (control grid) and `G2` (screen) separate when comparing currents.

```text
x   = KP * (1/MU + Vg1k * (1 + Vg2k²)^(-0.5) + VCT * Vg2k * (1 + KVB² + Vg2k²)^(-1))
sp  = ln(1 + exp(min(30, x))) + max(x - 30, 0)
E1  = max(Vg2k, 0) * sp / KP
Ip  = (2/KG1) * max(E1, 0)^EX * atan(max(Vpk, 0) / KVB)
Ig2 = (1/KG2) * max(E1, 0)^EX
Ig1 = IG1 * max(Vg1k, 0)^1.5
```

The two grid terms use different denominators. As `Vg2k` approaches zero, the denominator of the control-grid term stays finite and the contact-potential term goes to zero. At a large positive screen voltage the latter approaches `VCT / Vg2k`. The `atan` factor reduces plate current near zero plate voltage. Keep `KVB` positive because the plate expression divides by it.

At a fixed grid and screen bias, varying only the plate voltage leaves `Ig2` unchanged in this equation. A real screen can draw additional current at low plate voltage. The model cannot establish the peak screen dissipation of an overdriven amplifier.

## Numerical details

The internal `BX` source stores `x` relative to the cathode. In the pentode, `BE1` stores the next intermediate result. These helper voltages let the solver include changes in cathode potential in the [small-signal and Newton calculations](tubes/tube-newton-koren-junior-guide.md).

The exponential argument is capped at 30. Above 30, the added linear term preserves a slope of one without evaluating a very large exponential. The difference between true softplus and `x` at 30 is about `9.36 × 10⁻¹⁴`. The implementation is continuous there and its slope changes by a similarly small amount. Preserve the argument order of `min` and `max` when reproducing the library’s behavior at the boundary.

## Parameter reference

| Parameter | Effect when other parameters stay fixed |
| --- | --- |
| `MU` | Changes the grid-to-plate scaling. The local amplification factor depends on bias. |
| `KG1`, `KG2` | Divide plate and screen current respectively. A larger divisor reduces that current. |
| `EX` | Shapes the current curve. Increasing the exponent increases the result for a base above one and decreases it below one. |
| `KP` | Changes the sharpness of the transition into conduction. |
| `KVB` | Softens the low-voltage denominator in a triode and sets the plate knee in a pentode. |
| `VCT` | Shifts the effective grid voltage. Its effect in the pentode also depends on the screen voltage. |
| `IG1` | Sets the positive-grid current at +1 V. Setting it to zero disables this contribution. |
| `CGK`, `CGP`, `CPK` | Set fixed interelectrode capacitances. Grid-to-plate capacitance can increase the effective input capacitance through the Miller effect. |
