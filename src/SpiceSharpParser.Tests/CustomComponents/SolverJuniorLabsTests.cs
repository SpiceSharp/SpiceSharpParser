using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.RegularExpressions;
using SpiceSharp;
using SpiceSharp.Algebra;
using SpiceSharp.Behaviors;
using SpiceSharp.Components;
using SpiceSharp.Components.NoiseSources;
using SpiceSharp.Entities;
using SpiceSharp.ParameterSets;
using SpiceSharp.Simulations;
using SpiceSharp.Simulations.IntegrationMethods;
using SpiceSharpParser.Analysis;
using SpiceSharpParser.Common;
using SpiceSharpParser.CustomComponents;
using SpiceSharpParser.Testing;
using Xunit;

namespace SpiceSharpParser.Tests.CustomComponents
{
    public class SolverJuniorLabsTests
    {
        private static readonly (string Guide, string Html, string Svg)[] SolverLabs =
        {
            ("solver-lab-01-mna-stamps-junior-guide.md", "solver-lab-01-mna-stamps.html", "solver-lab-01-mna-stamps-plot.svg"),
            ("solver-lab-02-voltage-branch-mna-junior-guide.md", "solver-lab-02-voltage-branch-mna.html", "solver-lab-02-voltage-branch-mna-plot.svg"),
            ("solver-lab-03-controlled-sources-junior-guide.md", "solver-lab-03-controlled-sources.html", "solver-lab-03-controlled-sources-plot.svg"),
            ("solver-lab-04-sparse-lu-pivoting-junior-guide.md", "solver-lab-04-sparse-lu-pivoting.html", "solver-lab-04-sparse-lu-pivoting-plot.svg"),
            ("solver-lab-05-nonlinear-companion-junior-guide.md", "solver-lab-05-nonlinear-companion.html", "solver-lab-05-nonlinear-companion-plot.svg"),
            ("solver-lab-06-pnjlim-convergence-junior-guide.md", "solver-lab-06-pnjlim-convergence.html", "solver-lab-06-pnjlim-convergence-plot.svg"),
            ("solver-lab-07-homotopy-rescues-junior-guide.md", "solver-lab-07-homotopy-rescues.html", "solver-lab-07-homotopy-rescues-plot.svg"),
            ("solver-lab-08-ac-complex-matrix-junior-guide.md", "solver-lab-08-ac-complex-matrix.html", "solver-lab-08-ac-complex-matrix-plot.svg"),
            ("solver-lab-09-adaptive-lte-timesteps-junior-guide.md", "solver-lab-09-adaptive-lte-timesteps.html", "solver-lab-09-adaptive-lte-timesteps-plot.svg"),
            ("solver-lab-10-charge-flux-conservation-junior-guide.md", "solver-lab-10-charge-flux-conservation.html", "solver-lab-10-charge-flux-conservation-plot.svg"),
            ("solver-lab-11-entity-behavior-lifecycle-junior-guide.md", "solver-lab-11-entity-behavior-lifecycle.html", "solver-lab-11-entity-behavior-lifecycle-plot.svg"),
            ("solver-lab-12-behavioral-autodiff-junior-guide.md", "solver-lab-12-behavioral-autodiff.html", "solver-lab-12-behavioral-autodiff-plot.svg"),
            ("solver-lab-13-parser-compiler-pipeline-junior-guide.md", "solver-lab-13-parser-compiler-pipeline.html", "solver-lab-13-parser-compiler-pipeline-plot.svg"),
            ("solver-lab-14-bdf2-l-stability-junior-guide.md", "solver-lab-14-bdf2-l-stability.html", "solver-lab-14-bdf2-l-stability-plot.svg"),
            ("solver-lab-15-live-adaptive-tran-junior-guide.md", "solver-lab-15-live-adaptive-tran.html", "solver-lab-15-live-adaptive-tran-plot.svg"),
            ("solver-lab-16-noise-adjoint-matrix-junior-guide.md", "solver-lab-16-noise-adjoint-matrix.html", "solver-lab-16-noise-adjoint-matrix-plot.svg"),
            ("solver-lab-17-custom-audio-component-junior-guide.md", "solver-lab-17-custom-audio-component.html", "solver-lab-17-custom-audio-component-plot.svg"),
        };

        private static readonly string[] AllSolverArticleFiles =
            SolverLabs.Select(x => x.Guide).Concat(new[] { "README.md" }).ToArray();

        private readonly ITestOutputHelper output;

        public SolverJuniorLabsTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        public static IEnumerable<object[]> SolverSpiceSnippets
        {
            get
            {
                string articlesDir = FindRepoDirectory("src", "docs", "articles", "solver", "labs");
                var fenceRegex = new Regex(@"```spice\r?\n(.*?)```", RegexOptions.Singleline);

                foreach (string fileName in AllSolverArticleFiles)
                {
                    string filePath = Path.Combine(articlesDir, fileName);
                    if (!File.Exists(filePath))
                    {
                        continue;
                    }

                    string markdown = File.ReadAllText(filePath);
                    int index = 0;
                    foreach (Match match in fenceRegex.Matches(markdown))
                    {
                        index++;
                        string snippet = match.Groups[1].Value.Trim();
                        if (snippet.IndexOf(".END", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            string title = snippet.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];
                            yield return new object[] { fileName, index, title, snippet };
                        }
                    }
                }
            }
        }

