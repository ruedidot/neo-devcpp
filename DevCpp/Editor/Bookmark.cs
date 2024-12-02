using System;
using System.Runtime.Serialization;

namespace DevCpp.Editor {

    [DataContract(Namespace = "")]
    [Serializable()]
    public class Bookmark {

        public Bookmark() {
        }

        public Bookmark(int number, int line) {
            mNumber = number;
            mLine = line;
        }
        

        [DataMember()]
        public int Number {
            get {
                return mNumber;
            }
            set {
                mNumber = value;
            }
        }
        private int mNumber = -1;

        [DataMember()]
        public bool Enabled {
            get {
                return mEnabled;
            }
            set {
                mEnabled = value;
            }
        }
        private bool mEnabled = false;

        [DataMember()]
        public int Line {
            get {
                return mLine;
            }
            set {
                mLine = value;
            }
        }
        private int mLine = -1;

        public override bool Equals(object obj) {
			return obj is Bookmark bookmark &&
				   mLine == bookmark.mLine &&
				   mNumber == bookmark.mNumber;
		}

		public override int GetHashCode() {
			int hashCode = 546833051;
			hashCode = hashCode * -1521134295 + mLine.GetHashCode();
			hashCode = hashCode * -1521134295 + mNumber.GetHashCode();
			return hashCode;
		}
	}
}
