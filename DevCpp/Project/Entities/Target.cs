using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Project.Entities {

    [DataContract(Namespace = "")]
    [Serializable()]
    public class Target {
        public Target() { }

        public TargetTypeEnum Type {
            get {
                return mType;
            }
            set {
                mType = value;
            }
        }
        private TargetTypeEnum mType;
    }
}
