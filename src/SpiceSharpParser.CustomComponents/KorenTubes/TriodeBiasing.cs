using SpiceSharp;
using SpiceSharp.Algebra;
using SpiceSharp.Attributes;
using SpiceSharp.Behaviors;
using SpiceSharp.Components;
using SpiceSharp.ParameterSets;
using SpiceSharp.Simulations;

namespace SpiceSharpParser.CustomComponents.KorenTubes
{
    /// <summary>
    /// DC biasing behavior for a <see cref="KorenTriode"/>.
    /// </summary>
    [GeneratedParameters]
    public partial class TriodeBiasing : Behavior,
        IBiasingBehavior,
        IParameterized<KorenTriodeParameters>
    {
        protected readonly ElementSet<double> Elements;

        public TriodeBiasing(IComponentBindingContext context)
            : base(context)
        {
            context.ThrowIfNull(nameof(context));
            context.Nodes.CheckNodes(KorenTriode.PinCount);

            Parameters = context.GetParameterSet<KorenTriodeParameters>();
            var state = context.GetState<IBiasingSimulationState>();
            Variables = new KorenTriodeVariables<double>(state, context);
            Elements = new ElementSet<double>(
                state.Solver,
                Variables.GetMatrixLocations(state.Map),
                Variables.GetRhsIndices(state.Map));
        }

        /// <inheritdoc />
        public KorenTriodeParameters Parameters { get; }

        protected KorenTriodeVariables<double> Variables { get; }

        [ParameterName("vpk"), ParameterInfo("Plate-to-cathode voltage", Units = "V")]
        public double Vpk => Variables.Plate.Value - Variables.Cathode.Value;

        [ParameterName("vgk"), ParameterInfo("Grid-to-cathode voltage", Units = "V")]
        public double Vgk => Variables.Grid.Value - Variables.Cathode.Value;

        [ParameterName("ip"), ParameterName("ia"), ParameterInfo("Plate current", Units = "A")]
        public double Ip { get; protected set; }

        [ParameterName("ig"), ParameterInfo("Grid current", Units = "A")]
        public double Ig { get; protected set; }

        [ParameterName("ik"), ParameterInfo("Cathode current", Units = "A")]
        public double Ik => -(Ip + Ig);

        [ParameterName("gm"), ParameterInfo("Transconductance", Units = "S")]
        public double Gm { get; protected set; }

        [ParameterName("gp"), ParameterInfo("Plate conductance", Units = "S")]
        public double Gp { get; protected set; }

        [ParameterName("gg"), ParameterInfo("Grid conductance", Units = "S")]
        public double Gg { get; protected set; }

        [ParameterName("p"), ParameterInfo("Instantaneous power dissipation", Units = "W")]
        public double Power => (Vpk * Ip) + (Vgk * Ig);

        /// <inheritdoc />
        void IBiasingBehavior.Load()
        {
            Load();
        }

        protected virtual void Load()
        {
            double vp = Variables.Plate.Value;
            double vg = Variables.Grid.Value;
            double vk = Variables.Cathode.Value;
            double vpk = vp - vk;
            double vgk = vg - vk;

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

            Ip = ip;
            Ig = ig;
            Gm = gm;
            Gp = gp;
            Gg = gg;

            Elements.Add(
                gp,          gm,           -(gp + gm),
                0.0,         gg,           -gg,
                -gp,         -(gm + gg),   gp + gm + gg,
                -ipEq,       -igEq,        ipEq + igEq);
        }
    }
}
