using System.Runtime.CompilerServices;
using SpiceSharp.Behaviors;
using SpiceSharp.Components;
using SpiceSharp.Components.BehavioralSources;
using SpiceSharp.Entities;
using SpiceSharp.Simulations;
using SpiceSharpBehavioral.Parsers.Nodes;
using SpiceSharpParser.Common;
using SpiceSharpParser.CustomComponents;
using SpiceSharpParser.ModelReaders.Netlist.Spice;

namespace TubeAudioStudio;

/// <summary>Fixed-step time integration method for <see cref="FastKorenMnaTranSolver"/>.</summary>
public enum DkMnaIntegrationMethod
{
    FixedTrapezoidal = 0,
    FixedGear2 = 1,
    FixedEuler = 2,
}

/// <summary>
/// High-speed, mathematically exact fixed-step SPICE .TRAN solver using Pre-Factorized MNA
/// Schur-Complement / Discrete K-Method reduction onto the nonlinear Koren vacuum-tube ports.
/// Supports <see cref="DkMnaIntegrationMethod.FixedTrapezoidal"/> (2nd-order A-stable),
/// <see cref="DkMnaIntegrationMethod.FixedGear2"/> (2nd-order BDF2 L-stable), and
/// <see cref="DkMnaIntegrationMethod.FixedEuler"/> (1st-order Backward Euler L-stable).
///
/// Built automatically from SpiceSharpParser's flattened <see cref="SpiceSharp.Circuit"/> and solved .OP state:
/// - Stamps every linear R, C, L companion conductance, V, and E (VCVS) into the exact MNA matrix A once,
///   then projects A^-1 onto the M nonlinear tube ports (M = 2..12).
/// - Solves the exact M x M nonlinear KCL residual F(v) = v - v0 + Z_pp * i_nl(v) = 0 per sample via
///   stack-allocated Newton-Raphson with fused analytic Koren derivatives, then updates all C/L
///   companion states without any heap allocation.
/// - Re-projects A^-1 in ~5-10 us when potentiometers or CK/Cab switches change, preserving C/L states.
/// </summary>
internal sealed class FastKorenMnaTranSolver
{
    // Constant ln(1 + exp(-30)) for smooth C^1 continuity at x = 30
    private const double Log1pExpNeg30 = 9.357622968840175e-14;

    private readonly record struct ResistorSpec(string Name, int NPlus, int NMinus, double InitialOhms);
    private readonly record struct ReactiveSpec(bool IsInductor, int NPlus, int NMinus, double Value, double InitV, double InitI);
    private readonly record struct VSourceSpec(bool IsVin, int NPlus, int NMinus, int BranchRow, double DcVolts);
    private readonly record struct VcvsSpec(string Name, int Pos, int Neg, int ContPos, int ContNeg, int BranchRow, double InitialGain);

    private readonly struct TriodeTube
    {
        public readonly int PortOffset; // 2 ports: [0] = Vgk (G->K), [1] = Vpk (P->K)
        public readonly double Kp, InvKp, InvMu, Kvb, Vct, Ig1, Ex, TwoOverKg1, TwoExOverKg1;

        public TriodeTube(int portOffset, double mu, double ex, double kg1, double kp, double kvb, double vct, double ig1)
        {
            PortOffset = portOffset;
            Kp = kp;
            InvKp = 1.0 / kp;
            InvMu = 1.0 / mu;
            Kvb = kvb;
            Vct = vct;
            Ig1 = ig1;
            Ex = ex;
            TwoOverKg1 = 2.0 / kg1;
            TwoExOverKg1 = (2.0 * ex) / kg1;
        }
    }

    private readonly struct PentodeTube
    {
        public readonly int PortOffset; // 3 ports: [0] = Vg1k (G1->K), [1] = Vg2k (G2->K), [2] = Vpk (P->K)
        public readonly double Kp, InvKp, InvMu, Kvb, InvKvb, OnePlusKvbSq, Vct, Ig1, Ex;
        public readonly double TwoOverKg1, InvKg2;

        public PentodeTube(int portOffset, double mu, double ex, double kg1, double kg2, double kp, double kvb, double vct, double ig1)
        {
            PortOffset = portOffset;
            Kp = kp;
            InvKp = 1.0 / kp;
            InvMu = 1.0 / mu;
            Kvb = kvb;
            InvKvb = 1.0 / kvb;
            OnePlusKvbSq = 1.0 + (kvb * kvb);
            Vct = vct;
            Ig1 = ig1;
            Ex = ex;
            TwoOverKg1 = 2.0 / kg1;
            InvKg2 = 1.0 / kg2;
        }
    }

    private readonly struct PortPair
    {
        public readonly int NodeA; // +1 (current leaves NodeA)
        public readonly int NodeC; // -1 (current enters NodeC / Cathode)
        public readonly bool IsPlateLike;

        public PortPair(int nodeA, int nodeC, bool isPlateLike)
        {
            NodeA = nodeA;
            NodeC = nodeC;
            IsPlateLike = isPlateLike;
        }
    }

    private readonly int numNodes;
    private readonly int mnaSize;      // N = numNodes + numBranches
    private readonly int numReact;     // S = capacitors + inductors
    private readonly int numPorts;     // M = 2*numTriodes + 3*numPentodes
    private readonly int outNode;      // index of "ac_out"
    private readonly DkMnaIntegrationMethod integrationMethod;

    private readonly double[] resistorConductances;
    private readonly int[] resPlus;
    private readonly int[] resMinus;
    private readonly Dictionary<string, int> resistorIndexByName;

    private readonly double[] vcvsGains;
    private readonly VcvsSpec[] vcvsSpecs;
    private readonly Dictionary<string, int> vcvsIndexByName;

    private readonly VSourceSpec[] vSources;
    private double globalRailScale = 1.0;

    private readonly bool[] reactIsInductor;
    private readonly int[] reactPlus;
    private readonly int[] reactMinus;
    private readonly double[] reactG;      // Trap: 2C/dt or dt/2L · Gear2: 3C/2dt or 2dt/3L · Euler: C/dt or dt/L
    private readonly double[] reactVPrev;  // v[k-1]
    private readonly double[] reactIPrev;  // i[k-1]
    private readonly double[] reactSrc;    // companion current source s[k]

    private readonly PortPair[] ports;
    private readonly TriodeTube[] triodes;
    private readonly PentodeTube[] pentodes;
    private readonly double[] portV;      // current / previous converged port voltages (length M)

    // Pre-projected dense Green's / Schur matrices (updated in ~6 us only when pots/switches move!)
    private readonly double[] vPortDc;    // [M]
    private readonly double[] kPortVin;   // [M]
    private readonly double[] zPortHist;  // [M * S]
    private readonly double[] zPortPort;  // [M * M]

