using CommandLine;
using DevCpp.Support.Templates;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TemplateBuilder {
    class Program {

        private class RawTemplate {
            public string Name;
            public string Description;
            public string Type;
            public bool IsCpp;
            public string Icon;
            public string CCompilerParameters;
            public string CppCompilerParameters;
            public string LinkerParameters;
            public IList<string> Files;
        }

        class Options {
            [Option('q', "quiet", Required = false, HelpText = "Be quiet during execution")]
            public bool Quiet {
                get; set;
            }

            [Option('i', "input-dir", Required = true, HelpText = "Input directory")]
            public string InputDirectory {
                get; set;
            }

            [Option('o', "output-dir", Required = true, HelpText = "Output directory")]
            public string OutputDirectory {
                get; set;
            }
        }

        private string input = string.Empty;
        private string output = string.Empty;
        private bool quiet = false;

        static void Main(string[] args) {
            new Program().Run(args);
        }

        private void Run(string[] args) {
            Parser.Default.ParseArguments<Options>(args).WithParsed<Options>(o => {
                input = o.InputDirectory;
                output = o.OutputDirectory;
                quiet = o.Quiet;
                GenerateTemplates(input, output);
            });

        }

        private void GenerateTemplates(string input, string output) {
            Log("TemplateBuilder");
            Log("---------------");

            Log("Starting...");
            var categories = Directory.EnumerateDirectories(input, "*", SearchOption.TopDirectoryOnly);

            Log(string.Format("Found {0} categories", categories.Count<string>()));

            foreach (var category in categories) {
                Log(string.Format("Entering category [{0}]", Path.GetFileName(category)));
                var directories = Directory.EnumerateDirectories(Path.Combine(input, category), "*", SearchOption.TopDirectoryOnly);
                Log(string.Format("  + Found {0} diretories", directories.Count()));

                foreach (var directory in directories) {
                    Log(string.Format("  + Processing directory {0}...", Path.GetFileName(directory)));
                    List<string> files = Directory.EnumerateFiles(Path.Combine(new string[] { input, category, directory }), "*.template", SearchOption.TopDirectoryOnly).ToList();
                    string filename = files[0];

                    Template template = ProcessTemplate(filename, Path.GetFileName(category));
                    string outputPath = Path.Combine(output, Path.GetFileName(filename));
                    TemplateLibrary.Save(outputPath, template);
                    Log(string.Format("    = Saved [{0}].", Path.GetFileName(filename)));

                }
            }
            Log("------------------------");
        }

        private Template ProcessTemplate(string filename, string category) {
            JObject o = JObject.Parse(System.IO.File.ReadAllText(filename));
            RawTemplate jsonTemplate = JsonConvert.DeserializeObject<RawTemplate>(o.ToString());

            Template template = new Template();
            template.Category = category;
            template.Name = jsonTemplate.Name;
            template.Files = new Dictionary<string, byte[]>();

            Log(string.Format("    + Name          : {0}", jsonTemplate.Name));
            Log(string.Format("    + Description   : {0}", jsonTemplate.Description));
            Log(string.Format("    + Type          : {0}", jsonTemplate.Type));
            Log(string.Format("    + IsCpp         : {0}", jsonTemplate.IsCpp));
            Log(string.Format("    + Icon          : {0}", jsonTemplate.Icon));
            Log(string.Format("    + Cpp params    : {0}", jsonTemplate.CppCompilerParameters));
            Log(string.Format("    + C params      : {0}", jsonTemplate.CCompilerParameters));
            Log(string.Format("    + Linker params : {0}", jsonTemplate.LinkerParameters));
            Log(string.Format("    + Units         : {0}", jsonTemplate.Files.Count));

            string baseDirectory = Path.GetDirectoryName(filename);
            template.ProjectType = jsonTemplate.Type;
            template.IsCpp = jsonTemplate.IsCpp;
            template.CCompilerParameters = jsonTemplate.CCompilerParameters;
            template.CppCompilerParameters = jsonTemplate.CppCompilerParameters;
            template.LinkerParameters = jsonTemplate.LinkerParameters;

            // process files
            foreach (string unitFilename in jsonTemplate.Files) {
                if (System.IO.File.Exists(Path.Combine(baseDirectory, unitFilename))) {
                    byte[] bytes = ReadAllBytes(System.IO.File.Open(Path.Combine(baseDirectory, unitFilename), FileMode.Open));
                    template.Files.Add(unitFilename, bytes);
                }
            }

            // process icon
            string iconFilename = Path.Combine(Path.GetDirectoryName(filename), jsonTemplate.Icon);
            if (System.IO.File.Exists(iconFilename)) {
                byte[] bytes = ReadAllBytes(System.IO.File.Open(iconFilename, FileMode.Open));
                template.Icon = bytes;
            }

            template.Description = jsonTemplate.Description;

            return template;
        }

        private void Log(string message) {
            if (quiet) {
                return;
            }
            Console.WriteLine(message);
        }

        private byte[] ReadAllBytes(Stream stream) {
            using (var ms = new MemoryStream()) {
                stream.CopyTo(ms);
                return ms.ToArray();
            }
        }
    }
}
