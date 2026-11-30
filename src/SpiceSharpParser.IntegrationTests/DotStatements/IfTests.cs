using SpiceSharpParser.Models.Netlist.Spice.Objects;
using System;
using System.IO;
using SpiceSharpParser.Common;
using Xunit;

namespace SpiceSharpParser.IntegrationTests.DotStatements
{
    public class IfTests : BaseTests
    {
        [Fact]
        public void IfWithDef()
        {
            string incContent = ".param x1=1\n";
            string incFilePath = Path.Combine(Directory.GetCurrentDirectory(), "params.inc");
            File.WriteAllText(incFilePath, incContent);

            var netlist = ParseNetlist(
                false,
                true,
                "Simplest netlist with if and def",
                ".include params.inc",
                ".IF (def(x1))",
                "* Comment 1",
                ".ELSE",
                "* Comment 2",
                ".ENDIF",
                ".END");

            Assert.Equal(2, netlist.Statements.Count);
            Assert.True(netlist.Statements[0] is Control);
            Assert.True(netlist.Statements[1] is CommentLine);
            Assert.Equal("* Comment 1", ((CommentLine)netlist.Statements[1]).Text);
        }

        [Fact]
        public void IfWithDefIncludeAtBottom() //TODO: Decide whether this is supported or not
        {
            string incContent = ".param x1=1\n";
            string incFilePath = Path.Combine(Directory.GetCurrentDirectory(), "params.inc");
            File.WriteAllText(incFilePath, incContent);

            var netlist = ParseNetlist(
                false,
                true,
                "Simplest netlist with if and def - include at the bottom",
                ".IF (def(x1))",
                "* Comment 1",
                ".ELSE",
                "* Comment 2",
                ".ENDIF",
                ".include params.inc",
                ".END");

            Assert.Equal(2, netlist.Statements.Count);
            Assert.True(netlist.Statements[0] is CommentLine);
            Assert.True(netlist.Statements[1] is Control);
            Assert.Equal("* Comment 1", ((CommentLine)netlist.Statements[0]).Text);
        }

        [Fact]
        public void MissingEndIf()
        {
            var result = GetSpiceSharpModel(
                "Missing endif",
                ".IF (a == 0)",
                "* Comment 1",
                ".ELSE",
                "* Comment 2",
                ".PARAM a = 1",
                ".END");

            Assert.True(result.ValidationResult.HasError);
        }

        [Fact]
        public void IfElse()
        {
            var netlist = ParseNetlist(
                false,
                true,
               "Simplest netlist with if",
               ".IF (a == 0)",
               "* Comment 1",
               ".ELSE",
               "* Comment 2",
               ".ENDIF",
               ".PARAM a = 1",
               ".END");

            Assert.Equal(2, netlist.Statements.Count);
            Assert.True(netlist.Statements[0] is CommentLine);
            Assert.Equal("* Comment 2", ((CommentLine)netlist.Statements[0]).Text);

            Assert.True(netlist.Statements[1] is Control);
        }

        [Theory]
        [InlineData(-8, -2)]
        [InlineData(8, 2)]
        [InlineData(-64, -4)]
        public void IfSelectsBranchForRealCubeRoot(int input, int root)
        {
            var result = ParseNetlistRaw(
                false,
                "Cube root in a conditional expression",
                $".IF (cbrt({input}) == {root})",
                "Rmatch out 0 1k",
                ".ELSE",
                "Rother out 0 2k",
                ".ENDIF",
                ".END");

            Assert.Empty(result.ValidationResult.Errors);
            var resistor = Assert.IsType<Component>(Assert.Single(result.FinalModel.Statements));
            Assert.Equal("Rmatch", resistor.Name);
        }

        [Theory]
        [InlineData("3000000000", "3000000000")]
        [InlineData("-3000000000.75", "-3000000000")]
        public void IfTruncatesLargeNumbersTowardZero(string input, string expected)
        {
            var result = ParseNetlistRaw(
                false,
                "Integer truncation outside the 32-bit range",
                $".IF (int({input}) == {expected})",
                "Rmatch out 0 1k",
                ".ENDIF",
                ".END");

            Assert.Empty(result.ValidationResult.Errors);
            Assert.Equal("Rmatch", Assert.IsType<Component>(Assert.Single(result.FinalModel.Statements)).Name);
        }

        [Theory]
        [InlineData(1, ".ELSE", "Rsecond")]
        [InlineData(0, ".ELSEIF (1)", "Ralternative")]
        public void AdjacentIfBlocksSelectTheirOwnBranches(int secondCondition, string alternative, string expectedSecondResistor)
        {
            var result = ParseNetlistRaw(
                false,
                "Adjacent conditional blocks",
                ".IF (1)",
                "Rfirst a 0 1k",
                ".ENDIF",
                $".IF ({secondCondition})",
                "Rsecond b 0 2k",
                alternative,
                "Ralternative b 0 3k",
                ".ENDIF",
                ".END");

            Assert.Empty(result.ValidationResult.Errors);
            Assert.Collection(
                result.FinalModel.Statements,
                statement => Assert.Equal("Rfirst", Assert.IsType<Component>(statement).Name),
                statement => Assert.Equal(expectedSecondResistor, Assert.IsType<Component>(statement).Name));
        }

