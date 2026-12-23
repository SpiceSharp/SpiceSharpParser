using SpiceSharp.Attributes;
using SpiceSharp.Behaviors;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.KorenTubes;

namespace SpiceSharpParser.CustomComponents
{
    /// <summary>
    /// Native C# Norman Koren vacuum triode component (pins: Plate, Grid, Cathode)
    /// with fused analytic Jacobian derivatives and built-in inter-electrode capacitances.
    /// </summary>
    [Pin(0, "P"), Pin(1, "G"), Pin(2, "K")]
    public class KorenTriode : Component<KorenTriodeParameters>
    {
        /// <summary>
        /// The pin count for a vacuum triode section.
        /// </summary>
        [ParameterName("pincount"), ParameterInfo("Number of pins")]
        public const int PinCount = 3;

        /// <summary>
        /// Initializes a new instance of the <see cref="KorenTriode"/> class.
        /// </summary>
        /// <param name="name">The component name.</param>
        public KorenTriode(string name)
            : base(name, PinCount)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="KorenTriode"/> class.
        /// </summary>
        /// <param name="name">The component name.</param>
        /// <param name="plate">The plate (anode) node.</param>
        /// <param name="grid">The control grid node.</param>
        /// <param name="cathode">The cathode node.</param>
        public KorenTriode(string name, string plate, string grid, string cathode)
            : this(name)
        {
            Connect(plate, grid, cathode);
        }

        /// <inheritdoc />
        public override void CreateBehaviors(ISimulation simulation)
        {
            var behaviors = new BehaviorContainer(Name);
            var context = new ComponentBindingContext(this, simulation, behaviors);

            if (simulation is IFrequencySimulation || simulation.UsesBehaviors<IFrequencyBehavior>())
            {
                behaviors.Add(new TriodeFrequency(context));
            }
            else if (simulation.UsesBehaviors<ITimeBehavior>())
            {
                behaviors.Add(new TriodeTime(context));
            }
            else if (simulation.UsesBehaviors<IBiasingBehavior>())
            {
                behaviors.Add(new TriodeBiasing(context));
            }

            simulation.EntityBehaviors.Add(behaviors);
        }
    }
}
