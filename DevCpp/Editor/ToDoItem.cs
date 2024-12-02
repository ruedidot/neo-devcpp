using System;

namespace DevCpp.Editor {

    public class ToDoItem {

        public ToDoItem() {
        }

        public string Description {
            get {
                return mDescription;
            }
            set {
                mDescription = value;
            }
        }
        private string mDescription;

        public string Username {
            get {
                return mUsername;
            }
            set {
                mUsername = value;
            }
        }
        private string mUsername;

        public int Priority {
            get {
                return mPriority;
            }
            set {
                mPriority = value;
            }
        }
        private int mPriority;

        public string Filename {
            get {
                return mFilename;
            }
            set {
                mFilename = value;
            }
        }
        private string mFilename;

        public int Position {
            get {
                return mPosition;
            }
            set {
                mPosition = value;
            }
        }
        private int mPosition;

        public override string ToString() {
            string todo = String.Format("/* TODO ({0}#{1}#): {2} */", mUsername, mPriority, mDescription);
            return todo;
        }
    }
}