        [Theory]
        [MemberData(nameof(SolverSpiceSnippets))]
        public void SolverGuideSpiceSnippet_CompilesExecutesAndPassesMeasurements(
            string fileName,
            int snippetIndex,
            string title,
            string rawSnippet)
        {
            var options = new SpiceCompileOptions
            {
                Dialect = SpiceDialect.LTspice,
                ConfigureReader = reader => reader.UseCustomComponents(),
            };

            SpiceCompilationResult result = SpiceCompiler.CompileText(rawSnippet, options);
            string compileMsg = $"{fileName} snippet #{snippetIndex} ({title}) failed to compile:{Environment.NewLine}" +
                string.Join(Environment.NewLine, result.Diagnostics);
            Assert.True(result.Success, compileMsg);
            Assert.NotNull(result.Model);
            Assert.NotEmpty(result.Model.Simulations);

            SpiceSimulationTestHelper.RunSimulations(result.Model);

            foreach (var group in result.Model.Measurements.Values)
            {
                foreach (var m in group)
                {
                    Assert.True(
                        m.Success && !double.IsNaN(m.Value) && !double.IsInfinity(m.Value),
                        $"{fileName} snippet #{snippetIndex} ({title}) measurement '{m.Name}' failed (Value={m.Value}).");
                }
            }

            // Check what readers should see, including the sign and units of branch current.
            // Adaptive step locations can change slightly with solver versions.
            string lab = fileName == "README.md" ? "index" : fileName.Substring("solver-lab-".Length, 2);
            (string key, double expected) = (lab, snippetIndex) switch
            {
                ("index", 1) => ("v_out_pk", 3.624),
                ("01", 1) => ("v_n1", 25.0 / 3),
                ("02", 1) => ("i_v1", -0.002),
                ("03", 1) => ("v_out", 4.995),
                ("04", 1) => ("v_n3", 9),
                ("05", 1) => ("v_diode", 0.6884),
                ("06", 1) => ("i_loop", 0.02326),
                ("07", 1) => ("v_q", 5),
                ("08", 1) => ("gain_10k", 166.84),
                ("09", 1) => ("v_peak", 3.844),
                ("10", 1) => ("v_peak", 0.5202),
                ("11", 1) => ("v_high", 0.640),
                ("12", 1) => ("v_out", -20.1953),
                ("13", 1) => ("v_out_3m", 4.897),
                ("14", 1) => ("v_ring_step2", -1.0 / 9),
                ("14", 2) => ("v_clean_step1", 1.0993e-5),
                ("14", 3) => ("v_peak_euler", 1.311),
                ("15", 1) => ("v_before", -1.140),
                ("16", 1) => ("vout_100", 19993),
                ("17", 1) => ("v_clip_pk", 0.5293),
                _ => throw new InvalidOperationException($"Missing expected result for {fileName} #{snippetIndex}."),
            };
            double tolerance = Math.Abs(expected) * 0.01;
            Assert.InRange(result.Model.Measurements[key][0].Value, expected - tolerance, expected + tolerance);

            if (lab == "16")
            {
                // V(out) is an adjoint entry. The default .PRINT NOISE columns carry power densities.
                var row = result.Model.Prints.Single().Rows.First().Columns;
                Assert.Equal(20.0, row[0], 5);
                Assert.InRange(row[1], 2.40e-13, 2.43e-13);
                Assert.InRange(row[2], 1.81e-16, 1.84e-16);
            }

            this.output.WriteLine("PASS: {0} #{1} — {2}", fileName, snippetIndex, title);
        }

        [Fact]
        public void AllSeventeenSolverLabs_HaveGuidesPlaygroundsSvgFiguresAndCrossLinks()
        {
            string docsDir = FindRepoDirectory("src", "docs");
            string articlesDir = Path.Combine(docsDir, "articles", "solver", "labs");
            string interactiveDir = Path.Combine(docsDir, "interactive");
            string figuresDir = Path.Combine(docsDir, "figures");

            string hubPath = Path.Combine(articlesDir, "README.md");
            Assert.True(File.Exists(hubPath), "Missing solver labs master hub.");
            string hubContent = File.ReadAllText(hubPath);
            Assert.Contains("## Run a netlist", hubContent);

            string archContent = File.ReadAllText(Path.Combine(docsDir, "articles", "spicesharp-architecture.md"));
            string indexContent = File.ReadAllText(Path.Combine(docsDir, "index.md"));
            Assert.Contains("](solver/labs/README.md)", archContent);
            Assert.Contains("](articles/solver/labs/README.md)", indexContent);

            Assert.Equal(17, SolverLabs.Length);

            foreach (var (guide, html, svg) in SolverLabs)
            {
                string guidePath = Path.Combine(articlesDir, guide);
                string htmlPath = Path.Combine(interactiveDir, html);
                string svgPath = Path.Combine(figuresDir, svg);
                string diagramSvg = svg.Replace("-plot.svg", "-diagram.svg");
                string diagramSvgPath = Path.Combine(figuresDir, diagramSvg);

                Assert.True(File.Exists(guidePath), $"Missing solver junior guide: {guidePath}");
                Assert.True(File.Exists(htmlPath), $"Missing solver interactive HTML lab: {htmlPath}");
                Assert.True(File.Exists(svgPath), $"Missing solver SVG figure: {svgPath}");
                Assert.True(File.Exists(diagramSvgPath), $"Missing solver SVG diagram: {diagramSvgPath}");

                Assert.True(new FileInfo(htmlPath).Length > 8000, $"Interactive HTML lab unexpectedly small: {html}");
                Assert.True(new FileInfo(svgPath).Length > 4000, $"SVG plot unexpectedly small: {svg}");
                Assert.True(new FileInfo(diagramSvgPath).Length > 4000, $"SVG diagram unexpectedly small: {diagramSvg}");

                string guideText = File.ReadAllText(guidePath);
                Assert.Contains(html, guideText);
                Assert.Contains(svg, guideText);
                Assert.Contains(diagramSvg, guideText);
                Assert.Matches(@"(?ms)^## Run the experiment\r?\n\r?\n```spice\r?\n.*?^\.END\r?\n```", guideText);
                Assert.Contains("## Key ideas", guideText);
                Assert.Contains("## Reading the ", guideText);
                Assert.Contains("## Try one change", guideText);
                Assert.Contains("```csharp", guideText);
                Assert.Contains("](README.md#run-a-netlist)", guideText);
                Assert.Contains("](README.md)", guideText);

                Assert.Contains(guide, hubContent);
                Assert.Contains(html, hubContent);
            }
        }

