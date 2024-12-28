using DevCpp.Build.Entities.Converters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Project.Entities {

    [DataContract(Namespace = "")]
    [Serializable()]
    [TypeConverter(typeof(EnumTypeConverter))]
    public enum TargetTypeEnum {
        Default,
        Custom
    }
}
