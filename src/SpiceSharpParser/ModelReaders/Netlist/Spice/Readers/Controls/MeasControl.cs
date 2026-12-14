using System;
using System.Collections.Generic;
using System.Linq;
using SpiceSharp.Simulations;
using SpiceSharpParser.Common;
using SpiceSharpParser.Common.Evaluation;
using SpiceSharpParser.Common.Validation;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Context;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Mappings;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Common;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Exporters;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Measurements;
using SpiceSharpParser.Models.Netlist.Spice.Objects;
using SpiceSharpParser.Models.Netlist.Spice.Objects.Parameters;

namespace SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls
{
    /// <summary>
    /// Reads .MEAS/.MEASURE <see cref="Control"/> from SPICE netlist object model.
    /// </summary>
    public class MeasControl : ExportControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MeasControl"/> class.
        /// </summary>
        /// <param name="mapper">The exporter mapper.</param>
        /// <param name="exportFactory">The export factory.</param>
        public MeasControl(IMapper<Exporter> mapper, IExportFactory exportFactory)
            : base(mapper, exportFactory)
        {
        }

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

            if (statement.Parameters.Count < 3)
            {
                context.Result.ValidationResult.AddError(
                    ValidationEntrySource.Reader,
                    ".MEAS statement requires at least analysis type, measurement name, and measurement specification");
                return;
            }

            var template = ParseDefinition(statement, context);
            if (template == null)
            {
                return;
            }

            // Keep read-time evaluation for fixed measurements. Sweeps bind their parameters during setup.
            bool stepped = context.SimulationConfiguration.ParameterSweeps.Count > 0
                || context.SimulationConfiguration.TemperaturesInKelvins.Count > 0;
            if (!stepped)
            {
                template.EvaluateQualifiers(context.Evaluator);
            }

