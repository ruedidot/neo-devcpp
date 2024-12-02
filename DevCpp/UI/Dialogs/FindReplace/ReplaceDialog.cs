using DevCpp.Editor;
using DevCpp.Models.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
    public partial class ReplaceDialog : Form {
        private static ReplaceDialog mInstance;
        private TextEditor mEditor;
        private Collection<string> mSearchHistory;
        private Collection<string> mReplaceHistory;
        private BindingSource mBindSearch;
        private BindingSource mBindReplace;
        private bool mFound;
        private string mSearchText;
        private string mReplaceText;
        private bool mFromCursor = false;

        public static ReplaceDialog Instance {
            get {
                if (mInstance == null) {
                    mInstance = new ReplaceDialog();
                }
                mInstance.Init();
                return mInstance;
            }
        }

        private void Init() {
            mSearchText = string.Empty;
            mReplaceText = string.Empty;
        }

        private ReplaceDialog() {
            InitializeComponent();
            mSearchHistory = new Collection<string>();
            mBindSearch = new BindingSource();
            mBindSearch.DataSource = mSearchHistory;
            mBindReplace = new BindingSource();
            mBindReplace.DataSource = mReplaceHistory;
            SearchTextComboBox.DataSource = mBindSearch;
            ReplaceTextComboBox.DataSource = mBindReplace;
        }

        public TextEditor TextEditor {
            set {
                mEditor = value;
            }
        }

        private void CancelButtonClickEvent(object sender, EventArgs e) {
            mFound = false;
            DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void ReplaceAllButtonClickEvent(object sender, EventArgs e) {
            if (string.IsNullOrWhiteSpace(SearchTextComboBox.Text.Trim()) || string.IsNullOrWhiteSpace(ReplaceTextComboBox.Text.Trim())) {
                return;
            }

            mSearchText = SearchTextComboBox.Text.Trim();
            mReplaceText = ReplaceTextComboBox.Text.Trim();

            List<FindInFilesMatch> results = mEditor.FindAll(mSearchText,
                CaseSensitiveCheckBox.Checked,
                WholeWordsCheckBox.Checked,
                SelectionRadioButton.Checked);

            if (results.Count > 0) {
                DialogResult result = MessageBox.Show("Replace all " + results.Count + " text occurrences?", "Replace All", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes) {
                    int count = mEditor.ReplaceAll(mSearchText, mReplaceText, CaseSensitiveCheckBox.Checked, WholeWordsCheckBox.Checked, SelectionRadioButton.Checked);
                    if (count == 0) {
                        MessageBox.Show("No text occurrences found.", "Replace All", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                    else {
                        MessageBox.Show(count + " text occurrences were replaced.", "Replace All", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            else {
                MessageBox.Show("No text occurrences were found.", "Replace All", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            UpdateSearchHistory();
        }

        private void TextComboBoxTextChangedEvent(object sender, EventArgs e) {
            mFound = false;
        }

        private void ReplaceButtonClickEvent(object sender, EventArgs e) {
            if (string.IsNullOrWhiteSpace(SearchTextComboBox.Text.Trim()) || string.IsNullOrWhiteSpace(ReplaceTextComboBox.Text.Trim())) {
                return;
            }
            if (mFound == false) {
                FindButtonClickEvent(this, e);
                return;
            }

            //mSearchText = SearchTextComboBox.Text.Trim();
            //mReplaceText = ReplaceTextComboBox.Text.Trim();

            mEditor.Replace(mSearchText,
                mReplaceText,
                CaseSensitiveCheckBox.Checked,
                WholeWordsCheckBox.Checked,
                ForwardRadioButton.Checked,
                true /* SelectionRadioButton.Checked */,
                true /* FromCursorRadioButton.Checked */);

            mFound = false;
            UpdateSearchHistory();
        }

        private void FindButtonClickEvent(object sender, EventArgs e) {
            if (string.IsNullOrWhiteSpace(SearchTextComboBox.Text.Trim()) || string.IsNullOrWhiteSpace(ReplaceTextComboBox.Text.Trim())) {
                return;
            }

            mSearchText = SearchTextComboBox.Text.Trim();
            mReplaceText = ReplaceTextComboBox.Text.Trim();

            mFound = mEditor.FindNext(mSearchText,
                CaseSensitiveCheckBox.Checked,
                WholeWordsCheckBox.Checked,
                ForwardRadioButton.Checked,
                SelectionRadioButton.Checked,
                mFromCursor);

            mFromCursor = true;
            if (!mFound) {
                MessageBox.Show("Search string \"" + mSearchText + "\" not found.",
                    DevCpp.Utils.Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Information);
                mFromCursor = false;
            }
            UpdateSearchHistory();
        }

        private void UpdateSearchHistory() {
            int indexSearch = -1;
            int indexReplace = -1;

            if (!mBindSearch.Contains(mSearchText)) {
                indexSearch = mBindSearch.Add(mSearchText);
            }
            if (!mBindReplace.Contains(mReplaceText)) {
                indexReplace = mBindReplace.Add(mReplaceText);
            }

            mBindSearch.Position = indexSearch;
            mBindReplace.Position = indexReplace;
            SearchTextComboBox.Focus();
        }

        private void ReplaceDialogShownEvent(object sender, EventArgs e) {
            SearchTextComboBox.Focus();
            if (!string.IsNullOrWhiteSpace(mSearchText)) {
                int index = mBindSearch.IndexOf(mSearchText);
                if (index == -1) {
                    SearchTextComboBox.SelectedText = mSearchText;
                }
                else {
                    SearchTextComboBox.SelectedIndex = index;
                }
                SearchTextComboBox.SelectAll();
            }
            else {
                SearchTextComboBox.SelectedIndex = -1;
            }

            if (!string.IsNullOrWhiteSpace(mReplaceText)) {
                int index = mBindReplace.IndexOf(mReplaceText);
                if (index == -1) {
                    ReplaceTextComboBox.SelectedText = mReplaceText;
                }
                else {
                    ReplaceTextComboBox.SelectedIndex = index;
                }
                ReplaceTextComboBox.SelectAll();
            }
            else {
                ReplaceTextComboBox.SelectedIndex = -1;
            }

            if (mEditor.HasSelection()) {
                SelectionRadioButton.Checked = true;
                //FindNextButton.Enabled = false;
                //ReplaceButton.Enabled = false;
            }
            else {
                SelectionRadioButton.Checked = false;
                //FindNextButton.Enabled = true;
                //ReplaceButton.Enabled = true;
            }
        }
    }
}
