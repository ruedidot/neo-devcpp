using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Parser {
    public enum StatementScopeTypeEnum {
        [Description("Global")]
        Global,
        [Description("ClassLocal")]
        ClassLocal,
        [Description("Local")]
        Local
    }
}
