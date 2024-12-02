using DevCpp.Editor;
using DevCpp.Project.Entities;
using DevCpp.Tools.Entities;
using DevCpp.Tools.Macros;
using DevCpp.Utils;
using System;
using System.IO;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
    public partial class ToolEditionDialog : Form {
        private ExternalTool mTool;
        private BindingSource mBinding;
        private TextBox mFocused;
        private int mPosition;

        private DevProject mProject;
        private TextEditor mEditor;

        public ToolEditionDialog() {
            InitializeComponent();

            mBinding = new BindingSource();
            mBinding.DataSource = DefaultMacros.GetDefaultMacros();
            MacroList.DisplayMember = "Name";
            MacroList.DataSource = mBinding;

            ProgramText.LostFocus += TextBoxLostFocus;
            WorkingDirText.LostFocus += TextBoxLostFocus;
            ParametersText.LostFocus += TextBoxLostFocus;

            mFocused = ParametersText;
            mPosition = ParametersText.SelectionStart;
        }

        void TextBoxLostFocus(object sender, EventArgs e) {
            mFocused = (TextBox)sender;
            mPosition = mFocused.SelectionStart;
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

        public ExternalTool ExternalTool {
            get {
                return mTool;
            }
            set {
                // we're in edition mode
                mTool = value;
                TitleText.Text = mTool.Name;
                ProgramText.Text = mTool.Program;
                WorkingDirText.Text = mTool.WorkingDir;
                ParametersText.Text = mTool.Parameters;
            }
        }

        private void ProgramButtonClickEvent(object sender, EventArgs e) {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.CheckFileExists = true;
            ofd.CheckPathExists = true;
            ofd.ValidateNames = true;
            ofd.AddExtension = false;
            ofd.Filter = "Applications (.exe, .bat, .com)|*.exe;*.com;*.bat|All files (*.*)|*.*";
            DialogResult result = ofd.ShowDialog();

            if (result == System.Windows.Forms.DialogResult.OK) {
                string filename = ofd.FileName;
                string path = Path.GetDirectoryName(filename);

                ProgramText.Text = filename;
                WorkingDirText.Text = path;
            }
        }

        private void OKButtonClickEvent(object sender, EventArgs e) {
            mTool = new ExternalTool(TitleText.Text);
            mTool.Program = ProgramText.Text;
            mTool.Name = TitleText.Text;
            mTool.WorkingDir = WorkingDirText.Text;
            mTool.Parameters = ParametersText.Text;

            DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void WorkingDirButtonClickEvent(object sender, EventArgs e) {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            fbd.ShowNewFolderButton = false;
            fbd.Description = "Select Working Directory";
            DialogResult result = fbd.ShowDialog();

            if (result == System.Windows.Forms.DialogResult.OK) {
                string path = fbd.SelectedPath;
                WorkingDirText.Text = path;
            }
        }

        private void ProgramTextChangedEvent(object sender, EventArgs e) {
            RefreshInvokeCommand();
        }

        private void RefreshInvokeCommand() {
            InvokeText.Text = ProgramText.Text.Trim() + " " + ParametersText.Text;

            string paramz = ParametersText.Text.Trim();
            string[] tokens = paramz.Split(new char[] { '<', '>' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string s in tokens) {
                string eval = "<" + s + "> ";
                foreach (AbstractMacro am in mBinding.List) {
                    if (am.Name.Equals(s)) {
                        eval = am.Evaluate(mProject, mEditor);
                        break;
                    }
                }
                if (eval != null) {
                    string textToReplace = InvokeText.Text;
                    InvokeText.Text = textToReplace.Replace("<" + s + ">", eval);
                }
            }
        }

        private void ParametersTextChangedEvent(object sender, EventArgs e) {
            RefreshInvokeCommand();
        }

        private void TitleTextChangedEvent(object sender, EventArgs e) {
            if (TitleText.TextLength == 0) {
                OKButton.Enabled = false;
            }
            else {
                OKButton.Enabled = true;
            }
        }

        private void CancelButtonClickEvent(object sender, EventArgs e) {
            DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void MacroListSelectedIndexChanged(object sender, EventArgs e) {
            AbstractMacro macro = (AbstractMacro)MacroList.SelectedValue;
            DescriptionText.Text = macro.Description;
        }

        private void MacroListFormat(object sender, ListControlConvertEventArgs e) {
            e.Value = "<" + e.Value + ">";
        }

        private void InsertMacroButtonClickEvent(object sender, EventArgs e) {
            if (MacroList.SelectedIndex >= 0) {
                AbstractMacro m = (AbstractMacro)MacroList.SelectedValue;
                ParametersText.Text = ParametersText.Text.Insert(mPosition, "<" + m.Name + "> ");
                mPosition = mFocused.TextLength;
            }
        }

        private void HelpButtonClickEvent(object sender, EventArgs e) {
            string message = "You can use macros when calling a tool. How it will act depends on what your are doing in Neo Dev-C++.\r\n\r\n" +
                "For example, if you are willing to add a tool to DevCpp that can compress executable files, you may need to know " +
                "the filename of your project's executable that when calling the tool it automatically compress the current " +
                "project's executable.\r\n\r\n" +
                "You can use many different parameter macros for your tool. For more information on what they can do see the " +
                "macro list on the previous dialog.";
            MessageBox.Show(message, Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ToolEditionDialogShownEvent(object sender, EventArgs e) {
            TitleText.Focus();
            ProgramText.TextChanged += ProgramTextChangedEvent;
            ParametersText.TextChanged += ParametersTextChangedEvent;
            RefreshInvokeCommand();
        }
    }
}
