using DevCpp.Build.Entities;
using System.Collections.ObjectModel;

namespace DevCpp.Build {
    public static class DefaultCompilers {
        public static Collection<CompilerSet> GetDefaultCompilers() {
            Collection<CompilerSet> compilers = new Collection<CompilerSet>();
            compilers.Add(GetTdmGcc32());
            return compilers;
        }

        public static CompilerSet ResetCompilerSet(CompilerSetEnum compiler) {
            if (compiler == CompilerSetEnum.TDMGCC32_5_1_0) {
                return GetTdmGcc32();
            }
            return null;
        }

        private static CompilerSet GetTdmGcc32() {
            CompilerSet cs = new CompilerSet();
            cs.IsNative = true;
            cs.Compiler = CompilerSetEnum.TDMGCC32_5_1_0;
            cs.Name = "TDM-GCC 5.1.0 32bit";
            cs.UseCompilerArguments = false;
            cs.CompilerArguments = "";
            cs.UseLinkerArguments = false;
            cs.LinkerArguments = "";

            cs.CompilerSetOptions.CCompilerOptions.Ansi = false;
            cs.CompilerSetOptions.CCompilerOptions.NoAsm = false;
            cs.CompilerSetOptions.CCompilerOptions.TraditionalC = false;

            cs.CompilerSetOptions.CppCompilerOptions.NoAccessControl = false;
            cs.CompilerSetOptions.CppCompilerOptions.NoStandardIncludes = false;
            cs.CompilerSetOptions.CppCompilerOptions.NoGNUKeywords = false;

            cs.CompilerSetOptions.CodeGenerationOptions.ExceptionHandling = true;
            cs.CompilerSetOptions.CodeGenerationOptions.VerboseAsm = false;

            cs.CompilerSetOptions.OptimizationOptions.MaxOptimizationLevel = true;

            cs.CompilerSetOptions.LinkerOptions.LinkObjectiveC = false;
            cs.CompilerSetOptions.LinkerOptions.Debugging = true;
            cs.CompilerSetOptions.LinkerOptions.NoStandardLibraries = false;
            cs.CompilerSetOptions.LinkerOptions.NoConsoleWindow = false;
            cs.CompilerSetOptions.LinkerOptions.StripExecutable = false;

            Collection<Directory> binaries = new Collection<Directory>();
            binaries.Add(new Directory() {
                Name = Environment.Environment.ApplicationDirectory + @"\TDM-GCC\bin"
            });

            Collection<Directory> libraries = new Collection<Directory>();
            libraries.Add(new Directory() {
                Name = Environment.Environment.ApplicationDirectory + @"\TDM-GCC\lib"
            });

            Collection<Directory> includesC = new Collection<Directory>();
            includesC.Add(new Directory() {
                Name = Environment.Environment.ApplicationDirectory + @"\TDM-GCC\include"
            });

            Collection<Directory> includesCpp = new Collection<Directory>();
            includesCpp.Add(new Directory() {
                Name = Environment.Environment.ApplicationDirectory + @"\TDM-GCC\lib\gcc\mingw32\5.1.0\include"
            });
            includesCpp.Add(new Directory() {
                Name = Environment.Environment.ApplicationDirectory + @"\TDM-GCC\lib\gcc\mingw32\5.1.0\include\c++"
            });
            includesCpp.Add(new Directory() {
                Name = Environment.Environment.ApplicationDirectory + @"\TDM-GCC\lib\gcc\mingw32\5.1.0\include\ssp"
            });
            includesCpp.Add(new Directory() {
                Name = Environment.Environment.ApplicationDirectory + @"\TDM-GCC\lib\gcc\mingw32\5.1.0\include-fixed"
            });
            cs.CompilerSetDirectories.BinariesCollection = binaries;
            cs.CompilerSetDirectories.LibrariesCollection = libraries;
            cs.CompilerSetDirectories.CIncludesCollection = includesC;
            cs.CompilerSetDirectories.CppIncludesCollection = includesCpp;

            cs.CompilerSetPrograms.Gcc = "gcc.exe";
            cs.CompilerSetPrograms.Gpp = "g++.exe";
            cs.CompilerSetPrograms.Make = "mingw32-make.exe";
            cs.CompilerSetPrograms.Gdb = "gdb32.exe";
            cs.CompilerSetPrograms.Windres = "windres.exe";
            cs.CompilerSetPrograms.DllWrap = "dllwrap.exe";
            cs.CompilerSetPrograms.Gprof = "gprof.exe";
            cs.CompilerSetPrograms.Archive = "ar.exe";

            return cs;
        }
    }
}
