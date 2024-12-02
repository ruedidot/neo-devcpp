using DevCpp.Project.Entities;

namespace DevCpp.Tools.Macros {
    abstract class AbstractMacro {
        private string mName;
        private string mDescription;

        public abstract string Evaluate(DevProject project, Editor.TextEditor editor = null);

        protected AbstractMacro(string name, string description) {
            mName = name;
            mDescription = description;
        }

        public string Name {
            get {
                return mName;
            }
        }

        public string Description {
            get {
                return mDescription;
            }
        }
    }
}
