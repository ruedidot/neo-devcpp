using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevCpp.Models.Entities;
using ScintillaNET;
using DevCpp.Utils;
using DevCpp.UI.Views.Bottom;
using DevCpp.Project.Entities;

namespace DevCpp.UI.Views {
    public partial class FindResultsView : DevCppViewBase {

        private BindingSource mBindingSource;
        private BindingList<FindInFilesMatch> mMessagesCollection = new BindingList<FindInFilesMatch>();

        public event EventHandler<UnitArgs> ViewItemDoubleClick;
        public event EventHandler<UnitArgs> ViewItemClick;

        enum GroupUnitTypeEnum {
            [Description("All Files")]
            All,
            [Description("Source Files")]
            Source,
            [Description("Header Files")]
            Header,
            [Description("Resource Files")]
            Resource,
            [Description("Other")]
            Other
        }

        public FindResultsView(string viewName) : base(viewName) {

            InitializeComponent();
            Name = "Find Results";
            Dock = DockStyle.Fill;

            FindResultsDataGridView.AutoGenerateColumns = false;
            FindResultsDataGridView.AllowUserToResizeColumns = true;

            FileColumn.DataPropertyName = "Filename";
            MessageColumn.DataPropertyName = "Text";
            LineColumn.DataPropertyName = "Line";
            ColColumn.DataPropertyName = "Column";
            PathColumn.DataPropertyName = "Path";

            mBindingSource = new BindingSource();

            mBindingSource.DataSource = mMessagesCollection;
            FindResultsDataGridView.DataSource = mBindingSource;

            UnitFilterToolStripComboBox.ComboBox.DataSource = new BindingSource(EnumHelper.ToList(typeof(GroupUnitTypeEnum)), null);
            UnitFilterToolStripComboBox.ComboBox.DisplayMember = "Value";
            UnitFilterToolStripComboBox.ComboBox.ValueMember = "Key";
        }

        public override void OnActivate() {
            mMessagesCollection.Clear();
            FindResultsDataGridView.Rows.Clear();

            // reset filter to "All Files"
            UnitFilterToolStripComboBox.SelectedIndex = 0;
        }

        public int GetNumberOfMatches() {
            return mMessagesCollection.Count;
        }

        public void AddResults(List<FindInFilesMatch> results) {
            foreach (var result in results) {
                mMessagesCollection.Add(result);
            }
        }

        private void CopyStripButtonClickEvent(object sender, EventArgs e) {
            if (FindResultsDataGridView.SelectedRows.Count > 0) {
                FindInFilesMatch findResult = (FindInFilesMatch)mBindingSource.Current;
                Clipboard.SetText(findResult.ToString());
            }
        }

        private void MessageToolStripMenuItemClickEvent(object sender, EventArgs e) {
            FindResultsDataGridView.Columns[0].Visible = MessageToolStripMenuItem.Checked;
        }

        private void FileToolStripMenuItemClickEvent(object sender, EventArgs e) {
            FindResultsDataGridView.Columns[3].Visible = FileToolStripMenuItem.Checked;
        }

        private void LineToolStripMenuItemClickEvent(object sender, EventArgs e) {
            FindResultsDataGridView.Columns[1].Visible = LineToolStripMenuItem.Checked;
        }

        private void ColumnToolStripMenuItemClickEvent(object sender, EventArgs e) {
            FindResultsDataGridView.Columns[2].Visible = ColumnToolStripMenuItem.Checked;
        }

        private void PathToolStripMenuItemClickEvent(object sender, EventArgs e) {
            FindResultsDataGridView.Columns[4].Visible = PathToolStripMenuItem.Checked;
        }

        private void UnitFilterToolStripComboBoxSelectedIndexChangedEvent(object sender, EventArgs e) {
            switch (((KeyValuePair<Enum, string>)UnitFilterToolStripComboBox.SelectedItem).Key) {
                case GroupUnitTypeEnum.Source:
                    mBindingSource.DataSource = mMessagesCollection.Where(m => Extensions.SOURCE_EXTENSIONS.Any(m.Filename.EndsWith)).ToList();
                    break;
                case GroupUnitTypeEnum.Header:
                    mBindingSource.DataSource = mMessagesCollection.Where(m => Extensions.HEADER_EXTENSIONS.Any(m.Filename.EndsWith)).ToList();
                    break;
                case GroupUnitTypeEnum.Resource:
                    mBindingSource.DataSource = mMessagesCollection.Where(m => Extensions.RESOURCE_EXTENSIONS.Any(m.Filename.EndsWith)).ToList();
                    break;
                case GroupUnitTypeEnum.Other:
                    mBindingSource.DataSource = mMessagesCollection.Where(m => !Extensions.BASE_EXTENSIONS.Any(m.Filename.EndsWith)).ToList();
                    break;
                case GroupUnitTypeEnum.All:
                    mBindingSource.DataSource = mMessagesCollection;
                    break;
            }
        }

        private void FindResultsDataGridViewDoubleClickEvent(object sender, DataGridViewCellEventArgs e) {
            FindInFilesMatch match = (FindInFilesMatch)mBindingSource.Current;
            if (match != null) {
                ViewItemDoubleClick?.Invoke(this, new UnitArgs(match.FullPath, match.Line, match.Column, match.Position, MarkerTypeEnum.None));
            }
        }

        private void OpenToolStripMenuItemClickEvent(object sender, EventArgs e) {
            FindResultsDataGridViewDoubleClickEvent(this, null);
        }

        private void LockColumnsWidthToolStripMenuItemClickEvent(object sender, EventArgs e) {
            FindResultsDataGridView.AllowUserToResizeColumns = !LockColumnsWidthToolStripMenuItem.Checked;
        }
    }
}
