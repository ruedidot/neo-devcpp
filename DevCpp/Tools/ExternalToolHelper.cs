using DevCpp.Editor;
using DevCpp.Project.Entities;
using DevCpp.Tools.Entities;
using DevCpp.Tools.Macros;
using DevCpp.Utils;
using System.Text;
using System.Text.RegularExpressions;

namespace DevCpp.Tools {
    public class ExternalToolHelper {
        public static void Launch(ExternalTool tool, DevProject project, TextEditor editor) {
            string parameters = ParseMacros(tool.Parameters, project, editor);
            ProcessHelper.Instance.Run(tool.Program, tool.WorkingDir, parameters);
        }

        private static string ParseMacros(string line, DevProject project, TextEditor editor) {
            if (string.IsNullOrWhiteSpace(line))
            {
                return string.Empty;
            }
            // parse macros
            StringBuilder sb = new StringBuilder(line);

            MatchCollection matches = Regex.Matches(line, @"<([a-zA-Z]+)>");
            foreach (Match match in matches) {
                string eval = match.Value;
                foreach (AbstractMacro macro in DefaultMacros.GetDefaultMacros()) {
                    if (macro.Name.Equals(match.Groups[1].Value)) {
                        eval = macro.Evaluate(project, editor);
                        if (eval == null) {
                            eval = string.Empty;
                        }
                        sb.Replace("<" + macro.Name + ">", eval);
                        break;
                    }
                }
            }
            return sb.ToString().Trim();
        }
    }
}
