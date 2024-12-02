using DevCpp.Build.Entities.Converters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.Serialization;

namespace DevCpp.Build.Entities {
    [DataContract(Namespace = "")]
    [Serializable()]
    public class CodeGenerationOptions {
        private bool mExceptionHandling;
        private bool mVerboseAsm;

        [Browsable(true)]
        [DisplayName("Enable exception handling (-fexceptions)")]
        [Category("Code Generation")]
        [TypeConverter(typeof(BooleanTypeConverter))]
        [DataMember()]
        public bool ExceptionHandling {
            get {
                return mExceptionHandling;
            }
            set {
                mExceptionHandling = value;
            }
        }

        [BrowsableAttribute(true)]
        [Category("Output")]
        [DisplayName("Put comments in generated assembly code (-fverbose-asm)")]
        [TypeConverter(typeof(BooleanTypeConverter))]
        [DataMember()]
        public bool VerboseAsm {
            get {
                return mVerboseAsm;
            }
            set {
                mVerboseAsm = value;
            }
        }

        internal string GetFlags() {
            List<string> flags = new List<string>();
            if (ExceptionHandling) {
                flags.Add("-fexceptions");
            }
            if (VerboseAsm) {
                flags.Add("-fverbose-asm");
            }
            return string.Join(" ", flags);
        }
    }
}
