using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Parser {
    public enum StatementClassScopeTypeEnum {
        [Description("Public")]
        Public,
        [Description("Published")]
        Published,
        [Description("Private")]
        Private,
        [Description("Protected")]
        Protected,
        [Description("None")]
        None
    }
}
