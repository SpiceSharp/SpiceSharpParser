namespace SpiceSharpParser.Lexers.Netlist.Spice
{
    /// <summary>
    /// <see cref="SpiceLexer"/> state.
    /// </summary>
    public class SpiceLexerState : LexerState
    {
        /// <summary>
        /// Gets or sets a value indicating whether lexer in "comment" lexing state.
        /// </summary>
        public bool InCommentBlock { get; set; }

        /// <summary>
        /// Gets or sets the assignment name before the last equal token.
        /// </summary>
        public string AssignmentNameBeforeEqual { get; set; }

        internal override LexerState CreateSnapshot()
        {
            var snapshot = new SpiceLexerState();
            snapshot.CopyFrom(this);
            return snapshot;
        }

        internal override void CopyFrom(LexerState other)
        {
            base.CopyFrom(other);
            if (other is SpiceLexerState spiceOther)
            {
                InCommentBlock = spiceOther.InCommentBlock;
                AssignmentNameBeforeEqual = spiceOther.AssignmentNameBeforeEqual;
            }
        }
    }
}
