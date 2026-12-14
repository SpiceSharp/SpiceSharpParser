using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SpiceSharpParser.Models.Netlist.Spice.Objects;

namespace SpiceSharpParser.Common.Processors
{
    // .LIB expansion happens after .INCLUDE has spliced the containing file into
    // its parent, so each directive needs to retain its own ancestry.
    internal sealed class DependencyChain
    {
        private static readonly StringComparison PathComparison = Path.DirectorySeparatorChar == '\\'
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;

        private readonly DependencyChain _parent;
        private readonly string _path;
        private readonly string _section;

        // Root directives resolve relative to the configured working directory.
        public DependencyChain(string path)
        {
            _path = Path.GetFullPath(path);
        }

        public DependencyChain(Control directive, string path, string section = null)
            : this(path)
        {
            _parent = directive.SourceChain;
            _section = section;
            Directory = Path.GetDirectoryName(path);
        }

        public string Directory { get; }

        public bool IsCircular => Ancestors().Any(ancestor =>
            string.Equals(ancestor._path, _path, PathComparison)
            && string.Equals(ancestor._section, _section, StringComparison.OrdinalIgnoreCase));

        public void AttachTo(Statements statements)
        {
            foreach (var statement in statements)
            {
                if (statement is Control control
                    && (control.Name.Equals("include", StringComparison.OrdinalIgnoreCase)
                        || control.Name.Equals("inc", StringComparison.OrdinalIgnoreCase)
                        || control.Name.Equals("lib", StringComparison.OrdinalIgnoreCase)))
                {
                    control.SourceChain = this;
                }
                else if (statement is SubCircuit subCircuit)
                {
                    AttachTo(subCircuit.Statements);
                }
            }
        }

        public override string ToString()
        {
            var chain = Ancestors().Reverse().Concat(new[] { this });
            return string.Join(" -> ", chain.Select(item =>
                item._section == null ? item._path : $"{item._path} [{item._section}]"));
        }

        private IEnumerable<DependencyChain> Ancestors()
        {
            for (var ancestor = _parent; ancestor != null; ancestor = ancestor._parent)
            {
                yield return ancestor;
            }
        }
    }
}