    private readonly double[] vReactDc;   // [S]
    private readonly double[] kReactVin;  // [S]
    private readonly double[] zReactHist; // [S * S]
    private readonly double[] zReactPort; // [S * M]

    private double vOutDc;
    private double kOutVin;
    private readonly double[] zOutHist;   // [S]
    private readonly double[] zOutPort;   // [M]

    // Pre-allocated workspace for zero-allocation MNA re-factorization on live knob moves
    private readonly int rhsCols;         // 2 + S + M
    private readonly double[] workA;      // [N * N]
    private readonly double[] workRhs;    // [N * rhsCols]

    private FastKorenMnaTranSolver(
        int numNodes,
        int mnaSize,
        int outNode,
        double dt,
        DkMnaIntegrationMethod integrationMethod,
        ResistorSpec[] resSpecs,
        VcvsSpec[] vcvsSpecs,
        VSourceSpec[] vSources,
        ReactiveSpec[] reactSpecs,
        PortPair[] ports,
        TriodeTube[] triodes,
        PentodeTube[] pentodes,
        double[] initPortV)
    {
        this.numNodes = numNodes;
        this.mnaSize = mnaSize;
        this.outNode = outNode;
        this.integrationMethod = integrationMethod;
        numReact = reactSpecs.Length;
        numPorts = ports.Length;

        resistorConductances = new double[resSpecs.Length];
        resPlus = new int[resSpecs.Length];
        resMinus = new int[resSpecs.Length];
        resistorIndexByName = new Dictionary<string, int>(resSpecs.Length, StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < resSpecs.Length; i++)
        {
            resistorConductances[i] = 1.0 / Math.Max(1e-6, resSpecs[i].InitialOhms);
            resPlus[i] = resSpecs[i].NPlus;
            resMinus[i] = resSpecs[i].NMinus;
            resistorIndexByName[resSpecs[i].Name] = i;
        }

        this.vcvsSpecs = vcvsSpecs;
        vcvsGains = new double[vcvsSpecs.Length];
        vcvsIndexByName = new Dictionary<string, int>(vcvsSpecs.Length, StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < vcvsSpecs.Length; i++)
        {
            vcvsGains[i] = vcvsSpecs[i].InitialGain;
            vcvsIndexByName[vcvsSpecs[i].Name] = i;
        }

        this.vSources = vSources;

        reactIsInductor = new bool[numReact];
        reactPlus = new int[numReact];
        reactMinus = new int[numReact];
        reactG = new double[numReact];
        reactVPrev = new double[numReact];
        reactIPrev = new double[numReact];
        reactSrc = new double[numReact];

        for (int s = 0; s < numReact; s++)
        {
            var rs = reactSpecs[s];
            reactIsInductor[s] = rs.IsInductor;
            reactPlus[s] = rs.NPlus;
            reactMinus[s] = rs.NMinus;
            double g = integrationMethod switch
            {
                DkMnaIntegrationMethod.FixedGear2 => rs.IsInductor ? ((2.0 * dt) / (3.0 * rs.Value)) : ((1.5 * rs.Value) / dt),
                DkMnaIntegrationMethod.FixedEuler => rs.IsInductor ? (dt / rs.Value) : (rs.Value / dt),
                _ => rs.IsInductor ? (dt / (2.0 * rs.Value)) : ((2.0 * rs.Value) / dt),
            };
            reactG[s] = g;
            reactVPrev[s] = rs.InitV;
            reactIPrev[s] = rs.InitI;
            // At exact DC equilibrium (.OP): i_C = 0 -> s_C = G_C * V_op; v_L = 0 -> s_L = -I_op (all 3 methods!).
            reactSrc[s] = integrationMethod switch
            {
                DkMnaIntegrationMethod.FixedGear2 => rs.IsInductor ? -rs.InitI : (g * rs.InitV),
                DkMnaIntegrationMethod.FixedEuler => rs.IsInductor ? -rs.InitI : (g * rs.InitV),
                _ => rs.IsInductor ? -((g * rs.InitV) + rs.InitI) : ((g * rs.InitV) + rs.InitI),
            };
        }

        this.ports = ports;
        this.triodes = triodes;
        this.pentodes = pentodes;
        portV = initPortV;

        vPortDc = new double[numPorts];
        kPortVin = new double[numPorts];
        zPortHist = new double[numPorts * numReact];
        zPortPort = new double[numPorts * numPorts];

        vReactDc = new double[numReact];
        kReactVin = new double[numReact];
        zReactHist = new double[numReact * numReact];
        zReactPort = new double[numReact * numPorts];

        zOutHist = new double[numReact];
        zOutPort = new double[numPorts];

        rhsCols = 2 + numReact + numPorts;
        workA = new double[mnaSize * mnaSize];
        workRhs = new double[mnaSize * rhsCols];

        RebuildProjections();
    }

    public int PortCount => numPorts;
    public int ReactiveCount => numReact;
    public int MnaDimension => mnaSize;
    public DkMnaIntegrationMethod IntegrationMethod => integrationMethod;

    /// <summary>
    /// Attempts to build the exact Schur-complement pre-factorized MNA solver from a compiled
    /// SpiceSharpModel (running its .OP simulation first to capture exact DC bias &amp; SOA).
    /// </summary>
    public static bool TryCreate(
        SpiceSharpModel model,
        double dt,
        DkMnaIntegrationMethod integrationMethod,
        out FastKorenMnaTranSolver? solver,
        out double opVp,
        out double opIp)
    {
        solver = null;
        var circuit = model.Circuit;

        var opNodeVolts = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase) { ["0"] = 0.0 };
        var opIndCurrents = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

        foreach (var sim in model.Simulations)
        {
            if (sim is OpWithEvents op)
            {
                var indExports = new List<(string Name, RealPropertyExport Export)>();
                foreach (var ent in circuit)
                {
                    if (ent is Inductor ind)
                    {
                        indExports.Add((ind.Name, new RealPropertyExport(op, ind.Name, "i")));
                    }
                }

                op.EventExportData += (_, _) =>
                {
                    var state = op.GetState<IBiasingSimulationState>();
                    foreach (var ent in circuit)
                    {
                        if (ent is IComponent comp)
                        {
                            for (int i = 0; i < comp.Nodes.Count; i++)
                            {
                                string n = comp.Nodes[i];
                                if (!opNodeVolts.ContainsKey(n))
                                {
                                    opNodeVolts[n] = state.GetSharedVariable(n).Value;
                                }
                            }
                        }
                    }

                    foreach (var (name, exp) in indExports)
                    {
                        double val = exp.Value;
                        if (double.IsFinite(val)) opIndCurrents[name] = val;
                    }
                };
            }

            sim.Execute(circuit);
        }

