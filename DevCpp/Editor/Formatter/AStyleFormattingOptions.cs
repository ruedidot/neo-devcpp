using DevCpp.Configuration;
using DevCpp.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Editor.Formatter {
	public class AStyleFormattingOptions {
		public static string Builder(CodeFormatting options, int indentSize = 4) {
			List<string> parameters = new List<string>();

			if (options.BracketStyle != BracketStyleEnum.None) {
				parameters.Add(string.Format("-{0}", options.BracketStyle));
			}

			if (options.IndentStyle == IndentStyleEnum.Tabs) { // tab means --indent=force-tab / --indent=force-tab=# / -T / -T#
				parameters.Add(string.Format("-T{0}", indentSize));
			}
			else if (options.IndentStyle == IndentStyleEnum.Spaces) { // --indent=spaces / --indent=spaces=# / -s#
				parameters.Add(string.Format("-s{0}", indentSize));
			}

			if (options.EnableMaxLineLength) { // --max-code-length=#   / -xC#
				parameters.Add(string.Format("-xC{0}", options.MaxLineLength));
			}

			if (options.Indentation.Classes) { // --indent-classes / -C
				parameters.Add("--indent-classes");
			}

			if (options.Indentation.Modifiers) { // --indent-modifiers / -xG
				parameters.Add("--indent-modifiers");
			}

			if (options.Indentation.Namespaces) { // --indent-namespaces / -N
				parameters.Add("--indent-namespaces");
			}

			if (options.Indentation.Switches) { // --indent-switches / -S
				parameters.Add("--indent-switches");
			}

			if (options.Indentation.Cases) { // --indent-cases / -K
				parameters.Add("--indent-cases");
			}

			if (options.Indentation.Preprocessor) { // --indent-preproc-block / -xW
				parameters.Add("--indent-preproc-block");
			}

			parameters.Add("--keep-one-line-statements");
			parameters.Add("--keep-one-line-blocks");

			return StringExtensions.JoinNoEmpty(" ", parameters.ToArray());
		}
	}
}
