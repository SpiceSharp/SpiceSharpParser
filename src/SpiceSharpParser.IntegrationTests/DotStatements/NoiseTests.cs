using System;
using System.Linq;
using SpiceSharp;
using Xunit;

namespace SpiceSharpParser.IntegrationTests.DotStatements
{
    public class NoiseTests : BaseTests
    {
        [Theory]
        [InlineData(".PRINT")]
        [InlineData(".PRINT NOISE")]
        public void NoiseDensityPrintUsesSweepFrequencies(string printStatement)
        {
            var model = GetSpiceSharpModel(
                "Noise over two decades",
                "V1 in 0 0 AC 1",
                "R1 in out 1k",
                "C1 out 0 1u",
                ".NOISE V(out) V1 DEC 2 10 1k",
                printStatement,
                ".PLOT NOISE V(out)",
                ".MEAS NOISE peak MAX V(out) FROM=10 TO=1000",
                ".END");

            RunSimulations(model);

            var print = Assert.Single(model.Prints);
            Assert.Equal(new[] { "Frequency (Hz)", "Output noise density", "Input noise density" }, print.ColumnNames);
            var plot = Assert.Single(model.XyPlots);
            var points = Assert.Single(plot.Series).Points;
            double[] expected = { 10, Math.Sqrt(1000), 100, Math.Sqrt(100000), 1000 };
            Assert.Equal(expected.Length, print.Rows.Count);
            Assert.Equal(expected.Length, points.Count);
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.Equal(expected[i], print.Rows[i].Columns[0], 9);
                Assert.Equal(expected[i], points[i].X, 9);
            }

            AssertMeasurement(model, "peak", points.Max(point => point.Y));
        }

        [Fact]
        public void PrintNoiseMatchesThermalNoiseOfRcLowPass()
        {
            var model = GetSpiceSharpModel(
                "Thermal noise of an RC low-pass filter",
                "V1 in 0 0 AC 1",
                "R1 in out 1k",
                "C1 out 0 1u",
                ".NOISE V(out) V1 DEC 1 10 1k",
                ".PRINT NOISE",
                ".END");

            RunSimulations(model);

            // The resistor contributes 4kTR in V²/Hz. Only the output density is filtered.
            const double resistance = 1e3;
            const double capacitance = 1e-6;
            const double inputDensity = 4 * Constants.Boltzmann * Constants.ReferenceTemperature * resistance;
            const double relativeTolerance = 1e-8;

            var print = Assert.Single(model.Prints);
            double[] frequencies = { 10, 100, 1000 };
            Assert.Equal(frequencies.Length, print.Rows.Count);
            for (int i = 0; i < frequencies.Length; i++)
            {
                double omegaRC = 2 * Math.PI * frequencies[i] * resistance * capacitance;
                double outputDensity = inputDensity / (1 + omegaRC * omegaRC);
                var columns = print.Rows[i].Columns;
                Assert.Equal(frequencies[i], columns[0], 9);
                Assert.Equal(outputDensity, columns[1], outputDensity * relativeTolerance);
                Assert.Equal(inputDensity, columns[2], inputDensity * relativeTolerance);
            }
        }

        [Fact]
        public void PrintNoiseSelectsOnlyTheNoiseSweepAndMatchesFindAt()
        {
            var model = GetSpiceSharpModel(
                "Separate AC and noise sweeps",
                "V1 in 0 0 AC 1",
                "R1 in out 1k",
                "C1 out 0 1u",
                ".AC LIN 3 100 300",
                ".NOISE V(out) V1 LIN 3 10 30",
                ".PRINT NOISE V(out)",
                ".MEAS NOISE middle FIND V(out) AT=20",
                ".END");

            RunSimulations(model);

            var print = Assert.Single(model.Prints);
            Assert.Collection(print.Rows,
                row => Assert.Equal(10, row.Columns[0], 9),
                row => Assert.Equal(20, row.Columns[0], 9),
                row => Assert.Equal(30, row.Columns[0], 9));
            AssertMeasurement(model, "middle", print.Rows[1].Columns[1]);
        }

        [Fact]
        public void NoException()
        {
            var model = GetSpiceSharpModel(
                "Noise",
                "V1 in 0 10.0",
                "R1 in out 10",
                "C1 out 0 20",
                ".NOISE V(out) V1 DEC 10 1 1e9",
                ".END");

            RunSimulations(model);

            Assert.False(model.ValidationResult.HasError);
            Assert.False(model.ValidationResult.HasWarning);
        }

        [Fact]
        public void NoExceptionVectorVoltage()
        {
            var model = GetSpiceSharpModel(
                "Noise",
                "V1 in 0 10.0",
                "R1 in out 10",
                "C1 out 0 20",
                ".NOISE V(out, 0) V1 dec 10 1 1e9",
                ".END");

            RunSimulations(model);

            Assert.False(model.ValidationResult.HasError);
            Assert.False(model.ValidationResult.HasWarning);
        }
    }
}
