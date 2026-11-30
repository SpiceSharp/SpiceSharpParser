using System;
using Xunit;

namespace SpiceSharpParser.IntegrationTests.Components
{
    public class CapacitorTests : BaseTests
    {
        [Fact]
        public void When_RCCircuitInOPSimulation_Expect_ShouldActLikeAnOpenCircuit()
        {
            var netlist = GetSpiceSharpModel(
                "Lowpass RC circuit - The capacitor should act like an open circuit",
                "V1 IN 0 1.0",
                "R1 IN OUT 10e3",
                "C1 OUT 0 10e-6",
                ".OP",
                ".SAVE V(OUT)",
                ".MEAS OP meas_v MAX V(OUT)",
                ".END");

            double export = RunOpSimulation(netlist, "V(OUT)");

            // Get references
            double[] references = { 1.0 };

            Assert.True(EqualsWithTol(new double[] { export }, references));
            AssertMeasurement(netlist, "meas_v", export);
        }

        [Fact]
        public void When_RCCircuitInOPSimulationWithMultiply_Expect_ShouldActLikeAnOpenCircuit()
        {
            var netlist = GetSpiceSharpModel(
                "Lowpass RC circuit - The capacitor should act like an open circuit",
                "V1 IN 0 1.0",
                "R1 IN OUT 10e3",
                "C1 OUT 0 10e-6 m = 2",
                ".OP",
                ".SAVE V(OUT)",
                ".MEAS OP meas_v MAX V(OUT)",
                ".END");

            double export = RunOpSimulation(netlist, "V(OUT)");

            // Get references
            double[] references = { 1.0 };

            Assert.True(EqualsWithTol(new double[] { export }, references));
            AssertMeasurement(netlist, "meas_v", export);
        }

        [Fact]
        public void When_RCCircuitInTranSimulation_Expect_Reference()
        {
            double dcVoltage = 10;
            double resistorResistance = 10e3; // 10000;
            double capacitance = 1e-6; // 0.000001;
            double tau = resistorResistance * capacitance;

            var netlist = GetSpiceSharpModel(
                "Capacitor circuit - The initial voltage on capacitor is 0V. The result should be an exponential converging to dcVoltage.",
                "C1 OUT 0 1e-6",
                "R1 IN OUT 10e3",
                "V1 IN 0 10",
                ".IC V(OUT)=0.0",
                ".TRAN 1e-8 10e-6",
                ".SAVE V(OUT)",
                ".MEAS TRAN meas_vmax MAX V(OUT)",
                ".END");

            var exports = RunTransientSimulation(netlist, "V(OUT)");
            Func<double, double> reference = t => dcVoltage * (1.0 - Math.Exp(-t / tau));
            Assert.True(EqualsWithTol(exports, reference));
            AssertMeasurement(netlist, "meas_vmax", reference(10e-6));
        }


        [Fact]
        public void When_RCCircuitInTranSimulationWithMultiply_Expect_Reference()
        {
            double dcVoltage = 10;
            double resistorResistance = 10e3; // 10000;
            double capacitance = 1e-6 * 2; // 0.000001 * 2
            double tau = resistorResistance * capacitance;

            var netlist = GetSpiceSharpModel(
                "Capacitor circuit - The initial voltage on capacitor is 0V. The result should be an exponential converging to dcVoltage.",
                "C1 OUT 0 1e-6 m = 2",
                "R1 IN OUT 10e3",
                "V1 IN 0 10",
                ".IC V(OUT)=0.0",
                ".TRAN 1e-8 10e-6",
                ".SAVE V(OUT)",
                ".MEAS TRAN meas_vmax MAX V(OUT)",
                ".END");

            var exports = RunTransientSimulation(netlist, "V(OUT)");
            Func<double, double> reference = t => dcVoltage * (1.0 - Math.Exp(-t / tau));
            Assert.True(EqualsWithTol(exports, reference));
            AssertMeasurement(netlist, "meas_vmax", reference(10e-6));
        }

        [Fact]
        public void When_RCCircuitInTranSimulationBehavioral_Expect_Reference()
        {
            double dcVoltage = 10;
            double resistorResistance = 10e3; // 10000;
            double capacitance = 1e-6;
            double tau = resistorResistance * capacitance;

            var netlist = GetSpiceSharpModel(
                "Capacitor circuit - The initial voltage on capacitor is 0V. The result should be an exponential converging to dcVoltage.",
                "C1 OUT 0 {V(IN2)}",
                "R1 IN OUT 10e3",
                "V1 IN 0 10",
                "V2 IN2 0 1e-6",
                ".IC V(OUT)=0.0",
                ".TRAN 1e-12 10e-6",
                ".SAVE V(OUT)",
                ".MEAS TRAN meas_vmax MAX V(OUT)",
                ".END");

            var exports = RunTransientSimulation(netlist, "V(OUT)");
            Func<double, double> reference = t => dcVoltage * (1.0 - Math.Exp(-t / tau));
            Assert.True(EqualsWithTol(exports, reference));
            AssertMeasurement(netlist, "meas_vmax", reference(10e-6));
        }

