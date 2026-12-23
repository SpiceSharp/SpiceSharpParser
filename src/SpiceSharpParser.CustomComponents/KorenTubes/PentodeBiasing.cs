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
    /// DC biasing behavior for a <see cref="KorenPentode"/>.
    /// </summary>
    [GeneratedParameters]
    public partial class PentodeBiasing : Behavior,
        IBiasingBehavior,
        IParameterized<KorenPentodeParameters>
    {
        protected readonly ElementSet<double> Elements;

        public PentodeBiasing(IComponentBindingContext context)
            : base(context)
        {
            context.ThrowIfNull(nameof(context));
            context.Nodes.CheckNodes(KorenPentode.PinCount);

            Parameters = context.GetParameterSet<KorenPentodeParameters>();
            var state = context.GetState<IBiasingSimulationState>();
            Variables = new KorenPentodeVariables<double>(state, context);
            Elements = new ElementSet<double>(
                state.Solver,
                Variables.GetMatrixLocations(state.Map),
                Variables.GetRhsIndices(state.Map));
        }

        /// <inheritdoc />
        public KorenPentodeParameters Parameters { get; }

        protected KorenPentodeVariables<double> Variables { get; }

        [ParameterName("vpk"), ParameterInfo("Plate-to-cathode voltage", Units = "V")]
        public double Vpk => Variables.Plate.Value - Variables.Cathode.Value;

        [ParameterName("vg2k"), ParameterInfo("Screen-grid-to-cathode voltage", Units = "V")]
        public double Vg2k => Variables.ScreenGrid.Value - Variables.Cathode.Value;

        [ParameterName("vg1k"), ParameterName("vgk"), ParameterInfo("Control-grid-to-cathode voltage", Units = "V")]
        public double Vg1k => Variables.ControlGrid.Value - Variables.Cathode.Value;

        [ParameterName("ip"), ParameterName("ia"), ParameterInfo("Plate current", Units = "A")]
        public double Ip { get; protected set; }

        [ParameterName("ig2"), ParameterInfo("Screen-grid current", Units = "A")]
        public double Ig2 { get; protected set; }

        [ParameterName("ig1"), ParameterName("ig"), ParameterInfo("Control-grid current", Units = "A")]
        public double Ig1 { get; protected set; }

        [ParameterName("ik"), ParameterInfo("Cathode current", Units = "A")]
        public double Ik => -(Ip + Ig2 + Ig1);

        [ParameterName("gm"), ParameterInfo("Control-grid-to-plate transconductance", Units = "S")]
        public double Gm { get; protected set; }

        [ParameterName("gpg2"), ParameterInfo("Screen-grid-to-plate transconductance", Units = "S")]
        public double Gpg2 { get; protected set; }

        [ParameterName("gp"), ParameterInfo("Plate conductance", Units = "S")]
        public double Gp { get; protected set; }

        [ParameterName("g2m"), ParameterInfo("Control-grid-to-screen transconductance", Units = "S")]
        public double G2m { get; protected set; }

        [ParameterName("gg2"), ParameterInfo("Screen-grid conductance", Units = "S")]
        public double Gg2 { get; protected set; }

        [ParameterName("gg1"), ParameterInfo("Control-grid conductance", Units = "S")]
        public double Gg1 { get; protected set; }

        [ParameterName("p"), ParameterInfo("Instantaneous power dissipation", Units = "W")]
        public double Power => (Vpk * Ip) + (Vg2k * Ig2) + (Vg1k * Ig1);

        /// <inheritdoc />
        void IBiasingBehavior.Load()
        {
            Load();
        }

        protected virtual void Load()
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
                out double ipEq,
                out double ig2Eq,
                out double ig1Eq);

            Ip = ip;
            Ig2 = ig2;
            Ig1 = ig1;
            Gm = gm;
            Gpg2 = gpg2;
            Gp = gp;
            G2m = g2m;
            Gg2 = gg2;
            Gg1 = gg1;

            double sumP = gp + gpg2 + gm;
            double sumG2 = gg2 + g2m;

            Elements.Add(
                gp,    gpg2,          gm,                 -sumP,
                0.0,   gg2,           g2m,                -sumG2,
                0.0,   0.0,           gg1,                -gg1,
                -gp,   -(gpg2 + gg2), -(gm + g2m + gg1),  sumP + sumG2 + gg1,
                -ipEq, -ig2Eq,        -ig1Eq,             ipEq + ig2Eq + ig1Eq);
        }
    }
}
