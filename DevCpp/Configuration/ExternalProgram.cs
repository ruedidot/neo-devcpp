using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace DevCpp.Configuration
{
    [DataContract(Namespace = "")]
    [Serializable()]
    public class ExternalProgram
    {
        private string mExtension;
        private string mProgram;

        [DataMember()]
        public string Extension
        {
            get { return mExtension; }
            set { mExtension = value; }
        }

        [DataMember()]
        public string Program
        {
            get { return mProgram; }
            set { mProgram = value; }
        }
    }
}
