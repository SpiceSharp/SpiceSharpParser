using System.Text.Json;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser;
using SpiceSharpParser.Common;
using SpiceSharpParser.CustomComponents.Analog;

/// <summary>Capture vacuum-tube sweeps and amplifier waveforms for documentation plots.</summary>
internal static class TubeCapture
{
    internal static void CaptureAll(string root, string work)
    {
        var analog = AnalogSubcircuitLibrary.LoadBuiltIn();

        var triodes = new Dictionary<string, object>
        {
            ["ECC83"] = SweepTriode(analog.AddEcc83, 400, 4, [0, -0.5, -1, -1.5, -2, -2.5, -3, -3.5]),
            ["12BH7A"] = SweepTriode(analog.Add12Bh7A, 400, 4, [0, -3, -6, -9, -10.5, -12, -15, -18]),
            ["ECC82"] = SweepTriode(analog.AddEcc82, 400, 4, [0, -2, -4, -6, -8.5, -12, -16]),
            ["ECC81"] = SweepTriode(analog.AddEcc81, 400, 4, [0, -1, -2, -3, -4, -5, -6]),
            ["6SN7GT"] = SweepTriode(analog.Add6Sn7Gt, 400, 4, [0, -2, -4, -6, -8, -10, -12, -14]),
            ["ECC88"] = SweepTriode(analog.AddEcc88, 200, 2, [0, -0.5, -1, -1.3, -2, -3, -4]),
            ["300B"] = SweepTriode(analog.Add300B, 450, 5, [0, -20, -40, -61, -80, -100]),
        };

        File.WriteAllText(
            Path.Combine(work, "tube-triodes.json"),
            JsonSerializer.Serialize(new
            {
                tubes = triodes,
                ecc83Transfer = SweepEcc83Transfer(analog),
            }));

        var pentodes = new Dictionary<string, object>
        {
            ["EL84"] = SweepPentode(analog.AddEl84, 400, 4, [0, -2, -4, -6, -7.3, -10, -12]),
            ["EL34"] = SweepPentode(analog.AddEl34, 450, 5, [0, -5, -10, -13.5, -20, -25, -30]),
            ["6L6GC"] = SweepPentode(analog.Add6L6Gc, 450, 5, [0, -5, -10, -14, -20, -25, -30]),
            ["6V6GT"] = SweepPentode(analog.Add6V6Gt, 400, 4, [0, -5, -10, -12.5, -15, -20]),
            ["KT88"] = SweepPentode(analog.AddKt88, 450, 5, [0, -5, -10, -15, -20, -25, -30, -35]),
        };

        File.WriteAllText(
            Path.Combine(work, "tube-pentodes.json"),
            JsonSerializer.Serialize(new
            {
                tubes = pentodes,
                el34Triode = SweepPentode(analog.AddEl34, 450, 5, [0, -10, -20, -30], triodeStrapped: true),
            }));

        CaptureAmplifier(
            Path.Combine(root, "circuits", "vacuum-tubes", "ecc83-12bh7a.cir"),
            "output",
            Path.Combine(work, "tube-ecc83-12bh7a.json"));

        CaptureAmplifier(
            Path.Combine(root, "circuits", "vacuum-tubes", "ecc83-el84-single-ended.cir"),
            "speaker",
            Path.Combine(work, "tube-ecc83-el84.json"));

        CaptureEcc83Detail(analog, work);
        CaptureTransfers(analog, work);
        CaptureTriodeComparisons(analog, work);
        CapturePentodeDetail(analog, work);
        CaptureExplorerData(analog, work);
        CaptureHarmonics(root, work);
    }

    private delegate IReadOnlyList<SpiceSharp.Entities.IEntity> AddTriode(
        Circuit circuit,
        string name,
        string plate,
        string grid,
        string cathode,
        IReadOnlyDictionary<string, string>? parameters = null);

    private delegate IReadOnlyList<SpiceSharp.Entities.IEntity> AddPentode(
        Circuit circuit,
        string name,
        string plate,
        string screen,
        string grid,
        string cathode,
        IReadOnlyDictionary<string, string>? parameters = null);

    private static object SweepTriode(AddTriode add, double vmax, double vstep, double[] vgs)
    {
        var curves = new List<object>();
        foreach (double vg in vgs)
        {
            var circuit = new Circuit(
                new VoltageSource("VP", "p", "0", 0),
                new VoltageSource("VG", "g", "0", vg));
            add(circuit, "XU1", "p", "g", "0");

            var dc = new DC("dc", "VP", 0, vmax, vstep);
            var vp = new RealVoltageExport(dc, "p");
            var ip = new RealPropertyExport(dc, "VP", "i");
            var points = new List<double[]>();
            foreach (int _ in dc.Run(circuit))
                points.Add([vp.Value, -1000.0 * ip.Value]);

            curves.Add(new { vg, points });
        }

        return new { curves };
    }

    private static object SweepEcc83Transfer(AnalogSubcircuitLibrary analog)
    {
        var circuit = new Circuit(
            new VoltageSource("VP", "p", "0", 250),
            new VoltageSource("VG", "g", "0", -4));
        analog.AddEcc83(circuit, "XU1", "p", "g", "0");

        var dc = new DC("dc", "VG", -4, 2, 0.05);
        var vg = new RealVoltageExport(dc, "g");
        var ip = new RealPropertyExport(dc, "VP", "i");
        var ig = new RealPropertyExport(dc, "VG", "i");
        var rows = new List<double[]>();
        foreach (int _ in dc.Run(circuit))
            rows.Add([vg.Value, -1000.0 * ip.Value, -1000.0 * ig.Value]);

        return rows;
    }

