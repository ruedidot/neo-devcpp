using DevCpp.Editor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Project.User {
	[CollectionDataContract(Namespace = "", ItemName = "Unit", KeyName = "Filename", ValueName = "Breakpoints")]
	[Serializable()]
	public class BreakpointsDictionary : Dictionary<string, List<Breakpoint>> {

	}
}
