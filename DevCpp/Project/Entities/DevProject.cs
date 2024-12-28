using DevCpp.Build.Entities;
using DevCpp.Project.User;
using DevCpp.Utils;
using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.Serialization;

namespace DevCpp.Project.Entities {

    [DataContract(Namespace = "")]
    [KnownType(typeof(CompilerSetEnum))]
    [Serializable()]
    public class DevProject : INotifyPropertyChanged {

        private string mVersion = "1.0";
        private string mProjectName = "";
        private string mBaseDir;
        private string mProjectFilename;
        private string mOutput;
        private string mOutputDirectory;
        private OverwriteOutput mOverwriteOutput;
        private string mObjectFilesOutputDirectory;
        private LogOutput mLogOutput;

        private ProgramParameters mParameters;
        private ProjectTypeEnum mProjectType;
        private string mIcon;

        private FolderCollection mFolders = new FolderCollection();
        private UnitCollection mUnits = new UnitCollection();

        private CompilerSetEnum mCompilerSet;
        private ProjectDirectories mProjectDirectories;

        private CustomMakefile mCustomMakefile;

        private bool mIsCpp;

        private string mCCompilerParameters;
        private string mCppCompilerParameters;
        private string mLinkerParameters;

        private bool mIncludeVersionInfo;
        private VersionInfo mVersionInfo = new VersionInfo();

        private bool mDirty;

        private UserOptions mUserOptions;

        public event PropertyChangedEventHandler PropertyChanged;

        [DataMember()]
        public string Version {
            get {
                return mVersion;
            }
            private set {
                mVersion = value;
            }
        }

        [DataMember()]
        public string ProjectName {
            get {
                return mProjectName;
            }
            set {
                mProjectName = value;
                RaisePropertyChanged("ProjectName");
            }
        }

        public string BaseDir {
            get {
                return mBaseDir;
            }
            set {
                mBaseDir = value;
            }
        }

        [DataMember()]
        public string FileName {
            get {
                return mProjectFilename;
            }
            set {
                mProjectFilename = value;
            }
        }

        [DataMember()]
        public string Output {
            get {
                return mOutput;
            }
            set {
                mOutput = value;
            }
        }

        [DataMember(EmitDefaultValue = false)]
        public string OutputDirectory {
            get {
                return mOutputDirectory;
            }
            set {
                mOutputDirectory = value;
                RaisePropertyChanged("OutputDirectory");
            }
        }

        // Helper methods
        public string GetOutputFilename() {

            if (mOverwriteOutput.Overwrite && !string.IsNullOrWhiteSpace(mOverwriteOutput.Output)) { // Overwrite output file
                if (!string.IsNullOrWhiteSpace(mOutputDirectory)) {
                    return Path.Combine(mOutputDirectory, mOverwriteOutput.Output);
                }
                return Path.Combine(mBaseDir, mOverwriteOutput.Output);
            }
            if (string.IsNullOrWhiteSpace(mOutput)) {
                switch (mProjectType) {
                    case ProjectTypeEnum.GUI:
                    case ProjectTypeEnum.Console:
                        mOutput = Path.ChangeExtension(mProjectFilename, ".exe");
                        break;
                    case ProjectTypeEnum.DLL:
                        mOutput = Path.ChangeExtension(mProjectFilename, ".dll");
                        break;
                    case ProjectTypeEnum.Lib:
                        mOutput = Path.ChangeExtension(mProjectFilename, ".lib");
                        break;
                    default:
                        break;
                }
            }

            if (!string.IsNullOrWhiteSpace(mOutputDirectory)) {
                return Path.Combine(mOutputDirectory, mOutput); 
            }
            return Path.Combine(mBaseDir, mOutput);
        }

        public string GetObjectFilesOutputDirectory() {
            if (string.IsNullOrWhiteSpace(mObjectFilesOutputDirectory)) {
                return mBaseDir;
            }
            else {
                if (Util.IsPathFullyQualified(mObjectFilesOutputDirectory)) {
                    return mObjectFilesOutputDirectory;
                }
                else {
                    return Path.Combine(mBaseDir, mObjectFilesOutputDirectory);
                }
            }
        }

        [DataMember(EmitDefaultValue = false)]
        public OverwriteOutput OverwriteOutput {
            get {
                return mOverwriteOutput;
            }
            set {
                mOverwriteOutput = value;
            }
        }

        [DataMember(EmitDefaultValue = false)]
        public string ObjectFilesOutputDirectory {
            get {
                return mObjectFilesOutputDirectory;
            }
            set {
                mObjectFilesOutputDirectory = value;
                RaisePropertyChanged("ObjectFilesOutputDirectory");
            }
        }

        [DataMember()]
        public LogOutput LogOutput {
            get {
                return mLogOutput;
            }
            set {
                mLogOutput = value;
            }
        }

