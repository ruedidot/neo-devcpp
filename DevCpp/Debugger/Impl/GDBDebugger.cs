using DevCpp.Debugger.Entities;
using DevCpp.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Breakpoint = DevCpp.Debugger.Entities.Breakpoint;

namespace DevCpp.Debugger.Impl {

    public class GDBDebugger {

        private Process mProcess;
        private StreamWriter mDebuggerWriter;
        private bool mReady;
        private bool mAbort = false;

        private bool mStarting = false;
        private string mGdbExecutable;
        private string mWorkingDirectory;
        private string mFileToDebug;

        private bool mUserClosing = false;

        private Dictionary<int, MIOutputMessage> mResultRecords = new Dictionary<int, MIOutputMessage>();

        private class InOutTransaction {
            public MIInputMessage In {
                get; set;
            }

            public MIOutputMessage Out {
                get; set;
            }
        }

        private List<InOutTransaction> mProcessedMessages = new List<InOutTransaction>();

        private ManualResetEvent ev = new ManualResetEvent(false);

        public delegate void DebuggerLogStreamOutput(LogOutputStreamMessage message);
        public event DebuggerLogStreamOutput DebuggerLogStreamOutputHandler;

        public delegate void DebuggerStateChangedEventHandler(object sender, DebuggerStateChangedEventArgs e);
        public event DebuggerStateChangedEventHandler DebuggerStateChanged;

        public delegate void DebuggerLibraryLoadedEventHandler(object sender, DebuggerLibraryLoadedEventArgs e);
        public event DebuggerLibraryLoadedEventHandler DebuggerLibraryLoaded;

        public delegate void DebuggerExceptionEventHandler(object sender, DebuggerExceptionEventArgs e);
        public event DebuggerExceptionEventHandler DebuggerException;

        private List<string> mBuffer = new List<string>();

        private int mToken = 1;

        private LimitedConcurrencyLevelTaskScheduler mDispatcherTaskScheduler = new LimitedConcurrencyLevelTaskScheduler(1);
        private TaskFactory mTaskFactory;

        private MIInputMessage mInputMessage;
        private readonly object mPendingMessageLock = new object();

        private class GDBResponse {

            private string mOutput;
            private int mToken;
            private bool mIsRaw;
            private MIOutputMessage mMessage;

            public GDBResponse(MIOutputMessage message, int token, string output, bool isRaw) {
                mMessage = message;
                mToken = token;
                mOutput = output;
                mIsRaw = isRaw;
            }

            public MIOutputMessage Message {
                get {
                    return mMessage;
                }
            }

            public int Token {
                get {
                    return mToken;
                }
            }

            public string Output {
                get {
                    return mOutput;
                }
            }

            public bool IsRaw {
                get {
                    return mIsRaw;
                }
            }
        }

        public GDBDebugger() {
            mTaskFactory = new TaskFactory(mDispatcherTaskScheduler);
        }

        public string WorkingDirectory {
            set {
                mWorkingDirectory = value;
            }
        }

        public string GdbExecutable {
            set {
                mGdbExecutable = value;
            }
        }

        public IntPtr Handle {
            get {
                IntPtr handle = Win32.NativeWin32.FindWindow(null, Path.Combine(mWorkingDirectory, mFileToDebug));
                return handle;
            }
        }

        public bool IsReady() {
            return mReady;
        }

        public void Start() {
            mToken = 0;
            mUserClosing = false;
            mAbort = false;
            mResultRecords.Clear();
            mBuffer.Clear();
            DoStart();
        }

        public void Release() {
            try {
                mProcess?.CancelOutputRead();
            }
            catch (Exception) {
                // do nothing
            }
            try {
                mProcess?.CancelErrorRead();
            }
            catch (Exception) {
                // do nothing
            }
            mProcess?.Close();
        }

        public void Terminate() {
            mUserClosing = true;
            mProcess.Kill();
            mProcess.WaitForExit(5000);
        }

