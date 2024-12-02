using System;
using System.IO;

namespace DevCpp.Utils {
    public class Extensions {
        public static string[] BASE_EXTENSIONS = { ".c", ".cc", ".cpp", ".cxx", ".h", ".hpp", ".cp", ".hp", ".rh", ".rc" };
        public static string[] SOURCE_EXTENSIONS = { ".c", ".cc", ".cpp", ".cxx" };
        public static string[] HEADER_EXTENSIONS = { ".h", ".hpp", ".cp", ".hp" };
        public static string[] RESOURCE_EXTENSIONS = { ".rc" };

        public static bool HasValidExtension(string filename) {
            return HasValidExtension(filename, BASE_EXTENSIONS);
        }

        public static bool HasValidExtension(string filename, string extensions) {
            if (string.IsNullOrEmpty(extensions)) {
                return false;
            }
            string[] tokens = extensions.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length == 0) {
                return false;
            }
            return HasValidExtension(filename, tokens);
        }

        public static bool HasValidExtension(string filename, string[] extensions) {
            if (string.IsNullOrEmpty(filename)) {
                return false;
            }
            string extension = Path.GetExtension(filename);
            foreach (string s in extensions) {
                if (s.Equals(extension, StringComparison.InvariantCultureIgnoreCase)) {
                    return true;
                }
            }
            return false;
        }

        public static bool HasSourceExtension(string filename) {
            return HasValidExtension(filename, SOURCE_EXTENSIONS);
        }
    }
}