        opVp = TubeAudioEngine.ReadMeas(model, "op_vp", 200.0);
        opIp = Math.Abs(TubeAudioEngine.ReadMeas(model, "op_ip", 0.001));

        // Collect native KorenTriode/KorenPentode components (from UseCustomComponents()) and/or
        // behavioral subcircuit groups (<Instance>.XSECTION) when compiled without UseCustomComponents().
        var nativeTriodes = new List<KorenTriode>();
        var nativePentodes = new List<KorenPentode>();
        var behByPrefix = new Dictionary<string, Dictionary<string, BehavioralComponent>>(StringComparer.OrdinalIgnoreCase);
        var linearEntities = new List<IEntity>();

        foreach (var ent in circuit)
        {
            if (ent is KorenTriode kt)
            {
                nativeTriodes.Add(kt);
            }
            else if (ent is KorenPentode kp)
            {
                nativePentodes.Add(kp);
            }
            else if (ent is BehavioralComponent bc)
            {
                int dot = bc.Name.LastIndexOf('.');
                if (dot <= 0) return false;
                string prefix = bc.Name[..dot];
                string leaf = bc.Name[(dot + 1)..];
                if (!behByPrefix.TryGetValue(prefix, out var map))
                {
                    map = new Dictionary<string, BehavioralComponent>(StringComparer.OrdinalIgnoreCase);
                    behByPrefix[prefix] = map;
                }

                map[leaf] = bc;
            }
            else if (ent is Resistor or Capacitor or Inductor or VoltageSource or VoltageControlledVoltageSource)
            {
                linearEntities.Add(ent);
            }
            else
            {
                return false; // Unknown entity -> caller can fall back safely
            }
        }

        int totalTubes = nativeTriodes.Count + nativePentodes.Count + behByPrefix.Count;
        if (totalTubes == 0 || totalTubes > 8)
        {
            return false;
        }

        // Assign compact MNA node indices 0..numNodes-1 only to active external/circuit nodes (skipping "0" and internal BX/BE1 nodes)
        var nodeMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        int MapNode(string name)
        {
            if (name == "0" || string.Equals(name, "gnd", StringComparison.OrdinalIgnoreCase)) return -1;
            if (!nodeMap.TryGetValue(name, out int id))
            {
                id = nodeMap.Count;
                nodeMap[name] = id;
            }

            return id;
        }

        double GetOpV(string name) => opNodeVolts.TryGetValue(name, out double v) ? v : 0.0;

        foreach (var ent in linearEntities)
        {
            if (ent is IComponent comp)
            {
                int pinCount = ent is VoltageControlledVoltageSource ? 4 : 2;
                for (int i = 0; i < pinCount && i < comp.Nodes.Count; i++)
                {
                    MapNode(comp.Nodes[i]);
                }
            }
        }

        var portList = new List<PortPair>();
        var triodeList = new List<TriodeTube>();
        var pentodeList = new List<PentodeTube>();
        var initPortVolts = new List<double>();
        var resList = new List<ResistorSpec>();
        var reactList = new List<ReactiveSpec>();

        foreach (var kt in nativeTriodes)
        {
            string nP = kt.Nodes[0], nG = kt.Nodes[1], nK = kt.Nodes[2];
            int iP = MapNode(nP), iG = MapNode(nG), iK = MapNode(nK);
            var tp = kt.Parameters;
            double m = tp.ParallelMultiplier;

            resList.Add(new ResistorSpec(kt.Name + "$RPK", iP, iK, 1e12 / m));
            resList.Add(new ResistorSpec(kt.Name + "$RGK", iG, iK, 1e12 / m));
            if (tp.Cgk > 0.0) reactList.Add(new ReactiveSpec(false, iG, iK, tp.Cgk * m, GetOpV(nG) - GetOpV(nK), 0.0));
            if (tp.Cgp > 0.0) reactList.Add(new ReactiveSpec(false, iG, iP, tp.Cgp * m, GetOpV(nG) - GetOpV(nP), 0.0));
            if (tp.Cpk > 0.0) reactList.Add(new ReactiveSpec(false, iP, iK, tp.Cpk * m, GetOpV(nP) - GetOpV(nK), 0.0));

            int offset = portList.Count;
            portList.Add(new PortPair(iG, iK, isPlateLike: false));
            portList.Add(new PortPair(iP, iK, isPlateLike: true));
            initPortVolts.Add(GetOpV(nG) - GetOpV(nK));
            initPortVolts.Add(GetOpV(nP) - GetOpV(nK));
            triodeList.Add(new TriodeTube(offset, tp.Mu, tp.Ex, tp.Kg1 / m, tp.Kp, tp.Kvb, tp.Vct, tp.Ig1 * m));
        }

        foreach (var kp in nativePentodes)
        {
            string nP = kp.Nodes[0], nG2 = kp.Nodes[1], nG1 = kp.Nodes[2], nK = kp.Nodes[3];
            int iP = MapNode(nP), iG2 = MapNode(nG2), iG1 = MapNode(nG1), iK = MapNode(nK);
            var pp = kp.Parameters;
            double m = pp.ParallelMultiplier;

            resList.Add(new ResistorSpec(kp.Name + "$RPK", iP, iK, 1e12 / m));
            resList.Add(new ResistorSpec(kp.Name + "$RG2K", iG2, iK, 1e12 / m));
            resList.Add(new ResistorSpec(kp.Name + "$RG1K", iG1, iK, 1e12 / m));
            if (pp.Cgk > 0.0) reactList.Add(new ReactiveSpec(false, iG1, iK, pp.Cgk * m, GetOpV(nG1) - GetOpV(nK), 0.0));
            if (pp.Cgp > 0.0) reactList.Add(new ReactiveSpec(false, iG1, iP, pp.Cgp * m, GetOpV(nG1) - GetOpV(nP), 0.0));
            if (pp.Cpk > 0.0) reactList.Add(new ReactiveSpec(false, iP, iK, pp.Cpk * m, GetOpV(nP) - GetOpV(nK), 0.0));

            int offset = portList.Count;
            portList.Add(new PortPair(iG1, iK, isPlateLike: false));
            portList.Add(new PortPair(iG2, iK, isPlateLike: true));
            portList.Add(new PortPair(iP, iK, isPlateLike: true));
            initPortVolts.Add(GetOpV(nG1) - GetOpV(nK));
            initPortVolts.Add(GetOpV(nG2) - GetOpV(nK));
            initPortVolts.Add(GetOpV(nP) - GetOpV(nK));
            pentodeList.Add(new PentodeTube(offset, pp.Mu, pp.Ex, pp.Kg1 / m, pp.Kg2 / m, pp.Kp, pp.Kvb, pp.Vct, pp.Ig1 * m));
        }

