using DevCpp.Build.Entities;
using DevCpp.Project.Entities;
using DevCpp.UI.Views.Bottom;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace DevCpp.UI.Views {

    public partial class MessageListView : DevCppViewBase {

        private Icon mErrorIcon;
        private Icon mWarningIcon;
        private BindingSource mBindingSource;
        private BindingList<BuildMessage> mMessagesCollection = new BindingList<BuildMessage>();

        private bool showErrors;
        private bool showWarnings;

        public MessageListView(string viewName) : base(viewName) {

            InitializeComponent();
            Dock = System.Windows.Forms.DockStyle.Fill;
            Name = "Message List";
            MessagesDataGridView.AutoGenerateColumns = false;
            MessagesDataGridView.AllowUserToResizeColumns = true;

            TypeColumn.DataPropertyName = "Type";
            MessagesDataGridView.Columns["TypeIconColumn"].Resizable = DataGridViewTriState.False;
            MessageColumn.DataPropertyName = "Message";
            FilenameColumn.DataPropertyName = "Filename";
            LineColumn.DataPropertyName = "Line";
            ColColumn.DataPropertyName = "Column";

            // add system icons using native Win32 API
            var sii = new Win32.NativeWin32.SHSTOCKICONINFO();
            sii.cbSize = (UInt32)Marshal.SizeOf(typeof(Win32.NativeWin32.SHSTOCKICONINFO));

            Win32.NativeWin32.SHGetStockIconInfo(Win32.NativeWin32.SHSTOCKICONID.SIID_ERROR, Win32.NativeWin32.SHGSI.SHGSI_ICON | Win32.NativeWin32.SHGSI.SHGSI_SMALLICON, ref sii);
            ErrorToolStripButton.Image = Icon.FromHandle(sii.hIcon).ToBitmap();
            mErrorIcon = Icon.FromHandle(sii.hIcon);

            Win32.NativeWin32.SHGetStockIconInfo(Win32.NativeWin32.SHSTOCKICONID.SIID_WARNING, Win32.NativeWin32.SHGSI.SHGSI_ICON | Win32.NativeWin32.SHGSI.SHGSI_SMALLICON, ref sii);
            WarningToolStripButton.Image = Icon.FromHandle(sii.hIcon).ToBitmap();
            mWarningIcon = Icon.FromHandle(sii.hIcon);

            MessagesDataGridView.CellFormatting += delegate (object sender, DataGridViewCellFormattingEventArgs e) {
                if (MessagesDataGridView.Columns[e.ColumnIndex].Name.Equals("TypeIconColumn")) {
                    object obj = MessagesDataGridView[0, e.RowIndex].Value;
                    if (obj == null) {
                        e.Value = null;
                        return;
                    }
                    BuildMessageTypeEnum messageType = (BuildMessageTypeEnum)Enum.Parse(typeof(BuildMessageTypeEnum), obj.ToString());
                    switch (messageType) {
                        case BuildMessageTypeEnum.Error:
                            e.Value = mErrorIcon.ToBitmap();
                            break;
                        case BuildMessageTypeEnum.Warning:
                            e.Value = mWarningIcon.ToBitmap();
                            break;
                        default:
                            e.Value = null;
                            break;
                    }
                }
            };

            mBindingSource = new BindingSource();

            showErrors = ErrorToolStripButton.Checked;
            showWarnings = WarningToolStripButton.Checked;

            mBindingSource.DataSource = mMessagesCollection
                        .Where(
                        (m => (m.Type == BuildMessageTypeEnum.Error && showErrors == true) || (m.Type == BuildMessageTypeEnum.Warning && showWarnings == true))
                        ).ToList();

            MessagesDataGridView.DataSource = mBindingSource;
        }

        public event EventHandler<UnitArgs> ViewItemClick = delegate { };
        public event EventHandler<UnitArgs> ViewItemDoubleClick = delegate { };

        public void AppendMessage(BuildMessage message) {
            mMessagesCollection.Add(message);
            mBindingSource.DataSource = mMessagesCollection
                .Where(
                    (m => (m.Type == BuildMessageTypeEnum.Error && showErrors == true) || (m.Type == BuildMessageTypeEnum.Warning && showWarnings == true))
                ).ToList();
            MessagesDataGridView.DataSource = mBindingSource;
            mBindingSource.ResetBindings(false);
        }

        public override void OnActivate() {
            MessagesDataGridView.DataSource = null;
            mMessagesCollection.Clear();
            mBindingSource.ResetBindings(false);
            var filter = mBindingSource.DataSource = mMessagesCollection
                        .Where(
                            (m => (m.Type == BuildMessageTypeEnum.Error && showErrors == true) || (m.Type == BuildMessageTypeEnum.Warning && showWarnings == true))
                        ).ToList();
            MessagesDataGridView.DataSource = filter;
        }

        private void ClearAllMenuClickEvent(object sender, EventArgs e) {
            OnActivate();
        }

        private void CopyMenuClickEvent(object sender, EventArgs e) {
            if (MessagesDataGridView.RowCount == 0) {
                return;
            }
            int rowIndex = MessagesDataGridView.CurrentRow.Index;
            if (mBindingSource.Count > 0 && rowIndex >= 0) {
                BuildMessage buildMessage = (BuildMessage)mBindingSource[rowIndex];

                if (string.IsNullOrEmpty(buildMessage.Filename) || buildMessage.Line == -1) {
                    return;
                }
                Clipboard.SetText(buildMessage.ToString());
            }
        }

        private void MessagesDataGridViewCellDoubleClickEvent(object sender, DataGridViewCellEventArgs e) {
            BuildMessage buildMessage = (BuildMessage)mBindingSource.Current;

            if (string.IsNullOrEmpty(buildMessage.Filename) || buildMessage.Line == -1) {
                return;
            }
            ViewItemDoubleClick?.Invoke(this, new UnitArgs(buildMessage.Filename, buildMessage.Line, -1, -1, MarkerTypeEnum.Error));
        }

        private void ErrorToolStripButtonClickEvent(object sender, EventArgs e) {
            showErrors = ErrorToolStripButton.Checked;
            mBindingSource.DataSource = mMessagesCollection
                        .Where(
                            (m => (m.Type == BuildMessageTypeEnum.Error && showErrors == true) || (m.Type == BuildMessageTypeEnum.Warning && showWarnings == true))
                        ).ToList();
            MessagesDataGridView.DataSource = mBindingSource;
        }

        private void WarningToolStripButtonClickEvent(object sender, EventArgs e) {
            showWarnings = WarningToolStripButton.Checked;
            mBindingSource.DataSource = mMessagesCollection
                        .Where(
                            (m => (m.Type == BuildMessageTypeEnum.Error && showErrors == true) || (m.Type == BuildMessageTypeEnum.Warning && showWarnings == true))
                        ).ToList();
            MessagesDataGridView.DataSource = mBindingSource;
        }

        private void OpenToolStripMenuItemClickEvent(object sender, EventArgs e) {
            MessagesDataGridViewCellDoubleClickEvent(this, null);
        }

        private void FileToolStripMenuItemClickEvent(object sender, EventArgs e) {
            MessagesDataGridView.Columns[3].Visible = FileToolStripMenuItem.Checked;
        }

        private void LineToolStripMenuItemClickEvent(object sender, EventArgs e) {
            MessagesDataGridView.Columns[4].Visible = LineToolStripMenuItem.Checked;
        }

        private void ColumnToolStripMenuItemClickEvent(object sender, EventArgs e) {
            MessagesDataGridView.Columns[5].Visible = ColumnToolStripMenuItem.Checked;
        }
    }
}
