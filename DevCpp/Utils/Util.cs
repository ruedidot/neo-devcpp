using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Windows.Forms;

namespace DevCpp.Utils {
    public static class Util {
        // Deep clone
        public static T DeepClone<T>(this T a) {
            using (MemoryStream stream = new MemoryStream()) {
                BinaryFormatter bf = new BinaryFormatter();
                bf.Serialize(stream, a);
                stream.Position = 0;
                return ((T)bf.Deserialize(stream));
            }
        }


        // https://stackoverflow.com/questions/5565029/check-if-full-path-given
        public static bool IsPathFullyQualified(string path) {
            var root = Path.GetPathRoot(path);
            return root.StartsWith(@"\\") || root.EndsWith(@"\") && root != @"\";
        }

        /// <summary>
        /// Creates a relative path from one file or folder to another.
        /// </summary>
        /// <param name="fromPath">Contains the directory that defines the start of the relative path.</param>
        /// <param name="toPath">Contains the path that defines the endpoint of the relative path.</param>
        /// <returns>The relative path from the start directory to the end path.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="fromPath"/> or <paramref name="toPath"/> is <c>null</c>.</exception>
        /// <exception cref="UriFormatException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public static string GetRelativePath(string fromPath, string toPath) {
            if (string.IsNullOrEmpty(fromPath)) {
                throw new ArgumentNullException("fromPath");
            }

            if (string.IsNullOrEmpty(toPath)) {
                throw new ArgumentNullException("toPath");
            }

            Uri fromUri = new Uri(AppendDirectorySeparatorChar(fromPath));
            Uri toUri = new Uri(AppendDirectorySeparatorChar(toPath));

            if (fromUri.Scheme != toUri.Scheme) {
                return toPath;
            }

            Uri relativeUri = fromUri.MakeRelativeUri(toUri);
            string relativePath = Uri.UnescapeDataString(relativeUri.ToString());

            if (string.Equals(toUri.Scheme, Uri.UriSchemeFile, StringComparison.OrdinalIgnoreCase)) {
                relativePath = relativePath.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
            }

            return relativePath;
        }

        private static string AppendDirectorySeparatorChar(string path) {
            // Append a slash only if the path is a directory and does not have a slash.
            if (!Path.HasExtension(path) &&
                !path.EndsWith(Path.DirectorySeparatorChar.ToString())) {
                return path + Path.DirectorySeparatorChar;
            }

            return path;
        }

        public static string GetPathRelativeTo(string from, string to) {
            StringBuilder sb = new StringBuilder(260);
            FileAttributes fa = File.GetAttributes(to);
            if (fa.HasFlag(FileAttributes.Directory)) {
                Win32.NativeWin32.PathRelativePathTo(sb, from, 0x10, to, 0x10);
            }
            else {
                Win32.NativeWin32.PathRelativePathTo(sb, from, 0x10, to, 0x80);
            }
            if (sb.ToString().StartsWith(@".\")) {
                return sb.ToString().Replace(@".\", "");
            }
            if (sb.ToString().Equals(".")) {
                return "";
            }
            return sb.ToString();
        }

        public static string ToPosix(this string source) {
            if (string.IsNullOrEmpty(source)) {
                return string.Empty;
            }
            return source.Replace(@"\", "/");
        }

        public static string Quote(this String filename) {
            if (filename == null) {
                return filename;
            }
            return string.Concat(@"""", filename, @"""");
        }

        public static string Escape(this String filename) {
            if (filename == null) {
                return filename;
            }
            return filename.Replace(" ", @"\ ");
        }

        internal static List<string> ExtractDefines(string source) {
            List<string> defines = new List<string>();
            if (!string.IsNullOrEmpty(source)) {
                string[] tokens = source.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string token in tokens) {
                    if (token.StartsWith("-D") && token.Length > 2) {
                        defines.Add(token.Substring(2));
                    }
                }
            }
            return defines;
        }

        public static bool IsInside(string folder, string path) {
            if (folder.StartsWith(path, StringComparison.CurrentCultureIgnoreCase) == true) {
                return true;
            }
            return false;
        }

        public static string ToTitleCase(string s) {
            if (string.IsNullOrWhiteSpace(s)) {
                return "";
            }
            int index = 0;
            s = s.ToLower();
            string first = s.Substring(0, 1);
            if (first.Equals("&")) {
                first = s.Substring(1, 1);
                index = 1;
            }
            string title = s.Substring(index + 1);
            return (index == 0 ? "" : "&") + first.ToUpper() + title;
        }

        public static Collection<CultureInfo> GetAvailableLanguages() {
            Collection<CultureInfo> cultures = new Collection<CultureInfo>();
            CultureInfo def = CultureInfo.InvariantCulture;
            if (Assembly.GetEntryAssembly() != null) {
                NeutralResourcesLanguageAttribute attr =
                    Attribute.GetCustomAttribute(Assembly.GetEntryAssembly(), typeof(NeutralResourcesLanguageAttribute)) as NeutralResourcesLanguageAttribute;
                if (attr != null)
                    def = CultureInfo.GetCultureInfo(attr.CultureName);
            }
            cultures.Add(def);

            foreach (string dir in Directory.GetDirectories(Application.StartupPath)) {
                DirectoryInfo di = new DirectoryInfo(dir);
                CultureInfo culture = null;
                try {
                    culture = CultureInfo.GetCultureInfo(di.Name);
                }
                catch (System.Globalization.CultureNotFoundException) {
                    continue;
                }
                cultures.Add(culture);
            }
            return cultures;
        }
    }
}
