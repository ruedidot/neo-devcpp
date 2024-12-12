using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Parser {
    public enum StatementTypeEnum {
        [Description("Class")]
        Class,
        [Description("Function")]
        Function,
        [Description("Constructor")]
        Constructor,
        [Description("Destructor")]
        Destructor,
        [Description("Variable")]
        Variable,
        [Description("Typedef")]
        Typedef,
        [Description("Enum")]
        Enum,
        [Description("Preprocessor")]
        Preprocessor,
        [Description("Unknown")]
        Unknown
    }
}
