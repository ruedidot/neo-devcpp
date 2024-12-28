using CliWrap;
using CliWrap.Builders;
using CliWrap.Exceptions;
using DevCpp.Build.Entities;
using DevCpp.Project;
using DevCpp.Project.Entities;
using DevCpp.Utils;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Build {

    public class CustomBuilder : IBuilder, IDisposable {

        private DevProject mProject = null;
        private CompilerSet mCompilerSet = null;

        public delegate void CompilerOutput(BuildMessage buildMessage);
        public event CompilerOutput CompilerOutputHandler;

        public delegate void BuildTerminated(int result);
        public event BuildTerminated BuildTerminatedHandler;

        public void SetProject(DevProject project) {
            mProject = project;
            //Validate();
        }

        public CompilerSet CompilerSet {
            get {
                return mCompilerSet;
            }
            set {
                mCompilerSet = value;
            }
        }

        /*
        public bool Validate() {
            Collection<CompilerSet> compilers = Configuration.ConfigurationSingleton.Instance.DevCpp.Environment.CompilerSetCollection;
            foreach (CompilerSet cs in compilers) {
                if (cs.Name.Equals(mProject.CompilerSetName)) {
                    mCompilerSet = cs;
                    break;
                }
            }

            if (mCompilerSet != null) { // compiler has been found; check for other files
                return ValidateBinary(mCompilerSet.CompilerSetPrograms.Gcc) ||
                    ValidateBinary(mCompilerSet.CompilerSetPrograms.Gpp) ||
                    ValidateBinary(mCompilerSet.CompilerSetPrograms.Make) ||
                    ValidateBinary(mCompilerSet.CompilerSetPrograms.DllWrap) ||
                    ValidateBinary(mCompilerSet.CompilerSetPrograms.Windres);
            }
            return false;
        }

        private bool ValidateBinary(string binary) {
            foreach (Entities.Directory directory in mCompilerSet.CompilerSetDirectories.BinariesCollection) {
                string b = Path.Combine(directory.Name, binary);
                FileInfo fi = new FileInfo(b);
                if (fi.Exists) {
                    return true;
                }
            }
            return false;
        }
        */

        public void Compile() {
            DoCompile();
        }

        public void Compile(string filename) {
            //DoCompile(filename);
        }

        public void Rebuild() {
            //DoRebuild();
        }

        public void Clean() {
            //DoClean();
        }

        public void SyntaxOnly() {
            //DoSyntaxOnly();
        }

        /*
        private async void DoSyntaxOnly() {
            await Task.Run(() => {
                Log("Building with " + mCompilerSet.Name);
                SetEnvironment();
                string makefile = PrepareMakefile(true);

                ProcessExecutor pe = new ProcessExecutor();
                pe.Filename = mCompilerSet.CompilerSetPrograms.Make;
                pe.WorkingDirectory = mProject.BaseDir;
                pe.Parameters = "-f " + makefile + " clean all";
                pe.ProcessOutput += Log;
                Log("Calling make (" + mCompilerSet.CompilerSetPrograms.Make + ") with target clean all");
                pe.Run();

                Log("Build terminated.");
                UnsetEnvironment();
                BuildFinished(pe.ExitCode);
            });
        }
        */

        /*
        private async void DoClean() {
            await Task.Run(() => {
                Log("Building with " + mCompilerSet.Name);
                SetEnvironment();
                string makefile = PrepareMakefile(false);

                string targets = "clean";
                if (mProject.UseCustomMakefile) {
                    targets = mProject.CustomMakefile.Clean;
                }

                ProcessExecutor pe = new ProcessExecutor();
                pe.Filename = mCompilerSet.CompilerSetPrograms.Make;
                pe.WorkingDirectory = mProject.BaseDir;
                pe.Parameters = "-f " + makefile + " " + targets;
                pe.ProcessOutput += Log;
                Log("Calling make (" + mCompilerSet.CompilerSetPrograms.Make + ") with target " + targets);
                pe.Run();

                Log("Build terminated.");
                UnsetEnvironment();
                BuildFinished(pe.ExitCode);
            });
        }
        */

        private async void DoCompile() {
            LogBuildOutput("Building with " + mCompilerSet.Name);
            SetEnvironment();
            string makefile = mProject.CustomMakefile.Filename.Quote();

            string targets = "all";

            /*
            EnvironmentVariablesBuilder builderEnvs = new EnvironmentVariablesBuilder();
            foreach (DevCpp.Build.Entities.Directory directory in
                mCompilerSet.CompilerSetDirectories.BinariesCollection) {
                builderEnvs.Set(directory.Name, directory.Name);//.Add(directory.Name);
            }
            */
            LogBuildOutput("Calling make (" + mCompilerSet.CompilerSetPrograms.Make + ") with target " + targets);

            CommandResult result;
            try {

                result = await Cli.Wrap(mCompilerSet.CompilerSetPrograms.Make)
                    .WithArguments("-f " + makefile + " " + targets)
                    .WithWorkingDirectory(mProject.BaseDir)
                    .WithStandardOutputPipe(PipeTarget.ToDelegate(LogBuildOutput))
                    .WithStandardErrorPipe(PipeTarget.ToDelegate(LogBuildOutput))
                    .ExecuteAsync();
                LogBuildOutput("Build terminated.");
                UnsetEnvironment();
                BuildFinished(result.ExitCode);
            }
            catch (CommandExecutionException) {
                Debug.WriteLine("Build failed.");
                // nothing
            }
        }

        /*
        private async void DoCompile(string filename) {
            await Task.Run(() => {
                if (mProject != null) {
                    string target = Path.ChangeExtension(filename, ".o");
                    Log("Building with " + mCompilerSet.Name);
                    SetEnvironment();
                    string makefile = PrepareMakefile(false);

                    string targets = "clean all";
                    if (mProject.UseCustomMakefile) {
                        targets = mProject.CustomMakefile.Build;
                    }

                    ProcessExecutor pe = new ProcessExecutor();
                    pe.Filename = mCompilerSet.CompilerSetPrograms.Make;
                    pe.WorkingDirectory = mProject.BaseDir;
                    pe.Parameters = "-f " + makefile + " " + targets;
                    pe.ProcessOutput += Log;
                    Log("Calling make (" + mCompilerSet.CompilerSetPrograms.Make + ") with target " + targets);
                    pe.Run();
                    Log("Build terminated.");
                    UnsetEnvironment();
                }
                else {
                    Log("Building with " + mCompilerSet.Name);
                    SetEnvironment();

                    ProcessExecutor pe = new ProcessExecutor();
                    pe.Filename = mCompilerSet.CompilerSetPrograms.Gcc;
                    pe.WorkingDirectory = Path.GetFullPath(filename);
                    pe.Parameters = "filename";
                    pe.ProcessOutput += Log;
                    Log("Calling gcc.exe (" + mCompilerSet.CompilerSetPrograms.Gcc + ")...");
                    pe.Run();
                    Log("Build terminated.");
                    UnsetEnvironment();
                    BuildFinished(pe.ExitCode);
                }
            });
        }
        */

        /*

        private async void DoRebuild() {
            await Task.Run(() => {
                Log("Building with " + mCompilerSet.Name);
                SetEnvironment();
                string makefile = PrepareMakefile(false);

                string targets = "clean all";
                if (mProject.UseCustomMakefile) {
                    targets = mProject.CustomMakefile.ReBuild;
                }
                ProcessExecutor pe = new ProcessExecutor();
                pe.Filename = mCompilerSet.CompilerSetPrograms.Make;
                pe.WorkingDirectory = mProject.BaseDir;
                pe.Parameters = "-f " + makefile + " " + targets;
                pe.ProcessOutput += Log;
                Log("Calling make (" + mCompilerSet.CompilerSetPrograms.Make + ") with target(s) " + targets);
                pe.Run();
                Log("Build terminated.");
                UnsetEnvironment();
                BuildFinished(pe.ExitCode);
            });
        }
        */

        private void SetEnvironment() {
            List<string> binaries = new List<string>();
            foreach (DevCpp.Build.Entities.Directory directory in
                mCompilerSet.CompilerSetDirectories.BinariesCollection) {
                binaries.Add(directory.Name);
            }
            Environment.Environment.SetApplicationPath(binaries.ToArray());
        }

        private void UnsetEnvironment() {
            Environment.Environment.RestoreApplicationPath();
        }

        private void LogBuildOutput(string message) {
            // encapsulate message into a BuildMessage object and dispatch as raw
            BuildMessage buildMessage = BuildMessage.ParseRaw(message);
            CompilerOutputHandler?.Invoke(buildMessage);
        }

        private void BuildFinished(int result) {
            BuildTerminatedHandler?.Invoke(result);
        }

        void System.IDisposable.Dispose() {
            CompilerOutputHandler = null;
        }
    }
}
