using System;
using System.IO;
using System.Linq;
using SpiceSharpParser.Testing;
using Xunit;

namespace SpiceSharpParser.Tests.CustomComponents
{
    public class TubeHiFiAmplifierTests
    {
        [Fact]
        public void PushPullEl34HiFiAmplifier_CancelsSecondHarmonicAndDeliversCleanPower()
        {
            string path = FindCookbookFile("tube-push-pull-hifi-amplifier", "tube-push-pull-hifi-amplifier.cir");
            SpiceCompilationResult result = SpiceCompiler.CompileFile(path);

            Assert.True(result.Success, string.Join(Environment.NewLine, result.Diagnostics));
            SpiceSimulationTestHelper.RunSimulations(result.Model);

            var fourier = SpiceNetlistAssertions.AssertSingleSuccessfulFourierResult(result.Model);
            var h = fourier.Harmonics.ToDictionary(item => item.HarmonicNumber);
            double f1Peak = h[1].Magnitude;
            double powerWatts = (f1Peak * f1Peak) / 16.0;
            double h2Percent = h[2].NormalizedMagnitude * 100.0;
            double h3Percent = h[3].NormalizedMagnitude * 100.0;
            double h4Percent = h[4].NormalizedMagnitude * 100.0;

            Assert.InRange(powerWatts, 4.8, 5.8);
            Assert.InRange(fourier.TotalHarmonicDistortionPercent, 0.0, 0.15);
            Assert.True(h2Percent < 0.02, $"Expected push-pull H2 cancellation (< 0.02%), got {h2Percent:F4}%.");
            Assert.True(h4Percent < 0.01, $"Expected push-pull H4 cancellation (< 0.01%), got {h4Percent:F4}%.");
            Assert.True(h3Percent > h2Percent, $"Expected odd H3 ({h3Percent:F4}%) to exceed cancelled H2 ({h2Percent:F4}%).");

            double gain20Hz = SpiceNetlistAssertions.AssertMeasurementSuccess(result.Model, "gain_20hz").Value;
            double gain1kHz = SpiceNetlistAssertions.AssertMeasurementSuccess(result.Model, "gain_1khz").Value;
            double gain20kHz = SpiceNetlistAssertions.AssertMeasurementSuccess(result.Model, "gain_20khz").Value;
            double rippleDbLow = Math.Abs(20.0 * Math.Log10(gain20Hz / gain1kHz));
            double rippleDbHigh = Math.Abs(20.0 * Math.Log10(gain20kHz / gain1kHz));
            Assert.True(rippleDbLow < 0.3, $"Expected 20 Hz within 0.3 dB of 1 kHz, got {rippleDbLow:F3} dB.");
            Assert.True(rippleDbHigh < 0.3, $"Expected 20 kHz within 0.3 dB of 1 kHz, got {rippleDbHigh:F3} dB.");
        }

