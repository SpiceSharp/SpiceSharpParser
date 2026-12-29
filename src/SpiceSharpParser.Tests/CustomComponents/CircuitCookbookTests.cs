using System;
using System.Collections.Generic;
using System.IO;
using SpiceSharpParser.CustomComponents;
using SpiceSharpParser.Testing;
using Xunit;

namespace SpiceSharpParser.Tests.CustomComponents
{
    public class CircuitCookbookTests
    {
        private readonly ITestOutputHelper output;

        public CircuitCookbookTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        public static IEnumerable<object[]> Cases
        {
            get
            {
                yield return CookbookCase(
                    "pure-spice",
                    "loaded-voltage-divider",
                    "loaded-voltage-divider.cir",
                    false,
                    Expected("direct_loaded_voltage", 0.84, 0.87),
                    Expected("buffer_base_voltage", 2.94, 2.99),
                    Expected("buffered_loaded_voltage", 2.31, 2.37),
                    Expected("direct_droop", 0.69, 0.74),
                    Expected("buffered_droop", 0.010, 0.020),
                    Expected("direct_output_resistance", 6.9e3, 7.4e3),
                    Expected("buffered_output_resistance", 100.0, 200.0),
                    Expected("droop_improvement", 40.0, 60.0));

                yield return CookbookCase(
                    "pure-spice",
                    "diode-envelope-detector",
                    "diode-envelope-detector.cir",
                    false,
                    Expected("input_positive_peak", 2.98, 3.01),
                    Expected("detected_high", 2.15, 2.25),
                    Expected("detected_low", 0.38, 0.48),
                    Expected("high_peak_error", 0.74, 0.85),
                    Expected("envelope_swing", 1.70, 1.85),
                    Expected("carrier_ripple", 0.07, 0.12),
                    Expected("peak_diode_current", 1.5e-3, 3.5e-3));

                yield return CookbookCase(
                    "pure-spice",
                    "astable-led-flasher",
                    "astable-led-flasher.cir",
                    false,
                    Expected("period_q1", 0.50, 0.56),
                    Expected("period_q2", 0.50, 0.56),
                    Expected("blink_frequency", 1.75, 2.05),
                    Expected("led1_peak_current", 8.5e-3, 9.7e-3),
                    Expected("led2_peak_current", 8.5e-3, 9.7e-3),
                    Expected("led1_average_current", 4.2e-3, 5.3e-3),
                    Expected("collector_low", 0.02, 0.08),
                    Expected("collector_high", 3.3, 3.7),
                    Expected("base_reverse_peak", -2.9, -2.5));

                yield return CookbookCase(
                    "pure-spice",
                    "rectifier-power-supply",
                    "rectifier-power-supply.cir",
                    false,
                    Expected("reservoir_light_avg", 14.0, 17.0),
                    Expected("output_light_avg", 8.7, 9.5),
                    Expected("output_loaded_avg", 8.5, 9.5),
                    Expected("reservoir_loaded_ripple", 0.1, 1.5),
                    Expected("output_loaded_ripple", 0.0, 0.5),
                    Expected("load_regulation", -0.1, 0.5));

                yield return CookbookCase(
                    "pure-spice",
                    "pwm-dac",
                    "pwm-dac.cir",
                    false,
                    Expected("output_average", 1.95, 2.05),
                    Expected("first_pole_ripple", 0.01, 0.2),
                    Expected("output_ripple", 0.0, 0.01),
                    Expected("settling_time", 3e-3, 10e-3));

                yield return CookbookCaseWithFourier(
                    "pure-spice",
                    "bjt-audio-preamplifier",
                    "bjt-audio-preamplifier.cir",
                    false,
                    new FourierExpectation(0.0, 0.5),
                    Expected("collector_bias", 4.5, 6.5),
                    Expected("base_bias", 1.9, 2.3),
                    Expected("emitter_bias", 1.2, 1.7),
                    Expected("gain_20hz", 11.0, 16.0),
                    Expected("gain_1khz", 14.0, 20.0),
                    Expected("gain_20khz", 14.0, 20.0),
                    Expected("gain_1mhz", 13.0, 20.0),
                    Expected("lower_3db", 10.0, 20.0),
                    Expected("upper_3db", 2e6, 8e6),
                    Expected("output_pp", 0.55, 0.80),
                    Expected("output_average", -0.010, 0.010));

                yield return CookbookCaseWithFourier(
                    "pure-spice",
                    "bjt-class-ab-audio-amplifier",
                    "bjt-class-ab-audio-amplifier.cir",
                    false,
                    new FourierExpectation(0.0, 0.5),
                    Expected("idle_current", 0.080, 0.120),
                    Expected("dc_offset", -0.010, 0.010),
                    Expected("top_bias", 0.70, 0.80),
                    Expected("bot_bias", -0.80, -0.70),
                    Expected("gain_20hz", 0.70, 0.76),
                    Expected("gain_1khz", 0.70, 0.76),
                    Expected("gain_20khz", 0.70, 0.76),
                    Expected("speaker_pp", 8.2, 9.0),
                    Expected("speaker_rms", 2.9, 3.2),
                    Expected("speaker_avg", -0.010, 0.010));

                yield return CookbookCaseWithFourier(
                    "pure-spice",
                    "opamp-baxandall-tone-control",
                    "opamp-baxandall-tone-control.cir",
                    false,
                    new FourierExpectation(0.0, 0.15),
                    Expected("inv_dc", -0.005, 0.005),
                    Expected("out_dc", -0.005, 0.005),
                    Expected("gain_20hz", 4.4, 5.2),
                    Expected("gain_40hz", 4.0, 4.7),
                    Expected("gain_100hz", 2.6, 3.2),
                    Expected("gain_1khz", 0.78, 0.92),
                    Expected("gain_10khz", 2.2, 2.7),
                    Expected("gain_20khz", 2.5, 3.1),
                    Expected("out_pp", 1.55, 1.85),
                    Expected("out_avg", -0.025, 0.025));

                yield return CookbookCaseWithFourier(
                    "pure-spice",
                    "guitar-diode-overdrive-clipper",
                    "guitar-diode-overdrive-clipper.cir",
                    false,
                    new FourierExpectation(15.0, 22.0),
                    Expected("out_dc", -0.005, 0.005),
                    Expected("fb_dc", -0.005, 0.005),
                    Expected("gain_80hz", 1.4, 1.8),
                    Expected("gain_200hz", 2.8, 3.5),
                    Expected("gain_720hz", 7.2, 8.3),
                    Expected("gain_1khz", 8.1, 9.2),
                    Expected("gain_10khz", 3.3, 4.1),
                    Expected("out_pp", 1.25, 1.45),
                    Expected("out_pos_peak", 0.62, 0.72),
                    Expected("out_neg_peak", -0.72, -0.62));

                yield return CookbookCase(
                    "pure-spice",
                    "rc-sensor-input-filter",
                    "rc-sensor-input-filter.cir",
                    false,
                    Expected("gain_100hz", 0.96, 1.01),
                    Expected("gain_cutoff", 0.68, 0.73),
                    Expected("gain_10khz", 0.14, 0.18),
                    Expected("cutoff_frequency", 1.45e3, 1.70e3),
                    Expected("high_clamp_voltage", 3.65, 3.95),
                    Expected("upper_clamp_current", 90e-6, 140e-6),
                    Expected("low_clamp_voltage", -0.65, -0.40),
                    Expected("lower_clamp_current", 120e-6, 180e-6),
                    Expected("high_settling_time", 1.08e-3, 1.18e-3));

                yield return CookbookCase(
                    "pure-spice",
                    "bjt-relay-driver",
                    "bjt-relay-driver.cir",
                    false,
                    Expected("coil_on_current", 0.094, 0.102),
                    Expected("collector_on_voltage", 0.04, 0.16),
                    Expected("base_drive_current", 3.8e-3, 4.6e-3),
                    Expected("collector_flyback_peak", 12.5, 13.1),
                    Expected("flyback_peak_current", 0.094, 0.103),
                    Expected("coil_current_1ms_after", 0.020, 0.032),
                    Expected("release_decay", 0.60e-3, 0.90e-3));

                yield return CookbookCase(
                    "pure-spice",
                    "active-anti-alias-filter",
                    "active-anti-alias-filter.cir",
                    false,
                    Expected("gain_100hz", 0.97, 1.01),
                    Expected("gain_1khz", 0.74, 0.82),
                    Expected("gain_10khz", 0.030, 0.042),
                    Expected("first_stage_10khz", 0.15, 0.18),
                    Expected("filter_3db", 1.10e3, 1.35e3),
                    Expected("output_final", 0.995, 1.002),
                    Expected("output_peak", 0.995, 1.002),
                    Expected("settling_delay", 0.28e-3, 0.38e-3));

                yield return CookbookCase(
                    "pure-spice",
                    "transmission-line-termination",
                    "transmission-line-termination.cir",
                    false,
                    Expected("propagation_delay", 19.5e-9, 20.5e-9),
                    Expected("unmatched_first_peak", 8.0, 8.6),
                    Expected("unmatched_late_average", 6.2, 6.8),
                    Expected("matched_level", 4.0, 4.3),
                    Expected("matched_peak", 4.0, 4.3),
                    Expected("source_end_first_step", 4.0, 4.3),
                    Expected("source_end_after_echo", 5.3, 5.8));

                yield return CookbookCase(
                    "custom-components",
                    "ideal-diode-power-or",
                    "ideal-diode-power-or.cir",
                    true,
                    Expected("primary_output_avg", 11.75, 11.9),
                    Expected("backup_output_avg", 11.2, 11.4),
                    Expected("failover_min", 11.2, 11.4),
                    Expected("recovered_output_avg", 11.75, 11.9),
                    Expected("backup_standby_current", -10e-9, 10e-9),
                    Expected("backup_active_current", 0.9, 0.98),
                    Expected("primary_reverse_current", -100e-9, 0.0));

                yield return CookbookCase(
                    "custom-components",
                    "simple-pll",
                    "simple-pll.cir",
                    true,
                    Expected("reference_period", 665e-6, 669e-6),
                    Expected("vco_period", 650e-6, 685e-6),
                    Expected("control_average", 0.45, 0.55),
                    Expected("control_ripple", 0.0, 0.08),
                    Expected("vco_amplitude", 1.95, 2.05));

                yield return CookbookCaseWithFourier(
                    "custom-components",
                    "tube-push-pull-hifi-amplifier",
                    "tube-push-pull-hifi-amplifier.cir",
                    true,
                    new FourierExpectation(0.0, 0.2),
                    Expected("pre_plate_bias", 130.0, 165.0),
                    Expected("pi_plate_a_bias", 265.0, 300.0),
                    Expected("pi_plate_b_bias", 265.0, 300.0),
                    Expected("out_plate_bias", 325.0, 355.0),
                    Expected("out_screen_bias", 240.0, 270.0),
                    Expected("out_cathode_bias", 15.0, 19.0),
                    Expected("out_plate_current", 65e-3, 82e-3),
                    Expected("gain_20hz", 17.0, 20.0),
                    Expected("gain_1khz", 17.0, 20.0),
                    Expected("gain_20khz", 16.5, 19.5),
                    Expected("lower_3db", 1.5, 6.0),
                    Expected("upper_3db", 70e3, 180e3),
                    Expected("speaker_pp", 17.5, 19.2),
                    Expected("speaker_avg", -0.050, 0.050));

                yield return CookbookCaseWithFourier(
                    "custom-components",
                    "tube-300b-set-hifi-amplifier",
                    "tube-300b-set-hifi-amplifier.cir",
                    true,
                    new FourierExpectation(1.5, 3.5),
                    Expected("pre_plate_bias", 130.0, 165.0),
                    Expected("drv_plate_bias", 215.0, 255.0),
                    Expected("out_plate_bias", 290.0, 312.0),
                    Expected("out_cathode_bias", 57.0, 65.0),
                    Expected("out_plate_current", 57e-3, 65e-3),
                    Expected("gain_20hz", 9.5, 11.5),
                    Expected("gain_1khz", 9.0, 11.5),
                    Expected("gain_20khz", 8.5, 10.8),
                    Expected("lower_3db", 3.5, 9.0),
                    Expected("upper_3db", 35e3, 65e3),
                    Expected("speaker_pp", 9.5, 11.0),
                    Expected("speaker_avg", -0.060, 0.060));

                yield return CookbookCaseWithFourier(
                    "custom-components",
                    "tube-riaa-phono-preamp",
                    "tube-riaa-phono-preamp.cir",
                    true,
                    new FourierExpectation(0.0, 0.1),
                    Expected("stage1_plate_bias", 165.0, 188.0),
                    Expected("stage1_cathode_bias", 1.30, 1.55),
                    Expected("stage1_plate_current", 0.85e-3, 1.05e-3),
                    Expected("stage2_plate_bias", 165.0, 188.0),
                    Expected("stage2_cathode_bias", 1.30, 1.55),
                    Expected("stage2_plate_current", 0.85e-3, 1.05e-3),
                    Expected("gain_20hz", 770.0, 850.0),
                    Expected("gain_50hz", 590.0, 655.0),
                    Expected("gain_100hz", 380.0, 420.0),
                    Expected("gain_500hz", 112.0, 127.0),
                    Expected("gain_1khz", 82.0, 95.0),
                    Expected("gain_2122hz", 60.0, 68.0),
                    Expected("gain_10khz", 17.5, 19.6),
                    Expected("gain_20khz", 8.8, 10.0),
                    Expected("out_pp", 0.84, 0.92),
                    Expected("out_avg", -0.020, 0.020));

                yield return CookbookCaseWithFourier(
                    "custom-components",
                    "tube-guitar-overdrive-preamp",
                    "tube-guitar-overdrive-preamp.cir",
                    true,
                    new FourierExpectation(28.0, 44.0),
                    Expected("stage1_plate_bias", 172.0, 195.0),
                    Expected("stage1_cathode_bias", 1.35, 1.60),
                    Expected("stage2_plate_bias", 172.0, 195.0),
                    Expected("stage2_cathode_bias", 1.35, 1.60),
                    Expected("follower_cathode_bias", 178.0, 198.0),
                    Expected("follower_current", 1.70e-3, 2.05e-3),
                    Expected("gain_100hz", 380.0, 440.0),
                    Expected("gain_500hz", 170.0, 205.0),
                    Expected("gain_1khz", 158.0, 192.0),
                    Expected("gain_4khz", 290.0, 345.0),
                    Expected("gain_10khz", 230.0, 280.0),
                    Expected("out_pp", 32.0, 40.0),
                    Expected("out_pos_peak", 18.0, 23.0),
                    Expected("out_neg_peak", -18.0, -13.0),
                    Expected("grid2_pos_peak", 1.45, 1.60));

                yield return CookbookCaseWithFourier(
                    "pure-spice",
                    "jfet-fetzer-valve-preamp",
                    "jfet-fetzer-valve-preamp.cir",
                    false,
                    new FourierExpectation(3.2, 4.4),
                    Expected("drain_dc", 3.6, 4.2),
                    Expected("source_dc", 0.50, 0.65),
                    Expected("gate_dc", -0.01, 0.01),
                    Expected("gain_40hz", 5.8, 7.1),
                    Expected("gain_100hz", 8.4, 9.9),
                    Expected("gain_1khz", 14.5, 17.0),
                    Expected("gain_20khz", 14.8, 17.2),
                    Expected("out_pp", 2.9, 3.4),
                    Expected("out_pos_peak", 1.35, 1.65),
                    Expected("out_neg_peak", -1.80, -1.50));
            }
        }

