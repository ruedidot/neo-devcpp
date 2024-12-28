using DevCpp.Editor;
using DevCpp.Project.Entities;

namespace DevCpp.Tools.Macros {
    class ExecutableNameMacro : AbstractMacro {
        public ExecutableNameMacro()
            : base("EXENAME", "Returns the compiled filename.") {
        }

        public override string Evaluate(DevProject project, TextEditor editor = null) {
            return (project == null ?
                null : project.OverwriteOutput.Overwrite ?
                    project.OverwriteOutput.Output :
                    project.Output);
        }
    }
}
