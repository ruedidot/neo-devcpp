using DevCpp.Debugger;
using System;
using System.Windows.Forms;

namespace DevCpp.UI.Views {

    public partial class DebugLogView : DevCppViewBase {

        public DebugLogView(string viewName) : base(viewName) {

            InitializeComponent();
            Dock = System.Windows.Forms.DockStyle.Fill;
            Name = "Debug Log";

            DebugSession.Instance.LogStreamOutput += delegate (string message) {
                Invoke((MethodInvoker)(() => {
                    AppendText(message);
                }));
            };
        }

        public override void OnActivate() {
            OutputTextBox.Clear();
        }

        public void AppendText(string message) {
            OutputTextBox.AppendText(message + "\r\n");
            OutputTextBox.Select(OutputTextBox.Text.Length, 0);
            OutputTextBox.ScrollToCaret();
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
    }
}
