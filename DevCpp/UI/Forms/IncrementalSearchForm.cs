using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevCpp.Editor;
using DevCpp.UI.Dialogs.FindReplace;
using ScintillaNET;

namespace DevCpp.UI.Forms {
    public partial class IncrementalSearchForm : Form {
        private TextEditor mEditor;

        public IncrementalSearchForm() {
            InitializeComponent();
        }

        public TextEditor TextEditor {
            set {
                mEditor = value;
            }
        }

        private void SearchTextBoxTextChangedEvent(object sender, EventArgs e) {
            if (mEditor == null) {
                return;
            }
            if (string.IsNullOrWhiteSpace(SearchTextBox.Text)) {
                mEditor.ClearSelection();
                UpdateTextBox(true);
                return;
            }
            string text = SearchTextBox.Text.Trim();
            if (text.Length == 1) {
                UpdateTextBox(mEditor.IncrementalSearch(text, true, false));
            }
            else {
                UpdateTextBox(mEditor.IncrementalSearch(text, true, false));
            }
        }

        private void IncrementalSearchFormKeyDownEvent(object sender, KeyEventArgs e) {
            if (e.Modifiers == Keys.Shift) {
                if (e.KeyCode == Keys.F3) {
                    SearchBackward(SearchTextBox.Text.Trim());
                }
            }
            else if (e.KeyCode == Keys.Escape) {
                FindDialog findDialog = FindDialog.Instance;
                findDialog.AddSearchText(SearchTextBox.Text.Trim());
                Close();
            }
            else if (e.KeyCode == Keys.F3) { // TODO: this key code must come from the current key mapping
                SearchForward(SearchTextBox.Text.Trim());
            }
        }

        private void IncrementalSearchFormLoadEvent(object sender, EventArgs e) {
            Point location = mEditor.RawHandle.PointToScreen(mEditor.Location);
            Location = new Point(location.X + mEditor.Size.Width - (Size.Width + 20 /* default increment */), 
                location.Y + 10 /* default increment */);
        }

        private void SearchForward(string text) {
            if (string.IsNullOrWhiteSpace(text)) {
                return;
            }
            mEditor.IncrementalSearch(text, true, true);
        }

        private void SearchBackward(string text) {
            if (string.IsNullOrWhiteSpace(text)) {
                return;
            }
            mEditor.IncrementalSearch(text, false, true);
        }

        private void ForwardButtonClickEvent(object sender, EventArgs e) {
            SearchForward(SearchTextBox.Text.Trim());
        }

        private void BackwardButtonClickEvent(object sender, EventArgs e) {
            SearchBackward(SearchTextBox.Text.Trim());
        }

        private void UpdateTextBox(bool found) {
            if (!found) {
                SearchTextBox.BackColor = ColorTranslator.FromHtml("#FFFF6666");
            }
            else {
                SearchTextBox.BackColor = SystemColors.Window;
            }
        }
    }
}
