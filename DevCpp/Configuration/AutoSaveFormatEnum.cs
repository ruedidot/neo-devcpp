using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Configuration {

    [DataContract(Namespace = "")]
    [Serializable()]
    public enum AutoSaveFormatEnum {
        [EnumMember()]
        Original,
        [EnumMember()]
        UnixTimestamp,
        [EnumMember()]
        FormattedTimestamp
    }
}
