using DevCpp.Configuration;
using DevCpp.Registry;
using DevCpp.Resources.Themes;
using DevCpp.Utils;
using Sentry.Protocol;
using System;
using System.Collections.ObjectModel;
using System.Security.Principal;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
    public partial class EnvironmentOptionsDialog : Form {
        private DevCpp.Configuration.Application mApplication;
        private BindingSource mBinding = new BindingSource();

        public EnvironmentOptionsDialog() {
            InitializeComponent();
            DelphiButtonsCheckBox.Text = "Use Delphi\u2122 old style buttons";
        }

        public DevCpp.Configuration.Application Application {
            get {
                return mApplication;
            }
            set {
                mApplication = value;
                mBinding.DataSource = mApplication;

                DevThemeComboBox.DataSource = DefaultUIThemes.GetUIThemes();

                DevThemeComboBox.DisplayMember = "ThemeAsString";
                DevThemeComboBox.ValueMember = "Theme";
                DevThemeComboBox.DataBindings.Add("SelectedValue", mBinding, "UITheme");
                DevThemeComboBox.SelectedItem = mApplication.UITheme;

                ShowSplashScreenCheckBox.DataBindings.Add("Checked", mBinding, "ShowSplashScreen");
                MinimizeOnRunCheckBox.DataBindings.Add("Checked", mBinding, "MinimizeOnRun");
                DoubleClickCheckBox.DataBindings.Add("Checked", mBinding, "DoubleClickToOpenFiles");
                ShowTipsAtStartupCheckBox.DataBindings.Add("Checked", mBinding, "ShowTipsAtStartup");
                ConfirmApplicationExitCheckBox.DataBindings.Add("Checked", mBinding, "ConfirmOnExit");

                OnStartComboBox.DataSource = new BindingSource(EnumHelper.ToList(typeof(OnStartBehaviorEnum)), null);
				OnStartComboBox.DisplayMember = "Value";
				OnStartComboBox.ValueMember = "Key";
				OnStartComboBox.DataBindings.Add("SelectedValue", mBinding, "OnStartBehavior", false, DataSourceUpdateMode.OnPropertyChanged);

				// interface properties
				DelphiButtonsCheckBox.DataBindings.Add("Checked", mBinding, "DelphiButtons");
                UpperCaseMenuCheckBox.DataBindings.Add("Checked", mBinding, "UpperCaseMenus");

                // reload file associations from registry again
                foreach (FileAssociation file in mApplication.FileAssociationCollection) {
                    bool registered = RegistryHelper.IsRegistered(file);
                    file.IsRegistered = registered;
                }

                FileTypesComboBox.DataSource = new BindingSource() { DataSource = mApplication.FileAssociationCollection };
                FileTypesComboBox.DisplayMember = "Description";
                ((ListBox)FileTypesComboBox).ValueMember = "IsRegistered";

                for (int i = 0; i < FileTypesComboBox.Items.Count; i++) {
                    FileAssociation f = (FileAssociation)FileTypesComboBox.Items[i];
                    FileTypesComboBox.SetItemChecked(i, f.IsRegistered);
                }

                // check if we are admin to be able to modify the system registry (file associations)
                bool isAdmin = new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);
                if (!isAdmin) {
                    SelectAllButton.Enabled = false;
                    UnselectAllButton.Enabled = false;
                }

                // there is no databinding for listview...
                foreach (ExternalProgram ep in mApplication.ExternalPrograms) {
                    ListViewItem item = new ListViewItem(ep.Extension);
                    item.SubItems.Add(ep.Program);
                    ExternalProgramsListViewEx.Items.Add(item);
                }

                FileTypesComboBox.ItemCheck += FileTypesComboBoxItemCheckEvent;
                DevThemeComboBox.SelectedIndexChanged += UIThemeComboBoxSelectedIndexChangedEvent;
            }
        }

        private void UIThemeComboBoxSelectedIndexChangedEvent(object sender, EventArgs e) {

        }

        private void FileTypesComboBoxItemCheckEvent(object sender, ItemCheckEventArgs e) {
            FileAssociation fa = (FileAssociation)FileTypesComboBox.Items[e.Index];
            try {
                if (e.NewValue == CheckState.Checked) {
                    Registry.RegistryHelper.Register(fa);
                }
                else if (e.NewValue == CheckState.Unchecked) {
                    Registry.RegistryHelper.Unregister(fa);
                }
            }
            catch (Exception ex) {
                MessageBox.Show("You do not have permission to modify the system registry.",
                    Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                e.NewValue = e.CurrentValue;
            }
        }

        private void OKButtonClickEvent(object sender, EventArgs e) {
            // again, there is no databinding on list view...:-(
            ListView.ListViewItemCollection items = ExternalProgramsListViewEx.Items;
            Collection<ExternalProgram> programs = new Collection<ExternalProgram>();
            foreach (ListViewItem item in items) {
                programs.Add(new ExternalProgram() {
                    Extension = item.Text,
                    Program = item.SubItems[1].Text
                });
            }
            mApplication.ExternalPrograms = programs;
            DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void CancelButtonClickEvent(object sender, EventArgs e) {
            DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void SelectAllButtonClickEvent(object sender, EventArgs e) {
            for (int i = 0; i < FileTypesComboBox.Items.Count; i++) {
                FileAssociation f = (FileAssociation)FileTypesComboBox.Items[i];
                FileTypesComboBox.SetItemChecked(i, true);
            }
        }

        private void UnselectAllButtonClickEvent(object sender, EventArgs e) {
            for (int i = 0; i < FileTypesComboBox.Items.Count; i++) {
                FileAssociation f = (FileAssociation)FileTypesComboBox.Items[i];
                FileTypesComboBox.SetItemChecked(i, false);
            }
        }

        private void AddButtonClickEvent(object sender, EventArgs e) {
            ExternalProgramDialog dialog = new ExternalProgramDialog();
            DialogResult result = dialog.ShowDialog();
            if (result == System.Windows.Forms.DialogResult.OK) {
                ExternalProgram program = dialog.ExternalProgram;
                ListViewItem item = new ListViewItem(program.Extension);
                item.SubItems.Add(program.Program);
                ExternalProgramsListViewEx.Items.Add(item);
            }
        }

        private void RemoveButtonClickEvent(object sender, EventArgs e) {
            ListView.SelectedIndexCollection indices = ExternalProgramsListViewEx.SelectedIndices;
            if (indices == null || indices.Count == 0) {
                return;
            }
            int index = indices[0];
            ExternalProgramsListViewEx.Items.RemoveAt(index);
        }
    }
}
