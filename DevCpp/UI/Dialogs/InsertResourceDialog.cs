using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
    public partial class InsertResourceDialog : Form {
        private string mBaseDir;
        private Win32ResourceTypeEnum mWin32ResourceType;
        private PictureBox mIconPictureBox;
        private string mFilter;

        public enum Win32ResourceTypeEnum {
            Icon,
            Bitmap,
            Font
        }

        public InsertResourceDialog(string baseDir, Win32ResourceTypeEnum resourceType) {
            InitializeComponent();
            mBaseDir = baseDir;
            OKButton.Enabled = false;
            mWin32ResourceType = resourceType;

            mIconPictureBox = new PictureBox() {
                Parent = this,
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            PreviewGroupBox.Controls.Add(mIconPictureBox);

            switch (resourceType) {
                case Win32ResourceTypeEnum.Bitmap:
                    mFilter = "Bitmap (*.bmp) | *.bmp";
                    ResourceGroupBox.Text = "Bitmap";
                    break;
                case Win32ResourceTypeEnum.Icon:
                    mFilter = "Icons (*.ico) | *.ico";
                    ResourceGroupBox.Text = "Icon";
                    break;
                case Win32ResourceTypeEnum.Font:
                    mFilter = "True Type Fonts (*.ttf) | *.ttf";
                    ResourceGroupBox.Text = "Font";
                    break;
            }
        }

        private void CloseButtonClickEvent(object sender, EventArgs e) {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void FilenameTextBoxTextChangedEvent(object sender, EventArgs e) {
            OKButton.Enabled = (NameIdTextBox.TextLength > 0 && FilenameTextBox.TextLength > 0);
            PreviewCheckBox.Enabled = FilenameTextBox.TextLength > 0 && mWin32ResourceType != Win32ResourceTypeEnum.Font;
        }

        private void OKButtonClickEvent(object sender, EventArgs e) {
            DialogResult = DialogResult.OK;
            Close();
        }

        public string FormattedResource {
            get {
                string path = Path.GetDirectoryName(FilenameTextBox.Text.Trim());
                if (path.Equals(mBaseDir, StringComparison.InvariantCultureIgnoreCase)) {
                    return string.Format("{0}\t{1} \"{2}\"", NameIdTextBox.Text.Trim(), string.Format("{0}", mWin32ResourceType).ToUpper(), Path.GetFileName(FilenameTextBox.Text.Trim()));
                }
                return string.Format("{0}\t{1} \"{2}\"", NameIdTextBox.Text.Trim(), string.Format("{0}", mWin32ResourceType).ToUpper(), Utils.Util.ToPosix(FilenameTextBox.Text.Trim()));
            }
        }

        private void BrowseButtonClickEvent(object sender, EventArgs e) {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Select Icon";
            dialog.Multiselect = false;
            dialog.CheckFileExists = true;
            dialog.CheckPathExists = true;
            dialog.Filter = mFilter;
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK) {
                FilenameTextBox.Text = dialog.FileName;
                SetResourcePreview(dialog.FileName);
            }
        }

        private void SetResourcePreview(string filename) {
            switch (mWin32ResourceType) {
                case Win32ResourceTypeEnum.Icon:
                case Win32ResourceTypeEnum.Bitmap:
                    mIconPictureBox.Image = Image.FromFile(FilenameTextBox.Text.Trim());
                    break;
                case Win32ResourceTypeEnum.Font:
                    PreviewCheckBox.Enabled = false;
                    break;
            }
        }

        private void PreviewCheckBoxCheckedChangedEvent(object sender, EventArgs e) {
            if (PreviewCheckBox.Checked) {
                Width = Width + 200;
            }
            else {
                Width = Width - 200;
            }
        }
    }
}
