using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
    public partial class WatchVisualizerDialog : Form {

        private string mVariable;
        private string mValue;

        public WatchVisualizerDialog(string variable, string value) {
            InitializeComponent();

            mVariable = variable;
            mValue = value;

            List<WatchVisualizerBase> visualizers = new List<WatchVisualizerBase>();
            visualizers.Add(new NoConversion());
            visualizers.Add(new Base64Encode());
            visualizers.Add(new Base64Decode());
            visualizers.Add(new URLEncode());
            visualizers.Add(new URLDecode());

            ConvertToComboBox.DataSource = visualizers;
            ConvertToComboBox.DisplayMember = "SchemaName";
            ConvertToComboBox.SelectedIndex = 0;

            VariableTextBox.Text = variable;
            VisualizationTextBox.Text = value;

            ConvertToComboBox.SelectedIndexChanged += ConvertToComboBoxSelectedIndexChangedEvent;
        }

        private void ShowError(string message) {
            if (ErrorLabel.Visible) return;

            ErrorLabel.Text = message;
            ErrorLabel.Visible = true;
            ValueLabel.Top = ValueLabel.Location.Y + ErrorLabel.Height;
            VisualizationTextBox.Top = VisualizationTextBox.Location.Y + ErrorLabel.Height;
            VisualizationTextBox.Height = VisualizationTextBox.Height - ErrorLabel.Height;
        }

        private void HideError() {
            if (ErrorLabel.Visible == false) return;

            ErrorLabel.Text = "";
            ErrorLabel.Visible = false;

            ValueLabel.Top = ValueLabel.Location.Y - ErrorLabel.Height;
            VisualizationTextBox.Top = VisualizationTextBox.Location.Y - ErrorLabel.Height;
            VisualizationTextBox.Height = VisualizationTextBox.Height + ErrorLabel.Height;
        }

        private void CloseButtonClickEvent(object sender, EventArgs e) {
            Close();
        }

        private void ConvertToComboBoxSelectedIndexChangedEvent(object sender, EventArgs e) {
            HideError();
            WatchVisualizerBase visualizer = (WatchVisualizerBase)ConvertToComboBox.SelectedValue;
            try {
                VisualizationTextBox.Text = visualizer.Visualize(mValue);
            }
            catch (FormatException fe) {
                ShowError(fe.Message);
            }
            catch (Exception ex) {
            }
        }

        private void WordWrapCheckBoxCheckedChangedEvent(object sender, EventArgs e) {
            VisualizationTextBox.WordWrap = WordWrapCheckBox.Checked;
        }

        private void WatchVisualizerDialogShownEvent(object sender, EventArgs e) {
            HideError();
        }
    }

    abstract class WatchVisualizerBase {

        public abstract string SchemaName { get; }

        internal abstract string Visualize(string value);
    }

    class NoConversion : WatchVisualizerBase {
        public override string SchemaName => "None";

        internal override string Visualize(string value) {
            return value;
        }
    }

    class Base64Encode : WatchVisualizerBase {
        public override string SchemaName => "Base64 Encode";

        internal override string Visualize(string value) {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(value));
        }
    }

    class Base64Decode : WatchVisualizerBase {
        public override string SchemaName => "Base64 Decode";

        internal override string Visualize(string value) {
            return Encoding.UTF8.GetString(Convert.FromBase64String(value));
        }
    }

    class URLEncode : WatchVisualizerBase {
        public override string SchemaName => "URL Encode";

        internal override string Visualize(string value) {
            return Uri.EscapeDataString(value);
        }
    }

    class URLDecode : WatchVisualizerBase {
        public override string SchemaName => "URL Decode";

        internal override string Visualize(string value) {
            return Uri.UnescapeDataString(value);
        }
    }
}
