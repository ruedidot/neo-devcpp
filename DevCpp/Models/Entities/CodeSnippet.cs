namespace DevCpp.Models.Entities {
    public class CodeSnippet {
        private string mMenu;
        private string mDescription;
        private int mSection;
        private string mCode;

        public CodeSnippet() {
        }

        public string MenuEntry {
            get {
                return mMenu;
            }
            set {
                mMenu = value;
            }
        }

        public string Description {
            get {
                return mDescription;
            }
            set {
                mDescription = value;
            }
        }

        public int Section {
            get {
                return mSection;
            }
            set {
                mSection = value;
            }
        }

        public string Code {
            get {
                return mCode;
            }
            set {
                mCode = value;
            }
        }
    }
}
