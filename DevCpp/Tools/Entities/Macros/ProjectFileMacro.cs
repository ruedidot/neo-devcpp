using DevCpp.Editor;
using DevCpp.Project.Entities;

namespace DevCpp.Tools.Macros {
    class ProjectFileMacro : AbstractMacro {
        public ProjectFileMacro()
            : base("PROJECTFILE", "Returns the current filename of the current project") {
        }

        public override string Evaluate(DevProject project, TextEditor editor = null) {
            return (project == null ? null : project.FileName);
        }
    }
}
