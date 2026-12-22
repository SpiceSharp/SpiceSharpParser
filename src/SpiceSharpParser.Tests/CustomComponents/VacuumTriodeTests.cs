using System;
using System.Collections.Generic;
using System.IO;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.Analysis;
using SpiceSharpParser.CustomComponents.Analog;
using SpiceSharpParser.Testing;
using SpiceSharpParser.Validation;
using Xunit;

namespace SpiceSharpParser.Tests.CustomComponents
{
    public class VacuumTriodeTests
    {
        [Theory]
        [InlineData("ECC83", 100, -1, 0.5e-3)]
        [InlineData("ECC83", 250, -2, 1.2e-3)]
        [InlineData("12BH7A", 250, -10.5, 11.5e-3)]
        [InlineData("12BH7A", 250, -14, 4e-3)]
        [InlineData("12BH7A", 250, -23, 50e-6)]
        [InlineData("ECC82", 250, -8.5, 10.5e-3)]
        [InlineData("ECC82", 100, 0, 11.8e-3)]
        [InlineData("ECC81", 250, -2, 10.0e-3)]
        [InlineData("ECC81", 100, -1, 3.7e-3)]
        [InlineData("6SN7GT", 250, -8, 9.0e-3)]
        [InlineData("6SN7GT", 90, 0, 10.0e-3)]
        [InlineData("ECC88", 90, -1.3, 15.0e-3)]
        [InlineData("300B", 300, -61, 60.0e-3)]
        [InlineData("300B", 350, -74, 60.0e-3)]
        [InlineData("300B", 400, -87, 60.0e-3)]
        public void PlateCurrent_FollowsTypicalCharacteristicsWithElevatedCathode(
            string tube, double plateVoltage, double gridVoltage, double expected)
        {
            var analog = AnalogSubcircuitLibrary.LoadBuiltIn();
            Assert.Equal(new[] { "P", "G", "K" }, analog.Library[tube].Pins);
            var circuit = new Circuit(
                new VoltageSource("VK", "k", "0", 25),
                new VoltageSource("VP", "p", "k", plateVoltage),
                new VoltageSource("VG", "g", "k", gridVoltage));
            AddTriode(analog, circuit, tube, "X1", "p", "g", "k");

            var op = new OP("op");
            var current = new RealCurrentExport(op, "VP");
            double measured = double.NaN;
            foreach (int unused in op.Run(circuit))
            {
                measured = -current.Value;
            }

            double tolerance = expected < 100e-6 ? 0.15 : 0.08;
            Assert.InRange(measured, expected * (1 - tolerance), expected * (1 + tolerance));
        }

        [Theory]
        [InlineData("ECC83", "250", "-2", 1.6e-3, 62500, 1.6e-12, 1.6e-12, 0.33e-12)]
        [InlineData("12BH7A", "250", "-10.5", 3.1e-3, 5300, 3.2e-12, 2.6e-12, 0.5e-12)]
        [InlineData("ECC82", "250", "-8.5", 2.2e-3, 7700, 1.6e-12, 1.5e-12, 0.4e-12)]
        [InlineData("ECC81", "250", "-2", 5.5e-3, 10900, 2.2e-12, 1.5e-12, 0.5e-12)]
        [InlineData("6SN7GT", "250", "-8", 2.6e-3, 7700, 3.0e-12, 4.0e-12, 1.2e-12)]
        [InlineData("ECC88", "90", "-1.3", 12.5e-3, 2640, 3.3e-12, 1.4e-12, 1.8e-12)]
        [InlineData("300B", "300", "-61", 5.5e-3, 700, 9.0e-12, 15.0e-12, 4.3e-12)]
        public void SmallSignalResponse_MatchesDataSheet(
            string tube, string plateVoltage, string bias, double gm, double rp, double cgk, double cgp, double cpk)
        {
            // Drive the grid of one section and the plate of another with 1 V AC.
            var model = SpiceNetlistTestHelper.ParseAndRead(
                "Small-signal triode parameters",
                $"VP1 p1 0 {plateVoltage}",
                $"VG1 g1 0 DC {bias} AC 1",
                $"VP2 p2 0 DC {plateVoltage} AC 1",
                $"VG2 g2 0 {bias}",
                ".AC LIN 2 1k 2k",
                ".MEAS AC transconductance FIND IR(VP1) AT=1k",
                ".MEAS AC conductance FIND IR(VP2) AT=1k",
                ".MEAS AC feedback FIND II(VP1) AT=1k",
                ".MEAS AC input FIND II(VG1) AT=1k",
                ".MEAS AC output FIND II(VP2) AT=1k",
                ".END");
            var library = AnalogSubcircuitLibrary.LoadBuiltIn().Library;
            library.AddInstance(model.Circuit, tube, "X1", "p1", "g1", "0");
            library.AddInstance(model.Circuit, tube, "X2", "p2", "g2", "0");
            SpiceSimulationTestHelper.RunSimulations(model);

            double Current(string name) => SpiceNetlistAssertions.AssertMeasurementSuccess(model, name).Value;
            Assert.InRange(-Current("transconductance"), 0.95 * gm, 1.05 * gm);
            Assert.InRange(-1 / Current("conductance"), 0.95 * rp, 1.05 * rp);
            const double omega = 2 * Math.PI * 1000;
            Assert.Equal(cgp, Current("feedback") / omega, 15);
            Assert.Equal(cgk + cgp, -Current("input") / omega, 15);
            Assert.Equal(cpk + cgp, -Current("output") / omega, 15);
        }

