using DevCpp.Build.Entities;
using DevCpp.Configuration;
using DevCpp.Debugger.Entities;
using DevCpp.Debugger.Impl;
using DevCpp.Project.Entities;
using DevCpp.Utils;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Linq;
using Breakpoint = DevCpp.Debugger.Entities.Breakpoint;

namespace DevCpp.Debugger {

    public class DebugSession {

        public enum DebugSessionStateEnum {
            Idle,
            Stopped,
            Running,
            Exited,
            Interrupted
        }

        public enum DisassembleFlavorEnum {
            Intel,
            ATT
        }

        enum VariableStateEnum {
            Undefined,
            Created,
            Unknown
        }

        class VariableState {
            public VariableStateEnum State {
                get; set;
            }

            public Variable Variable {
                get; set;
            }
        }

        private static DebugSession mInstance;

        private List<Register> mRegisters = new List<Register>();
        private ObservableCollection<Watch> mWatches;
        private Collection<Breakpoint> mBreakpoints;

        private DebugSessionStateEnum mDebugState = DebugSessionStateEnum.Idle;
        private GDBDebugger mDebugger;

        private Frame mLastFrame;
        private bool mSteppingOut;

        private List<Variable> mLocalVariables = new List<Variable>();

        private List<VariableState> mVariableStates = new List<VariableState>();

        public delegate void DebugSessionStateChanged(DebugSessionStateChangedEventArgs e);
        public event DebugSessionStateChanged StateChanged;

        public delegate void DebugSessionBackstackChanged(DebugSessionBackstackEventArgs e);
        public event DebugSessionBackstackChanged BackstackChanged;

        public delegate void DebugSessionCPURegistersChanged(DebugSessionCPURegistersEventArgs e);
        public event DebugSessionCPURegistersChanged CPURegistersChanged;

        public delegate void DebugSessionWatchesChanged(DebugSessionWatchesEventArgs e);
        public event DebugSessionWatchesChanged WatchesChanged;

        public delegate void DebugSessionLogStreamOutput(string message);
        public event DebugSessionLogStreamOutput LogStreamOutput;

        public delegate void DebugSessionLibraryLoaded(DebugSessionLibraryLoadedEventArgs e);
        public event DebugSessionLibraryLoaded LibraryLoaded;

        internal List<Register> Registers {
            get {
                return mRegisters;
            }
            private set {
                mRegisters = value;
            }
        }

        public static DebugSession Instance {
            get {
                if (mInstance == null) {
                    mInstance = new DebugSession();
                }
                return mInstance;
            }
        }

        public DevProject Project {
            get; set;
        }

        public IntPtr ApplicationHandle {
            get {
                if (mDebugger != null) {
                    return mDebugger.Handle;
                }
                return IntPtr.Zero;
            }
        }

        private DebugSession() {
            mDebugger = new GDBDebugger();

            mWatches = new ObservableCollection<Watch>();
            mRegisters = new List<Register>();
            mBreakpoints = new Collection<Breakpoint>();

            mDebugger.DebuggerException += DebuggerExceptionHandler;

            mDebugger.DebuggerLogStreamOutputHandler += delegate (LogOutputStreamMessage l) {
                LogStreamOutput?.Invoke(l.LogMessage);
            };

            mDebugger.DebuggerStateChanged += DebuggerStateChangedHandler;
            mDebugger.DebuggerLibraryLoaded += DebuggerLibraryLoadedHandler;

            mWatches.CollectionChanged += delegate (object sender, NotifyCollectionChangedEventArgs e) {
                if (e.Action == NotifyCollectionChangedAction.Add) {
                    foreach (Watch watch in e.NewItems) {
                        if (watch.State == WatchStateEnum.NotInitialized && mDebugState == DebugSessionStateEnum.Stopped) {
                            Variable variable = EvaluateExpression(watch.Name);
                            if (variable != null) {
                                watch.Variable = variable;
                                watch.Frame = mLastFrame.Address;
                                watch.State = WatchStateEnum.Created;
                            }
                        }
                        WatchesChanged?.Invoke(new DebugSessionWatchesEventArgs(DebugSessionWatchesEventArgs.ActionEnum.Added, watch));
                    }
                }
                else if (e.Action == NotifyCollectionChangedAction.Remove) {
                    foreach (Watch watch in e.OldItems) {
                        if (watch.Variable != null) {
                            mDebugger.VarDelete(watch.Variable.Name);
                        }
                        WatchesChanged?.Invoke(new DebugSessionWatchesEventArgs(DebugSessionWatchesEventArgs.ActionEnum.Removed, watch));
                    }
                }
                else if (e.Action == NotifyCollectionChangedAction.Reset) {
                    if (e.OldItems != null) {
                        foreach (Watch watch in e.OldItems) {
                            if (watch.Variable != null) {
                                mDebugger.VarDelete(watch.Variable.Name);
                            }
                        }
                    }
                    WatchesChanged?.Invoke(new DebugSessionWatchesEventArgs(DebugSessionWatchesEventArgs.ActionEnum.Reset));
                }
            };
        }

