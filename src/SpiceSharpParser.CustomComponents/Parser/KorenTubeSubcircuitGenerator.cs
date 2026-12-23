using System;
using System.Collections.Generic;
using SpiceSharp.Entities;
using SpiceSharpParser.Common;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Context;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.EntityGenerators.Components;
using SpiceSharpParser.Models.Netlist.Spice.Objects;
using SpiceSharpParser.Models.Netlist.Spice.Objects.Parameters;
using Component = SpiceSharp.Components.Component;

namespace SpiceSharpParser.CustomComponents
{
    /// <summary>
    /// Replaces <c>KOREN_TRIODE</c> and <c>KOREN_PENTODE</c> behavioral subcircuit expansions
    /// (including all 12 standard tubes in <c>standard-analog.lib</c> that delegate to them)
    /// with native C# <see cref="KorenTriode"/> and <see cref="KorenPentode"/> components
    /// when <see cref="CustomComponentReaderExtensions.UseCustomComponents"/> is enabled.
    /// </summary>
    public class KorenTubeSubcircuitGenerator : SubCircuitGenerator
    {
        private static readonly string[] TriodeParameterNames =
        {
            "mu", "ex", "kg1", "kp", "kvb", "vct", "ig1", "cgk", "cgp", "cpk",
        };

        private static readonly string[] PentodeParameterNames =
        {
            "mu", "ex", "kg1", "kg2", "kp", "kvb", "vct", "ig1", "cgk", "cgp", "cpk",
        };

        /// <inheritdoc />
        public override IEntity Generate(
            string componentIdentifier,
            string originalName,
            string type,
            ParameterCollection parameters,
            IReadingContext context)
        {
            if (TryGenerateNativeTube(componentIdentifier, parameters, context, out IEntity nativeTube))
            {
                return nativeTube;
            }

            return base.Generate(componentIdentifier, originalName, type, parameters, context);
        }

        private static bool TryGenerateNativeTube(
            string componentIdentifier,
            ParameterCollection parameters,
            IReadingContext context,
            out IEntity entity)
        {
            entity = null;
            if (parameters == null || context == null)
            {
                return false;
            }

            int assignmentTokenCount = GetAssignmentTokens(parameters, out List<AssignmentParameter> assignments);
            int subcircuitNameIndex = parameters.Count - assignmentTokenCount - 1;
            if (subcircuitNameIndex <= 0)
            {
                return false;
            }

            string subcircuitName = parameters.Get(subcircuitNameIndex).Value;
            bool isTriode = string.Equals(subcircuitName, "KOREN_TRIODE", StringComparison.OrdinalIgnoreCase);
            bool isPentode = !isTriode && string.Equals(subcircuitName, "KOREN_PENTODE", StringComparison.OrdinalIgnoreCase);
            if (!isTriode && !isPentode)
            {
                return false;
            }

            if (!context.AvailableSubcircuits.TryGetValue(subcircuitName, out SubCircuit definition) || definition == null)
            {
                return false;
            }

            int expectedPins = isTriode ? KorenTriode.PinCount : KorenPentode.PinCount;
            if (subcircuitNameIndex != expectedPins || definition.Pins.Count != expectedPins)
            {
                return false;
            }

            Component tube = isTriode
                ? (Component)new KorenTriode(componentIdentifier)
                : new KorenPentode(componentIdentifier);

            context.CreateNodes(tube, parameters.Take(expectedPins));

            IEqualityComparer<string> parameterComparer = StringComparerProvider.Get(
                context.ReaderSettings.CaseSensitivity.IsParameterNameCaseSensitive);
            var defaultParameters = new Dictionary<string, string>(parameterComparer);
            foreach (AssignmentParameter defaultParameter in definition.DefaultParameters)
            {
                defaultParameters[defaultParameter.Name] = defaultParameter.Value;
            }

            var instanceParameters = new Dictionary<string, string>(parameterComparer);
            for (int i = assignments.Count - 1; i >= 0; i--)
            {
                AssignmentParameter instanceParameter = assignments[i];
                instanceParameters[instanceParameter.Name] = instanceParameter.Value;
            }

            string[] parameterNames = isTriode ? TriodeParameterNames : PentodeParameterNames;
            for (int i = 0; i < parameterNames.Length; i++)
            {
                string paramName = parameterNames[i];
                if (instanceParameters.TryGetValue(paramName, out string instanceExpr))
                {
                    context.SetParameter(tube, paramName, instanceExpr);
                }
                else if (defaultParameters.TryGetValue(paramName, out string defaultExpr))
                {
                    context.SetParameter(tube, paramName, defaultExpr);
                }
            }

            if (instanceParameters.TryGetValue("m", out string mExpr))
            {
                context.SetParameter(tube, "m", mExpr);
            }

            entity = tube;
            return true;
        }

        private static int GetAssignmentTokens(ParameterCollection parameters, out List<AssignmentParameter> assignments)
        {
            int count = 0;
            assignments = new List<AssignmentParameter>();
            while (count < parameters.Count)
            {
                Parameter token = parameters[parameters.Count - count - 1];
                if (string.Equals(token.Value, "params:", StringComparison.OrdinalIgnoreCase))
                {
                    count++;
                    continue;
                }

                if (token is AssignmentParameter assignment)
                {
                    assignments.Add(assignment);
                    count++;
                }
                else
                {
                    break;
                }
            }

            return count;
        }
    }
}
