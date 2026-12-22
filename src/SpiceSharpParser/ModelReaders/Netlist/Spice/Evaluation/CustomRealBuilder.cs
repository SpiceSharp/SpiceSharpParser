using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SpiceSharpBehavioral.Builders.Direct;
using SpiceSharpBehavioral.Parsers.Nodes;
using SpiceSharpParser.Common;
using SpiceSharpParser.Common.Evaluation;
using SpiceSharpParser.Common.Evaluation.Expressions;
using SpiceSharpParser.Lexers.Expressions;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Exporters;
using SpiceSharpParser.Models.Netlist.Spice.Objects;
using SpiceSharpParser.Models.Netlist.Spice.Objects.Parameters;
using SpiceSharpParser.Parsers.Expression;

namespace SpiceSharpParser.ModelReaders.Netlist.Spice.Evaluation
{
    public class CustomRealBuilder : RealBuilder
    {
        private readonly ConcurrentDictionary<string, Export> _exporterInstances = new ();
        private readonly HashSet<string> _evaluatingVariables;

        private readonly SpiceNetlistCaseSensitivitySettings _caseSettings;
        private readonly CompatibilityOptions _compatibility;

        public CustomRealBuilder(
            EvaluationContext context,
            SpiceNetlistCaseSensitivitySettings caseSettings,
            bool throwOnErrors,
            VariablesFactory variablesFactory,
            CompatibilityOptions compatibility = null)
        {
            _caseSettings = caseSettings;
            _compatibility = compatibility ?? CompatibilityOptions.None;
            _evaluatingVariables = new HashSet<string>(
                StringComparerProvider.Get(_caseSettings.IsParameterNameCaseSensitive));

            FunctionFound += OnDefaultFunctionFound;
            FunctionFound += OnCustomFunctionFound;
            VariableFound += OnVariableFound;
            Context = context;
            ThrowOnErrors = throwOnErrors;
            Variables = variablesFactory.CreateVariables(context, this, _compatibility);
        }

        public EvaluationContext Context { get; }

        public List<CustomVariable<Func<double>>> Variables { get; }

        public bool ThrowOnErrors { get; }

        protected override double BuildNode(Node node)
        {
            if (node is PropertyNode propertyNode)
            {
                var modelName = propertyNode.Name;
                var propertyName = propertyNode.PropertyName;
                string key = $"{Context.Name}_@_{modelName}_{propertyName}";

                if (_exporterInstances.TryGetValue(key, out Export cachedExport) && cachedExport.Simulation != null)
                {
                    return cachedExport.Extract();
                }
                else
                {
                    var propertyExporter = new PropertyExporter();
                    var parameters = new ParameterCollection();
                    var vectorParameter = new VectorParameter();
                    vectorParameter.Elements.Add(new IdentifierParameter(modelName));
                    vectorParameter.Elements.Add(new IdentifierParameter(propertyName));
                    parameters.Add(vectorParameter);
                    var export = propertyExporter.CreateExport(
                        key,
                        "@",
                        parameters,
                        Context,
                        _caseSettings);

                    _exporterInstances[key] = export;

                    return export.Extract();
                }
            }

            return base.BuildNode(node);
        }

        private static void OnDefaultFunctionFound(object sender, FunctionFoundEventArgs<double> args)
        {
            if (!args.Created
                && string.Equals(args.Function.Name, "round", StringComparison.OrdinalIgnoreCase)
                && args.Function.Arguments.Count == 1)
            {
                args.Result = System.Math.Round(args.Builder.Build(args.Function.Arguments[0]));
                return;
            }

            if (!args.Created && RealBuilderHelper.Defaults.TryGetValue(args.Function.Name, out var definition))
            {
                var arguments = new double[args.Function.Arguments.Count];
                for (var i = 0; i < arguments.Length; i++)
                {
                    arguments[i] = args.Builder.Build(args.Function.Arguments[i]);
                }

                args.Result = definition(arguments);
            }
        }

