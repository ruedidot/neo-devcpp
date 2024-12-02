using System.Collections.ObjectModel;

namespace DevCpp.Tools.Macros {
    static class DefaultMacros {
        private static Collection<AbstractMacro> mMacros = new Collection<AbstractMacro>();

        static DefaultMacros() {
            mMacros.Add(new DefaultDirectoryMacro());
            mMacros.Add(new ExecutionPathMacro());
            mMacros.Add(new ExecutableNameMacro());
            mMacros.Add(new ProjectPathMacro());
            mMacros.Add(new ProjectFileMacro());
            mMacros.Add(new ProjectNameMacro());
            mMacros.Add(new SourceNameMacro());
            mMacros.Add(new SourceSpaceListMacro());
            mMacros.Add(new WordXYMacro());
            mMacros.Add(new DevCppVersionMacro());
        }

        public static Collection<AbstractMacro> GetDefaultMacros() {
            return mMacros;
        }
    }
}
