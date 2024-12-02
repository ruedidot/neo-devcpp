using DevCpp.Editor;
using DevCpp.Release;

namespace DevCpp.Tools.Macros {
    class DevCppVersionMacro : AbstractMacro {
        public DevCppVersionMacro()
            : base("DEVCPPVERSION", "Returns the Neo Dev-C++ version") {
        }

        public override string Evaluate(Project.Entities.DevProject project, TextEditor editor = null) {
            return BuildConfig.Version.VersionAsString();
        }
    }
}
