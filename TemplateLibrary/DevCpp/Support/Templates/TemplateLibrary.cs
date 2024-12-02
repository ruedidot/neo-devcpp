using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;

namespace DevCpp.Support.Templates {
    public class TemplateLibrary {

        public static Template Load(string filename) {
            DataContractSerializer serializer = new DataContractSerializer(typeof(Template));

            Template template;
            using (Stream stream = System.IO.File.Open(filename, FileMode.Open, FileAccess.Read)) {
                XmlDictionaryReader reader = XmlDictionaryReader.CreateBinaryReader(stream, XmlDictionaryReaderQuotas.Max);
                template = (Template)serializer.ReadObject(reader);
            }
            return template;
        }

        public static void Save(string filename, Template template) {
            DataContractSerializer serializer = new DataContractSerializer(typeof(Template));

            // create output directory to store binary output if it does not exist
            string outputDirectory = Path.GetDirectoryName(filename);
            if (!Directory.Exists(outputDirectory)) {
                DirectoryInfo di = Directory.CreateDirectory(outputDirectory);
            }
            using (Stream stream = System.IO.File.Open(filename, FileMode.Create)) {
                XmlDictionaryWriter writer = XmlDictionaryWriter.CreateBinaryWriter(stream);
                serializer.WriteObject(writer, template);
                writer.Flush();
                writer.Close();
            }
        }

        public static void Save(string filename, string category, string name, string description, string type, bool isCpp, byte[] icon) {
            Save(filename, category, name, description, type, isCpp, icon, null);
        }

        public static void Save(string filename, string category, string name, string description, string type, bool isCpp, byte[] icon, Dictionary<string, byte[]> files) {
            Save(filename, category, name, description, type, isCpp, icon, null, null, null, files);
        }

        public static void Save(string filename, string category, string name, string description, string type, bool isCpp, byte[] icon, string paramsC, string paramsCpp, string paramsLinker, Dictionary<string, byte[]> files) {
            Template template = new Template();
            template.Category = category;
            template.Name = name;
            template.Description = description;
            template.ProjectType = type;
            template.IsCpp = isCpp;
            template.Icon = icon;
            template.CCompilerParameters = paramsC ?? string.Empty;
            template.CppCompilerParameters = paramsCpp ?? string.Empty;
            template.LinkerParameters = paramsLinker ?? string.Empty;

            if (files != null && files.Count > 0) {
                foreach (KeyValuePair<string, byte[]> file in files) {
                    template.Files.Add(file.Key, file.Value);
                }
            }
            Save(filename, template);
        }
    }
}
