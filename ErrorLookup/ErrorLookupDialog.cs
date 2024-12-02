using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace DevCpp.Support.Tools {
	public partial class ErrorLookupDialog : Form {

        public const uint FORMAT_MESSAGE_ALLOCATE_BUFFER = 0x00000100;
        public const uint FORMAT_MESSAGE_IGNORE_INSERTS = 0x00000200;
        public const uint FORMAT_MESSAGE_FROM_SYSTEM = 0x00001000;
        public const uint FORMAT_MESSAGE_ARGUMENT_ARRAY = 0x00002000;
        public const uint FORMAT_MESSAGE_FROM_HMODULE = 0x00000800;
        public const uint FORMAT_MESSAGE_FROM_STRING = 0x00000400;

        [DllImport("Kernel32.dll", SetLastError = true)]
        public static extern Int32 FormatMessage(uint dwFlags, IntPtr lpSource, Int32 dwMessageId, uint dwLanguageId, ref IntPtr lpBuffer, uint nSize, IntPtr pArguments);

        public ErrorLookupDialog() {
			InitializeComponent();
		}

		private bool IsHexadecimal(string value) {
			string s = value;

			string hexChars = "ABCDEF";
			string numChars = "0123456789";
			bool isHex = true;
			foreach (char c in s.ToUpper()) {
				if (!hexChars.Contains(c))
				{
					if (!numChars.Contains(c))
					{
						isHex = false;
						break;
					}
                    else
                    {
                        isHex = true;
                    }

                    return isHex;
				}
				continue;
			}
			return isHex;
		}

		private void SearchButtonClickEvent(object sender, EventArgs e) {
			if (ErrorCodeTextBox.Text.Length == 0) {
				return;
			}

			string errorCode = ErrorCodeTextBox.Text.Trim();
			bool isHex = false;
			int value;
			try {
                if (errorCode.ToLower().StartsWith("0x"))
                {
					errorCode = errorCode.Substring(2);
                }
                value = int.Parse(errorCode);
			}
			catch {
				try
				{
					value = int.Parse(errorCode, System.Globalization.NumberStyles.HexNumber);
					isHex = true;
				}
				catch
				{
					MessageBox.Show("Invalid hexadecimal characters found.", "Error Lookup", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					return;
				}
			}

			if (isHex) {
				ErrorCodeTextBox.Text = "0x" + value.ToString("X8");
				ErrorCodeTextBox.SelectionLength = 0;
				ErrorCodeTextBox.SelectionStart = 0;
			}

			IntPtr messageBuffer = IntPtr.Zero;
			Int32 numChars = FormatMessage(
				FORMAT_MESSAGE_ALLOCATE_BUFFER | 
				FORMAT_MESSAGE_FROM_SYSTEM | 
				FORMAT_MESSAGE_IGNORE_INSERTS,
				IntPtr.Zero,
				(Int32) value,
				0,//0x0409, // Default en-US language
				ref messageBuffer,
				0,
				IntPtr.Zero);

			if (numChars == 0) {
				MessageBox.Show("Invalid error code.", "Error Lookup", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}

			string message = Marshal.PtrToStringAnsi(messageBuffer);
			ErrorMessageText.Text = message;
		}

		private void ErrorCodeTextBoxKeyPressEvent(object sender, KeyPressEventArgs e) {

		}

		private void CloseButtonClickEvent(object sender, EventArgs e) {
			DialogResult = DialogResult.OK;
			Close();
		}

		private void ErrorLookupDialogActivatedEvent(object sender, EventArgs e) {
			ErrorCodeTextBox.Focus();
		}
	}
}
