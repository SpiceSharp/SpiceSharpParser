using SpiceSharpParser.Models.Netlist.Spice.Objects;
using System;
using System.Collections.Generic;

namespace SpiceSharpParser.ModelReaders.Netlist.Spice
{
    public class SpiceStatementsOrderer : ISpiceStatementsOrderer
    {
        protected List<string> TopControls { get; set; } = new List<string> { "st_r", "step_r", "param", "sparam", "func", "options", "distribution", "global" };

        protected List<string> ControlsAfterComponents { get; set; } = new List<string> { "plot", "print", "save", "wave", "meas", "measure", "four" };

        protected List<string> Controls { get; set; } = new List<string> { "temp", "step", "st", "nodeset", "ic", "mc", "op", "ac", "tran", "dc", "noise" };

        /// <summary>
        /// Orders statements for reading.
        /// </summary>
        /// <param name="statements">Statement to order.</param>
        /// <returns>
        /// Ordered statements.
        /// </returns>
        public IEnumerable<Statement> Order(Statements statements)
        {
            if (statements == null)
            {
                throw new ArgumentNullException(nameof(statements));
            }

            return statements.OrderBy(GetOrder);
        }

        protected virtual int GetOrder(Statement statement)
        {
            if (statement is null)
            {
                throw new ArgumentNullException(nameof(statement));
            }

            if (statement is SubCircuit)
            {
                return 1000;
            }

            if (statement is Model)
            {
                return 2000;
            }

            if (statement is Component)
            {
                // A-devices expand into generated entities. Read ordinary components first so
                // the expansion can choose names against the complete set of user entities.
                if (statement is Component component
                    && component.Name.StartsWith("A", StringComparison.OrdinalIgnoreCase))
                {
                    return 3100;
                }

                return 3000;
            }

            if (statement is Control c)
            {
                var name = c.Name.ToLower();

                if (ControlsAfterComponents.Contains(name))
                {
                    return 4000;
                }

                if (TopControls.Contains(name))
                {
                    return TopControls.IndexOf(name);
                }

                return 3500 + Controls.IndexOf(name);
            }

            return int.MaxValue;
        }
    }
}
