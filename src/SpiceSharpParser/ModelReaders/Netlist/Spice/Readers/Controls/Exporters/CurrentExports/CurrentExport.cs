using SpiceSharp.Simulations;
using SpiceSharpParser.Common;

namespace SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Exporters.CurrentExports
{
    /// <summary>
    /// Current export.
    /// </summary>
    public class CurrentExport : Export
    {
        private readonly bool _allowDrainCurrentFallback;
        private RealPropertyExport _drainCurrent;

        /// <summary>
        /// Initializes a new instance of the <see cref="CurrentExport"/> class.
        /// </summary>
        /// <param name="name">Name of export.</param>
        /// <param name="simulation">A simulation.</param>
        /// <param name="source">A name of current source.</param>
        public CurrentExport(string name, ISimulationWithEvents simulation, string source)
            : this(name, simulation, source, false)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CurrentExport"/> class.
        /// </summary>
        /// <param name="name">Name of export.</param>
        /// <param name="simulation">A simulation.</param>
        /// <param name="source">A name of current source.</param>
        /// <param name="allowDrainCurrentFallback">Whether the FET drain current property can be used as a fallback.</param>
        public CurrentExport(string name, ISimulationWithEvents simulation, string source, bool allowDrainCurrentFallback)
            : base(simulation)
        {
            _allowDrainCurrentFallback = allowDrainCurrentFallback;
            Name = name ?? throw new System.NullReferenceException(nameof(name));
            Source = source ?? throw new System.NullReferenceException(nameof(source));

            if (simulation is FrequencySimulation)
            {
                ExportImpl = new ComplexPropertyExport(simulation, source, "i");
            }
            else
            {
                ExportRealImpl = new RealPropertyExport(simulation, source, "i");
            }
        }

        /// <summary>
        /// Gets the main node.
        /// </summary>
        public string Source { get; }

        /// <summary>
        /// Gets the quantity unit.
        /// </summary>
        public override string QuantityUnit => "Current (A)";

        /// <summary>
        /// Gets the real exporter.
        /// </summary>
        protected RealPropertyExport ExportRealImpl { get; }

        /// <summary>
        /// Gets the complex exporter.
        /// </summary>
        protected ComplexPropertyExport ExportImpl { get; }

        /// <summary>
        /// Extracts the current value.
        /// </summary>
        /// <returns>
        /// A current value at the source.
        /// </returns>
        public override double Extract()
        {
            if (ExportRealImpl != null)
            {
                if (ExportRealImpl.IsValid)
                {
                    return ExportRealImpl.Value;
                }

                if (_allowDrainCurrentFallback)
                {
                    // SpiceSharp exposes FET drain current as "id" instead of "i".
                    _drainCurrent ??= new RealPropertyExport(Simulation, Source, "id");
                    if (_drainCurrent.IsValid)
                    {
                        return _drainCurrent.Value;
                    }
                }
            }
            else if (ExportImpl.IsValid)
            {
                return ExportImpl.Value.Real;
            }

            if (ExceptionsEnabled)
            {
                throw new SpiceSharpParserException($"Current export {Name} is invalid");
            }

            return double.NaN;
        }
    }
}
