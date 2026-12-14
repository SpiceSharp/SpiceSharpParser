using System;
using System.Collections.Generic;
using SpiceSharpBehavioral.Parsers.Nodes;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Evaluation;
using Xunit;

namespace SpiceSharpParser.Tests.ModelReaders.Spice.Evaluation
{
    public class ResolverTests
    {
        [Fact]
        public void FunctionDoesNotRebindAnArgumentThatNamesAnotherParameter()
        {
            var resolver = new Resolver
            {
                VariableMap = new Dictionary<string, Node>(),
                FunctionMap = new Dictionary<string, ResolverFunction>
                {
                    ["first"] = new StaticResolverFunction(
                        "first", Node.Variable("x"), new[] { Node.Variable("x"), Node.Variable("y") }),
                },
            };

            var result = resolver.Resolve(Node.Function("first", new Node[] { Node.Variable("y"), 2 }));

            Assert.Equal(Node.Variable("y"), result);
            Assert.Empty(resolver.VariableMap);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void FunctionArgumentsRespectParameterCaseSensitivity(bool caseSensitive)
        {
            var comparer = caseSensitive ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase;
            var resolver = new Resolver
            {
                VariableMap = new Dictionary<string, Node>(comparer) { ["X"] = 10 },
                FunctionMap = new Dictionary<string, ResolverFunction>
                {
                    ["read"] = new StaticResolverFunction("read", Node.Variable("X"), new[] { Node.Variable("x") }),
                },
            };

            var result = resolver.Resolve(Node.Function("read", new Node[] { 2 }));

            Assert.Equal((Node)(caseSensitive ? 10 : 2), result);
            Assert.Equal((Node)10, resolver.Resolve(Node.Variable("X")));
            Assert.Single(resolver.VariableMap);
        }

        [Fact]
        public void FailedFunctionExpansionPreservesExistingAndUnboundVariables()
        {
            var variables = new Dictionary<string, Node> { ["x"] = 10 };
            var resolver = new Resolver
            {
                VariableMap = variables,
                FunctionMap = new Dictionary<string, ResolverFunction>
                {
                    ["fail"] = new StaticResolverFunction(
                        "fail", Node.Variable("missing"), new[] { Node.Variable("x"), Node.Variable("y") }),
                },
            };
            resolver.UnknownVariableFound += (_, e) =>
            {
                if (e.Node.Name == "missing")
                    throw new InvalidOperationException();
            };

            Assert.Throws<InvalidOperationException>(() => resolver.Resolve(Node.Function("fail", new Node[] { 1, 2 })));

            Assert.Same(variables, resolver.VariableMap);
            Assert.Single(variables);
            Assert.Equal((Node)10, resolver.Resolve(Node.Variable("x")));
            Assert.Equal(Node.Variable("y"), resolver.Resolve(Node.Variable("y")));
        }
    }
}
