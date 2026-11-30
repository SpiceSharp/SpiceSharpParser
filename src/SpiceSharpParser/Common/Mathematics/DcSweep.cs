namespace SpiceSharpParser.Common.Mathematics
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    internal static class DcSweep
    {
        public static IEnumerable<double> CreatePoints(double start, double stop, double step)
        {
            // Spacing between 1.0 and the next representable double.
            const double machineEpsilon = 2.2204460492503131e-16;
            double span = stop - start;
            double intervals = span / step;
            double nearest = Math.Round(intervals);
            double residual = Math.Abs(span - nearest * step);
            double scale = Math.Abs(span);
            // Integral bounds need no allowance for rounding decimal fractions at a large offset.
            if (start != Math.Truncate(start) || stop != Math.Truncate(stop))
            {
                scale = Math.Max(scale, Math.Max(Math.Abs(start), Math.Abs(stop)));
            }

            double roundoff = scale * machineEpsilon;

            // Account for cancellation in stop - start, but only snap to an unambiguous grid point.
            bool endsAtStop = nearest > 0 && (residual == 0 ||
                (residual <= roundoff && roundoff < Math.Abs(step) / 2));
            int lastIndex = (int)(endsAtStop ? nearest : intervals);
            return Enumerable.Range(0, lastIndex + 1)
                .Select(index => endsAtStop && index == lastIndex ? stop : start + index * step);
        }
    }
}
