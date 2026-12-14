using System.Linq;
using SpiceSharpParser.Common;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Prints;
using Xunit;

namespace SpiceSharpParser.IntegrationTests.DotStatements
{
    public class PrintTests : BaseTests
    {
        [Fact]
        public void RepeatedExecutionKeepsPrintsAndMeasurementsIndependent()
        {
            var model = GetSpiceSharpModel(
                "Each execution has three samples and one rising edge",
                "V1 in 0 1",
                "R1 in 0 1k",
                ".DC V1 0 2 1",
                ".PRINT DC V(in)",
                ".MEAS DC two WHEN V(in)=1 RISE=2",
                ".END");

            var simulation = Assert.Single(model.Simulations);
            simulation.Execute(model.Circuit);
            var first = Assert.Single(model.Prints);
            Assert.Equal(3, first.Rows.Count);

            simulation.Execute(model.Circuit);

            Assert.Equal(2, model.Prints.Count);
            Assert.Same(first, model.Prints[0]);
            Assert.NotSame(first, model.Prints[1]);
            Assert.All(model.Prints, print =>
            {
                Assert.Equal(new[] { 0, 1, 2 }, print.Rows.Select(row => row.RowIndex));
                Assert.Equal(new[] { 0.0, 1.0, 2.0 }, print.Rows.Select(row => row.Columns[1]));
                Assert.All(print.Rows, row => Assert.Equal(print.ColumnNames.Count, row.Columns.Count));
            });
            Assert.Equal(2, model.Measurements["two"].Count);
            Assert.All(model.Measurements["two"], result => Assert.False(result.Success));
        }

        [Theory]
        [InlineData(".PRINT V(out) V(missing)", 1)]
        [InlineData(".PRINT OP V(out) V(missing)", 2)]
        public void RepeatedExecutionRebuildsPrintHeadersBeforeFiltering(string statement, int expectedColumns)
        {
            var model = GetSpiceSharpModel(
                "Filter unavailable columns separately on each run",
                "V1 out 0 5",
                "R1 out 0 1k",
                ".OP",
                statement,
                ".END");

            var simulation = Assert.Single(model.Simulations);
            simulation.Execute(model.Circuit);
            simulation.Execute(model.Circuit);

            Assert.Equal(2, model.Prints.Count);
            Assert.NotSame(model.Prints[0].ColumnNames, model.Prints[1].ColumnNames);
            Assert.All(model.Prints, print =>
            {
                var row = Assert.Single(print.Rows);
                Assert.Equal(0, row.RowIndex);
                Assert.Equal(expectedColumns, print.ColumnNames.Count);
                Assert.Equal(expectedColumns, row.Columns.Count);
                Assert.Equal(5.0, row.Columns[0]);
                if (expectedColumns == 2)
                {
                    Assert.True(double.IsNaN(row.Columns[1]));
                }
            });
        }

        [Fact]
        public void When_InvalidExportForSimulationWithoutFilter_Expect_Reference()
        {
            var model = GetSpiceSharpModel(
                "PRINT - Lowpass RC circuit - The capacitor should act like an open circuit",
                "V1 IN 0 10.0",
                "R1 IN OUT 10e3",
                "C1 OUT 0 10e-6",
                ".OP",
                ".PRINT V(OUT)",
                ".END");
            RunSimulations(model);

            Assert.Single(model.Prints);
            Assert.Equal("#1 OP", model.Prints[0].Name);
            Assert.Single(model.Prints[0].ColumnNames);
            Assert.Single(model.Prints[0].Rows);
        }

