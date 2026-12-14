using System;
using System.Collections.Generic;

namespace SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Measurements
{
    /// <summary>
    /// Collects simulation data points and computes measurement results.
    /// One instance is created per simulation per measurement, so there are no thread-safety concerns.
    /// </summary>
    public class MeasurementEvaluator
    {
        private readonly List<(double X, double Y)> _data = new List<(double X, double Y)>();
        private readonly List<(double X, double Y)> _findData = new List<(double X, double Y)>();

        /// <summary>
        /// Gets the measurement definition being evaluated.
        /// </summary>
        public MeasurementDefinition Definition { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="MeasurementEvaluator"/> class.
        /// </summary>
        /// <param name="definition">The measurement definition.</param>
        public MeasurementEvaluator(MeasurementDefinition definition)
        {
            Definition = definition ?? throw new ArgumentNullException(nameof(definition));
        }

        internal void Clear()
        {
            _data.Clear();
            _findData.Clear();
        }

        /// <summary>
        /// Collects a data point for the primary signal.
        /// </summary>
        /// <param name="x">The independent variable (time, frequency, sweep value).</param>
        /// <param name="y">The signal value at x.</param>
        public void CollectDataPoint(double x, double y)
        {
            _data.Add((x, y));
        }

        /// <summary>
        /// Collects a data point for the secondary signal in FIND, DERIV or TRIG/TARG.
        /// </summary>
        /// <param name="x">The independent variable.</param>
        /// <param name="y">The secondary signal value at x.</param>
        public void CollectFindDataPoint(double x, double y)
        {
            _findData.Add((x, y));
        }

        /// <summary>
        /// Computes the measurement result from collected data.
        /// </summary>
        /// <param name="simulationName">The name of the simulation.</param>
        /// <returns>The computed measurement result.</returns>
        public MeasurementResult ComputeResult(string simulationName)
        {
            switch (Definition.Type)
            {
                case MeasType.TrigTarg:
                    return ComputeTrigTarg(simulationName);
                case MeasType.When:
                    return ComputeWhen(simulationName);
                case MeasType.FindWhen:
                    return ComputeFindWhen(simulationName);
                case MeasType.FindAt:
                    return ComputeFindAt(simulationName);
                case MeasType.Min:
                    return ComputeMin(simulationName);
                case MeasType.Max:
                    return ComputeMax(simulationName);
                case MeasType.Avg:
                    return ComputeAvg(simulationName);
                case MeasType.Rms:
                    return ComputeRms(simulationName);
                case MeasType.Pp:
                    return ComputePp(simulationName);
                case MeasType.Integ:
                    return ComputeInteg(simulationName);
                case MeasType.Deriv:
                    return ComputeDeriv(simulationName);
                default:
                    return new MeasurementResult(Definition.Name, double.NaN, false, Definition.Type.ToString().ToUpper(), simulationName);
            }
        }

        /// <summary>
        /// Finds the x-value at which the signal crosses the given threshold at the nth specified edge.
        /// </summary>
        internal static double? FindCrossing(
            List<(double X, double Y)> data,
            double threshold,
            EdgeType edgeType,
            int edgeNumber,
            double? td,
            double? fromX,
            double? toX)
        {
            bool findLast = edgeNumber == EdgeConstants.Last;
            int edgeCount = 0;
            double? lastCrossing = null;
            bool onInitialThreshold = true;
            double lowerBound = Math.Max(td ?? double.NegativeInfinity, fromX ?? double.NegativeInfinity);
            double upperBound = toX ?? double.PositiveInfinity;

            for (int i = 1; i < data.Count; i++)
            {
                double x0 = data[i - 1].X;
                double x1 = data[i].X;
                double y0 = data[i - 1].Y;
                double y1 = data[i].Y;
                onInitialThreshold = onInitialThreshold && y0 == threshold;
                if (!IsFinite(y0) || !IsFinite(y1))
                {
                    continue;
                }

                // Count arrivals at the threshold. A trace starting there has only a departure.
                bool rising = (y0 < threshold && y1 >= threshold) || (onInitialThreshold && y1 > threshold);
                bool falling = (y0 > threshold && y1 <= threshold) || (onInitialThreshold && y1 < threshold);
                bool matchesEdge = edgeType switch
                {
                    EdgeType.Rise => rising,
                    EdgeType.Fall => falling,
                    _ => rising || falling,
                };

                if (!matchesEdge)
                {
                    continue;
                }

                double crossX;
                if (y0 == threshold)
                {
                    crossX = x0;
                }
                else if (y1 == threshold)
                {
                    crossX = x1;
                }
                else
                {
                    // Interpolate from the closer sample to reduce roundoff at an inclusive bound.
                    double offset0 = threshold - y0;
                    double offset1 = threshold - y1;
                    double dx = x1 - x0;
                    double dy = y1 - y0;
                    crossX = Math.Abs(offset0) <= Math.Abs(offset1)
                        ? x0 + (offset0 / dy) * dx
                        : x1 + (offset1 / dy) * dx;
                }

                if (!(crossX >= lowerBound && crossX <= upperBound))
                {
                    continue;
                }

                edgeCount++;
                if (findLast)
                {
                    lastCrossing = crossX;
                }
                else if (edgeCount == edgeNumber)
                {
                    return crossX;
                }
            }

            return findLast ? lastCrossing : null;
        }

        /// <summary>
        /// Interpolates the y-value at a given x from a data series using linear interpolation.
        /// </summary>
        internal static double InterpolateY(List<(double X, double Y)> data, double targetX)
        {
            if (data.Count == 0)
            {
                return double.NaN;
            }

            var first = data[0];
            var last = data[data.Count - 1];
            bool descending = first.X > last.X;
            if (descending ? targetX >= first.X : targetX <= first.X)
            {
                return first.Y;
            }

            if (descending ? targetX <= last.X : targetX >= last.X)
            {
                return last.Y;
            }

            for (int i = 1; i < data.Count; i++)
            {
                var current = data[i];
                if (current.X == targetX)
                {
                    return current.Y;
                }

                if (descending ? current.X < targetX : current.X > targetX)
                {
                    return InterpolateSegment(data[i - 1], current, targetX);
                }
            }

            return last.Y;
        }

        private static double InterpolateSegment((double X, double Y) previous, (double X, double Y) current, double x)
        {
            double fraction = (x - previous.X) / (current.X - previous.X);
            return previous.Y + fraction * (current.Y - previous.Y);
        }

        private static bool IsFinite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);

