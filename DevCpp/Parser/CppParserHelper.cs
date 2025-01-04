using DevCpp.Configuration;
using DevCpp.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Parser {
    class CppParserHelper {

        private static readonly HashSet<string> mHeaderExtensions = new HashSet<string>() { ".h", ".hpp", ".rh", ".hh", ".hxx", ".inl", "" };

        public static void Serialize(CppParserCache cache) {
            IFormatter formatter = new BinaryFormatter();
            Stream stream = new FileStream(Path.Combine(ConfigurationSingleton.Instance.Directory, "Cache.ccc"), FileMode.Create, FileAccess.Write);
            formatter.Serialize(stream, cache);
            stream.Close();
        }

        public static CppParserCache Deserialize() {
            IFormatter formatter = new BinaryFormatter();
            Stream stream = new FileStream(Path.Combine(ConfigurationSingleton.Instance.Directory, "Cache.ccc"), FileMode.Open, FileAccess.Read);
            CppParserCache cache = (CppParserCache)formatter.Deserialize(stream);
            stream.Close();
            return cache;
        }

        public static bool IsHeaderFile(string filename) {
            if (string.IsNullOrWhiteSpace(filename)) {
                return false;
            }

            string ext = Path.GetExtension(filename).ToLower();
            if (mHeaderExtensions.Contains(ext)) {
                return true;
            }
            return false;
        }

        public static bool IsSystemHeader(string filename, List<string> includePaths) {
            // If it's a full file name, check if its directory is an include path
            if (filename.Length > 2 && filename[1] == ':') { // full file name
                if (File.Exists(filename)) { // the file must exist
                    string filepath = Path.GetDirectoryName(filename); // also extracts last \
                    foreach (string path in includePaths) {
                        if (filepath.Equals(path)) { // and its path
                            return true;
                        }
                    }
                }
            }
            else { // Not a full file name, check if it's in a include path
                foreach (string path in includePaths) {
                    if (File.Exists(Path.Combine(path, filename)))
                        return true;
                }
            }
            return false;
        }

        public static string GetHeaderFilename(string relativeTo, string line, List<string> includePaths, List<string> projectIncludePaths) {
            string result = "";

            // Handle <>
            int openTokenPos = line.IndexOf('<');
            if (openTokenPos >= 0) {
                int closeTokenPos = line.IndexOf('>', openTokenPos);
                if (closeTokenPos >= 0) {
                    result = line.Substring(openTokenPos + 1, closeTokenPos - openTokenPos - 1);
                    result = GetSystemHeaderFilename(result, includePaths);
                }
            }
            else {
                // Try ""
                openTokenPos = line.IndexOf('"');
                if (openTokenPos >= 0) {
                    int closeTokenPos = line.IndexOf('"', openTokenPos + 1);
                    if (closeTokenPos >= 0) {
                        result = line.Substring(openTokenPos + 1, closeTokenPos - openTokenPos - 1);
                        result = GetLocalHeaderFilename(relativeTo, result, projectIncludePaths);
                    }
                }
            }

            return result;
        }

        public static string GetSystemHeaderFilename(string fileName, List<string> includePaths) {
            string result = fileName;

            // Try to convert a C++ filename from cxxx to xxx.h (ignore std:: namespace versions)
            if (result.StartsWith("c") && !result.EndsWith(".h") && !result.Contains(".")) {
                result = result.Substring(1) + ".h";
            }

            // Search compiler include directories
            foreach (string path in includePaths) {
                string fullPath = Path.Combine(path, fileName);
                if (File.Exists(fullPath)) {
                    return fullPath;
                }
            }

            return fileName; // signifies failure
        }

        public static string GetLocalHeaderFilename(string relativeTo, string fileName, List<string> projectIncludePaths) {
            string result = fileName;

            // Try to convert a C++ filename from cxxx to xxx.h (ignore std:: namespace versions)
            if (result.StartsWith("c") && !result.EndsWith(".h") && !result.Contains(".")) {
                result = result.Substring(1) + ".h";
            }

            // Search local directory
            string dir = Path.GetDirectoryName(relativeTo);
            string localPath = Path.Combine(dir, result);
            if (File.Exists(localPath)) {
                return localPath;
            }

            // Search project include directories
            foreach (string path in projectIncludePaths) {
                string fullPath = Path.Combine(path, fileName);
                if (File.Exists(fullPath)) {
                    return fullPath;
                }
            }

            return fileName; // signifies failure
        }
    }
}
