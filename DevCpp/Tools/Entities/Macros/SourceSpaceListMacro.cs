using DevCpp.Editor;
using DevCpp.Project.Entities;
using System.Text;

namespace DevCpp.Tools.Macros {
    class SourceSpaceListMacro : AbstractMacro {
        public SourceSpaceListMacro()
            : base("SOURCESPCLIST", "Returns a space separated list of source files from the current project") {
        }

        public override string Evaluate(Project.Entities.DevProject project, TextEditor editor = null) {
            if (project == null) {
                return null;
            }
            StringBuilder builder = new StringBuilder();
            foreach (Unit unit in project.UnitCollection) {
                builder.Append("\"");
                builder.Append(project.BaseDir);
                builder.Append(@"\" + unit.Filename);
                builder.Append("\"");
                builder.Append(" ");
            }
            return builder.ToString().Trim();
        }
    }
}
