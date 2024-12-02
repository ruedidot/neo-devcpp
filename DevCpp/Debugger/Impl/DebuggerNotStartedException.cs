using System;
using System.Runtime.Serialization;

namespace DevCpp.Debugger.Impl
{
    [Serializable]
    internal class DebuggerNotStartedException : Exception
    {
        public DebuggerNotStartedException()
        {
        }

        public DebuggerNotStartedException(string message) : base(message)
        {
        }

        public DebuggerNotStartedException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected DebuggerNotStartedException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}