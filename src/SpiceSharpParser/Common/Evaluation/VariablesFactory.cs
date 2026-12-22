using SpiceSharpBehavioral.Builders.Direct;
using SpiceSharpParser.Common.Evaluation.Expressions;
using SpiceSharpParser.Lexers.Expressions;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Evaluation;
using SpiceSharpParser.Parsers.Expression;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SpiceSharpParser.Common.Evaluation
{
    public class VariablesFactory
    {
        public List<CustomVariable<Func<double>>> CreateVariables(
            IEvaluationContext context,
            RealBuilder builder,
            CompatibilityOptions compatibility = null)
        {
            var result = new List<CustomVariable<Func<double>>>();
            compatibility ??= CompatibilityOptions.None;

            // A function argument shadows a parameter with the same name.
            IEnumerable<KeyValuePair<string, Expression>> variables = context.Parameters;
            if (context.Arguments.Count > 0)
            {
                variables = context.Arguments.Concat(context.Parameters.Where(p => !context.Arguments.ContainsKey(p.Key)));
            }

            foreach (var variable in variables)
            {
                if (variable.Value is ConstantExpression ce)
                {
                    result.Add(new CustomVariable<Func<double>>() { Name = variable.Key, Value = () => ce.Value, Constant = true });
                }
                else if (variable.Value is FunctionExpression fe)
                {
                    result.Add(new CustomVariable<Func<double>>() { Name = variable.Key, Value = fe.Value, Constant = true });
                }
                else if (variable.Value is ScopedExpression se && context is EvaluationContext evaluationContext)
                {
                    var ancestor = evaluationContext.GetAncestor(se.ParentDepth);
                    if (ancestor != null)
                    {
                        bool throwOnErrors = !(builder is CustomRealBuilder realBuilder) || realBuilder.ThrowOnErrors;
                        result.Add(new CustomVariable<Func<double>>()
                        {
                            Name = variable.Key,
                            Value = () => ancestor.Evaluator.ExpressionValueProvider.GetExpressionValue(
                                se.ValueExpression,
                                ancestor,
                                throwOnErrors),
                        });
                        continue;
                    }

                    var fallbackNode = Parser.Parse(Lexer.FromString(se.ValueExpression, compatibility));
                    result.Add(new CustomVariable<Func<double>>() { Name = variable.Key, VariableNode = fallbackNode, Value = () => builder.Build(fallbackNode) });
                }
                else
                {
                    var variableNode = Parser.Parse(Lexer.FromString(variable.Value.ValueExpression, compatibility));
                    result.Add(new CustomVariable<Func<double>>() { Name = variable.Key, VariableNode = variableNode, Value = () => builder.Build(variableNode) });
                }
            }

            return result;
        }
    }
}