        public void SendRawCommand(string command) {
            SendCommand(command, true);
        }

        public void SetExecutable(string filename, string arguments = null) {
            SendCommand(new MIInputMessage() {
                Operation = "-file-exec-and-symbols",
                Options = new string[] {
                    filename.Quote()
                }
            });

            // store the filename so we can find the Console window later on using the title
            mFileToDebug = filename;
        }

        public void Run() {
            SendCommand(new MIInputMessage() {
                Operation = "-exec-run"
            });
        }

        public Breakpoint SetBreakpoint(string filename, int line) {
            SendCommand(new MIInputMessage() {
                Operation = "-break-insert",
                Options = new string[] {
                string.Format("{0}:{1}", filename, line)
                }
            });
            InOutTransaction transaction = GetPendingResponse();
            if (transaction != null && transaction.Out.ResultClass != OutputRecordResultClassEnum.Error) {
                return Breakpoint.Parse(transaction.Out);
            }
            return null;
        }

        public void UnsetBreakpoint(int number) {
            SendCommand(new MIInputMessage() {
                Operation = "-break-delete",
                Options = new string[] { number.ToString() }
            });
            InOutTransaction transaction = GetPendingResponse();
            if (transaction != null && transaction.Out.ResultClass != OutputRecordResultClassEnum.Error) {
                //return Breakpoint.Parse(transaction.Out);
            }
            //return null;
        }

        public void Next() {
            SendCommand(new MIInputMessage() {
                Operation = "-exec-next"
            });
        }

        public void StepInto() {
            SendCommand(new MIInputMessage() {
                Operation = "-exec-step"
            });
        }

        public void StepOut() {
            SendCommand(new MIInputMessage() {
                Operation = "-exec-finish"
            });
        }

        public void Continue() {
            SendCommand(new MIInputMessage() {
                Operation = "-exec-continue"
            });
        }

        public void Exit() {
            mUserClosing = true;
            SendCommand(new MIInputMessage() {
                Operation = "-gdb-exit"
            });
        }

        public void RunToCursor(string filename, int line) {
            // we use the strategy to create a temporary breakpoint
            SendCommand(new MIInputMessage() {
                Operation = "-break-insert",
                Options = new string[] { "-t", string.Format("{0}:{1}", filename, line) }
            });
            // and then, continue
            Continue();
        }

        public List<Register> CPURegisters() {
            SendCommand(new MIInputMessage() {
                Operation = "-data-list-register-values",
                Options = new string[] { "r", "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15" }
            });
            InOutTransaction transaction = mProcessedMessages.LastOrDefault();
            if (transaction != null) {
                return MIMessageHelper.GetRegisters(transaction.Out);
            }
            return null;
        }

        public List<Variable> Locals() {
            SendCommand(new MIInputMessage() {
                Operation = "-stack-list-variables",
                Parameters = new string[] { "simple-values" }
            });
            InOutTransaction transaction = GetPendingResponse();
            if (transaction != null) {
                return MIMessageHelper.GetLocals(transaction.Out);
            }
            return null;
        }

        public List<Frame> Backtrace() {
            SendCommand(new MIInputMessage() {
                Operation = "-stack-list-frames"
            });

            InOutTransaction transaction = mProcessedMessages.LastOrDefault();
            if (transaction != null) {
                return MIMessageHelper.GetStackFrames(transaction.Out);
            }
            return null;
        }

        public Variable VarCreate(string variableName) {
            SendCommand(new MIInputMessage() {
                Operation = "-var-create",
                Options = new string[] { "-", "*", variableName }
            });
            InOutTransaction transaction = GetPendingResponse();
            if (transaction != null && transaction.Out.ResultClass != OutputRecordResultClassEnum.Error) {
                Variable variable = Variable.Parse(transaction.Out);
                variable.DisplayName = variableName;
                return variable;
            }
            return null;
        }

