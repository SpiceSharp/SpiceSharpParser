using SpiceSharp.Attributes;
using SpiceSharp.Behaviors;
using SpiceSharp.Components;
using SpiceSharp.Simulations;

namespace SpiceSharpParser.CustomComponents.KorenTubes
{
    /// <summary>
    /// Transient behavior for a <see cref="KorenPentode"/>, integrating <c>CGK</c> (G1-K),
    /// <c>CGP</c> (G1-P), and <c>CPK</c> (P-K) directly in the fused 4x4 MNA stamp.
    /// </summary>
    [GeneratedParameters]
    public partial class PentodeTime : PentodeBiasing,
        ITimeBehavior
    {
        private readonly ITimeSimulationState _time;
        private readonly IDerivative _qG1k;
        private readonly IDerivative _qG1p;
        private readonly IDerivative _qPk;

        public PentodeTime(IComponentBindingContext context)
            : base(context)
        {
            _time = context.GetState<ITimeSimulationState>();
            var method = context.GetState<IIntegrationMethod>();
            _qG1k = method.CreateDerivative(true);
            _qG1p = method.CreateDerivative(true);
            _qPk = method.CreateDerivative(true);
        }

        /// <inheritdoc />
        void ITimeBehavior.InitializeStates()
        {
            double m = Parameters.ParallelMultiplier;
            double vp = Variables.Plate.Value;
            double vg1 = Variables.ControlGrid.Value;
            double vk = Variables.Cathode.Value;

            _qG1k.Value = (m * Parameters.Cgk) * (vg1 - vk);
            _qG1p.Value = (m * Parameters.Cgp) * (vg1 - vp);
            _qPk.Value = (m * Parameters.Cpk) * (vp - vk);
        }

        protected override void Load()
        {
            if (_time.UseDc)
            {
                base.Load();
                return;
            }

            double vp = Variables.Plate.Value;
            double vg2 = Variables.ScreenGrid.Value;
            double vg1 = Variables.ControlGrid.Value;
            double vk = Variables.Cathode.Value;

            double vpk = vp - vk;
            double vg2k = vg2 - vk;
            double vg1k = vg1 - vk;
            double vg1p = vg1 - vp;

            KorenTubeMath.EvaluatePentode(
                vg1k,
                vg2k,
                vpk,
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
                out double ipEq,
                out double ig2Eq,
                out double ig1Eq);

            double sumP = gp + gpg2 + gm;
            double sumG2 = gg2 + g2m;

            double yPP = gp,    yPG2 = gpg2,          yPG1 = gm,                 yPK = -sumP;
            double yG2P = 0.0,  yG2G2 = gg2,          yG2G1 = g2m,               yG2K = -sumG2;
            double yG1P = 0.0,  yG1G2 = 0.0,          yG1G1 = gg1,               yG1K = -gg1;
            double yKP = -gp,   yKG2 = -(gpg2 + gg2), yKG1 = -(gm + g2m + gg1),  yKK = sumP + sumG2 + gg1;

            double rP = -ipEq;
            double rG2 = -ig2Eq;
            double rG1 = -ig1Eq;
            double rK = ipEq + ig2Eq + ig1Eq;

            double m = Parameters.ParallelMultiplier;
            double cgk = m * Parameters.Cgk;
            if (cgk > 0.0)
            {
                _qG1k.Value = cgk * vg1k;
                _qG1k.Derive();
                JacobianInfo cInfo = _qG1k.GetContributions(cgk, vg1k);
                double j = cInfo.Jacobian;
                yG1G1 += j;
                yG1K -= j;
                yKG1 -= j;
                yKK += j;
                rG1 -= cInfo.Rhs;
                rK += cInfo.Rhs;
                ig1 += _qG1k.Derivative;
            }

            double cgp = m * Parameters.Cgp;
            if (cgp > 0.0)
            {
                _qG1p.Value = cgp * vg1p;
                _qG1p.Derive();
                JacobianInfo cInfo = _qG1p.GetContributions(cgp, vg1p);
                double j = cInfo.Jacobian;
                yG1G1 += j;
                yG1P -= j;
                yPG1 -= j;
                yPP += j;
                rG1 -= cInfo.Rhs;
                rP += cInfo.Rhs;
                double iG1p = _qG1p.Derivative;
                ig1 += iG1p;
                ip -= iG1p;
            }

            double cpk = m * Parameters.Cpk;
            if (cpk > 0.0)
            {
                _qPk.Value = cpk * vpk;
                _qPk.Derive();
                JacobianInfo cInfo = _qPk.GetContributions(cpk, vpk);
                double j = cInfo.Jacobian;
                yPP += j;
                yPK -= j;
                yKP -= j;
                yKK += j;
                rP -= cInfo.Rhs;
                rK += cInfo.Rhs;
                ip += _qPk.Derivative;
            }

            Ip = ip;
            Ig2 = ig2;
            Ig1 = ig1;
            Gm = gm;
            Gpg2 = gpg2;
            Gp = gp;
            G2m = g2m;
            Gg2 = gg2;
            Gg1 = gg1;

            Elements.Add(
                yPP,  yPG2,  yPG1,  yPK,
                yG2P, yG2G2, yG2G1, yG2K,
                yG1P, yG1G2, yG1G1, yG1K,
                yKP,  yKG2,  yKG1,  yKK,
                rP,   rG2,   rG1,   rK);
        }
    }
}
