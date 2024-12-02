using DevCpp.Build;
using DevCpp.Build.Entities;
using DevCpp.UI.Dialogs.Generics;
using DevCpp.Utils;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
    public partial class CompilerOptionsDialog : Form {
        private Collection<CompilerSet> mCompilerSets = new Collection<CompilerSet>();
        private CompilerSet mDefaultCompilerSet;
        private BindingSource mBinding = new BindingSource();

        public CompilerOptionsDialog() {
            InitializeComponent();

            mBinding.DataSource = mDefaultCompilerSet;

            LinkerArgumentsCheckBox.DataBindings.Add("Checked", mBinding, "UseLinkerArguments");
            LinkerArgumentsTextBox.DataBindings.Add("Text", mBinding, "LinkerArguments");

            CompilerArgumentsCheckBox.DataBindings.Add("Checked", mBinding, "UseCompilerArguments");
            CompilerArgumentsTextBox.DataBindings.Add("Text", mBinding, "CompilerArguments");

            // C options
            AnsiCheckBox.DataBindings.Add("Checked", mBinding, "CompilerSetOptions.CCompilerOptions.Ansi");
            TraditionalCheckBox.DataBindings.Add("Checked", mBinding, "CompilerSetOptions.CCompilerOptions.TraditionalC");
            NoAsmCheckBox.DataBindings.Add("Checked", mBinding, "CompilerSetOptions.CCompilerOptions.NoAsm");

            // C++ options
            NoAccessControlCheckBox.DataBindings.Add("Checked", mBinding, "CompilerSetOptions.CppCompilerOptions.NoAccessControl");
            NoStandardIncludesCheckBox.DataBindings.Add("Checked", mBinding, "CompilerSetOptions.CppCompilerOptions.NoStandardIncludes");
            NoGNUKeywordsCheckBox.DataBindings.Add("Checked", mBinding, "CompilerSetOptions.CppCompilerOptions.NoGNUKeywords");

            // code generation options
            EnableExceptionHandlingCheckBox.DataBindings.Add("Checked", mBinding, "CompilerSetOptions.CodeGenerationOptions.ExceptionHandling");
            VerboseAsmCheckBox.DataBindings.Add("Checked", mBinding, "CompilerSetOptions.CodeGenerationOptions.VerboseAsm");

            // optimization options
            MaxOptimizationLevelCheckBox.DataBindings.Add("Checked", mBinding, "CompilerSetOptions.OptimizationOptions.MaxOptimizationLevel");

            // linker options
            LinkObjetiveCCheckBox.DataBindings.Add("Checked", mBinding, "CompilerSetOptions.LinkerOptions.LinkObjectiveC");
            GenerateDebuggingCheckBox.DataBindings.Add("Checked", mBinding, "CompilerSetOptions.LinkerOptions.Debugging");
            NoStandardLibrariesCheckBox.DataBindings.Add("Checked", mBinding, "CompilerSetOptions.LinkerOptions.NoStandardLibraries");
            CreateGUIApplicationCheckBox.DataBindings.Add("Checked", mBinding, "CompilerSetOptions.LinkerOptions.NoConsoleWindow");
            StripExecutableCheckBox.DataBindings.Add("Checked", mBinding, "CompilerSetOptions.LinkerOptions.StripExecutable");
        }

        public Collection<CompilerSet> CompilerSetCollection {
            get {
                return mCompilerSets;
            }
            set {
                mCompilerSets = value;
                mDefaultCompilerSet = mCompilerSets.FirstOrDefault(CompilerSet => CompilerSet.Compiler == CompilerSetEnum.TDMGCC32_5_1_0);
                SetGCCDirectories();
                mBinding.DataSource = mDefaultCompilerSet;

                LinkerArgumentsCheckBoxCheckedChangedEvent(this, null);
                CompilerArgumentsCheckBoxCheckedChangedEvent(this, null);
            }
        }

        private void BuildGCCDirectories() {
            if (string.IsNullOrEmpty(BinariesTextBox.Text)) {
                mDefaultCompilerSet.CompilerSetDirectories.BinariesCollection.Clear();
            }
            else {
                string[] tokens = BinariesTextBox.Text.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
                mDefaultCompilerSet.CompilerSetDirectories.BinariesCollection.Clear();
                foreach (string token in tokens) {
                    mDefaultCompilerSet.CompilerSetDirectories.BinariesCollection.Add(new Directory() { Name = token });
                }
            }

            if (string.IsNullOrEmpty(CIncludesTextBox.Text)) {
                mDefaultCompilerSet.CompilerSetDirectories.CIncludesCollection.Clear();
            }
            else {
                string[] tokens = CIncludesTextBox.Text.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
                mDefaultCompilerSet.CompilerSetDirectories.CIncludesCollection.Clear();
                foreach (string token in tokens) {
                    mDefaultCompilerSet.CompilerSetDirectories.CIncludesCollection.Add(new Directory() { Name = token });
                }
            }

            if (string.IsNullOrEmpty(CppIncludesTextBox.Text)) {
                mDefaultCompilerSet.CompilerSetDirectories.CppIncludesCollection.Clear();
            }
            else {
                string[] tokens = CppIncludesTextBox.Text.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
                mDefaultCompilerSet.CompilerSetDirectories.CppIncludesCollection.Clear();
                foreach (string token in tokens) {
                    mDefaultCompilerSet.CompilerSetDirectories.CppIncludesCollection.Add(new Directory() { Name = token });
                }
            }

            if (string.IsNullOrEmpty(LibrariesTextBox.Text)) {
                mDefaultCompilerSet.CompilerSetDirectories.LibrariesCollection.Clear();
            }
            else {
                string[] tokens = LibrariesTextBox.Text.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
                mDefaultCompilerSet.CompilerSetDirectories.LibrariesCollection.Clear();
                foreach (string token in tokens) {
                    mDefaultCompilerSet.CompilerSetDirectories.LibrariesCollection.Add(new Directory() { Name = token });
                }
            }

            if (string.IsNullOrEmpty(AdditionalIncludesTextBox.Text)) {
                mDefaultCompilerSet.CompilerSetDirectories.AdditionalIncludesCollection.Clear();
            }
            else {
                string[] tokens = AdditionalIncludesTextBox.Text.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
                mDefaultCompilerSet.CompilerSetDirectories.AdditionalIncludesCollection.Clear();
                foreach (string token in tokens) {
                    mDefaultCompilerSet.CompilerSetDirectories.AdditionalIncludesCollection.Add(new Directory() { Name = token });
                }
            }
        }

        private void SetGCCDirectories(bool resetDirectories = false) {
            if (resetDirectories) {
                BinariesTextBox.Text = string.Empty;
                CIncludesTextBox.Text = string.Empty;
                CppIncludesTextBox.Text = string.Empty;
                LibrariesTextBox.Text = string.Empty;
                AdditionalIncludesTextBox.Text = string.Empty;
            }

            foreach (Directory binary in mDefaultCompilerSet.CompilerSetDirectories.BinariesCollection) {
                BinariesTextBox.Text += binary.Name + ";";
            }

            foreach (Directory includeC in mDefaultCompilerSet.CompilerSetDirectories.CIncludesCollection) {
                CIncludesTextBox.Text += includeC.Name + ";";
            }

            foreach (Directory includeCpp in mDefaultCompilerSet.CompilerSetDirectories.CppIncludesCollection) {
                CppIncludesTextBox.Text += includeCpp.Name + ";";
            }

            foreach (Directory library in mDefaultCompilerSet.CompilerSetDirectories.LibrariesCollection) {
                LibrariesTextBox.Text += library.Name + ";";
            }

            foreach (Directory additional in mDefaultCompilerSet.CompilerSetDirectories.AdditionalIncludesCollection) {
                AdditionalIncludesTextBox.Text += additional.Name + ";";
            }
        }

        private void OKButtonClickEvent(object sender, EventArgs e) {
            if (string.IsNullOrEmpty(BinariesTextBox.Text)) {
                MessageBox.Show("Binaries directory can not be empty.", Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            BuildGCCDirectories();
            DialogResult = System.Windows.Forms.DialogResult.OK;
            mCompilerSets.Clear();
            mCompilerSets.Add(mDefaultCompilerSet);
            DialogResult = DialogResult.OK;
        }

        private void LinkerArgumentsCheckBoxCheckedChangedEvent(object sender, EventArgs e) {
            LinkerArgumentsTextBox.Enabled = LinkerArgumentsCheckBox.Checked;
        }

        private void CompilerArgumentsCheckBoxCheckedChangedEvent(object sender, EventArgs e) {
            CompilerArgumentsTextBox.Enabled = CompilerArgumentsCheckBox.Checked;
        }

        private void CancelButtonClickEvent(object sender, EventArgs e) {
            DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void ResetButtonClickEvent(object sender, EventArgs e) {
            DialogResult result = MessageBoxEx.Show(
                "Are you sure you want to reset the current compiler configuration to its original values?",
                Constants.ApplicationName,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (result == System.Windows.Forms.DialogResult.Yes) {
                mDefaultCompilerSet = DefaultCompilers.ResetCompilerSet(CompilerSetEnum.TDMGCC32_5_1_0);
                mBinding.DataSource = mDefaultCompilerSet;
                SetGCCDirectories(true);
            }
        }
    }
}
