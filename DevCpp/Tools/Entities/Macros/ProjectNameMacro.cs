using DevCpp.Editor;
using DevCpp.Project.Entities;

namespace DevCpp.Tools.Macros {
    class ProjectNameMacro : AbstractMacro {
        public ProjectNameMacro()
            : base("PROJECTNAME", "Returns the project \"name\"") {
        }

        public override string Evaluate(DevProject project, TextEditor editor = null) {
            return (project == null ? null : project.ProjectName);
        }
    }
}
