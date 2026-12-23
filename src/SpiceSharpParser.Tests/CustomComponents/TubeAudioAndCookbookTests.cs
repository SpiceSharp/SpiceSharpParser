using System;
using System.IO;
using System.Linq;
using System.Text;
using SpiceSharpParser.Common;
using SpiceSharpParser.CustomComponents;
using SpiceSharpParser.Testing;
using Xunit;

namespace SpiceSharpParser.Tests.CustomComponents
{
    public class TubeAudioAndCookbookTests
    {
        [Fact]
        public void RiaaPhonoPreamp_Tracks1954RiaaCurveWithinQuarterDecibelAcrossAudioBand()
        {
            string path = FindRepoFile("circuits", "cookbook", "custom-components", "tube-riaa-phono-preamp", "tube-riaa-phono-preamp.cir");
            SpiceCompilationResult result = SpiceCompiler.CompileFile(path);

            Assert.True(result.Success, string.Join(Environment.NewLine, result.Diagnostics));
            SpiceSimulationTestHelper.RunSimulations(result.Model);

            // Verify safe ECC83 plate dissipation (< 0.25 W vs 1.2 W datasheet max)
            double vp1 = SpiceNetlistAssertions.AssertMeasurementSuccess(result.Model, "stage1_plate_bias").Value;
            double vk1 = SpiceNetlistAssertions.AssertMeasurementSuccess(result.Model, "stage1_cathode_bias").Value;
            double ip1 = SpiceNetlistAssertions.AssertMeasurementSuccess(result.Model, "stage1_plate_current").Value;
            double plateWatts = (vp1 - vk1) * ip1;
            Assert.InRange(plateWatts, 0.10, 0.25);

            // Verify 1 kHz gain (~39 dB) and exact 1954 RIAA tracking across 8 frequencies
            double g1k = SpiceNetlistAssertions.AssertMeasurementSuccess(result.Model, "gain_1khz").Value;
            double g1kDb = 20.0 * Math.Log10(g1k);
            Assert.InRange(g1kDb, 38.0, 40.0);

            (string measName, double freqHz)[] checkpoints =
            {
                ("gain_20hz", 20.0),
                ("gain_50hz", 50.0),
                ("gain_100hz", 100.0),
                ("gain_500hz", 500.0),
                ("gain_1khz", 1000.0),
                ("gain_2122hz", 2122.0),
                ("gain_10khz", 10000.0),
                ("gain_20khz", 20000.0),
            };

            foreach (var (measName, freqHz) in checkpoints)
            {
                double measuredGain = SpiceNetlistAssertions.AssertMeasurementSuccess(result.Model, measName).Value;
                double relDb = 20.0 * Math.Log10(measuredGain / g1k);
                double idealDb = IdealRiaaDb(freqHz);
                double errorDb = Math.Abs(relDb - idealDb);
                Assert.True(
                    errorDb <= 0.25,
                    $"RIAA error at {freqHz} Hz exceeded 0.25 dB: measured {relDb:F3} dB vs ideal {idealDb:F3} dB (err {errorDb:F3} dB).");
            }

            var fourier = SpiceNetlistAssertions.AssertSingleSuccessfulFourierResult(result.Model);
            Assert.True(
                fourier.TotalHarmonicDistortionPercent < 0.08,
                $"Expected ultra-clean phono THD (< 0.08%), got {fourier.TotalHarmonicDistortionPercent:F4}%.");
        }

