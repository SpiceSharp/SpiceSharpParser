using System;
using System.Collections.Generic;
using System.Linq;
using SpiceSharp.Components;
using SpiceSharp.Entities;
using SpiceSharpParser.Common;
using SpiceSharpParser.Common.Validation;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Context;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Context.Models;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Custom;
using SpiceSharpParser.Models.Netlist.Spice.Objects;
using SpiceSharpParser.Models.Netlist.Spice.Objects.Parameters;
using Model = SpiceSharpParser.ModelReaders.Netlist.Spice.Context.Models.Model;

namespace SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.EntityGenerators.Components
{
    public class SwitchGenerator : ComponentGenerator
    {
        public override IEntity Generate(string componentIdentifier, string originalName, string type, ParameterCollection parameters, IReadingContext context)
        {
            switch (type.ToLower())
            {
                case "s": return GenerateVoltageSwitch(componentIdentifier, originalName, parameters, context);
                case "w": return GenerateCurrentSwitch(componentIdentifier, originalName, parameters, context);
            }

            return null;
        }

        /// <summary>
        /// Generates a voltage switch.
        /// </summary>
        /// <param name="name">Name of voltage switch to generate.</param>
        /// <param name="originalName">Original component name before reader scoping.</param>
        /// <param name="parameters">Parameters for voltage switch.</param>
        /// <param name="context">Reading context.</param>
        /// <returns>
        /// A new voltage switch.
        /// </returns>
        protected IEntity GenerateVoltageSwitch(string name, string originalName, ParameterCollection parameters, IReadingContext context)
        {
            if (parameters.Count < 5)
            {
                context.Result.ValidationResult.AddError(ValidationEntrySource.Reader, "Wrong parameter count for voltage switch", parameters.LineInfo);
                return null;
            }

            string modelName = parameters.Get(4).Value;
            var mParameter = parameters.FirstOrDefault(p => p is AssignmentParameter p1 && p1.Name.ToLower() == "m");

            var model = context.ModelsRegistry.FindModel(modelName);
            var externalParameters = parameters;
            var topologyOptions = ExtractLtspiceSwitchTopology(model, context);
            parameters = PrepareLtspiceSwitchParameters(
                name,
                originalName,
                parameters,
                topologyOptions,
                2);

            if (model.Entity is VSwitchModel)
            {
                BehavioralResistor resistor = new BehavioralResistor(name);
                Model resistorModel = model;
                context.CreateNodes(resistor, parameters.Take(BehavioralResistor.BehavioralResistorPinCount));
                var switchParameters = resistorModel.Parameters as VSwitchModelParameters;
                var control = $"v({parameters.Get(2)}, {parameters.Get(3)})";
                string GetResistanceExpression() => GetSwitchExpression(
                    control, switchParameters.OnVoltage, switchParameters.OffVoltage,
                    switchParameters.OnResistance, switchParameters.OffResistance, mParameter?.Value);

                resistor.Parameters.Expression = GetResistanceExpression();
                void SetResistanceParser(ISimulationWithEvents simulation)
                {
                    resistor.Parameters.ParseAction = (expression) =>
                    {
                        var parser = context.CreateExpressionResolver(simulation);
                        return parser.Resolve(expression);
                    };
                }

                SetResistanceParser(null);
                context.SimulationPreparations.ExecuteActionBeforeSetup(SetResistanceParser);
                context.SimulationPreparations.ExecuteActionAfterSetup(
                    (simulation) =>
                    {
                        if (context.ModelsRegistry is StochasticModelsRegistry stochasticModelsRegistry)
                        {
                            resistorModel = stochasticModelsRegistry.ProvideStochasticModel(name, simulation, model);

                            if (!context.FindObject(resistorModel.Name, out _))
                            {
                                stochasticModelsRegistry.RegisterModelInstance(resistorModel);
                            }
                        }

                        resistor.Parameters.Expression = GetResistanceExpression();
                        SetResistanceParser(simulation);
                    });
                return ApplyLtspiceSwitchTopology(name, externalParameters, context, topologyOptions, resistor);
            }

            VoltageSwitch vsw = new VoltageSwitch(name);
            context.CreateNodes(vsw, parameters);

            context.SimulationPreparations.ExecuteActionBeforeSetup((simulation) =>
            {
                context.ModelsRegistry.SetModel(
                    vsw,
                    null,
                    simulation,
                    parameters.Get(4),
                    $"Could not find model {parameters.Get(4)} for voltage switch {name}",
                    (model2) => { vsw.Model = model2.Name; },
                    context);
            });

            // Optional ON or OFF
            if (parameters.Count >= 6)
            {
                switch (parameters.Get(5).Value.ToLower())
                {
                    case "on":
                        vsw.SetParameter("on", true);
                        break;

                    case "off":
                        vsw.SetParameter("off", true);
                        break;
                }
            }

            if (mParameter != null)
            {
                context.SetParameter(vsw, "m", mParameter, true);
            }

            return ApplyLtspiceSwitchTopology(name, externalParameters, context, topologyOptions, vsw);
        }