        [Fact]
        public void When_InvalidExportForSimulationWithFilter_Expect_Reference()
        {
            var model = GetSpiceSharpModel(
                "PRINT - Lowpass RC circuit - The capacitor should act like an open circuit",
                "V1 IN 0 10.0",
                "R1 IN OUT 10e3",
                "C1 OUT 0 10e-6",
                ".OP",
                ".PRINT OP V(OUT) I(C1)",
                ".END");
            RunSimulations(model);

            Assert.Single(model.Prints);
            Assert.Equal("#1 OP", model.Prints[0].Name);
            Assert.Equal(2, model.Prints[0].ColumnNames.Count);
            Assert.Equal(2, model.Prints[0].Rows[0].Columns.Count);
            Assert.Single(model.Prints[0].Rows);
        }

        [Fact]
        public void When_WriteToCSV_Expect_NoException()
        {
            var model = GetSpiceSharpModel(
               "PRINT - The initial voltage on capacitor is 0V. The result should be an exponential converging to dcVoltage.",
                "C1 OUT 0 1e-6",
                "R1 IN OUT 10e3",
                "V1 IN 0 10",
                ".IC V(OUT)=0.0",
                ".TRAN 1e-8 10e-6",
                ".PRINT TRAN",
                ".END");

            RunSimulations(model);
            Assert.Single(model.Prints);
            model.Prints[0].ToCsv("data2.csv", ";", addCsvHeader: true);
        }

        [Fact]
        public void When_PrintTran_Expect_Reference()
        {
            var model = GetSpiceSharpModel(
               "PRINT - The initial voltage on capacitor is 0V. The result should be an exponential converging to dcVoltage.",
                "C1 OUT 0 1e-6",
                "R1 IN OUT 10e3",
                "V1 IN 0 10",
                ".IC V(OUT)=0.0",
                ".TRAN 1e-8 10e-6",
                ".PRINT TRAN",
                ".END");

            RunSimulations(model);
            Assert.Single(model.Prints);
            Assert.Equal("#1 TRAN", model.Prints[0].Name);
            Assert.Equal(7, model.Prints[0].ColumnNames.Count);
            Assert.Equal(62, model.Prints[0].Rows.Count);
        }

        [Fact]
        public void When_PrintOpWithoutParametersWithFilter_Expect_Reference()
        {
            var model = GetSpiceSharpModel(
                "PRINT - Lowpass RC circuit - The capacitor should act like an open circuit",
                "V1 IN 0 10.0",
                "R1 IN OUT 10e3",
                "C1 OUT 0 10e-6",
                ".OP",
                ".PRINT OP",
                ".END");

            RunSimulations(model);
            Assert.Single(model.Prints);
            Assert.Equal("#1 OP", model.Prints[0].Name);
            Assert.Equal(6, model.Prints[0].ColumnNames.Count);
            Assert.Single(model.Prints[0].Rows);
        }

        [Fact]
        public void When_PrintOpWithoutFilterWithoutParameters_Expect_Reference()
        {
            var model = GetSpiceSharpModel(
                "PRINT - Lowpass RC circuit - The capacitor should act like an open circuit",
                "V1 IN 0 10.0",
                "R1 IN OUT 10e3",
                "C1 OUT 0 10e-6",
                ".OP",
                ".PRINT",
                ".END");

            RunSimulations(model);
            Assert.Single(model.Prints);
            Assert.Equal("#1 OP", model.Prints[0].Name);
            Assert.Equal(5, model.Prints[0].ColumnNames.Count);
            Assert.Single(model.Prints[0].Rows);
        }

        [Fact]
        public void When_PrintOpWithoutFilter_Expect_Reference()
        {
            var model = GetSpiceSharpModel(
                "PRINT - Lowpass RC circuit - The capacitor should act like an open circuit",
                "V1 IN 0 10.0",
                "R1 IN OUT 10e3",
                "C1 OUT 0 10e-6",
                ".OP",
                ".PRINT V(OUT) I(V1)",
                ".END");
            RunSimulations(model);

            Assert.Single(model.Prints);
            Assert.Equal("#1 OP", model.Prints[0].Name);
            Assert.Equal(2, model.Prints[0].ColumnNames.Count);
            Assert.Equal("V(OUT)", model.Prints[0].ColumnNames[0]);
            Assert.Equal("I(V1)", model.Prints[0].ColumnNames[1]);
            Assert.Single(model.Prints[0].Rows);
        }