        internal void VarFormat(Variable variable) {
            SendCommand(new MIInputMessage() {
                Operation = "-var-set-format",
                Options = new string[] { variable.Name, "hexadecimal" }
            });

            InOutTransaction transaction = GetPendingResponse();
        }

        public Variable VarDelete(string key) {
            SendCommand(new MIInputMessage() {
                Operation = "-var-delete",
                Options = new string[] { key }
            });
            InOutTransaction transaction = GetPendingResponse();
            if (transaction != null) {
                return Variable.Parse(transaction.Out);
            }
            return null;
        }

        public List<VariableUpdate> VarUpdate() {
            SendCommand(new MIInputMessage() {
                Operation = "-var-update",
                Parameters = new string[] { "all-values" },
                Extra = new string[] { "*" },
            });
            InOutTransaction transaction = GetPendingResponse();
            if (transaction != null) {
                return VariableUpdate.Parse(transaction.Out);
            }
            return null;
        }

        public string VarEvaluate(string name) {
            int token = SendCommand(string.Format("-var-evaluate-expression {0}", name), true);
            return mResultRecords[token].ResultRecords[0].Value;
        }

        public List<Variable> VarChildren(string name) {
            SendCommand(new MIInputMessage() {
                Operation = "-var-list-children",
                Parameters = new string[] { "all-values" },
                Extra = new string[] { "\"" + name + "\"" }
            });

            InOutTransaction transaction = GetPendingResponse();
            if (transaction != null) {
                return Variable.ParseChildren(transaction.Out);
            }
            return null;
        }

        private InOutTransaction GetPendingResponse() {
            return mProcessedMessages.LastOrDefault();
        }

        private void DoStart() {
            ProcessStartInfo info = new ProcessStartInfo();
            info.FileName = mGdbExecutable;
            info.Arguments = "--interpreter=mi2 --silent";
            info.WorkingDirectory = mWorkingDirectory;
            info.CreateNoWindow = true;
            info.RedirectStandardInput = true;
            info.RedirectStandardOutput = true;
            info.RedirectStandardError = true;
            info.UseShellExecute = false;

            mProcess = new Process();
            mProcess.StartInfo = info;
            mProcess.OutputDataReceived += DebuggerProcessOutputDataReceived;
            mProcess.ErrorDataReceived += DebuggerPprocessErrorDataReceived;

            mProcess.EnableRaisingEvents = true;
            mProcess.Exited += DebuggerProcessExited;

            mStarting = true;

            try {
                mProcess.Start();
            }
            catch (Exception e) {
                throw new DebuggerNotStartedException(e.Message);
            }
            mDebuggerWriter = mProcess.StandardInput;

            mProcess.BeginOutputReadLine();
            mProcess.BeginErrorReadLine();

            mReady = false;

            while (!mReady && mAbort == false) {
                Application.DoEvents();
            }

            if (mAbort) {
                return;
            }

            ev.Reset();
            SendCommand(new MIInputMessage() {
                Operation = "set new-console on"
            });

            SendCommand(new MIInputMessage() {
                Operation = "-enable-pretty-printing"
            });

            SendCommand(new MIInputMessage() {
                Operation = "set print pretty on"
            });

            SendCommand(new MIInputMessage() {
                Operation = "set print array on"
            });

            SendCommand(new MIInputMessage() {
                Operation = "set print object on"
            });

            SendCommand(new MIInputMessage() {
                Operation = "set print static-members on"
            });

            SendCommand(new MIInputMessage() {
                Operation = "set print vtbl on"
            });

            SendCommand(new MIInputMessage() {
                Operation = "set print demangle on"
            });

            SendCommand(new MIInputMessage() {
                Operation = "set demangle-style gnu-v3"
            });

            SendCommand(new MIInputMessage() {
                Operation = "set print sevenbit-strings off"
            });
        }

        private void Log(string message) {
            LogOutputStreamMessage logMessage = new LogOutputStreamMessage(message);
            mTaskFactory.StartNew(() => DebuggerLogStreamOutputHandler?.Invoke(logMessage));

#if !DEBUG
            Console.WriteLine(message);
#endif
        }

