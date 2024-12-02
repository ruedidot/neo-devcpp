using System.Text;

namespace DevCpp.Models.Entities {
    public class FindInFilesMatch {

        private int mLine;
        private int mColumn;
        private int mPosition;
        private string mFilename;
        private string mText;

        public FindInFilesMatch() {
        }

        public int Line {
            get {
                return mLine;
            }
            set {
                mLine = value;
            }
        }

        public int Column {
            get {
                return mColumn;
            }
            set {
                mColumn = value;
            }
        }

        public int Position {
            get {
                return mPosition;
			}
            set {
                mPosition = value;
			}
		}

        public string Filename {
            get {
                return System.IO.Path.GetFileName(mFilename);
            }
            set {
                mFilename = value;
            }
        }

        public string Text {
            get {
                return mText;
            }
            set {
                mText = value;
            }
        }

        public string Location {
            get {
                return Filename + "(" + Line + "):";
            }
        }

        public string Path {
            get {
                return System.IO.Path.GetDirectoryName(mFilename);
            }
        }

        public string FullPath {
            get {
                return mFilename;
            }
        }

        public override string ToString() {
            return new StringBuilder().AppendFormat("{0} {1} {2}", Line, Filename, Text).ToString();
        }
    }
}
