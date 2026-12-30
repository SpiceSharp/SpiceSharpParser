# .APPENDMODEL Statement

Use `.APPENDMODEL` to copy settings from one [model](model.md) to
another. In `.APPENDMODEL shared signal`, `shared` supplies the settings
and `signal` receives them. **The source comes first.**

Keep the two definitions and the directive together inside a
[.SUBCKT](subckt.md) when using the default reader. See the
[top-level limitation](#top-level-limitation) below.

## Example

```spice
Add series resistance to a diode model
.SUBCKT diodeBlock P N
.MODEL shared D(Rs=0.568)
.MODEL signal D(Is=2.52e-9 N=1.752)
.APPENDMODEL shared signal
D1 P N signal
.ENDS diodeBlock
V1 IN 0 5
R1 IN OUT 1k
X1 OUT 0 diodeBlock
.OP
.SAVE V(OUT)
.END
```

The diode uses the combined `signal` model. Expect **about 0.653 V**
at `OUT`. You can get the same result by replacing both model lines and
the `.APPENDMODEL` line with this single definition.

```spice
.MODEL signal D(Is=2.52e-9 N=1.752 Rs=0.568)
```

If the destination already has an assignment with the same name and case,
the source value replaces it.

## Syntax

```text
.APPENDMODEL <source> <destination>
.APPENDMODEL <source> <source_type> <destination_or_pattern> <destination_type>
```

Use the same spelling and case as the model declarations. The processor
looks up models in the same scope, either at the top level or inside a
[.SUBCKT](subckt.md) definition.

## Multiple destinations

Replace the `.APPENDMODEL` line with `.APPENDMODEL shared D * D` to apply
the parameters to all other diode models in this scope. The four-argument
form also accepts patterns such as `"signal*"`. The two-argument form with
`*` targets every other model, regardless of type.

## Top-level limitation

The preprocessor merges the settings but leaves a top-level
`.APPENDMODEL` in the netlist. The default reader then reports
[SSP3004](../diagnostics.md#ssp3004). Use the single combined
`.MODEL` line shown above for a top-level device.

<a id="mna-view"></a>

## How the merged parameters affect diode current

[Modified nodal analysis](solver/mna.md) (MNA) uses the merged parameters to calculate
diode current and conductance. The merge itself adds no equations.