        [Theory]
        [InlineData("ECC83", -30, 500e-6)]
        [InlineData("12BH7A", -30, 650e-6)]
        [InlineData("ECC82", -30, 500e-6)]
        [InlineData("ECC81", -20, 500e-6)]
        [InlineData("6SN7GT", -30, 600e-6)]
        [InlineData("ECC88", -20, 800e-6)]
        [InlineData("300B", -120, 1e-3)]
        public void GridSweep_LoadsPositiveGridAndCutsOffAtNegativeBias(string tube, int cutoffVoltage, double gridCurrent)
        {
            var model = SpiceNetlistTestHelper.ParseAndRead(
                "Sweep from cutoff through positive grid drive",
                "VP p 0 100",
                "VG g 0 0",
                $".DC VG {cutoffVoltage} 1 1",
                $".MEAS DC cutoff FIND I(VP) AT={cutoffVoltage}",
                ".MEAS DC conducting FIND I(VP) AT=0",
                ".MEAS DC leakage FIND I(VG) AT=-1",
                ".MEAS DC loading FIND I(VG) AT=1",
                ".END");
            AnalogSubcircuitLibrary.LoadBuiltIn().Library.AddInstance(model.Circuit, tube, "X1", "p", "g", "0");
            SpiceSimulationTestHelper.RunSimulations(model);

            double Current(string name) => SpiceNetlistAssertions.AssertMeasurementSuccess(model, name).Value;
            Assert.InRange(-Current("cutoff"), 0, 1e-8);
            Assert.True(-Current("conducting") > 1e-3);
            Assert.InRange(Math.Abs(Current("leakage")), 0, 1e-10);
            Assert.Equal(gridCurrent, -Current("loading"), 9);
        }

        [Fact]
        public void PlateSweep_StaysFiniteAndBlocksReverseCurrentDuringOverdrive()
        {
            var model = SpiceNetlistTestHelper.ParseAndRead(
                "Stress the exponential at low plate voltage",
                "VP p 0 0",
                "VG g 0 100",
                ".DC VP -10 10 5",
                ".SAVE I(VP)",
                ".END");
            AnalogSubcircuitLibrary.LoadBuiltIn().AddEcc83(model.Circuit, "X1", "p", "g", "0");

            var samples = SpiceSimulationTestHelper.RunDc(model, "I(VP)");
            Assert.Equal(5, samples.Length);
            Assert.All(samples, point => Assert.True(double.IsFinite(point.Item2)));
            Assert.InRange(Math.Abs(samples[0].Item2), 0, 1e-10);
            Assert.Equal(0, samples[2].Item2, 12);
            Assert.True(samples[4].Item2 < 0);
        }

        [Fact]
        public void ParameterOverride_ChangesOnlyTheSelectedSection()
        {
            var model = SpiceNetlistTestHelper.ParseAndRead(
                "Double KG1 to halve plate current in the second section",
                "VP1 p1 0 250",
                "VP2 p2 0 250",
                "VG g 0 -2",
                ".OP",
                ".SAVE I(VP1) I(VP2)",
                ".END");
            var analog = AnalogSubcircuitLibrary.LoadBuiltIn();
            analog.AddEcc83(model.Circuit, "XA", "p1", "g", "0");
            analog.AddEcc83(
                model.Circuit,
                "XB",
                "p2",
                "g",
                "0",
                new Dictionary<string, string> { ["KG1"] = "2762" });

            var currents = SpiceSimulationTestHelper.RunOp(model, "I(VP1)", "I(VP2)");
            Assert.InRange(-currents[0], 1.18e-3, 1.21e-3);
            Assert.Equal(currents[0] / 2, currents[1], 9);
        }

        [Fact]
        public void DirectNetlist_InstantiatesValueNamed300BSubcircuit()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null && !Directory.Exists(Path.Combine(directory.FullName, "src")))
            {
                directory = directory.Parent;
            }

