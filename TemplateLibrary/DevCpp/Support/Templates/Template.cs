using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace DevCpp.Support.Templates {

    [DataContract]
    public class Template {
        private string mCategory;
        private string mName;
        private string mDescription;
        private byte[] mIcon;
        private string mProjectType;
        private bool mIsCpp;
        private string mCppCompilerParameters;
        private string mCompilerParameters;
        private string mLinkerParameters;
        private Dictionary<string, byte[]> mFiles;

        [DataMember]
        public string Category {
            get {
                return mCategory;
            }
            set {
                mCategory = value;
            }

        }

        [DataMember]
        public string Name {
            get {
                return mName;
            }

            set {
                mName = value;
            }
        }

        [DataMember]
        public string Description {
            get {
                return mDescription;
            }
            set {
                mDescription = value;
            }
        }

        [DataMember]
        public string ProjectType {
            get {
                return mProjectType;
            }
            set {
                mProjectType = value;
            }
        }

        [DataMember()]
        public bool IsCpp {
            get {
                return mIsCpp;
            }
            set {
                mIsCpp = value;
            }
        }

        [DataMember]
        public byte[] Icon {
            get {
                return mIcon;
            }
            set {
                mIcon = value;
            }
        }

        public Icon ImageIcon {
            get {
                using (var ms = new MemoryStream(mIcon)) {
                    return new Icon(ms);
                }
            }
        }

        [DataMember]
        public string CCompilerParameters {
            get {
                return mCompilerParameters;
            }
            set {
                mCompilerParameters = value;
            }
        }

        [DataMember()]
        public string CppCompilerParameters {
            get {
                return mCppCompilerParameters;
            }
            set {
                mCppCompilerParameters = value;
            }
        }

        [DataMember]
        public string LinkerParameters {
            get {
                return mLinkerParameters;
            }
            set {
                mLinkerParameters = value;
            }
        }

        [DataMember]
        public Dictionary<string, byte[]> Files {
            get {
                return mFiles;
            }
            set {
                mFiles = value;
            }
        }
    }
}
