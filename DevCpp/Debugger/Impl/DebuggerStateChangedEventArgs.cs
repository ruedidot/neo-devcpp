using DevCpp.Debugger.Entities;
using System;

namespace DevCpp.Debugger.Impl {
	public class DebuggerStateChangedEventArgs : EventArgs {

		public enum DebuggerStateEnum {
			Stopped,
			Running,
			Interrupted,
			Unkonwn
		}

		public enum DebuggerStoppedReasonEnum {
			Unknown,
			BreakpointHit,
			EndStepping,
			LocationReached,
			FunctionFinished,
			Exit,
			Signalled,
			Error
		}

		public DebuggerStateChangedEventArgs(DebuggerStateEnum state) {
			State = state;
			StoppedReason = DebuggerStoppedReasonEnum.Unknown;
		}

		public DebuggerStateChangedEventArgs(DebuggerStateEnum state, DebuggerStoppedReasonEnum reason) {
			State = state;
			StoppedReason = reason;
		}

        public DebuggerStateChangedEventArgs(DebuggerStateEnum state, DebuggerStoppedReasonEnum reason, string error)
        {
            State = state;
            StoppedReason = reason;
            Error = error;
        }

        public DebuggerStateChangedEventArgs(DebuggerStateEnum state, DebuggerStoppedReasonEnum reason, int exitCode) {
			State = state;
			StoppedReason = reason;
			ExitCode = exitCode;
		}

		public DebuggerStateChangedEventArgs(DebuggerStateEnum state, DebuggerStoppedReasonEnum reason, Signal signal) {
			State = state;
			StoppedReason = reason;
			Signal = signal;
		}

		public DebuggerStateChangedEventArgs(DebuggerStateEnum state, DebuggerStoppedReasonEnum reason, Frame frame, bool returnValue) {
			State = state;
			StoppedReason = reason;
			Frame = frame;
			HasReturnValue = returnValue;
		}

		public DebuggerStateEnum State {
			get; private set;
		}

		public DebuggerStoppedReasonEnum StoppedReason {
			get; private set;
		}

		public Signal Signal {
			get; private set;
		}

		public Frame Frame {
			get; private set;
		}

		public bool HasReturnValue {
			get; private set;
		}

		public int ExitCode {
			get; private set;
		}
        public string Error
        {
            get; private set;
        }
    }
}