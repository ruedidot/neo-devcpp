using DevCpp.Debugger.Entities;
using System;
using System.Collections.Generic;

namespace DevCpp.Debugger {
	public class DebugSessionLibraryLoadedEventArgs : EventArgs {

		public DebugSessionLibraryLoadedEventArgs(Library library) {
			Library = library;
		}

		public Library Library {
			get; private set;
		}
	}
}