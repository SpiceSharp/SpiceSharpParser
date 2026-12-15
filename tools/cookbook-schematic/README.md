# Cookbook schematic renderer

Use `cookbook-schematic` to render an accessible SVG for a
[cookbook circuit](../../circuits/README.md). The SPICE netlist provides the
component IDs, nodes and default values. The TOML layout specifies placement,
wiring and labels.

## Setup

Use Python 3.11 or later. Run the PowerShell commands from the repository
root. Skip this setup if you already installed both tools using the
[cookbook report instructions](../cookbook-report/README.md#setup).

```powershell
python -m venv tools\cookbook-schematic\.venv
.\tools\cookbook-schematic\.venv\Scripts\python -m pip install -e tools\cookbook-schematic
```

The package pins SchemDraw to the version used to generate the committed
schematics. Rendering is headless.

## Commands

Try the [PWM converter layout](../../circuits/cookbook/pure-spice/pwm-dac/schematic.toml)
first. Run `check`, then write a preview outside the recipe directory.

```powershell
$layout = 'circuits\cookbook\pure-spice\pwm-dac\schematic.toml'
.\tools\cookbook-schematic\.venv\Scripts\cookbook-schematic check $layout
.\tools\cookbook-schematic\.venv\Scripts\cookbook-schematic render $layout --output artifacts\pwm-preview.svg
```

The PWM layout displays eight components and should report zero warnings.
`check` validates the layout without importing SchemDraw. Both commands
report omitted components as warnings. Check the preview for crowded labels
and ambiguous crossings.

When the preview is ready, run `render` without `--output` to replace the
configured SVG. The layout resolves its netlist and output paths relative
to the TOML file. A command-line `--output` path is relative to the current
working directory.

```powershell
.\tools\cookbook-schematic\.venv\Scripts\cookbook-schematic render $layout
```

Run the [cookbook report](../cookbook-report/README.md#commands) to check
that the generated schematic matches the layout. The renderer writes only
the schematic. Update `response.svg` separately if the simulated behavior changes.

## Editing a layout

See the [layout format](../../.agents/skills/cookbook-schematic/references/layout-format.md)
for supported fields. Use component IDs and node names from the netlist,
route wires horizontally or vertically, and connect repeated node endpoints.
List the available element kinds with the following command. Append
`--json` for machine-readable output.

```powershell
.\tools\cookbook-schematic\.venv\Scripts\cookbook-schematic symbols
```

The [schematic workflow](../../.agents/skills/cookbook-schematic/SKILL.md)
describes the review steps for generated schematics.

## Tests

```powershell
.\tools\cookbook-schematic\.venv\Scripts\python -m unittest discover -s tools\cookbook-schematic\tests -v
```

