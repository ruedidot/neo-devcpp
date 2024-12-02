using System;
using System.Runtime.Serialization;

namespace DevCpp.Project.Entities {
    [DataContract(Namespace = "")]
    [Serializable()]
    public enum UnitTypeEnum {
        CSource,
        CppSource,
        Header,
        Resource,
        Other
    }
}
