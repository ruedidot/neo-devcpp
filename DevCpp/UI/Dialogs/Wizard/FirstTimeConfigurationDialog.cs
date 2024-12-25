using DevCpp.Configuration;
using DevCpp.Models;
using DevCpp.Resources.Themes;
using DevCpp.Utils;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Forms;
using static DevCpp.Resources.Themes.DefaultUIThemes;

namespace DevCpp.UI.Dialogs.Wizard {
    public partial class FirstTimeConfigurationDialog : Form {
        private DevCpp.Configuration.DevCpp mConfig;
        private Collection<FileAssociation> mAssociations = DefaultFileAssociation.GetDefaultFileAssociations();

        public FirstTimeConfigurationDialog() {
            InitializeComponent();
            DelphiStyleCheckBox.Text = "Delphi\u2122 style buttons";

            // set all true for first time
            foreach (FileAssociation association in mAssociations) {
                association.IsRegistered = true;
            }

            DevThemeComboBox.DataSource = DefaultUIThemes.GetUIThemes();

            DevThemeComboBox.DisplayMember = "ThemeAsString";
            DevThemeComboBox.ValueMember = "Theme";
            DevThemeComboBox.SelectedItem = DefaultUIThemes.UIThemeEnum.Blue;
        }

        public DevCpp.Configuration.DevCpp Configuration {
            get {
                return mConfig;
            }
            set {
                mConfig = value;
            }
        }

        private void DelphiStyleCheckBoxCheckedChangedEvent(object sender, EventArgs e) {
            if (DelphiStyleCheckBox.Checked) {
                OKButton.DelphiStyle = UI.Controls.Generic.ButtonEx.StyledButtonExEnum.OK;
                CancelButton.DelphiStyle = UI.Controls.Generic.ButtonEx.StyledButtonExEnum.Cancel;
                mConfig.Application.DelphiButtons = true;
            }
            else {
                OKButton.DelphiStyle = UI.Controls.Generic.ButtonEx.StyledButtonExEnum.None;
                CancelButton.DelphiStyle = UI.Controls.Generic.ButtonEx.StyledButtonExEnum.None;
                mConfig.Application.DelphiButtons = false;
            }
        }

        private void DevThemeComboBoxSelectedIndexChangedEvent(object sender, EventArgs e) {
            UITheme theme = (UITheme)DevThemeComboBox.SelectedItem;
            if (theme == null) {
                return;
            }
            SamplePictureBox.Image = UpperCaseMenuCheckBox.Checked ? theme.UpperCaseSampleImage : theme.LowerCaseSampleImage;
        }

        private void FirstTimeConfigurationDialogShownEvent(object sender, EventArgs e) {
            MessageBox.Show(this, string.Format("This is a pre-alpha version of {0}.\r\n\r\n" +
                "You may find several bugs and instability so please report bugs at 'https://github.com/ruedidot/neo-devcpp/issues'. We provide updates often, so be sure to check for them in Help | Check for Updates menu option.\r\n\r\n" +
                "Your config files will be stored in {1}.", Constants.ApplicationName, Path.GetDirectoryName(ConfigurationSingleton.Instance.Filename)),
                "Pre-Alpha Version Notice", MessageBoxButtons.OK, MessageBoxIcon.None);
        }

        private void FirstTimeConfigurationDialogClosingEvent(object sender, FormClosingEventArgs e) {
            if ((e.CloseReason == CloseReason.None || e.CloseReason == CloseReason.UserClosing) && DialogResult == DialogResult.Cancel) {
                // cancel the wizard and close everything.
                if (MessageBox.Show("Are you sure you want to cancel the first time configuration wizard and exit the application?",
                    Constants.ApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) {
                    DialogResult = System.Windows.Forms.DialogResult.Cancel;
                }
                else {
                    DialogResult = DialogResult.None;
                    e.Cancel = true;
                }
            }
        }

        private void OKButtonClickEvent(object sender, EventArgs e) {
            mConfig.Application.ShowTipsAtStartup = ShowTipsAtStartupCheckBox.Checked;
            mConfig.Application.ConfirmOnExit = ConfirmApplicationExitCheckBox.Checked;

            UITheme theme = (UITheme)DevThemeComboBox.SelectedItem;
            mConfig.Application.UITheme = theme.Theme;
            mConfig.Application.UpperCaseMenus = UpperCaseMenuCheckBox.Checked;
            mConfig.Application.DelphiButtons = DelphiStyleCheckBox.Checked;
            mConfig.Application.FileAssociationCollection = mAssociations;

            // Load default code snippets
            mConfig.Editor.CodeSnippets = DefaultCodeSnippets.GetDefaultCodeSnippets();

            // Set internal tools (Error Lookup and Guid Generator)
            mConfig.Environment.ExternalToolCollection.Add(
                new Tools.Entities.ExternalTool("Error Loo&kup") {
                    Program = Environment.Environment.ApplicationDirectory + @"\ErrorLookup.exe",
                    WorkingDir = Environment.Environment.ApplicationDirectory + @"\"
                }
            );

            mConfig.Environment.ExternalToolCollection.Add(
                new Tools.Entities.ExternalTool("&GUID Generator") {
                    Program = Environment.Environment.ApplicationDirectory + @"\GuidGenerator.exe",
                    WorkingDir = Environment.Environment.ApplicationDirectory + @"\"
                }
            );

            DialogResult = DialogResult.OK;
        }

        private void UpperCaseMenuCheckBoxCheckedChangedEvent(object sender, EventArgs e) {
            DevThemeComboBoxSelectedIndexChangedEvent(sender, e);
        }

        private void CancelButtonClickEvent(object sender, EventArgs e) {
            DialogResult = DialogResult.Cancel;
        }
    }
}
