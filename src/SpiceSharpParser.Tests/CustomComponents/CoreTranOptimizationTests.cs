using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Components.BehavioralSources;
using SpiceSharp.Simulations;
using SpiceSharp.Simulations.IntegrationMethods;
using SpiceSharpParser.Common;
using SpiceSharpParser.CustomComponents;
using SpiceSharpParser.CustomComponents.Analog;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Waveforms.Wave;
using SpiceSharpParser.Testing;
using Xunit;

namespace SpiceSharpParser.Tests.CustomComponents
{
    public class CoreTranOptimizationTests
    {
        [Fact]
        public void Wave_InterpolatesUniformSamples_SupportsDcOp_AndAvoidsPwlBreakpoints()
        {
            const int sampleRate = 48000;
            const int sampleCount = 960; // 20 ms @ 48 kHz
            short[] pcmLeft = new short[sampleCount];
            short[] pcmRight = new short[sampleCount];
            for (int i = 0; i < sampleCount; i++)
            {
                double t = (double)i / sampleRate;
                pcmLeft[i] = (short)Math.Round(0.5 * short.MaxValue * Math.Cos(2.0 * Math.PI * 1000.0 * t));
                pcmRight[i] = (short)Math.Round(0.8 * short.MaxValue * Math.Sin(2.0 * Math.PI * 2000.0 * t));
            }

            byte[] stereoWav = BuildWavBytes(sampleRate, pcmLeft, pcmRight);
            var waveCh0 = new Wave(stereoWav, channel: 0, amplitude: 2.0);
            var waveCh1 = new Wave(stereoWav, channel: 1, amplitude: 1.0);

            Assert.Equal(sampleRate, waveCh0.SampleRate);
            Assert.Equal(sampleCount, waveCh0.Samples.Count);
            Assert.Equal(0, waveCh0.Channel);
            Assert.Equal(1, waveCh1.Channel);
            Assert.False((object)waveCh0 is Pwl);

            // 1. Verify .OP at t = 0 uses sample[0] without requiring IIntegrationMethod
            var opCircuit = new Circuit(
                new VoltageSource("V1", "in", "0", waveCh0),
                new Resistor("R1", "in", "0", 1000.0));
            var op = new OP("op");
            var opVinExport = new RealVoltageExport(op, "in");
            double opVin = double.NaN;
            foreach (int unused in op.Run(opCircuit, Simulation.Exports))
            {
                opVin = opVinExport.Value;
            }

            Assert.Equal(waveCh0.Samples[0], opVin, 10);

            // 2. Compare adaptive Trapezoidal step count with coarse MaxStep = 50 us against PWL:
            // PWL forces >= 960 breakpoints (plus order-1 post-breakpoint substeps), while Wave advances smoothly!
            var pwl = new Pwl
            {
                Points = waveCh1.Samples
                    .Select((v, idx) => new Point((double)idx / sampleRate, v))
                    .ToArray(),
            };

            int RunRcFilter(IWaveformDescription waveform, out double finalOut)
            {
                var ckt = new Circuit(
                    new VoltageSource("V1", "in", "0", waveform),
                    new Resistor("R1", "in", "out", 1000.0),
                    new Capacitor("C1", "out", "0", 10e-9));
                var tran = new Transient("tran", new Trapezoidal
                {
                    InitialStep = 50e-6,
                    MaxStep = 50e-6,
                    StopTime = (sampleCount - 1.0) / sampleRate,
                });
                var vOutExport = new RealVoltageExport(tran, "out");

                int exportedSteps = 0;
                double lastV = 0.0;
                foreach (int unused in tran.Run(ckt, Simulation.Exports))
                {
                    exportedSteps++;
                    lastV = vOutExport.Value;
                }

                finalOut = lastV;
                return exportedSteps;
            }

            int pwlSteps = RunRcFilter(pwl, out double pwlFinal);
            int waveSteps = RunRcFilter(waveCh1, out double waveFinal);

            // PWL forces at least 960 breakpoint steps (typically > 1800 with post-breakpoint sub-steps),
            // whereas breakpoint-free Wave honors the 50 us MaxStep (~401 steps, > 2x fewer steps!).
            Assert.True(
                waveSteps * 2 < pwlSteps,
                $"Expected breakpoint-free Wave steps ({waveSteps}) to be < half of PWL steps ({pwlSteps}).");
            Assert.InRange(Math.Abs(waveFinal - pwlFinal), 0.0, 0.015);

            // 3. Direct in-memory sample buffer constructor
            var inMemoryWave = new Wave(new[] { 0.0, 1.0, 0.0, -1.0 }, sampleRate: 1000, amplitude: 0.5);
            var memCkt = new Circuit(
                new VoltageSource("V1", "in", "0", inMemoryWave),
                new Resistor("R1", "in", "0", 1000.0));
            var fixedTran = new Transient("ft", new FixedTrapezoidal { Step = 0.0005, StopTime = 0.002 });
            var vInExport = new RealVoltageExport(fixedTran, "in");
            var observed = new List<(double t, double v)>();
            foreach (int unused in fixedTran.Run(memCkt, Simulation.Exports))
            {
                double t = ((IStateful<IIntegrationMethod>)fixedTran).State.Time;
                observed.Add((t, vInExport.Value));
            }

            // At t = 0.5 ms (midpoint between sample 0 [0.0] and sample 1 [0.5]), linear interpolation = 0.25 V
            var mid = observed.First(p => Math.Abs(p.t - 0.0005) < 1e-9);
            Assert.Equal(0.25, mid.v, 12);
        }