        private void DebuggerExceptionHandler(object sender, DebuggerExceptionEventArgs e) {
            mDebugState = DebugSessionStateEnum.Interrupted;

            if (StateChanged != null) {
                ISynchronizeInvoke synchronized = StateChanged?.Target as ISynchronizeInvoke;
                if (synchronized == null) {
                    StateChanged?.Invoke(new DebugSessionStateChangedEventArgs(DebugSessionStateEnum.Interrupted, e.Exception.Message));
                }
                else {
                    synchronized.BeginInvoke(StateChanged, new object[] { new DebugSessionStateChangedEventArgs(DebugSessionStateEnum.Interrupted, e.Exception.Message) });
                }
                return;
            }
            throw e.Exception;
        }

        private void DebuggerLibraryLoadedHandler(object sender, DebuggerLibraryLoadedEventArgs e) {
            ISynchronizeInvoke synchronized = LibraryLoaded?.Target as ISynchronizeInvoke;
            if (synchronized == null) {
                LibraryLoaded?.Invoke(new DebugSessionLibraryLoadedEventArgs(e.Library));
            }
            else {
                synchronized.BeginInvoke(LibraryLoaded, new object[] { new DebugSessionLibraryLoadedEventArgs(e.Library) });
            }
        }

        private void DebuggerStateChangedHandler(object sender, DebuggerStateChangedEventArgs e) {
            switch (e.State) {
                case DebuggerStateChangedEventArgs.DebuggerStateEnum.Interrupted:

                    mDebugState = DebugSessionStateEnum.Interrupted;
                    StateChanged?.Invoke(new DebugSessionStateChangedEventArgs(DebugSessionStateEnum.Interrupted));
                    break;

                case DebuggerStateChangedEventArgs.DebuggerStateEnum.Running:

                    // disable debug views
                    StateChanged?.Invoke(new DebugSessionStateChangedEventArgs(DebugSessionStateEnum.Running));

                    // and restore running state
                    mDebugState = DebugSessionStateEnum.Running;
                    break;

                case DebuggerStateChangedEventArgs.DebuggerStateEnum.Stopped:

                    switch (e.StoppedReason) {

                        case DebuggerStateChangedEventArgs.DebuggerStoppedReasonEnum.Error:

                            StateChanged?.Invoke(new DebugSessionStateChangedEventArgs(DebugSessionStateEnum.Stopped, e.Error));
                            break;

                        case DebuggerStateChangedEventArgs.DebuggerStoppedReasonEnum.Signalled:

                            StateChanged?.Invoke(new DebugSessionStateChangedEventArgs(DebugSessionStateEnum.Stopped, e.Signal));
                            break;

                        case DebuggerStateChangedEventArgs.DebuggerStoppedReasonEnum.EndStepping:
                        case DebuggerStateChangedEventArgs.DebuggerStoppedReasonEnum.LocationReached:

                            goto case DebuggerStateChangedEventArgs.DebuggerStoppedReasonEnum.BreakpointHit;

                        case DebuggerStateChangedEventArgs.DebuggerStoppedReasonEnum.FunctionFinished:

                            if (mSteppingOut) {
                                mSteppingOut = false;
                                if (Project.UnitCollection.FindByFilename(e.Frame.Fullname) == null && System.IO.File.Exists(e.Frame.Fullname)) {
                                    mDebugger.StepInto();
                                }
                                else {
                                    mDebugger.Next();
                                }
                                break;
                            }
                            goto case DebuggerStateChangedEventArgs.DebuggerStoppedReasonEnum.BreakpointHit;

                        case DebuggerStateChangedEventArgs.DebuggerStoppedReasonEnum.Unknown:
                        case DebuggerStateChangedEventArgs.DebuggerStoppedReasonEnum.BreakpointHit:
                            StateChanged?.Invoke(new DebugSessionStateChangedEventArgs(DebugSessionStateEnum.Stopped, e.Frame));

                            List<Frame> frames = mDebugger.Backtrace();
                            BackstackChanged?.Invoke(new DebugSessionBackstackEventArgs(frames));

                            mRegisters = mDebugger.CPURegisters();
                            CPURegistersChanged?.Invoke(new DebugSessionCPURegistersEventArgs(mRegisters));

                            List<Variable> variables = mDebugger.Locals();
                            mLocalVariables.Clear();
                            mLocalVariables.AddRange(variables);

                            // do we have non initialized variables yet?
                            var notInitializedWatches = mWatches.Where(w => w.State == WatchStateEnum.NotInitialized);
                            foreach (Watch watch in notInitializedWatches) {
                                Variable variable = EvaluateExpression(watch.Name);
                                if (variable != null) {
                                    watch.Variable = variable;
                                    watch.Frame = e.Frame.Address;
                                    watch.State = WatchStateEnum.Created;
                                    WatchesChanged?.Invoke(new DebugSessionWatchesEventArgs(DebugSessionWatchesEventArgs.ActionEnum.Modified, watch, variable));
                                }
                            }

                            // force update all variable objects
                            List<VariableUpdate> updates = mDebugger.VarUpdate();

                            if (updates != null && updates.Count > 0) {
                                foreach (VariableUpdate update in updates) {
                                    string root = update.RootName;
                                    string[] children = Variable.GetChildNames(update.CanonicalName);

                                    List<VariableState> matches = mVariableStates.FindAll(v => v.Variable.Name.Equals(root));
                                    if (matches != null && matches.Count == 1) {

                                        Watch watch = mWatches.FirstOrDefault(n => n.Variable != null && n.Variable.Name == root);
                                        Variable variable = watch.Variable;
                                        string nameToFind = root;

                                        // iterate on children, if any
                                        foreach (string childName in children) {
                                            nameToFind += "." + childName;
                                            Variable childVariable = variable.Children.FirstOrDefault(n => n.Name == nameToFind);
                                            if (childVariable != null) {
                                                variable = childVariable;
                                            }
                                            else {
                                                // continue to next child
                                                continue;
                                            }
                                        }
                                        variable.Value = update.Value;
                                        WatchesChanged?.Invoke(new DebugSessionWatchesEventArgs(DebugSessionWatchesEventArgs.ActionEnum.Modified, watch, variable));
                                    }
                                    else {
                                        // error
                                    }
                                }
                            }
                            mDebugState = DebugSessionStateEnum.Stopped;
                            break;

                        case DebuggerStateChangedEventArgs.DebuggerStoppedReasonEnum.Exit:
                            mDebugState = DebugSessionStateEnum.Exited;
                            StateChanged?.Invoke(new DebugSessionStateChangedEventArgs(DebugSessionStateEnum.Exited, e.ExitCode));

                            // clean up internal variables
                            mRegisters = null;
                            mVariableStates.Clear();
                            break;
                    }
                    mLastFrame = e.Frame;
                    break;
            }
        }

