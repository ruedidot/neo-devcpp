using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Configuration {
	public enum OnStartBehaviorEnum {
		[Description("Empty workspace")]
		EmptyWorkspace,
		[Description("Last opened project")]
		LastProject,
		[Description("Start window")]
		StartWindow
	}
}
