using DevCpp.Editor.Helpers;
using DevCpp.Project.Entities;
using System;
using System.Threading;
using System.Windows.Forms;
using static DevCpp.UI.Dialogs.FindReplace.FindDialog;

namespace DevCpp.UI.Dialogs.FindReplace {
    public partial class FindInFilesProgressForm : Form {

        private DevProject mProject;
        private string mSearchText;
        private bool mCaseSensitive;
        private bool mWholeWords;
        private CancellationTokenSource tokenSource = new CancellationTokenSource();
        private CancellationToken token;
        private FindInFilesProgressEventHandler mMatchFoundHandler;

        public FindInFilesProgressForm(DevProject project, string searchText, bool caseSensitive, bool wholeWords, FindInFilesProgressEventHandler handler) {
            InitializeComponent();
            mProject = project;
            mSearchText = searchText;
            mCaseSensitive = caseSensitive;
            mWholeWords = wholeWords;
            mMatchFoundHandler = handler;
        }

        private void CloseButtonClickEvent(object sender, EventArgs e) {
            DialogResult = DialogResult.OK;
        }

        private void EnableControls(bool enable) {
            CloseButton.Enabled = enable;
            CancelButton.Enabled = !enable;
            CloseButton.Enabled = enable;
        }

        private async void FindInFilesProgressFormShownEvent(object sender, EventArgs e) {
            EnableControls(false);
            token = tokenSource.Token;

            FindInFilesProgressBar.Minimum = 0;
            FindInFilesProgressBar.Maximum = 100;

            var progress = new Progress<Tuple<double, string>>(t => {
                StatusLabel.Text = string.Format("{0}", t.Item2);
                FindInFilesProgressBar.Value = (int) t.Item1;
                /*
                https://stackoverflow.com/a/10939890
                */
                FindInFilesProgressBar.Value = (t.Item1 >= 1) ? (int)t.Item1 - 1 : (int) t.Item1;
                Console.WriteLine(FindInFilesProgressBar.Value);
            });
            int found = await new FindInFilesHelper().FindAllAsync(mProject, mSearchText, mCaseSensitive, mWholeWords, progress, mMatchFoundHandler);
            Close();
        }

        private void CancelButtonClickEvent(object sender, EventArgs e) {
            tokenSource.Cancel();
        }
    }
}
