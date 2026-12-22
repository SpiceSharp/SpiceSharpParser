using System.Collections.Generic;
using System.Linq;
using SpiceSharp.Components;
using SpiceSharp.Entities;
using SpiceSharpParser.Common;
using SpiceSharpParser.Common.Evaluation;
using SpiceSharpParser.Common.Validation;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Context;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Context.Names;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Processors;
using SpiceSharpParser.Models.Netlist.Spice.Objects;
using SpiceSharpParser.Models.Netlist.Spice.Objects.Parameters;
using Component = SpiceSharpParser.Models.Netlist.Spice.Objects.Component;
using Model = SpiceSharpParser.Models.Netlist.Spice.Objects.Model;

namespace SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.EntityGenerators.Components
{
    /// <summary>
    /// Generates subcircuits content.
    /// </summary>
    public class SubCircuitGenerator : ComponentGenerator
    {
        public override IEntity Generate(string componentIdentifier, string originalName, string type, ParameterCollection parameters, IReadingContext context)
        {
            SubCircuit subCircuit = FindSubcircuitDefinition(parameters, context);
            if (subCircuit == null)
            {
                return null;
            }

            bool hasParameters = GetAssigmentParametersCount(parameters, out _) != 0;

            if (context.ReaderSettings.ExpandSubcircuits || hasParameters)
            {
                IReadingContext subCircuitContext = CreateExpandedSubcircuitContext(componentIdentifier, originalName, subCircuit, parameters, context);
                context.Children.Add(subCircuitContext);
                CreateSubcircuitContent(context, subCircuit, subCircuitContext);
                subCircuitContext.EvaluationContext.SetEntities(subCircuitContext.ContextEntities);

                foreach (var entity in subCircuitContext.ContextEntities)
                {
                    context.ContextEntities.Add(entity);
                }

                return null;
            }
            else
            {
                IReadingContext subCircuitContext = CreateLocalSubcircuitContext(componentIdentifier, originalName, subCircuit, parameters, context);
                context.Children.Add(subCircuitContext);

                if (!subCircuitContext.AvailableSubcircuitDefinitions.TryGetValue(subCircuit.Name, out var subCircuitDefinition))
                {
                    CreateSubcircuitContent(context, subCircuit, subCircuitContext);
                    subCircuitContext.EvaluationContext.SetEntities(subCircuitContext.ContextEntities);
                    subCircuitDefinition = new SubcircuitDefinition(subCircuitContext.ContextEntities, subCircuit.Pins.Select(p => p.ToString()).ToArray());
                    context.AvailableSubcircuitDefinitions[subCircuit.Name] = subCircuitDefinition;
                }

                var pinNames = GetPinNames(parameters);
                var subCircuitEntity = new Subcircuit(componentIdentifier, subCircuitDefinition);
                subCircuitEntity.Connect(pinNames.ToArray());
                subCircuitEntity.Parameters.LocalSolver = context.SimulationConfiguration.LocalSolver;
                return subCircuitEntity;
            }
        }

        private void CreateSubcircuitContent(IReadingContext context, SubCircuit subCircuit, IReadingContext subCircuitContext)
        {
            var ifPreprocessor = new IfProcessor();
            ifPreprocessor.CaseSettings = subCircuitContext.ReaderSettings.CaseSensitivity;
            ifPreprocessor.Validation = context.Result.ValidationResult;
            ifPreprocessor.EvaluationContext = subCircuitContext.EvaluationContext;
            var instanceStatements = ifPreprocessor.Process(subCircuit.Statements);

            ReadParamControl(instanceStatements, subCircuitContext);
            ReadFuncControl(instanceStatements, subCircuitContext);
            ReadICControl(instanceStatements, subCircuitContext);
            ReadNodeSetControl(instanceStatements, subCircuitContext);
            ReadSubcircuits(instanceStatements, subCircuitContext);

            CreateSubcircuitModels(instanceStatements, subCircuitContext);
            CreateSubcircuitComponents(instanceStatements, subCircuitContext);
        }