        [Fact]
        public void SolverLabCSharpQuickstarts_VerifyMnaCompanionNodesetChargeBehaviorAndCompiler()
        {
            // 1. Lab 1 MNA 3-node resistor ladder exact nodal voltages
            {
                var res = SpiceCompiler.CompileText(@"3-Node MNA Ladder
I1 0 n1 10m
R1 n1 0 1k
R2 n1 n2 2k
R3 n2 n3 2k
R4 n3 0 1k
.OP
.MEAS OP v_n1 FIND V(n1) AT=0
.MEAS OP v_n2 FIND V(n2) AT=0
.MEAS OP v_n3 FIND V(n3) AT=0
.END");
                Assert.True(res.Success);
                SpiceSimulationTestHelper.RunSimulations(res.Model);
                Assert.Equal(25.0 / 3.0, res.Model.Measurements["v_n1"][0].Value, 3);
                Assert.Equal(5.0, res.Model.Measurements["v_n2"][0].Value, 3);
                Assert.Equal(5.0 / 3.0, res.Model.Measurements["v_n3"][0].Value, 3);
            }

            // 2. Lab 5 CustomComponents IdealDiode smooth companion clamp
            {
                var res = SpiceCompiler.CompileText(
                    @"Solver Lab 05 - Custom IdealDiode Clamp
V1 in 0 3.0
R1 in d 100
D1 d  0 DIDEAL
.MODEL DIDEAL D(Ron=2 Roff=1e8 Vfwd=0.7)
.OP
.MEAS OP v_clamp FIND V(d) AT=0
.END",
                    new SpiceCompileOptions
                    {
                        Dialect = SpiceDialect.LTspice,
                        ConfigureReader = r => r.UseCustomComponents(),
                    });
                Assert.True(res.Success);
                SpiceSimulationTestHelper.RunSimulations(res.Model);
                Assert.InRange(res.Model.Measurements["v_clamp"][0].Value, 0.72, 0.78);
            }

            // 3. Lab 7 Bistable CMOS SRAM latch steered into both stable basins (HIGH vs LOW)
            {
                var resHigh = SpiceCompiler.CompileText(@"Bistable CMOS Latch High
VDD vdd 0 5
MP1 q  qb vdd vdd PMOS_LATCH L=1u W=4u
MN1 q  qb 0   0   NMOS_LATCH L=1u W=2u
MP2 qb q  vdd vdd PMOS_LATCH L=1u W=4u
MN2 qb q  0   0   NMOS_LATCH L=1u W=2u
.MODEL PMOS_LATCH PMOS(VTO=-0.8 KP=60u LAMBDA=0.02)
.MODEL NMOS_LATCH NMOS(VTO=0.8  KP=120u LAMBDA=0.02)
.IC V(q)=5 V(qb)=0
.TRAN 1u 20u
.MEAS TRAN v_q  FIND V(q)  AT=20u
.MEAS TRAN v_qb FIND V(qb) AT=20u
.END");
                SpiceSimulationTestHelper.RunSimulations(resHigh.Model);
                Assert.True(resHigh.Model.Measurements["v_q"][0].Value > 4.9);
                Assert.True(resHigh.Model.Measurements["v_qb"][0].Value < 0.1);

                var resLow = SpiceCompiler.CompileText(@"Bistable CMOS Latch Low
VDD vdd 0 5
MP1 q  qb vdd vdd PMOS_LATCH L=1u W=4u
MN1 q  qb 0   0   NMOS_LATCH L=1u W=2u
MP2 qb q  vdd vdd PMOS_LATCH L=1u W=4u
MN2 qb q  0   0   NMOS_LATCH L=1u W=2u
.MODEL PMOS_LATCH PMOS(VTO=-0.8 KP=60u LAMBDA=0.02)
.MODEL NMOS_LATCH NMOS(VTO=0.8  KP=120u LAMBDA=0.02)
.IC V(q)=0 V(qb)=5
.TRAN 1u 20u
.MEAS TRAN v_q  FIND V(q)  AT=20u
.MEAS TRAN v_qb FIND V(qb) AT=20u
.END");
                SpiceSimulationTestHelper.RunSimulations(resLow.Model);
                Assert.True(resLow.Model.Measurements["v_q"][0].Value < 0.1);
                Assert.True(resLow.Model.Measurements["v_qb"][0].Value > 4.9);
            }

            // 4. Lab 10 Charge-conserving NonlinearCapacitor Q(V) zero runaway DC drift
            {
                var res = SpiceCompiler.CompileText(
                    @"Charge Conservation Check
I1 0 out SIN(0 2m 1k)
Rbleed out 0 10MEG
C1 out 0 Q=1u*x+0.35u*x*x
.IC V(out)=0
.TRAN 10u 5m
.MEAS TRAN v_end FIND V(out) AT=5m
.END",
                    new SpiceCompileOptions
                    {
                        Dialect = SpiceDialect.LTspice,
                        ConfigureReader = r => r.UseCustomComponents(),
                    });
                Assert.True(res.Success);
                SpiceSimulationTestHelper.RunSimulations(res.Model);
                Assert.InRange(Math.Abs(res.Model.Measurements["v_end"][0].Value), 0.0, 0.02);
            }

            // 5. Lab 11 Custom zero-allocation CubicResistor Component + ElementSet<double>
            {
                var ckt = new Circuit(
                    new VoltageSource("V1", "in", "0", 2.0),
                    new Resistor("R1", "in", "out", 100.0),
                    new CubicResistor("RCUB", "out", "0", g1: 0.005, g3: 0.010));
                var op = new OP("op");
                var vOut = new RealVoltageExport(op, "out");
                double solved = double.NaN;
                foreach (int code in op.Run(ckt, Simulation.Exports))
                {
                    solved = vOut.Value;
                }

                // Verify KCL: (2.0 - v)/100 == 0.005*v + 0.010*v^3
                double kclResidual = ((2.0 - solved) / 100.0) - (0.005 * solved + 0.010 * solved * solved * solved);
                Assert.True(Math.Abs(kclResidual) < 1e-9, $"CubicResistor KCL mismatch: {kclResidual}");
            }

            // 6. Lab 13 Compiler Pipeline: Out-of-order .PARAM + Subcircuit Flattening + CircuitInspector + SmokeTester
            {
                var res = SpiceCompiler.CompileText(@"Two-Stage Subcircuit Pipeline Demo
V1 in 0 6
X1 in mid DIV Rtop={Rbase}
X2 mid out DIV Rtop={Rbase * 2}
.SUBCKT DIV a b Rtop=1k
R1 a b {Rtop}
R2 b 0 2k
.ENDS
.PARAM Rbase=1k
.OP
.END");
                Assert.True(res.Success);
                var inspector = new CircuitInspector(res.Model);
                var names = inspector.GetComponentNames().ToList();
                Assert.Equal(5, names.Count);

                var smoke = SmokeTester.QuickCheck(res.Model);
                Assert.True(smoke.IsPass, smoke.DiagnosticSummary());
                Assert.InRange(smoke.NodeVoltages["mid"], 3.0, 4.0);
                Assert.InRange(smoke.NodeVoltages["out"], 1.5, 2.2);
            }

            // 7. Lab 14 Quickstart: Stiff RC switch rings negative with FixedTrapezoidal while FixedEuler & Gear stay L-stable
            {
                Circuit MakeStiffRc() => new Circuit(
                    new VoltageSource("V1", "in", "0", new Pulse(1.0, 0.0, 20e-6, 1e-9, 1e-9, 1e-3, 2e-3)),
                    new Resistor("R1", "in", "c", 10.0),
                    new Capacitor("C1", "c", "0", 0.2e-6));

                double SampleAt60us(TimeParameters method)
                {
                    var tran = new Transient("tran", method);
                    var vc = new RealVoltageExport(tran, "c");
                    double best = 0, bestDiff = double.MaxValue;
                    foreach (int _ in tran.Run(MakeStiffRc(), Simulation.Exports))
                    {
                        double diff = Math.Abs(tran.Time - 60e-6);
                        if (diff < bestDiff)
                        {
                            bestDiff = diff;
                            best = vc.Value;
                        }
                    }

                    return best;
                }

                double vTrap = SampleAt60us(new FixedTrapezoidal { Step = 20e-6, StopTime = 120e-6 });
                double vEuler = SampleAt60us(new FixedEuler { Step = 20e-6, StopTime = 120e-6 });
                double vGear = SampleAt60us(new Gear { InitialStep = 20e-6, MaxStep = 20e-6, StopTime = 120e-6 });

                Assert.True(vTrap < -0.09, $"Expected FixedTrapezoidal stiff negative ringing (~ -0.111 V), got {vTrap:F4} V.");
                Assert.InRange(vEuler, 0.0, 0.02);
                Assert.InRange(vGear, -0.005, 0.01);
            }

            // 8. Lab 15 Quickstart: Live 48 kHz adaptive LTE streaming with 64-sample ring buffer & 1-sample lookahead
            {
                const double fs = 48_000.0;
                const double dt = 1.0 / fs;
                var wave = new LiveRingWaveform(fs);
                var ckt = new Circuit(
                    new VoltageSource("VIN", "in", "0", wave),
                    new Resistor("R1", "in", "out", 1_000.0),
                    new Capacitor("C1", "out", "0", 100e-9));

                var tran = new Transient("live", new Trapezoidal { InitialStep = dt, MaxStep = dt, StopTime = 1e9 });
                var vOut = new RealVoltageExport(tran, "out");
                using var it = tran.Run(ckt, Simulation.Exports).GetEnumerator();
                Assert.True(it.MoveNext());

                double prevT = 0, prevY = 0, currT = 0, currY = 0;
                double maxOut = 0;
                for (long n = 1; n <= 96; n++)
                {
                    wave.Push(n, Math.Sin(2.0 * Math.PI * 1000.0 * n * dt));
                    double targetTime = (n - 1) * dt;
                    int subs = 0;
                    while (currT < targetTime && subs++ < 24 && it.MoveNext())
                    {
                        prevT = currT;
                        prevY = currY;
                        currT = tran.Time;
                        currY = vOut.Value;
                    }

                    double ySample = currT > prevT
                        ? prevY + ((currY - prevY) * ((targetTime - prevT) / (currT - prevT)))
                        : currY;
                    Assert.True(double.IsFinite(ySample));
                    maxOut = Math.Max(maxOut, Math.Abs(ySample));
                }

                // 1 kHz through 1 kOhm * 100 nF (fc = 1591.5 Hz) -> theoretical gain = 1 / sqrt(1 + (1000/1591.5)^2) = 0.847
                Assert.InRange(maxOut, 0.80, 0.90);
            }

            // 9. Lab 16 Quickstart: .NOISE Adjoint Transpose (Y^T * z = e_out) audio preamp hiss breakdown
            {
                var ckt = new Circuit(
                    new VoltageSource("VIN", "in", "0", 0.0).SetParameter("acmag", 1.0),
                    new Resistor("RIN", "in", "g", 10_000.0),
                    new Resistor("RG", "g", "0", 100_000.0),
                    new VoltageControlledCurrentSource("GAMP", "0", "out", "g", "0", 2e-3),
                    new Resistor("RP", "out", "0", 20_000.0),
                    new Capacitor("CFILT", "out", "0", 1.5e-9));

                var noise = new Noise("audio-noise", "VIN", "out", new DecadeSweep(20.0, 20_000.0, 25));
                var outDensity = new OutputNoiseDensityExport(noise);
                var inDensity = new InputNoiseDensityExport(noise);

                double out100 = double.NaN, out10k = double.NaN, in100 = double.NaN, in10k = double.NaN;
                double prevF = 0, prevOut = 0, prevRin = 0, prevRg = 0, prevRp = 0;
                double totalOut = 0, rinTotal = 0, rgTotal = 0, rpTotal = 0;
                bool first = true;
                foreach (int code in noise.Run(ckt, Noise.ExportNoise))
                {
                    double f = noise.Frequency;
                    double dOut = outDensity.Value;
                    double dRin = noise.EntityBehaviors["RIN"].GetValue<INoiseBehavior>().OutputNoiseDensity;
                    double dRg = noise.EntityBehaviors["RG"].GetValue<INoiseBehavior>().OutputNoiseDensity;
                    double dRp = noise.EntityBehaviors["RP"].GetValue<INoiseBehavior>().OutputNoiseDensity;

                    // Verify exact uncorrelated sum across all three resistors matches SpiceSharp's state
                    Assert.Equal(dRin + dRg + dRp, dOut, 15);

                    if (!first)
                    {
                        double df = f - prevF;
                        totalOut += 0.5 * (prevOut + dOut) * df;
                        rinTotal += 0.5 * (prevRin + dRin) * df;
                        rgTotal += 0.5 * (prevRg + dRg) * df;
                        rpTotal += 0.5 * (prevRp + dRp) * df;
                    }

                    if (Math.Abs(f - 100.0) < 10.0)
                    {
                        out100 = Math.Sqrt(dOut) * 1e9;
                        in100 = Math.Sqrt(inDensity.Value) * 1e9;
                    }

                    if (Math.Abs(f - 10_000.0) < 800.0)
                    {
                        out10k = Math.Sqrt(dOut) * 1e9;
                        in10k = Math.Sqrt(inDensity.Value) * 1e9;
                    }

                    first = false;
                    prevF = f;
                    prevOut = dOut;
                    prevRin = dRin;
                    prevRg = dRg;
                    prevRp = dRp;
                }

                // Output noise rolls off with CFILT above 5.3 kHz, while input-referred stays razor-flat at ~13.51 nV/rtHz
                Assert.InRange(out100, 480.0, 505.0);
                Assert.True(out10k < out100 * 0.55, $"Expected CFILT treble roll-off at 10 kHz, got out10k={out10k:F1} vs out100={out100:F1}");
                Assert.InRange(in100, 13.3, 13.7);
                Assert.InRange(in10k, 13.3, 13.7);
                Assert.InRange(Math.Sqrt(totalOut) * 1e6, 38.0, 52.0);

                double rinShare = rinTotal / totalOut;
                double rgShare = rgTotal / totalOut;
                double rpShare = rpTotal / totalOut;
                Assert.InRange(rinShare, 0.89, 0.92);
                Assert.InRange(rgShare, 0.08, 0.10);
                Assert.InRange(rpShare, 0.0005, 0.0025);
            }

            // 10. Lab 17 Quickstart: Full 5-behavior custom AudioSoftClipper across .OP, .TEMP, .AC, .TRAN, and .NOISE
            {
                Circuit MakeClipperCircuit(double dcVolts, double acMag, IWaveformDescription tranWave = null)
                {
                    var vsrc = tranWave != null
                        ? new VoltageSource("VIN", "in", "0", tranWave)
                        : new VoltageSource("VIN", "in", "0", dcVolts).SetParameter("acmag", acMag);
                    return new Circuit(
                        vsrc,
                        new Resistor("RSER", "in", "out", 4_700.0),
                        new AudioSoftClipper("CLIP1", "out", "0"));
                }

                // A. .OP + .TEMP: verify ITemperatureBehavior drops clipping knee at 85 C vs 27 C
                double RunDcClip(double tempKelvin)
                {
                    var op = new OP("op");
                    op.BiasingParameters.Temperature = tempKelvin;
                    var vOut = new RealVoltageExport(op, "out");
                    double v = double.NaN;
                    foreach (int code in op.Run(MakeClipperCircuit(1.8, 0.0), Simulation.Exports))
                    {
                        v = vOut.Value;
                    }

                    return v;
                }

                double v27 = RunDcClip(Constants.ReferenceTemperature);
                double v85 = RunDcClip(273.15 + 85.0);
                Assert.InRange(v27, 0.50, 0.56);
                Assert.InRange(v85, 0.36, 0.43);
                Assert.True(v27 - v85 > 0.10, $"Expected .TEMP 85 C thermal drop, got 27C={v27:F3}V vs 85C={v85:F3}V");

                // B. .AC: verify IFrequencyBehavior stamps G_eq + j*omega*Cj
                var ac = new AC("ac", new DecadeSweep(100.0, 100_000.0, 10));
                var acMagExport = new ComplexVoltageExport(ac, "out");
                double gLow = 0, gHigh = 0;
                foreach (int code in ac.Run(MakeClipperCircuit(0.0, 1.0), Simulation.Exports))
                {
                    if (Math.Abs(ac.Frequency - 100.0) < 1.0)
                    {
                        gLow = acMagExport.Value.Magnitude;
                    }

                    if (Math.Abs(ac.Frequency - 100_000.0) < 100.0)
                    {
                        gHigh = acMagExport.Value.Magnitude;
                    }
                }

                Assert.InRange(gLow, 0.98, 1.01);
                Assert.True(gHigh < 0.06, $"Expected Cj=10nF rolloff at 100 kHz, got |H|={gHigh:F4}");

                // C. .TRAN: verify ITimeBehavior soft-clips 1.8 Vpk 1 kHz sine cleanly near +/-0.53 V
                var tran = new Transient("tran", 5e-6, 2e-3);
                var vTran = new RealVoltageExport(tran, "out");
                double peak = 0;
                foreach (int code in tran.Run(MakeClipperCircuit(0.0, 0.0, new Sine(0.0, 1.8, 1000.0)), Simulation.Exports))
                {
                    if (tran.Time >= 1e-3)
                    {
                        peak = Math.Max(peak, Math.Abs(vTran.Value));
                    }
                }

                Assert.InRange(peak, 0.50, 0.56);

                // D. .NOISE: verify INoiseBehavior plugs shot noise (2*q*I) into SpiceSharp's adjoint Y^T solver!
                var noise = new Noise("noise", "VIN", "out", new DecadeSweep(100.0, 10_000.0, 5));
                var nOut = new OutputNoiseDensityExport(noise);
                double totalPsdAt1k = 0, clipDensAt1k = 0, rserDensAt1k = 0;
                foreach (int code in noise.Run(MakeClipperCircuit(0.45, 1.0), Noise.ExportNoise))
                {
                    if (Math.Abs(noise.Frequency - 1000.0) < 10.0)
                    {
                        totalPsdAt1k = nOut.Value;
                        clipDensAt1k = noise.EntityBehaviors["CLIP1"].GetValue<INoiseBehavior>().OutputNoiseDensity;
                        rserDensAt1k = noise.EntityBehaviors["RSER"].GetValue<INoiseBehavior>().OutputNoiseDensity;
                    }
                }

                Assert.True(clipDensAt1k > 0.0, "Custom AudioSoftClipper INoiseBehavior should emit shot noise.");
                Assert.True(totalPsdAt1k > rserDensAt1k, "Custom AudioSoftClipper shot noise must add to total output density.");
                Assert.Equal(rserDensAt1k + clipDensAt1k, totalPsdAt1k, 15);
            }
        }

        private static string FindRepoDirectory(params string[] segments)
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null)
            {
                string candidate = Path.Combine(directory.FullName, Path.Combine(segments));
                if (Directory.Exists(candidate))
                {
                    return candidate;
                }

                directory = directory.Parent;
            }

            throw new DirectoryNotFoundException("Could not locate repository directory: " + Path.Combine(segments));
        }

        private sealed class LiveRingWaveform : ParameterSet<IWaveformDescription>, IWaveformDescription
        {
            private readonly double[] ring = new double[64];
            private readonly double fs;
            private long latest;
            private long oldest;

            public LiveRingWaveform(double sampleRate)
            {
                this.fs = sampleRate;
            }

            public void Push(long idx, double v)
            {
                this.ring[idx & 63] = v;
                this.latest = idx;
                long minOldest = idx - 62;
                if (minOldest > this.oldest)
                {
                    this.oldest = minOldest;
                }
            }

            public double Eval(double t)
            {
                double pos = t * this.fs;
                if (pos <= this.oldest)
                {
                    return this.ring[this.oldest & 63];
                }

                if (pos >= this.latest)
                {
                    return this.ring[this.latest & 63];
                }

                long i = (long)pos;
                double frac = pos - i;
                return this.ring[i & 63] + ((this.ring[(i + 1) & 63] - this.ring[i & 63]) * frac);
            }

            public IWaveform Create(IBindingContext ctx)
            {
                ctx.TryGetState<IIntegrationMethod>(out var method);
                return new Instance(this, method);
            }

            public override IWaveformDescription Clone() => this;

            private sealed class Instance : IWaveform
            {
                private readonly LiveRingWaveform owner;
                private readonly IIntegrationMethod method;

                public Instance(LiveRingWaveform owner, IIntegrationMethod method)
                {
                    this.owner = owner;
                    this.method = method;
                }

                public double Value { get; private set; }

                public void Probe() => this.Value = this.method != null ? this.owner.Eval(this.method.Time) : 0.0;

                public void Accept()
                {
                }
            }
        }

        private sealed class CubicResistor : Component
        {
            private readonly double g1;
            private readonly double g3;

            public CubicResistor(string name, string pos, string neg, double g1, double g3)
                : base(name, 2)
            {
                this.Connect(pos, neg);
                this.g1 = g1;
                this.g3 = g3;
            }

            public override void CreateBehaviors(ISimulation simulation)
            {
                var behaviors = new BehaviorContainer(this.Name);
                var ctx = new ComponentBindingContext(this, simulation, behaviors);
                behaviors.Add(new Biasing(this.Name, ctx, this.g1, this.g3));
                simulation.EntityBehaviors.Add(behaviors);
            }

            private sealed class Biasing : Behavior, IBiasingBehavior
            {
                private readonly double g1;
                private readonly double g3;
                private readonly IVariable<double> vPos;
                private readonly IVariable<double> vNeg;
                private readonly ElementSet<double> elements;

                public Biasing(string name, IComponentBindingContext ctx, double g1, double g3)
                    : base(name)
                {
                    this.g1 = g1;
                    this.g3 = g3;
                    var state = ctx.GetState<IBiasingSimulationState>();
                    this.vPos = state.GetSharedVariable(ctx.Nodes[0]);
                    this.vNeg = state.GetSharedVariable(ctx.Nodes[1]);
                    int p = state.Map[this.vPos];
                    int n = state.Map[this.vNeg];
                    var locs = new[]
                    {
                        new MatrixLocation(p, p),
                        new MatrixLocation(p, n),
                        new MatrixLocation(n, p),
                        new MatrixLocation(n, n),
                    };
                    var rhs = new[] { p, n };
                    this.elements = new ElementSet<double>(state.Solver, locs, rhs);
                }

                public void Load()
                {
                    double v = this.vPos.Value - this.vNeg.Value;
                    double i = (this.g1 * v) + (this.g3 * v * v * v);
                    double geq = this.g1 + (3.0 * this.g3 * v * v);
                    double ieq = i - (geq * v);
                    this.elements.Add(geq, -geq, -geq, geq, -ieq, ieq);
                }
            }
        }

        private sealed class AudioSoftClipperParams : ParameterSet<AudioSoftClipperParams>
        {
            public double Is { get; set; } = 1e-8;

            public double N { get; set; } = 2.0;

            public double Cj { get; set; } = 10e-9;

            public double Gleak { get; set; } = 1e-9;
        }

        private sealed class AudioSoftClipper : Component<AudioSoftClipperParams>
        {
            public AudioSoftClipper(string name, string pos, string neg)
                : base(name, 2)
            {
                this.Connect(pos, neg);
            }

            public override void CreateBehaviors(ISimulation sim)
            {
                var b = new BehaviorContainer(this.Name);
                var ctx = new ComponentBindingContext(this, sim, b);
                if (sim.UsesBehaviors<INoiseBehavior>())
                {
                    b.Add(new NoiseBeh(ctx));
                }
                else if (sim is IFrequencySimulation || sim.UsesBehaviors<IFrequencyBehavior>())
                {
                    b.Add(new FreqBeh(ctx));
                }
                else if (sim.UsesBehaviors<ITimeBehavior>())
                {
                    b.Add(new TimeBeh(ctx));
                }
                else if (sim.UsesBehaviors<IBiasingBehavior>())
                {
                    b.Add(new BiasBeh(ctx));
                }
                else if (sim.UsesBehaviors<ITemperatureBehavior>())
                {
                    b.Add(new TempBeh(ctx));
                }

                sim.EntityBehaviors.Add(b);
            }

            private class TempBeh : Behavior, ITemperatureBehavior
            {
                public TempBeh(IComponentBindingContext ctx)
                    : base(ctx)
                {
                    this.Parameters = ctx.GetParameterSet<AudioSoftClipperParams>();
                    this.TempState = ctx.GetState<ITemperatureSimulationState>();
                }

                protected AudioSoftClipperParams Parameters { get; }

                protected ITemperatureSimulationState TempState { get; }

                protected double Vt { get; private set; }

                protected double VScale { get; private set; }

                protected double IsTemp { get; private set; }

                public virtual void Temperature()
                {
                    double tK = this.TempState.Temperature;
                    this.Vt = (Constants.Boltzmann * tK) / Constants.Charge;
                    this.VScale = this.Parameters.N * this.Vt;
                    this.IsTemp = this.Parameters.Is * Math.Pow(2.0, (tK - Constants.ReferenceTemperature) / 10.0);
                }

                protected void Eval(double v, out double i, out double g, out double iShotAbs)
                {
                    const double lim = 20.0;
                    double x = v / this.VScale;
                    if (Math.Abs(x) <= lim)
                    {
                        i = (2.0 * this.IsTemp * Math.Sinh(x)) + (this.Parameters.Gleak * v);
                        g = ((2.0 * this.IsTemp / this.VScale) * Math.Cosh(x)) + this.Parameters.Gleak;
                        iShotAbs = 2.0 * this.IsTemp * Math.Cosh(Math.Abs(x));
                    }
                    else
                    {
                        double s = Math.Sign(x);
                        double gEdge = (2.0 * this.IsTemp / this.VScale) * Math.Cosh(lim);
                        i = (2.0 * this.IsTemp * Math.Sinh(s * lim)) + (gEdge * (v - (s * lim * this.VScale))) + (this.Parameters.Gleak * v);
                        g = gEdge + this.Parameters.Gleak;
                        iShotAbs = 2.0 * this.IsTemp * Math.Cosh(lim);
                    }
                }
            }

            private class BiasBeh : TempBeh, IBiasingBehavior, IConvergenceBehavior
            {
                public BiasBeh(IComponentBindingContext ctx)
                    : base(ctx)
                {
                    var bias = ctx.GetState<IBiasingSimulationState>();
                    this.VPos = bias.GetSharedVariable(ctx.Nodes[0]);
                    this.VNeg = bias.GetSharedVariable(ctx.Nodes[1]);
                    int p = bias.Map[this.VPos];
                    int n = bias.Map[this.VNeg];
                    this.Elements = new ElementSet<double>(
                        bias.Solver,
                        new[] { new MatrixLocation(p, p), new MatrixLocation(p, n), new MatrixLocation(n, p), new MatrixLocation(n, n) },
                        new[] { p, n });
                }

                protected IVariable<double> VPos { get; }

                protected IVariable<double> VNeg { get; }

                protected ElementSet<double> Elements { get; }

                protected double LastV { get; set; }

                protected double LastI { get; set; }

                protected double LastG { get; set; }

                protected double LastShotAbs { get; set; }

                void IBiasingBehavior.Load() => this.LoadBias();

                bool IConvergenceBehavior.IsConvergent()
                {
                    double vNow = this.VPos.Value - this.VNeg.Value;
                    this.Eval(vNow, out double iNow, out _, out _);
                    double iPred = this.LastI + (this.LastG * (vNow - this.LastV));
                    double tol = (1e-3 * Math.Max(Math.Abs(iPred), Math.Abs(iNow))) + 1e-12;
                    return Math.Abs(iPred - iNow) <= tol;
                }

                protected virtual void LoadBias()
                {
                    double v = this.VPos.Value - this.VNeg.Value;
                    this.Eval(v, out double i, out double g, out double iShot);
                    double ieq = i - (g * v);
                    this.LastV = v;
                    this.LastI = i;
                    this.LastG = g;
                    this.LastShotAbs = iShot;
                    this.Elements.Add(g, -g, -g, g, -ieq, ieq);
                }
            }

            private class FreqBeh : BiasBeh, IFrequencyBehavior
            {
                private readonly ElementSet<Complex> cElems;

                public FreqBeh(IComponentBindingContext ctx)
                    : base(ctx)
                {
                    this.CState = ctx.GetState<IComplexSimulationState>();
                    this.CPos = this.CState.GetSharedVariable(ctx.Nodes[0]);
                    this.CNeg = this.CState.GetSharedVariable(ctx.Nodes[1]);
                    int p = this.CState.Map[this.CPos];
                    int n = this.CState.Map[this.CNeg];
                    this.cElems = new ElementSet<Complex>(
                        this.CState.Solver,
                        new[] { new MatrixLocation(p, p), new MatrixLocation(p, n), new MatrixLocation(n, p), new MatrixLocation(n, n) });
                }

                protected IComplexSimulationState CState { get; }

                protected IVariable<Complex> CPos { get; }

                protected IVariable<Complex> CNeg { get; }

                void IFrequencyBehavior.InitializeParameters()
                {
                    this.Eval(this.VPos.Value - this.VNeg.Value, out double i, out double g, out double iShot);
                    this.LastI = i;
                    this.LastG = g;
                    this.LastShotAbs = iShot;
                }

                void IFrequencyBehavior.Load()
                {
                    Complex y = this.LastG + (this.CState.Laplace * this.Parameters.Cj);
                    this.cElems.Add(y, -y, -y, y);
                }
            }

            private sealed class TimeBeh : BiasBeh, ITimeBehavior
            {
                private readonly ITimeSimulationState tState;
                private readonly IDerivative qCap;

                public TimeBeh(IComponentBindingContext ctx)
                    : base(ctx)
                {
                    this.tState = ctx.GetState<ITimeSimulationState>();
                    this.qCap = ctx.GetState<IIntegrationMethod>().CreateDerivative(true);
                }

                void ITimeBehavior.InitializeStates()
                {
                    this.qCap.Value = this.Parameters.Cj * (this.VPos.Value - this.VNeg.Value);
                }

                protected override void LoadBias()
                {
                    base.LoadBias();
                    if (this.tState.UseDc || this.Parameters.Cj <= 0.0)
                    {
                        return;
                    }

                    double v = this.VPos.Value - this.VNeg.Value;
                    this.qCap.Value = this.Parameters.Cj * v;
                    this.qCap.Derive();
                    var c = this.qCap.GetContributions(this.Parameters.Cj, v);
                    this.Elements.Add(c.Jacobian, -c.Jacobian, -c.Jacobian, c.Jacobian, -c.Rhs, c.Rhs);
                }
            }

            private sealed class NoiseBeh : FreqBeh, INoiseBehavior
            {
                private readonly NoiseShot shot;
                private readonly NoiseThermal leak;

                public NoiseBeh(IComponentBindingContext ctx)
                    : base(ctx)
                {
                    this.shot = new NoiseShot("shot", this.CPos, this.CNeg);
                    this.leak = new NoiseThermal("leak", this.CPos, this.CNeg);
                }

                public double OutputNoiseDensity => this.shot.OutputNoiseDensity + this.leak.OutputNoiseDensity;

                public double TotalOutputNoise => this.shot.TotalOutputNoise + this.leak.TotalOutputNoise;

                public double TotalInputNoise => this.shot.TotalInputNoise + this.leak.TotalInputNoise;

                void INoiseSource.Initialize()
                {
                    this.shot.Initialize();
                    this.leak.Initialize();
                }

                void INoiseBehavior.Load()
                {
                }

                void INoiseBehavior.Compute()
                {
                    this.shot.Compute(this.LastShotAbs);
                    this.leak.Compute(this.Parameters.Gleak, this.TempState.Temperature);
                }
            }
        }
    }
}
