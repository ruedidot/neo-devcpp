using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DevCpp.UI.Controls.Generic {
	public partial class RichTextBoxEx : RichTextBox {
		public RichTextBoxEx() {
			InitializeComponent();
		}
        protected override void OnHandleCreated(EventArgs e) {
            base.OnHandleCreated(e);
            Win32.NativeWin32.HideCaret(this.Handle);
        }

        protected override void OnEnter(EventArgs e) {
            base.OnEnter(e);
            Win32.NativeWin32.HideCaret(this.Handle);
        }

        protected override void OnGotFocus(EventArgs e) {
            base.OnGotFocus(e);
            Win32.NativeWin32.HideCaret(this.Handle);
        }

        protected override void OnMouseDown(MouseEventArgs e) {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
                Win32.NativeWin32.HideCaret(this.Handle);
        }
    }
}
