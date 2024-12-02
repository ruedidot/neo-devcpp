using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.Serialization;

namespace DevCpp.Build.Entities {
    [DataContract(Namespace = "")]
    [Serializable()]
    public class CompilerSet : INotifyPropertyChanged {
        private CompilerSetEnum mCompilerType;
        private bool mIsNative;
        private string mCompilerName;
        private bool mUseCompilerArguments;
        private string mCompilerArguments;
        private bool mUseLinkerArguments;
        private string mLinkerArguments;
        private CompilerSetOptions mOptions = new CompilerSetOptions();
        private CompilerSetDirectories mDirectories = new CompilerSetDirectories();
        private CompilerSetPrograms mPrograms = new CompilerSetPrograms();

        [field: NonSerialized()]
        public event PropertyChangedEventHandler PropertyChanged;

        public CompilerSet() {
        }

        [DataMember()]
        public CompilerSetEnum Compiler {
            get {
                return mCompilerType;
            }
            set {
                mCompilerType = value;
            }
        }

        public bool IsNative {
            get {
                return mIsNative;
            }
            set {
                mIsNative = value;
            }
        }

        [DataMember()]
        public string Name {
            get {
                return mCompilerName;
            }
            set {
                mCompilerName = value;
            }
        }

        [DataMember()]
        public bool UseCompilerArguments {
            get {
                return mUseCompilerArguments;
            }
            set {
                mUseCompilerArguments = value;
            }
        }

        [DataMember()]
        public string CompilerArguments {
            get {
                return mCompilerArguments;
            }
            set {
                mCompilerArguments = value;
            }
        }

        [DataMember()]
        public bool UseLinkerArguments {
            get {
                return mUseLinkerArguments;
            }
            set {
                mUseLinkerArguments = value;
            }
        }

        [DataMember()]
        public string LinkerArguments {
            get {
                return mLinkerArguments;
            }
            set {
                mLinkerArguments = value;
            }
        }

        [DataMember()]
        public CompilerSetOptions CompilerSetOptions {
            get {
                return mOptions;
            }
            set {
                mOptions = value;
            }
        }

        [DataMember()]
        public CompilerSetDirectories CompilerSetDirectories {
            get {
                return mDirectories;
            }
            set {
                mDirectories = value;
            }
        }

        [DataMember(EmitDefaultValue = false)]
        public CompilerSetPrograms CompilerSetPrograms {
            get {
                return mPrograms;
            }
            set {
                mPrograms = value;
            }
        }

        private void RaisePropertyChanged(string propertyName) {
            var handler = PropertyChanged;
            if (handler != null) {
                handler(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        [OnDeserializing]
        private void OnDeserializing(StreamingContext context) {
            // override user preferences (legacy)
            mPrograms = new CompilerSetPrograms();
        }

        [OnDeserialized]
        private void OnDeserialized(StreamingContext context) {
            // override user preferences (legacy)
            mPrograms = new CompilerSetPrograms();
        }

        // validates the compiler files and directories
        public bool Validate() {
            string[] programs = new string[] { mPrograms.Gcc, mPrograms.Gpp, mPrograms.Make, mPrograms.Gdb, mPrograms.Windres, mPrograms.DllWrap, mPrograms.Gprof };

            int found = 0;
            foreach (string program in programs) {
                foreach (Directory directory in mDirectories.BinariesCollection) {
                    string path = Path.Combine(directory.Name, program);
                    if (System.IO.File.Exists(path)) {
                        found++;
                        break;
                    }
                }
            }
            return (found == programs.Length ? true : false);
        }
    }
}
