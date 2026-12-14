using System;
using System.Collections.Generic;
using System.Linq;
using SpiceSharp.Simulations;
using SpiceSharpParser.Common;
using SpiceSharpParser.Common.Validation;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Context;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Mappings;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Common;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Exporters;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Prints;
using SpiceSharpParser.Models.Netlist.Spice.Objects;

namespace SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls
{
    /// <summary>
    /// Reads .PRINT <see cref="Control"/> from SPICE netlist object model.
    /// </summary>
    public class PrintControl : ExportControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PrintControl"/> class.
        /// </summary>
        /// <param name="mapper">The exporter mapper.</param>
        /// <param name="exportFactory">The export factory.</param>
        public PrintControl(
            IMapper<Exporter> mapper,
            IExportFactory exportFactory)
            : base(mapper, exportFactory)
        {
        }

        protected ICollection<string> SupportedPrintTypes { get; } = new List<string>() { "dc", "ac", "tran", "op" };

        /// <summary>
        /// Reads <see cref="Control"/> statement and modifies the context.
        /// </summary>
        /// <param name="statement">A statement to process.</param>
        /// <param name="context">A reading context.</param>
        public override void Read(Control statement, IReadingContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            if (statement == null)
            {
                throw new ArgumentNullException(nameof(statement));
            }

            string type = statement.Parameters.Count > 0 ? statement.Parameters[0].Value.ToLower() : null;
            string printImage = statement.Name + ":" + statement.Parameters;
            if (type != null && SupportedPrintTypes.Contains(type))
            {
                foreach (ISimulationWithEvents simulation in FilterSimulations(context.Result.Simulations, type))
                {
                    string firstColumnName = GetFirstDimensionLabel(simulation);
                    CreatePrint(printImage, statement.Parameters.Skip(1), context, simulation, firstColumnName, true);
                }
            }
            else
            {
                foreach (ISimulationWithEvents simulation in context.Result.Simulations)
                {
                    string firstColumnName = GetFirstDimensionLabel(simulation);
                    CreatePrint(printImage, statement.Parameters, context, simulation, firstColumnName, false);
                }
            }
        }

        private static void CreateRowInPrint(ISimulationWithEvents simulation, List<Export> exports, Print print)
        {
            var row = new Row(print.Rows.Count);

            double x = 0;

            if (simulation is Transient t)
            {
                x = t.Time;
            }

            if (simulation is AC a)
            {
                x = a.Frequency;
            }

            if (simulation is DC d)
            {
                x = d.GetCurrentSweepValue().Last();
            }

            if (!(simulation is OP))
            {
                row.Columns.Add(x);
            }

            for (var i = 0; i < exports.Count; i++)
            {
                try
                {
                    double val = exports[i].Extract();
                    row.Columns.Add(val);
                }
                catch (Exception)
                {
                    row.Columns.Add(double.NaN);
                }
            }

            print.Rows.Add(row);
        }

        private IEnumerable<ISimulationWithEvents> FilterSimulations(IEnumerable<ISimulationWithEvents> simulations, string type)
        {
            var typeLowered = type.ToLower();

            foreach (var simulation in simulations)
            {
                if ((simulation is DC && typeLowered == "dc")
                    || (simulation is Transient && typeLowered == "tran")
                    || (simulation is AC && typeLowered == "ac")
                    || (simulation is OP && typeLowered == "op"))
                {
                    yield return simulation;
                }
            }
        }

        private void CreatePrint(string printImage, ParameterCollection parameters, IReadingContext context, ISimulationWithEvents simulation, string firstColumnName, bool filterSpecified)
        {
            var exports = GenerateExports(parameters, simulation, context);

            Print CreateTable()
            {
                var table = new Print(simulation.Name);
                if (!string.IsNullOrEmpty(firstColumnName))
                {
                    table.ColumnNames.Add(firstColumnName);
                }

                foreach (var export in exports)
                {
                    table.ColumnNames.Add(export.Name);
                }

                return table;
            }

            // A completed table belongs to the result history, including its filtered headers.
            Print current = null;
            simulation.EventBeforeExecute += (_, _) => current = null;
            simulation.EventExportData += (_, _) => CreateRowInPrint(simulation, exports, current ??= CreateTable());
            simulation.EventAfterExecute += (_, _) =>
            {
                var completed = current ?? CreateTable();
                current = null;
                AddPrintToResultIfValid(printImage, context, completed, simulation, filterSpecified);
            };
        }

        private void AddPrintToResultIfValid(string printImage, IReadingContext context, Print print, ISimulationWithEvents simulation, bool filterSpecified)
        {
            if (!filterSpecified)
            {
                RemoveNaNColumns(print);

                if (print.Rows.Count == 0 || print.Rows[0].Columns.Count == (simulation is OP ? 0 : 1))
                {
                    lock (context.Result.ValidationResult)
                    {
                        context.Result.ValidationResult.AddError(ValidationEntrySource.Reader, $"{printImage} is not valid for: {simulation.Name}");
                    }

                    return;
                }
            }

            lock (context.Result.Prints)
            {
                context.Result.Prints.Add(print);
            }
        }

        private void RemoveNaNColumns(Print print)
        {
            for (var columnIndex = print.ColumnNames.Count - 1; columnIndex >= 0; columnIndex--)
            {
                if (print.Rows.All(row => double.IsNaN(row.Columns[columnIndex])))
                {
                    foreach (var row in print.Rows)
                    {
                        row.Columns.RemoveAt(columnIndex);
                    }

                    print.ColumnNames.RemoveAt(columnIndex);
                }
            }
        }
    }
}
