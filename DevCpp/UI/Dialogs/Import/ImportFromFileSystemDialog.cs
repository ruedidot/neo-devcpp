using DevCpp.Project.Entities;
using DevCpp.Project.Helpers;
using DevCpp.UI.Dialogs.Generics;
using DevCpp.Utils;
using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs.Import {
    public partial class ImportFromFileSystemDialog : Form {
        private string mFilter = "";
        private string mProjectFilename;
        private int mSelected = 0;
        private bool mSync = true;

        public ImportFromFileSystemDialog() {
            InitializeComponent();
        }

        public string ProjectFilename {
            get {
                return mProjectFilename;
            }
        }

        private void UpdateCounter() {
            SelectedFilesLabel.Text = string.Format("{0} selected files", mSelected);
        }

        private void FolderButtonClickEvent(object sender, EventArgs e) {
            FolderBrowserDialog folderBrowser = new FolderBrowserDialog();
            folderBrowser.ShowNewFolderButton = false;
            if (folderBrowser.ShowDialog() == DialogResult.OK) {
                mSync = true;
                mSelected = 0;
                // disable checked event
                FilesListView.ItemChecked -= FilesListViewItemCheckedEvent;

                FilesListView.Items.Clear();
                FolderTextBox.Text = folderBrowser.SelectedPath;
                string[] files = System.IO.Directory.GetFiles(folderBrowser.SelectedPath, "*", SearchOption.AllDirectories);

                foreach (string file in files) {
                    ListViewItem item = new ListViewItem(Util.GetPathRelativeTo(folderBrowser.SelectedPath, file));
                    item.Tag = file;

                    if (Utils.Extensions.HasValidExtension(file)) {
                        item.Checked = true;
                        mSelected++;
                    }
                    FilesListView.Items.Add(item);
                }
                UpdateCounter();
                ImportButton.Enabled = true;
                ProjectNameTextBox.Enabled = true;
                DevCppProjectTextBox.Enabled = true;
                MapToVirtualFoldersCheckBox.Enabled = true;
                IsCppCheckBox.Enabled = true;
                string baseFolder = Path.GetFileName(FolderTextBox.Text);
                ProjectNameTextBox.Text = baseFolder;
                DevCppProjectTextBox.Text = Path.ChangeExtension(baseFolder, Constants.ProjectExtension);
                FilesListView.ItemChecked += FilesListViewItemCheckedEvent;
            }
        }

        private void SelectAllButtonClickEvent(object sender, EventArgs e) {
            mSelected = 0;
            FilesListView.BeginUpdate();
            foreach (ListViewItem item in FilesListView.Items) {
                item.Checked = true;
                mSelected++;
            }
            FilesListView.EndUpdate();
            UpdateCounter();
            //SelectedFilesLabel.Text = string.Format("{0} selected files", FilesListView.Items.Count);
        }

        private void UnselectAllButtonClickEvent(object sender, EventArgs e) {
            FilesListView.BeginUpdate();
            foreach (ListViewItem item in FilesListView.Items) {
                item.Checked = false;
            }
            FilesListView.EndUpdate();
            mSelected = 0;
            UpdateCounter();
            //SelectedFilesLabel.Text = string.Format("{0} selected files", 0);
        }

        private void CancelButtonClickEvent(object sender, EventArgs e) {
            DialogResult = DialogResult.Cancel;
        }

        private void FiltersButtonClickEvent(object sender, EventArgs e) {
            InputDialog filterDialog = new InputDialog();
            filterDialog.AllowEmpty = true;
            filterDialog.Title = "Filter selection";
            filterDialog.DefaultText = mFilter;
            filterDialog.Label = "Input a filter criteria.\n\rValid example filters are '*.cpp', 'in*.h' or 'mak*.*'. Please, use ';' to separate multiple filters.";
            if (filterDialog.ShowDialog() == DialogResult.OK) {
                int j = 0;
                filterDialog.DefaultText = mFilter;
                mFilter = filterDialog.Input;

                string pattern = mFilter.Replace(".", "\\.");
                pattern = pattern.Replace("*", ".*");
                Regex regex = new Regex(pattern);

                FilesListView.BeginUpdate();
                foreach (ListViewItem item in FilesListView.Items) {
                    if (regex.IsMatch(Path.GetFileName(item.Text))) {
                        item.Checked = true;
                        j++;
                    }
                    else {
                        item.Checked = false;
                    }
                }
                FilesListView.EndUpdate();
                SelectedFilesLabel.Text = string.Format("{0} selected files", j);
            }
        }

        private void ImportButtonClickEvent(object sender, EventArgs e) {
            string projectName = ProjectNameTextBox.Text.Trim();

            DevProject project = new DevProject();
            project.ProjectName = projectName;

            string baseDir = FolderTextBox.Text;

            // retrieve project file name if redefined by user
            mProjectFilename = Path.Combine(baseDir, DevCppProjectTextBox.Text.Trim());

            // check file extension
            if (!Path.GetExtension(mProjectFilename).ToLower().Equals(Constants.ProjectExtension)) {
                mProjectFilename = Path.ChangeExtension(mProjectFilename, Constants.ProjectExtension);
            }

            if (System.IO.File.Exists(mProjectFilename)) {
                string message = string.Format("Project file {0} already exists. Overwrite?", mProjectFilename);
                if (MessageBox.Show(message, Constants.ApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) {
                    return;
                }
            }

            project.FileName = Path.GetFileName(mProjectFilename);

            project.ProjectType = ProjectTypeEnum.Console; // set as default
            project.IsCpp = IsCppCheckBox.Checked;
            project.Output = project.ProjectName + Constants.Win32ExecutableExtension;
            project.BaseDir = baseDir;

            foreach (ListViewItem item in FilesListView.Items) {
                string filename = (string)item.Tag;
                if (item.Checked == true) {
                    string relativeFolder = null;
                    if (MapToVirtualFoldersCheckBox.Checked) {
                        string fullPath = Path.GetDirectoryName(filename);
                        relativeFolder = Util.GetPathRelativeTo(project.BaseDir, fullPath);
                    }

                    if (relativeFolder != null && !string.IsNullOrWhiteSpace(relativeFolder)) {
                        Folder folder = new Folder(relativeFolder);
                        if (!project.FolderCollection.Contains(folder)) {
                            project.FolderCollection.Add(folder);
                        }
                        Unit unit = Unit.UnitHelper.CreateFrom(filename, project.BaseDir, folder.Name);
                        project.UnitCollection.Add(unit);
                    }
                    else {
                        Unit unit = Unit.UnitHelper.CreateFrom(filename, project.BaseDir);
                        project.UnitCollection.Add(unit);
                    }
                }
            }

            if (project.UnitCollection.Count == 0) {
                DialogResult result = MessageBox.Show("No files have been selected. Project will be empty after import. Continue?", Constants.ApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question); 
                if (result == DialogResult.No) {
                    return;
                }
            }
            try {
                ProjectHelper.Save(project);
                string message = string.Format("Project {0} created with success under {1} ({2} files were imported).\r\n\r\nYou may want to customize project and compiler parameters as some values were set to default during import.\r\n\r\nOpen project now?", 
                    project.ProjectName, project.BaseDir, project.UnitCollection.Count);
                DialogResult = MessageBox.Show(message, Constants.ApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
            catch (Exception) {
                DialogResult = DialogResult.No;
            }
        }

        private void FilesListViewItemCheckedEvent(object sender, ItemCheckedEventArgs e) {
            if (e.Item.Checked) {
                mSelected++;
            }
            else {
                mSelected--;
            }
            UpdateCounter();
        }

        private void DevCppProjectTextBoxTextChangedEvent(object sender, EventArgs e) {
            ImportButton.Enabled = DevCppProjectTextBox.TextLength > 0 ? true : false;
        }

        private void ProjectNameTextBoxTextChangedEvent(object sender, EventArgs e) {
            ImportButton.Enabled = ProjectNameTextBox.TextLength > 0 ? true : false;
            if (mSync && ProjectNameTextBox.TextLength > 0) {
                DevCppProjectTextBox.Text = string.Concat(ProjectNameTextBox.Text.Trim(), Constants.ProjectExtension);
            }
            else if (ProjectNameTextBox.TextLength == 0) {
                DevCppProjectTextBox.Text = string.Empty;
            }
        }

        private void DevCppProjectTextBoxKeyDownEvent(object sender, KeyEventArgs e) {
            mSync = false;
        }
    }
}
