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

namespace DevCpp.UI.Dialogs
{
    public partial class CodeSnippetDialog : Form
    {
        private EditorTheme _theme;
        private Font _font;

        public CodeSnippetDialog()
        {
            InitializeComponent();
            MenuEntryTextChangedEvent(this, null);
        }

        public EditorTheme Theme
        {
            set 
            {
                _theme = value;
            }
        }

        public Font EditorFont
        {
            set
            {
                _font = value;
            }
        }

        public CodeSnippet CodeSnippet
        {
            get
            {
                CodeSnippet snippet = new CodeSnippet();
                snippet.MenuEntry = MenuEntryText.Text;
                snippet.Section = (int) MenuSectionNumeric.Value;
                snippet.Description = DescriptionText.Text;
                snippet.Code = CodeSnippetScintilla.Text;
                return snippet;
            }
            set
            {
                CodeSnippet snippet = value;
                MenuEntryText.Text = snippet.MenuEntry;
                MenuSectionNumeric.Value = snippet.Section;
                DescriptionText.Text = snippet.Description;
                CodeSnippetScintilla.Text = snippet.Code;
            }
        }

        private void OKButtonClickEvent(object sender, EventArgs e)
        {
            Close();
        }

        private void CancelButtonClickEvent(object sender, EventArgs e)
        {
            Close();
        }

        private void MenuEntryTextChangedEvent(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(MenuEntryText.Text))
            {
                OKButton.Enabled = false;
            }
            else
            {
                OKButton.Enabled = true;
            }
        }

        private void CodeSnippetDialogLoadEvent(object sender, EventArgs e)
        {
            EditorThemeHelper.ApplyFont(CodeSnippetScintilla, _font);
            EditorThemeHelper.ApplyTheme(CodeSnippetScintilla, _theme);
        }
    }
}
