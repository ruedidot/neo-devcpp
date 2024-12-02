using DevCpp.Editor;

namespace DevCpp.Tools.Macros {
    class DefaultDirectoryMacro : AbstractMacro {
        public DefaultDirectoryMacro()
            : base("DEFAULT", "Returns the Neo Dev-C++ default directory") {
        }

        public override string Evaluate(Project.Entities.DevProject project, TextEditor editor = null) {
            return Environment.Environment.WorkingDirectory;
        }
    }
}
