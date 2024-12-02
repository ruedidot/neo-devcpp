using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Debugger.Impl {
	public enum DebuggerStateEnum {
		Stopped,
		Running,
		Interrupted,
		Unknown,
		Exit
	}
}
