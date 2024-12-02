using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DevCpp.Project.Entities {
    public class ToDoItem {
        private int mPriority;
        private string mDescription;
        private string mFilename;
        private string mUsername;

        public int Priority {
            get {
                return mPriority;
            }
            set {
                mPriority = value;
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

        public string Filename {
            get {
                return mFilename;
            }
            set {
                mFilename = value;
            }
        }

        public string Username {
            get {
                return mUsername;
            }
            set {
                mUsername = value;
            }
        }
    }
}
