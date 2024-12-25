using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevCpp.Models.Entities;
using DevCpp.Editor.Themes;

namespace DevCpp.UI.Dialogs {
    public partial class CodeSnippetDialog : Form {
        private EditorTheme mTheme;
        private Font mFont;

        public CodeSnippetDialog() {
            InitializeComponent();
            TextChangedEvent(this, null);
        }

        public EditorTheme Theme {
            set {
                mTheme = value;
            }
        }

        public Font EditorFont {
            set {
                mFont = value;
            }
        }

        public CodeSnippet CodeSnippet {
            get {
                CodeSnippet snippet = new CodeSnippet();
                snippet.MenuEntry = MenuEntryText.Text;
                snippet.Section = (int)MenuSectionNumeric.Value;
                snippet.Description = DescriptionText.Text;
                snippet.Code = CodeSnippetScintilla.Text;
                return snippet;
            }
            set {
                CodeSnippet snippet = value;
                MenuEntryText.Text = snippet.MenuEntry;
                MenuSectionNumeric.Value = snippet.Section;
                DescriptionText.Text = snippet.Description;
                CodeSnippetScintilla.Text = snippet.Code;
            }
        }

        private void OKButtonClickEvent(object sender, EventArgs e) {
            Close();
        }

        private void CancelButtonClickEvent(object sender, EventArgs e) {
            Close();
        }

        private void TextChangedEvent(object sender, EventArgs e) {
            if (string.IsNullOrWhiteSpace(MenuEntryText.Text) || string.IsNullOrWhiteSpace(CodeSnippetScintilla.Text)) {
                OKButton.Enabled = false;
            }
            else {
                OKButton.Enabled = true;
            }
        }

        private void CodeSnippetDialogLoadEvent(object sender, EventArgs e) {
            EditorThemeHelper.ApplyFont(CodeSnippetScintilla, mFont);
            EditorThemeHelper.ApplyTheme(CodeSnippetScintilla, mTheme);
        }
    }
}
