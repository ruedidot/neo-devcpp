using System.Collections.Generic;

namespace DevCpp.Utils.INI {
    public class INIFile {
        public List<INISection> Sections { get; set; } = new List<INISection>();

        public bool HasSection(string section) {
            foreach (INISection s in Sections) {
                if (s.Name.ToUpper().Equals(section.ToUpper())) {
                    return true;
                }
            }
            return false;
        }

        public INISection GetINISection(string name) {
            foreach (INISection section in Sections) {
                if (section.Name.ToUpper().Equals(name.ToUpper())) {
                    return section;
                }
            }
            return null;
        }
    }
}