        /// <summary>
        /// Read .PARAM statements.
        /// </summary>
        /// <param name="statements">The statements selected for this instance.</param>
        /// <param name="subCircuitContext">A subcircuit reading context.</param>
        private void ReadParamControl(Statements statements, IReadingContext subCircuitContext)
        {
            foreach (Statement statement in statements.Where(s => s is Control && ((Control)s).Name.ToLower() == "param"))
            {
                subCircuitContext.StatementsReader.Read(statement, subCircuitContext);
            }
        }

        /// <summary>
        /// Read .IC statements.
        /// </summary>
        /// <param name="statements">The statements selected for this instance.</param>
        /// <param name="subCircuitContext">A subcircuit reading context.</param>
        private void ReadICControl(Statements statements, IReadingContext subCircuitContext)
        {
            foreach (Statement statement in statements.Where(s => s is Control && ((Control)s).Name.ToLower() == "ic"))
            {
                subCircuitContext.StatementsReader.Read(statement, subCircuitContext);
            }
        }

        /// <summary>
        /// Read .NODESET statements.
        /// </summary>
        /// <param name="statements">The statements selected for this instance.</param>
        /// <param name="subCircuitContext">A subcircuit reading context.</param>
        private void ReadNodeSetControl(Statements statements, IReadingContext subCircuitContext)
        {
            foreach (Statement statement in statements.Where(s => s is Control && ((Control)s).Name.ToLower() == "nodeset"))
            {
                subCircuitContext.StatementsReader.Read(statement, subCircuitContext);
            }
        }

        /// <summary>
        /// Read .FUNC statements.
        /// </summary>
        /// <param name="statements">The statements selected for this instance.</param>
        /// <param name="subCircuitContext">A subcircuit reading context.</param>
        private void ReadFuncControl(Statements statements, IReadingContext subCircuitContext)
        {
            foreach (Statement statement in statements.Where(s => s is Control && ((Control)s).Name.ToLower() == "func"))
            {
                subCircuitContext.StatementsReader.Read(statement, subCircuitContext);
            }
        }

        /// <summary>
        /// Reads .SUBCKT statements.
        /// </summary>
        /// <param name="statements">The statements selected for this instance.</param>
        /// <param name="subCircuitContext">A subcircuit reading context.</param>
        private void ReadSubcircuits(Statements statements, IReadingContext subCircuitContext)
        {
            foreach (Statement statement in statements.Where(s => s is SubCircuit))
            {
                subCircuitContext.StatementsReader.Read((SubCircuit)statement, subCircuitContext);
            }
        }

        /// <summary>
        /// Creates components for subcircuit.
        /// </summary>
        /// <param name="statements">The statements selected for this instance.</param>
        /// <param name="subCircuitContext">A subcircuit reading context.</param>
        private void CreateSubcircuitComponents(Statements statements, IReadingContext subCircuitContext)
        {
            foreach (Statement statement in statements.Where(s => s is Component))
            {
                subCircuitContext.StatementsReader.Read((Component)statement, subCircuitContext);
            }
        }

        /// <summary>
        /// Creates models for subcircuit.
        /// </summary>
        /// <param name="statements">The statements selected for this instance.</param>
        /// <param name="subCircuitContext">A subcircuit reading context.</param>
        private void CreateSubcircuitModels(Statements statements, IReadingContext subCircuitContext)
        {
            foreach (Statement statement in statements.Where(s => s is Model))
            {
                subCircuitContext.StatementsReader.Read(statement, subCircuitContext);
            }
        }

