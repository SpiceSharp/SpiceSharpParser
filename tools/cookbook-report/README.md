# Cookbook report

Use `cookbook-report` to check the [circuit cookbook](../../circuits/README.md)
without modifying the recipes. It checks the README sections, analysis and
output directives, schematic layout and accessible metadata in both SVGs.
It also compares `schematic.svg` byte for byte with a temporary render.

The report counts measurement rows. To verify the numerical results, run
the [simulation tests](../../circuits/README.md#verify-the-cookbook).
The report does not regenerate or compare the waveform data in `response.svg`.

## Setup

Use Python 3.11 or later. Run the PowerShell commands from the repository
root. The report and [schematic renderer](../cookbook-schematic/README.md)
share one virtual environment. If it already exists, skip the first command.

```powershell
python -m venv tools\cookbook-schematic\.venv
.\tools\cookbook-schematic\.venv\Scripts\python -m pip install `
  -e tools\cookbook-schematic -e tools\cookbook-report
```

## Commands

Without a path, the tool checks every directory containing a `.cir` file
under `circuits/cookbook`. Pass a recipe directory to narrow the check.

```powershell
.\tools\cookbook-schematic\.venv\Scripts\cookbook-report
.\tools\cookbook-schematic\.venv\Scripts\cookbook-report circuits\cookbook\pure-spice\pwm-dac
```

For CI, write JSON to a file and fail on warnings. The tool creates missing
parent directories.

```powershell
.\tools\cookbook-schematic\.venv\Scripts\cookbook-report `
  --format json --output artifacts\cookbook-report.json --warnings-as-errors
```

Use `--skip-freshness` to check existing files and layouts without importing
SchemDraw or comparing the schematic with a fresh render.

## Reading the report

| Result | Next step |
| --- | --- |
| `CBR100` | Keep exactly one `.cir` in the recipe directory. Save experimental copies outside the cookbook. |
| `CBR206` | Compare the rows under **Verified Measurements** with the [`.MEAS`](../../src/docs/articles/meas.md) statements. A separate `.FOUR` result can explain a count difference. |
| `CBR306` | Use [`cookbook-schematic check`](../cookbook-schematic/README.md#commands) to locate a layout error. |
| `CBR311` | Preview the changed schematic, regenerate `schematic.svg` and repeat the report. |

Exit code `0` means the check passed. Code `1` indicates findings that fail
the check, including warnings when `--warnings-as-errors` is set. Code `2`
indicates a usage error or a required tool dependency is unavailable.

## Tests

```powershell
.\tools\cookbook-schematic\.venv\Scripts\python -m unittest discover `
  -s tools\cookbook-report\tests -v
```
