using SpiceSharp;
using SpiceSharp.Simulations;
using SpiceSharpBehavioral.Parsers.Nodes;
using SpiceSharpParser.Common;
using SpiceSharpParser.Common.Evaluation;
using SpiceSharpParser.Common.Evaluation.Expressions;
using SpiceSharpParser.Common.Mathematics.Probability;
using SpiceSharpParser.Lexers.Expressions;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Context;
using SpiceSharpParser.Parsers.Expression;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace SpiceSharpParser.ModelReaders.Netlist.Spice.Evaluation
{
    public class EvaluationContext : IEvaluationContext
    {
        private readonly SpiceNetlistCaseSensitivitySettings _caseSettings;
        private readonly ConcurrentDictionary<string, EvaluationContext> _cache;
        private readonly HashSet<string> _localParameters;
        private readonly SimulationEvaluationContexts _simulationEvaluationContexts;
        private ISimulationWithEvents _simulation;

        public EvaluationContext(
            string name,
            SpiceNetlistCaseSensitivitySettings caseSettings,
            IRandomizer randomizer,
            IExpressionParserFactory expressionParserFactory,
            IExpressionFeaturesReader expressionFeaturesReader,
            INameGenerator nameGenerator)
        {
            _caseSettings = caseSettings;
            ExpressionParserFactory = expressionParserFactory;
            ExpressionFeaturesReader = expressionFeaturesReader;
            NameGenerator = nameGenerator;
            Name = name;
            Parameters =
                new Dictionary<string, Expression>(
                    StringComparerProvider.Get(caseSettings.IsParameterNameCaseSensitive));
            _localParameters = new HashSet<string>(Parameters.Comparer);
            Arguments = new Dictionary<string, Expression>(
                StringComparerProvider.Get(caseSettings.IsParameterNameCaseSensitive));
            Functions = new Dictionary<string, List<IFunction>>(
                StringComparerProvider.Get(caseSettings.IsFunctionNameCaseSensitive));
            Children = new List<EvaluationContext>();
            ExpressionRegistry = new ExpressionRegistry(caseSettings.IsParameterNameCaseSensitive, caseSettings.IsExpressionNameCaseSensitive);
            FunctionsBody = new Dictionary<string, string>();
            FunctionArguments = new Dictionary<string, List<string>>();
            Randomizer = randomizer;

            _cache = new ConcurrentDictionary<string, EvaluationContext>(
                StringComparerProvider.Get(caseSettings.IsEntityNamesCaseSensitive));

            _simulationEvaluationContexts = new SimulationEvaluationContexts(this);
        }

        public IExpressionFeaturesReader ExpressionFeaturesReader { get; }

        /// <summary>
        /// Gets the name of the context.
        /// </summary>
        public string Name { get; }

        public SimulationEvaluationContexts SimulationEvaluationContexts => _simulationEvaluationContexts;

        public IEvaluator Evaluator { get; set; }

        /// <summary>
        /// Gets or sets the random seed for the evaluator.
        /// </summary>
        public int? Seed
        {
            get => Randomizer.Seed;

            set
            {
                Randomizer.Seed = value;

                foreach (var child in Children)
                {
                    child.Seed = value;
                }
            }
        }

        public IRandomizer Randomizer { get; set; }

        /// <summary>
        /// Gets the case settings.
        /// </summary>
        public SpiceNetlistCaseSensitivitySettings CaseSettings => _caseSettings;

        /// <summary>
        /// Gets or sets the parameters.
        /// </summary>
        public Dictionary<string, Expression> Parameters { get; protected set; }

        /// <summary>
        /// Gets the arguments.
        /// </summary>
        public Dictionary<string, Expression> Arguments { get; }

        /// <summary>
        /// Gets or sets custom functions.
        /// </summary>
        public Dictionary<string, List<IFunction>> Functions { get; protected set; }

        public Dictionary<string, string> FunctionsBody { get; protected set; }

        public Dictionary<string, List<string>> FunctionArguments { get; private set; }

        /// <summary>
        /// Gets or sets expression registry for the context.
        /// </summary>
        public ExpressionRegistry ExpressionRegistry { get; set; }

        /// <summary>
        /// Gets or sets the children simulationEvaluators.
        /// </summary>
        public List<EvaluationContext> Children { get; set; }

        public ISimulationWithEvents Simulation
        {
            get => _simulation;
            set
            {
                _simulation = value;
                foreach (var child in Children)
                {
                    child.Simulation = value;
                }
            }
        }

        public INameGenerator NameGenerator { get; set; }

        public Circuit ContextEntities { get; set; }

        public IReadingContext CircuitContext { get; set; }

        protected IExpressionParserFactory ExpressionParserFactory { get; }

        /// <summary>
        /// Sets the parameter.
        /// </summary>
        /// <param name="parameterName">A name of parameter.</param>
        /// <param name="value">A value of parameter.</param>
        public void SetParameter(string parameterName, double value)
        {
            if (parameterName == null)
            {
                throw new ArgumentNullException(nameof(parameterName));
            }

            SetParameter(parameterName, null, new ConstantExpression(value));
        }

        public void SetParameter(string parameterName, double value, ISimulationWithEvents simulation)
        {
            if (simulation != null)
            {
                GetSimulationContext(simulation).SetParameter(parameterName, value);
            }
            else
            {
                SetParameter(parameterName, value);
            }
        }

        /// <summary>
        /// Sets the parameter.
        /// </summary>
        /// <param name="parameterName">A name of parameter.</param>
        /// <param name="value">A value of parameter.</param>
        public void SetParameter(string parameterName, Func<double> value)
        {
            if (parameterName == null)
            {
                throw new ArgumentNullException(nameof(parameterName));
            }

            SetParameter(parameterName, null, new FunctionExpression(value));
        }

        /// <summary>
        /// Sets the parameter.
        /// </summary>
        /// <param name="parameterName">A name of parameter.</param>
        /// <param name="expression">An expression of parameter.</param>
        public void SetParameter(string parameterName, string expression)
        {
            if (parameterName == null)
            {
                throw new ArgumentNullException(nameof(parameterName));
            }

            if (expression == null)
            {
                throw new ArgumentNullException(nameof(expression));
            }

            var parameter = new DynamicExpression(expression);
            SetParameter(parameterName, expression, parameter);
        }

        public void SetParameters(Dictionary<string, string> parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            foreach (var parameter in parameters)
            {
                // An instance argument such as gain={gain} or KG1={KG1*2} evaluates
                // against the parent's scope so later sweep updates propagate without
                // capturing or recursing into this child's parameter.
                if (Parent != null && ExpressionReferencesParameter(parameter.Value, parameter.Key))
                {
                    SetScopedParameter(parameter.Key, parameter.Value);
                }
                else
                {
                    SetParameter(parameter.Key, parameter.Value);
                }
            }
        }

        public void SetSubcircuitParameters(
            Dictionary<string, string> defaultParameters,
            Dictionary<string, string> instanceParameters)
        {
            if (defaultParameters == null)
            {
                throw new ArgumentNullException(nameof(defaultParameters));
            }

            if (instanceParameters == null)
            {
                throw new ArgumentNullException(nameof(instanceParameters));
            }

            // Instance overrides passed on an X line always evaluate in the caller's scope.
            foreach (var parameter in instanceParameters)
            {
                if (Parent != null)
                {
                    SetScopedParameter(parameter.Key, parameter.Value);
                }
                else
                {
                    SetParameter(parameter.Key, parameter.Value);
                }
            }

            // Non-overridden defaults declared on .SUBCKT PARAMS: evaluate in the callee's scope.
            foreach (var parameter in defaultParameters)
            {
                if (instanceParameters.ContainsKey(parameter.Key))
                {
                    continue;
                }

                if (Parent != null && ExpressionReferencesParameter(parameter.Value, parameter.Key))
                {
                    SetScopedParameter(parameter.Key, parameter.Value);
                }
                else
                {
                    SetParameter(parameter.Key, parameter.Value);
                }
            }
        }

        /// <summary>
        /// Gets the expression names.
        /// </summary>
        /// <returns>
        /// Enumerable of strings.
        /// </returns>
        public IEnumerable<string> GetExpressionNames()
        {
            return ExpressionRegistry.GetExpressionNames();
        }

        /// <summary>
        /// Sets the named expression.
        /// </summary>
        /// <param name="expressionName">Expression name.</param>
        /// <param name="expression">Expression.</param>
        public void SetNamedExpression(string expressionName, string expression)
        {
            if (expressionName == null)
            {
                throw new ArgumentNullException(nameof(expressionName));
            }

            if (expression == null)
            {
                throw new ArgumentNullException(nameof(expression));
            }

            var parameters = ExpressionFeaturesReader.GetParameters(expression, this, false).ToList();

            ExpressionRegistry.Add(new NamedExpression(expressionName, expression), parameters);
        }

        /// <summary>
        /// Gets the expression by name.
        /// </summary>
        /// <param name="expressionName">Name of expression.</param>
        /// <returns>
        /// Expression.
        /// </returns>
        public Expression GetExpression(string expressionName)
        {
            if (expressionName == null)
            {
                throw new ArgumentNullException(nameof(expressionName));
            }

            return ExpressionRegistry.GetExpression(expressionName);
        }

        /// <summary>
        /// Creates a child context.
        /// </summary>
        /// <param name="name">Name of a context.</param>
        /// <param name="addToChildren">Specifies whether context should be added to children.</param>
        /// <returns>
        /// A child context.
        /// </returns>
        public virtual EvaluationContext CreateChildContext(string name, bool addToChildren)
        {
            if (name == null)
            {
                throw new ArgumentNullException(nameof(name));
            }

            var child = new EvaluationContext(name, _caseSettings, Randomizer, ExpressionParserFactory, ExpressionFeaturesReader, NameGenerator);

            child.Parameters = new Dictionary<string, Expression>(StringComparerProvider.Get(_caseSettings.IsParameterNameCaseSensitive));
            foreach (var parameter in Parameters)
            {
                child.Parameters[parameter.Key] = parameter.Value is ScopedExpression scoped
                    ? scoped.ForChild()
                    : parameter.Value;
            }
            foreach (var argument in Arguments)
            {
                child.Arguments.Add(argument.Key, argument.Value);
            }

            child.Simulation = Simulation;
            child.Functions = new Dictionary<string, List<IFunction>>(Functions, StringComparerProvider.Get(_caseSettings.IsFunctionNameCaseSensitive));
            child.ExpressionRegistry = ExpressionRegistry.Clone();
            child.Seed = Seed;
            child.Randomizer = Randomizer;
            child.FunctionArguments = FunctionArguments.ToDictionary(d => d.Key, d => d.Value?.ToList());
            child.FunctionsBody = FunctionsBody.ToDictionary(d => d.Key, d => d.Value);

            if (addToChildren)
            {
                child.Parent = this;
                Children.Add(child);
            }

            child.Evaluator = new Evaluator(child, Evaluator.ExpressionValueProvider);

            return child;
        }

        public virtual EvaluationContext Clone()
        {
            EvaluationContext context = new EvaluationContext(Name, _caseSettings, Randomizer, ExpressionParserFactory, ExpressionFeaturesReader, NameGenerator)
            {
                ExpressionRegistry = ExpressionRegistry.Clone(),
                Functions = new Dictionary<string, List<IFunction>>(Functions, StringComparerProvider.Get(_caseSettings.IsFunctionNameCaseSensitive)),
            };

            foreach (var parameter in Parameters)
            {
                context.Parameters.Add(parameter.Key, parameter.Value.Clone());
            }

            context._localParameters.UnionWith(_localParameters);

            foreach (var child in Children)
            {
                var clonedChild = child.Clone();
                clonedChild.Parent = context;
                context.Children.Add(clonedChild);
            }

            context.Seed = Seed;
            context.Simulation = Simulation;
            context.Randomizer = Randomizer.Clone();
            context.FunctionArguments = FunctionArguments.ToDictionary(d => d.Key, d => d.Value?.ToList());
            context.FunctionsBody = FunctionsBody.ToDictionary(d => d.Key, d => d.Value);
            context.ContextEntities = ContextEntities;
            context.CircuitContext = CircuitContext;

            context.Evaluator = new Evaluator(context, Evaluator.ExpressionValueProvider);

            return context;
        }

        public EvaluationContext Find(string entityName)
        {
            if (_cache.TryGetValue(entityName, out var context))
            {
                return context;
            }

            foreach (var child in Children)
            {
                var res = child.Find(entityName);

                if (res != null)
                {
                    _cache.TryAdd(entityName, res);
                    return res;
                }
            }

            if (ContextEntities.Any(entity => entity.Name == entityName))
            {
                return this;
            }

            return null;
        }

        public void AddFunction(string functionName, List<string> arguments, string body)
        {
            if (functionName == null)
            {
                throw new ArgumentNullException(nameof(functionName));
            }

            if (arguments == null)
            {
                throw new ArgumentNullException(nameof(arguments));
            }

            if (body == null)
            {
                throw new ArgumentNullException(nameof(body));
            }

            IFunctionFactory factory = new FunctionFactory();
            AddFunction(functionName, body, arguments, factory.Create(functionName, arguments, body));
        }

        public void AddFunction(string functionName, string body, List<string> arguments, IFunction function)
        {
            if (!Functions.ContainsKey(functionName))
            {
                Functions[functionName] = new List<IFunction>();
                FunctionsBody[functionName] = body;
                FunctionArguments[functionName] = arguments;
            }

            var overridenFunction = Functions[functionName].SingleOrDefault(f => f.ArgumentsCount == function.ArgumentsCount);

            if (overridenFunction != null)
            {
                Functions[functionName].Remove(overridenFunction);
            }

            Functions[functionName].Add(function);
        }

        public bool HaveSpiceProperties(string expression)
        {
            return ExpressionFeaturesReader.HaveSpiceProperties(expression, this);
        }

        public bool HaveFunctions(string expression)
        {
            return ExpressionFeaturesReader.HaveFunctions(expression, this);
        }

        public bool HaveFunction(string expression, string functionName)
        {
            return ExpressionFeaturesReader.HaveFunction(expression, functionName, this);
        }

        public List<string> GetExpressionParameters(string expression, bool @throw)
        {
            return ExpressionFeaturesReader.GetParameters(expression, this, @throw).ToList();
        }

        public EvaluationContext GetSimulationContext(ISimulationWithEvents simulation)
        {
            if (simulation != null && Simulation == simulation)
            {
                return this;
            }

            if (Parent != null)
            {
                var parentContext = Parent.GetSimulationContext(simulation);
                var index = Parent.Children.IndexOf(this);
                if (index >= 0 && index < parentContext.Children.Count)
                {
                    return parentContext.Children[index];
                }
            }

            return _simulationEvaluationContexts.GetContext(simulation);
        }

        internal EvaluationContext Parent { get; private set; }

        internal EvaluationContext GetAncestor(int depth)
        {
            EvaluationContext current = this;
            for (int i = 0; i < depth && current != null; i++)
            {
                current = current.Parent;
            }

            return current;
        }

        public void SetEntities(Circuit contextEntities)
        {
            ContextEntities = contextEntities;
        }

        protected void SetParameter(string parameterName, string expression, Expression parameter)
        {
            _localParameters.Add(parameterName);
            ApplyParameter(parameterName, expression, parameter);
        }

        private void SetScopedParameter(string parameterName, string expression)
        {
            if (parameterName == null)
            {
                throw new ArgumentNullException(nameof(parameterName));
            }

            if (expression == null)
            {
                throw new ArgumentNullException(nameof(expression));
            }

            _localParameters.Add(parameterName);
            ApplyParameter(parameterName, expression, new ScopedExpression(expression, parentDepth: 1), Parent);
        }

        private void ApplyParameter(
            string parameterName,
            string expression,
            Expression parameter,
            EvaluationContext dependencyContext = null)
        {
            Parameters[parameterName] = parameter;
            ExpressionRegistry.AddOrUpdate(parameterName, parameter);

            if (expression != null)
            {
                var featureContext = dependencyContext ?? this;
                var expressionParameters = ExpressionFeaturesReader.GetParameters(expression, featureContext, false).ToList();
                ExpressionRegistry.AddOrUpdateParameterDependencies(parameterName, expressionParameters);
            }

            // Children copy all visible parameters, but a local declaration shadows
            // updates from this scope for that child's entire subtree.
            foreach (var child in Children)
            {
                if (!child._localParameters.Contains(parameterName))
                {
                    var childParameter = parameter is ScopedExpression scoped
                        ? scoped.ForChild()
                        : parameter.Clone();
                    child.ApplyParameter(parameterName, expression, childParameter, dependencyContext);
                }
            }
        }

        private bool ExpressionReferencesParameter(string expression, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(expression))
            {
                return false;
            }

            if (Parameters.Comparer.Equals(parameterName, expression.Trim()))
            {
                return true;
            }

            try
            {
                var compatibility = CircuitContext?.ReaderSettings?.Compatibility ?? CompatibilityOptions.None;
                var node = Parser.Parse(Lexer.FromString(expression, compatibility));
                return NodeReferencesVariable(node, parameterName);
            }
            catch (Exception)
            {
                return false;
            }
        }

        private bool NodeReferencesVariable(Node node, string parameterName)
        {
            switch (node)
            {
                case VariableNode vn:
                    return vn.NodeType == NodeTypes.Variable
                        && Parameters.Comparer.Equals(vn.Name, parameterName);

                case UnaryOperatorNode un:
                    return NodeReferencesVariable(un.Argument, parameterName);

                case BinaryOperatorNode bn:
                    return NodeReferencesVariable(bn.Left, parameterName)
                        || NodeReferencesVariable(bn.Right, parameterName);

                case TernaryOperatorNode tn:
                    return NodeReferencesVariable(tn.Condition, parameterName)
                        || NodeReferencesVariable(tn.IfTrue, parameterName)
                        || NodeReferencesVariable(tn.IfFalse, parameterName);

                case FunctionNode fn:
                    for (int i = 0; i < fn.Arguments.Count; i++)
                    {
                        if (NodeReferencesVariable(fn.Arguments[i], parameterName))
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
