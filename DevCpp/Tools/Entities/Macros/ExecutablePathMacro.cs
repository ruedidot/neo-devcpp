using DevCpp.Editor;
using DevCpp.Project.Entities;

namespace DevCpp.Tools.Macros {
    class ExecutionPathMacro : AbstractMacro {
        public ExecutionPathMacro()
            : base("EXECPATH", "Returns Neo Dev-C++ working directory.") {
        }

        public override string Evaluate(DevProject project, TextEditor editor = null) {
            return Environment.Environment.ApplicationDirectory;
        }
    }
}