        public DebugSessionStateEnum State {
            get {
                return mDebugState;
            }
        }

        public Frame CurrentFrame {
            get {
                return mLastFrame;
            }
        }

        public void Connect() {
            CompilerSet compilerSet = ConfigurationSingleton.Instance.DevCpp.Environment.GetDefaultCompilerSet();

            mDebugger.GdbExecutable = compilerSet.CompilerSetPrograms.Gdb;
            // We need to check if the project executable dir is not overwritten
            if (string.IsNullOrWhiteSpace(Project.OutputDirectory)) {
                mDebugger.WorkingDirectory = Project.OutputDirectory;
            }
            else {
                mDebugger.WorkingDirectory = Project.BaseDir;
            }
            
            mDebugState = DebugSessionStateEnum.Running;
            mDebugger.Start();
            mDebugger.SendCommand(new MIInputMessage() { Operation = "-gdb-version" });
            mDebugger.SendCommand(new MIInputMessage() {
                Operation = "set step-mode off"
            });

            // Then we need to check if output is overwritten
            if (Project.OverwriteOutput.Overwrite && !string.IsNullOrWhiteSpace(Project.OverwriteOutput.Output)) {
                mDebugger.SetExecutable(Project.OverwriteOutput.Output);
            }
            else {
                mDebugger.SetExecutable(Project.Output);
            }

            // let's skip standard include files
            // select and store all folders before submitting to debugger (we may have duplicated folders) 
            List<String> foldersToSkip = new List<String>();
            foreach (Build.Entities.Directory directory in compilerSet.CompilerSetDirectories.CppIncludesCollection.Concat(compilerSet.CompilerSetDirectories.CIncludesCollection.Concat(Project.ProjectDirectories.IncludesCollection))) {
                foldersToSkip.Add(directory.Name.ToPosix());

                // check for sub directories
                try {
                    var folders = System.IO.Directory.EnumerateDirectories(directory.Name, "*", SearchOption.AllDirectories);
                    foreach (var folder in folders) {
                        foldersToSkip.Add(folder.ToPosix());
                    }
                }
                catch {
                    // directory not found
                    // ignore
                }
            }

            foreach (string folder in foldersToSkip.Distinct().ToList()) {
                mDebugger.SendCommand(new MIInputMessage() {
                    Operation = string.Format("skip -gfi {0}/*", folder.Quote())
                });
            }

            mDebugger.SendCommand(new MIInputMessage() {
                Operation = "set disassembly-flavor att"
            });

            mBreakpoints.Clear();
        }

