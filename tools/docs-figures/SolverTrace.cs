using System.Text.Json;
using SpiceSharpParser.Common;

/// <summary>Observe solver activity without changing a circuit or its integration settings.</summary>
internal static class SolverTrace
{
    internal static void CountLoads(DcWithEvents sweep, string work)
    {
        int count = 0;
        var loads = new List<int>();
        sweep.BeforeLoad += (_, _) => count++;
        sweep.EventExportData += (_, _) =>
        {
            loads.Add(count);
            count = 0;
        };
        sweep.EventAfterExecute += (_, _) =>
            File.WriteAllText(Path.Combine(work, "diode-loads.json"), JsonSerializer.Serialize(loads));
    }

    internal static void TraceSteps(TransientWithEvents run, string work, string name)
    {
        // TimePoints increments after a solve attempt. Several loads may belong
        // to the same attempt, and a retry can revisit a previously probed time.
        var candidates = new Dictionary<int, double>();
        var accepted = new HashSet<int>();
        run.BeforeLoad += (_, _) =>
        {
            if (run.Time > 0)
                candidates.TryAdd(run.Statistics.TimePoints + 1, run.Time);
        };
        run.EventExportData += (_, _) =>
        {
            if (run.Time > 0)
            {
                int id = run.Statistics.TimePoints;
                if (candidates[id] != run.Time)
                    throw new InvalidDataException($"Unexpected exported time for {name}.");
                accepted.Add(id);
            }
        };
        run.EventAfterExecute += (_, _) =>
        {
            // Both plotted netlists export from time zero. The initial solution
            // counts as accepted but is not a candidate timestep.
            if (accepted.Count + 1 != run.Statistics.Accepted ||
                candidates.Count - accepted.Count != run.Statistics.Rejected)
                throw new InvalidDataException($"Unexpected transient counters for {name}.");
            var steps = candidates.Select(p => new { time = p.Value, accepted = accepted.Contains(p.Key) });
            File.WriteAllText(Path.Combine(work, name + "-steps.json"), JsonSerializer.Serialize(steps));
        };
    }
}
