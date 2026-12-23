using System.Numerics;
using SpiceSharp.Algebra;
using SpiceSharp.Attributes;
using SpiceSharp.Behaviors;
using SpiceSharp.Components;
using SpiceSharp.Simulations;

namespace SpiceSharpParser.CustomComponents.KorenTubes
{
    /// <summary>
    /// Small-signal AC frequency behavior for a <see cref="KorenPentode"/>.
    /// </summary>
    [GeneratedParameters]
    public partial class PentodeFrequency : PentodeBiasing,
        IFrequencyBehavior
    {
        private readonly ElementSet<Complex> _complexElements;
        private readonly IComplexSimulationState _complex;

        public PentodeFrequency(IComponentBindingContext context)
            : base(context)
        {
            _complex = context.GetState<IComplexSimulationState>();
            var complexVars = new KorenPentodeVariables<Complex>(_complex, context);
            _complexElements = new ElementSet<Complex>(
                _complex.Solver,
                complexVars.GetMatrixLocations(_complex.Map));
        }

        /// <inheritdoc />
        void IFrequencyBehavior.InitializeParameters()
        {
            double vp = Variables.Plate.Value;
            double vg2 = Variables.ScreenGrid.Value;
            double vg1 = Variables.ControlGrid.Value;
            double vk = Variables.Cathode.Value;

            KorenTubeMath.EvaluatePentode(
                vg1 - vk,
                vg2 - vk,
                vp - vk,
                Parameters,
                out double ip,
                out double ig2,
                out double ig1,
                out double gm,
                out double gpg2,
                out double gp,
                out double g2m,
                out double gg2,
                out double gg1,
                out _,
                out _,
                out _);

            Ip = ip;
            Ig2 = ig2;
            Ig1 = ig1;
            Gm = gm;
            Gpg2 = gpg2;
            Gp = gp;
            G2m = g2m;
            Gg2 = gg2;
            Gg1 = gg1;
        }

        /// <inheritdoc />
        void IFrequencyBehavior.Load()
        {
            double m = Parameters.ParallelMultiplier;
            Complex s = _complex.Laplace;

            Complex yG1k = Gg1 + (s * (m * Parameters.Cgk));
            Complex yG1p = s * (m * Parameters.Cgp);
            Complex yPk = Gp + (s * (m * Parameters.Cpk));

            Complex gm = Gm;
            Complex gpg2 = Gpg2;
            Complex g2m = G2m;
            Complex gg2 = Gg2;

            Complex sumG2 = gg2 + g2m;

            _complexElements.Add(
                yPk + yG1p,  gpg2,            gm - yG1p,             -(yPk + gpg2 + gm),
                Complex.Zero, gg2,            g2m,                   -sumG2,
                -yG1p,       Complex.Zero,    yG1k + yG1p,           -yG1k,
                -yPk,        -(gpg2 + gg2),   -(yG1k + gm + g2m),    yPk + yG1k + gpg2 + gm + sumG2);
        }
    }
}
