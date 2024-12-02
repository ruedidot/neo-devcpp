using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Debugger.Impl {

    class DebuggerTimeOutException : Exception {

        public DebuggerTimeOutException() : base() {
        }

        public DebuggerTimeOutException(string message) : base(message) {
        }
    }
}
