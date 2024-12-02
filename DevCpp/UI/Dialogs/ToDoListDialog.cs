using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DevCpp.Editor;
using DevCpp.Project.Entities;
using DevCpp.Utils;

namespace DevCpp.UI.Dialogs {
    public partial class ToDoListDialog : Form {
        private enum ToDoListEnum {
            [Description("All project files")]
            AllProjectFiles,
            [Description("All open project files")]
            OpenProjectFiles,
            [Description("Current file")]
            CurrentFile
        }

        private Collection<Unit> mUnits;
        private Collection<TextEditor> mEditors;
        private Unit mCurrentUnit;

        // return unit to go to
        private ToDoItem mSelectedToDoItem;

        public ToDoListDialog() {
            InitializeComponent();
            foreach (ToDoListEnum s in Enum.GetValues(typeof(ToDoListEnum))) {
                FilterComboBox.Items.Add(EnumHelper.GetDescription<ToDoListEnum>(s));
            }
            mSelectedToDoItem = null;
        }

        public Collection<Unit> Units {
            set {
                mUnits = value;
            }
        }

        public Collection<TextEditor> TextEditors {
            set {
                mEditors = value;
            }
        }

        public Unit CurrentUnit {
            set {
                mCurrentUnit = value;
            }
        }

        public ToDoItem SelectedToDoItem {
            get {
                return mSelectedToDoItem;
            }
        }

        private void CloseButtonClickEvent(object sender, EventArgs e) {
            Close();
        }

        private void ToDoListDialogShownEvent(object sender, EventArgs e) {
            FilterComboBox.SelectedIndex = (int)ToDoListEnum.CurrentFile;
        }

        private void ParseFile(TextEditor editor) {
            string text = editor.GetText();
            string pattern = @"\/\*(\s{1}TODO:?\s{1}(?:.|[\r\n])*?)*\/";

            MatchCollection matches = Regex.Matches(text, pattern, RegexOptions.IgnoreCase | RegexOptions.Multiline);

            foreach (Match match in matches) {
                ToDoItem toDoItem = ParseToDo(match.Value);
                toDoItem.Filename = editor.Unit.FullPath;

                // set TODO position
                toDoItem.Position = match.Index;

                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(ToDoDataGridView);
                row.Cells[0].Value = toDoItem.Priority.ToString();
                row.Cells[1].Value = toDoItem.Description; //string.IsNullOrEmpty(unit.FullPath) ? "" : Path.GetDirectoryName(unit.FullPath);
                row.Cells[2].Value = toDoItem.Filename;
                row.Cells[3].Value = toDoItem.Username;
                row.Tag = toDoItem;
                ToDoDataGridView.Rows.Add(row);
            }
        }

        private ToDoItem ParseToDo(string sentence) {
            ToDoItem todo = new ToDoItem();
            Match match = Regex.Match(sentence, @"(/\*|//)\s+TODO:?\s(\((.*)#([0-9]+)#\))?:?\s?(.+?)(\*/)?$", RegexOptions.Multiline);
            try {
                if (match.Success) {
                    if (match.Groups[3].Success) {
                        todo.Username = match.Groups[3].Value.Trim();
                        todo.Priority = Int32.Parse(match.Groups[4].Value.Trim());
                    }
                    todo.Description = match.Groups[5].Value.Trim();
                }
                else {
                    return null;
                }
            }
            catch {
                return null;
            }
            return todo;
        }

        private void FilterComboBoxSelectedIndexChangedEvent(object sender, EventArgs e) {
            ToDoDataGridView.Rows.Clear();
            ToDoDataGridView.Refresh();
            ToDoListEnum selection = (ToDoListEnum)FilterComboBox.SelectedIndex;
            switch (selection) {
                case ToDoListEnum.AllProjectFiles:
                    foreach (Unit unit in mUnits) {
                        ToDoDataGridView.Cursor = Cursors.WaitCursor;
                        TextEditor editor = new TextEditor();
                        editor.Unit = unit;
                        editor.Load(true);
                        ParseFile(editor);
                    }
                    ToDoDataGridView.Cursor = Cursors.Default;
                    break;
                case ToDoListEnum.OpenProjectFiles:
                    foreach (TextEditor editor in mEditors) {
                        ParseFile(editor);
                    }
                    break;
                case ToDoListEnum.CurrentFile:
                    foreach (TextEditor editor in mEditors) {
                        if (editor.Unit.Equals(mCurrentUnit)) {
                            ParseFile(editor);
                            break;
                        }
                    }
                    break;
            }
        }

        private void ToDoDataGridViewCellDoubleClickEvent(object sender, DataGridViewCellEventArgs e) {
            DataGridViewRow row = ToDoDataGridView.Rows[e.RowIndex];
            ToDoItem toDoItem = (ToDoItem)row.Tag;
            if (toDoItem != null) {
                mSelectedToDoItem = toDoItem;
                DialogResult = DialogResult.OK;
            }
            else {
                DialogResult = DialogResult.Cancel;
            }
        }
    }
}
