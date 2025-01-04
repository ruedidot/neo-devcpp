using DevCpp.Configuration;
using DevCpp.Editor;
using DevCpp.Editor.Formatter;
using DevCpp.Editor.Themes;
using DevCpp.Models;
using DevCpp.Models.Entities;
using DevCpp.Utils;
using ScintillaNET;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
    public partial class EditorOptionsDialog : Form {
        private BindingSource mBindingThemes = new BindingSource();
        private BindingSource mBindingSyntaxTypes = new BindingSource();
        private BindingList<EditorTheme> mThemesCollection;
        private Collection<CodeSnippet> mSnippetsCollection;
        private DevCpp.Configuration.Editor mConfig;
        private EditorTheme mTheme;
        private Font mFont;

        public EditorOptionsDialog(DevCpp.Configuration.Editor config) {
            InitializeComponent();
            mConfig = config;

            // line numbers...
            CodeSampleScintilla.Margins[TextEditor.MARGIN_LINENUMBERS].Type = MarginType.Number;
            CodeSampleScintilla.Margins[TextEditor.MARGIN_LINENUMBERS].Width = 16;

            CodeSampleScintilla.Margins[2].Type = MarginType.Symbol;
            CodeSampleScintilla.Margins[2].Width = 0;
            CodeSampleScintilla.Margins[4].Width = 0;

            CodeSampleScintilla.Markers[TextEditor.MARKER_ERRORLINE_BACKGROUND].Symbol = MarkerSymbol.Background;
            CodeSampleScintilla.Markers[TextEditor.MARKER_ERRORLINE_BACKGROUND].SetBackColor(Color.Red);
            CodeSampleScintilla.Markers[TextEditor.MARKER_ERRORLINE_BACKGROUND].SetForeColor(Color.White);

            CodeSampleScintilla.Markers[TextEditor.MARKER_SELECTEDTEXT_BACKGROUND].Symbol = MarkerSymbol.Background;
            CodeSampleScintilla.Markers[TextEditor.MARKER_SELECTEDTEXT_BACKGROUND].SetBackColor(Color.Blue);
            CodeSampleScintilla.Markers[TextEditor.MARKER_SELECTEDTEXT_BACKGROUND].SetForeColor(Color.White);

            CodeSampleScintilla.Markers[TextEditor.MARKER_BACKTRACE_CURRENT_LINE_BACKGROUND].Symbol = MarkerSymbol.Background;
            CodeSampleScintilla.Markers[TextEditor.MARKER_BACKTRACE_CURRENT_LINE_BACKGROUND].SetBackColor(Color.Blue);
            CodeSampleScintilla.Markers[TextEditor.MARKER_BACKTRACE_CURRENT_LINE_BACKGROUND].SetForeColor(Color.White);

            CodeSampleScintilla.Markers[TextEditor.MARKER_BREAKPOINT_SET_BACKGROUND].Symbol = MarkerSymbol.Background;
            CodeSampleScintilla.Markers[TextEditor.MARKER_BREAKPOINT_SET_BACKGROUND].SetBackColor(Color.Blue);
            CodeSampleScintilla.Markers[TextEditor.MARKER_BREAKPOINT_SET_BACKGROUND].SetForeColor(Color.White);

            Collection<string> fonts = FontManager.Instance.FixedWidthFonts;
            foreach (string font in fonts) {
                EditorFontComboBox.Items.Add(font);
            }

            float[] sizes = { 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30 };
            foreach (float s in sizes) {
                EditorFontSizeComboBox.Items.Add(s);
            }

            mFont = new Font(mConfig.EditorFont, mConfig.EditorFontSize);

            EditorFontComboBox.DataBindings.Add("SelectedItem", mConfig, "EditorFont");
            EditorFontSizeComboBox.DataBindings.Add("SelectedItem", mConfig, "EditorFontSize");

            // sets up event handlers
            EditorFontComboBox.SelectedIndexChanged += FontsComboBoxSelectedIndexChanged;
            EditorFontSizeComboBox.SelectedIndexChanged += FontsComboBoxSelectedIndexChanged;
            FontsComboBoxSelectedIndexChanged(this, null);

            mThemesCollection = new BindingList<EditorTheme>();

            // load user defined themes, if any
            foreach (EditorTheme theme in mConfig.Themes) {
                // checks for duplicated themes (by Name)
                if (mThemesCollection.Any(t => t.Name == theme.Name)) {
                    continue;
                }
                // checks if there is a custom theme w/o name
                if (theme.Name.Equals(string.Empty)) {
                    continue;
                }
                else {
                    mThemesCollection.Add(theme);
                }
            }

            // now, load predefined (internal) themes and find out which ones are customized
            foreach (EditorTheme theme in DefaultEditorThemes.GetDefaultThemes()) {
                int index = mThemesCollection.IndexOf(theme);
                if (index >= 0) {
                    mThemesCollection[index].IsCustomized = true;
                }
                else {
                    mThemesCollection.Add(theme);
                }
            }

            foreach (EditorTheme theme in mThemesCollection) {
                if (theme.Name.Equals(mConfig.Theme)) {
                    mTheme = theme;
                    break;
                }
            }

            // bind all themes
            mBindingThemes.DataSource = mThemesCollection.OrderBy(theme => theme.Name);
            mBindingThemes.DataSourceChanged += (s, e) => {
                e.ToString();
            };
            ThemesComboBox.DataSource = mBindingThemes;
            ThemesComboBox.DisplayMember = "Name";
            ThemesComboBox.ValueMember = "Name";

            ThemesComboBox.DataBindings.Add("SelectedValue", mConfig, "Theme");
            ThemesComboBox.SelectedItem = mTheme;

            // load syntax types
            mBindingSyntaxTypes.DataSource = ((EditorTheme)mBindingThemes.Current).SyntaxTypeCollection;// new SyntaxTypeCollection().GetDefaultSyntaxTypes2();
            SyntaxTypeListBox.DataSource = mBindingSyntaxTypes;
            SyntaxTypeListBox.DisplayMember = "Type";
            SyntaxTypeListBox.ValueMember = "Type";

            BoldCheckBox.DataBindings.Add("Checked", mBindingSyntaxTypes, "IsBold");
            ItalicCheckBox.DataBindings.Add("Checked", mBindingSyntaxTypes, "IsItalic");
            UnderlineCheckBox.DataBindings.Add("Checked", mBindingSyntaxTypes, "IsUnderline");
            ForegroundColorPicker.DataBindings.Add("Color", mBindingSyntaxTypes, "Foreground");
            BackgroundColorPicker.DataBindings.Add("Color", mBindingSyntaxTypes, "Background");

            CodeSnippet[] array = new CodeSnippet[mConfig.CodeSnippets.Count];
            mConfig.CodeSnippets.CopyTo(array, 0);
            mSnippetsCollection = new Collection<CodeSnippet>(array.ToList());

            // Add readonly code snippets
            int i = 0;
            foreach (CodeSnippet snippet in DefaultCodeSnippets.GetReadOnlyCodeSnippets()) {
                mSnippetsCollection.Insert(i++, snippet);
            }

            foreach (CodeSnippet snippet in mSnippetsCollection) {
                ListViewItem row = new ListViewItem(snippet.MenuEntry);
                row.SubItems.Add(snippet.Section.ToString());
                row.SubItems.Add(snippet.Description);
                row.Tag = snippet;
                SnippetsListView.Items.Add(row);
            }
            if (SnippetsListView.Items.Count > 0) {
                SnippetsListView.Items[0].Selected = true;
            }

            AutoIndentCheckBox.DataBindings.Add("Checked", mConfig, "AutoIndent");
            BackspaceUnindentsCheckBox.DataBindings.Add("Checked", mConfig, "BackspaceUnindents");
            UseTabsCheckBox.DataBindings.Add("Checked", mConfig, "UseTabs", false, DataSourceUpdateMode.OnPropertyChanged);
            SmartTabCheckBox.DataBindings.Add("Checked", mConfig, "SmartTab", false, DataSourceUpdateMode.OnPropertyChanged);
            TabSizeUpDown.DataBindings.Add("Value", mConfig, "TabSize");
            IndentSizeUpDown.DataBindings.Add("Value", mConfig, "IndentSize");
            ShowHiddenLineCharactersCheckBox.DataBindings.Add("Checked", mConfig, "ShowHiddenLineCharacters");

            RightMarginCheckBox.DataBindings.Add("Checked", mConfig.RightMargin, "Visible");
            RightMarginWidthUpDown.DataBindings.Add("Value", mConfig.RightMargin, "Width");
            RightMarginColorPicker.DataBindings.Add("Color", mConfig.RightMargin, "Color");

            UseSyntaxHighlightingCheckBox.DataBindings.Add("Checked", mConfig, "SyntaxHighlighting");
            HighlightExtensionsTextBox.DataBindings.Add("Text", mConfig,
                "SyntaxHighlightingExtensions",
                false, DataSourceUpdateMode.OnPropertyChanged);
            HighlightCurrentLineCheckBox.DataBindings.Add("Checked", mConfig, "HighlightCurrentLine");
            CurrentLineColorPicker.DataBindings.Add("Color", mConfig, "CurrentLineColor", false, DataSourceUpdateMode.OnPropertyChanged);
            MatchingBracesCheckBox.DataBindings.Add("Checked", mConfig, "MatchBraces");

            CodeFoldingCheckBox.DataBindings.Add("Checked", mConfig.Gutter, "ShowCodeFolding");
            LineNumbersCheckBox.DataBindings.Add("Checked", mConfig.Gutter, "ShowLineNumbers");

            DefaultCodeCheckBox.DataBindings.Add("Checked", mConfig, "UseDefaultCode");

            // bug? binding to scintilla does not work as expected...
            DefaultCodeScintilla.DataBindings.Add("Text", mConfig, "DefaultCode", false, DataSourceUpdateMode.OnPropertyChanged);

            BracketStyleComboBox.DataSource = new BindingSource(EnumHelper.ToList(typeof(BracketStyleEnum)), null);
            BracketStyleComboBox.DisplayMember = "Value";
            BracketStyleComboBox.ValueMember = "Key";
            BracketStyleComboBox.DataBindings.Add("SelectedValue", mConfig.CodeFormatting, "BracketStyle", false, DataSourceUpdateMode.OnPropertyChanged);

            IndentStyleComboBox.DataSource = new BindingSource(EnumHelper.ToList(typeof(IndentStyleEnum)), null);
            IndentStyleComboBox.DisplayMember = "Value";
            IndentStyleComboBox.ValueMember = "Key";
            IndentStyleComboBox.DataBindings.Add("SelectedValue", mConfig.CodeFormatting, "IndentStyle", false, DataSourceUpdateMode.OnPropertyChanged);

            MaxLineLengthCheckBox.DataBindings.Add("Checked", mConfig.CodeFormatting, "EnableMaxLineLength");
            MaxLineLengthNumericUpDown.DataBindings.Add("Value", mConfig.CodeFormatting, "MaxLineLength");

            IndentNamespacesCheckBox.DataBindings.Add("Checked", mConfig.CodeFormatting.Indentation, "Namespaces", false, DataSourceUpdateMode.OnPropertyChanged);
            IndentClassesCheckBox.DataBindings.Add("Checked", mConfig.CodeFormatting.Indentation, "Classes", false, DataSourceUpdateMode.OnPropertyChanged);
            IndentSwitchesCheckBox.DataBindings.Add("Checked", mConfig.CodeFormatting.Indentation, "Switches", false, DataSourceUpdateMode.OnPropertyChanged);
            IndentCasesCheckBox.DataBindings.Add("Checked", mConfig.CodeFormatting.Indentation, "Cases", false, DataSourceUpdateMode.OnPropertyChanged);
            IndentModifiersCheckBox.DataBindings.Add("Checked", mConfig.CodeFormatting.Indentation, "Modifiers", false, DataSourceUpdateMode.OnPropertyChanged);
            IndentPreprocessorCheckBox.DataBindings.Add("Checked", mConfig.CodeFormatting.Indentation, "Preprocessor", false, DataSourceUpdateMode.OnPropertyChanged);

            EnableCodeCompletionCheckBox.DataBindings.Add("Checked", mConfig, "CodeCompletion");
            CodeCompletionCheckBoxCheckedChangedEvent(this, null);

            //CodeCompletionDefaultTextBox.Text = DefaultCodeCompletionCollection.GetDefaultCodeCompletionWords();
            //CodeCompletionUserTextBox.DataBindings.Add("Text", mConfig, "CodeCompletionWords", false, DataSourceUpdateMode.OnPropertyChanged);

            BracketStyleComboBox.SelectedItem = mConfig.CodeFormatting.BracketStyle;
            IndentStyleComboBox.SelectedItem = mConfig.CodeFormatting.IndentStyle;

#if DEBUG
            CodeFormattingSampleScintilla.ViewWhitespace = WhitespaceMode.VisibleAlways;
#endif
            AutoSaveEnabledCheckBox.DataBindings.Add("Checked", mConfig.AutoSave, "Enabled");
            IntervalNumericUpDown.DataBindings.Add("Value", mConfig.AutoSave, "Interval");

            // let's do the manual "binding" for the radio buttons
            switch (mConfig.AutoSave.Mode) {
                case AutoSaveModeEnum.CurrentOpenFile:
                    SaveCurrentFileRadioButton.Checked = true;
                    break;
                case AutoSaveModeEnum.AllOpenFiles:
                    SaveOpenFilesRadioButton.Checked = true;
                    break;
            }

            switch (mConfig.AutoSave.Format) {
                case AutoSaveFormatEnum.Original:
                    KeepOriginalFilenameRadioButton.Checked = true;
                    break;
                case AutoSaveFormatEnum.UnixTimestamp:
                    AppendUnixTimestampRadioButton.Checked = true;
                    break;
                case AutoSaveFormatEnum.FormattedTimestamp:
                    AppendFormattedTimestampRadioButton.Checked = true;
                    break;
            }
            AutoSaveEnabledCheckBoxCheckedChangedEvent(this, EventArgs.Empty);
        }

        public DevCpp.Configuration.Editor EditorConfig {
            get {
                return mConfig;
            }
        }

        private void OKButtonClickEvent(object sender, EventArgs e) {
            // themes setup
            mConfig.Themes.Clear();

            foreach (EditorTheme theme in mThemesCollection) {
                if (theme.IsCustomized) {
                    mConfig.Themes.Add(theme);
                }
            }
            mConfig.CodeSnippets.Clear();
            foreach (CodeSnippet snippet in mSnippetsCollection) {
                if (!snippet.ReadOnly) {
                    mConfig.CodeSnippets.Add(snippet);
                }
            }

            if (SaveCurrentFileRadioButton.Checked == true) {
                mConfig.AutoSave.Mode = AutoSaveModeEnum.CurrentOpenFile;
            }
            else if (SaveOpenFilesRadioButton.Checked == true) {
                mConfig.AutoSave.Mode = AutoSaveModeEnum.AllOpenFiles;
            }

            if (KeepOriginalFilenameRadioButton.Checked == true) {
                mConfig.AutoSave.Format = AutoSaveFormatEnum.Original;
            }
            else if (AppendUnixTimestampRadioButton.Checked == true) {
                mConfig.AutoSave.Format = AutoSaveFormatEnum.UnixTimestamp;
            }
            else if (AppendFormattedTimestampRadioButton.Checked == true) {
                mConfig.AutoSave.Format = AutoSaveFormatEnum.FormattedTimestamp;
            }

            DialogResult = DialogResult.OK;
        }

        private void CancelButtonClickEvent(object sender, EventArgs e) {
            DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void InsertButtonClickEvent(object sender, EventArgs e) {
            CodeSnippetDialog dialog = new CodeSnippetDialog();
            dialog.EditorFont = mFont;
            dialog.Theme = mTheme;

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK) {
                CodeSnippet snippet = dialog.CodeSnippet;
                ListViewItem row = new ListViewItem(snippet.MenuEntry);
                row.SubItems.Add(snippet.Section.ToString());
                row.SubItems.Add(snippet.Description);
                row.Tag = snippet;
                SnippetsListView.Items.Add(row);
                mSnippetsCollection.Add(snippet);

                SnippetsListView.Items[row.Index].Selected = true;
                SnippetsListView.Focus();
            }
        }

        private void DefaultCodeCheckedChangedEvent(object sender, EventArgs e) {
            DefaultCodeScintilla.Enabled = DefaultCodeCheckBox.Checked;
            if (DefaultCodeCheckBox.Checked == true) {
                DefaultCodeScintilla.Enabled = true;
                EditorThemeHelper.ApplyTheme(DefaultCodeScintilla, mTheme);
            }
            else {
                DefaultCodeScintilla.Styles[Style.Default].BackColor = SystemColors.Control;
                DefaultCodeScintilla.Styles[Style.Default].ForeColor = SystemColors.GrayText;

                DefaultCodeScintilla.StyleClearAll();
                DefaultCodeScintilla.Enabled = false;
            }
        }

        private void EditButtonClickEvent(object sender, EventArgs e) {
            if (SnippetsListView.SelectedItems.Count > 0) {
                ListView.SelectedIndexCollection selection =
                    SnippetsListView.SelectedIndices;
                if (selection.Count > 0) {
                    ListViewItem edited = SnippetsListView.Items[selection[0]];
                    CodeSnippet snippet = new CodeSnippet();
                    snippet.MenuEntry = edited.Text;
                    snippet.Section = Int32.Parse(edited.SubItems[1].Text);
                    snippet.Description = edited.SubItems[2].Text;
                    snippet.Code = CodeSnippetScintilla.Text;

                    CodeSnippetDialog dialog = new CodeSnippetDialog();
                    dialog.EditorFont = mFont;
                    dialog.Theme = mTheme;
                    dialog.CodeSnippet = snippet;

                    if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK) {
                        CodeSnippet s = dialog.CodeSnippet;
                        ListViewItem item = new ListViewItem(s.MenuEntry);
                        item.SubItems.Add(s.Section.ToString());
                        item.SubItems.Add(s.Description);
                        item.Tag = s;

                        mSnippetsCollection.RemoveAt(selection[0]);
                        SnippetsListView.Items.RemoveAt(selection[0]);
                        ListViewItem i = SnippetsListView.Items.Add(item);
                        mSnippetsCollection.Add(s);
                        SnippetsListView.Items[i.Index].Selected = true;
                        SnippetsListView.Focus();
                    }
                }
            }
        }

        private void RemoveButtonClickEvent(object sender, EventArgs e) {
            ListView.SelectedIndexCollection selection =
                SnippetsListView.SelectedIndices;
            if (selection.Count > 0) {
                CodeSnippet codeSnippet = (CodeSnippet)SnippetsListView.Items[selection[0]].Tag;
                if (codeSnippet.ReadOnly) {
                    return;
                }
                mSnippetsCollection.RemoveAt(selection[0]);
                SnippetsListView.Items.RemoveAt(selection[0]);
                SnippetsListView.Focus();
            }
        }

        private void SnippetsListViewSelectedIndexChangedEvent(object sender, EventArgs e) {
            if (SnippetsListView.SelectedIndices.Count > 0) {
                ListViewItem row = SnippetsListView.SelectedItems[0];
                if (((CodeSnippet)row.Tag).ReadOnly) {
                    EditButton.Enabled = false;
                    DeleteButton.Enabled = false;
                }
                else {
                    EditButton.Enabled = true;
                    DeleteButton.Enabled = true;
                }
                CodeSnippetScintilla.ReadOnly = false;
                CodeSnippetScintilla.Text = ((CodeSnippet)row.Tag).Code;
                CodeSnippetScintilla.ReadOnly = true;
            }
            else {
                EditButton.Enabled = false;
                DeleteButton.Enabled = false;
                CodeSnippetScintilla.ReadOnly = false;
                CodeSnippetScintilla.Text = String.Empty;
                CodeSnippetScintilla.ReadOnly = true;
            }
        }

        private void LoadCodeSyntaxThemeSample() {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("// Syntax preview");
            sb.AppendLine("#include <iostream>");
            sb.AppendLine("#include <cstdio>");
            sb.AppendLine("#include <conio.h>");
            sb.AppendLine("");
            sb.AppendLine("int main(int argc, char **argv)");
            sb.AppendLine("{");
            sb.AppendLine("    int numbers[20]; // breakpoint");
            sb.AppendLine("    float average, total;");
            sb.AppendLine("    for (int i = 0; i <= 19; i++) // execution line");
            sb.AppendLine("    {");
            sb.AppendLine("        numbers[i] = i;");
            sb.AppendLine("        Total += i; // error line");
            sb.AppendLine("    }");
            sb.AppendLine("    average = total / 20;");
            sb.AppendLine("    cout << numbers[0] << \"\\n\" << numbers[19] << \"\\n\";");
            sb.AppendLine("    cout << \"total: \" << total << \"\\nAverage: \" << average;");
            sb.AppendLine("    printf(\"\\n\\nPress any key...\");");
            sb.AppendLine("    getch();");
            sb.AppendLine("}");
            CodeSampleScintilla.Text = sb.ToString();

            // add a breakpoint line on line 8
            CodeSampleScintilla.Lines[7].MarkerAdd(TextEditor.MARKER_BREAKPOINT_SET_BACKGROUND);

            // add an active breakpoint line on line 10
            CodeSampleScintilla.Lines[9].MarkerAdd(TextEditor.MARKER_BACKTRACE_CURRENT_LINE_BACKGROUND);

            // add an error line on line 13
            CodeSampleScintilla.Lines[12].MarkerAdd(TextEditor.MARKER_ERRORLINE_BACKGROUND);

            // add a selected text line on line 19
            CodeSampleScintilla.Lines[18].MarkerAdd(TextEditor.MARKER_SELECTEDTEXT_BACKGROUND);
        }

        private void LoadCodeFormattingSample() {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("#ifdef _WIN32");
            sb.AppendLine("#include <windows.h>");
            sb.AppendLine("#ifndef NO_EXPORT");
            sb.AppendLine("#define EXPORT");
            sb.AppendLine("#endif");
            sb.AppendLine("#endif");
            sb.AppendLine("");
            sb.AppendLine("namespace foospace");
            sb.AppendLine("{");
            sb.AppendLine("class Foo // Code styling sample");
            sb.AppendLine("{");
            sb.AppendLine("    public:");
            sb.AppendLine("        Foo();");
            sb.AppendLine("        virtual ~Foo();");
            sb.AppendLine("};");
            sb.AppendLine("}");
            sb.AppendLine("");
            sb.AppendLine("int Foo(bool isBar)");
            sb.AppendLine("{");
            sb.AppendLine("    if (isBar)");
            sb.AppendLine("    {");
            sb.AppendLine("        cout << \"is for bar.\";");
            sb.AppendLine("        return 1;");
            sb.AppendLine("    }");
            sb.AppendLine("    else");
            sb.AppendLine("        return 0;");
            sb.AppendLine("");
            sb.AppendLine("    switch (isBar)");
            sb.AppendLine("{");
            sb.AppendLine("case 1:");
            sb.AppendLine("    a += 1;");
            sb.AppendLine("    break;");
            sb.AppendLine("");
            sb.AppendLine("case 2:");
            sb.AppendLine("{");
            sb.AppendLine("    a += 2;");
            sb.AppendLine("    break;");
            sb.AppendLine("}");
            sb.AppendLine("}");
            sb.AppendLine("}");
            CodeFormattingSampleScintilla.Text = sb.ToString();
        }

        private void FontsComboBoxSelectedIndexChanged(object sender, EventArgs e) {
            if (EditorFontComboBox.SelectedIndex == -1 || EditorFontSizeComboBox.SelectedIndex == -1) {
                return;
            }
            string fontFamily = (string)EditorFontComboBox.Items[EditorFontComboBox.SelectedIndex];
            float size = (float)EditorFontSizeComboBox.Items[EditorFontSizeComboBox.SelectedIndex];
            mFont = new Font(fontFamily, size);
            ApplyFont();
            ApplyTheme(mTheme);
        }

        private void ThemesComboBoxSelectedIndexChangedEvent(object sender, EventArgs e) {
            EditorTheme theme = (EditorTheme)ThemesComboBox.SelectedItem;
            if (theme == null) {
                return;
            }
            mBindingSyntaxTypes.DataSource = new BindingSource() { DataSource = theme.SyntaxTypeCollection };
            ApplyTheme(theme);
            mTheme = theme;

            ResetThemeButton.Enabled = theme.IsCustomized;
        }

        private void ApplyFormatting() {
            string formattedText = AStyleInterface.Instance.FormatSource(CodeFormattingSampleScintilla.Text, 
                AStyleFormattingOptions.Builder(mConfig.CodeFormatting, mConfig.IndentSize));
            if (string.IsNullOrWhiteSpace(formattedText)) {
                return;
            }

            CodeFormattingSampleScintilla.ReadOnly = false;
            int firstLineVisible = CodeFormattingSampleScintilla.FirstVisibleLine;
            CodeFormattingSampleScintilla.IndentWidth = mConfig.IndentSize;
            CodeFormattingSampleScintilla.IndentationGuides = IndentView.LookBoth;
            CodeFormattingSampleScintilla.UseTabs = mConfig.UseTabs;
            CodeFormattingSampleScintilla.Text = formattedText;
            CodeFormattingSampleScintilla.ReadOnly = true;
            CodeFormattingSampleScintilla.FirstVisibleLine = firstLineVisible;
        }

        private void ApplyTheme(EditorTheme theme) {
            if (theme == null) {
                return;
            }
            EditorThemeHelper.ApplyTheme(CodeSampleScintilla, theme);
            EditorThemeHelper.ApplyTheme(DefaultCodeScintilla, theme);
            EditorThemeHelper.ApplyTheme(CodeSnippetScintilla, theme);
            EditorThemeHelper.ApplyTheme(CodeFormattingSampleScintilla, theme);
        }

        private void ApplyFont() {
            string fontFamily = null;
            if (EditorFontComboBox.SelectedIndex == -1) {
                fontFamily = mConfig.EditorFont;
            }
            else {
                fontFamily = (string)EditorFontComboBox.Items[EditorFontComboBox.SelectedIndex];
            }

            float size = 9.0F;
            if (EditorFontSizeComboBox.SelectedIndex == -1) {
                size = mConfig.EditorFontSize;
            }
            else {
                size = (float)EditorFontSizeComboBox.Items[EditorFontSizeComboBox.SelectedIndex];
            }
            mFont = new Font(fontFamily, size);

            EditorThemeHelper.ApplyFont(CodeSampleScintilla, mFont);
            EditorThemeHelper.ApplyFont(DefaultCodeScintilla, mFont);
            EditorThemeHelper.ApplyFont(CodeSnippetScintilla, mFont);
            EditorThemeHelper.ApplyFont(CodeFormattingSampleScintilla, mFont);
        }

        private void SyntaxTypeListBoxSelectedIndexChangedEvent(object sender, EventArgs e) {
            SyntaxType type = (SyntaxType)mBindingSyntaxTypes.Current;
            EditorTheme theme = (EditorTheme)ThemesComboBox.SelectedItem;
            if (type == null || theme == null) {
                return;
            }
            // disable bold, italic, underline styles if syntax type is a marker
            BoldCheckBox.Enabled =
                ItalicCheckBox.Enabled =
                UnderlineCheckBox.Enabled = !type.IsMarker;
        }

        private void UseSyntaxHighlightingCheckBoxCheckedChangedEvent(object sender, EventArgs e) {
            HighlightExtensionsTextBox.Enabled = UseSyntaxHighlightingCheckBox.Checked;
        }

        private void RightMarginCheckBoxCheckedChangedEvent(object sender, EventArgs e) {
            RightMarginWidthUpDown.Enabled =
                RightMarginColorPicker.Enabled = RightMarginCheckBox.Checked;
        }

        private void HighlightCurrentLineCheckBoxCheckedChangedEvent(object sender, EventArgs e) {
            CurrentLineColorPicker.Enabled = HighlightCurrentLineCheckBox.Checked;
        }

        private void ApplyCustomStyle() {
            mBindingSyntaxTypes.CurrencyManager.Refresh();
            EditorTheme theme = (EditorTheme)ThemesComboBox.SelectedItem;
            ((EditorTheme)mBindingThemes.CurrencyManager.Current).IsCustomized = true;
            theme.IsCustomized = true;
            ApplyTheme(theme);
            mBindingThemes.ResetBindings(false);
            mBindingSyntaxTypes.ResetBindings(false);
            ThemesComboBoxSelectedIndexChangedEvent(this, null);
        }

        private void BoldCheckBoxClickEvent(object sender, EventArgs e) {
            bool check = BoldCheckBox.Checked;
            SyntaxType st = (SyntaxType)mBindingSyntaxTypes.Current;
            st.IsBold = check;
            ApplyCustomStyle();
        }

        private void ItalicCheckBoxClickEvent(object sender, EventArgs e) {
            bool check = ItalicCheckBox.Checked;
            SyntaxType st = (SyntaxType)mBindingSyntaxTypes.Current;
            st.IsItalic = check;
            ApplyCustomStyle();
        }

        private void UnderlineCheckBoxClickEvent(object sender, EventArgs e) {
            bool check = UnderlineCheckBox.Checked;
            SyntaxType st = (SyntaxType)mBindingSyntaxTypes.Current;
            st.IsUnderline = check;

            mBindingSyntaxTypes.CurrencyManager.Refresh();
            EditorTheme theme = (EditorTheme)ThemesComboBox.SelectedItem;
            theme.IsCustomized = true;
            ApplyTheme(theme);
        }

        private void ForegroundColorChangedEvent(object sender, EventArgs e) {
            string color = ForegroundColorPicker.Color;
            SyntaxType st = (SyntaxType)mBindingSyntaxTypes.Current;
            st.Foreground = color;

            mBindingSyntaxTypes.CurrencyManager.Refresh();
            EditorTheme theme = (EditorTheme)ThemesComboBox.SelectedItem;

            ((EditorTheme)mBindingThemes.CurrencyManager.Current).IsCustomized = true;
            ApplyTheme(theme);
        }

        private void BackgroundColorChangedEvent(object sender, EventArgs e) {
            string color = BackgroundColorPicker.Color;
            SyntaxType st = (SyntaxType)mBindingSyntaxTypes.Current;
            st.Background = color;

            mBindingSyntaxTypes.CurrencyManager.Refresh();
            EditorTheme theme = (EditorTheme)ThemesComboBox.SelectedItem;
            theme.IsCustomized = true;
            ApplyTheme(theme);
        }

        private void EditorOptionsDialogLoadEvent(object sender, EventArgs e) {
            LoadCodeSyntaxThemeSample();
            LoadCodeFormattingSample();
            ApplyFont();

            foreach (EditorTheme theme in mThemesCollection) {
                if (theme.Name.Equals(mConfig.Theme)) {
                    ApplyTheme(theme);
                    mTheme = theme;
                    break;
                }
            }
            CodeSampleScintilla.ReadOnly = true;
            CodeFormattingSampleScintilla.ReadOnly = true;

            EditorThemeHelper.ApplyTheme(CodeFormattingSampleScintilla, DefaultEditorThemes.GetTheme("Classic"));

            DefaultCodeCheckedChangedEvent(this, null);

            RightMarginCheckBoxCheckedChangedEvent(this, null);
            HighlightCurrentLineCheckBoxCheckedChangedEvent(this, null);
            UseSyntaxHighlightingCheckBoxCheckedChangedEvent(this, null);
            IndentClassesCheckBoxCheckedChangedEvent(this, null);
        }

        private void CodeCompletionCheckBoxCheckedChangedEvent(object sender, EventArgs e) {
            //CodeCompletionDefaultTextBox.Enabled = CodeCompletionUserTextBox.Enabled =
            //    EnableCodeCompletionCheckBox.Checked;
        }

        private void ThemesComboBoxFormatEvent(object sender, ListControlConvertEventArgs e) {
            EditorTheme theme = ((EditorTheme)e.ListItem);
            e.Value = (theme.IsCustomized ? theme.Name + " (modified)" : theme.Name);
        }

        private void ResetThemeButtonClickEvent(object sender, EventArgs e) {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to reset the current theme to its original values?",
                Constants.ApplicationName,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (result == System.Windows.Forms.DialogResult.Yes) {
                EditorTheme customizedTheme = (EditorTheme)ThemesComboBox.SelectedItem;
                if (customizedTheme == null) {
                    return;
                }
                int index = mThemesCollection.IndexOf(customizedTheme);
                if (index != -1 && index < mThemesCollection.Count) {
                    EditorTheme defaultTheme = DefaultEditorThemes.GetTheme(mThemesCollection[index].Name);
                    if (defaultTheme != null) {
                        mThemesCollection[index].IsCustomized = false;
                        mThemesCollection[index].SyntaxTypeCollection = defaultTheme.SyntaxTypeCollection;
                        mThemesCollection.ResetBindings();
                        mBindingThemes.ResetBindings(true);
                        mBindingSyntaxTypes.ResetBindings(true);
                        ThemesComboBoxSelectedIndexChangedEvent(this, null);
                    }
                }
            }
        }

		private void BracketStyleComboBoxSelectedIndexChangedEvent(object sender, EventArgs e) {
            ApplyFormatting();
        }

        private void IndentStyleComboBoxSelectedIndexChangedEvent(object sender, EventArgs e) {
            ApplyFormatting();
        }

        private void IndentNamespacesCheckBoxClickEvent(object sender, EventArgs e) {
            ApplyFormatting();
        }

		private void IndentClassesCheckBoxClickEvent(object sender, EventArgs e) {
            ApplyFormatting();
        }

		private void IndentModifiersCheckBoxClickEvent(object sender, EventArgs e) {
            ApplyFormatting();
        }

		private void IndentSwitchesCheckBoxClickEvent(object sender, EventArgs e) {
            ApplyFormatting();
        }

		private void IndentCasesCheckBoxClickEvent(object sender, EventArgs e) {
            ApplyFormatting();
        }

		private void IndentPreprocessorCheckBoxClickEvent(object sender, EventArgs e) {
            ApplyFormatting();
        }

		private void IndentTabWidthNumericUpDownValueChangedEvent(object sender, EventArgs e) {
            MaxLineLengthNumericUpDown.DataBindings["Value"].WriteValue(); // force update
            ApplyFormatting();
		}

		private void IndentClassesCheckBoxCheckedChangedEvent(object sender, EventArgs e) {
            if (IndentClassesCheckBox.Checked) {
                IndentModifiersCheckBox.Enabled = false;
            }
            else {
                IndentModifiersCheckBox.Enabled = true;
            }
        }

		private void UseTabsCheckBoxCheckedChangedEvent(object sender, EventArgs e) {
            if (UseTabsCheckBox.Checked) {
                if (SmartTabCheckBox.Checked) {
                    mConfig.SmartTab = false;
                }
            }
        }

		private void SmartTabCheckBoxCheckedChangedEvent(object sender, EventArgs e) {
            if (SmartTabCheckBox.Checked) {
                if (UseTabsCheckBox.Checked) {
                    mConfig.UseTabs = false;
                }
            }
        }

        private void MaxLineLengthCheckBoxCheckedChangedEvent(object sender, EventArgs e) {
            MaxLineLengthNumericUpDown.Enabled = MaxLineLengthCheckBox.Checked;
		}

        private void AutoSaveEnabledCheckBoxCheckedChangedEvent(object sender, EventArgs e) {
            AutoSaveOptionsGroupBox.Enabled = AutoSaveEnabledCheckBox.Checked;
        }

        private void UpdateSampleFilename() {
            string filename = "main";
            if (KeepOriginalFilenameRadioButton.Checked) {
                filename += ".cpp";
            }
            else if (AppendUnixTimestampRadioButton.Checked) {
                filename += "." + UnixTimeNow().ToString() + ".cpp";
            }
            else {
                filename += "." + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".cpp";
            }
            SampleFilenameTextBox.Text = filename;
        }

        private long UnixTimeNow() {
            var timeSpan = (DateTime.Now - new DateTime(1970, 1, 1, 0, 0, 0));
            return (long)timeSpan.TotalSeconds;
        }

        private void SaveFormatRadioButtonCheckedChangedEvent(object sender, EventArgs e) {
            UpdateSampleFilename();
        }
    }
}