        [Fact]
        public void When_PrintOpWithoutArgumentsWithoutFilter_Expect_Reference()
        {
            var model = GetSpiceSharpModel(
                "PRINT - Lowpass RC circuit - The capacitor should act like an open circuit",
                "V1 IN 0 10.0",
                "R1 IN OUT 10e3",
                "C1 OUT 0 10e-6",
                ".OP",
                ".PRINT",
                ".END");
            RunSimulations(model);

            Assert.Single( model.Prints);
            Assert.Equal("#1 OP", model.Prints[0].Name);
            Assert.Equal(5, model.Prints[0].ColumnNames.Count);

            Assert.Equal("I(V1)", model.Prints[0].ColumnNames[0]);
            Assert.Equal("I(R1)", model.Prints[0].ColumnNames[1]);
            Assert.Equal("V(IN)", model.Prints[0].ColumnNames[2]);
            Assert.Equal("V(0)", model.Prints[0].ColumnNames[3]);
            Assert.Equal("V(OUT)", model.Prints[0].ColumnNames[4]);
            Assert.Single(model.Prints[0].Rows);
        }

        [Fact]
        public void When_PrintOPWithFilter_Expect_Reference()
        {
            var model = GetSpiceSharpModel(
                "PRINT - Lowpass RC circuit - The capacitor should act like an open circuit",
                "V1 IN 0 10.0",
                "R1 IN OUT 10e3",
                "C1 OUT 0 10e-6",
                ".OP",
                ".PRINT OP V(OUT) I(V1)",
                ".END");
            RunSimulations(model);

            Assert.Single(model.Prints);
            Assert.Equal("#1 OP", model.Prints[0].Name);
            Assert.Equal(2, model.Prints[0].ColumnNames.Count);
            Assert.Single(model.Prints[0].Rows);
        }

        [Fact]
        public void When_PrintDcWithoutFilter_Expect_Reference()
        {
            var model = GetSpiceSharpModel(
              "PRINT - DC Sweep - Current",
              "I1 0 in 0",
              "R1 in 0 10",
              ".DC I1 -10 10 1e-3",
              ".PRINT V(in) I(R1)",
              ".END");
            RunSimulations(model);

            Assert.Single(model.Prints);
            Assert.Equal("#1 DC", model.Prints[0].Name);
            Assert.Equal(3, model.Prints[0].ColumnNames.Count);
            Assert.Equal(20001, model.Prints[0].Rows.Count);
        }

        [Fact]
        public void When_PrintDcWithFilter_Expect_Reference()
        {
            var model = GetSpiceSharpModel(
              "PRINT - DC Sweep - Current",
              "I1 0 in 0",
              "R1 in 0 10",
              ".DC I1 -10 10 1e-3",
              ".PRINT DC V(in) I(R1)",
              ".END");
            RunSimulations(model);

            Assert.Single(model.Prints);
            Assert.Equal("#1 DC", model.Prints[0].Name);
            Assert.Equal(3, model.Prints[0].ColumnNames.Count);
            Assert.Equal(20001, model.Prints[0].Rows.Count);
        }

        [Fact]
        public void When_LetIsUsedInPrint_Expect_Reference()
        {
            var model = GetSpiceSharpModel(
              "PRINT - DC Sweep - Current",
              "I1 0 in 0",
              "R1 in 0 10",
              ".DC I1 -10 10 1e-3",
              ".PRINT DC V(in) I(R1) V_in_db",
              ".LET V_in_db {log10(V(in))*2}",
              ".END");
            RunSimulations(model);

            Assert.Single(model.Prints);
            Assert.Equal("#1 DC", model.Prints[0].Name);
            Assert.Equal(4, model.Prints[0].ColumnNames.Count);
            Assert.Equal(20001, model.Prints[0].Rows.Count);
        }
    }
}