        private static string GetSwitchExpression(
            string control, double on, double off, double rOn, double rOff, string multiplicity)
        {
            if (on == off)
            {
                var step = FormattableString.Invariant($"{control} >= {on} ? {rOn} : {rOff}");
                return BehavioralMultiplicity.Apply(step, multiplicity);
            }

            // The signed span maps OFF to -0.5 and ON to +0.5 in either direction.
            // Interpolate log resistance with a cubic whose slope is zero at both ends.
            var midpoint = (on + off) / 2.0;
            var position = FormattableString.Invariant($"(({control} - ({midpoint})) / ({on - off}))");
            var logOn = Math.Log(rOn);
            var logOff = Math.Log(rOff);
            var transition = FormattableString.Invariant(
                $"exp({(logOn + logOff) / 2.0} + ({logOn - logOff}) * (1.5 * {position} - 2 * pow({position}, 3)))");

            var onTest = on > off ? ">=" : "<=";
            var offTest = on > off ? "<=" : ">=";
            var resistance = FormattableString.Invariant(
                $"{control} {onTest} {on} ? {rOn} : ({control} {offTest} {off} ? {rOff} : {transition})");
            return BehavioralMultiplicity.Apply(resistance, multiplicity);
        }

        /// <summary>
        /// Generates a current switch.
        /// </summary>
        /// <param name="name">Name of current switch.</param>
        /// <param name="originalName">Original component name before reader scoping.</param>
        /// <param name="parameters">Parameters of current switch.</param>
        /// <param name="context">Reading context.</param>
        /// <returns>
        /// A new instance of current switch.
        /// </returns>
        private IEntity GenerateCurrentSwitch(string name, string originalName, ParameterCollection parameters, IReadingContext context)
        {
            if (parameters.Count < 4)
            {
                context.Result.ValidationResult.AddError(ValidationEntrySource.Reader, "Wrong parameter count for current switch", parameters.LineInfo);
                return null;
            }

            string modelName = parameters.Get(3).Value;
            var model = context.ModelsRegistry.FindModel(modelName);
            var mParameter = parameters.FirstOrDefault(p => p is AssignmentParameter p1 && p1.Name.ToLower() == "m");
            var externalParameters = parameters;
            var topologyOptions = ExtractLtspiceSwitchTopology(model, context);
            parameters = PrepareLtspiceSwitchParameters(
                name,
                originalName,
                parameters,
                topologyOptions,
                2);

            if (model.Entity is ISwitchModel)
            {
                BehavioralResistor resistor = new BehavioralResistor(name);
                Model resistorModel = model;
                context.CreateNodes(resistor, parameters.Take(2));
                var switchParameters = resistorModel.Parameters as ISwitchModelParameters;
                var control = $"i({parameters.Get(2)})";
                string GetResistanceExpression() => GetSwitchExpression(
                    control, switchParameters.OnCurrent, switchParameters.OffCurrent,
                    switchParameters.OnResistance, switchParameters.OffResistance, mParameter?.Value);

                resistor.Parameters.Expression = GetResistanceExpression();
                void SetResistanceParser(ISimulationWithEvents simulation)
                {
                    resistor.Parameters.ParseAction = (expression) =>
                    {
                        var parser = context.CreateExpressionResolver(simulation);
                        return parser.Resolve(expression);
                    };
                }

                SetResistanceParser(null);
                context.SimulationPreparations.ExecuteActionBeforeSetup(SetResistanceParser);
                context.SimulationPreparations.ExecuteActionAfterSetup(
                    (simulation) =>
                    {
                        if (context.ModelsRegistry is StochasticModelsRegistry stochasticModelsRegistry)
                        {
                            resistorModel = stochasticModelsRegistry.ProvideStochasticModel(name, simulation, model);

                            if (!context.FindObject(resistorModel.Name, out _))
                            {
                                stochasticModelsRegistry.RegisterModelInstance(resistorModel);
                            }
                        }

                        resistor.Parameters.Expression = GetResistanceExpression();
                        SetResistanceParser(simulation);
                    });
                return ApplyLtspiceSwitchTopology(name, externalParameters, context, topologyOptions, resistor);
            }

            CurrentSwitch csw = new CurrentSwitch(name);
            context.CreateNodes(csw, parameters);

            // Get the controlling voltage source
            if (parameters[2] is WordParameter || parameters[2] is IdentifierParameter)
            {
                csw.ControllingSource = context.NameGenerator.GenerateObjectName(parameters.Get(2).Value);
            }
            else
            {
                context.Result.ValidationResult.AddError(ValidationEntrySource.Reader, "Voltage source name expected", parameters.LineInfo);
                return null;
            }

            // Get the model
            context.SimulationPreparations.ExecuteActionBeforeSetup((simulation) =>
            {
                context.ModelsRegistry.SetModel(
                    csw,
                    null,
                    simulation,
                    parameters.Get(3),
                    $"Could not find model {parameters.Get(3)} for current switch {name}",
                    (Context.Models.Model switchModel) => csw.Model = switchModel.Name,
                    context);
            });

            // Optional on or off
            if (parameters.Count > 4)
            {
                switch (parameters.Get(4).Value.ToLower())
                {
                    case "on":
                        csw.SetParameter("on", true);
                        break;

                    case "off":
                        csw.SetParameter("off", true);
                        break;
                }
            }

            if (mParameter != null)
            {
                context.SetParameter(csw, "m", mParameter, true);
            }

            return ApplyLtspiceSwitchTopology(name, externalParameters, context, topologyOptions, csw);
        }

