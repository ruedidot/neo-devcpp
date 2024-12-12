using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Parser
{
    [DataContract(Namespace = "")]
    [Serializable()]
    public class Include
    {
        private string _base;
        private List<string> _includes;

        [DataMember()]
        public string Base
        {
            get { return _base; }
            set { _base = value; }
        }

        [DataMember()]
        public List<string> Includes
        {
            get { return _includes; }
            set { _includes = value; }
        }
    }
}