    private static object SweepPentode(
        AddPentode add,
        double vmax,
        double vstep,
        double[] vgs,
        bool triodeStrapped = false,
        double vg2 = 250)
    {
        var curves = new List<object>();
        foreach (double vg in vgs)
        {
            var circuit = new Circuit(
                new VoltageSource("VP", "p", "0", 0),
                new VoltageSource("VG", "g", "0", vg));
            if (!triodeStrapped)
                circuit.Add(new VoltageSource("VS", "s", "0", vg2));

            add(circuit, "XU1", "p", triodeStrapped ? "p" : "s", "g", "0");

            var dc = new DC("dc", "VP", 0, vmax, vstep);
            var vp = new RealVoltageExport(dc, "p");
            var ip = new RealPropertyExport(dc, "VP", "i");
            var points = new List<double[]>();
            foreach (int _ in dc.Run(circuit))
                points.Add([vp.Value, -1000.0 * ip.Value]);

            curves.Add(new { vg, points });
        }

        return new { curves };
    }

    private static double[][] SweepStageTransfer(AddTriode add, double bplus, double rpOhms, double vgMin, double vgMax, double vgStep)
    {
        var circuit = new Circuit(
            new VoltageSource("VB", "b", "0", bplus),
            new Resistor("RP", "b", "p", rpOhms),
            new VoltageSource("VG", "g", "0", vgMin));
        add(circuit, "XU1", "p", "g", "0");

        var dc = new DC("dc", "VG", vgMin, vgMax, vgStep);
        var vg = new RealVoltageExport(dc, "g");
        var vp = new RealVoltageExport(dc, "p");
        var rows = new List<double[]>();
        foreach (int _ in dc.Run(circuit))
            rows.Add([vg.Value, vp.Value]);
        return rows.ToArray();
    }

    private static double[][] SweepConstantCurrent(AddTriode add, double iaMilliAmps, double vgMin, double vgMax, double vgStep)
    {
        var circuit = new Circuit(
            new CurrentSource("IA", "0", "p", iaMilliAmps * 1e-3),
            new VoltageSource("VG", "g", "0", vgMin));
        add(circuit, "XU1", "p", "g", "0");

        var dc = new DC("dc", "VG", vgMin, vgMax, vgStep);
        var vg = new RealVoltageExport(dc, "g");
        var vp = new RealVoltageExport(dc, "p");
        var rows = new List<double[]>();
        foreach (int _ in dc.Run(circuit))
            rows.Add([vp.Value, vg.Value]);
        return rows.ToArray();
    }

    private static double[][] SweepTriodeSmallSignal(AddTriode add, double va, double vgMin, double vgMax, double vgStep)
    {
        var rows = new List<double[]>();
        int steps = (int)Math.Round((vgMax - vgMin) / vgStep);
        for (int i = 0; i <= steps; i++)
        {
            double vg = vgMin + i * vgStep;

            // Measure DC plate current and exact gm via 1 Hz AC perturbation on grid
            var cGm = new Circuit(
                new VoltageSource("VP", "p", "0", va),
                new VoltageSource("VG", "g", "0", vg).SetParameter("acmag", 1.0));
            add(cGm, "XU1", "p", "g", "0");

            var op = new OP("op");
            var ipOp = new RealPropertyExport(op, "VP", "i");
            double iaMa = 0;
            foreach (int _ in op.Run(cGm))
                iaMa = -1000.0 * ipOp.Value;

            var acGm = new AC("ac", new LinearSweep(1.0, 1.0, 1));
            var iGm = new ComplexPropertyExport(acGm, "VP", "i");
            double gmMs = 0;
            foreach (int _ in acGm.Run(cGm))
                gmMs = iGm.Value.Magnitude * 1000.0;

            // Measure exact rp via 1 Hz AC perturbation on plate
            var cRp = new Circuit(
                new VoltageSource("VP", "p", "0", va).SetParameter("acmag", 1.0),
                new VoltageSource("VG", "g", "0", vg));
            add(cRp, "XU1", "p", "g", "0");

            var acRp = new AC("ac", new LinearSweep(1.0, 1.0, 1));
            var iRp = new ComplexPropertyExport(acRp, "VP", "i");
            double gp = 0;
            foreach (int _ in acRp.Run(cRp))
                gp = iRp.Value.Magnitude;

            double rpKohm = gp > 1e-12 ? (1.0 / gp) / 1000.0 : double.NaN;
            double mu = (gmMs * 1e-3) * (rpKohm * 1e3);
            if (!double.IsNaN(rpKohm) && iaMa >= 0.05)
                rows.Add([vg, iaMa, gmMs, rpKohm, mu]);
        }

        return rows.ToArray();
    }

    private static double[][] SweepPentodeGmVsIa(AddPentode add, double va, double vg2, double vgMin, double vgMax, double vgStep)
    {
        var rows = new List<double[]>();
        int steps = (int)Math.Round((vgMax - vgMin) / vgStep);
        for (int i = 0; i <= steps; i++)
        {
            double vg = vgMin + i * vgStep;
            var circuit = new Circuit(
                new VoltageSource("VP", "p", "0", va),
                new VoltageSource("VS", "s", "0", vg2),
                new VoltageSource("VG", "g", "0", vg).SetParameter("acmag", 1.0));
            add(circuit, "XU1", "p", "s", "g", "0");

            var op = new OP("op");
            var ipOp = new RealPropertyExport(op, "VP", "i");
            double iaMa = 0;
            foreach (int _ in op.Run(circuit))
                iaMa = -1000.0 * ipOp.Value;

            var ac = new AC("ac", new LinearSweep(1.0, 1.0, 1));
            var iGm = new ComplexPropertyExport(ac, "VP", "i");
            double gmMs = 0;
            foreach (int _ in ac.Run(circuit))
                gmMs = iGm.Value.Magnitude * 1000.0;

            if (iaMa >= 1.0)
                rows.Add([iaMa, gmMs, vg]);
        }

        return rows.ToArray();
    }