            Assert.NotNull(directory);
            string libraryPath = Path.Combine(
                directory.FullName,
                "src",
                "SpiceSharpParser.CustomComponents",
                "Analog",
                "Netlists",
                "standard-analog.lib");
            string netlist = string.Join(
                Environment.NewLine,
                "300B direct netlist bias check",
                $".INCLUDE \"{libraryPath}\"",
                "VP p 0 300",
                "VG g 0 -61",
                "X1 p g 0 300B",
                ".OP",
                ".MEAS OP plate_current FIND I(VP) AT=0",
                ".END");

            var result = SpiceCompiler.CompileText(netlist);
            Assert.True(result.Success, string.Join(Environment.NewLine, result.Diagnostics));
            SpiceSimulationTestHelper.RunSimulations(result.Model);
            double current = -SpiceNetlistAssertions.AssertMeasurementSuccess(result.Model, "plate_current").Value;
            Assert.InRange(current, 57e-3, 63e-3);
        }

        [Fact]
        public void StepParam_UpdatesWrappedTriodePlateCurrentCapacitanceAndMultiplicity()
        {
            string libraryPath = FindStandardAnalogLibrary();
            string netlist = string.Join(
                Environment.NewLine,
                "Stepped ECC83 parameter propagation",
                $".INCLUDE \"{libraryPath}\"",
                ".PARAM kg=1381 cfb=1p mult=1",
                "VP1 p1 0 250",
                "VP2 p2 0 250",
                "VG g 0 DC -2 AC 1",
                "X1 p1 g 0 ECC83 KG1={kg} CGP={cfb}",
                "X2 p2 g 0 ECC83 M={mult*2}",
                ".STEP PARAM kg LIST 1381 2762",
                ".OP",
                ".AC LIN 2 1k 2k",
                ".MEAS OP ip1 FIND I(VP1) AT=0",
                ".MEAS OP ip2 FIND I(VP2) AT=0",
                ".END");

            var result = SpiceCompiler.CompileText(netlist);
            Assert.True(result.Success, string.Join(Environment.NewLine, result.Diagnostics));
            SpiceSimulationTestHelper.RunSimulations(result.Model);

            var ip1 = result.Model.Measurements["ip1"];
            var ip2 = result.Model.Measurements["ip2"];
            Assert.Equal(2, ip1.Count);
            Assert.InRange(-ip1[0].Value, 1.18e-3, 1.21e-3);
            Assert.Equal(ip1[0].Value / 2, ip1[1].Value, 9);
            Assert.Equal(ip1[0].Value * 2, ip2[0].Value, 9);

            string capNetlist = string.Join(
                Environment.NewLine,
                "Stepped ECC83 CGP capacitance",
                $".INCLUDE \"{libraryPath}\"",
                ".PARAM cfb=1p",
                "VP p 0 250",
                "VG g 0 DC -2 AC 1",
                "X1 p g 0 ECC83 CGP={cfb}",
                ".STEP PARAM cfb LIST 1p 10p",
                ".AC LIN 2 1k 2k",
                ".MEAS AC fb FIND II(VP) AT=1k",
                ".END");

            var capResult = SpiceCompiler.CompileText(capNetlist);
            Assert.True(capResult.Success, string.Join(Environment.NewLine, capResult.Diagnostics));
            SpiceSimulationTestHelper.RunSimulations(capResult.Model);

            const double omega = 2 * Math.PI * 1000;
            var fb = capResult.Model.Measurements["fb"];
            Assert.Equal(2, fb.Count);
            Assert.Equal(1e-12, fb[0].Value / omega, 15);
            Assert.Equal(10e-12, fb[1].Value / omega, 15);
        }

        [Fact]
        public void SameNameParameterOverrideExpression_EvaluatesInCallerScopeWithoutStackOverflow()
        {
            string libraryPath = FindStandardAnalogLibrary();
            string netlist = string.Join(
                Environment.NewLine,
                "Same-name KG1 expression override on ECC83",
                $".INCLUDE \"{libraryPath}\"",
                ".PARAM KG1=1381",
                "VP1 p1 0 250",
                "VP2 p2 0 250",
                "VG g 0 -2",
                "X1 p1 g 0 ECC83 KG1={KG1*2}",
                "X2 p2 g 0 ECC83",
                ".STEP PARAM KG1 LIST 1381 2762",
                ".OP",
                ".MEAS OP ip1 FIND I(VP1) AT=0",
                ".MEAS OP ip2 FIND I(VP2) AT=0",
                ".END");

            var result = SpiceCompiler.CompileText(netlist);
            Assert.True(result.Success, string.Join(Environment.NewLine, result.Diagnostics));
            SpiceSimulationTestHelper.RunSimulations(result.Model);

            var ip1 = result.Model.Measurements["ip1"];
            var ip2 = result.Model.Measurements["ip2"];
            Assert.Equal(2, ip1.Count);
            Assert.Equal(2, ip2.Count);
            Assert.Equal(ip2[0].Value, ip2[1].Value, 9);
            Assert.Equal(ip2[0].Value / 2, ip1[0].Value, 8);
            Assert.Equal(ip2[0].Value / 4, ip1[1].Value, 8);
        }

        [Fact]
        public void OverdriveSoftplusBoundary_PreservesExactSmallSignalDerivativeAtX30()
        {
            double vgAtX30 = (((30.0 / 665.0) - (1.0 / 105.6)) * Math.Sqrt(3288.0 + (100.0 * 100.0))) - 0.421;
            double MeasureGm(double vg)
            {
                var model = SpiceNetlistTestHelper.ParseAndRead(
                    "ECC83 X=30 boundary gm check",
                    "VP p 0 100",
                    FormattableString.Invariant($"VG g 0 DC {vg:R} AC 1"),
                    ".AC LIN 2 1 2",
                    ".MEAS AC gm FIND IR(VP) AT=1",
                    ".END");
                AnalogSubcircuitLibrary.LoadBuiltIn().AddEcc83(model.Circuit, "X1", "p", "g", "0");
                SpiceSimulationTestHelper.RunSimulations(model);
                return -SpiceNetlistAssertions.AssertMeasurementSuccess(model, "gm").Value;
            }

            double gmBelow = MeasureGm(vgAtX30 - 1e-6);
            double gmExact = MeasureGm(vgAtX30);
            double gmAbove = MeasureGm(vgAtX30 + 1e-6);

            Assert.InRange(gmExact, gmBelow * 0.999, gmAbove * 1.001);
            Assert.True(gmExact > 2.5e-3, $"Expected continuous gm at X=30, got {gmExact:E4} S.");
        }

        [Fact]
        public void Example_DrivesCathodeFollowerFromCommonCathodeStage()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null && !Directory.Exists(Path.Combine(directory.FullName, "circuits")))
            {
                directory = directory.Parent;
            }

            Assert.NotNull(directory);
            var result = SpiceCompiler.CompileFile(
                Path.Combine(directory.FullName, "circuits", "vacuum-tubes", "ecc83-12bh7a.cir"));
            Assert.True(result.Success, string.Join(Environment.NewLine, result.Diagnostics));
            var model = result.Model;
            var lint = NetlistLinter.Lint(model);
            Assert.False(lint.HasErrors, lint.ToString());
            var smoke = SmokeTester.QuickCheck(model);
            Assert.True(smoke.IsPass, smoke.DiagnosticSummary());

            SpiceSimulationTestHelper.RunSimulations(model);
            double Measurement(string name) => SpiceNetlistAssertions.AssertMeasurementSuccess(model, name).Value;
            Assert.InRange(Measurement("plate_bias"), 160, 165);
            Assert.InRange(Measurement("output_bias"), 163, 167);
            double gain = Measurement("gain_1khz");
            Assert.InRange(gain, 29, 31);
            Assert.InRange(Measurement("output_pp"), 0.039 * gain, 0.041 * gain);
        }

        private static string FindStandardAnalogLibrary()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null && !Directory.Exists(Path.Combine(directory.FullName, "src")))
            {
                directory = directory.Parent;
            }

            Assert.NotNull(directory);
            return Path.Combine(
                directory.FullName,
                "src",
                "SpiceSharpParser.CustomComponents",
                "Analog",
                "Netlists",
                "standard-analog.lib");
        }

        private static void AddTriode(
            AnalogSubcircuitLibrary analog,
            Circuit circuit,
            string tube,
            string instanceName,
            string plateNode,
            string gridNode,
            string cathodeNode)
        {
            switch (tube)
            {
                case "ECC83":
                    analog.AddEcc83(circuit, instanceName, plateNode, gridNode, cathodeNode);
                    break;
                case "12BH7A":
                    analog.Add12Bh7A(circuit, instanceName, plateNode, gridNode, cathodeNode);
                    break;
                case "ECC82":
                    analog.AddEcc82(circuit, instanceName, plateNode, gridNode, cathodeNode);
                    break;
                case "ECC81":
                    analog.AddEcc81(circuit, instanceName, plateNode, gridNode, cathodeNode);
                    break;
                case "6SN7GT":
                    analog.Add6Sn7Gt(circuit, instanceName, plateNode, gridNode, cathodeNode);
                    break;
                case "ECC88":
                    analog.AddEcc88(circuit, instanceName, plateNode, gridNode, cathodeNode);
                    break;
                case "300B":
                    analog.Add300B(circuit, instanceName, plateNode, gridNode, cathodeNode);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(tube), tube, "Unexpected triode type.");
            }
        }
    }
}
