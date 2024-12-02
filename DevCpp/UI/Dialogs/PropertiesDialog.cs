using DevCpp.Project.Entities;
using System;
using System.IO;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
    public partial class PropertiesDialog : Form {
        private int mCodeLines = 0;
        private int mCommentLines = 0;
        private int mTotalLines = 0;
        private int mEmptyLines = 0;
        private int mIncludes = 0;

        private DevProject mProject;
        private Unit mUnit;

        public PropertiesDialog() {
            InitializeComponent();
        }

        public DevProject Project {
            set {
                mProject = value;
            }
        }

        public Unit Unit {
            set {
                mUnit = value;
            }
        }

        private void DoParse(string filename) {
            // TODO: do a better parser
            StreamReader reader = new StreamReader(filename, true);
            string line = "";
            while ((line = reader.ReadLine()) != null) {
                mTotalLines++;
                if (string.IsNullOrWhiteSpace(line.Trim())) {
                    mEmptyLines++;
                    continue;
                }
                else if (line.StartsWith("#include")) {
                    mIncludes++;
                }
                mCodeLines++;
            }
            reader.Close();
        }

        private void PropertiesDialogLoadEvent(object sender, EventArgs e) {
            mCodeLines = 0;
            mCommentLines = 0;
            mTotalLines = 0;
            mEmptyLines = 0;
            mIncludes = 0;

            if (mUnit.IsNew) {
                FilenameTextBox.Text = mUnit.Filename;
            }
            else {
                FileInfo fInfo = new FileInfo(mUnit.FullPath);
                if (!fInfo.Exists) {
                    return;
                }

                FilenameTextBox.Text = mUnit.Filename;
                if (mProject != null) {
                    ProjectTextBox.Text = string.IsNullOrWhiteSpace(mProject.ProjectName) ? string.Empty : mProject.ProjectName;
                }
                AbsoluteTextBox.Text = mUnit.FullPath;
                if (mProject != null) {
                    RelativeTextBox.Text = Path.Combine(mUnit.RelativePath, mUnit.Filename);
                }
                FileSizeTextBox.Text = fInfo.Length.ToString("N0");
                TimestampTextBox.Text = fInfo.LastWriteTime.ToString("M/d/yyyy H:mm:ss");

                if (mUnit.Type == UnitTypeEnum.CppSource || mUnit.Type == UnitTypeEnum.CSource || mUnit.Type == UnitTypeEnum.Header) {
                    DoParse(mUnit.FullPath);
                    TotalLinesTextBox.Text = mTotalLines.ToString();
                    CodeLinesTextBox.Text = mCodeLines.ToString();
                    EmptyLinesTextBox.Text = mEmptyLines.ToString();
                    IncludeFilesTextBox.Text = mIncludes.ToString();
                    CommentLinesTextBox.Text = mCommentLines.ToString();
                }
            }
        }

        private void PropertiesDialogActivatedEvent(object sender, EventArgs e) {
            OKButton.Focus();
        }
    }
}
