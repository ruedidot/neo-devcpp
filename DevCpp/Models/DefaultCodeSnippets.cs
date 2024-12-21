using DevCpp.Models.Entities;
using System;
using System.Collections.ObjectModel;
using System.Text;

namespace DevCpp.Models {
	static class DefaultCodeSnippets {
		private static Collection<CodeSnippet> mSnippets = new Collection<CodeSnippet>();

		static DefaultCodeSnippets() {
			StringBuilder sb = new StringBuilder();
			sb.AppendLine("/*");
			sb.AppendLine("  Name: ");
			sb.AppendLine("  Copyright: ");
			sb.AppendLine("  Author: ");
			sb.AppendFormat("  Date: {0}\r\n", DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
			sb.AppendLine("  Description: ");
			sb.Append("*/");

			mSnippets.Add(new CodeSnippet() {
				MenuEntry = "Comment Header",
				Description = "Comment header",
				Section = 0,
				Code = sb.ToString()
			});

			mSnippets.Add(new CodeSnippet() {
				MenuEntry = "Date and Time",
				Description = "Date and time",
				Section = 0,
				Code = string.Format("{0}", DateTime.Now.ToString("dd/MM/yyyy HH:mm"))
			});

			mSnippets.Add(new CodeSnippet() {
				MenuEntry = "Main Function",
				Description = "Main entry point",
				Section = 1,
				Code = "int main()\n" +
						"{\n" +
						"   return 0;\n" +
						"}"
			});

			mSnippets.Add(new CodeSnippet() {
				MenuEntry = "WinMain Function",
				Description = "Windows main entry point",
				Section = 1,
				Code = "int STDCALL\n" +
						"WinMain(HINSTANCE hInst, HINSTANCE hPrev, LPSTR lpCmd, int nShow)\n" +
						"{\n" +
						"\n" +
						"}"
			});

			mSnippets.Add(new CodeSnippet() {
				MenuEntry = "#ifdef",
				Description = "",
				Section = 2,
				Code = "#ifdef *|*\n" +
						"\n" +
						"#endif"
			});

			mSnippets.Add(new CodeSnippet() {
				MenuEntry = "#ifndef",
				Description = "",
				Section = 2,
				Code = "#ifndef *|*\n" +
						"\n" +
						"#endif"
			});

			mSnippets.Add(new CodeSnippet() {
				MenuEntry = "#include",
				Description = "",
				Section = 2,
				Code = @"#include """""
			});

			mSnippets.Add(new CodeSnippet() {
				MenuEntry = "if ()",
				Description = "if statement",
				Section = 3,
				Code = "if (*|*) {\r\n}"
			});

			mSnippets.Add(new CodeSnippet() {
				MenuEntry = "while ()",
				Description = "while loop",
				Section = 3,
				Code = "while (*|*) {\r\n}"
			});

			mSnippets.Add(new CodeSnippet() {
				MenuEntry = "do...while ()",
				Description = "do-while loop",
				Section = 3,
				Code = "do {\r\n} while(*|*);"
			});

			mSnippets.Add(new CodeSnippet() {
				MenuEntry = "for ()",
				Description = "for loop",
				Section = 3,
				Code = "for (*|*;;) {\r\n}"
			});

			mSnippets.Add(new CodeSnippet() {
				MenuEntry = "MessageBox",
				Description = "Win32 MessageBox",
				Section = 4,
				Code = "MessageBox(*|*, \"Hello\", \"Caption\", MB_OK);"
			});
		}

		public static Collection<CodeSnippet> GetDefaultCodeSnippets() {
			return mSnippets;
		}
	}
}
