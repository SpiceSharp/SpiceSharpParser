using System;
using Xunit;

namespace SpiceSharpParser.IntegrationTests.Components
{
    public class InductorTests : BaseTests
    {
        [Fact]
        public void CoupledInductorsUseWindingsFromTheirOwnSubcircuitInstance()
        {
            var model = GetSpiceSharpModel(
                "Two independent transformers",
                ".SUBCKT transformer primary secondary",
                "L1 primary 0 1m",
                "L2 secondary 0 1m",
                "K1 L1 L2 0.5",
                ".ENDS transformer",
                "X1 p1 s1 transformer",
                "X2 p2 s2 transformer",
                "I1 0 p1 AC 1",
                "I2 0 p2 AC 2",
                ".AC LIN 2 1k 2k",
                ".MEAS AC first FIND VM(s1) AT=1k",
                ".MEAS AC second FIND VM(s2) AT=1k",
                ".END");

            RunSimulations(model);

            // Each open secondary has |V| = 2*pi*f*M*|Iprimary|, with M = 0.5 mH.
            AssertMeasurement(model, "first", Math.PI);
            AssertMeasurement(model, "second", 2 * Math.PI);
        }

        [Fact]
        public void When_InductorIC_Expect_Reference()
        {
            double L = 1.0, R = 1.0e3, i0 = 1.0;
            var tau = L / R;

            var netlist = GetSpiceSharpModel(
                "Inductor circuit",
                "V1 in 0 0.0",
                $"L1 in out {L} ic = {i0}",
                $"R1 out 0 {R}",
                ".TRAN 1e-6 1e-3 uic",
                ".IC V(out)=0.0",
                ".SAVE V(out)",
                ".MEAS TRAN meas_vmax MAX V(out)",
                ".END");

            var exports = RunTransientSimulation(netlist, "V(out)");
            Func<double, double> references = t => t > 0 ? i0 * R * Math.Exp(-t / tau) : 0.0;
            Assert.True(EqualsWithTol(exports, references));
            AssertMeasurementSuccess(netlist, "meas_vmax");
        }

        [Fact]
        public void When_InductorICWithMultiply_Expect_Reference()
        {
            double L = 1.0, R = 1.0e3, i0 = 1.0;
            var tau = L / 2.0 / R;

            var netlist = GetSpiceSharpModel(
                "Inductor circuit",
                "V1 in 0 0.0",
                $"L1 in out {L} ic = {i0} m = 2",
                $"R1 out 0 {R}",
                ".TRAN 1e-6 1e-3 uic",
                ".IC V(out)=0.0",
                ".SAVE V(out)",
                ".MEAS TRAN meas_vmax MAX V(out)",
                ".END");

            var exports = RunTransientSimulation(netlist, "V(out)");
            Func<double, double> references = t => t > 0 ? i0 * R * Math.Exp(-t / tau) : 0.0;
            Assert.True(EqualsWithTol(exports, references));
            AssertMeasurementSuccess(netlist, "meas_vmax");
        }
    }
}