        private static LtspiceSwitchTopologyOptions ExtractLtspiceSwitchTopology(Model model, IReadingContext context)
        {
            var result = new LtspiceSwitchTopologyOptions();

            if (context?.ReaderSettings?.Compatibility?.IsLTspice != true || model == null)
            {
                return result;
            }

            if (model.TryGetRawParameter("vser", out var seriesVoltage))
            {
                result.SeriesVoltage = seriesVoltage;
            }

            if (model.TryGetRawParameter("lser", out var seriesInductance))
            {
                result.SeriesInductance = seriesInductance;
            }

            return result;
        }

        private static ParameterCollection PrepareLtspiceSwitchParameters(
            string switchName,
            string originalName,
            ParameterCollection parameters,
            LtspiceSwitchTopologyOptions topologyOptions,
            int terminalPinCount)
        {
            var switchParameters = new ParameterCollection(parameters.ToList());

            if (!topologyOptions.HasAny || switchParameters.Count < terminalPinCount)
            {
                return switchParameters;
            }

            var baseName = originalName ?? switchName;
            var switchPositiveNodeName = string.Empty;

            if (topologyOptions.HasSeriesVoltage)
            {
                topologyOptions.SeriesVoltageNodeName = "__ltspice_" + baseName + "_vser";
                switchPositiveNodeName = topologyOptions.SeriesVoltageNodeName;
            }

            if (topologyOptions.HasSeriesInductance)
            {
                topologyOptions.SeriesInductanceNodeName = "__ltspice_" + baseName + "_lser";
                switchPositiveNodeName = topologyOptions.SeriesInductanceNodeName;
            }

            switchParameters.RemoveAt(0);
            switchParameters.Insert(0, new IdentifierParameter(switchPositiveNodeName, parameters[0].LineInfo));

            return switchParameters;
        }

        private static IEntity ApplyLtspiceSwitchTopology(
            string switchName,
            ParameterCollection externalParameters,
            IReadingContext context,
            LtspiceSwitchTopologyOptions topologyOptions,
            IEntity entity)
        {
            if (entity == null || !topologyOptions.HasAny || externalParameters.Count < 2)
            {
                return entity;
            }

            Parameter seriesInputNode = externalParameters[0];

            if (topologyOptions.HasSeriesVoltage)
            {
                var seriesOutputNode = new IdentifierParameter(topologyOptions.SeriesVoltageNodeName, externalParameters[0].LineInfo);
                var seriesVoltageSource = new VoltageSource(switchName + "_vser");
                context.CreateNodes(seriesVoltageSource, CreateNodeParameters(seriesInputNode, seriesOutputNode));
                context.SetParameter(seriesVoltageSource, "dc", topologyOptions.SeriesVoltage, true);
                context.ContextEntities?.Add(seriesVoltageSource);
                seriesInputNode = seriesOutputNode;
            }

            if (topologyOptions.HasSeriesInductance)
            {
                var seriesOutputNode = new IdentifierParameter(topologyOptions.SeriesInductanceNodeName, externalParameters[0].LineInfo);
                var seriesInductor = new Inductor(switchName + "_lser");
                context.CreateNodes(seriesInductor, CreateNodeParameters(seriesInputNode, seriesOutputNode));
                context.SetParameter(seriesInductor, "inductance", topologyOptions.SeriesInductance, true);
                context.ContextEntities?.Add(seriesInductor);
            }

            return entity;
        }

        private static ParameterCollection CreateNodeParameters(Parameter firstNode, Parameter secondNode)
        {
            return new ParameterCollection(new List<Parameter>())
            {
                firstNode,
                secondNode,
            };
        }

        private sealed class LtspiceSwitchTopologyOptions
        {
            public AssignmentParameter SeriesVoltage { get; set; }

            public AssignmentParameter SeriesInductance { get; set; }

            public string SeriesVoltageNodeName { get; set; }

            public string SeriesInductanceNodeName { get; set; }

            public bool HasSeriesVoltage => SeriesVoltage != null;

            public bool HasSeriesInductance => SeriesInductance != null;

            public bool HasAny => HasSeriesVoltage || HasSeriesInductance;
        }
    }
}
