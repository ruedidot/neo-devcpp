using DevCpp.Utils;
using System;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs
{
    public partial class EncodingDialog : Form {
		private Utils.EncodingInfo mEncodingInfo;

		public EncodingDialog() {
			InitializeComponent();
			var codePages = EncodingsHelper.GetEncodings();

			EncodingsComboBox.DisplayMember = "EncodingDisplay";
			EncodingsComboBox.DataSource = codePages;
		}

		internal Utils.EncodingInfo Encoding {
			get {
				return mEncodingInfo;
			}
			set {
				mEncodingInfo = value;
				int index = EncodingsComboBox.Items.IndexOf(mEncodingInfo);
				EncodingsComboBox.SelectedIndex = index;
			}
		}

		private void OKButtonClickEvent(object sender, EventArgs e) {
			mEncodingInfo = (Utils.EncodingInfo) EncodingsComboBox.SelectedItem;

		}
	}
}
