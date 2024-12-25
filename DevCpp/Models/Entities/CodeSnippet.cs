using System.Runtime.Serialization;
using System;

namespace DevCpp.Models.Entities {

    [DataContract(Namespace = "")]
    [Serializable()]
    public class CodeSnippet {

        public CodeSnippet() {
        }

        public bool ReadOnly {
            get {
                return mReadOnly;
            }
            set {
                mReadOnly = value;
            }
        }
        private bool mReadOnly;

        [DataMember()]
        public string MenuEntry {
            get {
                return mMenu;
            }
            set {
                mMenu = value;
            }
        }
        private string mMenu;

        [DataMember()]
        public string Description {
            get {
                return mDescription;
            }
            set {
                mDescription = value;
            }
        }
        private string mDescription;

        [DataMember()]
        public int Section {
            get {
                return mSection;
            }
            set {
                mSection = value;
            }
        }
        private int mSection;

        [DataMember()]
        public string Code {
            get {
                return mCode;
            }
            set {
                mCode = value;
            }
        }
        private string mCode;
    }
}