        private List<(double X, double Y)> GetWindowedData(List<(double X, double Y)> data)
        {
            var window = ClipToWindow(data);
            // Do not ignore holes in a measurement or interpolate across a missing sample.
            return window.Exists(point => !IsFinite(point.Y)) ? new List<(double X, double Y)>() : window;
        }

        private List<(double X, double Y)> ClipToWindow(List<(double X, double Y)> data)
        {
            if (data.Count == 0 || (!Definition.From.HasValue && !Definition.To.HasValue))
            {
                return data;
            }

            var result = new List<(double X, double Y)>();
            double from = Definition.From ?? double.NegativeInfinity;
            double to = Definition.To ?? double.PositiveInfinity;
            if (from > to)
            {
                return result;
            }

            bool descending = data[0].X > data[data.Count - 1].X;
            double start = descending ? to : from;
            double end = descending ? from : to;
            int i = data.FindIndex(point => descending ? point.X <= start : point.X >= start);
            if (i < 0)
            {
                return result;
            }

            // Add a boundary only when two collected samples bracket it.
            if (i > 0 && data[i].X != start)
            {
                result.Add((start, InterpolateSegment(data[i - 1], data[i], start)));
            }

            while (i < data.Count && (descending ? data[i].X >= end : data[i].X <= end))
            {
                result.Add(data[i++]);
            }

            if (i > 0 && i < data.Count && data[i - 1].X != end && start != end)
            {
                result.Add((end, InterpolateSegment(data[i - 1], data[i], end)));
            }

            return result;
        }

        private MeasurementResult ComputeTrigTarg(string simulationName)
        {
            var target = Definition.TargSignal == null ? _data : _findData;
            double? trigX = FindCrossing(_data, Definition.TrigVal, Definition.TrigEdge, Definition.TrigEdgeNumber, Definition.TrigTd, null, null);
            double? targX = FindCrossing(target, Definition.TargVal, Definition.TargEdge, Definition.TargEdgeNumber, Definition.TargTd, null, null);
            bool found = trigX.HasValue && targX.HasValue;
            double delay = found ? targX.Value - trigX.Value : double.NaN;
            return new MeasurementResult(Definition.Name, delay, found, "TRIG_TARG", simulationName);
        }

        private MeasurementResult ComputeWhen(string simulationName)
        {
            double? crossX = FindCrossing(_data, Definition.WhenVal, Definition.WhenEdge, Definition.WhenEdgeNumber, Definition.WhenTd, Definition.From, Definition.To);
            if (!crossX.HasValue)
            {
                return new MeasurementResult(Definition.Name, double.NaN, false, "WHEN", simulationName);
            }

            return new MeasurementResult(Definition.Name, crossX.Value, true, "WHEN", simulationName);
        }

