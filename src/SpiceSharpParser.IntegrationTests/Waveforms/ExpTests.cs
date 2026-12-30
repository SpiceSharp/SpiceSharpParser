using System;
using System.Linq;
using SpiceSharp.Simulations;
using Xunit;

namespace SpiceSharpParser.IntegrationTests.Waveforms
{
    public class ExpTests : BaseTests
    {
        [Fact]
        public void ExpSourceWithExplicitDcRunsOp()
        {
            var model = GetSpiceSharpModel(
                "* EXP source with an operating-point analysis",
                "V1 in 0 DC 1 EXP(0 1 1e-5 1e-5 5e-5 1e-5)",
                "R1 in 0 1k",
                ".op",
                ".end");

            Assert.Empty(model.ValidationResult.Errors);

            var simulation = Assert.Single(model.Simulations);
            Assert.IsAssignableFrom<OP>(simulation);

            double actualVoltage = double.NaN;
            simulation.EventExportData += (sender, args) =>
            {
                actualVoltage = simulation.GetVoltage("in");
            };

            RunSimulations(model);

            Assert.True(EqualsWithTol(1.0, actualVoltage));
        }

        [Fact]
        public void ExpSourceWithoutExplicitDcUsesInitialValueInOp()
        {
            var model = GetSpiceSharpModel(
                "* EXP source without explicit DC in operating-point analysis",
                "V1 in 0 EXP(0.5 2 1e-5 1e-5 5e-5 1e-5)",
                "R1 in 0 1k",
                ".SAVE V(in)",
                ".op",
                ".end");

            Assert.Empty(model.ValidationResult.Errors);
            Assert.True(EqualsWithTol(0.5, RunOpSimulation(model, "V(in)")));
        }

        [Fact]
        public void ExpSourceRunsDcSweep()
        {
            var model = GetSpiceSharpModel(
                "* EXP source with DC sweep",
                "V1 in 0 DC 1 EXP(0 1 1e-5 1e-5 5e-5 1e-5)",
                "R1 in 0 1k",
                ".SAVE V(in)",
                ".dc V1 0 1 0.5",
                ".end");

            Assert.Empty(model.ValidationResult.Errors);

            var samples = RunDCSimulation(model, "V(in)");
            Assert.Equal(3, samples.Length);
            Assert.True(EqualsWithTol(0.0, samples[0].Item2));
            Assert.True(EqualsWithTol(0.5, samples[1].Item2));
            Assert.True(EqualsWithTol(1.0, samples[2].Item2));
        }

        [Fact]
        public void ExpSourceRunsAcAnalysis()
        {
            var model = GetSpiceSharpModel(
                "* EXP source with AC analysis",
                "V1 in 0 DC 1 AC 2 EXP(0 1 1e-5 1e-5 5e-5 1e-5)",
                "R1 in 0 1k",
                ".ac lin 1 1 1",
                ".MEAS AC vin_mag FIND VM(in) AT=1",
                ".end");

            Assert.Empty(model.ValidationResult.Errors);
            RunSimulations(model);
            AssertMeasurement(model, "vin_mag", 2.0);
        }

        [Fact]
        public void ExpSourceRunsAcAnalysisWithoutExplicitAcMagnitude()
        {
            var model = GetSpiceSharpModel(
                "* EXP source with minimal AC analysis",
                "V1 in 0 DC 1 EXP(0 1 1e-5 1e-5 5e-5 1e-5)",
                "R1 in 0 1k",
                ".ac lin 1 1 1",
                ".end");

            Assert.Empty(model.ValidationResult.Errors);
            Assert.Single(model.Simulations.OfType<AC>());
            RunSimulations(model);
        }
    }
}
