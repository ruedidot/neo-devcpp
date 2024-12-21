using System.Runtime.Serialization;
using System;

namespace DevCpp.Models.Entities {

    [DataContract(Namespace = "")]
    [Serializable()]
    public class CodeSnippet {
        private string mMenu;
        private string mDescription;
        private int mSection;
        private string mCode;

        public CodeSnippet() {
        }

        [DataMember()]
        public string MenuEntry {
            get {
                return mMenu;
            }
            set {
                mMenu = value;
            }
        }

        [DataMember()]
        public string Description {
            get {
                return mDescription;
            }
            set {
                mDescription = value;
            }
        }

        [DataMember()]
        public int Section {
            get {
                return mSection;
            }
            set {
                mSection = value;
            }
        }

        [DataMember()]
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
