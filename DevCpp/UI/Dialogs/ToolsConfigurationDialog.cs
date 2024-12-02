using DevCpp.Editor;
using DevCpp.Project.Entities;
using DevCpp.Release;
using DevCpp.Tools.Entities;
using System;
using System.Collections.ObjectModel;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
    public partial class ToolsConfigurationDialog : Form {
        private Collection<ExternalTool> mTools = new Collection<ExternalTool>();
        private BindingSource mBinding = new BindingSource();

        private DevProject mProject;
        private TextEditor mEditor;

        public ToolsConfigurationDialog() {
            InitializeComponent();

            mBinding.DataSource = mTools;

            ToolsList.DataSource = mBinding;
            ToolsList.DisplayMember = "Name";
            if (ToolsList.Items.Count > 0) {
                ToolsList.SelectedIndex = 0;
            }
            SelectedIndexChangedEvent(this, null);
        }

        public DevProject DevProject {
            set {
                mProject = value;
            }
        }

        public TextEditor TextEditor {
            set {
                mEditor = value;
            }
        }

        public Collection<ExternalTool> ExternalToolCollection {
            get {
                return mTools;
            }
            set {
                mTools = value;
                mBinding.DataSource = mTools;
                SelectedIndexChangedEvent(this, null);
            }
        }

        private void CloseButtonClickEvent(object sender, EventArgs e) {
            DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void AddButtonClickEvent(object sender, EventArgs e) {
            ToolEditionDialog ted = new ToolEditionDialog();
            ted.DevProject = mProject;
            ted.TextEditor = mEditor;
            DialogResult result = ted.ShowDialog();

            if (result == System.Windows.Forms.DialogResult.OK) {
                ExternalTool tool = ted.ExternalTool;
                int index = mBinding.Add(tool);
                ToolsList.SelectedIndex = index;
                SelectedIndexChangedEvent(this, null);
            }
        }

        private void SelectedIndexChangedEvent(object sender, EventArgs e) {
            if (ToolsList.SelectedItem == null) {
                UpButton.Enabled = false;
                DownButton.Enabled = false;
                EditButton.Enabled = false;
                DeleteButton.Enabled = false;
            }
            else {
                UpButton.Enabled = true;
                DownButton.Enabled = true;
                EditButton.Enabled = true;
                DeleteButton.Enabled = true;
            }
        }

        private void UpButtonClickEvent(object sender, EventArgs e) {
            int index = ToolsList.SelectedIndex;
            if (index == 0) {
                return;
            }
            ExternalTool tool = (ExternalTool)mBinding[index];
            mBinding.RemoveAt(index);
            mBinding.Insert(--index, tool);
            ToolsList.SelectedIndex = index;
        }

        private void DownButtonClickEvent(object sender, EventArgs e) {
            int index = ToolsList.SelectedIndex;
            if (index == mTools.Count - 1) {
                return;
            }
            ExternalTool tool = (ExternalTool)mBinding[index];
            mBinding.RemoveAt(index);
            mBinding.Insert(++index, tool);
            ToolsList.SelectedIndex = index;
        }

        private void EditButtonClickEvent(object sender, EventArgs e) {
            ToolEditionDialog ted = new ToolEditionDialog();
            int index = ToolsList.SelectedIndex;
            ted.ExternalTool = ((ExternalTool)mBinding[index]);
            ted.DevProject = mProject;
            ted.TextEditor = mEditor;
            DialogResult result = ted.ShowDialog();

            if (result == System.Windows.Forms.DialogResult.OK) {
                ((ExternalTool)mBinding[index]).Name = ted.ExternalTool.Name;
                ((ExternalTool)mBinding[index]).Parameters = ted.ExternalTool.Parameters;
                ((ExternalTool)mBinding[index]).Program = ted.ExternalTool.Program;
                ((ExternalTool)mBinding[index]).WorkingDir = ted.ExternalTool.WorkingDir;

                mBinding.ResetBindings(false);

                ToolsList.SelectedIndex = index;
                SelectedIndexChangedEvent(this, null);
            }
        }

        private void DeleteButtonClickEvent(object sender, EventArgs e) {
            DialogResult result = MessageBox.Show("Are you sure you want to delete the selected external tool?", BuildConfig.ApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == System.Windows.Forms.DialogResult.Yes) {
                mBinding.RemoveAt(ToolsList.SelectedIndex);
            }
        }
    }
}
