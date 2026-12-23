using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using SpiceSharp;
using SpiceSharp.Entities;

namespace SpiceSharpParser.CustomComponents.Analog
{
    /// <summary>
    /// Provides reusable analog and mixed-signal models backed by
    /// <see cref="SpiceSubcircuitLibrary"/>.
    /// </summary>
    public sealed class AnalogSubcircuitLibrary
    {
        private const string EmbeddedResourceName =
            "SpiceSharpParser.CustomComponents.Analog.standard-analog.lib";

        private AnalogSubcircuitLibrary(SpiceSubcircuitLibrary library)
        {
            Library = library ?? throw new ArgumentNullException(nameof(library));
        }

        /// <summary>
        /// Gets the underlying general-purpose SPICE subcircuit library.
        /// </summary>
        public SpiceSubcircuitLibrary Library { get; }

        /// <summary>
        /// Loads the analog models embedded in the custom-components assembly.
        /// </summary>
        /// <param name="options">Compilation options, or null for defaults.</param>
        /// <returns>A reusable analog subcircuit library.</returns>
        public static AnalogSubcircuitLibrary LoadBuiltIn(SpiceCompileOptions options = null)
        {
            SpiceCompileOptions effectiveOptions = options ?? new SpiceCompileOptions
            {
                ConfigureReader = reader => reader.UseCustomComponents(),
            };

            Assembly assembly = typeof(AnalogSubcircuitLibrary).GetTypeInfo().Assembly;
            using (Stream stream = assembly.GetManifestResourceStream(EmbeddedResourceName))
            {
                if (stream == null)
                {
                    throw new InvalidOperationException(
                        $"The embedded analog subcircuit resource '{EmbeddedResourceName}' was not found.");
                }

                using (var reader = new StreamReader(stream))
                {
                    return new AnalogSubcircuitLibrary(
                        SpiceSubcircuitLibrary.LoadText(
                            reader.ReadToEnd(),
                            EmbeddedResourceName,
                            effectiveOptions));
                }
            }
        }

        /// <summary>
        /// Adds an analog sample/hold. SH high selects track mode; otherwise a rising
        /// CLK edge samples the differential input.
        /// </summary>
        public IReadOnlyList<IEntity> AddSampleHold(
            Circuit circuit,
            string instanceName,
            string positiveInputNode,
            string negativeInputNode,
            string clockNode,
            string sampleHoldNode,
            string outputNode,
            string commonNode,
            IReadOnlyDictionary<string, string> parameters = null)
        {
            return Library.AddInstance(
                circuit,
                "ANALOG_SAMPLE_HOLD",
                instanceName,
                new[]
                {
                    positiveInputNode,
                    negativeInputNode,
                    clockNode,
                    sampleHoldNode,
                    outputNode,
                    commonNode,
                },
                parameters);
        }

        /// <summary>
        /// Adds a four-quadrant operational transconductance amplifier with two
        /// differential input pairs and a current output.
        /// </summary>
        public IReadOnlyList<IEntity> AddOperationalTransconductanceAmplifier(
            Circuit circuit,
            string instanceName,
            string firstNegativeInputNode,
            string firstPositiveInputNode,
            string secondPositiveInputNode,
            string secondNegativeInputNode,
            string railNode,
            string outputNode,
            string commonNode,
            IReadOnlyDictionary<string, string> parameters = null)
        {
            IReadOnlyDictionary<string, string> effectiveParameters =
                ApplyOtaDependentDefaults(parameters);
            return Library.AddInstance(
                circuit,
                "ANALOG_OTA",
                instanceName,
                new[]
                {
                    firstNegativeInputNode,
                    firstPositiveInputNode,
                    secondPositiveInputNode,
                    secondNegativeInputNode,
                    railNode,
                    outputNode,
                    commonNode,
                },
                effectiveParameters);
        }

        /// <summary>
        /// Adds a voltage-controlled bidirectional varistor.
        /// </summary>
        public IReadOnlyList<IEntity> AddVoltageControlledVaristor(
            Circuit circuit,
            string instanceName,
            string positiveControlNode,
            string negativeControlNode,
            string outputNode,
            string commonNode,
            IReadOnlyDictionary<string, string> parameters = null)
        {
            return Library.AddInstance(
                circuit,
                "ANALOG_VARISTOR",
                instanceName,
                new[] { positiveControlNode, negativeControlNode, outputNode, commonNode },
                parameters);
        }

