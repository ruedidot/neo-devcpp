using DevCpp.Build.Entities;
using System;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;

namespace DevCpp.Project.Entities {
    [DataContract(Namespace = "")]
    [Serializable()]
    public class ProjectDirectories {
        private Collection<Directory> mLibraries = new Collection<Directory>();
        private Collection<Directory> mIncludes = new Collection<Directory>();
        private Collection<Directory> mResources = new Collection<Directory>();

        [DataMember(EmitDefaultValue = false, Name = "Libraries")]
        public Collection<Directory> LibrariesCollection {
            get {
                return mLibraries;
            }
            set {
                mLibraries = value;
            }
        }

        [DataMember(EmitDefaultValue = false, Name = "Includes")]
        public Collection<Directory> IncludesCollection {
            get {
                return mIncludes;
            }
            set {
                mIncludes = value;
            }
        }

        [DataMember(EmitDefaultValue = false, Name = "Resources")]
        public Collection<Directory> ResourcesCollection {
            get {
                return mResources;
            }
            set {
                mResources = value;
            }
        }

        [OnDeserializing]
        private void OnDeserializing(StreamingContext context) {
            if (mIncludes == null) {
                mIncludes = new Collection<Directory>();
            }
            if (mLibraries == null) {
                mLibraries = new Collection<Directory>();
            }
            if (mResources == null) {
                mResources = new Collection<Directory>();
            }
        }
    }
}
