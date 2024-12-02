using DevCpp.Debugger.Impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Debugger.Entities {
	public enum RegisterEnum {
		EAX = 0,
		ECX = 1,
		EDX = 2,
		EBX = 3,
		ESP = 4,
		EBP = 5,
		ESI = 6,
		EDI = 7,
		EIP = 8,
		EFlags = 9,
		CS = 10,
		SS = 11,
		DS = 12,
		ES = 13,
		FS = 14,
		GS = 15
	}

	public class Register {
		public string Name { get; set; }

		public string Value { get; set; }
	}
}
