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
    public class VacuumPentodeTests
    {
        [Theory]
        [InlineData("EL84", 250, 250, -7.3, 48.0e-3, 5.5e-3)]
        [InlineData("EL34", 250, 250, -13.5, 100.0e-3, 14.9e-3)]
        [InlineData("6L6GC", 250, 250, -14.0, 72.0e-3, 5.0e-3)]
        [InlineData("6L6GC", 350, 250, -18.0, 54.0e-3, double.NaN)]
        [InlineData("6V6GT", 250, 250, -12.5, 45.0e-3, 4.5e-3)]
        [InlineData("6V6GT", 180, 180, -8.5, 29.0e-3, 3.0e-3)]
        [InlineData("6V6GT", 315, 225, -13.0, 34.0e-3, double.NaN)]
        [InlineData("KT88", 250, 250, -15.0, 140.0e-3, 3.0e-3)]
        public void PlateAndScreenCurrents_FollowTypicalCharacteristicsWithElevatedCathode(
            string tube,
            double plateVoltage,
            double screenVoltage,
            double gridVoltage,
            double expectedPlateCurrent,
            double expectedScreenCurrent)
        {
            var analog = AnalogSubcircuitLibrary.LoadBuiltIn();
            Assert.Equal(new[] { "P", "G2", "G1", "K" }, analog.Library[tube].Pins);
            var circuit = new Circuit(
                new VoltageSource("VK", "k", "0", 25),
                new VoltageSource("VP", "p", "k", plateVoltage),
                new VoltageSource("VG2", "g2", "k", screenVoltage),
                new VoltageSource("VG1", "g1", "k", gridVoltage));
            AddPentode(analog, circuit, tube, "X1", "p", "g2", "g1", "k");

            var op = new OP("op");
            var plateCurrent = new RealCurrentExport(op, "VP");
            var screenCurrent = new RealCurrentExport(op, "VG2");
            double measuredPlate = double.NaN;
            double measuredScreen = double.NaN;
            foreach (int unused in op.Run(circuit))
            {
                measuredPlate = -plateCurrent.Value;
                measuredScreen = -screenCurrent.Value;
            }

            Assert.InRange(measuredPlate, expectedPlateCurrent * 0.94, expectedPlateCurrent * 1.06);
            if (!double.IsNaN(expectedScreenCurrent))
            {
                Assert.InRange(measuredScreen, expectedScreenCurrent * 0.94, expectedScreenCurrent * 1.06);
            }
        }

        [Theory]
        [InlineData("EL84", "-7.3", 11.3e-3, 38000, 10.8e-12, 0.5e-12, 6.5e-12)]
        [InlineData("EL34", "-13.5", 11.0e-3, 15000, 15.0e-12, 1.1e-12, 8.0e-12)]
        [InlineData("6L6GC", "-14", 6.0e-3, 22500, 10.0e-12, 0.6e-12, 6.5e-12)]
        [InlineData("6V6GT", "-12.5", 4.1e-3, 50000, 9.0e-12, 0.7e-12, 7.5e-12)]
        [InlineData("KT88", "-15", 11.5e-3, 12000, 16.0e-12, 1.2e-12, 12.0e-12)]
        public void SmallSignalResponse_MatchesDataSheet(
            string tube,
            string bias,
            double gm,
            double rp,
            double cgk,
            double cgp,
            double cpk)
        {
            // Drive the control grid of one tube and the plate of another with 1 V AC.
            var model = SpiceNetlistTestHelper.ParseAndRead(
                "Small-signal pentode parameters at 250 V",
                "VP1 p1 0 250",
                "VS1 s1 0 250",
                $"VG1 g1 0 DC {bias} AC 1",
                "VP2 p2 0 DC 250 AC 1",
                "VS2 s2 0 250",
                $"VG2 g2 0 {bias}",
                ".AC LIN 2 1k 2k",
                ".MEAS AC transconductance FIND IR(VP1) AT=1k",
                ".MEAS AC conductance FIND IR(VP2) AT=1k",
                ".MEAS AC feedback FIND II(VP1) AT=1k",
                ".MEAS AC input FIND II(VG1) AT=1k",
                ".MEAS AC output FIND II(VP2) AT=1k",
                ".END");
            var library = AnalogSubcircuitLibrary.LoadBuiltIn().Library;
            library.AddInstance(model.Circuit, tube, "X1", "p1", "s1", "g1", "0");
            library.AddInstance(model.Circuit, tube, "X2", "p2", "s2", "g2", "0");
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
        [InlineData("EL84", "-7.3", 18.3, 1456)]
        [InlineData("EL34", "-13.5", 10.2, 807)]
        [InlineData("6L6GC", "-14", 7.6, 1194)]
        [InlineData("6V6GT", "-12.5", 8.6, 1924)]
        [InlineData("KT88", "-15", 7.6, 644)]
        public void TriodeConnectedMode_LowersPlateResistanceAndMatchesScreenMu(
            string tube, string bias, double expectedMu, double expectedRp)
        {
            // Strap G2 directly to P for triode-connected operation.
            var model = SpiceNetlistTestHelper.ParseAndRead(
                "Triode-connected pentode small-signal check",
                "VP1 p1 0 250",
                $"VG1 g1 0 DC {bias} AC 1",
                "VP2 p2 0 DC 250 AC 1",
                $"VG2 g2 0 {bias}",
                ".AC LIN 2 1k 2k",
                ".MEAS AC gm_tri FIND IR(VP1) AT=1k",
                ".MEAS AC gp_tri FIND IR(VP2) AT=1k",
                ".END");
            var library = AnalogSubcircuitLibrary.LoadBuiltIn().Library;
            library.AddInstance(model.Circuit, tube, "X1", "p1", "p1", "g1", "0");
            library.AddInstance(model.Circuit, tube, "X2", "p2", "p2", "g2", "0");
            SpiceSimulationTestHelper.RunSimulations(model);

            double gm = -SpiceNetlistAssertions.AssertMeasurementSuccess(model, "gm_tri").Value;
            double gp = -SpiceNetlistAssertions.AssertMeasurementSuccess(model, "gp_tri").Value;
            double rp = 1 / gp;
            double mu = gm * rp;
            Assert.InRange(rp, 0.92 * expectedRp, 1.08 * expectedRp);
            Assert.InRange(mu, 0.92 * expectedMu, 1.08 * expectedMu);
        }

        [Theory]
        [InlineData("EL84", -30, 1e-3)]
        [InlineData("EL34", -55, 1.5e-3)]
        [InlineData("6L6GC", -65, 1.5e-3)]
        [InlineData("6V6GT", -55, 1e-3)]
        [InlineData("KT88", -65, 2e-3)]
        public void GridSweep_LoadsPositiveGridAndCutsOffPlateAndScreen(string tube, int cutoffVoltage, double gridCurrent)
        {
            var model = SpiceNetlistTestHelper.ParseAndRead(
                "Sweep pentode from cutoff through positive grid drive",
                "VP p 0 250",
                "VS s 0 250",
                "VG g 0 0",
                $".DC VG {cutoffVoltage} 1 1",
                $".MEAS DC plate_cutoff FIND I(VP) AT={cutoffVoltage}",
                $".MEAS DC screen_cutoff FIND I(VS) AT={cutoffVoltage}",
                ".MEAS DC conducting FIND I(VP) AT=0",
                ".MEAS DC leakage FIND I(VG) AT=-1",
                ".MEAS DC loading FIND I(VG) AT=1",
                ".END");
            AnalogSubcircuitLibrary.LoadBuiltIn().Library.AddInstance(model.Circuit, tube, "X1", "p", "s", "g", "0");
            SpiceSimulationTestHelper.RunSimulations(model);

            double Current(string name) => SpiceNetlistAssertions.AssertMeasurementSuccess(model, name).Value;
            Assert.InRange(-Current("plate_cutoff"), 0, 1e-6);
            Assert.InRange(-Current("screen_cutoff"), 0, 1e-6);
            Assert.True(-Current("conducting") > 50e-3);
            Assert.InRange(Math.Abs(Current("leakage")), 0, 1e-10);
            Assert.Equal(gridCurrent, -Current("loading"), 9);
        }

        [Fact]
        public void PlateAndScreenSweeps_StayFiniteAndBlockReverseCurrentDuringOverdrive()
        {
            var plateModel = SpiceNetlistTestHelper.ParseAndRead(
                "Stress plate sweep with positive grid overdrive",
                "VP p 0 0",
                "VS s 0 250",
                "VG g 0 100",
                ".DC VP -10 10 5",
                ".SAVE I(VP)",
                ".END");
            AnalogSubcircuitLibrary.LoadBuiltIn().AddEl34(plateModel.Circuit, "X1", "p", "s", "g", "0");

            var plateSamples = SpiceSimulationTestHelper.RunDc(plateModel, "I(VP)");
            Assert.Equal(5, plateSamples.Length);
            Assert.All(plateSamples, point => Assert.True(double.IsFinite(point.Item2)));
            Assert.InRange(Math.Abs(plateSamples[0].Item2), 0, 1e-10);
            Assert.Equal(0, plateSamples[2].Item2, 12);
            Assert.True(plateSamples[4].Item2 < 0);

            var screenModel = SpiceNetlistTestHelper.ParseAndRead(
                "Stress screen sweep across zero voltage",
                "VP p 0 250",
                "VS s 0 0",
                "VG g 0 10",
                ".DC VS -10 10 5",
                ".SAVE I(VP) I(VS)",
                ".END");
            AnalogSubcircuitLibrary.LoadBuiltIn().AddEl84(screenModel.Circuit, "X1", "p", "s", "g", "0");

            var screenSamples = SpiceSimulationTestHelper.RunDc(screenModel, "I(VS)");
            Assert.Equal(5, screenSamples.Length);
            Assert.All(screenSamples, point => Assert.True(double.IsFinite(point.Item2)));
            Assert.InRange(Math.Abs(screenSamples[0].Item2), 0, 1e-10);
            Assert.Equal(0, screenSamples[2].Item2, 12);
            Assert.True(screenSamples[4].Item2 < 0);
        }

        [Fact]
        public void ParameterOverride_ScalesScreenCurrentIndependently()
        {
            var model = SpiceNetlistTestHelper.ParseAndRead(
                "Double KG2 to halve screen current without changing plate current",
                "VP1 p1 0 250",
                "VS1 s1 0 250",
                "VP2 p2 0 250",
                "VS2 s2 0 250",
                "VG g 0 -13.5",
                ".OP",
                ".SAVE I(VP1) I(VP2) I(VS1) I(VS2)",
                ".END");
            var analog = AnalogSubcircuitLibrary.LoadBuiltIn();
            analog.AddEl34(model.Circuit, "XA", "p1", "s1", "g", "0");
            analog.AddEl34(
                model.Circuit,
                "XB",
                "p2",
                "s2",
                "g",
                "0",
                new Dictionary<string, string> { ["KG2"] = "3258" });

            var currents = SpiceSimulationTestHelper.RunOp(model, "I(VP1)", "I(VP2)", "I(VS1)", "I(VS2)");
            Assert.Equal(currents[0], currents[1], 9);
            Assert.Equal(currents[2] / 2, currents[3], 9);
        }

        [Fact]
        public void StepParam_UpdatesWrappedPentodePlateAndScreenCurrents()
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
                "Stepped EL34 KG1 and KG2 propagation",
                $".INCLUDE \"{libraryPath}\"",
                ".PARAM scale=1",
                "VP p 0 250",
                "VS s 0 250",
                "VG g 0 -13.5",
                "X1 p s g 0 EL34 KG1={650*scale} KG2={1629*scale}",
                ".STEP PARAM scale LIST 1 2",
                ".OP",
                ".MEAS OP ip FIND I(VP) AT=0",
                ".MEAS OP ig2 FIND I(VS) AT=0",
                ".END");

            var result = SpiceCompiler.CompileText(netlist);
            Assert.True(result.Success, string.Join(Environment.NewLine, result.Diagnostics));
            SpiceSimulationTestHelper.RunSimulations(result.Model);

            var ip = result.Model.Measurements["ip"];
            var ig2 = result.Model.Measurements["ig2"];
            Assert.Equal(2, ip.Count);
            Assert.Equal(2, ig2.Count);
            Assert.InRange(-ip[0].Value, 98e-3, 103e-3);
            Assert.Equal(ip[0].Value / 2, ip[1].Value, 9);
            Assert.InRange(-ig2[0].Value, 14.5e-3, 15.5e-3);
            Assert.Equal(ig2[0].Value / 2, ig2[1].Value, 9);
        }

        [Fact]
        public void OverdriveSoftplusBoundary_PreservesExactSmallSignalDerivativesAtX30()
        {
            (double gm, double g2m) MeasureAt(double vg1)
            {
                var model = SpiceNetlistTestHelper.ParseAndRead(
                    "KOREN_PENTODE X=30 boundary check",
                    "VP p 0 250",
                    "VS s 0 250",
                    FormattableString.Invariant($"VG g 0 DC {vg1:R} AC 1"),
                    ".AC LIN 2 1 2",
                    ".MEAS AC gm FIND IR(VP) AT=1",
                    ".MEAS AC g2m FIND IR(VS) AT=1",
                    ".END");
                AnalogSubcircuitLibrary.LoadBuiltIn().Library.AddInstance(
                    model.Circuit,
                    "KOREN_PENTODE",
                    "X1",
                    new[] { "p", "s", "g", "0" },
                    new Dictionary<string, string>
                    {
                        ["MU"] = "10",
                        ["KP"] = "300",
                        ["VCT"] = "0",
                    });
                SpiceSimulationTestHelper.RunSimulations(model);
                return (
                    -SpiceNetlistAssertions.AssertMeasurementSuccess(model, "gm").Value,
                    -SpiceNetlistAssertions.AssertMeasurementSuccess(model, "g2m").Value);
            }

            var below = MeasureAt(-1e-6);
            var exact = MeasureAt(0.0);
            var above = MeasureAt(1e-6);

            Assert.InRange(exact.gm, below.gm * 0.999, above.gm * 1.001);
            Assert.InRange(exact.g2m, below.g2m * 0.999, above.g2m * 1.001);
            Assert.True(exact.gm > 10e-3);
            Assert.True(exact.g2m > 1.5e-3);
        }

        [Fact]
        public void LowScreenVoltage_EliminatesPositiveVctConductionAndNegativeVctDeadZone()
        {
            var analog = AnalogSubcircuitLibrary.LoadBuiltIn();
            double MeasureIa(string tube, double vg2, double vg1)
            {
                var circuit = new Circuit(
                    new VoltageSource("VP", "p", "0", 250),
                    new VoltageSource("VS", "s", "0", vg2),
                    new VoltageSource("VG", "g", "0", vg1));
                AddPentode(analog, circuit, tube, "X1", "p", "s", "g", "0");
                var op = new OP("op");
                var current = new RealCurrentExport(op, "VP");
                double ia = double.NaN;
                foreach (int unused in op.Run(circuit))
                {
                    ia = -current.Value;
                }

                return ia;
            }

            // Positive-VCT tubes (EL34, 6L6GC) must stay cut off at Vg1=-1 V when Vg2 < MU*|Vg1|,
            // and must not exhibit unphysical multi-mA conduction at Vg2=1 V, Vg1=0 V.
            foreach (string tube in new[] { "EL34", "6L6GC" })
            {
                Assert.True(MeasureIa(tube, 1.0, -1.0) < 1e-5, $"{tube} should be cut off at Vg2=1 V, Vg1=-1 V.");
                Assert.True(MeasureIa(tube, 5.0, -1.0) < 5e-5, $"{tube} should be cut off at Vg2=5 V, Vg1=-1 V.");
                Assert.InRange(MeasureIa(tube, 1.0, 0.0), 1e-5, 0.5e-3);
            }

            // Negative-VCT tubes (6V6GT, EL84) must conduct smoothly at Vg1=0 V without a low-Vg2 dead zone.
            foreach (string tube in new[] { "6V6GT", "EL84" })
            {
                double i05 = MeasureIa(tube, 0.5, 0.0);
                double i1 = MeasureIa(tube, 1.0, 0.0);
                double i5 = MeasureIa(tube, 5.0, 0.0);
                double i10 = MeasureIa(tube, 10.0, 0.0);
                Assert.True(i05 > 20e-6, $"{tube} should conduct at Vg2=0.5 V, Vg1=0 V, got {i05:E3} A.");
                Assert.True(i1 > i05 && i5 > i1 && i10 > i5, $"{tube} Ia(Vg2) must increase monotonically at Vg1=0 V.");
                Assert.True(i5 > 0.5e-3, $"{tube} should exceed 0.5 mA at Vg2=5 V, Vg1=0 V, got {i5:E3} A.");
            }
        }

        [Fact]
        public void Example_DrivesSingleEndedEl84OutputStageFromEcc83Preamp()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null && !Directory.Exists(Path.Combine(directory.FullName, "circuits")))
            {
                directory = directory.Parent;
            }

            Assert.NotNull(directory);
            var result = SpiceCompiler.CompileFile(
                Path.Combine(directory.FullName, "circuits", "vacuum-tubes", "ecc83-el84-single-ended.cir"));
            Assert.True(result.Success, string.Join(Environment.NewLine, result.Diagnostics));
            var model = result.Model;
            var lint = NetlistLinter.Lint(model);
            Assert.False(lint.HasErrors, lint.ToString());
            var smoke = SmokeTester.QuickCheck(model);
            Assert.True(smoke.IsPass, smoke.DiagnosticSummary());

            SpiceSimulationTestHelper.RunSimulations(model);
            double Measurement(string name) => SpiceNetlistAssertions.AssertMeasurementSuccess(model, name).Value;
            Assert.InRange(Measurement("pre_plate_bias"), 165, 175);
            Assert.InRange(Measurement("pwr_plate_bias"), 246, 254);
            Assert.InRange(Measurement("pwr_cathode_bias"), 7.0, 7.6);
            Assert.InRange(Measurement("pwr_plate_current"), 45e-3, 52e-3);
            double gain = Measurement("speaker_gain_1khz");
            Assert.InRange(gain, 50, 70);
            Assert.InRange(Measurement("speaker_pp"), 0.095 * gain, 0.105 * gain);
        }

        private static void AddPentode(
            AnalogSubcircuitLibrary analog,
            Circuit circuit,
            string tube,
            string instanceName,
            string plateNode,
            string screenGridNode,
            string controlGridNode,
            string cathodeNode)
        {
            switch (tube)
            {
                case "EL84":
                    analog.AddEl84(circuit, instanceName, plateNode, screenGridNode, controlGridNode, cathodeNode);
                    break;
                case "EL34":
                    analog.AddEl34(circuit, instanceName, plateNode, screenGridNode, controlGridNode, cathodeNode);
                    break;
                case "6L6GC":
                    analog.Add6L6Gc(circuit, instanceName, plateNode, screenGridNode, controlGridNode, cathodeNode);
                    break;
                case "6V6GT":
                    analog.Add6V6Gt(circuit, instanceName, plateNode, screenGridNode, controlGridNode, cathodeNode);
                    break;
                case "KT88":
                    analog.AddKt88(circuit, instanceName, plateNode, screenGridNode, controlGridNode, cathodeNode);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(tube), tube, "Unexpected pentode type.");
            }
        }
    }
}
