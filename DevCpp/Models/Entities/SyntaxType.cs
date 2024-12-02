using System;
using System.Drawing;
using System.Runtime.Serialization;

namespace DevCpp.Models.Entities {
    [DataContract(Namespace = "")]
    [Serializable()]
    public class SyntaxType {
        private SyntaxTypeEnum mType;
        private Color mForeground = Color.Black;
        private Color mBackground = Color.White;
        private bool mItalic;
        private bool mBold;
        private bool mUnderline;
        private bool mMarker;

        public SyntaxType(SyntaxTypeEnum type) {
            this.mType = type;
        }

        [DataMember()]
        public SyntaxTypeEnum Type {
            get {
                return mType;
            }
            private set {
                mType = value;
            }
        }

        [DataMember()]
        public string Foreground {
            get {
                return ColorTranslator.ToHtml(mForeground);
            }
            set {
                mForeground = ColorTranslator.FromHtml(value);
            }
        }

        [DataMember()]
        public string Background {
            get {
                return ColorTranslator.ToHtml(mBackground);
            }
            set {
                mBackground = ColorTranslator.FromHtml(value);
            }
        }

        [DataMember(Name = "Italic")]
        public bool IsItalic {
            get {
                return mItalic;
            }
            set {
                mItalic = value;
            }
        }

        [DataMember(Name = "Bold")]
        public bool IsBold {
            get {
                return mBold;
            }
            set {
                mBold = value;
            }
        }

        [DataMember(Name = "Underline")]
        public bool IsUnderline {
            get {
                return mUnderline;
            }
            set {
                mUnderline = value;
            }
        }

        public bool IsMarker {
            get {
                return mMarker;
            }
            set {
                mMarker = value;
            }
        }
    }
}
