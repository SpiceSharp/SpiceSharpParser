using Xunit;

namespace SpiceSharpParser.IntegrationTests.Common
{
    public class VoltageProbeTests : BaseTests
    {
        [Fact]
        public void SubcircuitProbeUsesConnectedPinEvenWhenAParameterSharesItsName()
        {
            var model = GetSpiceSharpModel(
                "Subcircuit voltage probe",
                "V1 source 0 2",
                "V2 3 0 5",
                "X1 source out scale",
                ".SUBCKT scale in out params: in=3",
                "B1 out 0 V={V(in) * in}",
                ".ENDS scale",
                ".OP",
                ".SAVE V(out)",
                ".END");

            Assert.False(model.ValidationResult.HasError);
            Assert.Equal(6, RunOpSimulation(model, "V(out)"), 12);
        }

        [Theory]
        [InlineData("V(in) * 2", 2)]
        [InlineData("V(in) + in", 4)]
        [InlineData("V(in,ref)", 0.75)]
        [InlineData("probe(4) + V(in)", 14)]
        [InlineData("nested(4)", 17)]
        public void BehavioralSourceAndLetOnlySubstituteFunctionArgumentsInProbes(string expression, double expected)
        {
            var model = GetSpiceSharpModel(
                "Voltage probes and parameters with matching names",
                "V1 in 0 1",
                "V2 3 0 5",
                "V3 ref 0 0.25",
                "V4 4 0 9",
                ".param in=3 ref=4",
                ".func probe(in) {V(in) + in}",
                ".func nested(in) {probe(3) + V(in)}",
                "B1 out 0 V={" + expression + "}",
                ".LET result {" + expression + "}",
                ".OP",
                ".SAVE V(out) result",
                ".END");

            Assert.False(model.ValidationResult.HasError);
            var values = RunOpSimulation(model, "V(out)", "result");
            Assert.Equal(expected, values[0], 12);
            Assert.Equal(expected, values[1], 12);
        }
    }
}
