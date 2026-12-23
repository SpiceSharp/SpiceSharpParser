using SpiceSharp.Simulations;
using SpiceSharp.Simulations.IntegrationMethods;
using SpiceSharpParser.Common;
using SpiceSharpParser.Common.Validation;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Context;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Mappings;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Exporters;
using SpiceSharpParser.Models.Netlist.Spice.Objects;
using SpiceSharpParser.Models.Netlist.Spice.Objects.Parameters;

namespace SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Simulations
{
    /// <summary>
    /// Reads .TRAN <see cref="Control"/> from SPICE netlist object model.
    /// </summary>
    public class TransientControl : SimulationControl
    {
        public TransientControl(IMapper<Exporter> mapper)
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
            CreateSimulations(statement, context, CreateTransientSimulation);
        }

        private ISimulationWithEvents CreateTransientSimulation(string name, Control statement, IReadingContext context)
        {
            if (statement.Parameters.Count == 0)
            {
                context.Result.ValidationResult.AddError(ValidationEntrySource.Reader, ".TRAN control - Step expected", statement.LineInfo);
                return null;
            }

            bool useIc = false;
            var clonedParameters = (ParameterCollection)statement.Parameters.Clone();

            if (context.ReaderSettings.Compatibility.IsLTspice)
            {
                if (!ApplyLtspiceModifiers(clonedParameters, statement, context, ref useIc))
                {
                    return null;
                }
            }
            else
            {
                var lastParameter = clonedParameters[clonedParameters.Count - 1];
                if (lastParameter is WordParameter w && w.Value.ToLower() == "uic")
                {
                    useIc = true;
                    clonedParameters.RemoveAt(clonedParameters.Count - 1);
                }

                if (statement.Parameters.Count == 1)
                {
                    context.Result.ValidationResult.AddError(ValidationEntrySource.Reader, ".TRAN control - Maximum time expected", statement.LineInfo);
                    return null;
                }
            }

            TransientWithEvents tran;

            double? maxStep = null;
            double? step;
            double? final;
            double? start = null;
            var evaluator = SimulationStatement.GetEvaluator(statement, context);

            switch (clonedParameters.Count)
            {
                case 1:
                    if (!context.ReaderSettings.Compatibility.IsLTspice)
                    {
                        context.Result.ValidationResult.AddError(ValidationEntrySource.Reader, ".TRAN control - Maximum time expected", statement.LineInfo);
                        return null;
                    }

                    final = evaluator.EvaluateDouble(clonedParameters[0].Value);
                    step = final / 50.0;
                    maxStep = step;
                    break;
                case 2:
                    step = evaluator.EvaluateDouble(clonedParameters[0].Value);
                    final = evaluator.EvaluateDouble(clonedParameters[1].Value);
                    break;
                case 3:
                    step = evaluator.EvaluateDouble(clonedParameters[0].Value);
                    final = evaluator.EvaluateDouble(clonedParameters[1].Value);
                    maxStep = evaluator.EvaluateDouble(clonedParameters[2].Value);
                    break;
                case 4:
                    step = evaluator.EvaluateDouble(clonedParameters[0].Value);
                    final = evaluator.EvaluateDouble(clonedParameters[1].Value);
                    start = evaluator.EvaluateDouble(clonedParameters[2].Value);
                    maxStep = evaluator.EvaluateDouble(clonedParameters[3].Value);
                    break;
                default:
                    context.Result.ValidationResult.AddError(ValidationEntrySource.Reader, ".TRAN control - Too many parameters for .TRAN", statement.LineInfo);
                    return null;
            }

            var factory = context.SimulationConfiguration.TimeParametersFactory;

            if (factory != null)
            {
                var config = context.SimulationConfiguration.TransientConfiguration;
                config.Step = step;
                config.Final = final;
                config.MaxStep = maxStep;
                config.Start = start;
                config.UseIc = useIc;
                tran = new TransientWithEvents(name, factory(config));
            }
            else
            {
                if (clonedParameters.Count == 1)
                {
                    tran = new TransientWithEvents(name, step.Value, final.Value, maxStep ?? step.Value);
                }
                else if (clonedParameters.Count == 2)
                {
                    tran = new TransientWithEvents(name, step.Value, final.Value);
                }
                else
                {
                    if (clonedParameters.Count == 3)
                    {
                        tran = new TransientWithEvents(name, step.Value, final.Value, maxStep ?? step.Value);
                    }
                    else
                    {
                        tran = new TransientWithEvents(
                            name,
                            new Trapezoidal()
                            {
                                StartTime = start ?? 0.0,
                                StopTime = final.Value,
                                MaxStep = maxStep ?? step.Value,
                                InitialStep = step.Value,
                            });
                    }
                }
            }

            tran.TimeParameters.UseIc = useIc;
            if (context.SimulationConfiguration.TransientConfiguration.TranMaxIterations.HasValue)
            {
                tran.TimeParameters.TransientMaxIterations = context.SimulationConfiguration.TransientConfiguration.TranMaxIterations.Value;
            }

            ConfigureCommonSettings(tran, context);
            tran.EventBeforeSetup += (_, _) =>
            {
                IIntegrationMethod method = null;
                var stateful = (IStateful<IIntegrationMethod>)tran;
                context.EvaluationContext.GetSimulationContext(tran).SetParameter(
                    "TIME",
                    () =>
                    {
                        method ??= stateful.State;
                        return method?.Time ?? 0.0;
                    });
            };
            context.Result.Simulations.Add(tran);

            return tran;
        }

        private static bool ApplyLtspiceModifiers(ParameterCollection parameters, Control statement, IReadingContext context, ref bool useIc)
        {
            for (var i = parameters.Count - 1; i >= 0; i--)
            {
                if (parameters[i] is WordParameter word)
                {
                    var value = word.Value.ToLower();

                    if (value == "uic")
                    {
                        useIc = true;
                        parameters.RemoveAt(i);
                        continue;
                    }

                    if (value == "startup" || value == "steady" || value == "nodiscard" || value == "step")
                    {
                        context.Result.ValidationResult.AddError(
                            ValidationEntrySource.Reader,
                            $"Unsupported LTspice .TRAN modifier '{word.Value}'.",
                            statement.LineInfo);
                        return false;
                    }
                }

                if (parameters[i] is AssignmentParameter assignment && assignment.Name.ToLower() == "step")
                {
                    context.Result.ValidationResult.AddError(
                        ValidationEntrySource.Reader,
                        $"Unsupported LTspice .TRAN modifier '{assignment.Name}'.",
                        statement.LineInfo);
                    return false;
                }
            }

            return true;
        }
    }
}
