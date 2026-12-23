using SpiceSharp.Attributes;
using SpiceSharp.Behaviors;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.KorenTubes;

namespace SpiceSharpParser.CustomComponents
{
    /// <summary>
    /// Native C# Norman Koren vacuum pentode / beam-tetrode component
    /// (pins: Plate, ScreenGrid, ControlGrid, Cathode) with fused analytic Jacobian
    /// derivatives and built-in inter-electrode capacitances.
    /// </summary>
    [Pin(0, "P"), Pin(1, "G2"), Pin(2, "G1"), Pin(3, "K")]
    public class KorenPentode : Component<KorenPentodeParameters>
    {
        /// <summary>
        /// The pin count for a vacuum pentode or beam-tetrode section.
        /// </summary>
        [ParameterName("pincount"), ParameterInfo("Number of pins")]
        public const int PinCount = 4;

        /// <summary>
        /// Initializes a new instance of the <see cref="KorenPentode"/> class.
        /// </summary>
        /// <param name="name">The component name.</param>
        public KorenPentode(string name)
            : base(name, PinCount)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="KorenPentode"/> class.
        /// </summary>
        /// <param name="name">The component name.</param>
        /// <param name="plate">The plate (anode) node.</param>
        /// <param name="screenGrid">The screen grid (G2) node.</param>
        /// <param name="controlGrid">The control grid (G1) node.</param>
        /// <param name="cathode">The cathode node.</param>
        public KorenPentode(string name, string plate, string screenGrid, string controlGrid, string cathode)
            : this(name)
        {
            Connect(plate, screenGrid, controlGrid, cathode);
        }

        /// <inheritdoc />
        public override void CreateBehaviors(ISimulation simulation)
        {
            var behaviors = new BehaviorContainer(Name);
            var context = new ComponentBindingContext(this, simulation, behaviors);

            if (simulation is IFrequencySimulation || simulation.UsesBehaviors<IFrequencyBehavior>())
            {
                behaviors.Add(new PentodeFrequency(context));
            }
            else if (simulation.UsesBehaviors<ITimeBehavior>())
            {
                behaviors.Add(new PentodeTime(context));
            }
            else if (simulation.UsesBehaviors<IBiasingBehavior>())
            {
                behaviors.Add(new PentodeBiasing(context));
            }

            simulation.EntityBehaviors.Add(behaviors);
        }
    }
}
