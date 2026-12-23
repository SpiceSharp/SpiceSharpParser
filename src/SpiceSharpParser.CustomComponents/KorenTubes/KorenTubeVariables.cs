using SpiceSharp;
using SpiceSharp.Algebra;
using SpiceSharp.Components;
using SpiceSharp.Simulations;

namespace SpiceSharpParser.CustomComponents.KorenTubes
{
    /// <summary>
    /// Nodal variables and dense 3x3 MNA matrix/RHS index mappings for a <see cref="KorenTriode"/>.
    /// </summary>
    /// <typeparam name="T">The solver scalar type.</typeparam>
    public readonly struct KorenTriodeVariables<T>
    {
        public readonly IVariable<T> Plate;
        public readonly IVariable<T> Grid;
        public readonly IVariable<T> Cathode;

        public KorenTriodeVariables(IVariableFactory<IVariable<T>> factory, IComponentBindingContext context)
        {
            context.Nodes.CheckNodes(KorenTriode.PinCount);
            Plate = factory.GetSharedVariable(context.Nodes[0]);
            Grid = factory.GetSharedVariable(context.Nodes[1]);
            Cathode = factory.GetSharedVariable(context.Nodes[2]);
        }

        public MatrixLocation[] GetMatrixLocations(IVariableMap map)
        {
            int p = map[Plate];
            int g = map[Grid];
            int k = map[Cathode];

            return new[]
            {
                new MatrixLocation(p, p), new MatrixLocation(p, g), new MatrixLocation(p, k),
                new MatrixLocation(g, p), new MatrixLocation(g, g), new MatrixLocation(g, k),
                new MatrixLocation(k, p), new MatrixLocation(k, g), new MatrixLocation(k, k),
            };
        }

        public int[] GetRhsIndices(IVariableMap map)
        {
            return new[] { map[Plate], map[Grid], map[Cathode] };
        }
    }

    /// <summary>
    /// Nodal variables and dense 4x4 MNA matrix/RHS index mappings for a <see cref="KorenPentode"/>.
    /// </summary>
    /// <typeparam name="T">The solver scalar type.</typeparam>
    public readonly struct KorenPentodeVariables<T>
    {
        public readonly IVariable<T> Plate;
        public readonly IVariable<T> ScreenGrid;
        public readonly IVariable<T> ControlGrid;
        public readonly IVariable<T> Cathode;

        public KorenPentodeVariables(IVariableFactory<IVariable<T>> factory, IComponentBindingContext context)
        {
            context.Nodes.CheckNodes(KorenPentode.PinCount);
            Plate = factory.GetSharedVariable(context.Nodes[0]);
            ScreenGrid = factory.GetSharedVariable(context.Nodes[1]);
            ControlGrid = factory.GetSharedVariable(context.Nodes[2]);
            Cathode = factory.GetSharedVariable(context.Nodes[3]);
        }

        public MatrixLocation[] GetMatrixLocations(IVariableMap map)
        {
            int p = map[Plate];
            int g2 = map[ScreenGrid];
            int g1 = map[ControlGrid];
            int k = map[Cathode];

            return new[]
            {
                new MatrixLocation(p, p),  new MatrixLocation(p, g2),  new MatrixLocation(p, g1),  new MatrixLocation(p, k),
                new MatrixLocation(g2, p), new MatrixLocation(g2, g2), new MatrixLocation(g2, g1), new MatrixLocation(g2, k),
                new MatrixLocation(g1, p), new MatrixLocation(g1, g2), new MatrixLocation(g1, g1), new MatrixLocation(g1, k),
                new MatrixLocation(k, p),  new MatrixLocation(k, g2),  new MatrixLocation(k, g1),  new MatrixLocation(k, k),
            };
        }

        public int[] GetRhsIndices(IVariableMap map)
        {
            return new[] { map[Plate], map[ScreenGrid], map[ControlGrid], map[Cathode] };
        }
    }
}
