using DevCpp.Build.Entities.Converters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.Serialization;

namespace DevCpp.Build.Entities {
    [DataContract(Namespace = "")]
    [Serializable()]
    public class CppCompilerOptions {
        private bool mNoAccessControlOption;
        private bool mNoStandardIncludesOption;
        private bool mNoGNUKeywordsOption;

        [BrowsableAttribute(true)]
        [Category("C++ Compiler")]
        [DisplayName("Turn off all access checking (-fno-access-control)")]
        [TypeConverter(typeof(BooleanTypeConverter))]
        [DataMember()]
        public bool NoAccessControl {
            get {
                return mNoAccessControlOption;
            }
            set {
                mNoAccessControlOption = value;
            }
        }

        [BrowsableAttribute(true)]
        [Category("C++ Compiler")]
        [DisplayName("Do not search for header files in the standard directories (-nostdinc++)")]
        [TypeConverter(typeof(BooleanTypeConverter))]
        [DataMember()]
        public bool NoStandardIncludes {
            get {
                return mNoStandardIncludesOption;
            }
            set {
                mNoStandardIncludesOption = value;
            }
        }

        [BrowsableAttribute(true)]
        [Category("C++ Compiler")]
        [DisplayName("No GNU keywords (-fno-gnu-keywords)")]
        [TypeConverter(typeof(BooleanTypeConverter))]
        [DataMember()]
        public bool NoGNUKeywords {
            get {
                return mNoGNUKeywordsOption;
            }
            set {
                mNoGNUKeywordsOption = value;
            }
        }

        internal string GetFlags() {
            List<string> flags = new List<string>();
            if (NoAccessControl) {
                flags.Add("-fno-access-control");
            }
            if (NoStandardIncludes) {
                flags.Add("-nostdinc++");
            }
            if (NoGNUKeywords) {
                flags.Add("-fno-gnu-keywords");
            }
            return string.Join(" ", flags);
        }
    }
}
