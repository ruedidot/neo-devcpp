using System.Collections.Generic;

namespace DevCpp.Utils.INI {
    public class INISection {
        public static string SECTION_PROJECT = "Project";

        public string Name {
            get; set;
        }

        public List<INIKeyValue> Values { get; set; } = new List<INIKeyValue>();

        public INIKeyValue GetINIKeyValue(string key) {
            foreach (INIKeyValue entry in Values) {
                if (entry.Key.ToUpper().Equals(key)) {
                    return entry;
                }
            }
            return null;
        }

        public string GetINIValue(string key) {
            foreach (INIKeyValue entry in Values) {
                if (entry.Key.ToUpper().Equals(key.ToUpper())) {
                    return entry.Value;
                }
            }
            return null;
        }

        public bool GetINIValueAsBoolean(string key) {
            foreach (INIKeyValue entry in Values) {
                if (entry.Key.ToUpper().Equals(key.ToUpper())) {
                    if (entry.Value.Equals("1")) {
                        return true;
                    }
                    else if (entry.Value.Equals("0")) {
                        return false;
                    }
                    return false;
                }
            }
            return false;
        }
    }
}
