using DevCpp.Build.Entities.Converters;
using System.ComponentModel;
using System.Runtime.Serialization;

namespace DevCpp.Project.Entities {
    [DataContract(Name = "ProjectType", Namespace = "")]
    [TypeConverter(typeof(EnumTypeConverter))]
    public enum ProjectTypeEnum {
        [Description("Win32 GUI")]
        [EnumMember()]
        GUI,
        [Description("Win32 Console")]
        [EnumMember()]
        Console,
        [Description("Win32 Static Lib")]
        [EnumMember()]
        Lib,
        [Description("Win32 DLL")]
        [EnumMember()]
        DLL
    }
}