    private static void CaptureEcc83Detail(AnalogSubcircuitLibrary analog, string work)
    {
        var stage = new[] { 47e3, 100e3, 220e3 }.Select(rp => new
        {
            rpKohm = rp / 1000.0,
            points = SweepStageTransfer(analog.AddEcc83, 250, rp, -4.0, 1.0, 0.05),
        }).ToArray();

        var constCurrent = new[] { 0.2, 0.5, 1.0, 1.5, 2.0, 3.0 }.Select(ia => new
        {
            iaMa = ia,
            points = SweepConstantCurrent(analog.AddEcc83, ia, -3.5, 0.0, 0.05),
        }).ToArray();

        // Operating point of 250 V / 100 kOhm load line at Vg = -1.5 V
        var opCircuit = new Circuit(
            new VoltageSource("VB", "b", "0", 250),
            new Resistor("RP", "b", "p", 100e3),
            new VoltageSource("VG", "g", "0", -1.5));
        analog.AddEcc83(opCircuit, "XU1", "p", "g", "0");
        var op = new OP("op");
        var vpOp = new RealVoltageExport(op, "p");
        var ibOp = new RealPropertyExport(op, "VB", "i");
        double qVa = 0, qIa = 0;
        foreach (int _ in op.Run(opCircuit))
        {
            qVa = vpOp.Value;
            qIa = -1000.0 * ibOp.Value;
        }

        var smallSignal = SweepTriodeSmallSignal(analog.AddEcc83, 250, -3.2, -0.4, 0.05);

        File.WriteAllText(
            Path.Combine(work, "tube-ecc83-detail.json"),
            JsonSerializer.Serialize(new
            {
                stageTransfer = stage,
                constantCurrent = constCurrent,
                loadLineQ = new { bplus = 250.0, rpKohm = 100.0, vg = -1.5, va = qVa, iaMa = qIa },
                smallSignal,
            }));
    }

    private static object SweepTriodeTransferFamily(AddTriode add, double[] vas, double vgMin, double vgMax, double vgStep)
    {
        var curves = new List<object>();
        foreach (double va in vas)
        {
            var circuit = new Circuit(
                new VoltageSource("VP", "p", "0", va),
                new VoltageSource("VG", "g", "0", vgMin));
            add(circuit, "XU1", "p", "g", "0");

            var dc = new DC("dc", "VG", vgMin, vgMax, vgStep);
            var vg = new RealVoltageExport(dc, "g");
            var ip = new RealPropertyExport(dc, "VP", "i");
            var points = new List<double[]>();
            foreach (int _ in dc.Run(circuit))
                points.Add([vg.Value, -1000.0 * ip.Value]);

            curves.Add(new { va, points });
        }

        return new { curves };
    }

    private static object SweepEl34TransferByVg2(AnalogSubcircuitLibrary analog)
    {
        var curves = new List<object>();
        foreach (double vg2 in new[] { 150.0, 200.0, 250.0, 300.0 })
        {
            var circuit = new Circuit(
                new VoltageSource("VP", "p", "0", 250),
                new VoltageSource("VS", "s", "0", vg2),
                new VoltageSource("VG", "g", "0", -35));
            analog.AddEl34(circuit, "XU1", "p", "s", "g", "0");

            var dc = new DC("dc", "VG", -35, 0, 0.5);
            var vg = new RealVoltageExport(dc, "g");
            var ip = new RealPropertyExport(dc, "VP", "i");
            var points = new List<double[]>();
            foreach (int _ in dc.Run(circuit))
                points.Add([vg.Value, -1000.0 * ip.Value]);

            curves.Add(new { vg2, points });
        }

        return new { curves };
    }

    private static void CaptureTransfers(AnalogSubcircuitLibrary analog, string work)
    {
        File.WriteAllText(
            Path.Combine(work, "tube-transfers.json"),
            JsonSerializer.Serialize(new
            {
                ECC83 = SweepTriodeTransferFamily(analog.AddEcc83, [100, 150, 200, 250, 300], -4.5, 0, 0.05),
                ECC82 = SweepTriodeTransferFamily(analog.AddEcc82, [100, 150, 200, 250, 300], -24, 0, 0.25),
                ECC81 = SweepTriodeTransferFamily(analog.AddEcc81, [100, 150, 200, 250, 300], -7, 0, 0.1),
                ECC88 = SweepTriodeTransferFamily(analog.AddEcc88, [60, 90, 120, 150], -6, 0, 0.05),
                T300B = SweepTriodeTransferFamily(analog.Add300B, [150, 250, 300, 350, 400], -100, 0, 1.0),
                EL34 = SweepEl34TransferByVg2(analog),
            }));
    }

