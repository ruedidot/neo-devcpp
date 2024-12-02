using System;
using System.Runtime.Serialization;

namespace DevCpp.Build.Entities {
    [DataContract(Namespace = "")]
    [Serializable()]
    public class File {
        private string mName;

        [DataMember()]
        public string Name {
            get {
                return mName;
            }
            set {
                mName = value;
            }
        }
    }
}
