using System;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;

namespace DevCpp.Build.Entities {
    [DataContract(Namespace = "")]
    [Serializable()]
    public class CompilerSetDirectories {
        private Collection<Directory> mBinaries = new Collection<Directory>();
        private Collection<Directory> mLibraries = new Collection<Directory>();
        private Collection<Directory> mC = new Collection<Directory>();
        private Collection<Directory> mCpp = new Collection<Directory>();
        private Collection<Directory> mAdditional = new Collection<Directory>();

        [DataMember(EmitDefaultValue = false, Name = "Binaries")]
        public Collection<Directory> BinariesCollection {
            get {
                return mBinaries;
            }
            set {
                mBinaries = value;
            }
        }

        [DataMember(EmitDefaultValue = false, Name = "Libraries")]
        public Collection<Directory> LibrariesCollection {
            get {
                return mLibraries;
            }
            set {
                mLibraries = value;
            }
        }

        [DataMember(EmitDefaultValue = false, Name = "CIncludes")]
        public Collection<Directory> CIncludesCollection {
            get {
                return mC;
            }
            set {
                mC = value;
            }
        }

        [DataMember(EmitDefaultValue = false, Name = "CppIncludes")]
        public Collection<Directory> CppIncludesCollection {
            get {
                return mCpp;
            }
            set {
                mCpp = value;
            }
        }

        [DataMember(EmitDefaultValue = false, Name = "Includes")]
        public Collection<Directory> AdditionalIncludesCollection {
            get {
                return mAdditional;
            }
            set {
                mAdditional = value;
            }
        }

        [OnDeserializing]
        private void OnDeserializing(StreamingContext context) {
            if (mBinaries == null) {
                mBinaries = new Collection<Directory>();
            }
            if (mLibraries == null) {
                mLibraries = new Collection<Directory>();
            }
            if (mC == null) {
                mC = new Collection<Directory>();
            }
            if (mCpp == null) {
                mCpp = new Collection<Directory>();
            }
            if (mAdditional == null) {
                mAdditional = new Collection<Directory>();
            }
        }
    }
}
