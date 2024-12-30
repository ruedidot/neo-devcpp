using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace DevCpp.UI.Views {

    public partial class CompilerOutputView : DevCppViewBase {

        public CompilerOutputView(string viewName) : base(viewName) {

            InitializeComponent();
            Dock = System.Windows.Forms.DockStyle.Fill;
            Name = "Compiler Output";
        }

        public override void OnActivate() {
            OutputTextBox.Clear();
        }

        public void AppendText(string message) {
            OutputTextBox.AppendText(message + "\r\n");
            OutputTextBox.Select(OutputTextBox.Text.Length, 0);
            OutputTextBox.ScrollToCaret();
        }

        public override void Clear() {
            base.Clear();
            OutputTextBox.Clear();
        }

        private void ClearAllMenuClickEvent(object sender, EventArgs e) {
            OutputTextBox.Clear();
        }

        private void WordWrapMenuClickEvent(object sender, EventArgs e) {
            OutputTextBox.WordWrap = WordWrapMenu.Checked;
            // we need to enable/disable horizontal scrollbar
            OutputTextBox.ScrollBars = (WordWrapMenu.Checked ? ScrollBars.Vertical : ScrollBars.Both);
            OutputTextBox.ScrollToCaret();
        }

        private void SelectAllMenuClickEvent(object sender, EventArgs e) {
            OutputTextBox.SelectAll();
        }

        private void CopyMenuClickEvent(object sender, EventArgs e) {
            if (OutputTextBox.SelectionLength > 0) {
                Clipboard.SetText(OutputTextBox.SelectedText);
            }
        }

        private void SearchWithGoogleToolStripMenuItemClickEvent(object sender, EventArgs e) {
            Process.Start(string.Format("https://www.google.com/search?q={0}", OutputTextBox.SelectedText));
        }

        private void ContextMenuStripOpeningEvent(object sender, System.ComponentModel.CancelEventArgs e) {
            SearchWithGoogleToolStripMenuItem.Visible = OutputTextBox.SelectionLength > 0 ? true : false;
        }
    }
}
