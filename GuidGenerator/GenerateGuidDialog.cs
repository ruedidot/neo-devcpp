using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DevCpp.Support.Tools {
	public partial class GenerateGuidDialog : Form {
		private Guid generatedGuid;

		public GenerateGuidDialog() {
			InitializeComponent();
		}

		private void CloseButtonClickEvent(object sender, EventArgs e) {
			DialogResult = DialogResult.OK;
			Close();
		}

		private void GenerateGUIDDialogLoadEvent(object sender, EventArgs e) {
			generatedGuid = System.Guid.NewGuid();
			FormatGuid();
		}

		private void CopyButtonClickEvent(object sender, EventArgs e) {
			try {
			Clipboard.SetText(GeneratedGuidLabel.Text, TextDataFormat.Text);
            }
            catch { }
		}

		private void NewGuidButtonClickEvent(object sender, EventArgs e) {
			generatedGuid = System.Guid.NewGuid();
			FormatGuid();
		}

		private void FormatGuid() {
			string formattedGuid = string.Empty;

			if (GuidOption1RadioButton.Checked) {
				byte[] bytes = generatedGuid.ToByteArray();
				StringBuilder sb = new StringBuilder();
				sb.AppendLine(string.Format("// {{{0}}}", generatedGuid.ToString().ToUpper()));
				sb.AppendLine("IMPLEMENT_OLECREATE(<<class>>, <<external_name>>");
				sb.Append(string.Format("0x{0}{1}{2}{3}, 0x{4}{5}, 0x{6}{7}, ",
					bytes[3].ToString("x2"), bytes[2].ToString("x2"),
					bytes[1].ToString("x2"), bytes[0].ToString("x2"),
					bytes[5].ToString("x2"), bytes[4].ToString("x2"),
					bytes[7].ToString("x2"), bytes[6].ToString("x2")
				));

				sb.Append(string.Format("0x{0}, 0x{1}, 0x{2}, 0x{3}, 0x{4}, 0x{5}, 0x{6}, 0x{7});",
					bytes[8].ToString("x2"),
					bytes[9].ToString("x2"),
					bytes[10].ToString("x2"),
					bytes[11].ToString("x2"),
					bytes[12].ToString("x2"),
					bytes[13].ToString("x2"),
					bytes[14].ToString("x2"),
					bytes[15].ToString("x2")
				));
				formattedGuid = sb.ToString();
			}
			if (GuidOption2RadioButton.Checked) {
				byte[] bytes = generatedGuid.ToByteArray();
				StringBuilder sb = new StringBuilder();
				sb.AppendLine(string.Format("// {{{0}}}", generatedGuid.ToString().ToUpper()));
				sb.AppendLine("DEFINE_GUID(<<name>>,");
				sb.Append(string.Format("0x{0}{1}{2}{3}, 0x{4}{5}, 0x{6}{7}, ",
					bytes[3].ToString("x2"), bytes[2].ToString("x2"),
					bytes[1].ToString("x2"), bytes[0].ToString("x2"),
					bytes[5].ToString("x2"), bytes[4].ToString("x2"),
					bytes[7].ToString("x2"), bytes[6].ToString("x2")
				));
				
				sb.Append(string.Format("0x{0}, 0x{1}, 0x{2}, 0x{3}, 0x{4}, 0x{5}, 0x{6}, 0x{7});",
					bytes[8].ToString("x2"),
					bytes[9].ToString("x2"),
					bytes[10].ToString("x2"),
					bytes[11].ToString("x2"),
					bytes[12].ToString("x2"),
					bytes[13].ToString("x2"),
					bytes[14].ToString("x2"),
					bytes[15].ToString("x2")
				));
				formattedGuid = sb.ToString();
			}
			if (GuidOption3RadioButton.Checked) {
				byte[] bytes = generatedGuid.ToByteArray();
				StringBuilder sb = new StringBuilder();
				sb.AppendLine(string.Format("// {{{0}}}", generatedGuid.ToString().ToUpper()));
				sb.AppendLine("static const GUID <<name>> =");
				sb.Append("{ 0x");
				sb.Append(string.Format("{0}{1}{2}{3}, ",
					bytes[3].ToString("x2"), bytes[2].ToString("x2"), 
					bytes[1].ToString("x2"), bytes[0].ToString("x2")));
				sb.Append("0x");
				sb.Append(string.Format("{0}{1}, ", bytes[5].ToString("x2"), bytes[4].ToString("x2")));
				sb.Append("0x");
				sb.Append(string.Format("{0}{1}, ", bytes[7].ToString("x2"), bytes[6].ToString("x2")));
				sb.Append("{ ");
				sb.Append(string.Format("0x{0}, 0x{1}, 0x{2}, 0x{3}, 0x{4}, 0x{5}, 0x{6}, 0x{7}", 
					bytes[8].ToString("x2"), 
					bytes[9].ToString("x2"),
					bytes[10].ToString("x2"),
					bytes[11].ToString("x2"),
					bytes[12].ToString("x2"),
					bytes[13].ToString("x2"),
					bytes[14].ToString("x2"),
					bytes[15].ToString("x2")
					));
				sb.Append(" } };");
				formattedGuid = sb.ToString();
			}

			if (GuidOption4RadioButton.Checked) {
				formattedGuid = string.Format("{{{0}}}", generatedGuid.ToString().ToUpper());
			}
			if (GuidOption5RadioButton.Checked) {
				formattedGuid = string.Format("[Guid(\"{0}\")]", generatedGuid.ToString().ToUpper());
			}
			if (GuidOption6RadioButton.Checked) {
				formattedGuid = string.Format("<Guid(\"{0}\")>", generatedGuid.ToString().ToUpper());
			}
			GeneratedGuidLabel.Text = formattedGuid;
		}

		private void GuidOptionRadioButtonCheckedChangedEvent(object sender, EventArgs e) {
			FormatGuid();
		}
	}
}
