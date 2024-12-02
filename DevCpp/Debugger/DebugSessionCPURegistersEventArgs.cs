using DevCpp.Debugger.Entities;
using System;
using System.Collections.Generic;

namespace DevCpp.Debugger {
	public class DebugSessionCPURegistersEventArgs : EventArgs {
		public DebugSessionCPURegistersEventArgs(List<Register> registers) {
			Registers = registers;
		}

		public List<Register> Registers {
			get; private set;
		}
	}
}