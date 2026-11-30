using System;
using Xunit;

namespace SpiceSharpParser.IntegrationTests.DotStatements
{
    public class DCTests : BaseTests
    {
        [Theory]
        [InlineData("0 .3 .1", true, new double[] { 0, .1, .2, .3 })]
        [InlineData(".3 0 -.1", true, new double[] { .3, .2, .1, 0 })]
        [InlineData("0 .36 .1", false, new double[] { 0, .1, .2, .3 })]
        [InlineData("10.05 10.1 .01", true, new double[] { 10.05, 10.06, 10.07, 10.08, 10.09, 10.1 })]
        [InlineData("10.05 10.099 .01", false, new double[] { 10.05, 10.06, 10.07, 10.08, 10.09 })]
        [InlineData("10000000000000000 10000000000000008 5", false, new double[] { 1e16, 10000000000000004 })]
        public void DecimalVoltageSweepExportsExpectedPoints(string sweep, bool stopIsOnGrid, double[] expected)
        {
            var model = GetSpiceSharpModel(
                "Decimal voltage sweep",
                "V1 in 0 0",
                "R1 in 0 1k",
                $".DC V1 {sweep}",
                ".SAVE V(in)",
                ".MEAS DC peak MAX V(in)",
                ".END");

            var samples = RunDCSimulation(model, "V(in)");

            Assert.Equal(expected.Length, samples.Length);
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.Equal(expected[i], samples[i].Item1, 12);
                Assert.Equal(expected[i], samples[i].Item2, 12);
            }

            if (stopIsOnGrid)
            {
                Assert.Equal(expected[expected.Length - 1], samples[samples.Length - 1].Item1);
            }

            AssertMeasurement(model, "peak", Math.Max(expected[0], expected[expected.Length - 1]));
        }

        [Fact]
        public void DCCurrentSweep()
        {
            var model = GetSpiceSharpModel(
                "DC Sweep - Current",
                "I1 0 in 0",
                "R1 in 0 10",
                ".DC I1 -10 10 1e-3",
                ".SAVE V(in)",
                ".MEAS DC meas_vmax MAX V(in)",
                ".END");

            var exports = RunDCSimulation(model, "V(in)");

            // Get references
            Func<double, double> reference = sweep => sweep * 10.0;
            
            Assert.True(EqualsWithTol(exports, reference));
            AssertMeasurement(model, "meas_vmax", reference(10));
        }

        [Fact]
        public void DCVoltageSweep()
        {
            var model = GetSpiceSharpModel(
                "DC Sweep - Voltage",
                "V1 in 0 0",
                "R1 in 0 10",
                ".DC V1 -10 10 1e-3",
                ".SAVE V(in)",
                ".MEAS DC meas_vmax MAX V(in)",
                ".END");

            var exports = RunDCSimulation(model, "V(in)");

            // Get references
            Func<double, double> references = sweep => sweep;
            Assert.True(EqualsWithTol(exports, references));
            AssertMeasurement(model, "meas_vmax", references(10));
        }
    }
}