using SpiceSharpParser.Models.Netlist.Spice;
using SpiceSharpParser.Models.Netlist.Spice.Objects.Parameters;

namespace SpiceSharpParser.ModelReaders.Netlist.Spice.Context.Sweeps
{
    /// <summary>
    /// A name qualified by .STEP PARAM. Only unqualified names can select a source.
    /// </summary>
    internal sealed class ExplicitParameterTarget : SingleParameter
    {
        public ExplicitParameterTarget(string name, SpiceLineInfo lineInfo)
            : base(name, lineInfo)
        {
        }

        public override SpiceObject Clone() => new ExplicitParameterTarget(Value, LineInfo);
    }
}
