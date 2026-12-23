using SpiceSharp.Attributes;
using SpiceSharp.Behaviors;
using SpiceSharp.Components;
using SpiceSharp.Simulations;

namespace SpiceSharpParser.CustomComponents.KorenTubes
{
    /// <summary>
    /// Transient behavior for a <see cref="KorenTriode"/>, integrating <c>CGK</c>, <c>CGP</c>, and <c>CPK</c>
    /// in the same fused 3x3 MNA stamp as the nonlinear Koren currents.
    /// </summary>
    [GeneratedParameters]
    public partial class TriodeTime : TriodeBiasing,
        ITimeBehavior
    {
        private readonly ITimeSimulationState _time;
        private readonly IDerivative _qGk;
        private readonly IDerivative _qGp;
        private readonly IDerivative _qPk;

        public TriodeTime(IComponentBindingContext context)
            : base(context)
        {
            _time = context.GetState<ITimeSimulationState>();
            var method = context.GetState<IIntegrationMethod>();
            _qGk = method.CreateDerivative(true);
            _qGp = method.CreateDerivative(true);
            _qPk = method.CreateDerivative(true);
        }

        /// <inheritdoc />
        void ITimeBehavior.InitializeStates()
        {
            double m = Parameters.ParallelMultiplier;
            double vp = Variables.Plate.Value;
            double vg = Variables.Grid.Value;
            double vk = Variables.Cathode.Value;

            _qGk.Value = (m * Parameters.Cgk) * (vg - vk);
            _qGp.Value = (m * Parameters.Cgp) * (vg - vp);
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
            double vg = Variables.Grid.Value;
            double vk = Variables.Cathode.Value;
            double vpk = vp - vk;
            double vgk = vg - vk;
            double vgp = vg - vp;

            KorenTubeMath.EvaluateTriode(
                vgk,
                vpk,
                Parameters,
                out double ip,
                out double ig,
                out double gm,
                out double gp,
                out double gg,
                out double ipEq,
                out double igEq);

            double yPP = gp;
            double yPG = gm;
            double yPK = -(gp + gm);
            double yGP = 0.0;
            double yGG = gg;
            double yGK = -gg;
            double yKP = -gp;
            double yKG = -(gm + gg);
            double yKK = gp + gm + gg;

            double rP = -ipEq;
            double rG = -igEq;
            double rK = ipEq + igEq;

            double m = Parameters.ParallelMultiplier;
            double cgk = m * Parameters.Cgk;
            if (cgk > 0.0)
            {
                _qGk.Value = cgk * vgk;
                _qGk.Derive();
                JacobianInfo cInfo = _qGk.GetContributions(cgk, vgk);
                double j = cInfo.Jacobian;
                yGG += j;
                yGK -= j;
                yKG -= j;
                yKK += j;
                rG -= cInfo.Rhs;
                rK += cInfo.Rhs;
                ig += _qGk.Derivative;
            }

            double cgp = m * Parameters.Cgp;
            if (cgp > 0.0)
            {
                _qGp.Value = cgp * vgp;
                _qGp.Derive();
                JacobianInfo cInfo = _qGp.GetContributions(cgp, vgp);
                double j = cInfo.Jacobian;
                yGG += j;
                yGP -= j;
                yPG -= j;
                yPP += j;
                rG -= cInfo.Rhs;
                rP += cInfo.Rhs;
                double iGp = _qGp.Derivative;
                ig += iGp;
                ip -= iGp;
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
            Ig = ig;
            Gm = gm;
            Gp = gp;
            Gg = gg;

            Elements.Add(
                yPP, yPG, yPK,
                yGP, yGG, yGK,
                yKP, yKG, yKK,
                rP,  rG,  rK);
        }
    }
}
