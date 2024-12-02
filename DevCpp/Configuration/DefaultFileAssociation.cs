using DevCpp.Utils;
using System.Collections.ObjectModel;
using System.Linq;

namespace DevCpp.Configuration {
    static class DefaultFileAssociation {
        private static Collection<FileAssociation> mAssociations = new Collection<FileAssociation>();

        static DefaultFileAssociation() {
            mAssociations.Add(new FileAssociation() { File = "C Source File", Extension = ".c", IsRegistered = false, IconIndex = 1 });
            mAssociations.Add(new FileAssociation() { File = "C++ Source File", Extension = ".cpp", IsRegistered = false, IconIndex = 2 });
            mAssociations.Add(new FileAssociation() { File = "C Header File", Extension = ".h", IsRegistered = false, IconIndex = 4 });
            mAssociations.Add(new FileAssociation() { File = "C++ Header File", Extension = ".hpp", IsRegistered = false, IconIndex = 5 });
            mAssociations.Add(new FileAssociation() { File = "Neo Dev-C++ Project File", Extension = ".ndev", IsRegistered = false, IconIndex = 3 });
            mAssociations.Add(new FileAssociation() { File = "Win32 Resource File", Extension = ".rc", IsRegistered = false, IconIndex = 7 });
            mAssociations.Add(new FileAssociation() { File = "Neo Dev-C++ Template File", Extension = ".template", IsRegistered = false, IconIndex = 8 });
        }

        public static Collection<FileAssociation> GetDefaultFileAssociations() {
            return mAssociations;
        }

        public static FileAssociation GetFileAssociation(string extension) {
            return mAssociations.Single(s => s.Extension.Equals(extension));
        }
    }
}
