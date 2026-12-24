using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using SpiceSharp;
using SpiceSharp.Algebra;
using SpiceSharp.Behaviors;
using SpiceSharp.Components;
using SpiceSharp.Entities;
using SpiceSharp.ParameterSets;
using SpiceSharp.Simulations;
using SpiceSharp.Simulations.IntegrationMethods;
using SpiceSharpParser.Analysis;
using SpiceSharpParser.Common;
using SpiceSharpParser.CustomComponents;
using SpiceSharpParser.Testing;
using Xunit;
using Xunit.Abstractions;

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
        };

        private static readonly string[] AllSolverArticleFiles =
            SolverLabs.Select(x => x.Guide).Concat(new[] { "spicesharp-under-the-hood-junior-labs.md" }).ToArray();

        private readonly ITestOutputHelper output;

        public SolverJuniorLabsTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        public static IEnumerable<object[]> SolverSpiceSnippets
        {
            get
            {
                string articlesDir = FindRepoDirectory("src", "docs", "articles");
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

            this.output.WriteLine("PASS: {0} #{1} — {2}", fileName, snippetIndex, title);
        }

        [Fact]
        public void AllFifteenSolverLabs_HaveGuidesPlaygroundsSvgFiguresAndCrossLinks()
        {
            string docsDir = FindRepoDirectory("src", "docs");
            string articlesDir = Path.Combine(docsDir, "articles");
            string interactiveDir = Path.Combine(docsDir, "interactive");
            string figuresDir = Path.Combine(docsDir, "figures");

            string hubPath = Path.Combine(articlesDir, "spicesharp-under-the-hood-junior-labs.md");
            Assert.True(File.Exists(hubPath), "Missing solver labs master hub.");
            string hubContent = File.ReadAllText(hubPath);

            string archContent = File.ReadAllText(Path.Combine(articlesDir, "spicesharp-architecture.md"));
            string indexContent = File.ReadAllText(Path.Combine(docsDir, "index.md"));
            Assert.Contains("spicesharp-under-the-hood-junior-labs.md", archContent);
            Assert.Contains("spicesharp-under-the-hood-junior-labs.md", indexContent);

            Assert.Equal(15, SolverLabs.Length);

            foreach (var (guide, html, svg) in SolverLabs)
            {
                string guidePath = Path.Combine(articlesDir, guide);
                string htmlPath = Path.Combine(interactiveDir, html);
                string svgPath = Path.Combine(figuresDir, svg);

                Assert.True(File.Exists(guidePath), $"Missing solver junior guide: {guidePath}");
                Assert.True(File.Exists(htmlPath), $"Missing solver interactive HTML lab: {htmlPath}");
                Assert.True(File.Exists(svgPath), $"Missing solver SVG figure: {svgPath}");

                Assert.True(new FileInfo(guidePath).Length > 2500, $"Guide unexpectedly small: {guide}");
                Assert.True(new FileInfo(htmlPath).Length > 8000, $"Interactive HTML lab unexpectedly small: {html}");
                Assert.True(new FileInfo(svgPath).Length > 4000, $"SVG plot unexpectedly small: {svg}");

                string guideText = File.ReadAllText(guidePath);
                Assert.Contains(html, guideText);
                Assert.Contains(svg, guideText);
                Assert.Contains("spicesharp-under-the-hood-junior-labs.md", guideText);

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
    }
}
