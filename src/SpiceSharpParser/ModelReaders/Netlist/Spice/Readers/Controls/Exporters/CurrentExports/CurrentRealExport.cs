using SpiceSharp.Simulations;
using System;
using SpiceSharpParser.Common;

namespace SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Exporters.CurrentExports
{
    /// <summary>
    /// Real part of a complex current export.
    /// </summary>
    public class CurrentRealExport : Export
    {
        private readonly bool _allowDrainCurrentFallback;
        private RealPropertyExport _drainCurrent;

        /// <summary>
        /// Initializes a new instance of the <see cref="CurrentRealExport"/> class.
        /// </summary>
        /// <param name="name">Name of export.</param>
        /// <param name="simulation">A simulation</param>
        /// <param name="source">An identifier of source</param>
        public CurrentRealExport(string name, ISimulationWithEvents simulation, string source)
            : this(name, simulation, source, false)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CurrentRealExport"/> class.
        /// </summary>
        /// <param name="name">Name of export.</param>
        /// <param name="simulation">A simulation</param>
        /// <param name="source">An identifier of source</param>
        /// <param name="allowDrainCurrentFallback">Whether the FET drain current property can be used as a fallback.</param>
        public CurrentRealExport(string name, ISimulationWithEvents simulation, string source, bool allowDrainCurrentFallback)
            : base(simulation)
        {
            _allowDrainCurrentFallback = allowDrainCurrentFallback;
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Source = source ?? throw new ArgumentNullException(nameof(source));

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
        /// Gets the main node
        /// </summary>
        public string Source { get; }

        /// <summary>
        /// Gets the quantity unit
        /// </summary>
        public override string QuantityUnit => "Current (A)";

        /// <summary>
        /// Gets the real property export
        /// </summary>
        protected RealPropertyExport ExportRealImpl { get; }

        /// <summary>
        /// Gets the complex property export
        /// </summary>
        protected ComplexPropertyExport ExportImpl { get; }

        /// <summary>
        /// Extracts the current (real)
        /// </summary>
        /// <returns>
        /// The current value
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
                throw new SpiceSharpParserException($"Current real export {Name} is invalid");
            }

            return double.NaN;
        }
    }
}