        private void Debug(string message) {
#if DEBUG
            Console.WriteLine(message);
#endif
        }

        internal void SendCommand(MIInputMessage message) {
            if (mProcess.HasExited) {
                return;
            }

            int count = 0;

            mToken++;
            message.Token = mToken;

            while (!mReady) {
                Thread.Sleep(1000);
                count++;

                if (count > 5) {
                    throw new DebuggerTimeOutException();
                }
            }

            Debug(string.Format("> {0}", message.GetCommand()));
            Log(string.Format("{0}", message.GetCommand()));

            lock (mPendingMessageLock) {
                mInputMessage = message;
            }

            mDebuggerWriter.WriteLine(message.GetCommand());

            bool timedOut = ev.WaitOne(15000);
            if (!timedOut) {
                Debug("Response NOT received; timed out.");
                RaiseDebuggerException(new DebuggerTimeOutException("Session timed out"));
                return;
            }
            ev.Reset();
        }

        private void RaiseDebuggerException(Exception exception) {
            Debug("Debugger exception: " + exception.Message);
            mProcess.Kill();
            if (DebuggerException != null) {
                DebuggerException(this, new DebuggerExceptionEventArgs(exception));
            }
            else {
                throw exception;
            }
        }

        public int SendCommand(string command, bool hasToken) {
            if (mProcess.HasExited) {
                return -1;
            }

            int count = 0;

            mToken++;

            while (!mReady) {
                Debug("Waiting for debugger...");
                Thread.Sleep(1000);
                count++;

                if (count > 5) {
                    throw new DebuggerTimeOutException();
                }
            }

            if (hasToken) {
                Debug(string.Format("> {0}{1}", mToken, command));
                Log(string.Format("{0}{1}", mToken, command));
                mDebuggerWriter.WriteLine(mToken + command);
            }
            else {
                Debug(string.Format("> {0}", command));
                Log(string.Format("{0}", command));
                mDebuggerWriter.WriteLine(command);
            }

            Debug("Waiting for response...");
            bool timedOut = ev.WaitOne(15000);
            if (!timedOut) {
                Debug("Response NOT received; timed out.");
                RaiseDebuggerException(new DebuggerTimeOutException("Session timed out"));
                return -1;
            }
            ev.Reset();
            Debug("Response received/notified...");
            return mToken;
        }

        void DebuggerPprocessErrorDataReceived(object sender, DataReceivedEventArgs e) {
            Debug("< " + e.Data);
        }

        void DebuggerProcessOutputDataReceived(object sender, DataReceivedEventArgs e) {
            mReady = false;
            string line = e.Data;

            Debug("< " + line);

            if (string.IsNullOrEmpty(line)) { // end of stream
                ev.Set();
                return;
            }
            if (line.Trim().Equals("(gdb)")) {
                mStarting = false;
                mReady = true;
                //Debug("+ ready +");
                ProcessMessages(mBuffer);
                mBuffer.Clear();
                return;
            }
            mBuffer.Add(line);
        }

        private void ProcessMessages(List<string> lines) {

            foreach (string line in lines) {
                MIOutputMessage message = MIOutputMessage.Parse(line);

                // we log everything
                Log(message.RawMessage);

                // message has token?
                if (message.HasToken) {

                    // do we have a pending message waiting for response?
                    if (mInputMessage != null) {

                        if (mInputMessage.Token == message.Token) {
                            // expected flow; response received for a pending output message
                            if (message.OutputType == OutputTypeEnum.ResultRecord) {

                                // add response to be retrieved by the caller function
                                mProcessedMessages.Add(new InOutTransaction() { In = mInputMessage, Out = message });

                                // release lock
                                lock (mPendingMessageLock) {
                                    mInputMessage = null;
                                }

                                // notify caller
                                ev.Set();
                            }
                        }
                        else {
                            // let's check if the incoming response is related to a previous processed message (it might be an later error)
                        }
                    }
                    else {
                        if (mProcessedMessages.Any(m => m.In.Token == message.Token)) {
                            mTaskFactory.StartNew(() => Dispatch(message));
                        }
                        // let's check if the incoming response is related to a previous processed message (it might be an later error)
                    }
                }
                else {
                    mTaskFactory.StartNew(() => Dispatch(message));
                }
            }
        }

