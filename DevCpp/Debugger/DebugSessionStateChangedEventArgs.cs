using DevCpp.Debugger.Entities;
using System;
using System.Windows.Forms;

namespace DevCpp.Debugger {
    public class DebugSessionStateChangedEventArgs : EventArgs {

        public DebugSessionStateChangedEventArgs(DebugSession.DebugSessionStateEnum state) {
            State = state;
        }

        public DebugSessionStateChangedEventArgs(DebugSession.DebugSessionStateEnum state, string error) {
            State = state;
            Error = error;
        }

        public DebugSessionStateChangedEventArgs(DebugSession.DebugSessionStateEnum state, int exitCode) {
            State = state;
            ExitCode = exitCode;
        }

        public DebugSessionStateChangedEventArgs(DebugSession.DebugSessionStateEnum state, Signal signal) {
            State = state;
            Signal = signal;
        }

        public DebugSessionStateChangedEventArgs(DebugSession.DebugSessionStateEnum state, Frame frame) {
            State = state;
            Frame = frame;
        }

        public DebugSession.DebugSessionStateEnum State {
            get; private set;
        }

        public Frame Frame {
            get; private set;
        }

        public Signal Signal {
            get; private set;
        }

        public int ExitCode {
            get; private set;
        }

        public string Error {
            get; private set;
        }
    }
}