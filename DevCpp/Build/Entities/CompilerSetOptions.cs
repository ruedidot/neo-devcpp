using System;
using System.Runtime.Serialization;

namespace DevCpp.Build.Entities {
    [DataContract(Namespace = "")]
    [Serializable()]
    public class CompilerSetOptions {
        private CCompilerOptions mCOptions;
        private CppCompilerOptions mCppOptions;
        private CodeGenerationOptions mCodeGenerationOptions;
        private OptimizationOptions mOptimizationOptions;
        private LinkerOptions mLinkerOptions;

        public CompilerSetOptions() {
            mCOptions = new CCompilerOptions();
            mCppOptions = new CppCompilerOptions();
            mCodeGenerationOptions = new CodeGenerationOptions();
            mOptimizationOptions = new OptimizationOptions();
            mLinkerOptions = new LinkerOptions();
        }

        [DataMember(EmitDefaultValue = false)]
        public CCompilerOptions CCompilerOptions {
            get {
                return mCOptions;
            }
            set {
                mCOptions = value;
            }
        }

        [DataMember(EmitDefaultValue = false)]
        public CppCompilerOptions CppCompilerOptions {
            get {
                return mCppOptions;
            }
            set {
                mCppOptions = value;
            }
        }

        [DataMember(EmitDefaultValue = false)]
        public CodeGenerationOptions CodeGenerationOptions {
            get {
                return mCodeGenerationOptions;
            }
            set {
                mCodeGenerationOptions = value;
            }
        }

        [DataMember(EmitDefaultValue = false)]
        public OptimizationOptions OptimizationOptions {
            get {
                return mOptimizationOptions;
            }
            set {
                mOptimizationOptions = value;
            }
        }

        [DataMember(EmitDefaultValue = false)]
        public LinkerOptions LinkerOptions {
            get {
                return mLinkerOptions;
            }
            set {
                mLinkerOptions = value;
            }
        }

        [OnDeserializing()]
        private void OnDeserializing(StreamingContext context) {
            if (mCOptions == null) {
                mCOptions = new CCompilerOptions();
            }

            if (mCppOptions == null) {
                mCppOptions = new CppCompilerOptions();
            }

            if (mCodeGenerationOptions == null) {
                mCodeGenerationOptions = new CodeGenerationOptions();
            }

            if (mOptimizationOptions == null) {
                mOptimizationOptions = new OptimizationOptions();
            }

            if (mLinkerOptions == null) {
                mLinkerOptions = new LinkerOptions();
            }
        }
    }
}