        /// <summary>
        /// Adds an LTspice-style voltage-controlled oscillator/modulator. MARK is the
        /// frequency at FM=1 V, SPACE is the frequency at FM=0 V, and AM sets amplitude.
        /// </summary>
        public IReadOnlyList<IEntity> AddModulator(
            Circuit circuit,
            string instanceName,
            string frequencyModulationNode,
            string amplitudeModulationNode,
            string outputNode,
            string commonNode,
            IReadOnlyDictionary<string, string> parameters = null)
        {
            return Library.AddInstance(
                circuit,
                "ANALOG_MODULATOR",
                instanceName,
                new[]
                {
                    frequencyModulationNode,
                    amplitudeModulationNode,
                    outputNode,
                    commonNode,
                },
                parameters);
        }

        /// <summary>
        /// Adds one ECC83 (12AX7) triode section in plate, grid, cathode order.
        /// </summary>
        public IReadOnlyList<IEntity> AddEcc83(
            Circuit circuit,
            string instanceName,
            string plateNode,
            string gridNode,
            string cathodeNode,
            IReadOnlyDictionary<string, string> parameters = null)
        {
            return Library.AddInstance(
                circuit, "ECC83", instanceName, new[] { plateNode, gridNode, cathodeNode }, parameters);
        }

        /// <summary>
        /// Adds one 12BH7A triode section in plate, grid, cathode order.
        /// </summary>
        public IReadOnlyList<IEntity> Add12Bh7A(
            Circuit circuit,
            string instanceName,
            string plateNode,
            string gridNode,
            string cathodeNode,
            IReadOnlyDictionary<string, string> parameters = null)
        {
            return Library.AddInstance(
                circuit, "12BH7A", instanceName, new[] { plateNode, gridNode, cathodeNode }, parameters);
        }

        /// <summary>
        /// Adds one ECC82 (12AU7 / 12AU7A) triode section in plate, grid, cathode order.
        /// </summary>
        public IReadOnlyList<IEntity> AddEcc82(
            Circuit circuit,
            string instanceName,
            string plateNode,
            string gridNode,
            string cathodeNode,
            IReadOnlyDictionary<string, string> parameters = null)
        {
            return Library.AddInstance(
                circuit, "ECC82", instanceName, new[] { plateNode, gridNode, cathodeNode }, parameters);
        }

        /// <summary>
        /// Adds one ECC81 (12AT7) triode section in plate, grid, cathode order.
        /// </summary>
        public IReadOnlyList<IEntity> AddEcc81(
            Circuit circuit,
            string instanceName,
            string plateNode,
            string gridNode,
            string cathodeNode,
            IReadOnlyDictionary<string, string> parameters = null)
        {
            return Library.AddInstance(
                circuit, "ECC81", instanceName, new[] { plateNode, gridNode, cathodeNode }, parameters);
        }

        /// <summary>
        /// Adds one 6SN7GT triode section in plate, grid, cathode order.
        /// </summary>
        public IReadOnlyList<IEntity> Add6Sn7Gt(
            Circuit circuit,
            string instanceName,
            string plateNode,
            string gridNode,
            string cathodeNode,
            IReadOnlyDictionary<string, string> parameters = null)
        {
            return Library.AddInstance(
                circuit, "6SN7GT", instanceName, new[] { plateNode, gridNode, cathodeNode }, parameters);
        }

        /// <summary>
        /// Adds one ECC88 (6DJ8 / 6922) triode section in plate, grid, cathode order.
        /// </summary>
        public IReadOnlyList<IEntity> AddEcc88(
            Circuit circuit,
            string instanceName,
            string plateNode,
            string gridNode,
            string cathodeNode,
            IReadOnlyDictionary<string, string> parameters = null)
        {
            return Library.AddInstance(
                circuit, "ECC88", instanceName, new[] { plateNode, gridNode, cathodeNode }, parameters);
        }

