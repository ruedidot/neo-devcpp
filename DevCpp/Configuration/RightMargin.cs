using System;
using System.Runtime.Serialization;

namespace DevCpp.Configuration {
    [DataContract(Namespace = "")]
    [Serializable()]
    public class RightMargin {
        private bool mVisible = false;
        private int mWidth = 80;
        private string mColor = "#000000";

        public RightMargin() {
        }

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
        public int Width {
            get {
                return mWidth;
            }
            set {
                mWidth = value;
            }
        }

        [DataMember()]
        public string Color {
            get {
                return mColor;
            }
            set {
                mColor = value;
            }
        }
    }
}
