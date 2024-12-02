using DevCpp.Debugger.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Project.User
{
    [CollectionDataContract(Namespace = "")]
    [Serializable()]

    internal class WatchesCollection : Collection<Watch>
    {
    }
}
