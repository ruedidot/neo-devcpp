using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Debugger.Impl {

    public class DebuggerExceptionEventArgs : EventArgs {

        public Exception Exception {
            get {
                return exception;
            }
        }
        private Exception exception;

        public DebuggerExceptionEventArgs(Exception exception) {
            this.exception = exception;
        }
    }
}