        [Fact]
        public void GuitarOverdrivePreamp_DeliversFmvMidScoopAndTouchSensitiveOverdrive()
        {
            string path = FindRepoFile("circuits", "cookbook", "custom-components", "tube-guitar-overdrive-preamp", "tube-guitar-overdrive-preamp.cir");
            SpiceCompilationResult drivenResult = SpiceCompiler.CompileFile(path);

            Assert.True(drivenResult.Success, string.Join(Environment.NewLine, drivenResult.Diagnostics));
            SpiceSimulationTestHelper.RunSimulations(drivenResult.Model);

            // 1. Verify authentic FMV mid-scoop voicing (100 Hz -> 1 kHz cut, 4 kHz recovery)
            double g100 = SpiceNetlistAssertions.AssertMeasurementSuccess(drivenResult.Model, "gain_100hz").Value;
            double g1k = SpiceNetlistAssertions.AssertMeasurementSuccess(drivenResult.Model, "gain_1khz").Value;
            double g4k = SpiceNetlistAssertions.AssertMeasurementSuccess(drivenResult.Model, "gain_4khz").Value;
            double scoopDb = 20.0 * Math.Log10(g100 / g1k);
            double biteDb = 20.0 * Math.Log10(g4k / g1k);
            Assert.True(scoopDb >= 6.0, $"Expected >= 6 dB FMV mid-scoop, got {scoopDb:F2} dB.");
            Assert.True(biteDb >= 4.0, $"Expected >= 4 dB treble bite recovery at 4 kHz, got {biteDb:F2} dB.");

            // 2. Verify asymmetric overdrive harmonics & grid-diode clamping at 150 mVpk strum
            double posPeak = SpiceNetlistAssertions.AssertMeasurementSuccess(drivenResult.Model, "out_pos_peak").Value;
            double negPeak = SpiceNetlistAssertions.AssertMeasurementSuccess(drivenResult.Model, "out_neg_peak").Value;
            Assert.True(posPeak > Math.Abs(negPeak) + 2.0, $"Expected asymmetric wave (pos {posPeak:F2} V > |neg| {Math.Abs(negPeak):F2} V).");

            var drivenFour = SpiceNetlistAssertions.AssertSingleSuccessfulFourierResult(drivenResult.Model);
            var h = drivenFour.Harmonics.ToDictionary(item => item.HarmonicNumber);
            double h2Pct = h[2].NormalizedMagnitude * 100.0;
            double h3Pct = h[3].NormalizedMagnitude * 100.0;
            Assert.True(h2Pct > 15.0, $"Expected rich warm H2 (> 15%), got {h2Pct:F2}%.");
            Assert.True(h3Pct > 20.0, $"Expected singing crunch H3 (> 20%), got {h3Pct:F2}%.");

            // 3. Verify touch-sensitive clean response at gentle 20 mVpk picking (< 1.5% THD!)
            string libPath = FindStandardAnalogLib();
            string cleanNetlist = File.ReadAllText(path)
                .Replace("../../../../src/SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib", libPath)
                .Replace("SIN(0 150m 1k)", "SIN(0 20m 1k)")
                .Replace(".AC DEC 40 20 50k", "* skip ac");

            SpiceCompilationResult cleanResult = SpiceCompiler.CompileText(cleanNetlist);
            Assert.True(cleanResult.Success, string.Join(Environment.NewLine, cleanResult.Diagnostics));
            SpiceSimulationTestHelper.RunSimulations(cleanResult.Model);
            var cleanFour = SpiceNetlistAssertions.AssertSingleSuccessfulFourierResult(cleanResult.Model);
            Assert.True(
                cleanFour.TotalHarmonicDistortionPercent < 1.5,
                $"Expected clean light-picking tone (< 1.5% THD at 20 mVpk), got {cleanFour.TotalHarmonicDistortionPercent:F3}%.");
        }

