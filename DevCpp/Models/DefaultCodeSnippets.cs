using DevCpp.Models.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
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
                Code = sb.ToString(),
				ReadOnly = true
            });

            mSnippets.Add(new CodeSnippet() {
                MenuEntry = "Date and Time",
                Description = "Date and time",
                Section = 0,
                Code = string.Format("{0}", DateTime.Now.ToString("dd/MM/yyyy HH:mm")),
				ReadOnly = true
            });

            mSnippets.Add(new CodeSnippet() {
				MenuEntry = "Main Function",
				Description = "Main entry point",
				Section = 1,
				Code =  "int main()\n" +
						"{\n" +
						"   return 0;\n" +
						"}"
			});

			mSnippets.Add(new CodeSnippet() {
				MenuEntry = "if ()",
				Description = "if statement",
				Section = 2,
				Code = "if (*|*) {\r\n}"
			});

            mSnippets.Add(new CodeSnippet() {
                MenuEntry = "switch ()",
                Description = "switch statement",
                Section = 2,
                Code =  "switch (*|*) {\n" +
                        "\tdefault:\r\n" +
                        "}"
            });

            mSnippets.Add(new CodeSnippet() {
				MenuEntry = "while ()",
				Description = "while loop",
				Section = 2,
				Code = "while (*|*) {\r\n}"
			});

			mSnippets.Add(new CodeSnippet() {
				MenuEntry = "do...while ()",
				Description = "do-while loop",
				Section = 2,
				Code = "do {\r\n} while(*|*);"
			});

			mSnippets.Add(new CodeSnippet() {
				MenuEntry = "for ()",
				Description = "for loop",
				Section = 2,
				Code = "for (*|*;;) {\r\n}"
			});

            mSnippets.Add(new CodeSnippet() {
                MenuEntry = "#ifdef",
                Description = "Preprocessor if",
                Section = 3,
                Code =  "#ifdef *|*\n" +
                        "\n" +
                        "#endif"
            });

            mSnippets.Add(new CodeSnippet() {
                MenuEntry = "#ifndef",
                Description = "Preprocessor !if",
                Section = 3,
                Code = "#ifndef *|*\n" +
                        "\n" +
                        "#endif"
            });

            mSnippets.Add(new CodeSnippet() {
                MenuEntry = "Class",
                Description = "Class definition",
                Section = 4,
                Code =	"class *|* {\n" +
						"\t//Private section\r\n" +
						"\tpublic:\n" +
                        "\t\t//Public declarations\r\n" +
                        "\tprotected:\n" +
                        "\t\t//Protected declarations\r\n" +
						"};"
            });

            mSnippets.Add(new CodeSnippet() {
                MenuEntry = "WinMain Function",
                Description = "Windows main entry point",
                Section = 5,
                Code = "int WINAPI \n" +
                        "WinMain(HINSTANCE hInstance, HINSTANCE hPrevInstance, LPSTR lpCmdLine, int nShowCmd)\n" +
                        "{\n" +
                        "*|*\n" +
                        "}"
            });

            mSnippets.Add(new CodeSnippet() {
				MenuEntry = "MessageBox",
				Description = "Win32 MessageBox",
				Section = 5,
				Code = "MessageBox(*|*, \"Hello\", \"Caption\", MB_OK);"
			});
		}

		public static Collection<CodeSnippet> GetDefaultCodeSnippets() {
			var snippets = mSnippets.Where(snippet => snippet.ReadOnly == false);
			return new Collection<CodeSnippet>(snippets.ToList());
		}

		public static Collection<CodeSnippet> GetReadOnlyCodeSnippets() {
			var snippets = mSnippets.Where(snippet => snippet.ReadOnly == true);
            return new Collection<CodeSnippet>(snippets.ToList());
        }
	}
}
