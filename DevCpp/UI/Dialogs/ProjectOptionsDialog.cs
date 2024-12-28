using DevCpp.Project.Entities;
using DevCpp.Release;
using DevCpp.UI.Controls;
using DevCpp.Utils;
using DevCpp.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
    public partial class ProjectOptionsDialog : Form {
        private DevProject mProject;
        private ProjectTypeEnum mSelectedProjectType;
        private IList<CultureInfo> mLanguages;

        public ProjectOptionsDialog() {
            InitializeComponent();
        }

        public DevProject DevProject {
            get {
                return mProject;
            }
            set {
                mProject = value;

                LibrariesDirectoriesPanelControl.DataSource = new BindingSource() { DataSource = mProject.ProjectDirectories.LibrariesCollection };
                IncludesDirectoriesPanelControl.DataSource = new BindingSource() { DataSource = mProject.ProjectDirectories.IncludesCollection };
                ResourcesDirectoriesPanelControl.DataSource = new BindingSource() { DataSource = mProject.ProjectDirectories.ResourcesCollection };

                ProjectFilenameText.Text = mProject.BaseDir + @"\" + mProject.FileName;
                ProjectOutputText.Text = mProject.GetOutputFilename();//.BaseDir + @"\" + mProject.Output;
                ProjectNameText.Text = mProject.ProjectName;

                // set project type
                switch (mProject.ProjectType) {
                    case ProjectTypeEnum.GUI:
                        Win32GUIRadioButton.Checked = true;
                        break;
                    case ProjectTypeEnum.Console:
                        Win32ConsoleRadioButton.Checked = true;
                        break;
                    case ProjectTypeEnum.DLL:
                        Win32DLLRadioButton.Checked = true;
                        break;
                    case ProjectTypeEnum.Lib:
                        Win32StaticLibraryRadioButton.Checked = true;
                        break;
                    default:
                        Win32ConsoleRadioButton.Checked = true;
                        break;
                }

                mSelectedProjectType = mProject.ProjectType;
                // set project build type
                CppProjectCheckBox.Checked = mProject.IsCpp;

                // include icon by hand...
                if (mProject.Icon != null) {
                    try {
                        string filename = Path.Combine(mProject.BaseDir, mProject.Icon);
                        using (var icon = new Icon(filename)) {
                            IconBox.Image = icon.ToBitmap();
                        }
                    }
                    catch {
                        // just ignore exception and set icon to void/null
                    }
                }

                CCompilerParametersTextBox.Text = mProject.CCompilerParameters;
                CppCompilerParametersTextBox.Text = mProject.CppCompilerParameters;
                LinkerParametersTextBox.Text = mProject.LinkerParameters;

                // Output section
                ExecutableOutputDirectoryTextBox.DataBindings.Add("Text", mProject, "OutputDirectory");
                ObjectFilesOutputDirectoryTextBox.DataBindings.Add("Text", mProject, "ObjectFilesOutputDirectory");
                OverwriteOutputFilenameCheckBox.DataBindings.Add("Checked", mProject, "OverwriteOutput.Overwrite");
                OverwriteOutputFilenameTextBox.DataBindings.Add("Text", mProject, "OverwriteOutput.Output");
                CompilerLogOutputCheckBox.DataBindings.Add("Checked", mProject, "LogOutput.Enabled");
                CompilerLogDirectoryTextBox.DataBindings.Add("Text", mProject, "LogOutput.LogDirectory");

                // Makefile section
                CustomMakefileCheckBox.DataBindings.Add("Checked", mProject, "CustomMakefile.Enabled");
                CustomMakefileTextBox.DataBindings.Add("Text", mProject, "CustomMakefile.Filename");

                mLanguages = new Collection<CultureInfo>();
                foreach (CultureInfo ci in CultureInfo.GetCultures(CultureTypes.SpecificCultures)) {
                    if (string.IsNullOrWhiteSpace(ci.Name)) {
                        continue;
                    }
                    mLanguages.Add(ci);
                }

                LanguagesComboBox.DataSource = new BindingSource() { DataSource = mLanguages.OrderBy(c => c.EnglishName) };

                LanguagesComboBox.DisplayMember = "EnglishName";
                LanguagesComboBox.ValueMember = "Name";

                if (!string.IsNullOrWhiteSpace(mProject.VersionInfo.Language)) {
                    LanguagesComboBox.SelectedValue = mProject.VersionInfo.Language;
                    // if not language is found/available, just select the first one from the list
                    if (LanguagesComboBox.SelectedValue == null) {
                        LanguagesComboBox.SelectedIndex = 0;
                    }
                }

                IncludeVersionInformationCheckBox.Checked = mProject.IncludeVersionInfo;
                if (mProject.IncludeVersionInfo) {
                    VersionInfoGroupBox.Enabled = true;
                }
                else {
                    VersionInfoGroupBox.Enabled = false;
                }

                MajorUpDown.Value = mProject.VersionInfo.Major;
                MinorUpDown.Value = mProject.VersionInfo.Minor;
                ReleaseUpDown.Value = mProject.VersionInfo.Release;
                BuildUpDown.Value = mProject.VersionInfo.Build;
                AutoIncrementCheckBox.Checked = mProject.VersionInfo.AutoIncrement;

                VersionPropertyGrid.SelectedObject = mProject.VersionInfo.AdditionalVersionInfo;

                FilesTextBox.Text = string.Format("{0} files [{1} sources, {2} headers, {3} resources, {4} others]",
                    mProject.UnitCollection.Count,
                    mProject.UnitCollection.CountByType(UnitTypeEnum.CppSource) + mProject.UnitCollection.CountByType(UnitTypeEnum.CSource),
                    mProject.UnitCollection.CountByType(UnitTypeEnum.Header),
                    mProject.UnitCollection.CountByType(UnitTypeEnum.Resource),
                    mProject.UnitCollection.CountByType(UnitTypeEnum.Other));

                CompilerLogOutputCheckedChangedEvent(this, EventArgs.Empty);
                OverwriteOutputFilenameCheckBoxCheckedChangedEvent(this, EventArgs.Empty);
                CustomMakefileCheckBoxCheckedChangedEvent(this, EventArgs.Empty);
            }
        }

        private void CheckWindresPathWithSpaces() {
            // TODO: warn user about spaces within path as windres does not work in this case
        }

        private void OKButtonClickEvent(object sender, EventArgs e) {

            // Do Output section checking for invalid chars and etc.
            if (ExecutableOutputDirectoryTextBox.Text.IndexOfAny(Path.GetInvalidPathChars()) > -1) {
                MessageBox.Show("Output directory contains invalid characters.", BuildConfig.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Convert to relative path
            if (!string.IsNullOrWhiteSpace(ExecutableOutputDirectoryTextBox.Text) && Util.IsPathFullyQualified(ExecutableOutputDirectoryTextBox.Text)) {
                mProject.OutputDirectory = Util.GetRelativePath(mProject.BaseDir, ExecutableOutputDirectoryTextBox.Text);
            }

            if (ObjectFilesOutputDirectoryTextBox.Text.IndexOfAny(Path.GetInvalidPathChars()) > -1) {
                MessageBox.Show("Object files output directory contains invalid characters.", BuildConfig.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Convert to relative path
            if (!string.IsNullOrWhiteSpace(ObjectFilesOutputDirectoryTextBox.Text) && Util.IsPathFullyQualified(ObjectFilesOutputDirectoryTextBox.Text)) {
                mProject.ObjectFilesOutputDirectory = Util.GetRelativePath(mProject.BaseDir, ObjectFilesOutputDirectoryTextBox.Text);
            }

            mProject.CCompilerParameters = StringExtensions.Normalize(CCompilerParametersTextBox.Text);
            mProject.CppCompilerParameters = StringExtensions.Normalize(CppCompilerParametersTextBox.Text);
            mProject.LinkerParameters = StringExtensions.Normalize(LinkerParametersTextBox.Text);

            mProject.IsCpp = CppProjectCheckBox.Checked;

            switch (mSelectedProjectType) {
                case ProjectTypeEnum.GUI:
                case ProjectTypeEnum.Console:
                    mProject.Output = Path.ChangeExtension(mProject.Output, ".exe");
                    break;
                case ProjectTypeEnum.DLL:
                    mProject.Output = Path.ChangeExtension(mProject.Output, ".dll");
                    break;
                case ProjectTypeEnum.Lib:
                    mProject.Output = Path.ChangeExtension(mProject.Output, ".lib");
                    break;
                default:
                    break;
            }
            mProject.ProjectType = mSelectedProjectType;

            mProject.IncludeVersionInfo = IncludeVersionInformationCheckBox.Checked;
            mProject.VersionInfo.Major = (int)MajorUpDown.Value;
            mProject.VersionInfo.Minor = (int)MinorUpDown.Value;
            mProject.VersionInfo.Release = (int)ReleaseUpDown.Value;
            mProject.VersionInfo.Build = (int)BuildUpDown.Value;
            mProject.VersionInfo.AutoIncrement = AutoIncrementCheckBox.Checked;

            mProject.VersionInfo.AdditionalVersionInfo = (AdditionalVersionInfo)VersionPropertyGrid.SelectedObject;
            mProject.VersionInfo.Language = LanguagesComboBox.SelectedItem.ToString();

            CheckWindresPathWithSpaces();


            DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void CancelButtonClickEvent(object sender, EventArgs e) {
            DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void IconLibraryButtonClickEvent(object sender, EventArgs e) {
            IconSelectionDialog dialog = new IconSelectionDialog();
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK) {
                Icon icon = dialog.SelectedIcon;
                IconBox.Image = icon.ToBitmap();

                // copy icon to project root folder
                try {
                    string destination = Path.Combine(mProject.BaseDir,
                        Path.GetFileNameWithoutExtension(mProject.Output) + ".ico");

                    using (FileStream fs = new FileStream(destination, FileMode.Create)) {
                        icon.Save(fs);
                    }
                    mProject.Icon = Path.GetFileName(destination);

                    // force icon refresh...
                    NativeWin32.SHChangeNotify(DevCpp.Win32.NativeWin32.HChangeNotifyEventID.SHCNE_ASSOCCHANGED,
                        DevCpp.Win32.NativeWin32.HChangeNotifyFlags.SHCNF_IDLIST, IntPtr.Zero, IntPtr.Zero);
                }
                catch (Exception ex) {
                    throw ex;
                    // TODO: catch copy exception...
                }
            }
        }

        private void NoneButtonClickEvent(object sender, EventArgs e) {
            IconBox.Image = null;
            mProject.Icon = null;
        }

        private void BrowseIconsButtonClickEvent(object sender, EventArgs e) {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Select Icon";
            dialog.Multiselect = false;
            dialog.CheckFileExists = true;
            dialog.CheckPathExists = true;
            // TODO: include in FilterBuilder class
            dialog.Filter = "Icons (*.ico) | *.ico";
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK) {
                Image icon = Image.FromFile(dialog.FileName);
                IconBox.Image = icon;

                string filename = dialog.FileName;

                // copy icon to project root folder
                try {
                    string destination = Path.Combine(mProject.BaseDir,
                        Path.ChangeExtension(mProject.Output, ".ico"));

                    // check if icon is already in the destination folder, otherwise try to copy and catch possible exceptions
                    if (!File.Exists(destination)) {
                        System.IO.File.Copy(filename, destination, true);
                    }
                    mProject.Icon = Path.GetFileName(destination);

                    // force icon refresh...
                    NativeWin32.SHChangeNotify(DevCpp.Win32.NativeWin32.HChangeNotifyEventID.SHCNE_ASSOCCHANGED,
                        DevCpp.Win32.NativeWin32.HChangeNotifyFlags.SHCNF_IDLIST, IntPtr.Zero, IntPtr.Zero);
                }
                catch (Exception) {
                    MessageBox.Show("Could not copy icon to project folder. Please check file permissions and try again.", BuildConfig.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void AddLibraryButtonClickEvent(object sender, EventArgs e) {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.CheckFileExists = true;
            openFileDialog.Multiselect = false;
            openFileDialog.InitialDirectory = mProject.BaseDir;
            openFileDialog.Title = "Add Library/Object";
            // TODO: include in FilterBuilder class
            openFileDialog.Filter = "Library (*.a;*.lib)|*.a;*.lib|Object (*.o;*.obj)|*.o;*.obj|All files (*.*)|*.*";
            DialogResult result = openFileDialog.ShowDialog();
            if (result == System.Windows.Forms.DialogResult.OK) {
                string extension = Path.GetExtension(openFileDialog.SafeFileName);
                string obj = string.Empty;
                if (extension.Equals(".lib")) { // if .lib, then we remove .lib extension and keep 'lib' prefix
                    obj = "-l" + Path.GetFileNameWithoutExtension(openFileDialog.SafeFileName);
                }
                else if (extension.Equals(".a")) { // if .a, then we remove .a extension and remove the 'lib' prefix if any
                    string filename = Path.GetFileNameWithoutExtension(openFileDialog.SafeFileName);
                    if (string.IsNullOrEmpty(filename)) {
                        return;
                    }
                    if (filename.StartsWith("lib")) {
                        obj = "-l" + filename.Remove(0, 3);
                    }
                    else {
                        obj = "-l" + Path.GetFileNameWithoutExtension(openFileDialog.SafeFileName);
                    }
                }
                else if (extension.Equals(".o")) { // in this case we add filename with relative path
                    obj = Utils.Util.GetPathRelativeTo(mProject.BaseDir, openFileDialog.FileName);
                }
                else {
                    obj = Utils.Util.GetPathRelativeTo(mProject.BaseDir, openFileDialog.FileName);
                }

                if (LinkerParametersTextBox.Text.Length == 0) {
                    LinkerParametersTextBox.Text = obj;
                }
                else {
                    LinkerParametersTextBox.Text += " " + obj;
                }
            }
        }

        private void Win32ConsoleRadioButtonClickEvent(object sender, EventArgs e) {
            mSelectedProjectType = ProjectTypeEnum.Console;
            ProjectOutputText.Text = mProject.BaseDir + @"\" + Path.ChangeExtension(mProject.Output, ".exe");
        }

        private void Win32GUIRadioButtonClickEvent(object sender, EventArgs e) {
            mSelectedProjectType = ProjectTypeEnum.GUI;
            ProjectOutputText.Text = mProject.BaseDir + @"\" + Path.ChangeExtension(mProject.Output, ".exe");
        }

        private void Win32DLLRadioButtonClickEvent(object sender, EventArgs e) {
            mSelectedProjectType = ProjectTypeEnum.DLL;
            ProjectOutputText.Text = mProject.BaseDir + @"\" + Path.ChangeExtension(mProject.Output, ".dll");
        }

        private void Win32StaticLibraryRadioButtonClickEvent(object sender, EventArgs e) {
            mSelectedProjectType = ProjectTypeEnum.Lib;
            ProjectOutputText.Text = mProject.BaseDir + @"\" + Path.ChangeExtension(mProject.Output, ".lib");
        }

        private void IncludeVersionInformationCheckBoxCheckedChangedEvent(object sender, EventArgs e) {
            VersionInfoGroupBox.Enabled = IncludeVersionInformationCheckBox.Checked;
        }

        private void CompilerLogOutputCheckedChangedEvent(object sender, EventArgs e) {
            CompilerLogDirectoryTextBox.Enabled = CompilerLogDirectoryButton.Enabled = CompilerLogOutputCheckBox.Checked;
        }

        private void OverwriteOutputFilenameCheckBoxCheckedChangedEvent(object sender, EventArgs e) {
            OverwriteOutputFilenameTextBox.Enabled = OverwriteOutputFilenameCheckBox.Checked;
        }

        private void ObjectFilesOutputDirectoryButtonClickEvent(object sender, EventArgs e) {
            FolderBrowserDialogEx browserDialogEx = new FolderBrowserDialogEx();
            if (browserDialogEx.ShowDialog()) {
                string selectedFolder = browserDialogEx.FileName;
                mProject.ObjectFilesOutputDirectory = Util.GetRelativePath(mProject.BaseDir, selectedFolder);
            }
        }

        private void ExecutableOutputDirectoryButtonClickEvent(object sender, EventArgs e) {
            FolderBrowserDialogEx browserDialogEx = new FolderBrowserDialogEx();
            if (browserDialogEx.ShowDialog()) {
                string selectedFolder = browserDialogEx.FileName;
                mProject.OutputDirectory = Util.GetRelativePath(mProject.BaseDir, selectedFolder);
            }
        }

        private void CompilerLogFilenameButtonClickEvent(object sender, EventArgs e) {
            FolderBrowserDialogEx browserDialogEx = new FolderBrowserDialogEx();
            if (browserDialogEx.ShowDialog()) {
                string selectedFolder = browserDialogEx.FileName;
                mProject.LogOutput.LogDirectory = selectedFolder;
            }
        }

        private void CustomMakefileCheckBoxCheckedChangedEvent(object sender, EventArgs e) {
            CustomMakefileTextBox.Enabled = BrowseCustomMakefileButton.Enabled = TargetMappingGroupBox.Enabled =
                AboutCustomTargetsButton.Enabled = CustomMakefileCheckBox.Checked;
        }

        private void BrowseCustomMakefileButtonClickEvent(object sender, EventArgs e) {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.CheckFileExists = true;
            openFileDialog.Multiselect = false;
            openFileDialog.InitialDirectory = mProject.BaseDir;
            openFileDialog.Title = "Select Custom Makefile";
            //openFileDialog.Filter = "Library (*.a;*.lib)|*.a;*.lib|Object (*.o;*.obj)|*.o;*.obj|All files (*.*)|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK) {
                CustomMakefileTextBox.Text = openFileDialog.FileName;
                mProject.CustomMakefile.Filename = CustomMakefileTextBox.Text;
            };
        }

        private void AboutCustomTargetsButtonClickEvent(object sender, EventArgs e) {
            MessageBox.Show("Custom targets are not supported in this version of DevCpp", BuildConfig.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