        [DataMember(EmitDefaultValue = false)]
        public ProgramParameters ExecuteParameters {
            get {
                return mParameters;
            }
            set {
                mParameters = value;
            }
        }

        [DataMember()]
        public ProjectTypeEnum ProjectType {
            get {
                return mProjectType;
            }
            set {
                mProjectType = value;
            }
        }

        [DataMember()]
        public bool IsCpp {
            get {
                return mIsCpp;
            }
            set {
                mIsCpp = value;
            }
        }

        [DataMember(EmitDefaultValue = false)]
        public string Icon {
            get {
                return mIcon;
            }
            set {
                mIcon = value;
            }
        }

        [DataMember(Name = "Folders", EmitDefaultValue = false)]
        public FolderCollection FolderCollection {
            get {
                return mFolders;
            }
            set {
                mFolders = value;
            }
        }

        [DataMember(Name = "Units")]
        public UnitCollection UnitCollection {
            get {
                return mUnits;
            }
            set {
                mUnits = value;
            }
        }

        [DataMember(EmitDefaultValue = false)]
        public CompilerSetEnum Compiler {
            get {
                return mCompilerSet;
            }
            set {
                mCompilerSet = value;
            }
        }

        [DataMember(EmitDefaultValue = false)]
        public ProjectDirectories ProjectDirectories {
            get {
                return mProjectDirectories;
            }
            set {
                mProjectDirectories = value;
            }
        }

        [DataMember()]
        public string CCompilerParameters {
            get {
                return mCCompilerParameters;
            }
            set {
                mCCompilerParameters = value;
            }
        }

        [DataMember()]
        public string CppCompilerParameters {
            get {
                return mCppCompilerParameters;
            }
            set {
                mCppCompilerParameters = value;
            }
        }

        [DataMember()]
        public string LinkerParameters {
            get {
                return mLinkerParameters;
            }
            set {
                mLinkerParameters = value;
                RaisePropertyChanged("LinkerParameters");
            }
        }

        [DataMember()]
        public CustomMakefile CustomMakefile {
            get {
                return mCustomMakefile;
            }
            set {
                mCustomMakefile = value;
            }
        }

        [DataMember()]
        public bool IncludeVersionInfo {
            get {
                return mIncludeVersionInfo;
            }
            set {
                mIncludeVersionInfo = value;
            }
        }

        [DataMember()]
        public VersionInfo VersionInfo {
            get {
                return mVersionInfo;
            }
            set {
                mVersionInfo = value;
            }
        }

        private void RaisePropertyChanged(string propertyName) {
            var handler = PropertyChanged;
            if (handler != null) {
                handler(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        public bool IsDirty {
            get {
                return mDirty;
            }
            set {
                mDirty = value;
            }
        }

        public UserOptions UserOptions {
            get {
                return mUserOptions;
            }
            set {
                mUserOptions = value;
            }
        }

        [OnDeserializing()]
        private void OnDeserializing(StreamingContext context) {
            if (mProjectDirectories == null) {
                mProjectDirectories = new ProjectDirectories();
            }
            if (mUnits == null) {
                mUnits = new UnitCollection();
            }
            if (mFolders == null) {
                mFolders = new FolderCollection();
            }
            if (mParameters == null) {
                mParameters = new ProgramParameters();
            }
            if (mCompilerSet != CompilerSetEnum.TDMGCC32_5_1_0) {
                mCompilerSet = CompilerSetEnum.TDMGCC32_5_1_0;
            }
            if (mOverwriteOutput == null) {
                mOverwriteOutput = new OverwriteOutput();
                mOverwriteOutput.Overwrite = false;
                mOverwriteOutput.Output = "";
            }
            if (mLogOutput == null) {
                mLogOutput = new LogOutput();
                mLogOutput.Enabled = false;
                mLogOutput.LogDirectory = "";
            }
        }

        [OnDeserialized()]
        private void OnDeserialized(StreamingContext context) {
            if (Compiler != CompilerSetEnum.TDMGCC32_5_1_0) {
                mCompilerSet = CompilerSetEnum.TDMGCC32_5_1_0;
            }
            if (mVersionInfo == null) {
                mVersionInfo = new VersionInfo();
            }
            if (UserOptions == null) {
                mUserOptions = new UserOptions();
			}
            if (mLogOutput == null) {
                mLogOutput = new LogOutput();
                mLogOutput.Enabled = false;
                mLogOutput.LogDirectory = "";
            }
            if (mOverwriteOutput == null) {
                mOverwriteOutput = new OverwriteOutput();
                mOverwriteOutput.Overwrite = false;
                mOverwriteOutput.Output = "";
            }
            if (mCustomMakefile == null) {
                mCustomMakefile = new CustomMakefile();
            }
        }
    }
}
