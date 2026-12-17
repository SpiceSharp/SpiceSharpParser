using System;
using System.Linq;
using SpiceSharpParser.Common;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Exporters.CurrentExports;
using Xunit;

namespace SpiceSharpParser.IntegrationTests
{
    public class CurrentExportTests : BaseTests
    {
        [Fact]
        public void IR_ReturnsRealCurrentPart_ForACAnalysis()
        {
            var model = GetSpiceSharpModel(
                "IR test - RC low-pass current",
                "V1 IN 0 AC 1",
                "R1 IN OUT 1k",
                "C1 OUT 0 159e-9",
                ".AC LIN 2 1k 2k",
                ".PRINT AC IR(V1) I(V1)",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            RunSimulations(model);

            var print = Assert.Single(model.Prints);
            Assert.Equal(3, print.ColumnNames.Count);
            var row = print.Rows.First(r => Math.Abs(r.Columns[0] - 1e3) < 1e-6);
            double x = 1.0 / (2.0 * Math.PI * 1e3 * 1e3 * 159e-9);
            double expectedRealCurrent = -1.0 / (1e3 * (1.0 + (x * x)));

            Assert.Equal(expectedRealCurrent, row.Columns[2], 9);
            Assert.Equal(row.Columns[2], row.Columns[1], 12);
        }

        [Fact]
        public void IR_ReturnsRealCurrentPart_ForOPAnalysis()
        {
            var model = GetSpiceSharpModel(
                "IR test - operating point",
                "V1 IN 0 5",
                "R1 IN 0 1k",
                ".OP",
                ".PRINT OP IR(V1)",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            RunSimulations(model);

            var print = Assert.Single(model.Prints);
            var row = Assert.Single(print.Rows);
            Assert.Equal(-0.005, row.Columns[0], 12);
        }

        [Fact]
        public void I_And_IR_UseDrainCurrentFallback_ForMosfet()
        {
            var model = GetSpiceSharpModel(
                "MOSFET current export",
                "VDD vdd 0 5",
                "VG gate 0 3",
                "RD vdd drain 1k",
                "M1 drain gate 0 0 NMOD",
                ".MODEL NMOD NMOS(LEVEL=1 VTO=0.7 KP=1m)",
                ".OP",
                ".PRINT OP @M1[id] I(M1) IR(M1)",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            RunSimulations(model);

            var row = Assert.Single(Assert.Single(model.Prints).Rows);
            Assert.Equal(3, row.Columns.Count);
            Assert.NotEqual(0.0, row.Columns[0]);
            Assert.Equal(row.Columns[0], row.Columns[1], 12);
            Assert.Equal(row.Columns[0], row.Columns[2], 12);
        }

        [Fact]
        public void I_And_IR_UseDrainCurrentFallback_ForJfet()
        {
            var model = GetSpiceSharpModel(
                "JFET current export",
                "VDD vdd 0 5",
                "VG gate 0 0",
                "RD vdd drain 1k",
                "J1 drain gate 0 JMOD",
                ".MODEL JMOD NJF(VTO=-2 BETA=1m)",
                ".OP",
                ".PRINT OP @J1[id] I(J1) IR(J1)",
                ".END");

            Assert.Empty(model.ValidationResult.Errors);
            RunSimulations(model);

            var row = Assert.Single(Assert.Single(model.Prints).Rows);
            Assert.Equal(3, row.Columns.Count);
            Assert.NotEqual(0.0, row.Columns[0]);
            Assert.Equal(row.Columns[0], row.Columns[1], 12);
            Assert.Equal(row.Columns[0], row.Columns[2], 12);
        }

        [Fact]
        public void IDB_InvalidExport_ThrowsOrReturnsNaN()
        {
            var simulation = new ACWithEvents("ac", new[] { 1e3 });
            var throwing = new CurrentDecibelExport("IDB(V1)", simulation, "V1");
            Assert.Throws<SpiceSharpParserException>(() => throwing.Extract());

            var nonThrowing = new NonThrowingCurrentDecibelExport("IDB(V1)", simulation, "V1");
            Assert.True(double.IsNaN(nonThrowing.Extract()));
        }

        private sealed class NonThrowingCurrentDecibelExport : CurrentDecibelExport
        {
            public NonThrowingCurrentDecibelExport(string name, ISimulationWithEvents simulation, string source)
                : base(name, simulation, source)
            {
                ExceptionsEnabled = false;
            }
        }
    }
}
