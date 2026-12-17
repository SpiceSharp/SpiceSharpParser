using System.Collections.Generic;
using SpiceSharp.Components;
using SpiceSharpParser.Common;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Evaluation;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Exporters.CurrentExports;
using SpiceSharpParser.Models.Netlist.Spice.Objects;
using SpiceSharpParser.Models.Netlist.Spice.Objects.Parameters;

namespace SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Exporters
{
    public class CurrentExporter : Exporter
    {
        public virtual ICollection<string> CreatedTypes => new List<string> { "i", "ir", "ii", "im", "idb", "ip" };

        public override Export CreateExport(string name, string type, ParameterCollection parameters, EvaluationContext context, SpiceNetlistCaseSensitivitySettings caseSettings)
        {
            if (parameters.Count != 1 || (!(parameters[0] is VectorParameter) && !(parameters[0] is SingleParameter)))
            {
                throw new SpiceSharpParserException("Current exports should have a single parameter or vector parameter", parameters.LineInfo);
            }

            // Get the nodes
            string componentIdentifier;
            if (parameters[0] is VectorParameter vector)
            {
                switch (vector.Elements.Count)
                {
                    case 0:
                        throw new SpiceSharpParserException("Node expected", parameters.LineInfo);
                    case 1:
                        componentIdentifier = context.NameGenerator.GenerateObjectName(vector.Elements[0].Value);
                        break;

                    default:
                        throw new SpiceSharpParserException("Too many nodes specified", parameters.LineInfo);
                }
            }
            else
            {
                componentIdentifier = context.NameGenerator.GenerateObjectName(parameters.Get(0).Value);
            }

            bool isFet = IsFieldEffectTransistor(context, componentIdentifier);
            Export export = null;
            switch (type.ToLower())
            {
                case "i": export = new CurrentExport(name, context.Simulation, componentIdentifier, isFet); break;
                case "ir": export = new CurrentRealExport(name, context.Simulation, componentIdentifier, isFet); break;
                case "ii": export = new CurrentImaginaryExport(name, context.Simulation, componentIdentifier); break;
                case "im": export = new CurrentMagnitudeExport(name, context.Simulation, componentIdentifier); break;
                case "idb": export = new CurrentDecibelExport(name, context.Simulation, componentIdentifier); break;
                case "ip": export = new CurrentPhaseExport(name, context.Simulation, componentIdentifier); break;
            }

            return export;
        }

        private static bool IsFieldEffectTransistor(EvaluationContext context, string componentIdentifier)
        {
            if (context?.CircuitContext == null
                || !context.CircuitContext.FindObject(componentIdentifier, out var entity))
            {
                return false;
            }

            return entity is Mosfet1 || entity is Mosfet2 || entity is Mosfet3 || entity is JFET;
        }
    }
}