        [Fact]
        public void IfElseIfElse()
        {
            var netlist = ParseNetlist(
                false,
                true,
               "Simplest netlist with if",
               ".IF (a == 0)",
               "* Comment 0",
               ".ELSEIF (a == 1)",
               "* Comment 1",
               ".ELSE",
               "* Comment 2",
               ".ENDIF",
               ".PARAM a = 1",
               ".END");

            Assert.Equal(2, netlist.Statements.Count);
            Assert.True(netlist.Statements[0] is CommentLine);
            Assert.Equal("* Comment 1", ((CommentLine)netlist.Statements[0]).Text);

            Assert.True(netlist.Statements[1] is Control);
        }

        [Fact]
        public void ManyIfElseIfElse()
        {
            var netlist = ParseNetlist(
                false,
                true,
               "Simplest netlist with if",
               ".IF (a == 0)",
               "* Comment 0",
               ".ELSEIF (a == 1)",
               "* Comment 1",
               ".ELSEIF (a == 2)",
               "* Comment 2",
               ".ELSEIF (a == 3)",
               "* Comment 3",
               ".ELSEIF (a == 4)",
               "* Comment 4",
               ".ELSE",
               "* Comment 5",
               ".ENDIF",
               ".PARAM a = 4",
               ".END");

            Assert.Equal(2, netlist.Statements.Count);
            Assert.True(netlist.Statements[0] is CommentLine);
            Assert.Equal("* Comment 4", ((CommentLine)netlist.Statements[0]).Text);

            Assert.True(netlist.Statements[1] is Control);
        }

        [Fact]
        public void NestedIfElseIfElse()
        {
            var netlist = ParseNetlist(
                false,
                true,
               "Simplest netlist with if",
               ".IF (a == 0)",
               "* Comment 0",
               ".ELSEIF (a == 1)",
               "* Comment 1",
               ".ELSEIF (a == 2)",
               "* Comment 2",
               ".ELSEIF (a == 3)",
               ".IF (b == 1)",
               "* Comment 3b1",
               ".ELSE",
               "* Comment 3belse",
               ".ENDIF",
               ".ELSEIF (a == 4)",
               "* Comment 4",
               ".ELSE",
               "* Comment 5",
               ".ENDIF",
               ".PARAM a = 3",
               ".PARAM b = 2",
               ".END");

            Assert.Equal(3, netlist.Statements.Count);
            Assert.True(netlist.Statements[0] is CommentLine);
            Assert.Equal("* Comment 3belse", ((CommentLine)netlist.Statements[0]).Text);

            Assert.True(netlist.Statements[1] is Control);
            Assert.True(netlist.Statements[2] is Control);
        }

        [Fact]
        public void NestedIfElese()
        {
            var netlist = ParseNetlist(
                false,
                true,
               "Nested netlist with if",
               ".IF (a > 0)",
               ".IF (a == 1)",
               "* Comment 1",
               ".ENDIF",
               ".ELSE",
               ".IF (a == 2)",
               "* Comment 2",
               ".ENDIF",
               ".ENDIF",
               ".PARAM a = 1",
               ".END");

            Assert.Equal(2, netlist.Statements.Count);
            Assert.True(netlist.Statements[0] is CommentLine);
            Assert.Equal("* Comment 1", ((CommentLine)netlist.Statements[0]).Text);

            Assert.True(netlist.Statements[1] is Control);
        }

        [Fact]
        public void BasicFalse()
        {
            var netlist = ParseNetlist(
                false,
                true,
               "Simplest netlist with if",
               ".IF (a == 0)",
               "* Comment 1",
               ".ENDIF",
               ".PARAM a = 1",
               ".END");

            Assert.Equal(1, netlist.Statements.Count);
            Assert.True(netlist.Statements[0] is Control);
        }

        [Fact]
        public void BasicTrue()
        {
            var netlist = ParseNetlist(
                false,
                true,
               "Simplest netlist with if",
               ".IF (a == 1)",
               "* Comment 1",
               ".ENDIF",
               ".PARAM a = 1",
               ".END");

            Assert.Equal(2, netlist.Statements.Count);
            Assert.True(netlist.Statements[0] is CommentLine);
            Assert.True(netlist.Statements[1] is Control);
        }

        [Fact]
        public void DoubleTrue()
        {
            var netlist = ParseNetlist(
                false,
                true,
                "Simplest netlist with if",
                ".IF (a == 1 && b == 2)",
                "* Comment 1",
                ".ENDIF",
                ".PARAM a = 1",
                ".PARAM b = 2",
                ".END");

            Assert.Equal(3, netlist.Statements.Count);
            Assert.True(netlist.Statements[0] is CommentLine);
            Assert.True(netlist.Statements[1] is Control);
            Assert.True(netlist.Statements[2] is Control);
        }

