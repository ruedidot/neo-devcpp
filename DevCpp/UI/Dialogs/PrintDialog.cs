using System;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
    public partial class PrintDialog : Form {
        public PrintDialog() {
            InitializeComponent();
        }

        private void OKButtonClickEvent(object sender, EventArgs e) {
            DialogResult = System.Windows.Forms.DialogResult.OK;
            Close();
        }

        private void CancelButtonClickEvent(object sender, EventArgs e) {
            DialogResult = System.Windows.Forms.DialogResult.Cancel;
            Close();
        }
    }
}
