using DevCpp.Editor;
using DevCpp.Project.Entities;

namespace DevCpp.Tools.Macros {
    class ProjectPathMacro : AbstractMacro {
        public ProjectPathMacro() :
            base("PROJECTPATH", "Returns the path to the current project") {
        }

        public override string Evaluate(DevProject project, TextEditor editor = null) {
            return (project == null ? null : project.BaseDir + @"\");
        }
    }
}
