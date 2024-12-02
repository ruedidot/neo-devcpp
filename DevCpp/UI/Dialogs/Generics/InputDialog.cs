using DevCpp.Utils;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs.Generics {
    public partial class InputDialog : Form {
        private string mTitle;
        private string mLabel;
        private string mInput;
        private bool mAllowEmpty;
        private bool mCheckExistingFilename;
        private string mBaseDirectory;
        private bool mCheckExtension;
        private string[] mExtensions;
        private bool mAllowPath;
        private bool mSelected;
        private bool mCheckInvalidFilenameChars;

        private int mOriginalHeight;

        public InputDialog() {
            InitializeComponent();
            mOriginalHeight = InputLabel.Height;
            AllowEmpty = false;
            CheckExistingFilename = false;
            CheckInvalidFilenameChars = true;
            mBaseDirectory = string.Empty;
            mTitle = Constants.ApplicationName;
            this.ActiveControl = InputText;
        }

        /// <summary>
        /// Sets the title for the InputDialog dialog
        /// </summary>
        public string Title {
            set {
                mTitle = value;
                Text = mTitle;
            }
        }

        /// <summary>
        /// Sets the label/user text for the input field in the dialog
        /// </summary>
        public string Label {
            set {
                mLabel = value;
                InputLabel.Text = mLabel;
            }
        }

        /// <summary>
        /// Sets the default text to appear when the dialog is first shown
        /// </summary>
        public string DefaultText {
            set {
                InputText.Text = value.Trim();
            }
        }

        /// <summary>
        /// Selects the default text when the dialog is first shown.
        /// </summary>
        public bool SelectedDefaultText {
            set {
                mSelected = value;
            }
        }

        /// <summary>
        /// Allow user to input path/directory names in the input field.
        /// </summary>
        public bool AllowPath {
            set {
                mAllowPath = value;
            }
        }

        /// <summary>
        /// Allows the user to close the dialog even if no text is entered in the input field. May return null.
        /// </summary>
        public bool AllowEmpty {
            get {
                return mAllowEmpty;
            }
            set {
                mAllowEmpty = value;
                InputTextChangedEvent(this, null);
            }
        }

        /// <summary>
        /// Gets the text value for the user input.
        /// </summary>
        public string Input {
            get {
                return mInput.Trim();
            }
        }

        public string BaseDirectory {
            set {
                mBaseDirectory = value;
            }
        }

        public bool CheckExistingFilename {
            set {
                mCheckExistingFilename = value;
            }
        }

        /// <summary>
        /// Enables or disables the validation of filename extension based on the extensions provided by Extensions method.
        /// </summary>
        public bool CheckExtension {
            get {
                return mCheckExtension;
            }
            set {
                mCheckExtension = value;
            }
        }

        /// <summary>
        /// Sets or gets the extensions to be validated for the given filename.
        /// </summary>
        public string[] Extensions {
            get {
                return mExtensions;
            }
            set {
                mExtensions = value;
            }
        }

        public bool CheckInvalidFilenameChars { get => mCheckInvalidFilenameChars; set => mCheckInvalidFilenameChars = value; }

        private void OKButtonClickEvent(object sender, EventArgs e) {
            mInput = InputText.Text.Trim();

            bool valid = true;
            if (!mAllowEmpty && string.IsNullOrEmpty(mInput)) {
                valid = false;
            }

            if (mCheckInvalidFilenameChars && mInput.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) {
                valid = false;
            }

            if (!valid) {
                MessageBox.Show("Filename has invalid characters. Please, correct and try again.", Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.None;
            }
            else {
                if (mCheckExtension) {
                    valid = false;
                    string extension = Path.GetExtension(mInput);
                    foreach (string ext in mExtensions) {
                        if (extension.Equals(ext, StringComparison.InvariantCultureIgnoreCase)) {
                            valid = true;
                            break;
                        }
                    }
                }
                if (!valid) {
                    MessageBox.Show("Filename has an invalid extension. Please, correct and try again.", Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    DialogResult = DialogResult.None;
                }
                else {
                    if (mCheckExistingFilename && !string.IsNullOrEmpty(mBaseDirectory)) {
                        string path = Path.Combine(mBaseDirectory, mInput);
                        valid = !File.Exists(path); // negate condition
                    }
                    if (!valid) {
                        MessageBox.Show("Filename already exists. Please, choose another filename and try again.", Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        InputText.SelectAll();
                        DialogResult = DialogResult.None;
                    }
                    else {
                        DialogResult = System.Windows.Forms.DialogResult.OK;
                    }
                }
            }
        }

        private void CancelButtonClickEvent(object sender, EventArgs e) {
            DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void InputTextChangedEvent(object sender, EventArgs e) {
            if (InputText.TextLength == 0 && mAllowEmpty == false) {
                OKButton.Enabled = false;
            }
            else {
                OKButton.Enabled = true;
            }
        }

        private void InputDialogLoadEvent(object sender, EventArgs e) {
            int height = InputLabel.Height;
            if (height > mOriginalHeight) {
                Height = Height + (height - mOriginalHeight);
                InputText.Location = new Point(InputText.Location.X, InputText.Location.Y + (height - mOriginalHeight));
            }
            if (mSelected == true) {
                InputText.SelectAll();
            }
            else {
                InputText.SelectionLength = 0;
            }
            InputText.Focus();
        }
    }
}
