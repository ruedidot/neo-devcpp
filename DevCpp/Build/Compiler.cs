using DevCpp.Build.Entities;
using DevCpp.Build.Helper;
using DevCpp.Configuration;
using DevCpp.Project.Entities;
using DevCpp.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DevCpp.Build {
    public class Compiler : IBuilder {
        private DevProject mProject = null;
        private CompilerSet mCompilerSet = null;
        private bool mLogOutput = false;
        private string mLogOutputFolder = string.Empty;

        // Let's store the log output here before we dump to a file
        private StringBuilder mLogOutputBuilder = new StringBuilder();

        private BuildProgressEventArgs.BuildStageEnum mBuildStage = BuildProgressEventArgs.BuildStageEnum.Undefined;

        public delegate void CompilerOutput(BuildMessage buildMessage);
        public event CompilerOutput CompilerOutputHandler;

        public delegate void BuildProgress(BuildProgressEventArgs e);
        public event BuildProgress BuildProgressHandler;

        public delegate void BuildTerminated(int result);
        public event BuildTerminated BuildTerminatedHandler;

        private int mCompiledUnits = 0;
        private int mTotalSourceFiles = 0;

        private CancellationTokenSource mCancellationTokenSource;
        private CancellationToken mCancellationToken; 

        public Compiler() {
            mCancellationTokenSource = new CancellationTokenSource();
            mCancellationToken = mCancellationTokenSource.Token;
        }

        public void SetProject(DevProject project) {
            mProject = project;
            mTotalSourceFiles += mProject.UnitCollection.CountByAction(UnitActionEnum.Compile);
        }

        public bool LogOutput {
            get {
                return mLogOutput;
            }
            set {
                mLogOutput = value;
            }
        }

        public string LogOuputFolder {
            get {
                return mLogOutputFolder;
            }
            set {
                mLogOutputFolder = value;
            }
        }

        public CompilerSet CompilerSet {
            set {
                mCompilerSet = value;
            }
        }

        public bool Validate() {
            if (mCompilerSet != null) { // compiler has been found; check for other files
                return ValidateBinary(mCompilerSet.CompilerSetPrograms.Gcc) &&
                    ValidateBinary(mCompilerSet.CompilerSetPrograms.Gpp) &&
                    ValidateBinary(mCompilerSet.CompilerSetPrograms.Make) &&
                    ValidateBinary(mCompilerSet.CompilerSetPrograms.DllWrap) &&
                    ValidateBinary(mCompilerSet.CompilerSetPrograms.Archive) &&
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

        public void Cancel() {
            mCancellationTokenSource.Cancel(true);
        }

        public void Compile() {
            // Check directories and create them if needed (executable and object files)
            ValidateOutputDirectories();
            DoCompile(false);
        }

        public void Rebuild() {
            // Check directories and create them if needed (executable and object files)
            ValidateOutputDirectories();
            DoCompile(true);
        }

        private void ValidateOutputDirectories() {

            // TODO: We are ignoring errors for now
            if (!string.IsNullOrWhiteSpace(mProject.OutputDirectory)) {
                string outputDirectory = "";
                if (Util.IsPathFullyQualified(mProject.OutputDirectory)) {
                    outputDirectory = mProject.OutputDirectory;
                }
                else {
                    outputDirectory = Path.Combine(mProject.BaseDir, mProject.OutputDirectory);
                }
                if (!System.IO.Directory.Exists(outputDirectory)) {
                    System.IO.Directory.CreateDirectory(outputDirectory);
                }
            }

            if (!string.IsNullOrWhiteSpace(mProject.ObjectFilesOutputDirectory)) {
                string objectFilesOutputDirectory = "";
                if (Util.IsPathFullyQualified(mProject.ObjectFilesOutputDirectory)) {
                    objectFilesOutputDirectory = mProject.ObjectFilesOutputDirectory;
                }
                else {
                    objectFilesOutputDirectory = Path.Combine(mProject.BaseDir, mProject.ObjectFilesOutputDirectory);
                }
                if (!System.IO.Directory.Exists(objectFilesOutputDirectory)) {
                    System.IO.Directory.CreateDirectory(objectFilesOutputDirectory);
                }
            }
        }

        public async void Clean() {
            await Task.Run(() => {
                int build = -1;

                LogBuildOutput("Build started");
                DoBuildProgressEvent(BuildProgressEventArgs.BuildStageEnum.Started, 0.0F);
                SetEnvironment();

                DoBuildProgressEvent(BuildProgressEventArgs.BuildStageEnum.Cleaning, 2.0F);
                build = DoClean();

                DoBuildProgressEvent(BuildProgressEventArgs.BuildStageEnum.Finished, 100.0F, build);
                if (build == 0) {
                    LogBuildOutput("Build terminated.");
                }
                else {
                    LogBuildOutput("Build failed (exit code " + build + ")");
                }
                DoBuildFinishedEvent(build);
                UnsetEnvironment();
            });
        }

        private int DoClean() {
            LogBuildOutput("Cleaning up files...");

            // Clean up all object files
            string objectFilesDirectory = mProject.GetObjectFilesOutputDirectory();
            DirectoryInfo di = new DirectoryInfo(objectFilesDirectory);
            foreach (FileInfo fiObject in di.EnumerateFiles("*.o", SearchOption.AllDirectories)) {
                try {
                    LogBuildOutput(fiObject.Name);
                    fiObject.Delete();
                }
                catch {
                    return -1;
                }
            }

            // Clean up res (binary rc) files
            foreach (FileInfo fiResourceObject in di.EnumerateFiles("*.res", SearchOption.AllDirectories)) {
                try {
                    LogBuildOutput(fiResourceObject.Name);
                    fiResourceObject.Delete();
                }
                catch {
                    return -1;
                }
            }

            // Clean up output (.exe, .dll, .a/lib) files
            string output = mProject.GetOutputFilename();
            FileInfo fiOutput = new FileInfo(output);
            if (fiOutput.Exists) {
                try {
                    LogBuildOutput(fiOutput.Name);
                    fiOutput.Delete();
                }
                catch {
                    return -1;
                }
            }
            LogBuildOutput("Cleaning done.");
            return 0;
        }

        private string GetGppIncludes() {
            string includes = "";
            foreach (DevCpp.Build.Entities.Directory de in mCompilerSet.CompilerSetDirectories.CppIncludesCollection) {
                includes += "-I\"" + de.Name + "\" ";
            }
            if (mProject != null && mProject.ProjectDirectories != null) {
                foreach (DevCpp.Build.Entities.Directory de in mProject.ProjectDirectories.IncludesCollection) {
                    includes += "-I\"" + de.Name + "\" ";
                }
            }
            return includes;
        }

        private string GetPrivateResourcesObject(Unit resourcesUnit) {
            string res = "";
            if (resourcesUnit.IsResource) {
                res += Path.ChangeExtension(resourcesUnit.Filename, ".res");
            }
            return res;
        }

        private string GetGccIncludes() {
            string includes = "";
            foreach (DevCpp.Build.Entities.Directory de in mCompilerSet.CompilerSetDirectories.CIncludesCollection) {
                includes += "-I\"" + de.Name + "\" ";
            }
            if (mProject?.ProjectDirectories != null) {
                foreach (DevCpp.Build.Entities.Directory de in mProject.ProjectDirectories.IncludesCollection) {
                    includes += "-I\"" + de.Name + "\" ";
                }
            }
            return includes;
        }

        private string GetGppFlags() {
            bool debug = mCompilerSet.CompilerSetOptions.LinkerOptions.Debugging;

            return StringExtensions.JoinNoEmpty(" ", new string[] {
                mCompilerSet.CompilerSetOptions.CppCompilerOptions.GetFlags(),
                (debug == true ? "-g3" : ""),
                mCompilerSet.CompilerSetOptions.CodeGenerationOptions.GetFlags(),
                mCompilerSet.CompilerSetOptions.OptimizationOptions.GetFlags(),
                string.IsNullOrEmpty(mProject?.CppCompilerParameters) ? "" : mProject?.CppCompilerParameters,
                mCompilerSet.UseCompilerArguments ? mCompilerSet.CompilerArguments : ""
            });
        }

        private string GetGccFlags() {
            bool debug = mCompilerSet.CompilerSetOptions.LinkerOptions.Debugging;

            return StringExtensions.JoinNoEmpty(" ", new string[] {
                mCompilerSet.CompilerSetOptions.CCompilerOptions.GetFlags(),
                (debug == true ? "-g3" : ""),
                mCompilerSet.CompilerSetOptions.CodeGenerationOptions.GetFlags(),
                mCompilerSet.CompilerSetOptions.OptimizationOptions.GetFlags(),
                string.IsNullOrEmpty(mProject?.CCompilerParameters) ? "" : mProject?.CCompilerParameters,
                mCompilerSet.UseCompilerArguments ? mCompilerSet.CompilerArguments : ""
            });
        }

        private string GetLinkerFlags() {
            string linker = "";
            if (!String.IsNullOrWhiteSpace(mCompilerSet.LinkerArguments)) {
                linker = mCompilerSet.LinkerArguments + " ";
            }
            linker += mCompilerSet.CompilerSetOptions.LinkerOptions.GetFlags();
            return linker.Trim();
        }

        private string PrepareObjectFile(string source, bool resource) {
            string obj = resource == false ? Path.ChangeExtension(source, ".o") : Path.ChangeExtension(source, ".res");
            obj = Util.ToPosix(obj).Quote();
            return obj;
        }

        private bool IsModified(Unit unit) {
            // get original source file complete path
            FileInfo sourceFile = new FileInfo(unit.FullPath);

            // check if file object has been created
            string objectFilename = Path.ChangeExtension(unit.FullPath, ".o");
            FileInfo objectFile = new FileInfo(objectFilename);
            if (objectFile.Exists) {
                // object file exists, so check timestamp
                DateTime sourceDateTime = sourceFile.LastWriteTimeUtc;
                DateTime objectDateTime = objectFile.LastWriteTimeUtc;

                if (sourceDateTime.CompareTo(objectDateTime) >= 0) {
                    return true;
                }
                else {
                    return false;
                }
            }
            return true;
        }

        private int DoCompileFile(Unit unit, bool rebuild = false) {
            string parameters = "";
            bool isCpp = mProject.IsCpp;
            string executable = "";

            // get original source file complete path
            FileInfo sourceFile = new FileInfo(unit.FullPath);

            // check if file object has been created
            string objectFilename = Path.ChangeExtension(unit.FullPath, ".o");
            FileInfo objectFile = new FileInfo(objectFilename);
            if (objectFile.Exists && !rebuild) {
                // object file exists, so check timestamp
                DateTime sourceDateTime = sourceFile.LastWriteTimeUtc;
                DateTime objectDateTime = objectFile.LastWriteTimeUtc;

                if (sourceDateTime.CompareTo(objectDateTime) < 0) {
                    return 0;
                }
            }

            if (unit.IsResource) {
                executable = mCompilerSet.CompilerSetPrograms.Windres;

                string res;
                if (string.IsNullOrWhiteSpace(mProject.ObjectFilesOutputDirectory)) {
                    res = PrepareObjectFile(Path.Combine(unit.RelativePath, unit.Filename), true);
                }
                else {
                    res = PrepareObjectFile(Path.Combine(mProject.ObjectFilesOutputDirectory, unit.Filename), true);
                }
                string source = Path.Combine(unit.RelativePath, unit.Filename);
                source = Util.ToPosix(source);

                parameters = string.Format("-i {0} --input-format=rc -o {1} -O coff --target=pe-i386", source, res); // here, we are forcing 32bit compilation
                string includes = "";
                foreach (DevCpp.Build.Entities.Directory di in mProject.ProjectDirectories.ResourcesCollection) {
                    // check if include path has spaces within it (windres bug)
                    string path = Util.ToPosix(di.Name);
                    if (path.Contains(' ')) {
                        StringBuilder sb = new StringBuilder(256); // buffer size 256
                        Win32.NativeWin32.GetShortPathName(path, sb, sb.Capacity);
                        path = sb.ToString();
                    }
                    includes += " --include-dir " + path;
                }
                parameters += includes;
            }
            else if (unit.DoCompile && (unit.Type == UnitTypeEnum.CSource || unit.Type == UnitTypeEnum.CppSource)) {
                executable = isCpp ? mCompilerSet.CompilerSetPrograms.Gpp : mCompilerSet.CompilerSetPrograms.Gcc;

                string obj;
                if (string.IsNullOrWhiteSpace(mProject.ObjectFilesOutputDirectory)) {
                    obj = PrepareObjectFile(Path.Combine(unit.RelativePath, unit.Filename), false);
                }
                else {
                    obj = PrepareObjectFile(Path.Combine(mProject.ObjectFilesOutputDirectory, unit.Filename), false);
                }

                string source = Path.Combine(unit.RelativePath, unit.Filename);
                source = Util.ToPosix(source).Quote();

                parameters = StringExtensions.JoinNoEmpty(" ", new string[] {
                    string.Format("-c {0}", source),
                    string.Format("-o {0}", obj),
                    isCpp ? GetGppFlags() : GetGccFlags(),
                    isCpp ? GetGppIncludes() : GetGccIncludes()
                });
            }
            else {
                return 0;
            }

            ProcessExecutor pe = new ProcessExecutor();
            pe.Filename = executable;
            pe.WorkingDirectory = mProject.BaseDir;
            pe.Parameters = parameters;
            pe.ProcessOutput += DoBuildOutputEvent;

            LogBuildOutput(string.Format("{0} {1}",
                executable,
                parameters));

            // touch source file
            sourceFile.LastWriteTimeUtc = DateTime.UtcNow;
            pe.Run();

            return pe.ExitCode;
        }

        private int DoLink(Unit privateResourcesUnit) {
            string parameters = "";
            string executable = string.Empty;

            string objects = GetLinkingObjects(privateResourcesUnit == null ? false : true);
            string output = GetBinary();
            string libraries = GetLibraries();
            string flags = GetLinkerFlags();

            if (mProject.ProjectType == ProjectTypeEnum.DLL) {
                bool isCpp = mProject.IsCpp;
                executable = isCpp ? mCompilerSet.CompilerSetPrograms.Gpp : mCompilerSet.CompilerSetPrograms.Gcc;
                string importLib = string.Concat("lib", Path.ChangeExtension(output, ".lib"));
                parameters = string.Format("-shared -o {0} {1} -Wl,--out-implib,{2} {3} {4}", output.Quote(), objects, importLib.Quote(), flags, libraries);
            }
            else if (mProject.ProjectType == ProjectTypeEnum.Lib) {
                executable = mCompilerSet.CompilerSetPrograms.Archive;
                string importLib = string.Concat("lib", output);
                parameters = string.Format("-rc {0} {1}", importLib.Quote(), objects);
            }
            else {
                bool isCpp = mProject.IsCpp;
                executable = isCpp ? mCompilerSet.CompilerSetPrograms.Gpp : mCompilerSet.CompilerSetPrograms.Gcc;

                if (privateResourcesUnit != null) {
                    string privateObjects = GetPrivateResourcesObject(privateResourcesUnit);
                    parameters = string.Format("{0} {1} -o {2} {3} {4}", privateObjects, objects, output.Quote(), libraries, flags);
                }
                else {
                    parameters = string.Format("{0} -o {1} {2} {3}", objects, output.Quote(), libraries, flags);
                }
            }

            ProcessExecutor pe = new ProcessExecutor();
            pe.Filename = executable;
            pe.WorkingDirectory = mProject.BaseDir;
            pe.Parameters = parameters;
            pe.ProcessOutput += DoBuildOutputEvent;

            LogBuildOutput(string.Format("{0} {1}",
               executable,
               parameters));

            pe.Run();
            return pe.ExitCode;
        }

        private string GetLinkingObjects(bool hasPrivateResource) {
            string objs = "";
            var sorted = mProject.UnitCollection;
            List<string> toLink = new List<string>();

            // get .o object files
            foreach (Unit unit in sorted) {
                string o;
                if (unit.DoCompile && (unit.Type == UnitTypeEnum.CSource || unit.Type == UnitTypeEnum.CppSource)) {
                    if (string.IsNullOrWhiteSpace(mProject.ObjectFilesOutputDirectory)) {
                        o = PrepareObjectFile(Path.Combine(unit.RelativePath, unit.Filename), false);
                    }
                    else {
                        o = PrepareObjectFile(Path.Combine(mProject.ObjectFilesOutputDirectory, unit.Filename), false);
                    }
                    toLink.Add(o);
                }
            }

            // get .res object files if private_resource has NOT been generated
            if (!hasPrivateResource) {
                foreach (Unit unit in mProject.UnitCollection) {
                    if (unit.IsResource) {
                        string res = PrepareObjectFile(Path.Combine(unit.RelativePath, unit.Filename), true);
                        //Path.ChangeExtension(unit.Filename, ".res").Quote();
                        toLink.Add(res);
                    }
                }
            }
            objs = string.Join(" ", toLink);
            return objs;
        }

        private string GetLibraries() {
            string libs = "";
            foreach (DevCpp.Build.Entities.Directory de in mCompilerSet.CompilerSetDirectories.LibrariesCollection) {
                libs += "-L\"" + de.Name + "\" ";
            }
            if (mProject?.ProjectDirectories != null) {
                foreach (DevCpp.Build.Entities.Directory de in mProject.ProjectDirectories.LibrariesCollection) {
                    libs += "-L\"" + de.Name + "\" ";
                }
            }
            libs += mProject?.LinkerParameters;

            if (mProject?.ProjectType == ProjectTypeEnum.GUI) {
                libs += " -mwindows";
            }
            return libs.Trim();
        }

        private string GetBinary() {
            if (Util.IsPathFullyQualified(mProject.GetOutputFilename())) {
                return Util.ToPosix(Util.GetRelativePath(mProject.BaseDir, mProject.GetOutputFilename()));
            }
            return Util.ToPosix(mProject.GetOutputFilename());
        }

        private async void DoCompile(bool rebuild) {
            try {
                await Task.Run(() => {
                    int build = -1;
                    Unit privateResourcesUnit = null;

                    // rational for build completion and progress
                    // build start = 0%
                    // build cleaning = 2%
                    // build resourcing = 96% * number of resource units / number of units
                    // build compiling = 96% * number of c/c++ units / number of units
                    // build linking = 98%
                    // build finished = 100%

                    mCancellationToken.ThrowIfCancellationRequested();

                    LogBuildOutput("Build started");
                    DoBuildProgressEvent(BuildProgressEventArgs.BuildStageEnum.Started, 0.0F);
                    SetEnvironment();

                    if (rebuild) {
                        DoBuildProgressEvent(BuildProgressEventArgs.BuildStageEnum.Cleaning, 2.0F);
                        build = DoClean();
                    }
                    else {
                        build = 0;
                    }

                    if (build == 0) {
                        LogBuildOutput("Building resources...");
                        // do we have a private resource to be generated? (we only support application icon and version info for now)
                        if (mProject.Icon != null || (mProject.IncludeVersionInfo == true && mProject.VersionInfo != null)) {
                            string privateResources = BuildHelper.CreatePrivateResource(mProject);
                            privateResourcesUnit = Unit.UnitHelper.CreateFrom(privateResources, mProject.BaseDir);
                            DoBuildProgressEvent(privateResourcesUnit.Filename, BuildProgressEventArgs.BuildStageEnum.Resourcing);
                            build = DoCompileFile(privateResourcesUnit);
                        }
                    }

                    if (build == 0 && privateResourcesUnit == null) {
                        foreach (Unit unit in mProject.UnitCollection) {
                            if (unit.IsResource) {
                                mCompiledUnits++;
                                DoBuildProgressEvent(unit.Filename, BuildProgressEventArgs.BuildStageEnum.Resourcing);
                                build = DoCompileFile(unit);
                                if (build != 0) {
                                    break;
                                }
                            }
                        }
                    }

                    if (build == 0) {
                        LogBuildOutput("Compiling files...");
                        foreach (Unit unit in mProject.UnitCollection) {
                            mCancellationToken.ThrowIfCancellationRequested();
                            if (!unit.IsResource && unit.DoCompile) {
                                mCompiledUnits++;
                                DoBuildProgressEvent(unit.Filename, BuildProgressEventArgs.BuildStageEnum.Compiling);
                                build = DoCompileFile(unit, rebuild);
                                if (build != 0) {
                                    break;
                                }
                            }
                        }
                    }

                    if (build == 0) {
                        LogBuildOutput("Linking...");
                        DoBuildProgressEvent(BuildProgressEventArgs.BuildStageEnum.Linking, 98.0F);
                        build = DoLink(privateResourcesUnit);
                    }

                    DoBuildProgressEvent(BuildProgressEventArgs.BuildStageEnum.Finished, 100.0F, build);
                    if (build == 0) {
                        LogBuildOutput("Build terminated.");
                    }
                    else {
                        LogBuildOutput("Build failed (exit code " + build + ").");
                    }
                }, mCancellationTokenSource.Token);
            }
            catch (OperationCanceledException e) {
#if DEBUG
                Console.WriteLine(string.Format("Build cancelled ({0}).", e.Message));
#endif
                DoBuildProgressEvent(BuildProgressEventArgs.BuildStageEnum.Cancelled, 100.0F, -1); // -1 build cancelled
                LogBuildOutput("Build cancelled.");
            }
            finally {
                mCancellationTokenSource.Dispose();
                DoBuildFinishedEvent(-1); // -1 build cancelled
                UnsetEnvironment();
            }
        }

        private void SetEnvironment() {
#if DEBUG
            Console.WriteLine("Set environment");
#endif
            List<string> binaries = new List<string>();
            foreach (DevCpp.Build.Entities.Directory directory in
                mCompilerSet.CompilerSetDirectories.BinariesCollection) {
                binaries.Add(directory.Name);
            }
            Environment.Environment.SetApplicationPath(binaries.ToArray());
        }

        private void UnsetEnvironment() {
#if DEBUG
            Console.WriteLine("Unset environment");
#endif
            Environment.Environment.RestoreApplicationPath();
        }

        private void DoBuildProgressEvent(string filename, BuildProgressEventArgs.BuildStageEnum stage) {
            mBuildStage = stage;
            BuildProgressEventArgs eventArgs = new BuildProgressEventArgs(filename, ((float)(96 * mCompiledUnits) / (float)mTotalSourceFiles) + 2, stage);
            BuildProgressHandler?.Invoke(eventArgs);
        }

        private void DoBuildProgressEvent(BuildProgressEventArgs.BuildStageEnum stage, float progress) {
            mBuildStage = stage;
            BuildProgressEventArgs eventArgs = new BuildProgressEventArgs(stage, progress);
            BuildProgressHandler?.Invoke(eventArgs);
        }

        private void DoBuildProgressEvent(BuildProgressEventArgs.BuildStageEnum stage, float progress, int result) {
            mBuildStage = stage;
            BuildProgressEventArgs eventArgs = new BuildProgressEventArgs(stage, progress, result);
            BuildProgressHandler?.Invoke(eventArgs);
        }

        private void LogBuildOutput(string message) {
            // encapsulate message into a BuildMessage object and dispatch as raw
            BuildMessage buildMessage = BuildMessage.ParseRaw(message);
            CompilerOutputHandler?.Invoke(buildMessage);

            // Then, log the output to the specified filename, if enabled
            if (mLogOutput == true) {
                mLogOutputBuilder.AppendLine(message);
            }
        }

        private void DoBuildOutputEvent(string message) {
            BuildMessage buildMessage = null;
            if (mBuildStage == BuildProgressEventArgs.BuildStageEnum.Compiling) {
                buildMessage = BuildMessage.ParseGcc(message);
            }
            else if (mBuildStage == BuildProgressEventArgs.BuildStageEnum.Linking) {
                buildMessage = BuildMessage.ParseLinker(message);
            }
            else if (mBuildStage == BuildProgressEventArgs.BuildStageEnum.Resourcing) {
                buildMessage = BuildMessage.ParseWindres(message);
            }
            else {
                buildMessage = BuildMessage.ParseRaw(message);
            }
            CompilerOutputHandler?.Invoke(buildMessage);
        }

        private void DoBuildFinishedEvent(int result) {
            
            // Dispatch event and...
            BuildTerminatedHandler?.Invoke(result);

            // Dump to log file if enabled
            if (mLogOutput == true) {
                string logOutputFilename = "";
                if (string.IsNullOrWhiteSpace(mLogOutputFolder)) {
                    logOutputFilename = Path.Combine(mProject.BaseDir, Constants.LogOutputFilename);
                }
                else {
                    if (Util.IsPathFullyQualified(mLogOutputFolder)) {
                        logOutputFilename = Path.Combine(mLogOutputFolder, Constants.LogOutputFilename);
                    }
                    else {
                        logOutputFilename = Path.Combine(mProject.BaseDir, mLogOutputFolder, Constants.LogOutputFilename);
                    }
                }
                try {
                    if (!System.IO.File.Exists(Path.GetDirectoryName(logOutputFilename))) {
                        System.IO.Directory.CreateDirectory(Path.GetDirectoryName(logOutputFilename));
                    }
                    System.IO.File.WriteAllText(logOutputFilename, mLogOutputBuilder.ToString());
                }
                catch (Exception) {
                    // We just ignore the exception (and no log file will be created)
                }
            }
        }

        public void Compile(string filename) {
            throw new NotImplementedException();
        }

        public void SyntaxOnly() {
            throw new NotImplementedException();
        }
    }
}