        private void OnVariableFound(object sender, VariableFoundEventArgs<double> e)
        {
            if (e.Node.NodeType != NodeTypes.Voltage && e.Node.NodeType != NodeTypes.Current && e.Node.NodeType != NodeTypes.Property)
            {
                var found = Variables.SingleOrDefault(variable => StringComparerProvider.Get(_caseSettings.IsParameterNameCaseSensitive).Equals(variable.Name, e.Node.Name));
                if (found != null)
                {
                    if (!_evaluatingVariables.Add(found.Name))
                    {
                        throw new SpiceSharpParserException($"Circular parameter reference detected for '{found.Name}'.");
                    }

                    try
                    {
                        e.Result = found.Value();
                    }
                    finally
                    {
                        _evaluatingVariables.Remove(found.Name);
                    }
                }
            }
            else
            {
                if (Context.Simulation == null)
                {
                    e.Result = 0;
                }
                else
                {
                    if (e.Node.NodeType == NodeTypes.Current)
                    {
                        var parameters = new ParameterCollection();
                        var vectorParameter = new VectorParameter();
                        vectorParameter.Elements.Add(new IdentifierParameter(e.Node.Name));
                        parameters.Add(vectorParameter);

                        string key = $"{Context.Name}_I_{parameters}_{Context.Simulation?.Name}";

                        if (_exporterInstances.TryGetValue(key, out Export cachedExport))
                        {
                            e.Result = cachedExport.Extract();
                        }
                        else
                        {
                            var currentExporter = new CurrentExporter();

                            var export = currentExporter.CreateExport(
                                key,
                                "I",
                                parameters,
                                Context,
                                _caseSettings);

                            _exporterInstances[key] = export;

                            e.Result = export.Extract();
                        }
                    }
                    else if (e.Node.NodeType == NodeTypes.Voltage)
                    {
                        var name = e.Node.Name;

                        // Only a function argument can stand for a node in V(name).
                        if (Context.Arguments.TryGetValue(name, out var argument))
                        {
                            name = Context.Evaluator.EvaluateDouble(argument).ToString(CultureInfo.InvariantCulture);
                        }

                        var parameters = new ParameterCollection();
                        var vectorParameter = new VectorParameter();
                        vectorParameter.Elements.Add(new IdentifierParameter(name));
                        parameters.Add(vectorParameter);

                        string key = $"{Context.Name}_V_{parameters}_{Context.Simulation?.Name}";

                        if (_exporterInstances.TryGetValue(key, out Export cachedExport))
                        {
                            e.Result = cachedExport.Extract();
                        }
                        else
                        {
                            var currentExporter = new VoltageExporter();

                            var export = currentExporter.CreateExport(
                                key,
                                "V",
                                parameters,
                                Context,
                                _caseSettings);

                            _exporterInstances[key] = export;

                            try
                            {
                                e.Result = export.Extract();
                            }
                            catch (Exception)
                            {
                                if (ThrowOnErrors)
                                {
                                    throw;
                                }

                                e.Result = 0;
                            }
                        }
                    }
                }
            }
        }

        private void OnCustomFunctionFound(object sender, FunctionFoundEventArgs<double> e)
        {
            if (!e.Created)
            {
                var result = ComputeFunctionValue(e.Function.Name, e.Function.Arguments);
                if (result != null)
                {
                    e.Result = result.Value;
                }
            }
        }

        private double? ComputeFunctionValue(string name, IReadOnlyList<Node> functionArguments)
        {
            if (Context.Functions.ContainsKey(name))
            {
                var function = Context.Functions[name].FirstOrDefault(candidate =>
                    candidate.ArgumentsCount < 0 || candidate.ArgumentsCount == functionArguments.Count);

                if (function == null)
                {
                    throw new SpiceSharpParserException(
                        $"Function '{name}' does not accept {functionArguments.Count} arguments.");
                }

                if (function is IFunction<double, double> doubleFunction)
                {
                    var arguments = new double[function.ArgumentsCount >= 0 ? function.ArgumentsCount : functionArguments.Count];
                    for (var i = 0; i < arguments.Length; i++)
                    {
                        arguments[i] = Build(functionArguments[i]);
                    }

                    var value = doubleFunction.Logic(function.Name, arguments, Context);

                    return value;
                }
            }

            if (Context.FunctionsBody.ContainsKey(name))
            {
                var functionBody = Context.FunctionsBody[name];

                var argumentsDefinition = Context.FunctionArguments[name].ToArray();

                for (var i = 0; i < argumentsDefinition.Length; i++)
                {
                    var argumentValue = Build(Parser.Parse(Lexer.FromString(argumentsDefinition[i], _compatibility)));
                    Context.Arguments.Add(argumentsDefinition[i], new ConstantExpression(argumentValue));
                }

                return Build(Parser.Parse(Lexer.FromString(functionBody, _compatibility)));
            }

            return null;
        }
    }
}
