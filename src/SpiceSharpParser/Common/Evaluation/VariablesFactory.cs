using SpiceSharpBehavioral.Builders.Direct;
using SpiceSharpParser.Common.Evaluation.Expressions;
using SpiceSharpParser.Lexers.Expressions;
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
