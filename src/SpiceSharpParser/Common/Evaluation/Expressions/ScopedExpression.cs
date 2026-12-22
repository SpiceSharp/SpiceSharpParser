using System;

namespace SpiceSharpParser.Common.Evaluation.Expressions
{
    /// <summary>
    /// An expression whose parameter references are evaluated in an ancestor
    /// evaluation context rather than the context that declares the parameter.
    /// </summary>
    public class ScopedExpression : Expression
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ScopedExpression"/> class.
        /// </summary>
        /// <param name="expression">The parameter expression text.</param>
        /// <param name="parentDepth">How many parent scopes upward to evaluate the expression.</param>
        public ScopedExpression(string expression, int parentDepth = 1)
            : base(expression)
        {
            if (parentDepth < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(parentDepth), "Parent depth must be at least 1.");
            }

            ParentDepth = parentDepth;
        }

        /// <summary>
        /// Gets the number of parent links to traverse when resolving this expression.
        /// </summary>
        public int ParentDepth { get; }

        /// <inheritdoc/>
        public override bool CanProvideValueDirectly => false;

        /// <inheritdoc/>
        public override Expression Clone()
        {
            return new ScopedExpression(ValueExpression, ParentDepth);
        }

        /// <summary>
        /// Creates a copy adjusted for a direct child context that inherits this parameter.
        /// </summary>
        /// <returns>A scoped expression pointing to the same ancestor from one level deeper.</returns>
        public ScopedExpression ForChild()
        {
            return new ScopedExpression(ValueExpression, ParentDepth + 1);
        }

        /// <inheritdoc/>
        public override double GetValue()
        {
            throw new NotImplementedException();
        }
    }
}
