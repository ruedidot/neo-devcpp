using System;
using System.Runtime.Serialization;

namespace DevCpp.Utils {
    [DataContract(Namespace = "")]
    [Serializable()]
    public class FileAssociation {
        private string _file;
        private string _extension; // such as .c, .cpp
        private bool _registered;
        private int _index;

        [DataMember()]
        public string File {
            get {
                return _file;
            }
            set {
                _file = value;
            }
        }

        [DataMember()]
        public string Extension {
            get {
                return _extension;
            }
            set {
                _extension = value;
            }
        }

        [DataMember()]
        public bool IsRegistered {
            get {
                return _registered;
            }
            set {
                _registered = value;
            }
        }

        public int IconIndex {
            get {
                return _index;
            }
            set {
                _index = value;
            }
        }

        public string Description {
            get {
                return _file + " (*" + _extension + ")";
            }
        }
    }
}