    private static void CaptureTriodeComparisons(AnalogSubcircuitLibrary analog, string work)
    {
        var stages = new Dictionary<string, double[][]>
        {
            ["ECC83"] = SweepStageTransfer(analog.AddEcc83, 250, 100e3, -18, 0, 0.1),
            ["ECC81"] = SweepStageTransfer(analog.AddEcc81, 250, 22e3, -18, 0, 0.1),
            ["6SN7GT"] = SweepStageTransfer(analog.Add6Sn7Gt, 250, 22e3, -18, 0, 0.1),
            ["ECC82"] = SweepStageTransfer(analog.AddEcc82, 250, 22e3, -18, 0, 0.1),
            ["12BH7A"] = SweepStageTransfer(analog.Add12Bh7A, 250, 22e3, -18, 0, 0.1),
        };

        var constI = new Dictionary<string, object>
        {
            ["ECC83"] = new { iaMa = 1.2, points = SweepConstantCurrent(analog.AddEcc83, 1.2, -3.5, 0, 0.05) },
            ["ECC81"] = new { iaMa = 10.0, points = SweepConstantCurrent(analog.AddEcc81, 10.0, -5.0, 0, 0.05) },
            ["ECC88"] = new { iaMa = 15.0, points = SweepConstantCurrent(analog.AddEcc88, 15.0, -6.0, 0, 0.05) },
            ["6SN7GT"] = new { iaMa = 9.0, points = SweepConstantCurrent(analog.Add6Sn7Gt, 9.0, -16.0, 0, 0.2) },
            ["ECC82"] = new { iaMa = 10.5, points = SweepConstantCurrent(analog.AddEcc82, 10.5, -16.0, 0, 0.2) },
            ["12BH7A"] = new { iaMa = 11.5, points = SweepConstantCurrent(analog.Add12Bh7A, 11.5, -18.0, 0, 0.2) },
        };

        var gmCurves = new Dictionary<string, double[][]>
        {
            ["ECC83"] = SweepTriodeSmallSignal(analog.AddEcc83, 250, -3.0, -0.2, 0.08),
            ["ECC82"] = SweepTriodeSmallSignal(analog.AddEcc82, 250, -16.0, -2.0, 0.4),
            ["6SN7GT"] = SweepTriodeSmallSignal(analog.Add6Sn7Gt, 250, -14.0, -2.0, 0.4),
            ["12BH7A"] = SweepTriodeSmallSignal(analog.Add12Bh7A, 250, -16.0, -4.0, 0.4),
            ["ECC81"] = SweepTriodeSmallSignal(analog.AddEcc81, 250, -4.5, -0.5, 0.12),
            ["ECC88"] = SweepTriodeSmallSignal(analog.AddEcc88, 90, -3.5, -0.5, 0.1),
        };

        double[][] SweepGridCurrentTriode(AddTriode add, double va)
        {
            var c = new Circuit(new VoltageSource("VP", "p", "0", va), new VoltageSource("VG", "g", "0", 0));
            add(c, "XU1", "p", "g", "0");
            var dc = new DC("dc", "VG", -0.5, 2.5, 0.05);
            var vg = new RealVoltageExport(dc, "g");
            var ig = new RealPropertyExport(dc, "VG", "i");
            var rows = new List<double[]>();
            foreach (int _ in dc.Run(c))
                rows.Add([vg.Value, -1000.0 * ig.Value]);
            return rows.ToArray();
        }

        double[][] SweepGridCurrentPentode(AddPentode add)
        {
            var c = new Circuit(
                new VoltageSource("VP", "p", "0", 250),
                new VoltageSource("VS", "s", "0", 250),
                new VoltageSource("VG", "g", "0", 0));
            add(c, "XU1", "p", "s", "g", "0");
            var dc = new DC("dc", "VG", -0.5, 2.5, 0.05);
            var vg = new RealVoltageExport(dc, "g");
            var ig = new RealPropertyExport(dc, "VG", "i");
            var rows = new List<double[]>();
            foreach (int _ in dc.Run(c))
                rows.Add([vg.Value, -1000.0 * ig.Value]);
            return rows.ToArray();
        }

        var gridCurrent = new Dictionary<string, double[][]>
        {
            ["ECC83"] = SweepGridCurrentTriode(analog.AddEcc83, 250),
            ["ECC88"] = SweepGridCurrentTriode(analog.AddEcc88, 90),
            ["300B"] = SweepGridCurrentTriode(analog.Add300B, 300),
            ["EL34"] = SweepGridCurrentPentode(analog.AddEl34),
            ["KT88"] = SweepGridCurrentPentode(analog.AddKt88),
        };

        File.WriteAllText(
            Path.Combine(work, "tube-triode-compare.json"),
            JsonSerializer.Serialize(new { stages, constI, gmCurves, gridCurrent }));
    }

    private static void CapturePentodeDetail(AnalogSubcircuitLibrary analog, string work)
    {
        double[][] SweepIaIg2(AddPentode add, double vgMin)
        {
            var c = new Circuit(
                new VoltageSource("VP", "p", "0", 250),
                new VoltageSource("VS", "s", "0", 250),
                new VoltageSource("VG", "g", "0", vgMin));
            add(c, "XU1", "p", "s", "g", "0");

            var dc = new DC("dc", "VG", vgMin, 0, 0.5);
            var vg = new RealVoltageExport(dc, "g");
            var ip = new RealPropertyExport(dc, "VP", "i");
            var is2 = new RealPropertyExport(dc, "VS", "i");
            var rows = new List<double[]>();
            foreach (int _ in dc.Run(c))
                rows.Add([vg.Value, -1000.0 * ip.Value, -1000.0 * is2.Value]);
            return rows.ToArray();
        }

        var screenCurves = new Dictionary<string, double[][]>
        {
            ["EL84"] = SweepIaIg2(analog.AddEl84, -15),
            ["EL34"] = SweepIaIg2(analog.AddEl34, -30),
        };

        var el34ByVg2 = new[] { 150.0, 200.0, 250.0, 300.0 }.Select(vg2 => new
        {
            vg2,
            points = ((dynamic)SweepPentode(analog.AddEl34, 450, 5, [-13.5], triodeStrapped: false, vg2: vg2)).curves[0].points,
        }).ToArray();

        var triodeStrapped = new Dictionary<string, object>
        {
            ["EL84"] = ((dynamic)SweepPentode(analog.AddEl84, 400, 4, [-10], triodeStrapped: true)).curves[0].points,
            ["6V6GT"] = ((dynamic)SweepPentode(analog.Add6V6Gt, 400, 4, [-10], triodeStrapped: true)).curves[0].points,
            ["6L6GC"] = ((dynamic)SweepPentode(analog.Add6L6Gc, 400, 4, [-10], triodeStrapped: true)).curves[0].points,
            ["EL34"] = ((dynamic)SweepPentode(analog.AddEl34, 400, 4, [-10], triodeStrapped: true)).curves[0].points,
            ["KT88"] = ((dynamic)SweepPentode(analog.AddKt88, 400, 4, [-10], triodeStrapped: true)).curves[0].points,
        };

        var gmCurves = new Dictionary<string, double[][]>
        {
            ["EL84"] = SweepPentodeGmVsIa(analog.AddEl84, 250, 250, -14, -2, 0.5),
            ["EL34"] = SweepPentodeGmVsIa(analog.AddEl34, 250, 250, -30, -4, 1.0),
            ["6L6GC"] = SweepPentodeGmVsIa(analog.Add6L6Gc, 250, 250, -30, -4, 1.0),
            ["6V6GT"] = SweepPentodeGmVsIa(analog.Add6V6Gt, 250, 250, -24, -4, 1.0),
            ["KT88"] = SweepPentodeGmVsIa(analog.AddKt88, 250, 250, -34, -6, 1.0),
        };

        File.WriteAllText(
            Path.Combine(work, "tube-pentode-detail.json"),
            JsonSerializer.Serialize(new { screenCurves, el34ByVg2, triodeStrapped, gmCurves }));
    }

