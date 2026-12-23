using SpiceSharp.Attributes;
using SpiceSharp.ParameterSets;

namespace SpiceSharpParser.CustomComponents.KorenTubes
{
    /// <summary>
    /// Parameters for a <see cref="KorenPentode"/>.
    /// Defaults match <c>KOREN_PENTODE</c> in <c>standard-analog.lib</c>.
    /// </summary>
    [GeneratedParameters]
    public partial class KorenPentodeParameters : ParameterSet<KorenPentodeParameters>
    {
        [ParameterName("mu"), ParameterInfo("Screen-grid amplification factor")]
        [GreaterThan(0), Finite]
        private double _mu = 10.8;

        [ParameterName("ex"), ParameterInfo("Space-charge power-law exponent")]
        [GreaterThan(0), Finite]
        private double _ex = 1.296;

        [ParameterName("kg1"), ParameterInfo("Plate current scale factor")]
        [GreaterThan(0), Finite]
        private double _kg1 = 650.0;

        [ParameterName("kg2"), ParameterInfo("Screen current scale factor")]
        [GreaterThan(0), Finite]
        private double _kg2 = 1629.0;

        [ParameterName("kp"), ParameterInfo("Transition sharpness parameter")]
        [GreaterThan(0), Finite]
        private double _kp = 114.0;

        [ParameterName("kvb"), ParameterInfo("Plate knee voltage parameter")]
        [GreaterThan(0), Finite]
        private double _kvb = 58.9;

        [ParameterName("vct"), ParameterInfo("Contact potential offset", Units = "V")]
        [Finite]
        private double _vct = 2.1;

        [ParameterName("ig1"), ParameterInfo("Positive control-grid current coefficient at +1 V", Units = "A/V^1.5")]
        [GreaterThanOrEquals(0), Finite]
        private double _ig1 = 1e-3;

        [ParameterName("cgk"), ParameterInfo("Control-grid-to-cathode capacitance", Units = "F")]
        [GreaterThanOrEquals(0), Finite]
        private double _cgk = 15e-12;

        [ParameterName("cgp"), ParameterInfo("Control-grid-to-plate capacitance", Units = "F")]
        [GreaterThanOrEquals(0), Finite]
        private double _cgp = 1.1e-12;

        [ParameterName("cpk"), ParameterInfo("Plate-to-cathode capacitance", Units = "F")]
        [GreaterThanOrEquals(0), Finite]
        private double _cpk = 8e-12;

        [ParameterName("m"), ParameterInfo("Parallel section multiplier")]
        [GreaterThan(0), Finite]
        private double _parallelMultiplier = 1.0;
    }
}
