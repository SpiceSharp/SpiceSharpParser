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
        public void PlateCurrent_FollowsTypicalCharacteristicsWithElevatedCathode(
            string tube, double plateVoltage, double gridVoltage, double expected)
        {
            var analog = AnalogSubcircuitLibrary.LoadBuiltIn();
            Assert.Equal(new[] { "P", "G", "K" }, analog.Library[tube].Pins);
            var circuit = new Circuit(
                new VoltageSource("VK", "k", "0", 25),
                new VoltageSource("VP", "p", "k", plateVoltage),
                new VoltageSource("VG", "g", "k", gridVoltage));
            if (tube == "ECC83")
            {
                analog.AddEcc83(circuit, "X1", "p", "g", "k");
            }
            else
            {
                analog.Add12Bh7A(circuit, "X1", "p", "g", "k");
            }

            var op = new OP("op");
            var current = new RealCurrentExport(op, "VP");
            double measured = double.NaN;
            foreach (int _ in op.Run(circuit))
            {
                measured = -current.Value;
            }

            double tolerance = expected < 100e-6 ? 0.15 : 0.08;
            Assert.InRange(measured, expected * (1 - tolerance), expected * (1 + tolerance));
        }

        [Theory]
        [InlineData("ECC83", "-2", 1.6e-3, 62500, 1.6e-12, 1.6e-12, 0.33e-12)]
        [InlineData("12BH7A", "-10.5", 3.1e-3, 5300, 3.2e-12, 2.6e-12, 0.5e-12)]
        public void SmallSignalResponse_MatchesDataSheet(
            string tube, string bias, double gm, double rp, double cgk, double cgp, double cpk)
        {
            // Drive the grid of one section and the plate of another with 1 V AC.
            var model = SpiceNetlistTestHelper.ParseAndRead(
                "Small-signal triode parameters at 250 V",
                "VP1 p1 0 250",
                $"VG1 g1 0 DC {bias} AC 1",
                "VP2 p2 0 DC 250 AC 1",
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
        [InlineData("ECC83", 500e-6)]
        [InlineData("12BH7A", 650e-6)]
        public void GridSweep_LoadsPositiveGridAndCutsOffAtNegativeBias(string tube, double gridCurrent)
        {
            var model = SpiceNetlistTestHelper.ParseAndRead(
                "Sweep from cutoff through positive grid drive",
                "VP p 0 100",
                "VG g 0 0",
                ".DC VG -30 1 1",
                ".MEAS DC cutoff FIND I(VP) AT=-30",
                ".MEAS DC conducting FIND I(VP) AT=0",
                ".MEAS DC leakage FIND I(VG) AT=-1",
                ".MEAS DC loading FIND I(VG) AT=1",
                ".END");
            AnalogSubcircuitLibrary.LoadBuiltIn().Library.AddInstance(model.Circuit, tube, "X1", "p", "g", "0");
            SpiceSimulationTestHelper.RunSimulations(model);

            double Current(string name) => SpiceNetlistAssertions.AssertMeasurementSuccess(model, name).Value;
            Assert.InRange(-Current("cutoff"), 0, 1e-9);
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
            analog.AddEcc83(model.Circuit, "XB", "p2", "g", "0",
                new Dictionary<string, string> { ["KG1"] = "2762" });

            var currents = SpiceSimulationTestHelper.RunOp(model, "I(VP1)", "I(VP2)");
            Assert.InRange(-currents[0], 1.18e-3, 1.21e-3);
            Assert.Equal(currents[0] / 2, currents[1], 9);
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
    }
}
