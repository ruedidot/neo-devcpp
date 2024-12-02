using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Debugger.Impl {
	internal abstract class MIMessage {
		private int mToken = -1;

		internal protected int Token { get; set; }

		internal void IncrementToken() {
			mToken++;
		}
	}
}
