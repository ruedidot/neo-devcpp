using DevCpp.Project.Entities;
using DevCpp.Project.Helpers;
using DevCpp.Release;
using DevCpp.UI.Dialogs.Generics;
using DevCpp.Utils;
using DevCpp.Utils.INI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
    public partial class ImportLegacyDevCppDialog : Form {
        private string mProjectFilename;
        private INIFile mINIFile;

        public ImportLegacyDevCppDialog() {
            InitializeComponent();
        }

        public string ProjectFilename {
            get {
                return mProjectFilename;
            }
        }

        private void BrowseButtonClickEvent(object sender, EventArgs e) {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.CheckFileExists = true;
            dialog.CheckPathExists = true;
            dialog.Multiselect = false;
            FilterBuilder fb = new FilterBuilder();
            fb.Append(FileFilterEnum.LegacyDevCppProjectFiles);
            dialog.Filter = fb.ToString();
            DialogResult result = dialog.ShowDialog();
            if (result == System.Windows.Forms.DialogResult.OK) {
                DevCppFilenameTextBox.Text = dialog.FileName;
                DoParse(dialog.FileName);
            }
        }

        private bool DoParse(string filename) {
            try {
                mINIFile = INIReader.Parse(filename);

                if (!mINIFile.HasSection(INISection.SECTION_PROJECT)) {
                    throw new Exception();
                }
                INISection section = mINIFile.GetINISection(INISection.SECTION_PROJECT);
                // check file version (must be 1)
                if (section.GetINIValue("Ver") == null || !section.GetINIValue("Ver").Equals("1")) {
                    MessageBox.Show("Only original Dev-C++ 4.9.9.2 (version 1 project file) is supported for import.",
                        BuildConfig.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    DevCppFilenameTextBox.Text = string.Empty;
                    return false;
                }
                string projectFilename = section.GetINIValue("Filename");

                if (projectFilename == null) {
                    throw new Exception();
                }
                DevCppProjectTextBox.Text = Path.ChangeExtension(projectFilename, Constants.ProjectExtension);
                DevCppProjectTextBox.Enabled = true;
                ImportVirtualFoldersCheckBox.Enabled = true;
                ImportButton.Enabled = true;
            }
            catch {
                MessageBox.Show("Invalid .dev file or corrupted content.",
                    Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally {
            }
            return true;
        }

        private void CancelButtonClickEvent(object sender, EventArgs e) {
            DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void ImportButtonClickEvent(object sender, EventArgs e) {
            INISection section = mINIFile.GetINISection(INISection.SECTION_PROJECT);
            string projectName = section.GetINIValue("Name");
            
            DevProject project = new DevProject();
            project.ProjectName = projectName;

            string baseDir = Path.GetDirectoryName(DevCppFilenameTextBox.Text.Trim());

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

            // get project type
            string type = section.GetINIValue("Type");
            if (type.Equals("0") == true) { // Win32 Application
                project.ProjectType = ProjectTypeEnum.GUI;
                project.Output = ProjectHelper.ChangeProjectOutputExtension(project.ProjectName, ProjectTypeEnum.GUI);
            }
            else if (type.Equals("1") == true) { // Win32 Console Application
                project.ProjectType = ProjectTypeEnum.Console;
                project.Output = ProjectHelper.ChangeProjectOutputExtension(project.ProjectName, ProjectTypeEnum.Console);
            }
            else if (type.Equals("2") == true) { // Win32 Dynamic-Link Library
                project.ProjectType = ProjectTypeEnum.Console;
                project.Output = ProjectHelper.ChangeProjectOutputExtension(project.ProjectName, ProjectTypeEnum.DLL);
            }
            else if (type.Equals("3") == true) { // Win32 Static Library
                project.ProjectType = ProjectTypeEnum.Lib;
                project.Output = ProjectHelper.ChangeProjectOutputExtension(project.ProjectName, ProjectTypeEnum.Lib);
            }
            else {
                project.ProjectType = ProjectTypeEnum.Console;
                project.Output = ProjectHelper.ChangeProjectOutputExtension(project.ProjectName, ProjectTypeEnum.Console);
            }

            project.IsCpp = section.GetINIValueAsBoolean("IsCpp");
            project.BaseDir = baseDir;

            string[] folders = section.GetINIValue("Folders")?.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string folder in folders) {
                project.FolderCollection.Add(new Folder(folder.Replace(@"/", @"\")));
            }

            foreach (INISection s in mINIFile.Sections) {
                if (s.Name.ToUpper().StartsWith("Unit".ToUpper())) {
                    string filename = s.GetINIValue("Filename");
                    bool compile = s.GetINIValueAsBoolean("Compile");
                    bool link = s.GetINIValueAsBoolean("Link");

                    string virtualFolder = null;
                    if (ImportVirtualFoldersCheckBox.Checked) {
                        virtualFolder = s.GetINIValue("Folder")?.Replace(@"/", @"\");
                    }

                    Unit unit;
                    if (virtualFolder != null && !string.IsNullOrWhiteSpace(virtualFolder)) {
                        Folder folder = new Folder(virtualFolder);
                        if (project.FolderCollection.Contains(folder)) { // we just add the virtual folder if it is defined in the global parameter (folders)
                            unit = Unit.UnitHelper.CreateFrom(Path.Combine(project.BaseDir, filename), project.BaseDir, virtualFolder);
                        }
                        else {
                            unit = Unit.UnitHelper.CreateFrom(Path.Combine(project.BaseDir, filename), project.BaseDir);
                        }
                    }
                    else {
                        unit = Unit.UnitHelper.CreateFrom(Path.Combine(project.BaseDir, filename), project.BaseDir); //??
                    }
                    unit.DoCompile = compile;
                    unit.DoLink = link;
                    project.UnitCollection.Add(unit);
                }
            }

            // get compiler options
            List<string> cFlags = new List<string>();
            List<string> cppFlags = new List<string>();
            List<string> linkerFlags = new List<string>();

            string compilerOptions = section.GetINIValue("CompilerSettings");
            if (compilerOptions.Length == 22) {

                // C compiler options section
                if (compilerOptions[0].Equals('1')) { // ANSI support
                    cFlags.Add("-ansi");
                }
                if (compilerOptions[1].Equals('1')) { // traditional cpp
                    cFlags.Add("-traditional-cpp");
                }
                if (compilerOptions[2].Equals('1')) { // inhibit all warning messages
                    cFlags.Add("-w");
                }
                if (compilerOptions[3].Equals('1')) { // displays one error per line
                    cFlags.Add("-fmessage-length=0");
                }

                // C++ compiler options section
                if (compilerOptions[4].Equals('1')) { // turn off all access checking
                    cppFlags.Add("-fno-access-control");
                }
                if (compilerOptions[5].Equals('1')) { // accept $ in identifiers
                    cppFlags.Add("-fdollars-in-identifiers");
                }
                if (compilerOptions[6].Equals('1')) { // use heuristics to compile faster
                    cppFlags.Add("-fsave-memoized");
                }

                // code generation options section (for C and C++ compilation)
                 if (compilerOptions[7].Equals('1')) { // enable exception handling
                    cFlags.Add("-fexceptions");
                    cppFlags.Add("-fexceptions");
                }
                if (compilerOptions[8].Equals('1')) { // use same size for double and float
                    cFlags.Add("-fshort-double");
                    cppFlags.Add("-fshort-double");
                }
                if (compilerOptions[9].Equals('1')) { // put extra commentary in the generated code
                    cFlags.Add("-fverbose-asm");
                    cppFlags.Add("-fverbose-asm");
                }
                if (compilerOptions[10].Equals('1')) { // generate instructions for the following machine
                    // skip; not supported for now
                }
                if (compilerOptions[11].Equals('1')) { // enable use of preprocessor specific built-in functions
                    // skip; not supported for now
                }

                // code profiling options section (for C and C++ compilation)
                if (compilerOptions[12].Equals('1')) { // generate profiling info for analysis
                    // skip; not supported for now
                }

                // linker options section (for C and C++ compilation)
                if (compilerOptions[13].Equals('1')) { // link an Objective-C program
                    linkerFlags.Add("-lobjc");
                }
                if (compilerOptions[14].Equals('1')) { // generate debugging information
                    linkerFlags.Add("-g3");
                }
                if (compilerOptions[15].Equals('1')) { // do not use standard system libraries
                    linkerFlags.Add("-nostdlib");
                }
                if (compilerOptions[16].Equals('1')) { // do not create a console window
                    linkerFlags.Add("-mwindow");
                }
                if (compilerOptions[17].Equals('1')) { // strip executable
                    linkerFlags.Add("-s");
                }
                // add these flags for both C and C++ compilation
                project.LinkerParameters = string.Join(" ", linkerFlags);

                // optimization options section (for C and C++ compilation)
                if (compilerOptions[18].Equals("1")) { // perform a number of minor optimizations
                    cFlags.Add("-fexpensive-optimizations");
                    cppFlags.Add("-fexpensive-optimizations");
                }
                if (compilerOptions[19].Equals('1')) { // optimize
                    cFlags.Add("-O1");
                    cppFlags.Add("-O1");
                }
                if (compilerOptions[20].Equals('1')) { // optimize more
                    cFlags.Add("-O2");
                    cppFlags.Add("-O2");
                }
                if (compilerOptions[21].Equals('1')) { // best optimization
                    cFlags.Add("-O3");
                    cppFlags.Add("-O3");
                }
            }

            string linkerParameters = section.GetINIValue("Linker");
            project.LinkerParameters = linkerParameters.Replace("_@@_", "");

            string[] compilerParameters = section.GetINIValue("Compiler")?.Replace("_@@_", "")?.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
            cFlags.AddRange(compilerParameters);
            cppFlags.AddRange(compilerParameters);

            // add these flags for both C and C++ compilation
            project.CppCompilerParameters = string.Join(" ", cppFlags);
            project.CCompilerParameters = string.Join(" ", cFlags);

            try {
                ProjectHelper.Save(project);
                DialogResult = MessageBoxEx.Show(string.Format("Dev-C++ project file has been imported ({0} units and {1} virtual folders) and converted to " +
                    "a Neo Dev-C++ project successfully!\n\r\n\rDo you want to open it now?", project.UnitCollection.Count, project.FolderCollection.Count), BuildConfig.ApplicationName,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            }
            catch (Exception ex) {
                MessageBox.Show("Unknown error while creating the Neo Dev-C++ project file.",
                    Constants.ApplicationName,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = System.Windows.Forms.DialogResult.Cancel;
            }
            Close();
        }

        private void DevCppProjectTextBoxTextChangedEvent(object sender, EventArgs e) {
            ImportButton.Enabled = DevCppProjectTextBox.TextLength > 0 ? true : false;
        }
    }
}
