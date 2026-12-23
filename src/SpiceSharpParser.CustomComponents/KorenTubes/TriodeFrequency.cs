using System.Numerics;
using SpiceSharp.Algebra;
using SpiceSharp.Attributes;
using SpiceSharp.Behaviors;
using SpiceSharp.Components;
using SpiceSharp.Simulations;

namespace SpiceSharpParser.CustomComponents.KorenTubes
{
    /// <summary>
    /// Small-signal AC frequency behavior for a <see cref="KorenTriode"/>.
    /// </summary>
    [GeneratedParameters]
    public partial class TriodeFrequency : TriodeBiasing,
        IFrequencyBehavior
    {
        private readonly ElementSet<Complex> _complexElements;
        private readonly IComplexSimulationState _complex;

        public TriodeFrequency(IComponentBindingContext context)
            : base(context)
        {
            _complex = context.GetState<IComplexSimulationState>();
            var complexVars = new KorenTriodeVariables<Complex>(_complex, context);
            _complexElements = new ElementSet<Complex>(
                _complex.Solver,
                complexVars.GetMatrixLocations(_complex.Map));
        }

        /// <inheritdoc />
        void IFrequencyBehavior.InitializeParameters()
        {
            double vpk = Variables.Plate.Value - Variables.Cathode.Value;
            double vgk = Variables.Grid.Value - Variables.Cathode.Value;

            KorenTubeMath.EvaluateTriode(
                vgk,
                vpk,
                Parameters,
                out double ip,
                out double ig,
                out double gm,
                out double gp,
                out double gg,
                out _,
                out _);

            Ip = ip;
            Ig = ig;
            Gm = gm;
            Gp = gp;
            Gg = gg;
        }

        /// <inheritdoc />
        void IFrequencyBehavior.Load()
        {
            double m = Parameters.ParallelMultiplier;
            Complex s = _complex.Laplace;

            Complex yGk = Gg + (s * (m * Parameters.Cgk));
            Complex yGp = s * (m * Parameters.Cgp);
            Complex yPk = Gp + (s * (m * Parameters.Cpk));
            Complex gm = Gm;

            _complexElements.Add(
                yPk + yGp,   gm - yGp,         -(yPk + gm),
                -yGp,        yGk + yGp,        -yGk,
                -yPk,        -(yGk + gm),      yPk + yGk + gm);
        }
    }
}