        [Fact]
        public void TransientControl_SupportsFixedTrapOption_AndLazyZeroOverheadTimeParameter()
        {
            string netlist = string.Join(
                Environment.NewLine,
                "FixedTrapezoidal + lazy TIME verification",
                "B1 n1 0 V={2.0 * TIME + 0.5}",
                "R1 n1 0 1k",
                ".OPTIONS METHOD=FIXEDTRAP ITL4=20",
                ".LET scaled_time {TIME * 1000}",
                ".SAVE scaled_time",
                ".TRAN 1m 5m",
                ".MEAS TRAN v_at_3m FIND V(n1) AT=3m",
                ".END");

            var compiled = SpiceCompiler.CompileText(netlist);
            Assert.True(compiled.Success, string.Join(Environment.NewLine, compiled.Diagnostics));

            var tran = Assert.IsType<TransientWithEvents>(Assert.Single(compiled.Model.Simulations));
            var fixedTrap = Assert.IsType<FixedTrapezoidal>(tran.TimeParameters);
            Assert.Equal(1e-3, fixedTrap.Step, 12);
            Assert.Equal(5e-3, fixedTrap.StopTime, 12);
            Assert.Equal(20, fixedTrap.TransientMaxIterations);

            var exportedTimes = new List<double>();
            var exportedLet = new List<double>();
            var letExport = compiled.Model.Exports.Single(e => string.Equals(e.Name, "scaled_time", StringComparison.OrdinalIgnoreCase));
            tran.EventExportData += (_, _) =>
            {
                var method = ((IStateful<IIntegrationMethod>)tran).State;
                exportedTimes.Add(method.Time);
                exportedLet.Add(letExport.Extract());
            };

            SpiceSimulationTestHelper.RunSimulations(compiled.Model);

            // FixedTrapezoidal produces exact uniform steps: t = 0, 1m, 2m, 3m, 4m, 5m (6 points)
            Assert.Equal(6, exportedTimes.Count);
            for (int i = 0; i < exportedTimes.Count; i++)
            {
                Assert.Equal(i * 1e-3, exportedTimes[i], 12);
                Assert.Equal(exportedTimes[i] * 1000.0, exportedLet[i], 9);
            }

            double vAt3m = SpiceNetlistAssertions.AssertMeasurementSuccess(compiled.Model, "v_at_3m").Value;
            Assert.Equal((2.0 * 3e-3) + 0.5, vAt3m, 10);
        }

