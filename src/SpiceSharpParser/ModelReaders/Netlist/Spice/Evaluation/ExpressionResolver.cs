using SpiceSharpBehavioral.Builders.Direct;
using SpiceSharpBehavioral.Parsers.Nodes;
using SpiceSharpParser.Common;
using SpiceSharpParser.Common.Evaluation;
using SpiceSharpParser.Common.Evaluation.Expressions;
using SpiceSharpParser.Lexers.Expressions;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Evaluation.ResolverFunctions;
using System;
using System.Collections.Generic;
using System.Linq;
using Parser = SpiceSharpParser.Parsers.Expression.Parser;

namespace SpiceSharpParser.ModelReaders.Netlist.Spice.Evaluation
{
    public class ExpressionResolver
    {
        public ExpressionResolver(
            RealBuilder doubleBuilder,
            EvaluationContext context,
            bool throwOnErrors,
            SpiceNetlistCaseSensitivitySettings caseSettings,
            VariablesFactory variablesFactory = null,
            CompatibilityOptions compatibility = null)
        {
            DoubleBuilder = doubleBuilder;

            Context = context;
            ThrowOnErrors = throwOnErrors;
            CaseSettings = caseSettings;
            VariablesFactory = variablesFactory;
            Compatibility = compatibility ?? CompatibilityOptions.None;
        }

        public EvaluationContext Context { get; }

        public bool ThrowOnErrors { get; }

        public SpiceNetlistCaseSensitivitySettings CaseSettings { get; }

        public VariablesFactory VariablesFactory { get; }

        public CompatibilityOptions Compatibility { get; }

        protected RealBuilder DoubleBuilder { get; }

        public Node Resolve(string expression)
        {
            var node = Parser.Parse(Lexer.FromString(expression, Compatibility));
            try
            {
                var resolver = new Resolver();

                resolver.UnknownVariableFound += (_, args) =>
                {
                    if (args.Node.NodeType == NodeTypes.Voltage)
                    {
                        if (resolver.TryGetArgument(args.Node.Name, out var argument))
                        {
                            args.Result = VariableNode.Voltage(argument.ToString());
                        }
                        else if (Context.CircuitContext.ReaderSettings.ExpandSubcircuits)
                        {
                            args.Result = VariableNode.Voltage(Context.NameGenerator.ParseNodeName(args.Node.Name));
                        }
                        else
                        {
                            args.Result = args.Node;
                        }
                    }

                    if (args.Node.NodeType == NodeTypes.Current)
                    {
                        if (Context.CircuitContext.ReaderSettings.ExpandSubcircuits)
                        {
                            args.Result = VariableNode.Current(Context.NameGenerator.GenerateObjectName(args.Node.Name));
                        }
                        else
                        {
                            args.Result = args.Node;
                        }
                    }
                };
               
                resolver.FunctionMap = CreateFunctions();
                var parameterComparer = StringComparerProvider.Get(CaseSettings.IsParameterNameCaseSensitive);
                resolver.VariableMap = new Dictionary<string, Node>(parameterComparer);
                resolver.LazyVariableMap = new Dictionary<string, Func<Node>>(parameterComparer);

                if (VariablesFactory != null)
                {
                    var variables = VariablesFactory.CreateVariables(Context, DoubleBuilder, Compatibility);

                    foreach (var variable in variables)
                    {
                        if (variable.Constant)
                        {
                            resolver.VariableMap[variable.Name] = variable.Value();
                        }
                        else
                        {
                            if (variable.VariableNode != null)
                            {
                                resolver.VariableMap[variable.Name] = variable.VariableNode;
                            }
                            else if (!Context.Arguments.ContainsKey(variable.Name)
                                && Context.Parameters.TryGetValue(variable.Name, out var parameterExpression)
                                && parameterExpression is ScopedExpression scoped)
                            {
                                var ancestor = Context.GetAncestor(scoped.ParentDepth);
                                if (ancestor != null)
                                {
                                    string scopedText = scoped.ValueExpression;
                                    resolver.LazyVariableMap[variable.Name] = () => ResolveScopedExpression(ancestor, scopedText);
                                }
                            }
                        }
                    }
                }

                // TIME variable is handled well in SpiceSharpBehavioral
                resolver.VariableMap.Remove("TIME");
                resolver.LazyVariableMap.Remove("TIME");

                var resolved = resolver.Resolve(node);
                return resolved;
            }
            catch (Exception)
            {
                if (ThrowOnErrors)
                {
                    throw;
                }
            }

            return node;
        }