            foreach (var simulation in FilterSimulations(context.Result.Simulations, template.AnalysisType))
            {
                SetupMeasurement(stepped ? template.Copy() : template, simulation, context, stepped);
            }
        }

        private IEnumerable<ISimulationWithEvents> FilterSimulations(IEnumerable<ISimulationWithEvents> simulations, string type)
        {
            var typeLowered = type.ToLower();
            bool matched = false;

            foreach (var simulation in simulations)
            {
                if ((simulation is DC && typeLowered == "dc")
                    || (simulation is Transient && typeLowered == "tran")
                    || (simulation is AC && typeLowered == "ac")
                    || (simulation is OP && typeLowered == "op")
                    || (simulation is Noise && typeLowered == "noise"))
                {
                    matched = true;
                    yield return simulation;
                }
            }

            if (!matched && typeLowered != "dc" && typeLowered != "tran" && typeLowered != "ac" && typeLowered != "op" && typeLowered != "noise")
            {
                // Unknown analysis type — likely a typo
                yield break;
            }
        }

        private void SetupMeasurement(MeasurementTemplate definition, ISimulationWithEvents simulation, IReadingContext context, bool stepped)
        {
            // Create exports for the signal(s) being measured
            Export primaryExport = null;
            Export findExport = null;

            if (definition.Type == MeasType.Param)
            {
                // PARAM measurements don't need exports - computed from other measurements
                simulation.EventAfterExecute += (_, __) =>
                {
                    ComputeParamMeasurement(definition, simulation, context);
                };
                return;
            }

            // Determine which signal parameter to use for the primary data collection
            Parameter signalParam = GetPrimarySignalParameter(definition);

            if (signalParam != null)
            {
                primaryExport = GenerateExport(signalParam, context, simulation);
            }

            if (definition.Type == MeasType.FindWhen && definition.FindSignal != null)
            {
                findExport = GenerateExport(definition.FindSignal, context, simulation);
            }

            // For DERIV with WHEN, collect the derivative signal separately
            if (definition.Type == MeasType.Deriv && definition.WhenSignal != null && definition.Signal != null)
            {
                findExport = GenerateExport(definition.Signal, context, simulation);
            }

            // For TRIG/TARG, we might need separate exports for trigger and target signals
            Export trigExport = null;
            Export targExport = null;

            if (definition.Type == MeasType.TrigTarg)
            {
                if (definition.TrigSignal != null)
                {
                    trigExport = GenerateExport(definition.TrigSignal, context, simulation);
                }

                if (definition.TargSignal != null && definition.TargSignal != definition.TrigSignal)
                {
                    targExport = GenerateExport(definition.TargSignal, context, simulation);
                }
                else
                {
                    targExport = trigExport;
                }
            }

            Func<MeasurementResult> compute;
            if (definition.Type == MeasType.TrigTarg)
            {
                var trigData = new List<(double X, double Y)>();
                var targData = new List<(double X, double Y)>();

                simulation.EventExportData += (_, __) =>
                {
                    double x = GetIndependentVariable(simulation);
                    if (trigExport != null)
                    {
                        try { trigData.Add((x, trigExport.Extract())); }
                        catch { trigData.Add((x, double.NaN)); }
                    }

                    if (targExport != null && targExport != trigExport)
                    {
                        try { targData.Add((x, targExport.Extract())); }
                        catch { targData.Add((x, double.NaN)); }
                    }
                };

                compute = () =>
                {
                    var data = trigExport == targExport ? trigData : targData;

                    double? trigX = MeasurementEvaluator.FindCrossing(
                        trigData, definition.TrigVal, definition.TrigEdge, definition.TrigEdgeNumber, definition.TrigTd, null, null);
                    double? targX = MeasurementEvaluator.FindCrossing(
                        data, definition.TargVal, definition.TargEdge, definition.TargEdgeNumber, definition.TargTd, null, null);

                    bool found = trigX.HasValue && targX.HasValue;
                    double delay = found ? targX.Value - trigX.Value : double.NaN;
                    return new MeasurementResult(definition.Name, delay, found, "TRIG_TARG", simulation.Name);
                };
            }
            else
            {
                var evaluator = new MeasurementEvaluator(definition);
                simulation.EventExportData += (_, __) =>
                {
                    double x = GetIndependentVariable(simulation);

                    if (primaryExport != null)
                    {
                        try { evaluator.CollectDataPoint(x, primaryExport.Extract()); }
                        catch { evaluator.CollectDataPoint(x, double.NaN); }
                    }

                    if (findExport != null)
                    {
                        try { evaluator.CollectFindDataPoint(x, findExport.Extract()); }
                        catch { evaluator.CollectFindDataPoint(x, double.NaN); }
                    }
                };

                compute = () => evaluator.ComputeResult(simulation.Name);
            }

            simulation.EventAfterExecute += (_, _) =>
            {
                // Collection uses only the signals. Resolve qualifiers when consuming this run's samples.
                if (stepped)
                {
                    try
                    {
                        var evaluator = context.EvaluationContext.GetSimulationContext(simulation).Evaluator;
                        definition.EvaluateQualifiers(evaluator);
                    }
                    catch (SpiceSharpParserException ex)
                    {
                        ReportEvaluationFailure(context, definition, simulation.Name, ex);
                        return;
                    }
                }

                AddMeasurementResult(context, compute());
            };
        }

        private static Parameter GetPrimarySignalParameter(MeasurementDefinition definition)
        {
            switch (definition.Type)
            {
                case MeasType.When:
                    return definition.WhenSignal;
                case MeasType.FindWhen:
                    return definition.WhenSignal;
                case MeasType.FindAt:
                    return definition.FindSignal;
                case MeasType.Min:
                case MeasType.Max:
                case MeasType.Avg:
                case MeasType.Rms:
                case MeasType.Pp:
                case MeasType.Integ:
                    return definition.Signal;
                case MeasType.Deriv:
                    // If DERIV has a WHEN condition, the primary signal is the WHEN signal
                    // and we collect the derivative signal separately via findExport
                    if (definition.WhenSignal != null)
                    {
                        return definition.WhenSignal;
                    }

                    return definition.Signal;
                default:
                    return null;
            }
        }

        private static double GetIndependentVariable(ISimulationWithEvents simulation)
        {
            if (simulation is Transient t)
            {
                return t.Time;
            }

            if (simulation is AC a)
            {
                return a.Frequency;
            }

            if (simulation is DC d)
            {
                var sweepValues = d.GetCurrentSweepValue();
                if (sweepValues != null && sweepValues.Any())
                {
                    return sweepValues.Last();
                }

                return 0;
            }

            return 0;
        }

        private static void AddMeasurementResult(IReadingContext context, MeasurementResult result)
        {
            context.Result.Measurements.AddOrUpdate(
                result.Name,
                _ => new List<MeasurementResult> { result },
                (_, list) =>
                {
                    lock (list)
                    {
                        list.Add(result);
                    }

                    return list;
                });
        }

        private static void ComputeParamMeasurement(MeasurementDefinition definition, ISimulationWithEvents simulation, IReadingContext context)
        {
            string simulationName = simulation.Name;
            try
            {
                // Earlier results are local to this PARAM expression and must not overwrite circuit parameters.
                var simContext = context.EvaluationContext.GetSimulationContext(simulation);
                var local = simContext.CreateChildContext(string.Empty, false);
                local.CircuitContext = simContext.CircuitContext;
                foreach (var kvp in context.Result.Measurements)
                {
                    var results = kvp.Value;

                    // Find the latest result for this simulation name
                    MeasurementResult matchingResult = null;
                    lock (results)
                    {
                        matchingResult = results.LastOrDefault(r => r.SimulationName == simulationName);
                    }

                    if (matchingResult != null && matchingResult.Success)
                    {
                        local.SetParameter(kvp.Key, matchingResult.Value);
                    }
                }

                double value = local.Evaluator.EvaluateDouble(definition.ParamExpression);
                var result = new MeasurementResult(definition.Name, value, true, "PARAM", simulationName);
                AddMeasurementResult(context, result);
            }
            catch (Exception ex)
            {
                ReportEvaluationFailure(context, definition, simulationName, ex);
            }
        }

        private static void ReportEvaluationFailure(IReadingContext context, MeasurementDefinition definition, string simulationName, Exception error)
        {
            string type = definition.Type switch
            {
                MeasType.FindAt => "FIND_AT",
                MeasType.FindWhen => "FIND_WHEN",
                MeasType.TrigTarg => "TRIG_TARG",
                _ => definition.Type.ToString().ToUpperInvariant(),
            };

            lock (context.Result.ValidationResult)
            {
                context.Result.ValidationResult.AddError(
                    ValidationEntrySource.Reader,
                    $".MEAS {type} '{definition.Name}': Expression evaluation failed in {simulationName} — {error.Message}");
            }

            AddMeasurementResult(context, new MeasurementResult(definition.Name, double.NaN, false, type, simulationName));
        }

        // Signals are needed to create exports at read time. Keep the numeric expressions
        // until the simulation has its own parameter values.
        private sealed class MeasurementTemplate : MeasurementDefinition
        {
            public string AtExpression { get; set; }
            public string FromExpression { get; set; }
            public string ToExpression { get; set; }
            public string WhenValExpression { get; set; }
            public string WhenEdgeNumberExpression { get; set; }
            public string WhenTdExpression { get; set; }
            public string TrigValExpression { get; set; }
            public string TrigEdgeNumberExpression { get; set; }
            public string TrigTdExpression { get; set; }
            public string TargValExpression { get; set; }
            public string TargEdgeNumberExpression { get; set; }
            public string TargTdExpression { get; set; }

            // Only scalar qualifiers change per run. Signal parameters are read-only and can be shared.
            public MeasurementTemplate Copy() => (MeasurementTemplate)MemberwiseClone();

            public void EvaluateQualifiers(IEvaluator evaluator)
            {
                double? Evaluate(string expression) => expression == null ? null : evaluator.EvaluateDouble(expression);

                int EdgeNumber(string expression)
                {
                    if (string.Equals(expression, "LAST", StringComparison.OrdinalIgnoreCase))
                    {
                        return EdgeConstants.Last;
                    }

                    return Math.Max(1, (int)(Evaluate(expression) ?? 1));
                }

                At = Evaluate(AtExpression);
                From = Evaluate(FromExpression);
                To = Evaluate(ToExpression);
                WhenVal = Evaluate(WhenValExpression) ?? 0;
                WhenEdgeNumber = EdgeNumber(WhenEdgeNumberExpression);
                WhenTd = Evaluate(WhenTdExpression);
                TrigVal = Evaluate(TrigValExpression) ?? 0;
                TrigEdgeNumber = EdgeNumber(TrigEdgeNumberExpression);
                TrigTd = Evaluate(TrigTdExpression);
                TargVal = Evaluate(TargValExpression) ?? 0;
                TargEdgeNumber = EdgeNumber(TargEdgeNumberExpression);
                TargTd = Evaluate(TargTdExpression);
            }
        }

        private MeasurementTemplate ParseDefinition(Control statement, IReadingContext context)
        {
            // Syntax: .MEAS <analysis_type> <name> <measurement_spec>
            // Parameters[0] = analysis type (TRAN, AC, DC, OP, NOISE)
            // Parameters[1] = measurement name
            // Parameters[2..] = measurement specification

            string analysisType = statement.Parameters[0].Value.ToUpper();
            string measName = statement.Parameters[1].Value;

            var definition = new MeasurementTemplate
            {
                Name = measName,
                AnalysisType = analysisType,
            };

            // Parse the measurement specification starting at parameter index 2
            var specParams = new List<Parameter>();
            for (int i = 2; i < statement.Parameters.Count; i++)
            {
                specParams.Add(statement.Parameters[i]);
            }

            if (specParams.Count == 0)
            {
                return null;
            }

            // Detect keyword: for AssignmentParameter like PARAM='expr', the Name is the keyword
            string keyword;
            if (specParams[0] is AssignmentParameter assignParam)
            {
                keyword = assignParam.Name.ToUpper();
            }
            else
            {
                keyword = specParams[0].Value.ToUpper();
            }

            switch (keyword)
            {
                case "TRIG":
                    return ParseTrigTarg(definition, specParams, context);
                case "WHEN":
                    return ParseWhen(definition, specParams);
                case "FIND":
                    return ParseFindWhen(definition, specParams, context);
                case "MIN":
                    return ParseStatistical(definition, MeasType.Min, specParams, context);
                case "MAX":
                    return ParseStatistical(definition, MeasType.Max, specParams, context);
                case "AVG":
                    return ParseStatistical(definition, MeasType.Avg, specParams, context);
                case "RMS":
                    return ParseStatistical(definition, MeasType.Rms, specParams, context);
                case "PP":
                    return ParseStatistical(definition, MeasType.Pp, specParams, context);
                case "INTEG":
                    return ParseStatistical(definition, MeasType.Integ, specParams, context);
                case "DERIV":
                    return ParseDeriv(definition, specParams, context);
                case "PARAM":
                    return ParseParam(definition, specParams);
                default:
                    context.Result.ValidationResult.AddError(
                        ValidationEntrySource.Reader,
                        $".MEAS: Unrecognized measurement type '{keyword}'");
                    return null;
            }
        }

        private MeasurementTemplate ParseTrigTarg(MeasurementTemplate definition, List<Parameter> specParams, IReadingContext context)
        {
            // .MEAS TRAN name TRIG <signal> VAL=<v> [RISE|FALL|CROSS=<n>] [TD=<t>]
            //                  TARG <signal> VAL=<v> [RISE|FALL|CROSS=<n>] [TD=<t>]
            definition.Type = MeasType.TrigTarg;

            int targIndex = -1;
            for (int i = 1; i < specParams.Count; i++)
            {
                if (specParams[i].Value.ToUpper() == "TARG")
                {
                    targIndex = i;
                    break;
                }
            }

            if (targIndex < 0)
            {
                context.Result.ValidationResult.AddError(
                    ValidationEntrySource.Reader,
                    ".MEAS TRIG/TARG: Missing TARG keyword");
                return null;
            }

            // Parse trigger section: TRIG <signal> [VAL=<v>] [RISE|FALL|CROSS=<n>] [TD=<t>]
            var trigParams = specParams.GetRange(1, targIndex - 1);
            ParseThresholdSection(trigParams, out Parameter trigSignal, out string trigVal, out EdgeType trigEdge, out string trigEdgeNum, out string trigTd);

            definition.TrigSignal = trigSignal;
            definition.TrigValExpression = trigVal;
            definition.TrigEdge = trigEdge;
            definition.TrigEdgeNumberExpression = trigEdgeNum;
            definition.TrigTdExpression = trigTd;

            // Parse target section: TARG <signal> [VAL=<v>] [RISE|FALL|CROSS=<n>] [TD=<t>]
            var targParams = specParams.GetRange(targIndex + 1, specParams.Count - targIndex - 1);
            ParseThresholdSection(targParams, out Parameter targSignal, out string targVal, out EdgeType targEdge, out string targEdgeNum, out string targTd);

            definition.TargSignal = targSignal;
            definition.TargValExpression = targVal;
            definition.TargEdge = targEdge;
            definition.TargEdgeNumberExpression = targEdgeNum;
            definition.TargTdExpression = targTd;

            return definition;
        }

        private void ParseThresholdSection(
            List<Parameter> parameters,
            out Parameter signal,
            out string val,
            out EdgeType edge,
            out string edgeNumber,
            out string td)
        {
            signal = null;
            val = null;
            edge = EdgeType.Cross;
            edgeNumber = null;
            td = null;

            foreach (var param in parameters)
            {
                if (param is AssignmentParameter ap)
                {
                    switch (ap.Name.ToUpper())
                    {
                        case "VAL":
                            val = ap.Value;
                            break;
                        case "RISE":
                            edge = EdgeType.Rise;
                            edgeNumber = ap.Value;
                            break;
                        case "FALL":
                            edge = EdgeType.Fall;
                            edgeNumber = ap.Value;
                            break;
                        case "CROSS":
                            edge = EdgeType.Cross;
                            edgeNumber = ap.Value;
                            break;
                        case "TD":
                            td = ap.Value;
                            break;
                    }
                }
                else if (param is BracketParameter || param is ReferenceParameter)
                {
                    signal = param;
                }
                else if (signal == null)
                {
                    signal = param;
                }
            }
        }

        private MeasurementTemplate ParseWhen(MeasurementTemplate definition, List<Parameter> specParams)
        {
            // .MEAS TRAN name WHEN V(out)=0.5 [RISE|FALL|CROSS=<n>]
            // .MEAS TRAN name WHEN V(out) VAL=0.5 [RISE|FALL|CROSS=<n>]
            definition.Type = MeasType.When;

            ParseWhenCondition(specParams, 1, definition);

            return definition;
        }

        private MeasurementTemplate ParseFindWhen(MeasurementTemplate definition, List<Parameter> specParams, IReadingContext context)
        {
            // .MEAS TRAN name FIND V(out) WHEN V(in)=0.5 [RISE|FALL|CROSS=<n>]
            // .MEAS TRAN name FIND V(out) AT=5m

            // Find the WHEN keyword or AT= parameter
            int whenIndex = -1;
            int atIndex = -1;
            for (int i = 1; i < specParams.Count; i++)
            {
                if (specParams[i].Value.ToUpper() == "WHEN")
                {
                    whenIndex = i;
                    break;
                }

                if (specParams[i] is AssignmentParameter ap && ap.Name.ToUpper() == "AT")
                {
                    atIndex = i;
                    break;
                }
            }

            if (whenIndex < 0 && atIndex < 0)
            {
                context.Result.ValidationResult.AddError(
                    ValidationEntrySource.Reader,
                    ".MEAS FIND: Missing WHEN or AT= keyword");
                return null;
            }

            int signalEnd = whenIndex >= 0 ? whenIndex : atIndex;

            // The FIND signal is between FIND keyword and WHEN/AT keyword
            for (int i = 1; i < signalEnd; i++)
            {
                if (specParams[i] is BracketParameter || specParams[i] is ReferenceParameter)
                {
                    definition.FindSignal = specParams[i];
                    break;
                }
                else if (definition.FindSignal == null)
                {
                    definition.FindSignal = specParams[i];
                }
            }

            if (definition.FindSignal == null)
            {
                context.Result.ValidationResult.AddError(
                    ValidationEntrySource.Reader,
                    ".MEAS FIND: Missing signal after FIND keyword");
                return null;
            }

            if (atIndex >= 0)
            {
                // FIND ... AT= form
                definition.Type = MeasType.FindAt;
                var atParam = (AssignmentParameter)specParams[atIndex];
                definition.AtExpression = atParam.Value;
            }
            else
            {
                // FIND ... WHEN form
                definition.Type = MeasType.FindWhen;
                var whenParams = specParams.GetRange(whenIndex, specParams.Count - whenIndex);
                ParseWhenCondition(whenParams, 1, definition);
            }

            return definition;
        }

        private void ParseWhenCondition(List<Parameter> specParams, int startIndex, MeasurementTemplate definition)
        {
            if (startIndex >= specParams.Count)
            {
                return;
            }

            var param = specParams[startIndex];

            // Combined syntax: WHEN V(out)=0.5 — parsed as AssignmentParameter
            if (param is AssignmentParameter ap)
            {
                // AssignmentParameter: Name = "V", Arguments = ["out"], Values = ["0.5"]
                if (ap.HasFunctionSyntax || (ap.Arguments != null && ap.Arguments.Count > 0))
                {
                    // Reconstruct signal as a BracketParameter for export generation
                    var signalParams = new ParameterCollection(new List<Parameter>());
                    if (ap.Arguments != null)
                    {
                        foreach (var arg in ap.Arguments)
                        {
                            signalParams.Add(new WordParameter(arg, null));
                        }
                    }

                    definition.WhenSignal = new BracketParameter(ap.Name, signalParams, null);
                }
                else
                {
                    // Simple assignment: just treat name as signal name
                    definition.WhenSignal = new WordParameter(ap.Name, null);
                }

                definition.WhenValExpression = ap.Value;
            }
            else if (param is BracketParameter bp)
            {
                // Separate syntax: WHEN V(out) VAL=0.5 CROSS=1
                definition.WhenSignal = bp;
            }
            else
            {
                // Fallback: treat as word parameter for signal name
                definition.WhenSignal = param;
            }

            // Parse edge/window qualifiers
            for (int i = startIndex + 1; i < specParams.Count; i++)
            {
                if (specParams[i] is AssignmentParameter edgeAp)
                {
                    switch (edgeAp.Name.ToUpper())
                    {
                        case "VAL":
                            definition.WhenValExpression = edgeAp.Value;
                            break;
                        case "RISE":
                            definition.WhenEdge = EdgeType.Rise;
                            definition.WhenEdgeNumberExpression = edgeAp.Value;
                            break;
                        case "FALL":
                            definition.WhenEdge = EdgeType.Fall;
                            definition.WhenEdgeNumberExpression = edgeAp.Value;
                            break;
                        case "CROSS":
                            definition.WhenEdge = EdgeType.Cross;
                            definition.WhenEdgeNumberExpression = edgeAp.Value;
                            break;
                        case "TD":
                            definition.WhenTdExpression = edgeAp.Value;
                            break;
                        case "FROM":
                            definition.FromExpression = edgeAp.Value;
                            break;
                        case "TO":
                            definition.ToExpression = edgeAp.Value;
                            break;
                    }
                }
            }
        }

        private MeasurementTemplate ParseStatistical(MeasurementTemplate definition, MeasType type, List<Parameter> specParams, IReadingContext context)
        {
            // .MEAS TRAN name MAX V(out) [FROM=<t1>] [TO=<t2>]
            definition.Type = type;

            // Signal is the first non-keyword parameter
            for (int i = 1; i < specParams.Count; i++)
            {
                var param = specParams[i];
                if (param is AssignmentParameter ap)
                {
                    switch (ap.Name.ToUpper())
                    {
                        case "FROM":
                            definition.FromExpression = ap.Value;
                            break;
                        case "TO":
                            definition.ToExpression = ap.Value;
                            break;
                    }
                }
                else if (definition.Signal == null)
                {
                    definition.Signal = param;
                }
            }

            if (definition.Signal == null)
            {
                context.Result.ValidationResult.AddError(
                    ValidationEntrySource.Reader,
                    $".MEAS {type}: Missing signal parameter");
                return null;
            }

            return definition;
        }

        private MeasurementTemplate ParseDeriv(MeasurementTemplate definition, List<Parameter> specParams, IReadingContext context)
        {
            // .MEAS TRAN name DERIV V(out) AT=<t>
            // .MEAS TRAN name DERIV V(out) WHEN V(in)=0.5
            definition.Type = MeasType.Deriv;

            // Check for WHEN keyword
            int whenIndex = -1;
            for (int i = 1; i < specParams.Count; i++)
            {
                if (specParams[i].Value.ToUpper() == "WHEN")
                {
                    whenIndex = i;
                    break;
                }
            }

            int parseEnd = whenIndex >= 0 ? whenIndex : specParams.Count;

            for (int i = 1; i < parseEnd; i++)
            {
                var param = specParams[i];
                if (param is AssignmentParameter ap)
                {
                    switch (ap.Name.ToUpper())
                    {
                        case "AT":
                            definition.AtExpression = ap.Value;
                            break;
                        case "FROM":
                            definition.FromExpression = ap.Value;
                            break;
                        case "TO":
                            definition.ToExpression = ap.Value;
                            break;
                    }
                }
                else if (definition.Signal == null)
                {
                    definition.Signal = param;
                }
            }

            if (definition.Signal == null)
            {
                context.Result.ValidationResult.AddError(
                    ValidationEntrySource.Reader,
                    ".MEAS DERIV: Missing signal parameter");
                return null;
            }

            if (whenIndex >= 0)
            {
                // DERIV ... WHEN form: find crossing point, then compute derivative there
                var whenParams = specParams.GetRange(whenIndex, specParams.Count - whenIndex);
                ParseWhenCondition(whenParams, 1, definition);
            }
            else if (definition.AtExpression == null)
            {
                context.Result.ValidationResult.AddError(
                    ValidationEntrySource.Reader,
                    ".MEAS DERIV: Missing required AT= or WHEN parameter");
                return null;
            }

            return definition;
        }

        private MeasurementTemplate ParseParam(MeasurementTemplate definition, List<Parameter> specParams)
        {
            // .MEAS TRAN name PARAM='expression' or PARAM {expression}
            definition.Type = MeasType.Param;

            // Case 1: PARAM='expr' parsed as AssignmentParameter — expression is in the Value
            if (specParams[0] is AssignmentParameter ap)
            {
                string expr = ap.Value;
                if (expr.StartsWith("'") && expr.EndsWith("'"))
                {
                    expr = expr.Substring(1, expr.Length - 2);
                }

                definition.ParamExpression = expr;
            }
            else if (specParams.Count > 1)
            {
                // Case 2: PARAM 'expression' — separate parameters
                string expr = specParams[1].Value;
                if (expr.StartsWith("'") && expr.EndsWith("'"))
                {
                    expr = expr.Substring(1, expr.Length - 2);
                }

                definition.ParamExpression = expr;
            }

            if (string.IsNullOrWhiteSpace(definition.ParamExpression))
            {
                return null;
            }

            return definition;
        }
    }
}
