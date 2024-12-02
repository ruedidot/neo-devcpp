using DevCpp.Build;
using DevCpp.Build.Entities;
using DevCpp.Tools.Entities;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.Serialization;

namespace DevCpp.Configuration {
    [DataContract(Namespace = "")]
    [Serializable()]
    public class Environment {
        private Collection<CompilerSet> mCompilerSets = DefaultCompilers.GetDefaultCompilers();
        private Collection<ExternalTool> mExternalTools = new Collection<ExternalTool>();

        [DataMember(Name = "Compilers")]
        public Collection<CompilerSet> CompilerSetCollection {
            get {
                return mCompilerSets;
            }
            set {
                mCompilerSets = value;
            }
        }

        [DataMember(Name = "Tools")]
        public Collection<ExternalTool> ExternalToolCollection {
            get {
                return mExternalTools;
            }
            set {
                mExternalTools = value;
            }
        }

        public CompilerSet GetDefaultCompilerSet() {
            return mCompilerSets.First(cs => cs.Compiler == CompilerSetEnum.TDMGCC32_5_1_0);
        }

        [OnDeserializing]
        private void OnDeserializing(StreamingContext context) {
            mExternalTools = new Collection<ExternalTool>();
        }
    }
}
