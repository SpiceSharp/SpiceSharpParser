using System;
using SpiceSharpParser.Analysis;
using SpiceSharpParser.Testing;
using Xunit;

namespace SpiceSharpParser.Tests.Analysis
{
    public class SmokeTesterTests
    {
        [Fact]
        public void QuickCheck_DiodeCircuit_ConvergesForStringAndModelOverloads()
        {
            var lines = new[]
            {
                "Diode smoke circuit",
                "V1 in 0 5",
                "R1 in out 1k",
                "D1 out 0 DMOD",
                ".MODEL DMOD D(IS=1e-14 N=1)",
                ".END",
            };

            var stringResult = SmokeTester.QuickCheck(string.Join(Environment.NewLine, lines));
            Assert.True(stringResult.IsPass, stringResult.DiagnosticSummary());
            AssertFiniteNodeVoltage(stringResult, "out");

            var model = SpiceNetlistTestHelper.ParseAndRead(lines);
            var modelResult = SmokeTester.QuickCheck(model);
            Assert.True(modelResult.IsPass, modelResult.DiagnosticSummary());
            AssertFiniteNodeVoltage(modelResult, "out");
        }

        [Fact]
        public void QuickCheck_BjtCircuit_Converges()
        {
            var result = RunSmoke(
                "BJT smoke circuit",
                "VCC vcc 0 5",
                "RB vcc base 100k",
                "RC vcc collector 1k",
                "Q1 collector base 0 QMOD",
                ".MODEL QMOD NPN(IS=1e-14 BF=100)",
                ".END");

            Assert.True(result.IsPass, result.DiagnosticSummary());
            AssertFiniteNodeVoltage(result, "collector");
            Assert.True(result.DeviceRegions.ContainsKey("Q1"));
        }

        [Fact]
        public void QuickCheck_MosfetCircuit_Converges()
        {
            var result = RunSmoke(
                "MOSFET smoke circuit",
                "VDD vdd 0 5",
                "VG gate 0 3",
                "RD vdd drain 1k",
                "M1 drain gate 0 0 NMOD",
                ".MODEL NMOD NMOS(LEVEL=1 VTO=0.7 KP=1m)",
                ".END");

            Assert.True(result.IsPass, result.DiagnosticSummary());
            AssertFiniteNodeVoltage(result, "drain");
            Assert.True(result.DeviceRegions.ContainsKey("M1"));
        }

        [Fact]
        public void QuickCheck_JfetCircuit_Converges()
        {
            var result = RunSmoke(
                "JFET smoke circuit",
                "VDD vdd 0 5",
                "VG gate 0 0",
                "RD vdd drain 1k",
                "J1 drain gate 0 JMOD",
                ".MODEL JMOD NJF(VTO=-2 BETA=1m)",
                ".END");

            Assert.True(result.IsPass, result.DiagnosticSummary());
            AssertFiniteNodeVoltage(result, "drain");
        }

        [Fact]
        public void QuickCheck_AppliesConfiguredTemperatureToFreshOP()
        {
            var model = SpiceNetlistTestHelper.ParseAndRead(
                "Temperature smoke circuit",
                "V1 in 0 1",
                "B1 out 0 V={TEMP}",
                "R1 out 0 1k",
                ".TEMP 26",
                ".END");

            var result = SmokeTester.QuickCheck(model);

            Assert.True(result.IsPass, result.DiagnosticSummary());
            Assert.Equal(26, result.NodeVoltages["out"], 12);
        }

        private static SmokeTestResult RunSmoke(params string[] lines)
        {
            return SmokeTester.QuickCheck(string.Join(Environment.NewLine, lines));
        }

        private static void AssertFiniteNodeVoltage(SmokeTestResult result, string node)
        {
            Assert.True(result.NodeVoltages.TryGetValue(node, out double voltage));
            Assert.True(double.IsFinite(voltage));
        }
    }
}
