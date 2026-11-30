using System;

namespace SpiceSharpParser.ModelReaders.Netlist.Spice.Evaluation.Functions.Math
{
    public class CbrtFunction : Function<double, double>
    {
        public CbrtFunction()
        {
            Name = "cbrt";
            ArgumentsCount = 1;
        }

        public override double Logic(string image, double[] args, EvaluationContext context)
        {
            if (args.Length != 1)
            {
                throw new ArgumentException("cbrt() function expects one argument");
            }

            double x = args[0];
            if (x == 0.0 || double.IsInfinity(x))
            {
                return x;
            }

            double magnitude = System.Math.Abs(x);
            double root = System.Math.Pow(magnitude, 1.0 / 3.0);
            // One Newton step corrects roundoff from the approximate exponent.
            root += (magnitude / (root * root) - root) / 3.0;
            return x < 0.0 ? -root : root;
        }
    }
}