using System;
using System.Runtime.Serialization;

namespace DevCpp.Tools.Entities {
    [DataContract(Namespace = "")]
    [Serializable()]
    public class ExternalTool {
        private string mName;
        private string mProgram;
        private string mWorkingDir;
        private string mParameters;

        public ExternalTool(string name) {
            mName = name;
        }

        [DataMember()]
        public string Name {
            get {
                return mName;
            }
            set {
                mName = value;
            }
        }

        [DataMember()]
        public string Program {
            get {
                return mProgram;
            }
            set {
                mProgram = value;
            }
        }

        [DataMember()]
        public string WorkingDir {
            get {
                return mWorkingDir;
            }
            set {
                mWorkingDir = value;
            }
        }

        [DataMember(EmitDefaultValue = false)]
        public string Parameters {
            get {
                return mParameters;
            }
            set {
                mParameters = value;
            }
        }
    }
}