        private void Dispatch(MIOutputMessage message) {
            ISynchronizeInvoke synchronized;
            DebuggerStateChangedEventArgs args;

            switch (message.OutputType) {
                case OutputTypeEnum.OutOfBand:
                    switch (message.OutOfBandRecord) {
                        case OutOfBandRecordTypeEnum.Stream:
                            switch (message.AsyncRecord) {
                                /*
                                case AsyncRecordTypeEnum..MI_SST_LOG:
                                case AsyncRecordTypeEnum.MI_SST_CONSOLE:
                                    //no action here
                                    break;
                                */
                            }
                            break;
                        case OutOfBandRecordTypeEnum.Async:
                            switch (message.AsyncRecord) {
                                case AsyncRecordTypeEnum.Notify:

                                    // we are only interested in the library-loaded message (at least for now)
                                    if (message.AsyncClass == AsyncClassEnum.Library) {
                                        synchronized = DebuggerLibraryLoaded?.Target as ISynchronizeInvoke;

                                        Library library = Library.Parse(message);
                                        if (synchronized == null) {
                                            DebuggerLibraryLoaded?.Invoke(this, new DebuggerLibraryLoadedEventArgs(library));
                                        }
                                        else {
                                            synchronized.BeginInvoke(DebuggerLibraryLoaded, new object[] { this, new DebuggerLibraryLoadedEventArgs(library) });
                                        }
                                    }
                                    break;

                                case AsyncRecordTypeEnum.Exec:

                                    if (message.AsyncClass == AsyncClassEnum.Stopped) {

                                        // if stopped, then extract reason
                                        string reason = message.ResultRecords.Count > 0 ? message.ResultRecords[0].Value : "";

                                        // and try to extract current frame
                                        Frame frame = MIMessageHelper.GetCurrentFrame(message);
                                        bool returnValue = MIMessageHelper.HasReturnValue(message);

                                        DebuggerStateChangedEventArgs.DebuggerStoppedReasonEnum reasonEnum = DebuggerStateChangedEventArgs.DebuggerStoppedReasonEnum.Unknown;
                                        if (reason == null) {
                                            args = new DebuggerStateChangedEventArgs(DebuggerStateChangedEventArgs.DebuggerStateEnum.Stopped, DebuggerStateChangedEventArgs.DebuggerStoppedReasonEnum.Unknown, frame, returnValue);
                                        }
                                        else if (reason.Equals("end-stepping-range")) {
                                            reasonEnum = DebuggerStateChangedEventArgs.DebuggerStoppedReasonEnum.EndStepping;
                                            args = new DebuggerStateChangedEventArgs(DebuggerStateChangedEventArgs.DebuggerStateEnum.Stopped, reasonEnum, frame, returnValue);
                                        }
                                        else if (reason.Equals("location-reached")) {
                                            reasonEnum = DebuggerStateChangedEventArgs.DebuggerStoppedReasonEnum.LocationReached;
                                            args = new DebuggerStateChangedEventArgs(DebuggerStateChangedEventArgs.DebuggerStateEnum.Stopped, reasonEnum, frame, returnValue);
                                        }
                                        else if (reason.Equals("breakpoint-hit")) {
                                            reasonEnum = DebuggerStateChangedEventArgs.DebuggerStoppedReasonEnum.BreakpointHit;
                                            args = new DebuggerStateChangedEventArgs(DebuggerStateChangedEventArgs.DebuggerStateEnum.Stopped, reasonEnum, frame, returnValue);
                                        }
                                        else if (reason.Equals("function-finished")) {
                                            reasonEnum = DebuggerStateChangedEventArgs.DebuggerStoppedReasonEnum.FunctionFinished;
                                            args = new DebuggerStateChangedEventArgs(DebuggerStateChangedEventArgs.DebuggerStateEnum.Stopped, reasonEnum, frame, returnValue);
                                        }
                                        else if (reason.Equals("exited") || reason.Equals("exited-normally")) {
                                            reasonEnum = DebuggerStateChangedEventArgs.DebuggerStoppedReasonEnum.Exit;
                                            int exitCode = MIMessageHelper.GetExitCode(message);
                                            args = new DebuggerStateChangedEventArgs(DebuggerStateChangedEventArgs.DebuggerStateEnum.Stopped, reasonEnum, exitCode);
                                        }
                                        else if (reason.Equals("signal-received")) {
                                            reasonEnum = DebuggerStateChangedEventArgs.DebuggerStoppedReasonEnum.Signalled;
                                            args = new DebuggerStateChangedEventArgs(DebuggerStateChangedEventArgs.DebuggerStateEnum.Stopped, reasonEnum, Signal.Parse(message));
                                        }
                                        else {
                                            args = new DebuggerStateChangedEventArgs(DebuggerStateChangedEventArgs.DebuggerStateEnum.Stopped, DebuggerStateChangedEventArgs.DebuggerStoppedReasonEnum.Unknown);
                                        }
                                    }
                                    else if (message.AsyncClass == AsyncClassEnum.Running) {
                                        args = new DebuggerStateChangedEventArgs(DebuggerStateChangedEventArgs.DebuggerStateEnum.Running);
                                    }
                                    else {
                                        args = new DebuggerStateChangedEventArgs(DebuggerStateChangedEventArgs.DebuggerStateEnum.Unkonwn);
                                    }
                                    synchronized = DebuggerStateChanged?.Target as ISynchronizeInvoke;

                                    if (synchronized == null) {
                                        DebuggerStateChanged?.Invoke(this, args);
                                    }
                                    else {
                                        synchronized.BeginInvoke(DebuggerStateChanged, new object[] { this, args });
                                    }
                                    break;
                            }
                            break;
                    }
                    break;
                case OutputTypeEnum.ResultRecord:

                    if (message.ResultClass == OutputRecordResultClassEnum.Running) {
                        args = new DebuggerStateChangedEventArgs(DebuggerStateChangedEventArgs.DebuggerStateEnum.Running);
                    }
                    else {
                        if (message.ResultClass == OutputRecordResultClassEnum.Error) {
                            args = new DebuggerStateChangedEventArgs(DebuggerStateChangedEventArgs.DebuggerStateEnum.Stopped, DebuggerStateChangedEventArgs.DebuggerStoppedReasonEnum.Error, message.RawMessage);
                        }
                        else {
                            args = new DebuggerStateChangedEventArgs(DebuggerStateChangedEventArgs.DebuggerStateEnum.Unkonwn);
                        }
                    }
                    synchronized = DebuggerStateChanged?.Target as ISynchronizeInvoke;
                    if (synchronized == null) {
                        DebuggerStateChanged?.Invoke(this, args);
                    }
                    else {
                        synchronized.BeginInvoke(DebuggerStateChanged, new object[] { this, args });
                    }
                    break;
            }
        }

        private void DebuggerProcessExited(object sender, EventArgs e) {
            if (mUserClosing) {
                DebuggerStateChanged?.Invoke(this, new DebuggerStateChangedEventArgs(DebuggerStateChangedEventArgs.DebuggerStateEnum.Stopped, DebuggerStateChangedEventArgs.DebuggerStoppedReasonEnum.Exit));
            }
            else {
                if (mStarting) {
                    Release();
                    // something else happened?
                    mAbort = true;
                }
            }
        }
    }
}
