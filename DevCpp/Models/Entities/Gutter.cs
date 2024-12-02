using System;
using System.Runtime.Serialization;

namespace DevCpp.Models.Entities {
    [DataContract(Namespace = "")]
    [Serializable()]
    public class Gutter {
        private bool mVisible = true;
        private bool mShowLineNumbers = true;
        private string mFontFamily = "Courier New";
        private bool mCodeFolding = true;
        private float mFontSize = 8;

        [DataMember()]
        public bool Visible {
            get {
                return mVisible;
            }
            set {
                mVisible = value;
            }
        }

        [DataMember()]
        public bool ShowLineNumbers {
            get {
                return mShowLineNumbers;
            }
            set {
                mShowLineNumbers = value;
            }
        }

        [DataMember()]
        public bool ShowCodeFolding {
            get {
                return mCodeFolding;
            }
            set {
                mCodeFolding = value;
            }
        }

        [OnDeserialized()]
        private void OnDeserialized(StreamingContext context) {
            if (String.IsNullOrWhiteSpace(mFontFamily)) {
                mFontFamily = "Courier New";
                mFontSize = 8;
            }
        }
    }
}