        [Fact]
        public void StereoTubeWaveDemo_ExportsValid16BitStereoWavAndRoundTripsViaWavefile()
        {
            string demoPath = FindRepoFile("circuits", "vacuum-tubes", "tube-sound-wave-demo.cir");
            string libPath = FindStandardAnalogLib();
            string tempDir = Path.Combine(Path.GetTempPath(), "spicesharp-tube-wav-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);

            try
            {
                string wavPath = Path.Combine(tempDir, "tube-dry-vs-crunch.wav");
                string reampWavPath = Path.Combine(tempDir, "tube-reamp-out.wav");

                // Use a fast 150 ms clip in tests while preserving full 44.1 kHz stereo fidelity
                string netlist = File.ReadAllText(demoPath)
                    .Replace("../../src/SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib", libPath)
                    .Replace(".TRAN 22u 500m 0 22u", ".TRAN 22u 150m 0 22u")
                    .Replace("TO=500m", "TO=150m")
                    .Replace("\"tube-dry-vs-crunch.wav\"", $"\"{wavPath}\"");

                SpiceCompilationResult result = SpiceCompiler.CompileText(netlist);
                Assert.True(result.Success, string.Join(Environment.NewLine, result.Diagnostics));
                SpiceSimulationTestHelper.RunSimulations(result.Model);

                Assert.True(File.Exists(wavPath), "Expected .WAVE directive to write stereo WAV file.");

                byte[] bytes = File.ReadAllBytes(wavPath);
                Assert.True(bytes.Length > 44, "WAV file should contain PCM audio samples.");
                Assert.Equal("RIFF", Encoding.ASCII.GetString(bytes, 0, 4));
                Assert.Equal("WAVE", Encoding.ASCII.GetString(bytes, 8, 4));
                Assert.Equal("fmt ", Encoding.ASCII.GetString(bytes, 12, 4));
                short audioFormat = BitConverter.ToInt16(bytes, 20);
                short numChannels = BitConverter.ToInt16(bytes, 22);
                int sampleRate = BitConverter.ToInt32(bytes, 24);
                short bitsPerSample = BitConverter.ToInt16(bytes, 34);
                int dataBytes = BitConverter.ToInt32(bytes, 40);

                Assert.Equal(1, audioFormat);      // PCM
                Assert.Equal(2, numChannels);      // Stereo (Left = Dry, Right = Tube)
                Assert.Equal(44100, sampleRate);
                Assert.Equal(16, bitsPerSample);
                Assert.InRange(dataBytes, 24000, 28000); // ~150 ms * 44100 * 4 bytes/frame

                int frameCount = dataBytes / 4;
                double sumSqLeft = 0.0;
                double sumSqRight = 0.0;
                double peakLeft = 0.0;
                double peakRight = 0.0;
                for (int i = 0; i < frameCount; i++)
                {
                    int frameOffset = 44 + (i * 4);
                    double l = BitConverter.ToInt16(bytes, frameOffset) / 32768.0;
                    double r = BitConverter.ToInt16(bytes, frameOffset + 2) / 32768.0;
                    sumSqLeft += l * l;
                    sumSqRight += r * r;
                    peakLeft = Math.Max(peakLeft, Math.Abs(l));
                    peakRight = Math.Max(peakRight, Math.Abs(r));
                }

                double rmsLeft = Math.Sqrt(sumSqLeft / frameCount);
                double rmsRight = Math.Sqrt(sumSqRight / frameCount);

                Assert.InRange(peakLeft, 0.4, 0.96);
                Assert.InRange(peakRight, 0.5, 0.96);
                Assert.True(
                    rmsRight > rmsLeft * 1.35,
                    $"Expected tube compression to boost RMS sustain (Right {rmsRight:F3} > 1.35 * Left {rmsLeft:F3}).");

                // End-to-end round-trip: feed Left channel of generated WAV back via wavefile= into ECC83!
                string reampNetlist = $@"WAV re-amp round-trip through ECC83
.INCLUDE ""{libPath}""
VB b 0 250
VIN in 0 wavefile=""{wavPath}"" chan=0 amplitude=0.15
RP b p 100k
RK k 0 1.5k
CK k 0 22u
X1 p in k ECC83
CC p out 100n
RL out 0 470k
BWAV w 0 V=max(-0.95, min(0.95, V(out) / 10.0))
RW w 0 100k
.TRAN 45u 50m 0 45u
.MEAS TRAN out_rms RMS V(w) FROM=5m TO=50m
.WAVE ""{reampWavPath}"" 16 22050 V(w)
.END";

                SpiceCompilationResult reampResult = SpiceCompiler.CompileText(reampNetlist);
                Assert.True(reampResult.Success, string.Join(Environment.NewLine, reampResult.Diagnostics));
                SpiceSimulationTestHelper.RunSimulations(reampResult.Model);

                double reampRms = SpiceNetlistAssertions.AssertMeasurementSuccess(reampResult.Model, "out_rms").Value;
                Assert.InRange(reampRms, 0.05, 0.85);
                Assert.True(File.Exists(reampWavPath), "Expected re-amped output WAV file to exist.");
                Assert.True(new FileInfo(reampWavPath).Length > 2000);
            }
            finally
            {
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, true);
                }
            }
        }

        private static double IdealRiaaDb(double freqHz)
        {
            static double Mag(double f)
            {
                double w = 2.0 * Math.PI * f;
                double num = Math.Sqrt(1.0 + Math.Pow(w * 318e-6, 2));
                double den = Math.Sqrt(1.0 + Math.Pow(w * 3180e-6, 2)) * Math.Sqrt(1.0 + Math.Pow(w * 75e-6, 2));
                return num / den;
            }

            return 20.0 * Math.Log10(Mag(freqHz) / Mag(1000.0));
        }

        private static string FindRepoFile(params string[] segments)
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null)
            {
                string candidate = Path.Combine(directory.FullName, Path.Combine(segments));
                if (File.Exists(candidate))
                {
                    return candidate;
                }

                directory = directory.Parent;
            }

            throw new FileNotFoundException("Could not locate repository file.", Path.Combine(segments));
        }

        private static string FindStandardAnalogLib() =>
            FindRepoFile("src", "SpiceSharpParser.CustomComponents", "Analog", "Netlists", "standard-analog.lib");
    }
}