        [Theory]
        [MemberData(nameof(Cases))]
        public void CookbookCircuit_CompilesRunsPlotsAndMeetsDocumentedMeasurements(
            string track,
            string directory,
            string fileName,
            bool useCustomComponents,
            MeasurementExpectation[] expectations,
            FourierExpectation fourierExpectation)
        {
            string path = FindRepositoryFile(
                "circuits",
                "cookbook",
                track,
                directory,
                fileName);
            var options = new SpiceCompileOptions();
            if (useCustomComponents)
            {
                options.Dialect = SpiceDialect.LTspice;
                options.ConfigureReader = settings => settings.UseCustomComponents();
            }

            SpiceCompilationResult result = SpiceCompiler.CompileFile(path, options);

            Assert.True(result.Success, string.Join(Environment.NewLine, result.Diagnostics));
            Assert.NotNull(result.Model);
            SpiceSimulationTestHelper.RunSimulations(result.Model);
            Assert.Single(result.Model.XyPlots);

            var failures = new List<string>();
            foreach (MeasurementExpectation expectation in expectations)
            {
                double actual = SpiceNetlistAssertions
                    .AssertMeasurementSuccess(result.Model, expectation.Name)
                    .Value;
                this.output.WriteLine(
                    "{0}/{1}: {2}={3:R}",
                    track,
                    directory,
                    expectation.Name,
                    actual);
                if (actual < expectation.Minimum || actual > expectation.Maximum)
                {
                    failures.Add(string.Format(
                        "{0}={1:R} is outside [{2:R}, {3:R}]",
                        expectation.Name,
                        actual,
                        expectation.Minimum,
                        expectation.Maximum));
                }
            }

            if (fourierExpectation == null)
            {
                Assert.Empty(result.Model.FourierAnalyses);
            }
            else
            {
                var fourier =
                    SpiceNetlistAssertions.AssertSingleSuccessfulFourierResult(result.Model);
                double actualThd = fourier.TotalHarmonicDistortionPercent;
                this.output.WriteLine(
                    "{0}/{1}: fourier_thd_percent={2:R}",
                    track,
                    directory,
                    actualThd);
                if (actualThd < fourierExpectation.MinimumThdPercent ||
                    actualThd > fourierExpectation.MaximumThdPercent)
                {
                    failures.Add(string.Format(
                        "fourier_thd_percent={0:R} is outside [{1:R}, {2:R}]",
                        actualThd,
                        fourierExpectation.MinimumThdPercent,
                        fourierExpectation.MaximumThdPercent));
                }
            }

            Assert.True(failures.Count == 0, string.Join(Environment.NewLine, failures));
        }

