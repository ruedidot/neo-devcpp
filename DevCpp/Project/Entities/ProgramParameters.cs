using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace DevCpp.Project.Entities {
    [DataContract(Namespace = "")]
    [Serializable()]
    public class ProgramParameters {
        private string mParameters;

        public ProgramParameters() {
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
