using DevCpp.Project.Entities;
using System;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
    public partial class ParametersDialog : Form {
        private ProgramParameters mParams;

        public ParametersDialog() {
            InitializeComponent();
        }

        public ProgramParameters Parameters {
            get {
                return mParams;
            }
            set {
                mParams = value;
                if (mParams == null) {
                    return;
                }
                ParametersTextBox.Text = mParams.Parameters;
            }
        }

        private void CancelButtonClickEvent(object sender, EventArgs e) {
            DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void ParametersDialogActivatedEvent(object sender, EventArgs e) {
            ParametersTextBox.Focus();
        }

        private void OKButtonClickEvent(object sender, EventArgs e) {
            if (mParams == null) {
                mParams = new ProgramParameters();
            }
            mParams.Parameters = ParametersTextBox.Text.Trim();
            DialogResult = System.Windows.Forms.DialogResult.OK;
        }
    }
}
