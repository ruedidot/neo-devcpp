using DevCpp.Debugger.Entities;
using System;

namespace DevCpp.Debugger.Impl {
	public class DebuggerLibraryLoadedEventArgs : EventArgs {

		public DebuggerLibraryLoadedEventArgs(Library library) {
			Library = library;
		}

		public Library Library {
			get; set;
		}
	}
}