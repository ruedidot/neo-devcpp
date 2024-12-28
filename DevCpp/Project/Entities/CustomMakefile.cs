using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Project.Entities {

    [DataContract()]
    [Serializable()]
    public class CustomMakefile {
        public CustomMakefile() {

        }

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
        public string Filename {
            get {
                return mFilename;
            }
            set {
                mFilename = value;
            }
        }
        private string mFilename = "";

        [DataMember()]
        public List<Target> Targeta {
            get {
                return mTargeta;
            }
            set {
                mTargeta = value;
            }
        }
        private List<Target> mTargeta = new List<Target>();
    }
}
