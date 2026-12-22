from pathlib import Path
from tempfile import TemporaryDirectory
import unittest

from cookbook_schematic.config import load_layout, layout_warnings
from cookbook_schematic.render import render_layout


NETLIST = """Tube stage test
.SUBCKT ECC83 P G K
R1 P K 100k
.ENDS ECC83
.SUBCKT EL34 P G2 G1 K
R1 P K 50k
.ENDS EL34
VB bplus 0 300
VIN in 0 SIN(0 0.5 1k)
RP bplus plate1 100k
X1 plate1 in 0 ECC83
RL bplus plate2 2.5k
X2 plate2 bplus plate1 0 EL34
.END
"""

LAYOUT = """version = 1
[schematic]
netlist = "tubes.cir"
description = "Test schematic with a vacuum triode and pentode resolved from subcircuits."

[[elements]]
id = "VIN"
start = [0, 3]
end = [0, 0]

[[elements]]
id = "X1"
start = [3, 0]
end = [3, 3]
terminals = ["0", "plate1"]

[[elements]]
id = "RP"
start = [3, 6]
end = [3, 3]

[[elements]]
id = "X2"
start = [7, 0]
end = [7, 3]
terminals = ["0", "plate2"]

[[elements]]
id = "RL"
start = [7, 6]
end = [7, 3]

[[elements]]
id = "VB"
start = [10, 0]
end = [10, 6]
terminals = ["0", "bplus"]

[[wires]]
node = "in"
points = [[0, 3], [2.1, 3], [2.1, 1.5]]

[[wires]]
node = "plate1"
points = [[3, 3], [6.1, 3], [6.1, 1.36]]

[[wires]]
node = "bplus"
points = [[3, 6], [10, 6]]

[[wires]]
node = "0"
points = [[0, 0], [10, 0]]
"""


class VacuumTubeSchematicTests(unittest.TestCase):
    def test_resolves_subckt_tubes_and_renders_triode_and_pentode(self):
        with TemporaryDirectory() as temporary_name:
            directory = Path(temporary_name)
            (directory / "tubes.cir").write_text(NETLIST, encoding="utf-8")
            layout_path = directory / "schematic.toml"
            layout_path.write_text(LAYOUT, encoding="utf-8")

            layout = load_layout(layout_path)
            output = render_layout(layout)
            svg = output.read_text(encoding="utf-8")

            self.assertEqual(layout.elements[1].kind, "triode")
            self.assertEqual(layout.elements[3].kind, "pentode")
            self.assertEqual(layout_warnings(layout), [])
            self.assertIn("X1", svg)
            self.assertIn("X2", svg)
            self.assertIn("<circle", svg)


if __name__ == "__main__":
    unittest.main()