        private MeasurementResult ComputeFindWhen(string simulationName)
        {
            // Use the primary data (_data) for the WHEN condition
            double? crossX = FindCrossing(_data, Definition.WhenVal, Definition.WhenEdge, Definition.WhenEdgeNumber, Definition.WhenTd, Definition.From, Definition.To);
            if (!crossX.HasValue)
            {
                return new MeasurementResult(Definition.Name, double.NaN, false, "FIND_WHEN", simulationName);
            }

            // Interpolate the FIND signal at the crossing x-value
            double value = InterpolateY(_findData, crossX.Value);
            return new MeasurementResult(Definition.Name, value, true, "FIND_WHEN", simulationName);
        }

        private MeasurementResult ComputeFindAt(string simulationName)
        {
            if (!Definition.At.HasValue)
            {
                return new MeasurementResult(Definition.Name, double.NaN, false, "FIND_AT", simulationName);
            }

            if (_data.Count == 0)
            {
                return new MeasurementResult(Definition.Name, double.NaN, false, "FIND_AT", simulationName);
            }

            double value = InterpolateY(_data, Definition.At.Value);
            return new MeasurementResult(Definition.Name, value, true, "FIND_AT", simulationName);
        }

        private MeasurementResult ComputeMin(string simulationName)
        {
            var windowed = GetWindowedData(_data);
            if (windowed.Count == 0)
            {
                return new MeasurementResult(Definition.Name, double.NaN, false, "MIN", simulationName);
            }

            double min = windowed[0].Y;
            foreach (var point in windowed)
            {
                if (point.Y < min)
                {
                    min = point.Y;
                }
            }

            return new MeasurementResult(Definition.Name, min, true, "MIN", simulationName);
        }

        private MeasurementResult ComputeMax(string simulationName)
        {
            var windowed = GetWindowedData(_data);
            if (windowed.Count == 0)
            {
                return new MeasurementResult(Definition.Name, double.NaN, false, "MAX", simulationName);
            }

            double max = windowed[0].Y;
            foreach (var point in windowed)
            {
                if (point.Y > max)
                {
                    max = point.Y;
                }
            }

            return new MeasurementResult(Definition.Name, max, true, "MAX", simulationName);
        }

        private MeasurementResult ComputeAvg(string simulationName)
        {
            var windowed = GetWindowedData(_data);
            if (windowed.Count < 2)
            {
                if (windowed.Count == 1)
                {
                    return new MeasurementResult(Definition.Name, windowed[0].Y, true, "AVG", simulationName);
                }

                return new MeasurementResult(Definition.Name, double.NaN, false, "AVG", simulationName);
            }

            // Trapezoidal mean: integral(y dx) / (xEnd - xStart)
            double integral = 0;
            for (int i = 1; i < windowed.Count; i++)
            {
                double dx = windowed[i].X - windowed[i - 1].X;
                integral += (windowed[i].Y + windowed[i - 1].Y) * 0.5 * dx;
            }

            double span = windowed[windowed.Count - 1].X - windowed[0].X;
            if (Math.Abs(span) < 1e-30)
            {
                return new MeasurementResult(Definition.Name, windowed[0].Y, true, "AVG", simulationName);
            }

            return new MeasurementResult(Definition.Name, integral / span, true, "AVG", simulationName);
        }

        private MeasurementResult ComputeRms(string simulationName)
        {
            var windowed = GetWindowedData(_data);
            if (windowed.Count < 2)
            {
                if (windowed.Count == 1)
                {
                    return new MeasurementResult(Definition.Name, Math.Abs(windowed[0].Y), true, "RMS", simulationName);
                }

                return new MeasurementResult(Definition.Name, double.NaN, false, "RMS", simulationName);
            }

            // Trapezoidal RMS: sqrt(integral(y^2 dx) / (xEnd - xStart))
            double integral = 0;
            for (int i = 1; i < windowed.Count; i++)
            {
                double dx = windowed[i].X - windowed[i - 1].X;
                double y0Sq = windowed[i - 1].Y * windowed[i - 1].Y;
                double y1Sq = windowed[i].Y * windowed[i].Y;
                integral += (y0Sq + y1Sq) * 0.5 * dx;
            }

            double span = windowed[windowed.Count - 1].X - windowed[0].X;
            if (Math.Abs(span) < 1e-30)
            {
                return new MeasurementResult(Definition.Name, Math.Abs(windowed[0].Y), true, "RMS", simulationName);
            }

            return new MeasurementResult(Definition.Name, Math.Sqrt(Math.Max(0, integral / span)), true, "RMS", simulationName);
        }

