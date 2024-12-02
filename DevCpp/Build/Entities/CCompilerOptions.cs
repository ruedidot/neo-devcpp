using DevCpp.Build.Entities.Converters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.Serialization;

namespace DevCpp.Build.Entities {
    [DataContract(Namespace = "")]
    [Serializable()]
    public class CCompilerOptions {
        private bool mAnsiOption;
        private bool mNoAsmOption;
        private bool mTraditionalCOption;

        [BrowsableAttribute(true)]
        [Category("C Compiler")]
        [DisplayName("Support all ANSI standard C programs (-ansi)")]
        [TypeConverter(typeof(BooleanTypeConverter))]
        [DataMember()]
        public bool Ansi {
            get {
                return mAnsiOption;
            }
            set {
                mAnsiOption = value;
            }
        }

        [BrowsableAttribute(true)]
        [Category("C Compiler")]
        [DisplayName("Do not recognize asm, inline, or typeof as keyword (-fno-asm)")]
        [TypeConverter(typeof(BooleanTypeConverter))]
        [DataMember()]
        public bool NoAsm {
            get {
                return mNoAsmOption;
            }
            set {
                mNoAsmOption = value;
            }
        }

        [BrowsableAttribute(true)]
        [Category("C Compiler")]
        [DisplayName("Imitate traditional C preprocessors (-traditional-cpp")]
        [TypeConverter(typeof(BooleanTypeConverter))]
        [DataMember()]
        public bool TraditionalC {
            get {
                return mTraditionalCOption;
            }
            set {
                mTraditionalCOption = value;
            }
        }

        internal string GetFlags() {
            List<string> flags = new List<string>();
            if (Ansi) {
                flags.Add("-ansi");
            }
            if (NoAsm) {
                flags.Add("-fno-asm");
            }
            if (TraditionalC) {
                flags.Add("-traditional-cpp");
            }
            return string.Join(" ", flags);
        }
    }
}
