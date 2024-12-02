using DevCpp.Models;
using DevCpp.Models.Entities;
using DevCpp.Project.Entities;
using DevCpp.Utils;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace DevCpp.Editor {
	public class EditorUtils {
		public static void ApplyConfiguration(TextEditor editor, DevCpp.Configuration.Editor config) {
			if (editor == null || config == null) {
				return;
			}

			editor.ShowRightMargin(config.RightMargin.Visible,
				config.RightMargin.Width,
				ColorTranslator.FromHtml(config.RightMargin.Color));
			editor.SetTabSize(config.TabSize);
			editor.UseTabCharacter(config.UseTabs);
			editor.AutoIndent(config.AutoIndent);
			editor.SetIndentSize(config.IndentSize);
			editor.SetSmartTab(config.SmartTab);
			editor.BackspaceUnindents(config.BackspaceUnindents);
			editor.SetHighlightCurrentLine(config.HighlightCurrentLine);
			editor.SetHighlightCurrentLineColor(ColorTranslator.FromHtml(config.CurrentLineColor));
			editor.ShowMatchBraces(config.MatchBraces);
			editor.SetCaretFormat(config.InsertCaret, config.OverwriteCaret);
			editor.SetOvertype(!config.InsertModeAtStart);
			editor.ShowHiddenLineCharacters(config.ShowHiddenLineCharacters);
			editor.SetGutter(true /* gutter always visible */, config.Gutter.ShowCodeFolding, config.Gutter.ShowLineNumbers);

			// prepare code completion list if enabled by user
			if (config.CodeCompletion) {
				List<string> items = AutoCompleteHelper.GetCodeCompletionList(config.CodeCompletionWords, false);
				editor.SetCodeCompletion(true, items);
			}
			else {
				editor.SetCodeCompletion(false, null);
			}

			Font eFont = new Font(config.EditorFont, config.EditorFontSize);
			editor.SetTextFont(eFont);

			editor.SetGutterFont(eFont);
			editor.SetLineNumbers(config.Gutter.ShowLineNumbers);

			//
			// apply theme?
			// let's check for the file extension
			//
			if (config.SyntaxHighlighting) {
				// find the theme, if any in the config object (user defined)
				EditorTheme theme = null;
				foreach (EditorTheme t in config.ThemeCollection) {
					if (t.Name.Equals(config.Theme, StringComparison.InvariantCultureIgnoreCase)) {
						theme = t;
						break;
					}
				}
				if (theme == null) { //no user-defined theme, let's check if the theme is program-defined
					foreach (EditorTheme t in DefaultEditorThemes.GetDefaultThemes()) {
						if (t.Name.Equals(config.Theme, StringComparison.InvariantCultureIgnoreCase)) {
							theme = t;
							break;
						}
					}
				}
				if (theme != null) {
					bool apply = Utils.Extensions.HasValidExtension(editor.Unit.Filename, config.SyntaxHighlightingExtensions);
					if (apply) {
						editor.SetTheme(theme);
					}
					else { // file extension not defined for syntax highlighting; remove any pending theme/syntax coloring
						editor.SetTheme(null);
					}
				}
			}
			else {
				editor.SetTheme(null);
			}
		}

		internal static void ApplyPreprocessorDefinitions(TextEditor editor, DevProject project) {
			if (editor == null || project == null) {
				return;
			}

			// just apply preprocessors if we have a C/C++ source or header file
			if (editor.Unit.Type == UnitTypeEnum.CppSource || editor.Unit.Type == UnitTypeEnum.CSource || editor.Unit.Type == UnitTypeEnum.Header) {

				// definition of default preprocessor macros (extracted from tdm-mingw using -posix -E -dM - < nul)
				// we just selected a few... list is to big
				string[] predefined = new string[] {
					"WIN32",
					"_WIN32",
					"__WIN32",
					"__WIN32__",
					"__MINGW32__",
					"__GNUC__=5",
					"__MSVCRT__",
				};

				// parse compiler parameters and extract #defines (-D)
				List<string> defines = Util.ExtractDefines(project.IsCpp ? project.CppCompilerParameters : project.CCompilerParameters);
				defines.AddRange(predefined);

				if (project.IsCpp) {
					defines.Add("__cplusplus");
					defines.Add("__GNUG__");
				}

				// we just check for null. even if length is zero, we must apply the empty definition to clear up old ones
				editor.SetPreprocessorDefinitions(defines.ToArray<string>());
			}
		}
	}
}