        private static object[] CookbookCase(
            string track,
            string directory,
            string fileName,
            bool useCustomComponents,
            params MeasurementExpectation[] expectations)
        {
            return new object[]
            {
                track,
                directory,
                fileName,
                useCustomComponents,
                expectations,
                null,
            };
        }

        private static object[] CookbookCaseWithFourier(
            string track,
            string directory,
            string fileName,
            bool useCustomComponents,
            FourierExpectation fourierExpectation,
            params MeasurementExpectation[] expectations)
        {
            return new object[]
            {
                track,
                directory,
                fileName,
                useCustomComponents,
                expectations,
                fourierExpectation,
            };
        }

        private static MeasurementExpectation Expected(
            string name,
            double minimum,
            double maximum)
        {
            return new MeasurementExpectation(name, minimum, maximum);
        }

        private static string FindRepositoryFile(params string[] pathSegments)
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null)
            {
                string candidate = Path.Combine(
                    directory.FullName,
                    Path.Combine(pathSegments));
                if (File.Exists(candidate))
                {
                    return candidate;
                }

                directory = directory.Parent;
            }

            throw new FileNotFoundException(
                "Could not locate repository cookbook circuit.",
                Path.Combine(pathSegments));
        }

        public sealed class MeasurementExpectation
        {
            public MeasurementExpectation(string name, double minimum, double maximum)
            {
                this.Name = name;
                this.Minimum = minimum;
                this.Maximum = maximum;
            }

            public string Name { get; }

            public double Minimum { get; }

            public double Maximum { get; }
        }

        public sealed class FourierExpectation
        {
            public FourierExpectation(double minimumThdPercent, double maximumThdPercent)
            {
                this.MinimumThdPercent = minimumThdPercent;
                this.MaximumThdPercent = maximumThdPercent;
            }

            public double MinimumThdPercent { get; }

            public double MaximumThdPercent { get; }
        }
    }
}