        public void Run() {
            mDebugger.Run();
        }

        public void Disconnect() {
            mDebugger.Release();

            // clean up event handlers
            if (StateChanged != null) {
                foreach (Delegate _delegate in StateChanged?.GetInvocationList()) {
                    StateChanged -= (DebugSessionStateChanged)_delegate;
                }
            }

            if (BackstackChanged != null) {
                foreach (Delegate _delegate in BackstackChanged?.GetInvocationList()) {
                    BackstackChanged -= (DebugSessionBackstackChanged)_delegate;
                }
            }

            if (LibraryLoaded != null) {
                foreach (Delegate _delegate in LibraryLoaded?.GetInvocationList()) {
                    LibraryLoaded -= (DebugSessionLibraryLoaded)_delegate;
                }
            }

            foreach (Watch watch in mWatches) {
                watch.State = WatchStateEnum.NotInitialized;
            }

            mDebugState = DebugSessionStateEnum.Idle;
        }

        public void RunUntil(string filename, int line) {
            mDebugger.RunToCursor(filename, line);
        }

        public void Next() {
            mDebugger.Next();
        }

        public void Continue() {
            mDebugger.Continue();
        }

        public void StepInto() {
            if (mDebugState == DebugSessionStateEnum.Stopped) {
                mDebugger.StepInto();
            }
        }

        public void StepOut() {
            mDebugger.StepOut();
        }

        public void Exit() {
            mDebugger.Exit();
        }

        public void Stop() {
            mDebugger.Terminate();
        }

        public Breakpoint SetBreakpoint(string filename, int line) {
            return mDebugger.SetBreakpoint(Path.GetFileName(filename), line);
        }

        public void UnsetBreakpoint(int number) {
            mDebugger.UnsetBreakpoint(number);
        }

        private Variable GetParent(Variable variable, string name) {
            if (variable == null) {
                return null;
            }

            if (variable.Name == name) {
                return variable;
            }

            foreach (Variable child in variable.Children) {
                Variable found = GetParent(child, name);
                if (found != null) {
                    return found;
                }
            }

            return null;
        }

        public Variable EvaluateExpression(string expression, bool isChild = false) {
            Variable evaluation;

            if (isChild) {
                List<Variable> variables = mDebugger.VarChildren(expression);

                string rootName = Variable.GetRootName(expression);

                string child = expression;
                Variable rootVariable = null;
                foreach (VariableState variable in mVariableStates) {
                    if (variable.Variable.Name.Equals(rootName)) {
                        rootVariable = variable.Variable;
                        break;
                    }
                }

                evaluation = GetParent(rootVariable, child);

                if (evaluation.Children.Count > 0) {
                    evaluation.Children.Clear();
                }
                evaluation.Children.AddRange(variables);
                return evaluation;
            }

            evaluation = mDebugger.VarCreate(expression);
            if (evaluation == null) {
                return null;
            }
            //mDebugger.VarFormat(evaluation);
            evaluation.DisplayName = expression;
            mVariableStates.Add(new VariableState() { State = VariableStateEnum.Created, Variable = evaluation });

            if (evaluation.GetNumberOfChildren() == 0) {
                //mDebugger.VarDelete(key);
                return evaluation;
            }
            else {
                string[] children = Variable.GetChildNames(evaluation.Name);
                if (children == null || children.Length == 0) {
                    List<Variable> variables = mDebugger.VarChildren(evaluation.Name);
                    evaluation.Children.AddRange(variables);
                }
                foreach (string child in children) {
                    List<Variable> variables = mDebugger.VarChildren(child);
                    evaluation.Children.AddRange(variables);
                }
            }

            return evaluation;
        }

        internal void CleanUpEvaluation(String key) {
            mDebugger.VarDelete(key);
        }

        public ObservableCollection<Watch> Watches {
            get {
                return mWatches;
            }
        }
    }
}
