using System;
using System.Linq;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharpParser.Common;
using Xunit;

namespace SpiceSharpParser.IntegrationTests.DotStatements
{
    public class TranTests : BaseTests
    {
        [Fact]
        public void When_TranHasUIC_Expect_Reference()
        {
            double dcVoltage = 10;
            double resistorResistance = 10e3; // 10000;
            double capacitance = 1e-6; // 0.000001;
            double tau = resistorResistance * capacitance;

            var model = GetSpiceSharpModel(
                "Capacitor circuit - The initial voltage on capacitor is 0V. The result should be an exponential converging to dcVoltage.",
                "C1 OUT 0 1e-6 ic=0.0",
                "R1 IN OUT 10e3",
                "V1 IN 0 10",
                ".TRAN 1e-8 1e-5 uic",
                ".SAVE V(OUT)",
                ".MEAS TRAN meas_vmax MAX V(OUT)",
                ".END");

            var exports = RunTransientSimulation(model, "V(OUT)");
            Func<double, double> reference = t => dcVoltage * (1.0 - Math.Exp(-t / tau));
            Assert.True(EqualsWithTol(exports, reference));
            AssertMeasurement(model, "meas_vmax", reference(1e-5));
        }

        [Fact]
        public void When_TranHasTStart_Expect_Reference()
        {
            double dcVoltage = 10;
            double resistorResistance = 10e3; // 10000;
            double capacitance = 1e-6; // 0.000001;
            double tau = resistorResistance * capacitance;

            var model = GetSpiceSharpModel(
                "Capacitor circuit - The initial voltage on capacitor is 0V. The result should be an exponential converging to dcVoltage.",
                "C1 OUT 0 1e-6 IC=0.0",
                "R1 IN OUT 10e3",
                "V1 IN 0 10",
                ".TRAN 1e-8 1e-5 0.5*1e-5 1e-6 UIC",
                ".SAVE V(OUT)",
                ".MEAS TRAN meas_vmax MAX V(OUT)",
                ".END");

            var exports = RunTransientSimulation(model, "V(OUT)");
            Func<double, double> reference = t => dcVoltage * (1.0 - Math.Exp(-t / tau));

            Assert.False(exports.Any(export => export.Item1 < 0.5 * 1e-5), "There shouldn't be a export at that time");
            Assert.True(EqualsWithTol(exports, reference));
            AssertMeasurement(model, "meas_vmax", reference(1e-5));
        }

        [Fact]
        public void When_TranRuns_LifecycleEventsFireOnce()
        {
            var model = GetSpiceSharpModel(
                "Transient lifecycle events",
                "V1 IN 0 10",
                "R1 IN 0 10e3",
                ".TRAN 1e-8 1e-5",
                ".SAVE V(IN)",
                ".END");

            var simulation = model.Simulations.OfType<TransientWithEvents>().Single();
            int beforeSetup = 0;
            int beforeTemperature = 0;
            int beforeExecute = 0;
            bool nullTemperatureArgs = false;

            simulation.EventBeforeSetup += (sender, args) => beforeSetup++;
            simulation.EventBeforeTemperature += (sender, args) =>
            {
                beforeTemperature++;
                nullTemperatureArgs |= args == null;
            };
            simulation.EventBeforeExecute += (sender, args) => beforeExecute++;

            simulation.Execute(model.Circuit);

            Assert.Equal(1, beforeSetup);
            Assert.Equal(1, beforeTemperature);
            Assert.Equal(1, beforeExecute);
            Assert.False(nullTemperatureArgs);
        }

        [Fact]
        public void When_TranHasNoEventSubscribers_Expect_NoException()
        {
            var circuit = new Circuit(
                new VoltageSource("V1", "IN", "0", 10),
                new Resistor("R1", "IN", "0", 10e3));
            var simulation = new TransientWithEvents("tran", 1e-8, 1e-5);

            var exception = Record.Exception(() => simulation.InvokeEvents(simulation.Run(circuit, -1)).ToArray());

            Assert.Null(exception);
        }

        [Fact]
        public void When_TranHasNominalTemperatureOption_Expect_NoException()
        {
            double dcVoltage = 10;
            double resistorResistance = 10e3;
            double capacitance = 1e-6;
            double tau = resistorResistance * capacitance;

            var model = GetSpiceSharpModel(
                "Transient with TNOM",
                "C1 OUT 0 1e-6 IC=0.0",
                "R1 IN OUT 10e3",
                "V1 IN 0 10",
                ".OPTIONS TNOM=25",
                ".TRAN 1e-8 1e-5 UIC",
                ".SAVE V(OUT)",
                ".END");

            var exports = RunTransientSimulation(model, "V(OUT)");

            Assert.NotEmpty(exports);
            Assert.True(EqualsWithTol(exports, t => dcVoltage * (1.0 - Math.Exp(-t / tau))));
        }
    }
}