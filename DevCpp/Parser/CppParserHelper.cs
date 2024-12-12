using DevCpp.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Parser
{
    class CppParserHelper
    {
        public static void Serialize(CppParserCache cache)
        {
            IFormatter formatter = new BinaryFormatter();
            Stream stream = new FileStream(Path.Combine(ConfigurationSingleton.Instance.Directory, "Cache.ccc"), FileMode.Create, FileAccess.Write);
            formatter.Serialize(stream, cache);
            stream.Close();
        }

        public static CppParserCache Deserialize()
        {
            IFormatter formatter = new BinaryFormatter();
            Stream stream = new FileStream(Path.Combine(ConfigurationSingleton.Instance.Directory, "Cache.ccc"), FileMode.Open, FileAccess.Read);
            CppParserCache cache = (CppParserCache) formatter.Deserialize(stream);
            stream.Close();
            return cache;
        }
    }
}
