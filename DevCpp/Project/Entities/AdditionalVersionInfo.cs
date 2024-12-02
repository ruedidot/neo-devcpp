using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace DevCpp.Project.Entities {
    [DataContract(Namespace = "")]
    [Serializable()]
    public class AdditionalVersionInfo {
        private string mFileDescription = "Developed using Neo Dev-C++ IDE";
        private string mFileVersion = "0.1.1.1";
        private string mProductName;
        private string mProductVersion = "0.1";
        private string mFilename;
        private string mInternalName;
        private string mCompany;
        private string mCopyright;
        private string mTrademarks;

        public AdditionalVersionInfo() {
        }

        [DataMember(EmitDefaultValue = false)]
        [DisplayName("File Description")]
        [Category("Parameters")]
        public string FileDescription {
            get {
                return mFileDescription;
            }
            set {
                mFileDescription = value;
            }
        }

        [DataMember(EmitDefaultValue = false)]
        [DisplayName("File Version")]
        [Category("Parameters")]
        public string FileVersion {
            get {
                return mFileVersion;
            }
            set {
                mFileVersion = value;
            }
        }

        [DataMember(EmitDefaultValue = false)]
        [DisplayName("Product Name")]
        [Category("Parameters")]
        public string ProductName {
            get {
                return mProductName;
            }
            set {
                mProductName = value;
            }
        }

        [DataMember(EmitDefaultValue = false)]
        [DisplayName("Product Version")]
        [Category("Parameters")]
        public string ProductVersion {
            get {
                return mProductVersion;
            }
            set {
                mProductVersion = value;
            }
        }

        [DataMember(EmitDefaultValue = false)]
        [DisplayName("Original Filename")]
        [Category("Parameters")]
        public string Filename {
            get {
                return mFilename;
            }
            set {
                mFilename = value;
            }
        }

        [DataMember(EmitDefaultValue = false)]
        [DisplayName("Internal Name")]
        [Category("Parameters")]
        public string InternalName {
            get {
                return mInternalName;
            }
            set {
                mInternalName = value;
            }
        }

        [DataMember(EmitDefaultValue = false)]
        [DisplayName("Company Name")]
        [Category("Parameters")]
        public string CompanyName {
            get {
                return mCompany;
            }
            set {
                mCompany = value;
            }
        }

        [DataMember(EmitDefaultValue = false)]
        [DisplayName("Legal Copyright")]
        [Category("Parameters")]
        public string Copyright {
            get {
                return mCopyright;
            }
            set {
                mCopyright = value;
            }
        }

        [DataMember(EmitDefaultValue = false)]
        [DisplayName("Legal Trademarks")]
        [Category("Parameters")]
        public string Trademarks {
            get {
                return mTrademarks;
            }
            set {
                mTrademarks = value;
            }
        }
    }
}