        foreach (var (_, group) in behByPrefix)
        {
            if (group.Count == 3 &&
                group.TryGetValue("BX", out var bx) &&
                group.TryGetValue("BPLATE", out var bp) &&
                group.TryGetValue("BGRID", out var bg))
            {
                // KOREN_TRIODE
                var cBx = CollectConstants(bx.Parameters.Function);
                var cBp = CollectConstants(bp.Parameters.Function);
                var cBg = CollectConstants(bg.Parameters.Function);
                if (cBx.Count < 5 || cBp.Count < 9 || cBg.Count < 1) return false;

                double kp = cBx[0], mu = cBx[2], vct = cBx[3], kvb = cBx[4];
                double kg1 = cBp[1], ex = cBp[^1];
                double ig1 = cBg[0];

                string nP = bp.Nodes[0], nK = bp.Nodes[1], nG = bg.Nodes[0];
                int iP = MapNode(nP), iG = MapNode(nG), iK = MapNode(nK);

                int offset = portList.Count;
                portList.Add(new PortPair(iG, iK, isPlateLike: false));
                portList.Add(new PortPair(iP, iK, isPlateLike: true));
                initPortVolts.Add(GetOpV(nG) - GetOpV(nK));
                initPortVolts.Add(GetOpV(nP) - GetOpV(nK));
                triodeList.Add(new TriodeTube(offset, mu, ex, kg1, kp, kvb, vct, ig1));
            }
            else if (group.Count == 5 &&
                     group.TryGetValue("BX", out var pbx) &&
                     group.ContainsKey("BE1") &&
                     group.TryGetValue("BPLATE", out var pbp) &&
                     group.TryGetValue("BSCREEN", out var pbs) &&
                     group.TryGetValue("BGRID", out var pbg))
            {
                // KOREN_PENTODE
                var cBx = CollectConstants(pbx.Parameters.Function);
                var cBp = CollectConstants(pbp.Parameters.Function);
                var cBs = CollectConstants(pbs.Parameters.Function);
                var cBg = CollectConstants(pbg.Parameters.Function);
                if (cBx.Count < 8 || cBp.Count < 6 || cBs.Count < 2 || cBg.Count < 1) return false;

                double kp = cBx[0], mu = cBx[2], vct = cBx[5], kvb = cBp[5];
                double kg1 = cBp[1], ex = cBp[3], kg2 = cBs[1], ig1 = cBg[0];

                string nP = pbp.Nodes[0], nK = pbp.Nodes[1], nG2 = pbs.Nodes[0], nG1 = pbg.Nodes[0];
                int iP = MapNode(nP), iG2 = MapNode(nG2), iG1 = MapNode(nG1), iK = MapNode(nK);

                int offset = portList.Count;
                portList.Add(new PortPair(iG1, iK, isPlateLike: false));
                portList.Add(new PortPair(iG2, iK, isPlateLike: true));
                portList.Add(new PortPair(iP, iK, isPlateLike: true));
                initPortVolts.Add(GetOpV(nG1) - GetOpV(nK));
                initPortVolts.Add(GetOpV(nG2) - GetOpV(nK));
                initPortVolts.Add(GetOpV(nP) - GetOpV(nK));
                pentodeList.Add(new PentodeTube(offset, mu, ex, kg1, kg2, kp, kvb, vct, ig1));
            }
            else
            {
                return false;
            }
        }

        int outIdx = MapNode("ac_out");
        int nNodes = nodeMap.Count;
        int nextBranch = nNodes;

        var vsList = new List<VSourceSpec>();
        var vcvsList = new List<VcvsSpec>();

        foreach (var ent in linearEntities)
        {
            switch (ent)
            {
                case Resistor r:
                    resList.Add(new ResistorSpec(r.Name, MapNode(r.Nodes[0]), MapNode(r.Nodes[1]), r.Parameters.Resistance));
                    break;
                case Capacitor c:
                {
                    string n0 = c.Nodes[0], n1 = c.Nodes[1];
                    reactList.Add(new ReactiveSpec(false, MapNode(n0), MapNode(n1), c.Parameters.Capacitance, GetOpV(n0) - GetOpV(n1), 0.0));
                    break;
                }
                case Inductor ind:
                {
                    string n0 = ind.Nodes[0], n1 = ind.Nodes[1];
                    double i0 = opIndCurrents.TryGetValue(ind.Name, out double ii) ? ii : 0.0;
                    reactList.Add(new ReactiveSpec(true, MapNode(n0), MapNode(n1), ind.Parameters.Inductance, GetOpV(n0) - GetOpV(n1), i0));
                    break;
                }
                case VoltageSource vs:
                {
                    bool isVin = string.Equals(vs.Name, "VIN", StringComparison.OrdinalIgnoreCase);
                    vsList.Add(new VSourceSpec(isVin, MapNode(vs.Nodes[0]), MapNode(vs.Nodes[1]), nextBranch++, isVin ? 0.0 : vs.Parameters.DcValue));
                    break;
                }
                case VoltageControlledVoltageSource e:
                    vcvsList.Add(new VcvsSpec(
                        e.Name,
                        MapNode(e.Nodes[0]),
                        MapNode(e.Nodes[1]),
                        MapNode(e.Nodes[2]),
                        MapNode(e.Nodes[3]),
                        nextBranch++,
                        e.Parameters.Coefficient));
                    break;
            }
        }

        if (portList.Count == 0 || portList.Count > 24) return false;

