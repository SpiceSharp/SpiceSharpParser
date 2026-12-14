using SpiceSharp.Simulations;
using SpiceSharpParser.Common;
using SpiceSharpParser.Common.Evaluation;
using SpiceSharpParser.Common.Mathematics;
using SpiceSharpParser.Common.Validation;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Context;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Mappings;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Exporters;
using SpiceSharpParser.Models.Netlist.Spice.Objects;

namespace SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Simulations
{
    /// <summary>
    /// Reads .DC <see cref="Control"/> from SPICE netlist object model.
    /// </summary>
    public class DCControl : SimulationControl
    {
        public DCControl(IMapper<Exporter> mapper)
            : base(mapper)
        {
        }

        /// <summary>
        /// Reads <see cref="Control"/> statement and modifies the context.
        /// </summary>
        /// <param name="statement">A statement to process.</param>
        /// <param name="context">A context to modify.</param>
        public override void Read(Control statement, IReadingContext context)
        {
            CreateSimulations(statement, context, CreateDCSimulation);
        }

        private ISimulationWithEvents CreateDCSimulation(string name, Control statement, IReadingContext context)
        {
            int count = statement.Parameters.Count / 4;
            switch (statement.Parameters.Count - (4 * count))
            {
                case 0:
                    if (statement.Parameters.Count == 0)
                    {
                        context.Result.ValidationResult.AddError(ValidationEntrySource.Reader, ".dc - Source Name expected", statement.LineInfo);
                        return null;
                    }

                    break;

                case 1:
                    context.Result.ValidationResult.AddError(ValidationEntrySource.Reader, ".dc - Start value expected", statement.LineInfo);
                    return null;

                case 2:
                    context.Result.ValidationResult.AddError(ValidationEntrySource.Reader, ".dc - Stop value expected", statement.LineInfo);
                    return null;

                case 3:
                    context.Result.ValidationResult.AddError(ValidationEntrySource.Reader, ".dc - Step value expected", statement.LineInfo);
                    return null;
            }

            var dc = new DcWithEvents(name);
            if (context.SimulationConfiguration.ParameterSweeps.Count == 0)
            {
                ConfigureSweeps(dc, statement, context.Evaluator);
            }
            else
            {
                // ParameterSweepUpdater binds each simulation's .STEP values during BeforeSetup.
                // Resolve the limits once per run, before DC enumerates any of its axes.
                dc.EventAfterSetup += (_, _) =>
                {
                    var evaluator = context.EvaluationContext.GetSimulationContext(dc).Evaluator;
                    ConfigureSweeps(dc, statement, evaluator);
                };
            }

            ConfigureCommonSettings(dc, context);
            ConfigureDcSettings(dc.DCParameters, context);

            context.Result.Simulations.Add(dc);

            return dc;
        }

        private static void ConfigureSweeps(DcWithEvents dc, Control statement, IEvaluator evaluator)
        {
            var sweeps = dc.DCParameters.Sweeps;
            sweeps.Clear();
            for (int i = 0; i < statement.Parameters.Count; i += 4)
            {
                var name = statement.Parameters.Get(i).Value;
                var start = evaluator.EvaluateDouble(statement.Parameters.Get(i + 1));
                var stop = evaluator.EvaluateDouble(statement.Parameters.Get(i + 2));
                var step = evaluator.EvaluateDouble(statement.Parameters.Get(i + 3));
                sweeps.Add(new ParameterSweep(name, DcSweep.CreatePoints(start, stop, step)));
            }
        }

        private void ConfigureDcSettings(DCParameters dCConfiguration, IReadingContext context)
        {
            if (context.SimulationConfiguration.SweepMaxIterations.HasValue)
            {
                dCConfiguration.SweepMaxIterations = context.SimulationConfiguration.SweepMaxIterations.Value;
            }
        }
    }
}
