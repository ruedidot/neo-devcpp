using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Parser
{
    public class CppParserSingleton
    {
        private static CppParserSingleton _instance;
        private ParserManager mParserManager;

        private CppParserSingleton()
        {

        }

        public CppParserSingleton Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new CppParserSingleton();
                }
                return _instance;
            }
        }

        public CppParserCache GlobalCache
        {
            get { return null; } // _globalCache; }
        }


    }
}
