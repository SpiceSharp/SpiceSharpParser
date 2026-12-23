using SpiceSharp.Attributes;
using SpiceSharp.ParameterSets;

namespace SpiceSharpParser.CustomComponents.KorenTubes
{
    /// <summary>
    /// Parameters for a <see cref="KorenTriode"/>.
    /// Defaults match <c>KOREN_TRIODE</c> in <c>standard-analog.lib</c>.
    /// </summary>
    [GeneratedParameters]
    public partial class KorenTriodeParameters : ParameterSet<KorenTriodeParameters>
    {
        [ParameterName("mu"), ParameterInfo("Voltage amplification factor")]
        [GreaterThan(0), Finite]
        private double _mu = 100.0;

        [ParameterName("ex"), ParameterInfo("Space-charge power-law exponent")]
        [GreaterThan(0), Finite]
        private double _ex = 1.4;

        [ParameterName("kg1"), ParameterInfo("Plate current scale factor")]
        [GreaterThan(0), Finite]
        private double _kg1 = 1060.0;

        [ParameterName("kp"), ParameterInfo("Transition sharpness parameter")]
        [GreaterThan(0), Finite]
        private double _kp = 600.0;

        [ParameterName("kvb"), ParameterInfo("Knee voltage parameter")]
        [GreaterThanOrEquals(0), Finite]
        private double _kvb = 300.0;

        [ParameterName("vct"), ParameterInfo("Contact potential offset", Units = "V")]
        [Finite]
        private double _vct = 0.0;

        [ParameterName("ig1"), ParameterInfo("Positive grid current coefficient at +1 V", Units = "A/V^1.5")]
        [GreaterThanOrEquals(0), Finite]
        private double _ig1 = 500e-6;

        [ParameterName("cgk"), ParameterInfo("Grid-to-cathode capacitance", Units = "F")]
        [GreaterThanOrEquals(0), Finite]
        private double _cgk = 1.6e-12;

        [ParameterName("cgp"), ParameterInfo("Grid-to-plate (Miller) capacitance", Units = "F")]
        [GreaterThanOrEquals(0), Finite]
        private double _cgp = 1.6e-12;

        [ParameterName("cpk"), ParameterInfo("Plate-to-cathode capacitance", Units = "F")]
        [GreaterThanOrEquals(0), Finite]
        private double _cpk = 0.33e-12;

        [ParameterName("m"), ParameterInfo("Parallel section multiplier")]
        [GreaterThan(0), Finite]
        private double _parallelMultiplier = 1.0;
    }
}
