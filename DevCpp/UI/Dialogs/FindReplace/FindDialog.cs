using DevCpp.Editor;
using DevCpp.Models.Entities;
using DevCpp.Project.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Forms;
using static DevCpp.UI.Dialogs.FindReplace.FindInFilesEventArgs;

namespace DevCpp.UI.Dialogs.FindReplace {
    public partial class FindDialog : Form {
        public enum FindDialogActionEnum {
            Find,
            FindInFiles
        }

        private static FindDialog mInstance;
        private TextEditor mEditor;
        private Collection<TextEditor> mOpenEditors;
        private Collection<string> mHistory;
        private BindingSource mBinding;

        private FindDialogActionEnum mFindAction;
        private bool mFound;
        private string mSearchText;
        private DevProject mProject;

        public delegate void FindInFilesProgressEventHandler(object sender, FindInFilesEventArgs e);
        public event FindInFilesProgressEventHandler FindInFilesProgress;

        public static FindDialog Instance {
            get {
                if (mInstance == null) {
                    mInstance = new FindDialog();
                }
                return mInstance;
            }
        }

        private FindDialog() {
            InitializeComponent();
            mHistory = new Collection<string>();
            mBinding = new BindingSource();
            mBinding.DataSource = mHistory;

            TextFindComboBox.DataSource = mBinding;
            TextFindComboBox.AutoCompleteSource = AutoCompleteSource.ListItems;
            TextFindComboBox.AutoCompleteMode = AutoCompleteMode.Append;

            TextFindInFilesComboBox.DataSource = mBinding;
            TextFindInFilesComboBox.AutoCompleteSource = AutoCompleteSource.ListItems;
            TextFindInFilesComboBox.AutoCompleteMode = AutoCompleteMode.Append;
        }

        public FindDialogActionEnum FindAction {
            set {
                mFindAction = value;
                FindTabControl.SelectTab((int)mFindAction);
            }
            get {
                return mFindAction;
            }
        }

        public bool Found {
            get {
                return mFound;
            }
        }

        public DevProject Project {
            set {
                mProject = value;
            }
        }

        public string SearchString {
            get {
                return mSearchText;
            }
            set {
                mSearchText = value;
            }
        }

        public bool IsCaseSensitive {
            get {
                return FindCaseSensitiveCheckBox.Checked;
            }
        }

        public bool IsWholeWord {
            get {
                return FindWholeWordsCheckBox.Checked;
            }
        }

        public bool IsForwardSearch {
            get {
                return ForwardRadioButton.Checked;
            }
        }

        public bool IsSelectionScope {
            get {
                return SelectionRadioButton.Checked;
            }
        }

        public bool IsFromCursor {
            get {
                return FromCursorRadioButton.Checked;
            }
        }

        public TextEditor CurrentEditor {
            set {
                mEditor = value;
            }
        }

        public Collection<TextEditor> OpenEditors {
            set {
                mOpenEditors = value;
            }
        }

        private void FindButtonClickEvent(object sender, EventArgs e) {
            if (mFindAction == FindDialogActionEnum.Find) {
                mSearchText = TextFindComboBox.Text.Trim();
            }
            else {
                mSearchText = TextFindInFilesComboBox.Text.Trim();
            }

            if (string.IsNullOrEmpty(mSearchText)) {
                return;
            }

            if (mFindAction == FindDialogActionEnum.Find) {
                mFound = mEditor.FindText(mSearchText,
                    FindCaseSensitiveCheckBox.Checked,
                    FindWholeWordsCheckBox.Checked,
                    ForwardRadioButton.Checked,
                    SelectionRadioButton.Checked,
                    FromCursorRadioButton.Checked);
            }
            else {
                if (FindInFilesOpenFilesRadioButton.Checked) {
                    FindInFilesProgress?.Invoke(this, new FindInFilesEventArgs(FindInFilesProgressStateEnum.Started));
                    foreach (TextEditor editor in mOpenEditors) {
                        List<FindInFilesMatch> matches = editor.FindAll(mSearchText, FindInFilesCaseSensitiveCheckBox.Checked,
                            FindInFilesWholeWordsCheckBox.Checked, false);
                        if (matches != null && matches.Count > 0) {
                            FindInFilesProgress?.Invoke(this, new FindInFilesEventArgs(FindInFilesProgressStateEnum.Matched, matches));
                        }
                    }
                    FindInFilesProgress?.Invoke(this, new FindInFilesEventArgs(FindInFilesProgressStateEnum.Finished));
                }
                else {
                    FindInFilesProgressForm findForm = new FindInFilesProgressForm(mProject, mSearchText, 
                        FindInFilesCaseSensitiveCheckBox.Checked, FindInFilesWholeWordsCheckBox.Checked, FindInFilesProgress);
                    findForm.ShowDialog();
                }
            }

            AddSearchText(mSearchText);
        }

        public void AddSearchText(string text) {
            mSearchText = text;
            if (!mBinding.Contains(text)) {
                mBinding.Insert(0, text);
            }
        }

        private void FindDialogActivatedEvent(object sender, EventArgs e) {
            if (mFindAction == FindDialogActionEnum.Find) {
                TextFindComboBox.Focus();
            }
            else {
                TextFindInFilesComboBox.Focus();
            }
            if (!string.IsNullOrWhiteSpace(mSearchText)) {
                int index = mBinding.IndexOf(mSearchText);
                if (index == -1) {
                    TextFindComboBox.SelectedText = mSearchText;
                }
                else {
                    TextFindComboBox.SelectedIndex = index;
                }
                TextFindComboBox.SelectAll();
                TextFindInFilesComboBox.SelectAll();
            }
            else {
                if (mBinding.Count > 0) {
                    TextFindComboBox.SelectedIndex = 0;
                    TextFindInFilesComboBox.SelectedIndex = 0;
                    TextFindComboBox.SelectAll();
                    TextFindInFilesComboBox.SelectAll();
                }
				else {
                    TextFindComboBox.SelectedIndex = -1;
                    TextFindInFilesComboBox.SelectedIndex = -1;
                } 
            }

            if (mOpenEditors == null || mOpenEditors.Count == 0) {
                FindInFilesOpenFilesRadioButton.Enabled = false;
                FindInFilesGlobalRadioButton.Checked = true;
            }
            else {
                FindInFilesOpenFilesRadioButton.Enabled = true;
            }
        }

        private void CloseButtonClickEvent(object sender, EventArgs e) {
            DialogResult = DialogResult.Cancel;
        }

        private void FindTabControlSelectedIndexChangedEvent(object sender, EventArgs e) {
            if (FindTabControl.SelectedIndex == 0) {
                mFindAction = FindDialogActionEnum.Find;
                TextFindComboBox.Focus();
            }
            else {
                mFindAction = FindDialogActionEnum.FindInFiles;
                TextFindInFilesComboBox.Focus();
            }
        }
    }
}
