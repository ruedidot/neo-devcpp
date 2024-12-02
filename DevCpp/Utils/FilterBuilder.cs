using System.Text;

namespace DevCpp.Utils {
    public class FilterBuilder {
        private StringBuilder _filter;

        public FilterBuilder() {
            _filter = new StringBuilder();
        }

        public void Append(FileFilterEnum filter) {
            string s = string.Empty;
            switch (filter) {
                case FileFilterEnum.AllFiles:
                    s = "All files (*.*) | *.*";
                    break;
                case FileFilterEnum.LegacyDevCppProjectFiles:
                    s = "Dev-C++ project files (*.dev) | *.dev";
                    break;
                case FileFilterEnum.ProjectFiles:
                    s = "Neo Dev-C++ project files (*.ndev) | *.ndev";
                    break;
                case FileFilterEnum.CppFiles:
                    s = "C++ source files (*.cpp;*.cc;*.cxx;*.c++;*.cp) | *.cpp;*.cc;*.cxx;*.c++;*.cp";
                    break;
                case FileFilterEnum.CFiles:
                    s = "C source files (*.c) | *.c";
                    break;
                case FileFilterEnum.HeaderFiles:
                    s = "Header files (*.h;*.hh;*.rh;*.hpp;*.hxx) | *.h;*.hh;*.rh;*.hpp;*.hxx";
                    break;
                case FileFilterEnum.ResourceFiles:
                    s = "Resource files (*.rc;*.res) | *.rc;*.res";
                    break;
                case FileFilterEnum.ExeFiles:
                    s = "Exe files (*.exe) | *.exe";
                    break;
                case FileFilterEnum.IconFiles:
                    s = "Icon files (*.ico) | *.ico";
                    break;
                case FileFilterEnum.MSVCFiles:
                    s = "MS Visual C++ project files (*.dsp) | *.dsp";
                    break;
                case FileFilterEnum.AllKnownFiles:
                    s = "All known files | *.cpp;*.cc;*.cxx;*.c++;*.cp;*.c;*.h;*.hh;*.rh;*.hpp;*.hxx;*.rc;*.res";
                    break;
            }
            if (string.IsNullOrWhiteSpace(_filter.ToString())) {
                _filter.Append(s);
            }
            else {
                _filter.AppendFormat("{0}{1}", "|", s);
            }
        }

        public new string ToString() {
            return _filter.ToString();
        }

        public static class FilterBuilderHelper {
            public static string GetAllFilters() {
                FilterBuilder fb = new FilterBuilder();
                fb.Append(FileFilterEnum.AllFiles);
                fb.Append(FileFilterEnum.ProjectFiles);
                fb.Append(FileFilterEnum.CppFiles);
                fb.Append(FileFilterEnum.CFiles);
                fb.Append(FileFilterEnum.HeaderFiles);
                fb.Append(FileFilterEnum.ResourceFiles);
                return fb.ToString();
            }

            public static string GetAllKnownFilesFilter() {
                FilterBuilder fb = new FilterBuilder();
                fb.Append(FileFilterEnum.AllKnownFiles);
                fb.Append(FileFilterEnum.CppFiles);
                fb.Append(FileFilterEnum.CFiles);
                fb.Append(FileFilterEnum.HeaderFiles);
                fb.Append(FileFilterEnum.ResourceFiles);
                fb.Append(FileFilterEnum.AllFiles);
                return fb.ToString();
            }

            public static string GetAllFilesFilter() {
                FilterBuilder fb = new FilterBuilder();
                fb.Append(FileFilterEnum.AllFiles);
                return fb.ToString();
            }

            public static string GetExeFilesFilter() {
                FilterBuilder fb = new FilterBuilder();
                fb.Append(FileFilterEnum.ExeFiles);
                return fb.ToString();
            }
        }
    }
}
