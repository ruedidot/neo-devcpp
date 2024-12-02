using System;
using System.IO;
using System.Runtime.Serialization;

namespace DevCpp.Project.Entities {
    [DataContract(Namespace = "")]
    [Serializable()]
    public class Folder {
        private string mName;

        public Folder(string name, string parent) : this(Path.Combine(parent, name)) {
        }

        public Folder(string name) {
            if (name.EndsWith(@"\")) // ends with '\' then remove it
            {
                name = name.Substring(0, name.Length - 1);
            }
            bool slash = name.EndsWith(@"\");
            if (slash == true) {
                mName = name.Substring(name.Length - 1);
            }
            else {
                mName = name;
            }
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

        public string DisplayName {
            get {
                return Path.GetFileName(mName);
            }
        }
    }
}