    private static void CaptureExplorerData(AnalogSubcircuitLibrary analog, string work)
    {
        object TriodePack(string name, string alias, AddTriode add, double qVa, double qVg,
            double dsIp, double dsGm, double dsRp, double dsMu,
            double vmax, double imax, double vstep, double[] vgs, double vgTrMin, double bDef, double rlDef)
        {
            var pc = new List<object>();
            foreach (double vg in vgs)
            {
                var c = new Circuit(new VoltageSource("VP", "p", "0", 0), new VoltageSource("VG", "g", "0", vg));
                add(c, "XU1", "p", "g", "0");
                var dc = new DC("dc", "VP", 0, vmax, vstep);
                var vp = new RealVoltageExport(dc, "p");
                var ip = new RealPropertyExport(dc, "VP", "i");
                var pts = new List<double[]>();
                foreach (int _ in dc.Run(c))
                    pts.Add([Math.Round(vp.Value, 1), Math.Round(-1000.0 * ip.Value, 3)]);
                pc.Add(new { vg, pts });
            }

            // Transfer sweep with positive grid current up to +2 V
            var cTr = new Circuit(new VoltageSource("VP", "p", "0", qVa), new VoltageSource("VG", "g", "0", vgTrMin));
            add(cTr, "XU1", "p", "g", "0");
            var dcTr = new DC("dc", "VG", vgTrMin, 2.0, Math.Max(0.05, (2.0 - vgTrMin) / 80.0));
            var vgEx = new RealVoltageExport(dcTr, "g");
            var ipEx = new RealPropertyExport(dcTr, "VP", "i");
            var igEx = new RealPropertyExport(dcTr, "VG", "i");
            var trPts = new List<double[]>();
            foreach (int _ in dcTr.Run(cTr))
                trPts.Add([Math.Round(vgEx.Value, 3), Math.Round(-1000.0 * ipEx.Value, 3), Math.Round(-1000.0 * igEx.Value, 4)]);

            // Exact Q-point OP + 1 Hz AC gm/rp/mu
            var ss = SweepTriodeSmallSignal(add, qVa, qVg, qVg, 1.0)[0];
            return new
            {
                name, alias, kind = "triode", vmax, imax, bDef, rlDef,
                ds = new { va = qVa, vg = qVg, ip = dsIp, gm = dsGm, rp = dsRp, mu = dsMu },
                simQ = new { va = qVa, vg = qVg, ip = Math.Round(ss[1], 3), gm = Math.Round(ss[2], 3), rp = Math.Round(ss[3] * 1000.0, 1), mu = Math.Round(ss[4], 2) },
                pc,
                tr = trPts,
            };
        }

        object PentodePack(string name, string alias, AddPentode add, double qVg,
            double dsIp, double dsIg2, double dsGm, double dsRp,
            double vmax, double imax, double vstep, double[] vgs, double vgTrMin, double bDef, double rlDef)
        {
            List<object> SweepMode(bool triode)
            {
                var list = new List<object>();
                foreach (double vg in vgs)
                {
                    var c = new Circuit(new VoltageSource("VP", "p", "0", 0), new VoltageSource("VG", "g", "0", vg));
                    if (!triode)
                        c.Add(new VoltageSource("VS", "s", "0", 250));
                    add(c, "XU1", "p", triode ? "p" : "s", "g", "0");
                    var dc = new DC("dc", "VP", 0, vmax, vstep);
                    var vp = new RealVoltageExport(dc, "p");
                    var ip = new RealPropertyExport(dc, "VP", "i");
                    var pts = new List<double[]>();
                    foreach (int _ in dc.Run(c))
                        pts.Add([Math.Round(vp.Value, 1), Math.Round(-1000.0 * ip.Value, 2)]);
                    list.Add(new { vg, pts });
                }
                return list;
            }

            var cTr = new Circuit(new VoltageSource("VP", "p", "0", 250), new VoltageSource("VS", "s", "0", 250), new VoltageSource("VG", "g", "0", vgTrMin));
            add(cTr, "XU1", "p", "s", "g", "0");
            var dcTr = new DC("dc", "VG", vgTrMin, 2.0, Math.Max(0.25, (2.0 - vgTrMin) / 80.0));
            var vgEx = new RealVoltageExport(dcTr, "g");
            var ipEx = new RealPropertyExport(dcTr, "VP", "i");
            var isEx = new RealPropertyExport(dcTr, "VS", "i");
            var igEx = new RealPropertyExport(dcTr, "VG", "i");
            var trPts = new List<double[]>();
            foreach (int _ in dcTr.Run(cTr))
                trPts.Add([Math.Round(vgEx.Value, 3), Math.Round(-1000.0 * ipEx.Value, 2), Math.Round(-1000.0 * igEx.Value, 4), Math.Round(-1000.0 * isEx.Value, 2)]);

            // Exact pentode OP + 1 Hz AC gm & rp
            var cGm = new Circuit(new VoltageSource("VP", "p", "0", 250), new VoltageSource("VS", "s", "0", 250), new VoltageSource("VG", "g", "0", qVg).SetParameter("acmag", 1.0));
            add(cGm, "XU1", "p", "s", "g", "0");
            var op = new OP("op");
            var ipOp = new RealPropertyExport(op, "VP", "i");
            var isOp = new RealPropertyExport(op, "VS", "i");
            double ipMa = 0, ig2Ma = 0;
            foreach (int _ in op.Run(cGm)) { ipMa = -1000.0 * ipOp.Value; ig2Ma = -1000.0 * isOp.Value; }
            var acGm = new AC("ac", new LinearSweep(1.0, 1.0, 1));
            var iGm = new ComplexPropertyExport(acGm, "VP", "i");
            double gmMs = 0;
            foreach (int _ in acGm.Run(cGm)) gmMs = iGm.Value.Magnitude * 1000.0;

            var cRp = new Circuit(new VoltageSource("VP", "p", "0", 250).SetParameter("acmag", 1.0), new VoltageSource("VS", "s", "0", 250), new VoltageSource("VG", "g", "0", qVg));
            add(cRp, "XU1", "p", "s", "g", "0");
            var acRp = new AC("ac", new LinearSweep(1.0, 1.0, 1));
            var iRp = new ComplexPropertyExport(acRp, "VP", "i");
            double gp = 0;
            foreach (int _ in acRp.Run(cRp)) gp = iRp.Value.Magnitude;
            double rpOhm = 1.0 / gp;

            // Triode-strapped exact rp & mu at 250 V
            var cTriGm = new Circuit(new VoltageSource("VP", "p", "0", 250), new VoltageSource("VG", "g", "0", qVg).SetParameter("acmag", 1.0));
            add(cTriGm, "XU1", "p", "p", "g", "0");
            var acTriGm = new AC("ac", new LinearSweep(1.0, 1.0, 1));
            var iTriGm = new ComplexPropertyExport(acTriGm, "VP", "i");
            double triGm = 0;
            foreach (int _ in acTriGm.Run(cTriGm)) triGm = iTriGm.Value.Magnitude;

            var cTriRp = new Circuit(new VoltageSource("VP", "p", "0", 250).SetParameter("acmag", 1.0), new VoltageSource("VG", "g", "0", qVg));
            add(cTriRp, "XU1", "p", "p", "g", "0");
            var acTriRp = new AC("ac", new LinearSweep(1.0, 1.0, 1));
            var iTriRp = new ComplexPropertyExport(acTriRp, "VP", "i");
            double triGp = 0;
            foreach (int _ in acTriRp.Run(cTriRp)) triGp = iTriRp.Value.Magnitude;
            double triRpOhm = 1.0 / triGp;

            return new
            {
                name, alias, kind = "pentode", vmax, imax, bDef, rlDef,
                ds = new { va = 250.0, vg2 = 250.0, vg = qVg, ip = dsIp, ig2 = dsIg2, gm = dsGm, rp = dsRp },
                simQ = new
                {
                    va = 250.0, vg2 = 250.0, vg = qVg,
                    ip = Math.Round(ipMa, 2), ig2 = Math.Round(ig2Ma, 2),
                    gm = Math.Round(gmMs, 2), rp = Math.Round(rpOhm, 1),
                    triRp = Math.Round(triRpOhm, 1), triMu = Math.Round(triGm * triRpOhm, 2),
                },
                pc = SweepMode(false),
                triPc = SweepMode(true),
                tr = trPts,
            };
        }

        var tubes = new object[]
        {
            TriodePack("ECC83", "12AX7", analog.AddEcc83, 250, -2.0, 1.2, 1.6, 62500, 100, 400, 4.5, 8, [0, -0.5, -1, -1.5, -2, -2.5, -3, -3.5, -4], -4.5, 300, 100000),
            TriodePack("12BH7A", "12BH7A", analog.Add12Bh7A, 250, -10.5, 11.5, 3.1, 5300, 16.5, 400, 40, 8, [0, -3, -6, -9, -10.5, -12, -15, -18], -22, 350, 12000),
            TriodePack("ECC82", "12AU7", analog.AddEcc82, 250, -8.5, 10.5, 2.2, 7700, 17, 400, 30, 8, [0, -2, -4, -6, -8.5, -12, -16], -22, 350, 15000),
            TriodePack("ECC81", "12AT7", analog.AddEcc81, 250, -2.0, 10.0, 5.5, 10900, 60, 400, 30, 8, [0, -1, -2, -3, -4, -5, -6], -7, 350, 15000),
            TriodePack("6SN7GT", "6SN7GT", analog.Add6Sn7Gt, 250, -8.0, 9.0, 2.6, 7700, 20, 400, 30, 8, [0, -2, -4, -6, -8, -10, -12, -14], -20, 350, 18000),
            TriodePack("ECC88", "6DJ8 / 6922", analog.AddEcc88, 90, -1.3, 15.0, 12.5, 2640, 33, 200, 40, 4, [0, -0.5, -1, -1.3, -2, -3, -4], -5, 180, 5000),
            TriodePack("300B", "300B", analog.Add300B, 300, -61.0, 60.0, 5.5, 700, 3.85, 450, 180, 10, [0, -20, -40, -61, -80, -100], -110, 420, 3500),
            PentodePack("EL84", "6BQ5", analog.AddEl84, -7.3, 48.0, 5.5, 11.3, 38000, 400, 160, 8, [0, -2, -4, -6, -7.3, -10, -12], -16, 400, 5200),
            PentodePack("EL34", "6CA7", analog.AddEl34, -13.5, 100.0, 14.9, 11.0, 15000, 450, 320, 10, [0, -5, -10, -13.5, -20, -25, -30], -35, 450, 2500),
            PentodePack("6L6GC", "6L6GC", analog.Add6L6Gc, -14.0, 72.0, 5.0, 6.0, 22500, 450, 200, 10, [0, -5, -10, -14, -20, -25, -30], -35, 450, 3500),
            PentodePack("6V6GT", "6V6GT", analog.Add6V6Gt, -12.5, 45.0, 4.5, 4.1, 50000, 400, 120, 8, [0, -5, -10, -12.5, -15, -20], -26, 400, 5000),
            PentodePack("KT88", "6550", analog.AddKt88, -15.0, 140.0, 3.0, 11.5, 12000, 450, 400, 10, [0, -5, -10, -15, -20, -25, -30, -35], -40, 450, 2000),
        };

        File.WriteAllText(
            Path.Combine(work, "tube-explorer.json"),
            JsonSerializer.Serialize(new { tubes }));
    }

