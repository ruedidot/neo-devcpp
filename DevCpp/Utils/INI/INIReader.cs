using System;
using System.IO;

namespace DevCpp.Utils.INI {
    public class INIReader {
        private string _filename;

        public INIReader() {

        }

        public string Filename {
            get {
                return _filename;
            }
            set {
                _filename = value;
            }
        }

        static public INIFile Parse(string filename) {
            INIFile file = new INIFile();
            TextReader reader = new StreamReader(filename);
            string line = null;
            string section = null;

            INISection s = null;
            INIKeyValue kv = null;

            while ((line = reader.ReadLine()) != null) {
                if (string.IsNullOrWhiteSpace(line)) {
                    continue;
                }
                line = line.Trim();
                if (line.StartsWith("[") && line.EndsWith("]")) {
                    if (s != null) {
                        file.Sections.Add(s);
                    }
                    // section found.
                    s = new INISection();
                    section = line.Substring(1, line.Length - 2);
                    s.Name = section;
                    continue;
                }
                else {
                    string[] pair = line.Split(new string[] { "=" }, 2, StringSplitOptions.None);
                    kv = new INIKeyValue();
                    if (pair.Length > 1) {
                        kv.Key = pair[0];
                        kv.Value = pair[1];
                    }
                    if (s == null) {
                        s = new INISection();
                        s.Name = "ROOT";
                    }
                    s.Values.Add(kv);
                }
            }
            if (s != null) // add the last section
            {
                file.Sections.Add(s);
            }
            return file;
        }
    }
}
