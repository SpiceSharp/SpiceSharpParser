using System;
using System.Linq;
using Xunit;

namespace SpiceSharpParser.IntegrationTests.DotStatements
{
    public class DCTests : BaseTests
    {
        [Theory]
        [InlineData("0 {n} 1", new double[] { 0, 1 }, new double[] { 0, 1, 2 })]
        [InlineData("{n} 3 1", new double[] { 1, 2, 3 }, new double[] { 2, 3 })]
        [InlineData("0 4 {n}", new double[] { 0, 1, 2, 3, 4 }, new double[] { 0, 2, 4 })]
        [InlineData("{limit} 0 -1", new double[] { 2, 1, 0 }, new double[] { 4, 3, 2, 1, 0 })]
        public void DcSweepUsesEachStepValue(string limits, double[] first, double[] second)
        {
            var model = GetSpiceSharpModel(
                "Stepped DC sweep limits",
                "V1 in 0 1",
                "R1 in 0 1k",
                ".STEP PARAM n LIST 1 2",
                ".PARAM limit={2*n}",
                ".DC V1 " + limits,
                ".PRINT DC V(in)",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            RunSimulations(model);

            Assert.Equal(2, model.Prints.Count);
            Assert.Equal(first, model.Prints[0].Rows.Select(row => row.Columns[1]));
            Assert.Equal(second, model.Prints[1].Rows.Select(row => row.Columns[1]));
        }

        [Fact]
        public void NestedDcSweepsUseBothStepParameters()
        {
            var model = GetSpiceSharpModel(
                "Two independent stepped DC axes",
                "V1 a 0 0",
                "V2 b 0 0",
                "R1 a b 1k",
                ".STEP PARAM n LIST 1 2",
                ".STEP PARAM m LIST 2 3",
                ".DC V1 0 {n} 1 V2 0 {m} 1",
                ".PRINT DC V(a) V(b)",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            RunSimulations(model);

            Assert.Equal(new[] { 6, 8, 9, 12 }, model.Prints.Select(print => print.Rows.Count));
            Assert.Equal(new double[] { 1, 1, 2, 2 }, model.Prints.Select(print => print.Rows.Last().Columns[1]));
            Assert.Equal(new double[] { 2, 3, 2, 3 }, model.Prints.Select(print => print.Rows.Last().Columns[2]));
        }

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
