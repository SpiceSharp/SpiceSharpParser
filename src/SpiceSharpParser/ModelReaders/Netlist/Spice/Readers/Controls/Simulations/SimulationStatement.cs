using System.Collections.Generic;
using SpiceSharpParser.Common.Evaluation;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Context;
using SpiceSharpParser.Models.Netlist.Spice.Objects;

namespace SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Simulations
{
    // Analysis arguments are evaluated before a simulation exists. Keep their bindings
    // separate from the shared netlist and the contexts used by runtime event handlers.
    internal sealed class SimulationStatement : Control
    {
        public SimulationStatement(Control statement, double? temperatureCelsius = null)
            : base(statement.Name, statement.Parameters, statement.LineInfo)
        {
            SourceChain = statement.SourceChain;
            TemperatureCelsius = temperatureCelsius;
        }

        private double? TemperatureCelsius { get; }

        public IReadOnlyList<KeyValuePair<Parameter, double>> SweepValues { get; set; }

        public static IEvaluator GetEvaluator(Control statement, IReadingContext context)
        {
            if (!(statement is SimulationStatement run))
            {
                return context.Evaluator;
            }

            var scope = context.EvaluationContext.CreateChildContext(string.Empty, false);
            if (run.TemperatureCelsius.HasValue)
            {
                scope.SetParameter("TEMP", run.TemperatureCelsius.Value);
            }

            if (run.SweepValues != null)
            {
                foreach (var parameter in run.SweepValues)
                {
                    scope.SetParameter(parameter.Key.Value, parameter.Value);
                }
            }

            return scope.Evaluator;
        }
    }
}
