using System;
using System.ComponentModel;
using System.Runtime.Serialization;

namespace DevCpp.Build.Entities {
    [DataContract(Name = "Compiler", Namespace = "")]
    [TypeConverter(typeof(DevCpp.Build.Entities.Converters.EnumTypeConverter))]
    [Serializable()]
    public enum CompilerSetEnum {
        [Description("TDM-GCC 5.1.0 32bit")]
        [EnumMember()]
        TDMGCC32_5_1_0, // 5.1.0
    }
}

