using DevCpp.Project.Entities;
using DevCpp.Project.Helpers;
using DevCpp.Project.Templates;
using DevCpp.Support.Templates;
using DevCpp.UI.Dialogs.Generics;
using DevCpp.Utils;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
    public partial class NewProjectDialog : Form {
        private Dictionary<string, List<Template>> mTemplates =
            new Dictionary<string, List<Template>>();
        private string mPath;
        private Template mTemplate;

        private DevProject mProject;
        private bool mHasSelection;

        public NewProjectDialog() {
            InitializeComponent();
            TemplateTabControl.TabPages.Clear();
            InitializeTemplates();

            mPath = Environment.Environment.UserProjectsDirectory;
            ProjectPathText.Text = mPath;
            TemplateTabControl.SelectedIndexChanged += TemplateTabControlSelectedIndexChangedEvent;
            OKButton.Enabled = false;
            mHasSelection = false;
        }

        private void TemplateTabControlSelectedIndexChangedEvent(object sender, EventArgs e) {
            int index = TemplateTabControl.SelectedIndex;
            ((ListView)TemplateTabControl.TabPages[index].Controls[0]).SelectedIndices.Clear();
            ProjectDescriptionText.Text = string.Empty;
            OKButton.Enabled = false;
            mHasSelection = false;
        }

        private void InitializeTemplates() {
            Collection<Template> templates = TemplateManager.Instance.TemplatesCollection;
            foreach (string category in TemplateManager.Instance.GetAllCategories()) {
                mTemplates.Add(category, new List<Template>());
            }
            foreach (string s in mTemplates.Keys) {
                try {
                    // creates a generic (template) TabPage
                    TabPage tabPage = new TabPage(s);
                    ListView listView = new ListView();
                    tabPage.Controls.Add(listView);
                    listView.Dock = DockStyle.Fill;
                    listView.View = View.LargeIcon;
                    listView.BorderStyle = BorderStyle.None;
                    listView.Margin = new Padding(15, 15, 15, 15);

                    ImageList images = new ImageList();
                    images.ImageSize = new Size(32, 32);
                    listView.LargeImageList = images;
                    int k = 0;
                    foreach (Template apt in templates) {
                        if (s.Equals(apt.Category)) {
                            ListViewItem i = new ListViewItem();
                            images.Images.Add(apt.ImageIcon);
                            i.Tag = apt;
                            i.Text = apt.Name;
                            i.ImageIndex = k;
                            listView.Items.Add(i);
                            k++;
                        }
                    }
                    listView.SelectedIndexChanged += ListViewSelectedIndexChangedEvent;
                    TemplateTabControl.TabPages.Add(tabPage);
                }
                catch (Exception e) {
                    continue;
                    // don't crash and skip to next template, if any
                }
            }
        }

        void ListViewSelectedIndexChangedEvent(object sender, EventArgs e) {
            ListView listView = (ListView)sender;
            ListView.SelectedListViewItemCollection coll = listView.SelectedItems;
            if (coll.Count > 0) {
                mTemplate = (Template)coll[0].Tag;
                ProjectDescriptionText.Text = mTemplate.Description;
                mHasSelection = true;
                OKButton.Enabled = (mHasSelection && !string.IsNullOrEmpty(ProjectNameText.Text.Trim()) && !string.IsNullOrEmpty(ProjectPathText.Text.Trim()));
            }
        }

        private void OKButtonClickEvent(object sender, EventArgs e) {
            if (mTemplate == null) {
                return;
            }
            string projectName = ProjectNameText.Text.Trim();
            string baseDir = System.IO.Path.Combine(ProjectPathText.Text.Trim(), projectName);
            string filename = System.IO.Path.ChangeExtension(projectName, Constants.ProjectExtension);

            // check for existing project directory and project filename (.ndev)
            if (System.IO.File.Exists(System.IO.Path.Combine(baseDir, filename))) {
                DialogResult result = MessageBox.Show("This project filename already exists on this location. Continue and overwrite existing filename?", Constants.ApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (result == DialogResult.No) {
                    return;
                }
            }
            else {
                if (System.IO.Directory.Exists(baseDir)) {
                    DialogResult result = MessageBox.Show("This project folder already exists and the directory may not be empty. Continue and create the new project?", Constants.ApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                    if (result == DialogResult.No) {
                        return;
                    }
                }
            }

            try {
                mProject = ProjectHelper.Materialize(mTemplate, projectName, baseDir);
            }
            catch {
                MessageBox.Show("Could not create the project structure. Please, check permissions and try again.", Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        public DevProject Project {
            get {
                return mProject;
            }
        }

        private void CancelButtonClickEvent(object sender, EventArgs e) {
            DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void ProjectNameTextChangedEvent(object sender, EventArgs e) {
            OKButton.Enabled = OKButton.Enabled = (mHasSelection && !string.IsNullOrEmpty(ProjectNameText.Text.Trim()) && !string.IsNullOrEmpty(ProjectPathText.Text.Trim()));
        }

        private void ProjectPathTextChangedEvent(object sender, EventArgs e) {
            OKButton.Enabled = OKButton.Enabled = (mHasSelection && !string.IsNullOrEmpty(ProjectNameText.Text.Trim()) && !string.IsNullOrEmpty(ProjectPathText.Text.Trim()));
        }

        private void ExplorerButtonClickEvent(object sender, EventArgs e) {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            fbd.ShowNewFolderButton = true;
            fbd.SelectedPath = mPath;
            DialogResult result = fbd.ShowDialog();

            if (result == System.Windows.Forms.DialogResult.OK) {
                mPath = fbd.SelectedPath;
                ProjectPathText.Text = mPath;
            }
        }

        private void HelpButtonClickEvent(object sender, EventArgs e) {
            Help.ShowHelp(HelpButton, HelpProvider.HelpNamespace, "CreatingAProject.html");
        }

        private void TemplateTabControlClickEvent(object sender, EventArgs e) {
            if ((sender as TabControl).TabCount == 0) {
                return;
            }
            (sender as TabControl).SelectedTab.Focus();
        }

        private void TemplateTabControlEnterEvent(object sender, EventArgs e) {
            if ((sender as TabControl).TabCount == 0) {
                return;
            }
            (sender as TabControl).SelectedTab.Focus();
        }

        private void NewProjectDialogShownEvent(object sender, EventArgs e) {
            // check if we have at least one template
            if (TemplateTabControl.TabCount == 0) {
                MessageBoxEx.Show(string.Format("No project templates were found. You may need to reinstall {0}.", Constants.ApplicationName), Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
