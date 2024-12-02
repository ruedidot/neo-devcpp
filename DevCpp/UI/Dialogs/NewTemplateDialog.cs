using DevCpp.Editor.Themes;
using DevCpp.Project.Entities;
using DevCpp.Project.Templates;
using DevCpp.Support.Templates;
using DevCpp.UI.Dialogs.Generics;
using DevCpp.Utils;
using ScintillaNET;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
    public partial class NewTemplateDialog : Form {

        public NewTemplateDialog() {
            InitializeComponent();

            EditorThemeHelper.ResetTheme(CCodeScintilla);
            EditorThemeHelper.ResetTheme(CppCodeScintilla);

            EnableCppCodeCheckBoxCheckedChangedEvent(this, null);
            EnableCCodeCheckBoxCheckedChangedEvent(this, null);

            Collection<string> categories = TemplateManager.Instance.GetAllCategories();
            foreach (string category in categories) {
                CategoryComboBox.Items.Add(category);
            }

            ProjectTypeComboBox.DataSource = Enum.GetValues(typeof(ProjectTypeEnum));

            TemplateNameTextBox.Text = "Custom project 1";
            DescriptionText.Text = "This is a custom project.";
        }

        /*
         * Code from https://stackoverflow.com/questions/21387391/how-to-convert-an-image-to-an-icon-without-losing-transparency
         */
        private Icon IconFromImage(Image img) {
            var ms = new System.IO.MemoryStream();
            var bw = new System.IO.BinaryWriter(ms);
            // Header
            bw.Write((short)0);   // 0 : reserved
            bw.Write((short)1);   // 2 : 1=ico, 2=cur
            bw.Write((short)1);   // 4 : number of images
                                  // Image directory
            var w = img.Width;
            if (w >= 256)
                w = 0;
            bw.Write((byte)w);    // 0 : width of image
            var h = img.Height;
            if (h >= 256)
                h = 0;
            bw.Write((byte)h);    // 1 : height of image
            bw.Write((byte)0);    // 2 : number of colors in palette
            bw.Write((byte)0);    // 3 : reserved
            bw.Write((short)0);   // 4 : number of color planes
            bw.Write((short)0);   // 6 : bits per pixel
            var sizeHere = ms.Position;
            bw.Write((int)0);     // 8 : image size
            var start = (int)ms.Position + 4;
            bw.Write(start);      // 12: offset of image data
                                  // Image data
            img.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            var imageSize = (int)ms.Position - start;
            ms.Seek(sizeHere, System.IO.SeekOrigin.Begin);
            bw.Write(imageSize);
            ms.Seek(0, System.IO.SeekOrigin.Begin);

            // And load it
            return new Icon(ms);
        }

        private void CreateButtonClickEvent(object sender, EventArgs e) {

            Template template = new Template();
            template.Name = TemplateNameTextBox.Text;
            template.Description = DescriptionText.Text;
            template.Category = CategoryComboBox.Text;

            System.Drawing.Bitmap bitmap = (System.Drawing.Bitmap)TemplateIconBox.Image;
            Icon icon = IconFromImage(bitmap);// System.Drawing.Icon.FromHandle(bitmap.GetHicon());
            using (var ms = new MemoryStream()) {
                icon.Save(ms);
                template.Icon = ms.ToArray();
            }
            
            template.ProjectType = Enum.GetName(typeof(ProjectTypeEnum), ProjectTypeComboBox.SelectedItem);
            template.IsCpp = IsCppCheckBox.Checked;
            template.CCompilerParameters = CCompilerOptionsTextBox.Text.Trim();
            template.CppCompilerParameters = CppCompilerOptionsTextBox.Text.Trim();
            template.LinkerParameters = ExtraLinkerOptionsTextBox.Text.Trim();

            template.Files = new Dictionary<string, byte[]>();

            // process files
            if (EnableCCodeCheckBox.Checked) {
                UTF8Encoding utf8 = new UTF8Encoding();
                template.Files.Add("main.c", utf8.GetBytes(CCodeScintilla.Text));
            }

            if (EnableCppCodeCheckBox.Checked) {
                UTF8Encoding utf8 = new UTF8Encoding();
                template.Files.Add("main.cpp", utf8.GetBytes(CppCodeScintilla.Text));
            }

            string folder = Environment.Environment.UserTemplatesDirectory;
            string filename = template.Name + ".template"; //TODO: create a constant for .template extension
            string path = folder + @"\" + filename;

            // check is file exists
            if (System.IO.File.Exists(path)) {
                DialogResult result = MessageBox.Show("A template with the same name already exists. Overwrite?",
                    Constants.ApplicationName,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No) {
                    return;
                }
            }
            try {
                TemplateManager.Instance.Create(path, template);
                TemplateManager.Instance.ReloadTemplates();
                MessageBoxEx.Show("The new template has been created!\r\nYou can find it as " +
                    "\"" + template.Name + "\" under the \"" + template.Category + "\" tab in the New Project dialog.",
                    Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception) {
                MessageBoxEx.Show("A problem occurred while creating the template. Please, check folder permissions and try again.",
                    Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void CancelButtonClickEvent(object sender, EventArgs e) {
            DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void IconLibraryButtonClickEvent(object sender, EventArgs e) {
            IconSelectionDialog dialog = new IconSelectionDialog();
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK) {
                Icon icon = dialog.SelectedIcon;
                TemplateIconBox.Image = icon.ToBitmap();
            }
            CheckTemplateMandatoryParameters();
        }

        private void IconBrowseButtonClickEvent(object sender, EventArgs e) {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Select Icon";
            ofd.Multiselect = false;
            ofd.CheckFileExists = true;
            ofd.CheckPathExists = true;
            ofd.Filter = "Icons (*.ico) | *.ico";
            if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.OK) {
                Image icon = Image.FromFile(ofd.FileName);
                TemplateIconBox.Image = icon;
            }
            CheckTemplateMandatoryParameters();
        }

        private void CategoryComboBoxSelectedIndexChangedEvent(object sender, EventArgs e) {
            CategoryComboBox.SelectAll();
        }

        private void TemplateNameTextBoxTextChangedEvent(object sender, EventArgs e) {
            CheckTemplateMandatoryParameters();

            /*
            if (String.IsNullOrWhiteSpace(TemplateNameTextBox.Text) || String.IsNullOrWhiteSpace(CategoryComboBox.Text)) {
                CreateButton.Enabled = false;
            }
            else {
                CreateButton.Enabled = true;
            }
            */
    }

    private void EnableCCodeCheckBoxCheckedChangedEvent(object sender, EventArgs e) {
            CCodeScintilla.Enabled = EnableCCodeCheckBox.Checked;
            if (EnableCCodeCheckBox.Checked == true) {
                CCodeScintilla.Enabled = true;
                EditorThemeHelper.ResetTheme(CCodeScintilla);
            }
            else {
                CCodeScintilla.Styles[Style.Default].BackColor = SystemColors.Control;
                CCodeScintilla.Styles[Style.Default].ForeColor = SystemColors.GrayText;

                CCodeScintilla.StyleClearAll();
                CCodeScintilla.Enabled = false;
            }
        }

        private void EnableCppCodeCheckBoxCheckedChangedEvent(object sender, EventArgs e) {
            CppCodeScintilla.Enabled = EnableCppCodeCheckBox.Checked;
            if (EnableCppCodeCheckBox.Checked == true) {
                CppCodeScintilla.Enabled = true;
                EditorThemeHelper.ResetTheme(CppCodeScintilla);
            }
            else {
                CppCodeScintilla.Styles[Style.Default].BackColor = SystemColors.Control;
                CppCodeScintilla.Styles[Style.Default].ForeColor = SystemColors.GrayText;

                CppCodeScintilla.StyleClearAll();
                CppCodeScintilla.Enabled = false;
            }
        }

        private void NewTemplateDialogShownEvent(object sender, EventArgs e) {
            TemplateNameTextBox.SelectAll();
            TemplateNameTextBox.Focus();
        }

        private void DescriptionTextTextChangedEvent(object sender, EventArgs e) {
            CheckTemplateMandatoryParameters();
        }

        private void CheckTemplateMandatoryParameters() {
            if (TemplateIconBox.Image != null && TemplateNameTextBox.TextLength != 0 && DescriptionText.TextLength != 0 && CategoryComboBox.Text.Length != 0) {
                CreateButton.Enabled = true;
            }
            else {
                CreateButton.Enabled = false;
            }
        }
    }
}
