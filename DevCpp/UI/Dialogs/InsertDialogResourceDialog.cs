using System;
using System.Text;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
    public partial class InsertDialogResourceDialog : Form {

        string[] values = new string[] { "WS_CAPTION", "DS_MODALFRAME", "WS_THICKFRAME", "WS_EX_CLIENTEDGE", "WS_EX_STATICEDGE", "WS_SYSMENU", "WS_MINIMIZEBOX", "WS_MAXIMIZEBOX", "WS_VSCROLL", "WS_HSCROLL", "WS_POPUP" };
        public InsertDialogResourceDialog() {
            InitializeComponent();
            OKButton.Enabled = false;

            TitleBarCheckBox.Tag = 0;
            ModalCheckBox.Tag = 1;
            ResizableCheckBox.Tag = 2;
            ClientEdgeCheckBox.Tag = 3;
            StaticEdgeCheckBox.Tag = 4;
            SystemMenuCheckBox.Tag = 5;
            MinimizeButtonCheckBox.Tag = 6;
            MaximizeButtonCheckBox.Tag = 7;
            VerticalScrollCheckBox.Tag = 8;
            HorizontalScrollCheckBox.Tag = 9;
            PopupCheckBox.Tag = 10;
        }

        private void CloseButtonClickEvent(object sender, EventArgs e) {
            DialogResult = DialogResult.Cancel;
        }

        private void RequiredFieldsTextBoxTextChangedEvent(object sender, EventArgs e) {
            OKButton.Enabled = (DialogIdTextBox.TextLength > 0 && TitleTextBox.TextLength > 0 && FontNameTextBox.TextLength > 0);
        }

        private void OKButtonClickEvent(object sender, EventArgs e) {
            if (!(DialogIdTextBox.TextLength > 0 && TitleTextBox.TextLength > 0 && FontNameTextBox.TextLength > 0)) {
                return;
            }
            DialogResult = DialogResult.OK;
        }

        public string FormattedResource {
            get {
                StringBuilder sb = new StringBuilder();

                if (HasExtendedStyle()) {
                    sb.AppendLine("{0} DIALOGEX {1}")
                        .AppendLine("STYLE WS_VISIBLE{2}")
                        .AppendLine("EXSTYLE {3}")
                        .AppendLine("CAPTION \"{4}\"")
                        .AppendLine("FONT {5}")
                        .AppendLine("BEGIN")
                        .AppendLine("END");

                    return string.Format(sb.ToString(),
                        DialogIdTextBox.Text.Trim(),
                        BuildCoordinates(),
                        BuildWindowsStyles(),
                        BuildWindowsExtendedStyles(),
                        TitleTextBox.Text.Trim(),
                        BuildFont());
                }
                sb.AppendLine("{0} DIALOGEX {1}")
                    .AppendLine("STYLE WS_VISIBLE{2}")
                    .AppendLine("CAPTION \"{3}\"")
                    .AppendLine("FONT {4}")
                    .AppendLine("BEGIN")
                    .AppendLine("END");

                return string.Format(sb.ToString(),
                    DialogIdTextBox.Text.Trim(),
                    BuildCoordinates(),
                    BuildWindowsStyles(),
                    TitleTextBox.Text.Trim(),
                    BuildFont());
            }
        }

        private bool HasExtendedStyle() {
            return (ClientEdgeCheckBox.Checked || StaticEdgeCheckBox.Checked);
        }

        private string BuildFont() {
            return string.Format("{0}, \"{1}\"", FontSizeNumericUpDown.Value, FontNameTextBox.Text.Trim());
        }

        private string BuildCoordinates() {
            return string.Format("{0}, {1}, {2}, {3}", LeftNumericUpDown.Value,
                        TopNumericUpDown.Value,
                        WidthNumericUpDown.Value,
                        HeightNumericUpDown.Value);
        }

        private string BuildWindowsStyles() {
            StringBuilder sb = new StringBuilder();
            CheckStyle(TitleBarCheckBox, sb);
            CheckStyle(ModalCheckBox, sb);
            CheckStyle(ResizableCheckBox, sb);
            CheckStyle(SystemMenuCheckBox, sb);
            CheckStyle(MinimizeButtonCheckBox, sb);
            CheckStyle(MaximizeButtonCheckBox, sb);
            CheckStyle(VerticalScrollCheckBox, sb);
            CheckStyle(HorizontalScrollCheckBox, sb);
            CheckStyle(PopupCheckBox, sb);
            return sb.ToString();
        }

        private string BuildWindowsExtendedStyles() {
            if (ClientEdgeCheckBox.Checked && StaticEdgeCheckBox.Checked) {
                return values[(int)ClientEdgeCheckBox.Tag] + " | " + values[(int)StaticEdgeCheckBox.Tag];
            }
            else if (ClientEdgeCheckBox.Checked) {
                return values[(int)ClientEdgeCheckBox.Tag];
            }
            return values[(int)StaticEdgeCheckBox.Tag];
        }

        private void CheckStyle(CheckBox optionCheckBox, StringBuilder sb) {
            if (optionCheckBox.Checked) {
                sb.Append(" | ").Append(values[(int)optionCheckBox.Tag]);
            }
        }
    }
}
