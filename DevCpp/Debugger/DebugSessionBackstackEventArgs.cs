using DevCpp.Debugger.Entities;
using System;
using System.Collections.Generic;

namespace DevCpp.Debugger {
	public class DebugSessionBackstackEventArgs : EventArgs {

		public DebugSessionBackstackEventArgs(List<Frame> frames) {
			Frames = frames;
		}

		public List<Frame> Frames {
			get; private set;
		}
	}
}