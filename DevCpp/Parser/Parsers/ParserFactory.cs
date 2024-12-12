using DevCpp.Parser.Parsers.Impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Navigation;

namespace DevCpp.Parser.Parsers {
    internal static class ParserFactory {

        public static IParser CreateParser(ParserTypeEnum type) {
            switch (type) {
                case ParserTypeEnum.ToDo:
                    return null;// new ToDoParser();
                default:
                    throw new Exception("Unknown ParserType");
            }
        }
    }
}
