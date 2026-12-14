using System;
using Xunit;

namespace SpiceSharpParser.IntegrationTests.Components
{
    public class BehavioralMultiplicityTests : BaseTests
    {
        [Theory]
        [InlineData("M=2", 50.5)]
        [InlineData("N=3", 303)]
        [InlineData("M={1+1}", 50.5)]
        [InlineData("N={1+2}", 303)]
        [InlineData("M={1+1} N={1+2}", 151.5)]
        public void ResistorScalesTheEntireResistance(string multiplicity, double expectedResistance)
        {
            var model = GetSpiceSharpModel(
                "Behavioral resistor multiplicity",
                "V1 in 0 1",
                "R1 in 0 {100+V(in)} " + multiplicity,
                ".OP",
                ".SAVE I(V1)",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            Assert.Equal(-1.0 / expectedResistance, RunOpSimulation(model, "I(V1)"), 12);
        }

        [Theory]
        [InlineData("2", "2", 0.2)]
        [InlineData("2", "{1+1}", 0.2)]
        [InlineData("0.5", "{1+1}", 0.02)]
        [InlineData("0", "{1+1}", 0.002)]
        public void VoltageAndCurrentSwitchesScaleEveryState(string control, string multiplicity, double expectedCurrent)
        {
            var model = GetSpiceSharpModel(
                "Behavioral switch multiplicity",
                "V1 a 0 1",
                "V2 b 0 1",
                "Vctrl ctrl 0 " + control,
                "Rctrl ctrl sense 1",
                "Vsense sense 0 0",
                "S1 a 0 ctrl 0 vsw M=" + multiplicity,
                "W1 b 0 Vsense isw M=" + multiplicity,
                ".MODEL vsw VSWITCH(RON=10 ROFF=1k VON=1 VOFF=0)",
                ".MODEL isw ISWITCH(RON=10 ROFF=1k ION=1 IOFF=0)",
                ".OP",
                ".SAVE I(V1) I(V2)",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            var currents = RunOpSimulation(model, "I(V1)", "I(V2)");
            Assert.Equal(-expectedCurrent, currents[0], 12);
            Assert.Equal(-expectedCurrent, currents[1], 12);
        }

        [Fact]
        public void CapacitorMultipliesByMAndDividesByN()
        {
            var model = GetSpiceSharpModel(
                "Behavioral capacitor multiplicity",
                "Vbias bias 0 1u",
                "Vdrive drive 0 1",
                "R1 drive out 1k",
                "C1 out 0 {1u+V(bias)} M={1+1} N={2+2}",
                ".IC V(out)=0",
                ".TRAN 1u 1m",
                ".MEAS TRAN voltage FIND V(out) AT=1m",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            RunSimulations(model);

            // The effective 1 uF capacitance gives a 1 ms time constant with 1 kOhm.
            AssertMeasurement(model, "voltage", 1.0 - Math.Exp(-1.0));
        }
    }
}
