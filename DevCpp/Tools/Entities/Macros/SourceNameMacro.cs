using DevCpp.Editor;
using DevCpp.Project.Entities;

namespace DevCpp.Tools.Macros {
    class SourceNameMacro : AbstractMacro {
        public SourceNameMacro()
            : base("SOURCENAME", "Returns the filename of the current source file") {
        }

        public override string Evaluate(DevProject project, TextEditor editor = null) {
            return editor?.Unit.Filename;
        }
    }
}