        /// <summary>
        /// Finds subcircuit definition.
        /// </summary>
        /// <param name="parameters">Parameters of subcircuit instance.</param>
        /// <param name="context">A reading context.</param>
        /// <returns>
        /// A reference to subcircuit.
        /// </returns>
        private SubCircuit FindSubcircuitDefinition(ParameterCollection parameters, IReadingContext context)
        {
            // first step is to find subcircuit name in parameters, a=b parameters needs to be skipped
            int skipCount = 0;
            while (skipCount < parameters.Count
                && (parameters[parameters.Count - skipCount - 1] is AssignmentParameter
                    || parameters[parameters.Count - skipCount - 1].Value.ToLower() == "params:"))
            {
                skipCount++;
            }

            if (skipCount == parameters.Count)
            {
                context.Result.ValidationResult.AddError(
                    ValidationEntrySource.Reader,
                    "Could not find subcircuit name for subcircuit instance",
                    parameters.LineInfo);
                return null;
            }

            string subCircuitDefinitionName = parameters.Get(parameters.Count - skipCount - 1).Value;

            if (context.AvailableSubcircuits.TryGetValue(subCircuitDefinitionName, out var result))
            {
                if (result == null)
                {
                    context.Result.ValidationResult.AddError(
                        ValidationEntrySource.Reader,
                        $"Could not find '{subCircuitDefinitionName}' subcircuit",
                        parameters.LineInfo);
                }
                return result;
            }

            context.Result.ValidationResult.AddError(
                ValidationEntrySource.Reader,
                $"Could not find '{subCircuitDefinitionName}' subcircuit",
                parameters.LineInfo);

            return null;
        }

        private List<string> GetPinNames(ParameterCollection parameters)
        {
            var result = new List<string>();

            // setting evaluator
            var parameterParameters = GetAssigmentParametersCount(parameters, out _);

            // setting node name generator
            for (var i = 0; i < parameters.Count - parameterParameters - 1; i++)
            {
                var nodeName = parameters.Get(i).Value;

                result.Add(nodeName);
            }

            return result;
        }

        private int GetAssigmentParametersCount(ParameterCollection parameters, out List<AssignmentParameter> subCktParameters)
        {
            var parameterParameters = 0;
            subCktParameters = new List<AssignmentParameter>();
            while (parameterParameters < parameters.Count)
            {
                if (parameters[parameters.Count - parameterParameters - 1].Value.ToLower() == "params:")
                {
                    parameterParameters++;
                    if (parameterParameters >= parameters.Count)
                    {
                        break;
                    }
                }

                if (!(parameters[parameters.Count - parameterParameters - 1] is AssignmentParameter a))
                {
                    break;
                }
                else
                {
                    subCktParameters.Add(a);
                    parameterParameters++;
                }
            }

            return parameterParameters;
        }

        /// <summary>
        /// Creates a dictionary of default parameters declared on the subcircuit definition.
        /// </summary>
        /// <param name="subCircuitDefinition">Subcircuit definition.</param>
        /// <param name="readingContext">Reading context.</param>
        /// <returns>
        /// A dictionary of default parameters.
        /// </returns>
        private Dictionary<string, string> CreateDefaultSubcircuitParameters(SubCircuit subCircuitDefinition, IReadingContext readingContext)
        {
            var result = new Dictionary<string, string>(StringComparerProvider.Get(readingContext.ReaderSettings.CaseSensitivity.IsParameterNameCaseSensitive));

            foreach (var defaultParameter in subCircuitDefinition.DefaultParameters)
            {
                result[defaultParameter.Name] = defaultParameter.Value;
            }

            return result;
        }

        private Dictionary<string, string> CreateInstanceSubcircuitParameters(List<AssignmentParameter> subCircuitParameters, IReadingContext readingContext)
        {
            var result = new Dictionary<string, string>(StringComparerProvider.Get(readingContext.ReaderSettings.CaseSensitivity.IsParameterNameCaseSensitive));

            foreach (var instanceParameter in subCircuitParameters)
            {
                result[instanceParameter.Name] = instanceParameter.Value;
            }

            return result;
        }