        /// <summary>
        /// Adds one 300B directly-heated power triode in plate, grid, cathode order.
        /// </summary>
        public IReadOnlyList<IEntity> Add300B(
            Circuit circuit,
            string instanceName,
            string plateNode,
            string gridNode,
            string cathodeNode,
            IReadOnlyDictionary<string, string> parameters = null)
        {
            return Library.AddInstance(
                circuit, "300B", instanceName, new[] { plateNode, gridNode, cathodeNode }, parameters);
        }

        /// <summary>
        /// Adds one EL84 (6BQ5) power pentode in plate, screen grid, control grid, cathode order.
        /// </summary>
        public IReadOnlyList<IEntity> AddEl84(
            Circuit circuit,
            string instanceName,
            string plateNode,
            string screenGridNode,
            string controlGridNode,
            string cathodeNode,
            IReadOnlyDictionary<string, string> parameters = null)
        {
            return Library.AddInstance(
                circuit, "EL84", instanceName, new[] { plateNode, screenGridNode, controlGridNode, cathodeNode }, parameters);
        }

        /// <summary>
        /// Adds one EL34 (6CA7) power pentode in plate, screen grid, control grid, cathode order.
        /// </summary>
        public IReadOnlyList<IEntity> AddEl34(
            Circuit circuit,
            string instanceName,
            string plateNode,
            string screenGridNode,
            string controlGridNode,
            string cathodeNode,
            IReadOnlyDictionary<string, string> parameters = null)
        {
            return Library.AddInstance(
                circuit, "EL34", instanceName, new[] { plateNode, screenGridNode, controlGridNode, cathodeNode }, parameters);
        }

        /// <summary>
        /// Adds one 6L6GC beam power tetrode in plate, screen grid, control grid, cathode order.
        /// </summary>
        public IReadOnlyList<IEntity> Add6L6Gc(
            Circuit circuit,
            string instanceName,
            string plateNode,
            string screenGridNode,
            string controlGridNode,
            string cathodeNode,
            IReadOnlyDictionary<string, string> parameters = null)
        {
            return Library.AddInstance(
                circuit, "6L6GC", instanceName, new[] { plateNode, screenGridNode, controlGridNode, cathodeNode }, parameters);
        }

        /// <summary>
        /// Adds one 6V6GT beam power tetrode in plate, screen grid, control grid, cathode order.
        /// </summary>
        public IReadOnlyList<IEntity> Add6V6Gt(
            Circuit circuit,
            string instanceName,
            string plateNode,
            string screenGridNode,
            string controlGridNode,
            string cathodeNode,
            IReadOnlyDictionary<string, string> parameters = null)
        {
            return Library.AddInstance(
                circuit, "6V6GT", instanceName, new[] { plateNode, screenGridNode, controlGridNode, cathodeNode }, parameters);
        }

        /// <summary>
        /// Adds one KT88 (6550) beam power tetrode in plate, screen grid, control grid, cathode order.
        /// </summary>
        public IReadOnlyList<IEntity> AddKt88(
            Circuit circuit,
            string instanceName,
            string plateNode,
            string screenGridNode,
            string controlGridNode,
            string cathodeNode,
            IReadOnlyDictionary<string, string> parameters = null)
        {
            return Library.AddInstance(
                circuit, "KT88", instanceName, new[] { plateNode, screenGridNode, controlGridNode, cathodeNode }, parameters);
        }

        private static IReadOnlyDictionary<string, string> ApplyOtaDependentDefaults(
            IReadOnlyDictionary<string, string> parameters)
        {
            if (parameters == null)
            {
                return parameters;
            }

            string outputLimit = null;
            foreach (KeyValuePair<string, string> parameter in parameters)
            {
                if (parameter.Key.Equals("IOUT", StringComparison.OrdinalIgnoreCase))
                {
                    outputLimit = parameter.Value;
                    break;
                }
            }

            if (outputLimit == null)
            {
                return parameters;
            }

            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, string> parameter in parameters)
            {
                result[parameter.Key] = parameter.Value;
            }

            if (!result.ContainsKey("ISRC"))
            {
                result["ISRC"] = outputLimit;
            }

            if (!result.ContainsKey("ISINK"))
            {
                result["ISINK"] = "-(" + outputLimit + ")";
            }

            return result;
        }
    }
}
