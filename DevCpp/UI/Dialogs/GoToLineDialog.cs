using System;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
    public partial class GoToLineDialog : Form {
        private int mMin = 1;
        private int mMax = 1;
        private int mLine = 1;

        private bool notANumber;

        public GoToLineDialog(int min, int max) {
            this.mMin = min;
            this.mMax = max;
            InitializeComponent();

            GoText.Text = "1";
            GoLabel.Text = GoLabel.Text + " (" + this.mMin + " ... " + this.mMax + "):";
        }

        private void LineTextChanged(object sender, EventArgs e) {
            if (GoText.TextLength != 0) {
                OKButton.Enabled = true;
            }
            else {
                OKButton.Enabled = false;
            }
        }

        private void CancelButtonClickEvent(object sender, EventArgs e) {
            DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        public int Line {
            get {
                return mLine;
            }
        }

        private void GotoFormActivatedEvent(object sender, EventArgs e) {
            GoText.Focus();
            GoText.SelectAll();
        }

        private void GotoFormShownEvent(object sender, EventArgs e) {
            GoText.Focus();
            GoText.SelectAll();
        }

        private void GoToDialogKeyUp(object sender, KeyEventArgs e) {
            if (e.KeyCode == Keys.Escape) {
                Close();
            }
        }

        private void GotoTextKeyDownEvent(object sender, KeyEventArgs e) {
            notANumber = false;

            if (e.KeyCode < Keys.D0 || e.KeyCode > Keys.D9) {
                if (e.KeyCode < Keys.NumPad0 || e.KeyCode > Keys.NumPad9) {
                    if (e.KeyCode != Keys.Back) {
                        notANumber = true;
                    }
                }
            }
            if (e.Modifiers == Keys.Shift) {
                notANumber = true;
            }
        }

        private void GotoTextKeyPressEvent(object sender, KeyPressEventArgs e) {
            if (notANumber) {
                e.Handled = true;
            }
        }

        private void OKButtonClickEvent(object sender, EventArgs e) {
            mLine = Int32.Parse(GoText.Text);
            DialogResult = DialogResult.OK;
        }
    }
}
