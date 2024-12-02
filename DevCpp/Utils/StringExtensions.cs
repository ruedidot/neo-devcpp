using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DevCpp.Utils {
    internal static class StringExtensions {
        public static string JoinNoEmpty(string separator, string[] source) {
            List<string> sourceNoEmpty = new List<string>();
            foreach (string s in source) {
                if (string.IsNullOrWhiteSpace(s.ToString())) {
                    continue;
                }
                sourceNoEmpty.Add(s);
            }
            return (string.Join(separator, sourceNoEmpty));
        }

        public static string Normalize(string source) {
            if (string.IsNullOrWhiteSpace(source)) {
                return string.Empty;
            }
            // remove new lines and carriage return
            string normalized = Regex.Replace(source.Trim(), @"\r\n?|\n", " ");
            string[] entries = normalized.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return string.Join(" ", entries);
        }

        public static string Capitalize(string source) {
            if (string.IsNullOrWhiteSpace(source)) {
                return null;
            }
            else if (source.Length == 1) {
                return char.ToUpper(source[0]).ToString();
            }
            else {
                return (char.ToUpper(source[0]) + source.Substring(1)).ToString();
            }
        }
    }
}
