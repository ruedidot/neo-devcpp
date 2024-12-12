using DevCpp.Project.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Parser.Parsers.Impl {

    internal interface IParser {

        IAST Parse(Unit unit, string input);
    }
}