        /// <summary>
        /// Creates subcircuit context.
        /// </summary>
        /// <param name="subcircuitFullName">Subcircuit full name.</param>
        /// <param name="subcircuitName">Subcircuit name.</param>
        /// <param name="subCircuitDefinition">Subcircuit definition.</param>
        /// <param name="parameters">Parameters and pins for subcircuit.</param>
        /// <param name="context">Parent reading context.</param>
        /// <returns>
        /// A new instance of reading context.
        /// </returns>
        private IReadingContext CreateExpandedSubcircuitContext(string subcircuitFullName, string subcircuitName, SubCircuit subCircuitDefinition, ParameterCollection parameters, IReadingContext context)
        {
            var pinNames = GetPinNames(parameters);

            // setting node name generator
            var pinInstanceIdentifiers = new List<string>();
            for (var i = 0; i < pinNames.Count; i++)
            {
                var nodeName = pinNames[i];
                var pinInstanceName = context.NameGenerator.GenerateNodeName(nodeName);
                pinInstanceIdentifiers.Add(pinInstanceName);
            }

            GetAssigmentParametersCount(parameters, out var subCktParameters);
            var defaultParameters = CreateDefaultSubcircuitParameters(subCircuitDefinition, context);
            var instanceParameters = CreateInstanceSubcircuitParameters(subCktParameters, context);
            var subcircuitNodeNameGenerator = new SubcircuitNodeNameGenerator(
                subcircuitFullName,
                subcircuitName,
                subCircuitDefinition,
                pinInstanceIdentifiers,
                context.NameGenerator.Globals,
                context.ReaderSettings.CaseSensitivity.IsNodeNameCaseSensitive,
                context.NameGenerator.Separator);

            var subcircuitObjectNameGenerator = context.NameGenerator.CreateChildNameGenerator(subcircuitName);
            var subcircuitNameGenerator = new NameGenerator(
                subcircuitNodeNameGenerator,
                subcircuitObjectNameGenerator);

            context.NameGenerator.AddChild(subcircuitNodeNameGenerator);

            var subcircuitEvaluationContext = context.EvaluationContext.CreateChildContext(subcircuitFullName, true);
            subcircuitEvaluationContext.SetSubcircuitParameters(defaultParameters, instanceParameters);
            subcircuitEvaluationContext.NameGenerator = subcircuitNameGenerator;

            var settings = context.ReaderSettings.Clone();
            settings.ExpandSubcircuits = true;

            var subcircuitContext = new ReadingContext(
                subcircuitName,
                context,
                subcircuitEvaluationContext,
                context.SimulationPreparations,
                subcircuitNameGenerator,
                context.StatementsReader,
                context.WaveformReader,
                context.Exporters,
                context.SimulationConfiguration,
                context.Result,
                settings);

            subcircuitEvaluationContext.CircuitContext = subcircuitContext;

            return subcircuitContext;
        }

        /// <summary>
        /// Creates subcircuit context.
        /// </summary>
        /// <param name="subcircuitFullName">Subcircuit full name.</param>
        /// <param name="subcircuitName">Subcircuit name.</param>
        /// <param name="subCircuitDefinition">Subcircuit definition.</param>
        /// <param name="parameters">Parameters and pins for subcircuit.</param>
        /// <param name="context">Parent reading context.</param>
        /// <returns>
        /// A new instance of reading context.
        /// </returns>
        private IReadingContext CreateLocalSubcircuitContext(string subcircuitFullName, string subcircuitName, SubCircuit subCircuitDefinition, ParameterCollection parameters, IReadingContext context)
        {
            GetAssigmentParametersCount(parameters, out var subCktParameters);
            var defaultParameters = CreateDefaultSubcircuitParameters(subCircuitDefinition, context);
            var instanceParameters = CreateInstanceSubcircuitParameters(subCktParameters, context);

            var subcircuitEvaluationContext = context.EvaluationContext.CreateChildContext(subcircuitFullName, true);
            subcircuitEvaluationContext.SetSubcircuitParameters(defaultParameters, instanceParameters);
            subcircuitEvaluationContext.Evaluator = new Evaluator(subcircuitEvaluationContext, context.Evaluator.ExpressionValueProvider);

            var settings = context.ReaderSettings.Clone();
            settings.ExpandSubcircuits = false;

            var subcircuitContext = new ReadingContext(
                subcircuitName,
                context,
                subcircuitEvaluationContext,
                context.SimulationPreparations,
                context.NameGenerator,
                context.StatementsReader,
                context.WaveformReader,
                context.Exporters,
                context.SimulationConfiguration,
                context.Result,
                settings);

            subcircuitEvaluationContext.CircuitContext = subcircuitContext;

            return subcircuitContext;
        }
    }
}