        [Theory]
        [InlineData("V(in)", 1e-6)]
        [InlineData("scale(V(in)) + V(in)", 3e-6)]
        public void BehavioralCapacitorPreservesUserParameterX(string capacitanceExpression, double expectedCapacitance)
        {
            var model = GetSpiceSharpModel(
                "Behavioral RC circuit with a user parameter named x",
                ".PARAM x=2",
                ".FUNC scale(bias) = {x*bias}",
                "C1 out 0 {" + capacitanceExpression + "}",
                "Vbias in 0 1u",
                "Vdrive drive 0 {x}",
                "Rcharge drive out 1k",
                ".IC V(out)=0",
                ".TRAN 1u 1m",
                ".MEAS TRAN drive_voltage FIND V(drive) AT=1m",
                ".MEAS TRAN capacitor_voltage FIND V(out) AT=1m",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            Assert.Contains(model.Circuit, entity => entity.Name == "C1");
            RunSimulations(model);

            double timeConstant = 1e3 * expectedCapacitance;
            AssertMeasurement(model, "drive_voltage", 2.0);
            AssertMeasurement(model, "capacitor_voltage", 2.0 * (1.0 - Math.Exp(-1e-3 / timeConstant)));
        }

        [Fact]
        public void When_RCCircuitInTranSimulationBehavioralWithMandN_Expect_Reference()
        {
            double dcVoltage = 10;
            double resistorResistance = 10e3; // 10000;
            double capacitance = 1e-6 * 2.0 / 3.0;
            double tau = resistorResistance * capacitance;

            var netlist = GetSpiceSharpModel(
                "Capacitor circuit - The initial voltage on capacitor is 0V. The result should be an exponential converging to dcVoltage.",
                "C1 OUT 0 {V(IN2)} m = 2 n = 3",
                "R1 IN OUT 10e3",
                "V1 IN 0 10",
                "V2 IN2 0 1e-6",
                ".IC V(OUT)=0.0",
                ".TRAN 1e-12 10e-6",
                ".SAVE V(OUT)",
                ".MEAS TRAN meas_vmax MAX V(OUT)",
                ".END");

            var exports = RunTransientSimulation(netlist, "V(OUT)");
            Func<double, double> reference = t => dcVoltage * (1.0 - Math.Exp(-t / tau));
            Assert.True(EqualsWithTol(exports, reference));
            AssertMeasurement(netlist, "meas_vmax", reference(10e-6));
        }

        [Fact]
        public void When_TemperatureInvariantCapacitor_Expect_Reference()
        {
            double dcVoltage = 10;
            double resistorResistance = 10e3; // 10000;
            double capacitance = 1e-6; // 0.000001;
            double tau = resistorResistance * capacitance;

            var netlist = GetSpiceSharpModel(
                "Capacitor circuit - The initial voltage on capacitor is 0V. The result should be an exponential converging to dcVoltage.",
                "C1 OUT 0 1e-6 TC=0,0",
                "R1 IN OUT 10e3",
                "V1 IN 0 10",
                ".IC V(OUT)=0.0",
                ".TRAN 1e-8 10e-6",
                ".SAVE V(OUT)",
                ".OPTIONS TEMP = 10",
                ".MEAS TRAN meas_vmax MAX V(OUT)",
                ".END");

            var exports = RunTransientSimulation(netlist, "V(OUT)");
            Func<double, double> reference = t => dcVoltage * (1.0 - Math.Exp(-t / tau));
            Assert.True(EqualsWithTol(exports, reference));
            AssertMeasurement(netlist, "meas_vmax", reference(10e-6));
        }

        [Fact]
        public void When_TemperatureInvariantCapacitorWithMultiply_Expect_Reference()
        {
            double dcVoltage = 10;
            double resistorResistance = 10e3; // 10000;
            double capacitance = 1e-6 * 2; // 0.000001 * 2;
            double tau = resistorResistance * capacitance;

            var netlist = GetSpiceSharpModel(
                "Capacitor circuit - The initial voltage on capacitor is 0V. The result should be an exponential converging to dcVoltage.",
                "C1 OUT 0 1e-6 TC=0,0 m = 2",
                "R1 IN OUT 10e3",
                "V1 IN 0 10",
                ".IC V(OUT)=0.0",
                ".TRAN 1e-8 10e-6",
                ".SAVE V(OUT)",
                ".OPTIONS TEMP = 10",
                ".MEAS TRAN meas_vmax MAX V(OUT)",
                ".END");

            var exports = RunTransientSimulation(netlist, "V(OUT)");
            Func<double, double> reference = t => dcVoltage * (1.0 - Math.Exp(-t / tau));
            Assert.True(EqualsWithTol(exports, reference));
            AssertMeasurement(netlist, "meas_vmax", reference(10e-6));
        }

        [Fact]
        public void When_TemperatureDependentCapacitor_Expect_Reference()
        {
            double dcVoltage = 10;
            double resistorResistance = 10e3; // 10000;
            double capacitance = 1e-6 * (1 + 1.0 * 3.0 + 3.0 * 3.0 * 2.1); // 0.000001;
            double tau = resistorResistance * capacitance;

            var netlist = GetSpiceSharpModel(
                "Capacitor circuit - The initial voltage on capacitor is 0V. The result should be an exponential converging to dcVoltage.",
                "C1 OUT 0 1e-6 TC=1.0,2.1",
                "R1 IN OUT 10e3",
                "V1 IN 0 10",
                ".IC V(OUT)=0.0",
                ".TRAN 1e-8 10e-6",
                ".SAVE V(OUT)",
                ".OPTIONS TEMP = 30",
                ".MEAS TRAN meas_vmax MAX V(OUT)",
                ".END");

            var exports = RunTransientSimulation(netlist, "V(OUT)");
            Func<double, double> reference = t => dcVoltage * (1.0 - Math.Exp(-t / tau));
            Assert.True(EqualsWithTol(exports, reference));
            AssertMeasurement(netlist, "meas_vmax", reference(10e-6));
        }

        [Fact]
        public void When_TemperatureDependentCapacitorWithMuliply_Expect_Reference()
        {
            double dcVoltage = 10;
            double resistorResistance = 10e3; // 10000;
            double capacitance = 1e-6 * (1 + 1.0 * 3.0 + 3.0 * 3.0 * 2.1) * 2; // 0.000001 * 2;
            double tau = resistorResistance * capacitance;

            var netlist = GetSpiceSharpModel(
                "Capacitor circuit - The initial voltage on capacitor is 0V. The result should be an exponential converging to dcVoltage.",
                "C1 OUT 0 1e-6 TC=1.0,2.1 m = 2",
                "R1 IN OUT 10e3",
                "V1 IN 0 10",
                ".IC V(OUT)=0.0",
                ".TRAN 1e-8 10e-6",
                ".SAVE V(OUT)",
                ".OPTIONS TEMP = 30",
                ".MEAS TRAN meas_vmax MAX V(OUT)",
                ".END");

            var exports = RunTransientSimulation(netlist, "V(OUT)");
            Func<double, double> reference = t => dcVoltage * (1.0 - Math.Exp(-t / tau));
            Assert.True(EqualsWithTol(exports, reference));
            AssertMeasurement(netlist, "meas_vmax", reference(10e-6));
        }

        [Fact]
        public void When_TemperatureDependentCapacitorOnlyTC1_Expect_Reference()
        {
            double dcVoltage = 10;
            double resistorResistance = 10e3; // 10000;
            double capacitance = 1e-6 * (1 + 1.0 * 3.0); // 0.000001;
            double tau = resistorResistance * capacitance;

            var netlist = GetSpiceSharpModel(
                "Capacitor circuit - The initial voltage on capacitor is 0V. The result should be an exponential converging to dcVoltage.",
                "C1 OUT 0 1e-6 TC=1.0",
                "R1 IN OUT 10e3",
                "V1 IN 0 10",
                ".IC V(OUT)=0.0",
                ".TRAN 1e-8 10e-6",
                ".SAVE V(OUT)",
                ".OPTIONS TEMP = 30",
                ".MEAS TRAN meas_vmax MAX V(OUT)",
                ".END");

            var exports = RunTransientSimulation(netlist, "V(OUT)");
            Func<double, double> reference = t => dcVoltage * (1.0 - Math.Exp(-t / tau));
            Assert.True(EqualsWithTol(exports, reference));
            AssertMeasurement(netlist, "meas_vmax", reference(10e-6));
        }

        [Fact]
        public void When_TemperatureDependentCapacitorOnlyTC1WithMultiply_Expect_Reference()
        {
            double dcVoltage = 10;
            double resistorResistance = 10e3; // 10000;
            double capacitance = 1e-6 * (1 + 1.0 * 3.0) * 2; // 0.000001;
            double tau = resistorResistance * capacitance;

            var netlist = GetSpiceSharpModel(
                "Capacitor circuit - The initial voltage on capacitor is 0V. The result should be an exponential converging to dcVoltage.",
                "C1 OUT 0 1e-6 TC=1.0 m = 2",
                "R1 IN OUT 10e3",
                "V1 IN 0 10",
                ".IC V(OUT)=0.0",
                ".TRAN 1e-8 10e-6",
                ".SAVE V(OUT)",
                ".OPTIONS TEMP = 30",
                ".MEAS TRAN meas_vmax MAX V(OUT)",
                ".END");

            var exports = RunTransientSimulation(netlist, "V(OUT)");
            Func<double, double> reference = t => dcVoltage * (1.0 - Math.Exp(-t / tau));
            Assert.True(EqualsWithTol(exports, reference));
            AssertMeasurement(netlist, "meas_vmax", reference(10e-6));
        }
    }
}