        [Fact]
        public void AdvancedTrue()
        {
            var netlist = ParseNetlist(
                false,
                true,
                "Simplest netlist with if",
                ".IF (a == 1 && (b == 2 || c == 3))",
                "* Comment 1",
                ".ENDIF",
                ".PARAM a = 1",
                ".PARAM b = 5",
                ".PARAM c = 3",
                ".END");

            Assert.Equal(4, netlist.Statements.Count);
            Assert.True(netlist.Statements[0] is CommentLine);
            Assert.True(netlist.Statements[1] is Control);
            Assert.True(netlist.Statements[2] is Control);
            Assert.True(netlist.Statements[3] is Control);
        }

        [Fact]
        public void AdvancedSecondExampleTrue()
        {
            var netlist = ParseNetlist(
                false,
                true,
                "Simplest netlist with if",
                ".IF (a != 1 && (b == 2 || c == 3))",
                "* Comment 1",
                ".ENDIF",
                ".PARAM a = 3",
                ".PARAM b = 5",
                ".PARAM c = 3",
                ".END");

            Assert.Equal(4, netlist.Statements.Count);
            Assert.True(netlist.Statements[0] is CommentLine);
            Assert.True(netlist.Statements[1] is Control);
            Assert.True(netlist.Statements[2] is Control);
            Assert.True(netlist.Statements[3] is Control);
        }

        [Fact]
        public void Subcircuit()
        {
            var model = GetSpiceSharpModel(
               "Subcircuit with if",
               ".SUBCKT resistor input output params: R=1",
               ".IF (R==1)",
               "R1 input output 1",
               ".ENDIF",
               ".IF (R==2)",
               "R1 input output 1",
               "R2 input output 2",
               ".ENDIF",
               ".ENDS resistor",
               "X 1 0 resistor R={r_global}",
               ".PARAM r_global = 2",
               ".END");

            Assert.Equal(2, model.Circuit.Count);
        }

        [Fact]
        public void InactiveBranchParameterPreservesUnconditionalValue()
        {
            var netlist = ParseNetlist(
                false,
                true,
                "Parameter assignment in an inactive branch",
                ".PARAM pick=1",
                ".IF (0)",
                ".PARAM pick=2",
                ".ENDIF",
                ".IF (pick==1)",
                "Rselected out 0 1k",
                ".ENDIF",
                ".END");

            Assert.Collection(
                netlist.Statements,
                statement => Assert.IsType<Control>(statement),
                statement => Assert.Equal("Rselected", Assert.IsType<Component>(statement).Name));
        }

        [Fact]
        public void LaterUnconditionalParameterOverridesActiveBranchParameter()
        {
            var netlist = ParseNetlist(
                false,
                true,
                "Unconditional parameter precedence",
                ".IF (1)",
                ".PARAM pick=2",
                ".PARAM selected=1",
                ".ENDIF",
                ".IF (selected==1 && pick==3)",
                "Rselected out 0 1k",
                ".ELSE",
                "Rother out 0 2k",
                ".ENDIF",
                ".PARAM pick=3",
                ".END");

            var resistor = Assert.Single(netlist.Statements, statement => statement is Component);
            Assert.Equal("Rselected", Assert.IsType<Component>(resistor).Name);
        }

        [Fact]
        public void InactiveBranchParameterPreservesSelectedSubcircuitValue()
        {
            var model = GetSpiceSharpModel(
                "Local parameter selected by an instance parameter",
                ".SUBCKT load p n params: mode=1",
                ".IF (mode==1)",
                ".PARAM pick=1",
                ".ELSEIF (mode==2)",
                ".PARAM pick=2",
                ".ELSE",
                ".PARAM pick=3",
                ".ENDIF",
                "Rbase p n 2k",
                ".IF (pick==2)",
                "Rparallel p n 2k",
                ".ENDIF",
                ".ENDS load",
                "Xload out 0 load mode=2",
                "Iload 0 out 1m",
                ".OP",
                ".SAVE V(out)",
                ".END");

            Assert.Equal(1.0, RunOpSimulation(model, "V(out)"), 9);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void SubcircuitIfUsesEachInstancesParameters(bool reverseInstanceOrder)
        {
            const string firstInstance = "X1 out1 0 load mode=1";
            const string secondInstance = "X2 out2 0 load mode=2";
            var model = GetSpiceSharpModel(
                "Conditional subcircuit instances",
                ".SUBCKT load p n params: mode=1",
                ".IF (mode==1)",
                "Rone p n 1k",
                ".ELSE",
                "Rtwo p n 2k",
                ".ENDIF",
                ".ENDS load",
                reverseInstanceOrder ? secondInstance : firstInstance,
                reverseInstanceOrder ? firstInstance : secondInstance,
                "I1 0 out1 1m",
                "I2 0 out2 1m",
                ".OP",
                ".SAVE V(out1) V(out2)",
                ".END");

            var voltages = RunOpSimulation(model, "V(out1)", "V(out2)");

            Assert.Equal(1.0, voltages[0], 9);
            Assert.Equal(2.0, voltages[1], 9);
        }
    }
}