        private MeasurementResult ComputePp(string simulationName)
        {
            var windowed = GetWindowedData(_data);
            if (windowed.Count == 0)
            {
                return new MeasurementResult(Definition.Name, double.NaN, false, "PP", simulationName);
            }

            double min = windowed[0].Y;
            double max = windowed[0].Y;
            foreach (var point in windowed)
            {
                if (point.Y < min) min = point.Y;
                if (point.Y > max) max = point.Y;
            }

            return new MeasurementResult(Definition.Name, max - min, true, "PP", simulationName);
        }

        private MeasurementResult ComputeInteg(string simulationName)
        {
            var windowed = GetWindowedData(_data);
            if (windowed.Count < 2)
            {
                return new MeasurementResult(Definition.Name, windowed.Count == 1 ? 0 : double.NaN, windowed.Count == 1, "INTEG", simulationName);
            }

            double integral = 0;
            for (int i = 1; i < windowed.Count; i++)
            {
                double dx = windowed[i].X - windowed[i - 1].X;
                integral += (windowed[i].Y + windowed[i - 1].Y) * 0.5 * dx;
            }

            return new MeasurementResult(Definition.Name, integral, true, "INTEG", simulationName);
        }

        private MeasurementResult ComputeDeriv(string simulationName)
        {
            double targetX;

            if (Definition.At.HasValue)
            {
                targetX = Definition.At.Value;
            }
            else if (Definition.WhenSignal != null)
            {
                // DERIV ... WHEN: find the crossing point first using _data (the WHEN signal)
                double? crossX = FindCrossing(_data, Definition.WhenVal, Definition.WhenEdge, Definition.WhenEdgeNumber, Definition.WhenTd, Definition.From, Definition.To);
                if (!crossX.HasValue)
                {
                    return new MeasurementResult(Definition.Name, double.NaN, false, "DERIV", simulationName);
                }

                targetX = crossX.Value;
            }
            else
            {
                return new MeasurementResult(Definition.Name, double.NaN, false, "DERIV", simulationName);
            }

            // Use _findData for the derivative signal when WHEN is used, otherwise _data
            var derivData = Definition.WhenSignal != null ? _findData : _data;
            var windowed = GetWindowedData(derivData);

            if (windowed.Count < 2)
            {
                return new MeasurementResult(Definition.Name, double.NaN, false, "DERIV", simulationName);
            }

            // Find the interval containing targetX and compute derivative using
            // the slope of the interval (linear interpolation derivative).
            // For interior points where central difference is available, use it
            // for better accuracy.
            bool descending = windowed[0].X > windowed[windowed.Count - 1].X;
            for (int i = 1; i < windowed.Count; i++)
            {
                if (descending ? windowed[i].X <= targetX : windowed[i].X >= targetX)
                {
                    // Compute slope of the interval [i-1, i] containing targetX
                    double dxInterval = windowed[i].X - windowed[i - 1].X;
                    if (Math.Abs(dxInterval) < 1e-30)
                    {
                        return new MeasurementResult(Definition.Name, double.NaN, false, "DERIV", simulationName);
                    }

                    double intervalSlope = (windowed[i].Y - windowed[i - 1].Y) / dxInterval;

                    // If targetX is very close to point i and central difference is available, use it
                    double distToI = Math.Abs(windowed[i].X - targetX);
                    if (distToI < Math.Abs(dxInterval) * 0.01 && i < windowed.Count - 1)
                    {
                        double dxCentral = windowed[i + 1].X - windowed[i - 1].X;
                        if (Math.Abs(dxCentral) >= 1e-30)
                        {
                            double centralDeriv = (windowed[i + 1].Y - windowed[i - 1].Y) / dxCentral;
                            return new MeasurementResult(Definition.Name, centralDeriv, true, "DERIV", simulationName);
                        }
                    }

                    return new MeasurementResult(Definition.Name, intervalSlope, true, "DERIV", simulationName);
                }
            }

            // targetX is beyond data range — use slope of last interval
            if (windowed.Count >= 2)
            {
                int last = windowed.Count - 1;
                double dxLast = windowed[last].X - windowed[last - 1].X;
                if (Math.Abs(dxLast) >= 1e-30)
                {
                    double lastSlope = (windowed[last].Y - windowed[last - 1].Y) / dxLast;
                    return new MeasurementResult(Definition.Name, lastSlope, true, "DERIV", simulationName);
                }
            }

            return new MeasurementResult(Definition.Name, double.NaN, false, "DERIV", simulationName);
        }
    }
}