        public Dictionary<string, ResolverFunction> CreateFunctions()
        {
            var result = new Dictionary<string, ResolverFunction>(StringComparerProvider.Get(Context.CaseSettings.IsFunctionNameCaseSensitive));

            foreach (var functionName in Context.FunctionsBody.Keys)
            {
                var body = Context.FunctionsBody[functionName];
                if (body != null)
                {
                    var bodyNode = Parser.Parse(Lexer.FromString(body, Compatibility));

                    result[functionName] = new StaticResolverFunction(
                        functionName,
                        bodyNode,
                        Context.FunctionArguments[functionName].Select(a => Node.Variable(a)).ToList());
                }
            }

            result["poly"] = new PolyResolverFunction();
            result["fabs"] = new FabsResolverFunction();
            result["uplim"] = new UplimResolverFunction();
            result["dnlim"] = new DnlimResolverFunction();
            result["round"] = new RoundResolverFunction();
            result["if"] = new IfResolverFunction();
            result["random"] = new RandomResolverFunction(Context);
            result["gauss"] = new GaussResolverFunction(Context);

            return result;
        }

        private Node ResolveScopedExpression(EvaluationContext ancestor, string expression)
        {
            var ancestorBuilder = new CustomRealBuilder(
                ancestor,
                CaseSettings,
                ThrowOnErrors,
                VariablesFactory,
                Compatibility);
            var ancestorResolver = new ExpressionResolver(
                ancestorBuilder,
                ancestor,
                ThrowOnErrors,
                CaseSettings,
                VariablesFactory,
                Compatibility);

            var resolvedNode = ancestorResolver.Resolve(expression);
            if (resolvedNode is ConstantNode || ContainsRuntimeSignal(resolvedNode))
            {
                return resolvedNode;
            }

            try
            {
                double value = ancestorBuilder.Build(resolvedNode);
                if (!double.IsNaN(value))
                {
                    return Node.Constant(value);
                }
            }
            catch (Exception)
            {
                if (ThrowOnErrors)
                {
                    throw;
                }
            }

            return resolvedNode;
        }

        private static bool ContainsRuntimeSignal(Node node)
        {
            switch (node)
            {
                case PropertyNode _:
                    return true;

                case VariableNode vn:
                    return vn.NodeType == NodeTypes.Voltage
                        || vn.NodeType == NodeTypes.Current
                        || vn.NodeType == NodeTypes.Property
                        || string.Equals(vn.Name, "TIME", StringComparison.OrdinalIgnoreCase);

                case UnaryOperatorNode un:
                    return ContainsRuntimeSignal(un.Argument);

                case BinaryOperatorNode bn:
                    return ContainsRuntimeSignal(bn.Left) || ContainsRuntimeSignal(bn.Right);

                case TernaryOperatorNode tn:
                    return ContainsRuntimeSignal(tn.Condition)
                        || ContainsRuntimeSignal(tn.IfTrue)
                        || ContainsRuntimeSignal(tn.IfFalse);

                case FunctionNode fn:
                    for (int i = 0; i < fn.Arguments.Count; i++)
                    {
                        if (ContainsRuntimeSignal(fn.Arguments[i]))
                        {
                            return true;
                        }
                    }

                    return false;

                default:
                    return false;
            }
        }

    }
}