    private static void CaptureHarmonics(string root, string work)
    {
        string libPath = Path.Combine(root, "src", "SpiceSharpParser.CustomComponents", "Analog", "Netlists", "standard-analog.lib");

        static (double f1, double h2, double h3, double h4, double h5, double thd, double h2deg) RunFour(string netlist, int index = 0)
        {
            var res = SpiceCompiler.CompileText(netlist);
            if (!res.Success)
                throw new InvalidDataException("Harmonic netlist failed: " + string.Join("\n", res.Diagnostics));
            foreach (var sim in res.Model.Simulations)
                sim.Execute(res.Model.Circuit);
            var fa = res.Model.FourierAnalyses[index];
            if (!fa.Success)
                throw new InvalidDataException("FOUR failed: " + fa.ErrorMessage);
            var h = fa.Harmonics.ToDictionary(x => x.HarmonicNumber);
            return (
                h[1].Magnitude,
                h[2].NormalizedMagnitude * 100.0,
                h[3].NormalizedMagnitude * 100.0,
                h[4].NormalizedMagnitude * 100.0,
                h[5].NormalizedMagnitude * 100.0,
                fa.TotalHarmonicDistortionPercent,
                h[2].PhaseDegrees);
        }

        // 1. All 12 tubes at Class A operating points (~40% bias drive)
        var byTube = new List<object>();
        (string name, double va, double ia, double rl, double vg, double vin)[] triodeSpecs =
        [
            ("ECC83", 250, 1.2, 100e3, -2.0, 0.8),
            ("12BH7A", 250, 11.5, 10e3, -10.5, 4.0),
            ("ECC82", 250, 10.5, 15e3, -8.5, 3.5),
            ("ECC81", 250, 10.0, 15e3, -2.0, 0.8),
            ("6SN7GT", 250, 9.0, 18e3, -8.0, 3.2),
            ("ECC88", 90, 15.0, 4.7e3, -1.3, 0.5),
            ("300B", 300, 60.0, 3.5e3, -61.0, 25.0),
        ];

        foreach (var t in triodeSpecs)
        {
            double bplus = t.va + (t.ia * 1e-3) * t.rl;
            var r = RunFour($"""
                {t.name} harmonics
                .INCLUDE "{libPath}"
                VB b 0 {bplus}
                RL b p {t.rl}
                VG g 0 DC {t.vg} SIN({t.vg} {t.vin} 1k)
                X1 p g 0 {t.name}
                .TRAN 2u 3m 0 2u
                .FOUR 1k V(p)
                .END
                """);
            byTube.Add(new
            {
                tube = t.name, mode = "Triode", rlK = Math.Round(t.rl / 1e3, 1), vinPk = t.vin,
                voutPk = Math.Round(r.f1, 2), h2 = Math.Round(r.h2, 3), h3 = Math.Round(r.h3, 3),
                h4 = Math.Round(r.h4, 3), h5 = Math.Round(r.h5, 3), thd = Math.Round(r.thd, 3),
            });
        }

        (string name, double ia, double rl, double vg, double vin)[] pentodeSpecs =
        [
            ("EL84", 48.0, 5.2e3, -7.3, 3.5),
            ("EL34", 100.0, 2.0e3, -13.5, 6.5),
            ("6L6GC", 72.0, 2.5e3, -14.0, 6.5),
            ("6V6GT", 45.0, 5.0e3, -12.5, 6.0),
            ("KT88", 140.0, 1.7e3, -15.0, 7.0),
        ];

        foreach (var p in pentodeSpecs)
        {
            foreach (bool triode in new[] { false, true })
            {
                double bplus = 250.0 + (p.ia * 1e-3) * p.rl;
                string scrLine = triode ? "* triode strapped" : "VS s 0 250";
                string scrNode = triode ? "p" : "s";
                var r = RunFour($"""
                    {p.name} harmonics
                    .INCLUDE "{libPath}"
                    VB b 0 {bplus}
                    {scrLine}
                    RL b p {p.rl}
                    VG g 0 DC {p.vg} SIN({p.vg} {p.vin} 1k)
                    X1 p {scrNode} g 0 {p.name}
                    .TRAN 2u 3m 0 2u
                    .FOUR 1k V(p)
                    .END
                    """);
                byTube.Add(new
                {
                    tube = p.name, mode = triode ? "Triode(G2=P)" : "Pentode",
                    rlK = Math.Round(p.rl / 1e3, 1), vinPk = p.vin,
                    voutPk = Math.Round(r.f1, 2), h2 = Math.Round(r.h2, 3), h3 = Math.Round(r.h3, 3),
                    h4 = Math.Round(r.h4, 3), h5 = Math.Round(r.h5, 3), thd = Math.Round(r.thd, 3),
                });
            }
        }

        // 2. ECC83 drive sweep (B+ = 250 V, Rp = 100 k, Rg = 100 k, Vg0 = -1.5 V)
        var ecc83Drive = new List<object>();
        foreach (double vin in new[] { 0.05, 0.1, 0.25, 0.5, 0.75, 1.0, 1.25, 1.5, 1.7, 1.9, 2.2 })
        {
            var r = RunFour($"""
                ECC83 drive sweep
                .INCLUDE "{libPath}"
                VB b 0 250
                RP b p 100k
                RG src g 100k
                VG src 0 DC -1.5 SIN(-1.5 {vin} 1k)
                X1 p g 0 ECC83
                .TRAN 2u 3m 0 2u
                .FOUR 1k V(p)
                .END
                """);
            ecc83Drive.Add(new
            {
                vinPk = vin, voutPp = Math.Round(r.f1 * 2.0, 2),
                h2 = Math.Round(r.h2, 3), h3 = Math.Round(r.h3, 3),
                h4 = Math.Round(r.h4, 3), h5 = Math.Round(r.h5, 3), thd = Math.Round(r.thd, 3),
            });
        }

        // 3. EL34 Pentode vs Triode vs Load RL (showing H2 null & 180 deg phase flip near 1.43 kOhm)
        var el34Load = new List<object>();
        foreach (double rl in new[] { 1000.0, 1250.0, 1450.0, 1600.0, 2000.0, 2500.0, 3000.0, 4000.0, 5000.0 })
        {
            double bplus = 250.0 + 0.100 * rl;
            var rp = RunFour($"""
                EL34 pentode RL
                .INCLUDE "{libPath}"
                VB b 0 {bplus}
                VS s 0 250
                RL b p {rl}
                VG g 0 DC -13.5 SIN(-13.5 8 1k)
                X1 p s g 0 EL34
                .TRAN 2u 3m 0 2u
                .FOUR 1k V(p)
                .END
                """);
            var rt = RunFour($"""
                EL34 triode RL
                .INCLUDE "{libPath}"
                VB b 0 {bplus}
                RL b p {rl}
                VG g 0 DC -13.5 SIN(-13.5 8 1k)
                X1 p p g 0 EL34
                .TRAN 2u 3m 0 2u
                .FOUR 1k V(p)
                .END
                """);
            el34Load.Add(new
            {
                rlK = Math.Round(rl / 1e3, 2),
                pentW = Math.Round((rp.f1 * rp.f1) / (2.0 * rl), 2),
                pentH2 = Math.Round(rp.h2, 3), pentH3 = Math.Round(rp.h3, 3),
                pentThd = Math.Round(rp.thd, 3), pentH2Deg = Math.Round(rp.h2deg, 1),
                triW = Math.Round((rt.f1 * rt.f1) / (2.0 * rl), 2),
                triH2 = Math.Round(rt.h2, 3), triH3 = Math.Round(rt.h3, 3),
                triThd = Math.Round(rt.thd, 3),
            });
        }

        // 4. Single-ended vs Balanced Push-Pull EL34 (RL = 2.5 k, Vin = 8 Vpk)
        string ppNl = $"""
            EL34 Push-Pull
            .INCLUDE "{libPath}"
            VB b 0 500
            VS s 0 250
            RL1 b p1 2500
            RL2 b p2 2500
            VG1 g1 0 DC -13.5 SIN(-13.5 8 1k)
            VG2 g2 0 DC -13.5 SIN(-13.5 -8 1k)
            X1 p1 s g1 0 EL34
            X2 p2 s g2 0 EL34
            EDIF diff 0 p1 p2 1
            .TRAN 2u 3m 0 2u
            .FOUR 1k V(p1) V(diff)
            .END
            """;
        var ppSe = RunFour(ppNl, 0);
        var ppBal = RunFour(ppNl, 1);

        // 5. Checked-in EL84 single-ended amplifier drive sweep (.FOUR on V(speaker))
        string el84AmpBase = File.ReadAllText(Path.Combine(root, "circuits", "vacuum-tubes", "ecc83-el84-single-ended.cir"))
            .Replace("../../src/SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib", libPath)
            .Replace(".AC DEC 10 50 50k", "* skip ac");
        var el84Amp = new List<object>();
        foreach (double vinMv in new[] { 50.0, 100.0, 150.0, 200.0, 250.0, 300.0 })
        {
            string nl = el84AmpBase
                .Replace("SIN(0 50m 1k)", $"SIN(0 {vinMv}m 1k)")
                .Replace(".TRAN 10u 4m 0 10u", ".TRAN 2u 10m 0 2u\n.FOUR 1k V(speaker)");
            var r = RunFour(nl);
            el84Amp.Add(new
            {
                vinMv,
                vspkPp = Math.Round(r.f1 * 2.0, 2),
                pwrW = Math.Round((r.f1 * r.f1) / 16.0, 2),
                h2 = Math.Round(r.h2, 3), h3 = Math.Round(r.h3, 3),
                h4 = Math.Round(r.h4, 3), h5 = Math.Round(r.h5, 3), thd = Math.Round(r.thd, 3),
            });
        }

        File.WriteAllText(
            Path.Combine(work, "tube-harmonics.json"),
            JsonSerializer.Serialize(new
            {
                byTube,
                ecc83Drive,
                el34Load,
                pushPull = new
                {
                    se = new { h2 = Math.Round(ppSe.h2, 4), h3 = Math.Round(ppSe.h3, 3), h4 = Math.Round(ppSe.h4, 4), h5 = Math.Round(ppSe.h5, 3), thd = Math.Round(ppSe.thd, 3) },
                    bal = new { h2 = Math.Round(ppBal.h2, 4), h3 = Math.Round(ppBal.h3, 3), h4 = Math.Round(ppBal.h4, 4), h5 = Math.Round(ppBal.h5, 3), thd = Math.Round(ppBal.thd, 3) },
                },
                el84Amp,
            }));
    }