        solver = new FastKorenMnaTranSolver(
            nNodes,
            nextBranch,
            outIdx,
            dt,
            integrationMethod,
            resList.ToArray(),
            vcvsList.ToArray(),
            vsList.ToArray(),
            reactList.ToArray(),
            portList.ToArray(),
            triodeList.ToArray(),
            pentodeList.ToArray(),
            initPortVolts.ToArray());
        return true;
    }

    private static List<double> CollectConstants(Node root)
    {
        var list = new List<double>(12);
        Walk(root, list);
        return list;

        static void Walk(Node? n, List<double> dst)
        {
            if (n == null) return;
            switch (n)
            {
                case ConstantNode cn:
                    dst.Add(cn.Literal);
                    break;
                case UnaryOperatorNode un:
                    Walk(un.Argument, dst);
                    break;
                case BinaryOperatorNode bn:
                    Walk(bn.Left, dst);
                    Walk(bn.Right, dst);
                    break;
                case FunctionNode fn:
                    for (int i = 0; i < fn.Arguments.Count; i++) Walk(fn.Arguments[i], dst);
                    break;
                case TernaryOperatorNode tn:
                    Walk(tn.Condition, dst);
                    Walk(tn.IfTrue, dst);
                    Walk(tn.IfFalse, dst);
                    break;
            }
        }
    }

    public bool TryGetResistor(string name, out double ohms)
    {
        if (resistorIndexByName.TryGetValue(name, out int idx))
        {
            double g = resistorConductances[idx];
            ohms = g > 1e-18 ? 1.0 / g : 1e12;
            return true;
        }

        ohms = 0;
        return false;
    }

    public bool TryGetVcvs(string name, out double gain)
    {
        if (vcvsIndexByName.TryGetValue(name, out int idx))
        {
            gain = vcvsGains[idx];
            return true;
        }

        gain = 0;
        return false;
    }

    public bool SetResistor(string name, double ohms)
    {
        if (!resistorIndexByName.TryGetValue(name, out int idx)) return false;
        double g = 1.0 / Math.Max(1e-6, ohms);
        if (Math.Abs(g - resistorConductances[idx]) <= 1e-13 * Math.Max(1.0, g)) return false;
        resistorConductances[idx] = g;
        return true;
    }

    public bool SetVcvs(string name, double gain)
    {
        if (!vcvsIndexByName.TryGetValue(name, out int idx)) return false;
        if (Math.Abs(gain - vcvsGains[idx]) <= 1e-12) return false;
        vcvsGains[idx] = gain;
        return true;
    }

    /// <summary>Scales all fixed DC rail sources (B+, screen, driver rails) live for Variac sweeps.</summary>
    public bool SetGlobalRailScale(double scale)
    {
        double clamped = Math.Clamp(scale, 0.40, 1.50);
        if (Math.Abs(clamped - globalRailScale) <= 1e-9) return false;
        globalRailScale = clamped;
        return true;
    }

    /// <summary>
    /// Re-stamps and LU-solves the full linear MNA basis in pre-allocated workspace (~6 us, zero allocations).
    /// Call once after batching any live potentiometer / switch changes.
    /// </summary>
    public void RebuildProjections()
    {
        int n = mnaSize;
        int cols = rhsCols;
        Array.Clear(workA, 0, workA.Length);
        Array.Clear(workRhs, 0, workRhs.Length);

        // SPICE GMIN = 1e-12 S across every voltage node guarantees strict non-singularity
        for (int i = 0; i < numNodes; i++)
        {
            workA[(i * n) + i] = 1e-12;
        }

        for (int i = 0; i < resistorConductances.Length; i++)
        {
            StampConductance(workA, n, resPlus[i], resMinus[i], resistorConductances[i]);
        }

        for (int s = 0; s < numReact; s++)
        {
            StampConductance(workA, n, reactPlus[s], reactMinus[s], reactG[s]);
        }

        // Column 0: fixed DC sources; Column 1: unit VIN = 1.0 V
        for (int i = 0; i < vSources.Length; i++)
        {
            var vs = vSources[i];
            int br = vs.BranchRow;
            if (vs.NPlus >= 0)
            {
                workA[(vs.NPlus * n) + br] += 1.0;
                workA[(br * n) + vs.NPlus] += 1.0;
            }

            if (vs.NMinus >= 0)
            {
                workA[(vs.NMinus * n) + br] -= 1.0;
                workA[(br * n) + vs.NMinus] -= 1.0;
            }

            if (vs.IsVin)
            {
                workRhs[(br * cols) + 1] = 1.0;
            }
            else
            {
                workRhs[(br * cols) + 0] = vs.DcVolts * globalRailScale;
            }
        }

        for (int i = 0; i < vcvsSpecs.Length; i++)
        {
            var e = vcvsSpecs[i];
            double g = vcvsGains[i];
            int br = e.BranchRow;
            if (e.Pos >= 0)
            {
                workA[(e.Pos * n) + br] += 1.0;
                workA[(br * n) + e.Pos] += 1.0;
            }

            if (e.Neg >= 0)
            {
                workA[(e.Neg * n) + br] -= 1.0;
                workA[(br * n) + e.Neg] -= 1.0;
            }

            if (e.ContPos >= 0) workA[(br * n) + e.ContPos] -= g;
            if (e.ContNeg >= 0) workA[(br * n) + e.ContNeg] += g;
        }

        // Columns 2 .. 2+S-1: unit companion current +1 A injected into reactPlus[s] from reactMinus[s]
        for (int s = 0; s < numReact; s++)
        {
            int col = 2 + s;
            if (reactPlus[s] >= 0) workRhs[(reactPlus[s] * cols) + col] += 1.0;
            if (reactMinus[s] >= 0) workRhs[(reactMinus[s] * cols) + col] -= 1.0;
        }

        // Columns 2+S .. 2+S+M-1: unit port vector P_m (+1 at NodeA, -1 at NodeC) so X[:, col] = A^-1 * P_m
        for (int m = 0; m < numPorts; m++)
        {
            int col = 2 + numReact + m;
            int a = ports[m].NodeA;
            int c = ports[m].NodeC;
            if (a >= 0) workRhs[(a * cols) + col] += 1.0;
            if (c >= 0) workRhs[(c * cols) + col] -= 1.0;
        }

        SolveMultiRhsGaussian(workA, workRhs, n, cols);

        // Extract compact dense Schur projections!
        double Diff(int nA, int nC, int col)
        {
            double va = nA >= 0 ? workRhs[(nA * cols) + col] : 0.0;
            double vc = nC >= 0 ? workRhs[(nC * cols) + col] : 0.0;
            return va - vc;
        }

        for (int q = 0; q < numPorts; q++)
        {
            int a = ports[q].NodeA, c = ports[q].NodeC;
            vPortDc[q] = Diff(a, c, 0);
            kPortVin[q] = Diff(a, c, 1);
            int qh = q * numReact;
            for (int s = 0; s < numReact; s++)
            {
                zPortHist[qh + s] = Diff(a, c, 2 + s);
            }

            int qp = q * numPorts;
            for (int m = 0; m < numPorts; m++)
            {
                zPortPort[qp + m] = Diff(a, c, 2 + numReact + m);
            }
        }

        for (int r = 0; r < numReact; r++)
        {
            int a = reactPlus[r], c = reactMinus[r];
            vReactDc[r] = Diff(a, c, 0);
            kReactVin[r] = Diff(a, c, 1);
            int rh = r * numReact;
            for (int s = 0; s < numReact; s++)
            {
                zReactHist[rh + s] = Diff(a, c, 2 + s);
            }

            int rp = r * numPorts;
            for (int m = 0; m < numPorts; m++)
            {
                zReactPort[rp + m] = Diff(a, c, 2 + numReact + m);
            }
        }

        vOutDc = Diff(outNode, -1, 0);
        kOutVin = Diff(outNode, -1, 1);
        for (int s = 0; s < numReact; s++)
        {
            zOutHist[s] = Diff(outNode, -1, 2 + s);
        }

        for (int m = 0; m < numPorts; m++)
        {
            zOutPort[m] = Diff(outNode, -1, 2 + numReact + m);
        }
    }

    /// <summary>
    /// Advances the entire SPICE circuit by one exact FixedTrapezoidal timestep dt and returns V(ac_out).
    /// Zero heap allocations (all small vectors live on the stack).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public double Step(double vIn)
    {
        int m = numPorts;
        int sCount = numReact;

        Span<double> v0 = stackalloc double[m];
        Span<double> v = stackalloc double[m];
        Span<double> iNl = stackalloc double[m];
        Span<double> res = stackalloc double[m];
        Span<double> jac = stackalloc double[m * m];
        // Dense local derivative blocks: max 3x3 = 9 per tube, stored on stack
        Span<double> dTri = stackalloc double[triodes.Length * 3];   // [dIg/dVg, dIp/dVg, dIp/dVp]
        Span<double> dPen = stackalloc double[pentodes.Length * 6];  // [dIg1/dVg1, dIg2/dVg1, dIg2/dVg2, dIp/dVg1, dIp/dVg2, dIp/dVp]

        // 1. Open-circuit trial port voltages v0 = vPortDc + kPortVin * vIn + Z_ph * reactSrc
        for (int q = 0; q < m; q++)
        {
            double acc = vPortDc[q] + (kPortVin[q] * vIn);
            int row = q * sCount;
            for (int s = 0; s < sCount; s++)
            {
                acc += zPortHist[row + s] * reactSrc[s];
            }

            v0[q] = acc;
            v[q] = portV[q]; // Warm start from previous sample's converged voltages!
        }

        // 2. Newton-Raphson on the reduced M x M multi-tube port system F(v) = v - v0 + Z_pp * i_nl(v) = 0
        const int maxIter = 16;
        for (int iter = 0; iter < maxIter; iter++)
        {
            EvalTubesAndDerivatives(v, iNl, dTri, dPen);

            double maxF = 0.0;
            for (int q = 0; q < m; q++)
            {
                double fq = v[q] - v0[q];
                int row = q * m;
                for (int p = 0; p < m; p++)
                {
                    fq += zPortPort[row + p] * iNl[p];
                }

                res[q] = -fq; // We solve J * dv = -F
                double af = Math.Abs(fq);
                if (af > maxF) maxF = af;
            }

            if (iter > 0 && maxF < 1e-7)
            {
                break;
            }

            // Assemble exact M x M Jacobian J = I + Z_pp * (di_nl / dv) exploiting block-diagonal tube partials!
            jac.Clear();
            for (int q = 0; q < m; q++)
            {
                int qRow = q * m;
                jac[qRow + q] = 1.0;

                for (int t = 0; t < triodes.Length; t++)
                {
                    int o = triodes[t].PortOffset;
                    int dOff = t * 3;
                    double zG = zPortPort[qRow + o];
                    double zP = zPortPort[qRow + o + 1];
                    jac[qRow + o] += (zG * dTri[dOff]) + (zP * dTri[dOff + 1]);
                    jac[qRow + o + 1] += zP * dTri[dOff + 2];
                }

                for (int t = 0; t < pentodes.Length; t++)
                {
                    int o = pentodes[t].PortOffset;
                    int dOff = t * 6;
                    double zG1 = zPortPort[qRow + o];
                    double zG2 = zPortPort[qRow + o + 1];
                    double zP = zPortPort[qRow + o + 2];
                    jac[qRow + o] += (zG1 * dPen[dOff]) + (zG2 * dPen[dOff + 1]) + (zP * dPen[dOff + 3]);
                    jac[qRow + o + 1] += (zG2 * dPen[dOff + 2]) + (zP * dPen[dOff + 4]);
                    jac[qRow + o + 2] += zP * dPen[dOff + 5];
                }
            }

            if (!SolveSmallDense(jac, res, m))
            {
                break;
            }

            // Damped trust-region voltage step guard (prevents exponential overshoot on huge sudden step edges)
            double scale = 1.0;
            double maxDv = 0.0;
            for (int q = 0; q < m; q++)
            {
                double dv = Math.Abs(res[q]);
                if (dv > maxDv) maxDv = dv;
                double limit = ports[q].IsPlateLike ? 90.0 : 4.5;
                if (dv * scale > limit)
                {
                    scale = limit / dv;
                }
            }

            bool stepValid = true;
            for (int q = 0; q < m; q++)
            {
                double vNext = v[q] + (res[q] * scale);
                if (!double.IsFinite(vNext))
                {
                    stepValid = false;
                    break;
                }

                v[q] = vNext;
            }

            if (!stepValid)
            {
                return double.NaN;
            }

            if (maxDv * scale < 1e-6)
            {
                break;
            }
        }

        // Final exact nonlinear current evaluation at converged port voltages v
        EvalTubesCurrentsOnly(v, iNl);
        for (int q = 0; q < m; q++)
        {
            if (!double.IsFinite(v[q]) || !double.IsFinite(iNl[q]))
            {
                return double.NaN;
            }
        }

        // 3. Reconstruct V(ac_out)
        double vOut = vOutDc + (kOutVin * vIn);
        for (int s = 0; s < sCount; s++) vOut += zOutHist[s] * reactSrc[s];
        for (int p = 0; p < m; p++) vOut -= zOutPort[p] * iNl[p];
        if (!double.IsFinite(vOut))
        {
            return double.NaN;
        }

        // 4. Reconstruct all C/L voltages and verify every state is finite before committing!
        Span<double> vReactNew = stackalloc double[sCount];
        for (int r = 0; r < sCount; r++)
        {
            double vr = vReactDc[r] + (kReactVin[r] * vIn);
            int rh = r * sCount;
            for (int s = 0; s < sCount; s++) vr += zReactHist[rh + s] * reactSrc[s];
            int rp = r * m;
            for (int p = 0; p < m; p++) vr -= zReactPort[rp + p] * iNl[p];
            if (!double.IsFinite(vr))
            {
                return double.NaN;
            }

            vReactNew[r] = vr;
        }

        for (int q = 0; q < m; q++)
        {
            portV[q] = v[q];
        }

        // 5. Advance exact companion histories now that the entire step is verified finite!

        if (integrationMethod == DkMnaIntegrationMethod.FixedTrapezoidal)
        {
            for (int r = 0; r < sCount; r++)
            {
                double vr = vReactNew[r];
                double g = reactG[r];
                double ir = (g * vr) - reactSrc[r]; // Exact branch current i[k] = G * v[k] - s[k]
                reactVPrev[r] = vr;
                reactIPrev[r] = ir;
                reactSrc[r] = reactIsInductor[r] ? -((g * vr) + ir) : ((g * vr) + ir);
            }
        }
        else if (integrationMethod == DkMnaIntegrationMethod.FixedGear2)
        {
            const double OneThird = 1.0 / 3.0;
            for (int r = 0; r < sCount; r++)
            {
                double vr = vReactNew[r];
                double g = reactG[r];
                double ir = (g * vr) - reactSrc[r];
                double vOld = reactVPrev[r];
                double iOld = reactIPrev[r];
                reactVPrev[r] = vr;
                reactIPrev[r] = ir;
                reactSrc[r] = reactIsInductor[r]
                    ? ((-4.0 * ir) + iOld) * OneThird
                    : (g * OneThird) * ((4.0 * vr) - vOld);
            }
        }
        else
        {
            // FixedEuler (1st-order Backward Euler)
            for (int r = 0; r < sCount; r++)
            {
                double vr = vReactNew[r];
                double g = reactG[r];
                double ir = (g * vr) - reactSrc[r];
                reactVPrev[r] = vr;
                reactIPrev[r] = ir;
                reactSrc[r] = reactIsInductor[r] ? -ir : (g * vr);
            }
        }

        return vOut;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void EvalTubesAndDerivatives(
        ReadOnlySpan<double> v,
        Span<double> iNl,
        Span<double> dTri,
        Span<double> dPen)
    {
        for (int t = 0; t < triodes.Length; t++)
        {
            ref readonly var tr = ref triodes[t];
            int o = tr.PortOffset;
            int dOff = t * 3;
            double vg = v[o];
            double vp = v[o + 1];

            // Port 0: Grid diode current I_grid(vg) = IG1 * max(vg, 0)^1.5
            if (vg > 0.0)
            {
                double sv = Math.Sqrt(vg);
                iNl[o] = tr.Ig1 * vg * sv;
                dTri[dOff] = 1.5 * tr.Ig1 * sv;
            }
            else
            {
                iNl[o] = 0.0;
                dTri[dOff] = 0.0;
            }

            // Port 1: Koren eq. (4) plate current I_plate(vg, vp)
            if (vp > 0.0)
            {
                double d = tr.Kvb + (vp * vp);
                double r = 1.0 / Math.Sqrt(d);
                double u = vg + tr.Vct;
                double x = tr.Kp * (tr.InvMu + (u * r));
                Softplus(x, out double sx, out double dsx);
                double e1 = vp * tr.InvKp * sx;
                if (e1 > 1e-30)
                {
                    double p = Math.Pow(e1, tr.Ex - 1.0);
                    iNl[o + 1] = tr.TwoOverKg1 * (p * e1);

                    double de1Dvg = vp * r * dsx;
                    double r3 = r * r * r;
                    double de1Dvp = (sx * tr.InvKp) - (u * vp * vp * r3 * dsx);
                    double scale = tr.TwoExOverKg1 * p;
                    dTri[dOff + 1] = scale * de1Dvg;
                    dTri[dOff + 2] = scale * de1Dvp;
                }
                else
                {
                    iNl[o + 1] = 0.0;
                    dTri[dOff + 1] = 0.0;
                    dTri[dOff + 2] = 0.0;
                }
            }
            else
            {
                iNl[o + 1] = 0.0;
                dTri[dOff + 1] = 0.0;
                dTri[dOff + 2] = 0.0;
            }
        }

        for (int t = 0; t < pentodes.Length; t++)
        {
            ref readonly var pe = ref pentodes[t];
            int o = pe.PortOffset;
            int dOff = t * 6;
            double vg1 = v[o];
            double vg2 = v[o + 1];
            double vp = v[o + 2];

            // Port 0: Control grid G1 current
            if (vg1 > 0.0)
            {
                double sv = Math.Sqrt(vg1);
                iNl[o] = pe.Ig1 * vg1 * sv;
                dPen[dOff] = 1.5 * pe.Ig1 * sv;
            }
            else
            {
                iNl[o] = 0.0;
                dPen[dOff] = 0.0;
            }

            // Ports 1 & 2: Screen G2 & Plate P currents
            if (vg2 > 0.0)
            {
                double vg2Sq = vg2 * vg2;
                double rA = 1.0 / Math.Sqrt(1.0 + vg2Sq);
                double invB = 1.0 / (pe.OnePlusKvbSq + vg2Sq);
                double x = pe.Kp * (pe.InvMu + (vg1 * rA) + (pe.Vct * vg2 * invB));
                Softplus(x, out double sx, out double dsx);
                double e1 = vg2 * pe.InvKp * sx;
                if (e1 > 1e-30)
                {
                    double p = Math.Pow(e1, pe.Ex - 1.0);
                    double q = p * e1;
                    double dq = pe.Ex * p;

                    double de1Dvg1 = vg2 * rA * dsx;
                    double dxDvg2 = pe.Kp * ((-vg1 * vg2 * rA * rA * rA) + (pe.Vct * (pe.OnePlusKvbSq - vg2Sq) * invB * invB));
                    double de1Dvg2 = (sx * pe.InvKp) + (vg2 * pe.InvKp * dsx * dxDvg2);

                    iNl[o + 1] = pe.InvKg2 * q;
                    dPen[dOff + 1] = pe.InvKg2 * dq * de1Dvg1;
                    dPen[dOff + 2] = pe.InvKg2 * dq * de1Dvg2;

                    if (vp > 0.0)
                    {
                        double up = vp * pe.InvKvb;
                        double atanUp = Math.Atan(up);
                        double dAtanDvp = pe.InvKvb / (1.0 + (up * up));
                        double kPlate = pe.TwoOverKg1 * atanUp * dq;
                        iNl[o + 2] = pe.TwoOverKg1 * q * atanUp;
                        dPen[dOff + 3] = kPlate * de1Dvg1;
                        dPen[dOff + 4] = kPlate * de1Dvg2;
                        dPen[dOff + 5] = pe.TwoOverKg1 * q * dAtanDvp;
                    }
                    else
                    {
                        iNl[o + 2] = 0.0;
                        dPen[dOff + 3] = dPen[dOff + 4] = dPen[dOff + 5] = 0.0;
                    }
                }
                else
                {
                    iNl[o + 1] = iNl[o + 2] = 0.0;
                    dPen[dOff + 1] = dPen[dOff + 2] = dPen[dOff + 3] = dPen[dOff + 4] = dPen[dOff + 5] = 0.0;
                }
            }
            else
            {
                iNl[o + 1] = iNl[o + 2] = 0.0;
                dPen[dOff + 1] = dPen[dOff + 2] = dPen[dOff + 3] = dPen[dOff + 4] = dPen[dOff + 5] = 0.0;
            }
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void EvalTubesCurrentsOnly(ReadOnlySpan<double> v, Span<double> iNl)
    {
        for (int t = 0; t < triodes.Length; t++)
        {
            ref readonly var tr = ref triodes[t];
            int o = tr.PortOffset;
            double vg = v[o], vp = v[o + 1];
            iNl[o] = vg > 0.0 ? tr.Ig1 * vg * Math.Sqrt(vg) : 0.0;
            if (vp > 0.0)
            {
                double r = 1.0 / Math.Sqrt(tr.Kvb + (vp * vp));
                double x = tr.Kp * (tr.InvMu + ((vg + tr.Vct) * r));
                Softplus(x, out double sx, out _);
                double e1 = vp * tr.InvKp * sx;
                iNl[o + 1] = e1 > 1e-30 ? tr.TwoOverKg1 * Math.Pow(e1, tr.Ex) : 0.0;
            }
            else
            {
                iNl[o + 1] = 0.0;
            }
        }

        for (int t = 0; t < pentodes.Length; t++)
        {
            ref readonly var pe = ref pentodes[t];
            int o = pe.PortOffset;
            double vg1 = v[o], vg2 = v[o + 1], vp = v[o + 2];
            iNl[o] = vg1 > 0.0 ? pe.Ig1 * vg1 * Math.Sqrt(vg1) : 0.0;
            if (vg2 > 0.0)
            {
                double vg2Sq = vg2 * vg2;
                double rA = 1.0 / Math.Sqrt(1.0 + vg2Sq);
                double invB = 1.0 / (pe.OnePlusKvbSq + vg2Sq);
                double x = pe.Kp * (pe.InvMu + (vg1 * rA) + (pe.Vct * vg2 * invB));
                Softplus(x, out double sx, out _);
                double e1 = vg2 * pe.InvKp * sx;
                if (e1 > 1e-30)
                {
                    double q = Math.Pow(e1, pe.Ex);
                    iNl[o + 1] = pe.InvKg2 * q;
                    iNl[o + 2] = vp > 0.0 ? pe.TwoOverKg1 * q * Math.Atan(vp * pe.InvKvb) : 0.0;
                }
                else
                {
                    iNl[o + 1] = iNl[o + 2] = 0.0;
                }
            }
            else
            {
                iNl[o + 1] = iNl[o + 2] = 0.0;
            }
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Softplus(double x, out double sx, out double dsx)
    {
        if (x >= 30.0)
        {
            sx = x + Log1pExpNeg30;
            dsx = 1.0;
        }
        else if (x <= -38.0)
        {
            sx = 0.0;
            dsx = 0.0;
        }
        else
        {
            double ex = Math.Exp(x);
            double onePlus = 1.0 + ex;
            sx = Math.Log(onePlus);
            dsx = ex / onePlus;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool SolveSmallDense(Span<double> a, Span<double> b, int n)
    {
        if (n == 2)
        {
            double a00 = a[0], a01 = a[1], a10 = a[2], a11 = a[3];
            double det = (a00 * a11) - (a01 * a10);
            if (Math.Abs(det) < 1e-24) return false;
            double invDet = 1.0 / det;
            double b0 = b[0], b1 = b[1];
            b[0] = ((a11 * b0) - (a01 * b1)) * invDet;
            b[1] = ((a00 * b1) - (a10 * b0)) * invDet;
            return true;
        }

        for (int k = 0; k < n; k++)
        {
            int piv = k;
            double max = Math.Abs(a[(k * n) + k]);
            for (int i = k + 1; i < n; i++)
            {
                double v = Math.Abs(a[(i * n) + k]);
                if (v > max)
                {
                    max = v;
                    piv = i;
                }
            }

            if (max < 1e-24) return false;

            if (piv != k)
            {
                int r1 = k * n, r2 = piv * n;
                for (int j = k; j < n; j++)
                {
                    (a[r1 + j], a[r2 + j]) = (a[r2 + j], a[r1 + j]);
                }

                (b[k], b[piv]) = (b[piv], b[k]);
            }

            double invDiag = 1.0 / a[(k * n) + k];
            int kRow = k * n;
            for (int i = k + 1; i < n; i++)
            {
                int iRow = i * n;
                double f = a[iRow + k] * invDiag;
                if (f == 0.0) continue;
                for (int j = k + 1; j < n; j++)
                {
                    a[iRow + j] -= f * a[kRow + j];
                }

                b[i] -= f * b[k];
            }
        }

        for (int i = n - 1; i >= 0; i--)
        {
            double sum = b[i];
            int iRow = i * n;
            for (int j = i + 1; j < n; j++)
            {
                sum -= a[iRow + j] * b[j];
            }

            b[i] = sum / a[iRow + i];
        }

        return true;
    }

    private static void StampConductance(double[] a, int n, int nPlus, int nMinus, double g)
    {
        if (nPlus >= 0) a[(nPlus * n) + nPlus] += g;
        if (nMinus >= 0) a[(nMinus * n) + nMinus] += g;
        if (nPlus >= 0 && nMinus >= 0)
        {
            a[(nPlus * n) + nMinus] -= g;
            a[(nMinus * n) + nPlus] -= g;
        }
    }

    private static void SolveMultiRhsGaussian(double[] a, double[] b, int n, int cols)
    {
        for (int k = 0; k < n; k++)
        {
            int piv = k;
            double max = Math.Abs(a[(k * n) + k]);
            for (int i = k + 1; i < n; i++)
            {
                double v = Math.Abs(a[(i * n) + k]);
                if (v > max)
                {
                    max = v;
                    piv = i;
                }
            }

            if (max < 1e-30) continue;

            if (piv != k)
            {
                int r1 = k * n, r2 = piv * n;
                for (int j = k; j < n; j++) (a[r1 + j], a[r2 + j]) = (a[r2 + j], a[r1 + j]);
                int b1 = k * cols, b2 = piv * cols;
                for (int c = 0; c < cols; c++) (b[b1 + c], b[b2 + c]) = (b[b2 + c], b[b1 + c]);
            }

            double invDiag = 1.0 / a[(k * n) + k];
            int kRow = k * n;
            int kbRow = k * cols;
            for (int i = k + 1; i < n; i++)
            {
                int iRow = i * n;
                double f = a[iRow + k] * invDiag;
                if (f == 0.0) continue;
                for (int j = k + 1; j < n; j++) a[iRow + j] -= f * a[kRow + j];
                int ibRow = i * cols;
                for (int c = 0; c < cols; c++) b[ibRow + c] -= f * b[kbRow + c];
            }
        }

        for (int i = n - 1; i >= 0; i--)
        {
            int iRow = i * n;
            int ibRow = i * cols;
            double diag = a[iRow + i];
            if (Math.Abs(diag) < 1e-30) continue;
            double invDiag = 1.0 / diag;
            for (int c = 0; c < cols; c++)
            {
                double sum = b[ibRow + c];
                for (int j = i + 1; j < n; j++)
                {
                    sum -= a[iRow + j] * b[(j * cols) + c];
                }

                b[ibRow + c] = sum * invDiag;
            }
        }
    }
}
