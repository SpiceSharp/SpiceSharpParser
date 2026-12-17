using SpiceSharp;
using SpiceSharp.Simulations;
using SpiceSharpParser.Common;
using SpiceSharpParser.Common.Validation;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Exporters;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Fourier;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Measurements;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Plots;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Prints;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Context;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Evaluation;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Simulations;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Simulations.Configurations;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace SpiceSharpParser.ModelReaders.Netlist.Spice
{
    /// <summary>
    /// A result of reading a SPICE netlist model.
    /// </summary>
    public class SpiceSharpModel : ISpiceSharpModel
    {
        private readonly Dictionary<ISimulationWithEvents, List<MeasurementResult>> _currentMeasurements = new();

        public SpiceSharpModel(Circuit circuit, string title)
        {
            Circuit = circuit ?? throw new System.ArgumentNullException(nameof(circuit));
            Title = title;
        }

        /// <summary>
        /// Gets the title of the netlist.
        /// </summary>
        public string Title { get; }

        /// <summary>
        /// Gets or sets the circuit from the netlist.
        /// </summary>
        public Circuit Circuit { get; set; }

        /// <summary>
        /// Gets the list of simulation from the netlist.
        /// </summary>
        public List<ISimulationWithEvents> Simulations { get; } = new List<ISimulationWithEvents>();

        /// <summary>
        /// Gets the list of comments from the netlist.
        /// </summary>
        public List<string> Comments { get; } = new List<string>();

        /// <summary>
        /// Gets the list of exports from the netlist.
        /// </summary>
        public List<Export> Exports { get; } = new List<Export>();

        /// <summary>
        /// Gets the list of generated X-Y plots.
        /// </summary>
        public List<XyPlot> XyPlots { get; } = new List<XyPlot>();

        /// <summary>
        /// Gets the Monte Carlo Analysis results.
        /// </summary>
        public MonteCarloResult MonteCarloResult { get; } = new MonteCarloResult();

        /// <summary>
        /// Gets the list of generated prints.
        /// </summary>
        public List<Print> Prints { get; } = new List<Print>();

        /// <summary>
        /// Gets or sets the used random seed.
        /// </summary>
        public int? Seed { get; set; }

        /// <summary>
        /// Gets the measurement results from .MEAS/.MEASURE statements.
        /// Each key is the measurement name, and the list contains one result per simulation (sweep point).
        /// </summary>
        public ConcurrentDictionary<string, List<MeasurementResult>> Measurements { get; } = new ConcurrentDictionary<string, List<MeasurementResult>>();

        // Both .MEAS and .MEASURE register against the same simulation while reading the netlist.
        // Keep their ordered dependencies separate from the published history of all runs.
        internal List<MeasurementResult> GetCurrentMeasurements(ISimulationWithEvents simulation)
        {
            if (!_currentMeasurements.TryGetValue(simulation, out var results))
            {
                results = new List<MeasurementResult>();
                _currentMeasurements.Add(simulation, results);
                simulation.EventBeforeExecute += (_, _) => results.Clear();
            }

            return results;
        }

        /// <summary>
        /// Gets the Fourier analysis results from .FOUR statements.
        /// </summary>
        public List<FourierAnalysisResult> FourierAnalyses { get; } = new List<FourierAnalysisResult>();

        /// <summary>
        /// Gets the validation result.
        /// </summary>
        public ValidationEntryCollection ValidationResult { get; } = new ValidationEntryCollection();

        internal ISimulationPreparations SimulationPreparations { get; set; }

        internal SimulationConfiguration SimulationConfiguration { get; set; }

        internal EvaluationContext EvaluationContext { get; set; }
    }
}