    private static void CaptureAmplifier(string circuitPath, string outputNode, string jsonPath)
    {
        var result = SpiceCompiler.CompileFile(circuitPath);
        if (!result.Success)
            throw new InvalidDataException($"{circuitPath}: " + string.Join("\n", result.Diagnostics));

        var model = result.Model;
        var acRows = new List<double[]>();
        var tranRows = new List<double[]>();

        foreach (var run in model.Simulations)
        {
            if (run is ACWithEvents ac)
            {
                var vout = new ComplexVoltageExport(ac, outputNode);
                ac.EventExportData += (_, _) => acRows.Add([ac.Frequency, vout.Value.Magnitude]);
            }
            else if (run is TransientWithEvents tran)
            {
                var vin = new RealVoltageExport(tran, "input");
                var vout = new RealVoltageExport(tran, outputNode);
                tran.EventExportData += (_, _) => tranRows.Add([tran.Time, vin.Value, vout.Value]);
            }

            run.Execute(model.Circuit);
        }

        if (acRows.Count == 0 || tranRows.Count == 0)
            throw new InvalidDataException($"Missing AC or transient samples for {circuitPath}.");

        var measurements = model.Measurements.ToDictionary(kv => kv.Key, kv => kv.Value.Single().Value);
        File.WriteAllText(jsonPath, JsonSerializer.Serialize(new { ac = acRows, tran = tranRows, measurements }));
    }
}
