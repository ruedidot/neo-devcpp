using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Configuration {
    [DataContract(Namespace = "")]
    [Serializable()]
    public enum BracketStyleEnum {
        [EnumMember()]
        [Description("Do not modify")]
        None,
        [EnumMember()]
        [Description("Allman")]
        A1,
        [EnumMember()]
        [Description("Java")]
        A2,
        [EnumMember()]
        [Description("K&R")]
        A3,
        [EnumMember()]
        [Description("Stroustrup")]
        A4,
        [EnumMember()]
        [Description("Whitesmith")]
        A5,
        [EnumMember()]
        [Description("VTK")]
        A15,
        [EnumMember()]
        [Description("Ratliff")]
        A6,
        [EnumMember()]
        [Description("GNU")]
        A7,
        [EnumMember()]
        [Description("Linux")]
        A8,
        [EnumMember()]
        [Description("Horstmann")]
        A9,
        [EnumMember()]
        [Description("Google")]
        A14,
        [EnumMember()]
        [Description("Mozilla")]
        A16
    }
}
