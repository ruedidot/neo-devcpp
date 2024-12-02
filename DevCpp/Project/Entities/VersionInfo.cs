using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace DevCpp.Project.Entities {
    [DataContract(Namespace = "")]
    [Serializable()]
    public class VersionInfo {
        private int mMajor = 0;
        private int mMinor = 1;
        private int mRelease = 1;
        private int mBuild = 1;
        private bool mAutoIncrement;
        private string mLanguage = "";
        private AdditionalVersionInfo mAdditionalInfo = new AdditionalVersionInfo();

        public VersionInfo() {
        }

        [DataMember()]
        public bool AutoIncrement {
            get {
                return mAutoIncrement;
            }
            set {
                mAutoIncrement = value;
            }
        }

        [DataMember()]
        public int Major {
            get {
                return mMajor;
            }
            set {
                mMajor = value;
            }
        }

        [DataMember()]
        public int Minor {
            get {
                return mMinor;
            }
            set {
                mMinor = value;
            }
        }

        [DataMember()]
        public int Release {
            get {
                return mRelease;
            }
            set {
                mRelease = value;
            }
        }

        [DataMember()]
        public int Build {
            get {
                return mBuild;
            }
            set {
                mBuild = value;
            }
        }

        [DataMember(EmitDefaultValue = false)]
        public string Language { // language is stored as 'culture', like 'ar', 'en-US', and so on.
            get {
                return mLanguage;
            }
            set {
                mLanguage = value;
            }
        }

        public string LanguageAsHexadecimal {
            get {
                try {
                    CultureInfo ec = CultureInfo.GetCultures(CultureTypes.AllCultures & ~CultureTypes.NeutralCultures).FirstOrDefault(r => r.Name == mLanguage);
                    string hex = string.Format("0x{0:X4}", ec.LCID);
                    return hex;
                }
                catch {
                    return "0x0409";
                }
            }
        }

        public string CodePage {
            get {
                try {
                    CultureInfo ec = CultureInfo.GetCultures(CultureTypes.AllCultures & ~CultureTypes.NeutralCultures).FirstOrDefault(r => r.Name == mLanguage);
                    string s = ec.TextInfo.ANSICodePage.ToString();
                    return s;
                }
                catch {
                    return "1252";
                }
            }
        }

        public void IncrementBuildNumber() {
            mBuild++;
        }

        [DataMember(EmitDefaultValue = false)]
        public AdditionalVersionInfo AdditionalVersionInfo {
            get {
                return mAdditionalInfo;
            }
            set {
                mAdditionalInfo = value;
            }
        }

        [OnDeserializing()]
        private void OnDeserializing(StreamingContext context) {
            if (mAdditionalInfo == null) {
                mAdditionalInfo = new AdditionalVersionInfo();
            }
            if (mLanguage == null) {
                mLanguage = "";
            }
        }
    }
}
