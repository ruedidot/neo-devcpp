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
    public enum IndentStyleEnum {
        [EnumMember()]
        [Description("Tabs")]
        Tabs,
        [EnumMember()]
        [Description("Spaces")]
        Spaces
    }
}