        [Fact]
        public void NativeKorenTubes_MatchBehavioralLibraryAcrossOpDcAcStepAndTran_WithFewerEntities()
        {
            string libraryPath = FindStandardAnalogLibrary();

            // Two-stage ECC83 preamp -> EL34 single-ended power stage with .STEP PARAM and M=2 parallel triode
            string BuildNetlist() => string.Join(
                Environment.NewLine,
                "ECC83 + EL34 Native vs Behavioral Equivalence",
                $".INCLUDE \"{libraryPath}\"",
                ".PARAM bplus=300 mult=2",
                "VB bplus 0 {bplus}",
                "VSCRP scr 0 250",
                "VIN in 0 DC 0 AC 1 SIN(0 0.35 1000)",
                "RIN in g1 1k",
                "RG1 g1 0 1MEG",
                "XPRE p1 g1 k1 ECC83 M={mult}",
                "RP1 bplus p1 68k",
                "RK1 k1 0 820",
                "CK1 k1 0 22u",
                "CC1 p1 g2 47n",
                "RG2 g2 0 220k",
                "XPWR p2 scr g2 k2 EL34",
                "RLOAD bplus p2 2.5k",
                "RK2 k2 0 160",
                "CK2 k2 0 100u",
                ".OPTIONS METHOD=FIXEDTRAP",
                ".OP",
                ".AC DEC 5 20 20k",
                ".TRAN 20u 2m",
                ".MEAS OP v_p1 FIND V(p1) AT=0",
                ".MEAS OP v_p2 FIND V(p2) AT=0",
                ".MEAS OP i_bplus FIND I(VB) AT=0",
                ".MEAS AC gain_1k FIND VM(p2) AT=1k",
                ".MEAS AC phase_1k FIND VP(p2) AT=1k",
                ".MEAS TRAN p2_pp PP V(p2) FROM=1m TO=2m",
                ".END");

            var behavioral = SpiceCompiler.CompileText(BuildNetlist());
            var native = SpiceCompiler.CompileText(
                BuildNetlist(),
                new SpiceCompileOptions
                {
                    ConfigureReader = r => r.UseCustomComponents(),
                });

            Assert.True(behavioral.Success, string.Join(Environment.NewLine, behavioral.Diagnostics));
            Assert.True(native.Success, string.Join(Environment.NewLine, native.Diagnostics));

            // Behavioral expands ECC83 (8 entities) + EL34 (11 entities); Native emits 1 KorenTriode + 1 KorenPentode!
            Assert.Contains(behavioral.Model.Circuit, e => e is BehavioralComponent);
            Assert.DoesNotContain(native.Model.Circuit, e => e is BehavioralComponent);
            Assert.Single(native.Model.Circuit.OfType<KorenTriode>());
            Assert.Single(native.Model.Circuit.OfType<KorenPentode>());
            Assert.True(
                native.Model.Circuit.Count <= behavioral.Model.Circuit.Count - 15,
                $"Expected native circuit ({native.Model.Circuit.Count} entities) to eliminate >= 15 internal tube sub-entities vs behavioral ({behavioral.Model.Circuit.Count}).");

            SpiceSimulationTestHelper.RunSimulations(behavioral.Model);
            SpiceSimulationTestHelper.RunSimulations(native.Model);

            foreach (string meas in new[] { "v_p1", "v_p2", "i_bplus", "gain_1k", "phase_1k", "p2_pp" })
            {
                double vBeh = SpiceNetlistAssertions.AssertMeasurementSuccess(behavioral.Model, meas).Value;
                double vNat = SpiceNetlistAssertions.AssertMeasurementSuccess(native.Model, meas).Value;
                double relTol = Math.Max(1e-6, Math.Abs(vBeh) * 1e-5);
                Assert.InRange(vNat, vBeh - relTol, vBeh + relTol);
            }

            // Also verify .STEP PARAM works on native KorenTriode + KorenPentode when UseCustomComponents() is enabled
            string stepNetlist = string.Join(
                Environment.NewLine,
                "Stepped native Koren tubes",
                $".INCLUDE \"{libraryPath}\"",
                ".PARAM scale=1",
                "VP1 p1 0 250",
                "VG1 g1 0 -2",
                "XT p1 g1 0 ECC83 KG1={1381*scale}",
                "VP2 p2 0 250",
                "VS2 s2 0 250",
                "VG2 g2 0 -13.5",
                "XP p2 s2 g2 0 EL34 KG1={650*scale} KG2={1629*scale}",
                ".STEP PARAM scale LIST 1 2",
                ".OP",
                ".MEAS OP it FIND I(VP1) AT=0",
                ".MEAS OP ip FIND I(VP2) AT=0",
                ".MEAS OP is2 FIND I(VS2) AT=0",
                ".END");

            var stepNative = SpiceCompiler.CompileText(
                stepNetlist,
                new SpiceCompileOptions { ConfigureReader = r => r.UseCustomComponents() });
            Assert.True(stepNative.Success, string.Join(Environment.NewLine, stepNative.Diagnostics));
            SpiceSimulationTestHelper.RunSimulations(stepNative.Model);

            Assert.Equal(stepNative.Model.Measurements["it"][0].Value / 2.0, stepNative.Model.Measurements["it"][1].Value, 9);
            Assert.Equal(stepNative.Model.Measurements["ip"][0].Value / 2.0, stepNative.Model.Measurements["ip"][1].Value, 9);
            Assert.Equal(stepNative.Model.Measurements["is2"][0].Value / 2.0, stepNative.Model.Measurements["is2"][1].Value, 9);
        }

        private static string FindStandardAnalogLibrary()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null && !Directory.Exists(Path.Combine(directory.FullName, "src")))
            {
                directory = directory.Parent;
            }

            Assert.NotNull(directory);
            return Path.Combine(
                directory.FullName,
                "src",
                "SpiceSharpParser.CustomComponents",
                "Analog",
                "Netlists",
                "standard-analog.lib");
        }

        private static byte[] BuildWavBytes(int sampleRate, params short[][] channels)
        {
            int numChannels = channels.Length;
            int numSamples = channels[0].Length;
            int blockAlign = numChannels * 2;
            int byteRate = sampleRate * blockAlign;
            int dataSize = numSamples * blockAlign;

            using var ms = new MemoryStream(44 + dataSize);
            using var bw = new BinaryWriter(ms, Encoding.ASCII, leaveOpen: true);
            bw.Write(Encoding.ASCII.GetBytes("RIFF"));
            bw.Write(36 + dataSize);
            bw.Write(Encoding.ASCII.GetBytes("WAVE"));
            bw.Write(Encoding.ASCII.GetBytes("fmt "));
            bw.Write(16);
            bw.Write((short)1); // PCM
            bw.Write((short)numChannels);
            bw.Write(sampleRate);
            bw.Write(byteRate);
            bw.Write((short)blockAlign);
            bw.Write((short)16); // 16-bit
            bw.Write(Encoding.ASCII.GetBytes("data"));
            bw.Write(dataSize);

            for (int i = 0; i < numSamples; i++)
            {
                for (int ch = 0; ch < numChannels; ch++)
                {
                    bw.Write(channels[ch][i]);
                }
            }

            bw.Flush();
            return ms.ToArray();
        }
    }
}