        [Fact]
        public void PushPullEl34HiFiAmplifier_GlobalFeedbackProvidesOver20dBLoopGainAnd12WHeadroom()
        {
            string path = FindCookbookFile("tube-push-pull-hifi-amplifier", "tube-push-pull-hifi-amplifier.cir");
            string libPath = FindStandardAnalogLib();
            string raw = File.ReadAllText(path)
                .Replace("../../../../src/SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib", libPath);

            // 1. Open-loop gain check (RFB and CFB removed)
            string openLoop = raw
                .Replace("RFB speaker k1 22k", "* RFB removed")
                .Replace("CFB speaker k1 68p", "* CFB removed")
                .Replace(".TRAN 2u 10m 0 2u", "* skip tran")
                .Replace(".FOUR 1k V(speaker)", "* skip four")
                .Replace(".MEAS TRAN speaker_pp PP V(speaker) FROM=6m TO=10m", "* skip")
                .Replace(".MEAS TRAN speaker_avg AVG V(speaker) FROM=6m TO=10m", "* skip");

            SpiceCompilationResult olResult = SpiceCompiler.CompileText(openLoop);
            Assert.True(olResult.Success, string.Join(Environment.NewLine, olResult.Diagnostics));
            SpiceSimulationTestHelper.RunSimulations(olResult.Model);
            double openLoopGain = SpiceNetlistAssertions.AssertMeasurementSuccess(olResult.Model, "gain_1khz").Value;
            double nfbDb = 20.0 * Math.Log10(openLoopGain / 18.335);
            Assert.InRange(nfbDb, 22.0, 32.0);

            // 2. High-power check at 0.75 Vpk input (> 12 W into 8 Ohm, THD < 0.25%)
            string highDrive = raw
                .Replace("SIN(0 0.5 1k)", "SIN(0 0.75 1k)")
                .Replace(".AC DEC 40 1 500k", "* skip ac");
            SpiceCompilationResult hdResult = SpiceCompiler.CompileText(highDrive);
            Assert.True(hdResult.Success, string.Join(Environment.NewLine, hdResult.Diagnostics));
            SpiceSimulationTestHelper.RunSimulations(hdResult.Model);
            var fourier = SpiceNetlistAssertions.AssertSingleSuccessfulFourierResult(hdResult.Model);
            double f1Peak = fourier.Harmonics.Single(item => item.HarmonicNumber == 1).Magnitude;
            double powerWatts = (f1Peak * f1Peak) / 16.0;
            Assert.True(powerWatts > 11.5, $"Expected > 11.5 W at 0.75 Vpk input, got {powerWatts:F2} W.");
            Assert.True(
                fourier.TotalHarmonicDistortionPercent < 0.25,
                $"Expected < 0.25% THD at {powerWatts:F2} W, got {fourier.TotalHarmonicDistortionPercent:F4}%.");
        }

        [Fact]
        public void SingleEnded300BHiFiAmplifier_BiasesAtDatasheetPointWithH2DominantSpectrum()
        {
            string path = FindCookbookFile("tube-300b-set-hifi-amplifier", "tube-300b-set-hifi-amplifier.cir");
            SpiceCompilationResult result = SpiceCompiler.CompileFile(path);

            Assert.True(result.Success, string.Join(Environment.NewLine, result.Diagnostics));
            SpiceSimulationTestHelper.RunSimulations(result.Model);

            double va300b = SpiceNetlistAssertions.AssertMeasurementSuccess(result.Model, "out_plate_bias").Value;
            double ia300b = SpiceNetlistAssertions.AssertMeasurementSuccess(result.Model, "out_plate_current").Value;
            Assert.InRange(va300b, 295.0, 307.0);
            Assert.InRange(ia300b, 58e-3, 64e-3);

            var fourier = SpiceNetlistAssertions.AssertSingleSuccessfulFourierResult(result.Model);
            var h = fourier.Harmonics.ToDictionary(item => item.HarmonicNumber);
            double f1Peak = h[1].Magnitude;
            double powerWatts = (f1Peak * f1Peak) / 16.0;
            double h2Percent = h[2].NormalizedMagnitude * 100.0;
            double h3Percent = h[3].NormalizedMagnitude * 100.0;
            double h4Percent = h[4].NormalizedMagnitude * 100.0;

            Assert.InRange(powerWatts, 1.4, 1.9);
            Assert.InRange(h2Percent, 1.8, 3.2);
            Assert.True(
                h2Percent / h3Percent > 4.0,
                $"Expected SET H2-dominant spectrum (H2/H3 > 4), got H2={h2Percent:F3}%, H3={h3Percent:F3}%.");
            Assert.True(h4Percent < 0.05, $"Expected minimal H4 (< 0.05%), got {h4Percent:F4}%.");
        }

        private static string FindCookbookFile(string directoryName, string fileName)
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null)
            {
                string candidate = Path.Combine(
                    directory.FullName,
                    "circuits",
                    "cookbook",
                    "custom-components",
                    directoryName,
                    fileName);
                if (File.Exists(candidate))
                {
                    return candidate;
                }

                directory = directory.Parent;
            }

            throw new FileNotFoundException("Could not locate cookbook amplifier netlist.", fileName);
        }

        private static string FindStandardAnalogLib()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null)
            {
                string candidate = Path.Combine(
                    directory.FullName,
                    "src",
                    "SpiceSharpParser.CustomComponents",
                    "Analog",
                    "Netlists",
                    "standard-analog.lib");
                if (File.Exists(candidate))
                {
                    return candidate;
                }

                directory = directory.Parent;
            }

            throw new FileNotFoundException("Could not locate standard-analog.lib.");
        }
    }
}
