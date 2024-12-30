using DevCpp.Build.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Project.Entities {

    [DataContract(Namespace = "")]
    [Serializable()]
    public class OverwriteOutput {

        [DataMember()]
        public bool Overwrite {
        
            get {
                return mOverwrite;
            }
            set {
                mOverwrite = value;
            }
        }
        private bool mOverwrite = false;

        [DataMember()]
        public string Output {
            get {
                return mOutput;
            }
            set {
                mOutput = value;
            }
        }
        private string mOutput = null;
    }
}
