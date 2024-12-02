using DevCpp.Editor;
using DevCpp.Project.Entities;

namespace DevCpp.Tools.Macros {
    class WordXYMacro : AbstractMacro {
        public WordXYMacro()
            : base("WORDXY", "Returns the word at the cursor at the active editor") {
        }

        public override string Evaluate(DevProject project, TextEditor editor = null) {
            return editor?.GetWordFromCursor();
        }
    }
}
