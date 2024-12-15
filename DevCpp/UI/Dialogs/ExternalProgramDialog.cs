using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevCpp.Configuration;
using DevCpp.Editor;
using DevCpp.Utils;

namespace DevCpp.UI.Dialogs {
    public partial class ExternalProgramDialog : Form {
        private ExternalProgram mProgram;

        public ExternalProgramDialog() {
            InitializeComponent();
        }

        public ExternalProgram ExternalProgram {
            get {
                return mProgram;
            }
        }

        private void OKButtonClickEvent(object sender, EventArgs e) {
            string extension = ExtensionText.Text.Trim();

            if (Path.GetExtension(extension) == null) {
                MessageBox.Show("Invalid extension. Please use *.<extension> format instead.", Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!extension.StartsWith("*.")) {
                if (extension.StartsWith(".")) {
                    extension = extension.Insert(0, "*");
                }
                else {
                    extension = extension.Insert(0, "*.");
                }
            }
            mProgram = new ExternalProgram {
                Extension = extension,
                Program = ExternalProgramText.Text.Trim()
            };
            DialogResult = System.Windows.Forms.DialogResult.OK;
            Close();
        }

        private void CancelButtonClickEvent(object sender, EventArgs e) {
            DialogResult = System.Windows.Forms.DialogResult.Cancel;
            Close();
        }

        private void InputTextChangedEvent(object sender, EventArgs e) {
            if (string.IsNullOrWhiteSpace(ExtensionText.Text.Trim()) ||
                string.IsNullOrWhiteSpace(ExternalProgramText.Text.Trim())) {
                OKButton.Enabled = false;
            }
            else {
                OKButton.Enabled = true;
            }
        }

        private void BrowseButtonClickEvent(object sender, EventArgs e) {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.CheckFileExists = true;
            dialog.CheckPathExists = true;
            dialog.Filter = FilterBuilder.FilterBuilderHelper.GetAllFilesFilter();
            DialogResult result = dialog.ShowDialog();
            if (result == System.Windows.Forms.DialogResult.OK) {
                ExternalProgramText.Text = dialog.FileName;
            }
        }
    }
}
