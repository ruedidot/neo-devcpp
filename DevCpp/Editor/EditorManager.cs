using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevCpp.Editor.Themes;
using ScintillaNET;

namespace DevCpp.Editor
{
    public class EditorManager
    {
        private TabControl _tabControl;
        private ContextMenuStrip _contextMenu;

        private int _untitled = 1;

        public EditorManager(TabControl tabControl, ContextMenuStrip contextMenu)
        {
            _tabControl = tabControl;
            _contextMenu = contextMenu;
        }

        private string GenerateFileName(bool resource)
        {
            // TODO: needs internationalization?
            // TODO: put extension in constants file.
            if (resource == true)
            {
                return "Untitled" + _untitled++ + ".rc";
            }
            else
            {
                return "Untitled" + _untitled++;
            }
        }

        public void Create(bool resource)
        {
            string filename = GenerateFileName(resource);
            TabPage tabPage = new TabPage();
            tabPage.Text = filename;
            TextEditor editor = new TextEditor(tabPage, _contextMenu);
            tabPage.Tag = editor;
            tabPage.ContextMenuStrip = _contextMenu;
            tabPage.Controls[0].Dock = DockStyle.Fill;
            _tabControl.TabPages.Add(tabPage);
            _tabControl.SelectedTab = tabPage;

            DevCpp.Configuration.DevCpp config = DevCpp.Configuration.ConfigurationSingleton.Instance.DevCpp;
            ApplyConfiguration(editor, config.Editor);
            editor.SetFocus();
        }

        public void Create(string filename)
        {
            TabPage tabPage = new TabPage();
            tabPage.Text = Path.GetFileName(filename);
            TextEditor editor = new TextEditor(tabPage, _contextMenu);
            tabPage.Tag = editor;
            tabPage.ContextMenuStrip = _contextMenu;
            tabPage.Controls[0].Dock = DockStyle.Fill;
            _tabControl.TabPages.Add(tabPage);
            _tabControl.SelectedTab = tabPage;

            DevCpp.Configuration.DevCpp config = DevCpp.Configuration.ConfigurationSingleton.Instance.DevCpp;
            if (config.Editor.SyntaxHighlighting)
            {
                string extension = Path.GetDirectoryName(filename);
                if (!string.IsNullOrWhiteSpace(config.Editor.SyntaxHighlightingExtensions))
                {
                    string[] extensions = config.Editor.SyntaxHighlightingExtensions.Split(';');
                    foreach (string ext in extensions)
                    {
                        if (extension.Equals(ext))
                        {
                            //editor.SetTheme(config.Editor.Theme);
                        }
                    }
                }
            }
            ApplyConfiguration(editor, config.Editor);
            editor.SetFocus();
        }

        public TextEditor ActiveEditor
        {
            get 
            {
                if (_tabControl == null || _tabControl.TabCount == 0)
                {
                    return null;
                }
                return (TextEditor) _tabControl.SelectedTab.Tag; 
            }
        }

        //
        // TODO: use List<string> instead.
        //
        //public string[] GetFilenames()
        //{
        //    if (_tabControl.TabCount < 1)
        //    {
        //        return null;
        //    }
        //    string[] filenames = new string[_tabControl.TabCount];
        //    int i = 0;
        //    foreach (TabPage tab in _tabControl.TabPages)
        //    {
        //        TextEditor editor = (TextEditor) tab.Tag;
        //        if (editor.Filename == null)
        //        {
        //            filenames[i] = tab.Text;
        //        }
        //        else
        //        {
        //            filenames[i] = editor.Filename;
        //        }
        //        i++;
        //    }
        //    return filenames;
        //}

        public void CloseEditor(TextEditor editor)
        {

        }

        public void CloseActiveEditor()
        {
            TextEditor editor = ActiveEditor;
            TabPage page = (TabPage) editor.Owner;
            _tabControl.TabPages.Remove(page);
        }

        public void NextEditor()
        {
            int index = _tabControl.SelectedIndex;
            if (index == -1 || _tabControl.TabCount == 1)
            {
                return;
            }
            index++;
            if (index < _tabControl.TabCount)
            {
                _tabControl.SelectedIndex = index;
            }
            else
            {
                _tabControl.SelectedIndex = 0;
            }
        }

        public void PreviousEditor()
        {
            int index = _tabControl.SelectedIndex;
            if (index == -1 || _tabControl.TabCount == 1)
            {
                return;
            }
            index--;
            if (index >= 0)
            {
                _tabControl.SelectedIndex = index;
            }
            else
            {
                _tabControl.SelectedIndex = _tabControl.TabCount - 1;
            }
        }

        public void ApplyConfiguration(TextEditor editor, DevCpp.Configuration.Editor config)
        {
            editor.ShowRightMargin(config.RightMargin.Visible, 
                config.RightMargin.Width, 
                ColorTranslator.FromHtml(config.RightMargin.Color));
            editor.ShowHiddenChars(config.ShowHiddenChars);
            editor.HighlightCurrentLine(config.HighlightCurrentLine, ColorTranslator.FromHtml(config.CurrentLineColor));
            editor.ShowMatchBraces(config.MatchBraces);
            editor.SetCaretFormat(config.InsertCaret, config.OverwriteCaret);
            editor.SetOvertype(!config.InsertModeAtStart);
            editor.SetGutter(config.Gutter.Visible);
            editor.SetLineNumbers(config.Gutter.Visible, config.Gutter.Width);
            Font gFont = new Font(config.Gutter.Font, config.Gutter.FontSize);
            editor.SetGutterFont(gFont);
            Font eFont = new Font(config.EditorFont, config.EditorFontSize);
            editor.SetTextFont(eFont);
        }
    }
}
