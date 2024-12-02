using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs.Generics {
    public partial class MessageBoxEx : Form {
        private bool checkd = false;

        private MessageBoxEx() {
            InitializeComponent();
            Button1.Click += Button1ClickEvent;
            Button2.Click += Button2ClickEvent;
            Button3.Click += Button3ClickEvent;
        }

        private void Button2ClickEvent(object sender, EventArgs e) {
            DialogResult = Button2.DialogResult;
        }

        private void Button1ClickEvent(object sender, EventArgs e) {
            DialogResult = Button1.DialogResult;
        }

        private void Button3ClickEvent(object sender, EventArgs e) {
            DialogResult = Button3.DialogResult;
        }

        public static System.Windows.Forms.DialogResult Show(string text, string caption, System.Windows.Forms.MessageBoxButtons buttons,
            System.Windows.Forms.MessageBoxIcon icon) {
            bool foo = false;
            return Show(text, caption, null, ref foo, buttons, icon, MessageBoxDefaultButton.Button1);
        }

        public static System.Windows.Forms.DialogResult Show(string text, string caption, System.Windows.Forms.MessageBoxButtons buttons,
            System.Windows.Forms.MessageBoxIcon icon, System.Windows.Forms.MessageBoxDefaultButton defaultButton) {
            bool foo = false;
            return Show(text, caption, null, ref foo, buttons, icon, defaultButton);
        }

        public static System.Windows.Forms.DialogResult Show(string text, string caption, string checkText, ref bool check,
            System.Windows.Forms.MessageBoxButtons buttons,
            System.Windows.Forms.MessageBoxIcon icon, System.Windows.Forms.MessageBoxDefaultButton defaultButton) {

            MessageBoxEx dialog = new MessageBoxEx();
            if (checkText == null) {
                dialog.MessageCheckBox.Visible = false;
            }
            else {
                dialog.MessageCheckBox.Visible = true;
                dialog.MessageCheckBox.Text = checkText;
                dialog.MessageCheckBox.Checked = check;
            }

            dialog.Text = caption;
            dialog.MessageLabel.Text = text;
            dialog.MessageLabel.Height = dialog.MessageLabel.PreferredHeight;
            if (dialog.MessageLabel.Height > 32) {
                dialog.MessageLabel.TextAlign = ContentAlignment.TopLeft;
            }
            else {
                dialog.MessageLabel.Height = 32;
                dialog.MessageLabel.TextAlign = ContentAlignment.MiddleLeft;
            }
            dialog.MessageCheckBox.Text = checkText;
            dialog.IsChecked = check;

            if (buttons == MessageBoxButtons.OK) {
                dialog.Button3.DialogResult = DialogResult.OK;
                dialog.Button3.Text = "OK";
                dialog.Button1.Visible = false;
                dialog.Button2.Visible = false;
            }
            else if (buttons == MessageBoxButtons.YesNo) {
                dialog.Button1.Visible = false;
                dialog.Button2.DialogResult = DialogResult.Yes;
                dialog.Button3.DialogResult = DialogResult.No;
                dialog.Button2.Text = "Yes";
                dialog.Button3.Text = "No";
            }
            else if (buttons == MessageBoxButtons.OKCancel) {
                dialog.Button1.Visible = false;
                dialog.Button2.DialogResult = DialogResult.OK;
                dialog.Button3.DialogResult = DialogResult.Cancel;
                dialog.Button2.Text = "OK";
                dialog.Button3.Text = "Cancel";
            }
            else if (buttons == MessageBoxButtons.YesNoCancel) {
                dialog.Button1.DialogResult = DialogResult.Yes;
                dialog.Button2.DialogResult = DialogResult.No;
                dialog.Button3.DialogResult = DialogResult.Cancel;
                dialog.Button1.Text = "Yes";
                dialog.Button2.Text = "No";
                dialog.Button3.Text = "Cancel";
            }

            var sii = new Win32.NativeWin32.SHSTOCKICONINFO();
            sii.cbSize = (UInt32)Marshal.SizeOf(typeof(Win32.NativeWin32.SHSTOCKICONINFO));

            switch (icon) {
                case MessageBoxIcon.Question:
                    Win32.NativeWin32.SHGetStockIconInfo(Win32.NativeWin32.SHSTOCKICONID.SIID_HELP, Win32.NativeWin32.SHGSI.SHGSI_ICON, ref sii);
                    break;
                case MessageBoxIcon.Information:
                    Win32.NativeWin32.SHGetStockIconInfo(Win32.NativeWin32.SHSTOCKICONID.SIID_INFO, Win32.NativeWin32.SHGSI.SHGSI_ICON, ref sii);
                    break;
                case MessageBoxIcon.Warning:
                    Win32.NativeWin32.SHGetStockIconInfo(Win32.NativeWin32.SHSTOCKICONID.SIID_WARNING, Win32.NativeWin32.SHGSI.SHGSI_ICON, ref sii);
                    break;
                case MessageBoxIcon.Error:
                    Win32.NativeWin32.SHGetStockIconInfo(Win32.NativeWin32.SHSTOCKICONID.SIID_ERROR, Win32.NativeWin32.SHGSI.SHGSI_ICON, ref sii);
                    break;
                default:
                    Win32.NativeWin32.SHGetStockIconInfo(Win32.NativeWin32.SHSTOCKICONID.SIID_INFO, Win32.NativeWin32.SHGSI.SHGSI_ICON, ref sii);
                    break;
            }
            dialog.SystemIconPictureBox.Image = Icon.FromHandle(sii.hIcon).ToBitmap();

            if (defaultButton == MessageBoxDefaultButton.Button1 && buttons == MessageBoxButtons.OK) {
                dialog.AcceptButton = dialog.Button3;
                dialog.CancelButton = dialog.Button3;
                dialog.Button3.Select();
            }
            else if (defaultButton == MessageBoxDefaultButton.Button1) {
                dialog.AcceptButton = dialog.Button1;
            }
            else if (defaultButton == MessageBoxDefaultButton.Button2) {
                dialog.CancelButton = dialog.Button2;
            }
            DialogResult result = dialog.ShowDialog();
            if (dialog.IsChecked) {
                check = true;
            }
            return result;
        }

        private bool IsChecked {
            set {
                MessageCheckBox.Checked = value;
            }
            get {
                return MessageCheckBox.Checked;
            }
        }

        private void MessageBoxExFormClosedEvent(object sender, FormClosedEventArgs e) {
            //DialogResult = DialogResult.No;
        }
    }
}
