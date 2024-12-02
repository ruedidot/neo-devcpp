using DevCpp.Editor;
using DevCpp.Project.Entities;
using System;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
    public partial class AddToDoDialog : Form {
        private ToDoItem mToDoItem;

        public AddToDoDialog() {
            InitializeComponent();
            UsernameText.Text = System.Environment.UserName;
        }

        public ToDoItem ToDo {
            get {
                return mToDoItem;
            }
        }

        private void OKButtonClickEvent(object sender, EventArgs e) {
            mToDoItem = new ToDoItem();
            mToDoItem.Description = DescriptionText.Text;
            mToDoItem.Username = UsernameText.Text;
            mToDoItem.Priority = (int)PriorityUpDown.Value;
            DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void CancelButtonClickEvent(object sender, EventArgs e) {
            DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }
    }
}
