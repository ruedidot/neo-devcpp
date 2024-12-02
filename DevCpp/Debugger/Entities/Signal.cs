using DevCpp.Debugger.Impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Debugger.Entities {
	public class Signal {
		public string Name {
			get; set;
		}

		public string Meaning {
			get; set;
		}

		public Frame Frame {
			get; set;
		}

		internal static Signal Parse(MIOutputMessage message) {
			Signal signal = new Signal();

			foreach (MIResult result in message.ResultRecords) {
				if (result.Variable.Equals("signal-name")) {
					signal.Name = result.Value;
				}
				if (result.Variable.Equals("signal-meaning")) {
					signal.Meaning = result.Value;
				}
				if (result.Variable.Equals("frame")) {
					signal.Frame = Frame.Parse(result);
				}
			}
			return signal;
		}
	}
}
