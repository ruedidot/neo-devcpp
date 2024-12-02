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
using DevCpp.Debugger.Entities;
using DevCpp.Project.Entities;
using DevCpp.Debugger;
using static DevCpp.Debugger.DebugSession;
using System.IO;

namespace DevCpp.UI.Views {
    public partial class CallStackView : DevCppViewBase {

        private class FrameEntry {

            public FrameEntry(Frame frame, bool enabled) {
                mFrame = frame;
                mEnabled = enabled;
            }

            public Frame Frame {
                get {
                    return mFrame;
                }
            }
            private Frame mFrame;

            public bool Enabled {
                get {
                    return mEnabled;
                }
            }
            private bool mEnabled;
        }

        private BindingSource mBindingSource;
        private BindingList<FrameEntry> mFramesCollection = new BindingList<FrameEntry>();

        public event EventHandler<UnitArgs> ViewItemDoubleClick;
        public event EventHandler<UnitArgs> ViewItemClick;

        public CallStackView(string viewName) : base(viewName) {

            InitializeComponent();
            Name = "CallStack";
            Dock = DockStyle.Fill;

            CallStackDataGridView.AutoGenerateColumns = false;
            CallStackDataGridView.AllowUserToResizeColumns = true;
            CallStackDataGridView.ColumnHeadersDefaultCellStyle.SelectionBackColor = SystemColors.Control;

            mBindingSource = new BindingSource();

            CallStackDataGridView.Columns["CurrentLineIconColumn"].Resizable = DataGridViewTriState.False;
            mBindingSource.DataSource = mFramesCollection;
            CallStackDataGridView.DataSource = mBindingSource;

            CallStackDataGridView.Columns["CurrentLineIconColumn"].DefaultCellStyle.NullValue = null;

            CallStackDataGridView.CellFormatting += delegate (object sender, DataGridViewCellFormattingEventArgs e) {
                FrameEntry frame = (FrameEntry)CallStackDataGridView.Rows[e.RowIndex].DataBoundItem;

                if (CallStackDataGridView.Columns[e.ColumnIndex].Name.Equals("CurrentLineIconColumn")) {

                    switch (frame.Frame.Level) {
                        case 0:
                            e.Value = Properties.Resources.activebreakpoint;
                            break;
                        default:
                            if (Convert.ToBoolean(CallStackDataGridView.Rows[e.RowIndex].Cells["ActiveColumn"].Value) == true) {
                                e.Value = Properties.Resources.backtrace;
                            }
                            else {
                                e.Value = null;
                            }
                            break;
                    }
                }

                if (CallStackDataGridView.Columns[e.ColumnIndex].Name.Equals("FunctionColumn")) {
                    StringBuilder sb = new StringBuilder();
                    if (ShowFilenameToolStripMenuItem.Checked) {
                        sb.Append("[" + frame.Frame.File + "]:");
                    }
                    sb.Append(frame.Frame.Function);
                    if (ShowLineNumbersToolStripMenuItem.Checked && frame.Frame.Line > 0) {
                        sb.Append(" (line " + frame.Frame.Line + ")");
                    }
                    e.Value = UppercaseModeToolStripMenuItem.Checked ? sb.ToString().ToUpperInvariant() : sb.ToString();
                }

                if (CallStackDataGridView.Columns[e.ColumnIndex].Name.Equals("AddressColumn")) {
                    e.Value = UppercaseModeToolStripMenuItem.Checked ? frame.Frame.Address.ToUpperInvariant() : frame.Frame.Address;
                }

                if (frame.Enabled && frame.Frame.Line > 0) {
                    CallStackDataGridView.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
                }
                else {
                    CallStackDataGridView.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Gray;
                }
            };

            CallStackDataGridView.LostFocus += CallStackDataGridViewLostFocusEvent;
            CallStackDataGridView.GotFocus += CallStackDataGridViewGotFocusEvent;
        }

        public override void OnActivate() {
            base.OnActivate();

            DebugSession.Instance.BackstackChanged += delegate (DebugSessionBackstackEventArgs e) {
                Invoke((MethodInvoker)(() => {
                    mFramesCollection.Clear();
                    foreach (var frame in e.Frames) {
                        // do a quick check if the file in this frame really exists on disk
                        if (File.Exists(frame.Fullname)) {
                            mFramesCollection.Add(new FrameEntry(frame, true));
                        }
                        else {
                            mFramesCollection.Add(new FrameEntry(frame, false));
                        }
                    }
                }));
            };

            DebugSession.Instance.StateChanged += delegate (DebugSessionStateChangedEventArgs e) {
                Invoke((MethodInvoker)(() => {
                    if (e.State == DebugSessionStateEnum.Running || e.State == DebugSessionStateEnum.Exited) {
                        mFramesCollection.Clear();
                    }
                }));
            };
        }

        public override void OnDeactivate() {
            base.OnDeactivate();

            DebugSession.Instance.BackstackChanged -= delegate (DebugSessionBackstackEventArgs e) { };
            DebugSession.Instance.StateChanged -= delegate (DebugSessionStateChangedEventArgs e) { };
        }

        private void CallStackDataGridViewGotFocusEvent(object sender, EventArgs e) {
            CallStackDataGridView.DefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
            CallStackDataGridView.DefaultCellStyle.SelectionForeColor = SystemColors.HighlightText;
            base.OnGotFocus(e);
        }

        private void CallStackDataGridViewLostFocusEvent(object sender, EventArgs e) {
            CallStackDataGridView.DefaultCellStyle.SelectionBackColor = SystemColors.ControlLight;
            CallStackDataGridView.DefaultCellStyle.SelectionForeColor = SystemColors.ControlText;
            base.OnLostFocus(e);
        }

        private void CallStackDataGridViewDoubleClickEvent(object sender, DataGridViewCellEventArgs e) {
            FrameEntry frame = (FrameEntry)mBindingSource.Current;

            if (frame.Enabled && frame.Frame != null && frame.Frame.Line > 0) {

                foreach (DataGridViewRow row in CallStackDataGridView.Rows) {
                    row.Cells["ActiveColumn"].Value = false;
                }

                if (frame.Frame.Level != 0) {
                    CallStackDataGridView.SelectedRows[0].Cells["ActiveColumn"].Value = true;
                }
                ViewItemDoubleClick?.Invoke(this,
                    new UnitArgs(
                        frame.Frame.Fullname,
                        frame.Frame.Line,
                        -1,
                        -1,
                        frame.Frame.Level == 0 ? MarkerTypeEnum.ExecutionFrame : MarkerTypeEnum.Backtrace
                    )
                );
            }
        }

        private void GoToToolStripMenuItemClickEvent(object sender, EventArgs e) {
            CallStackDataGridViewDoubleClickEvent(this, null);
        }

        private void UppercaseModeToolStripMenuItemClickEvent(object sender, EventArgs e) {
            mBindingSource.ResetBindings(false);
        }

        private void ContextMenuStripOpeningEvent(object sender, CancelEventArgs e) {
            FrameEntry frame = (FrameEntry)mBindingSource.Current;
            if (frame.Enabled && frame.Frame != null && frame.Frame.Line > 0) {
                ContextMenuStrip.Items[0].Enabled = true;
            }
            else {
                ContextMenuStrip.Items[0].Enabled = false;
            }
        }

        private void CallStackDataGridViewMouseClickEvent(object sender, MouseEventArgs e) {
            if (e.Button == System.Windows.Forms.MouseButtons.Right) {
                ContextMenuStrip.Show(Cursor.Position.X, Cursor.Position.Y);
            }
        }

        private void CallStackDataGridViewCellMouseDownEvent(object sender, DataGridViewCellMouseEventArgs e) {
            if (e.Button == MouseButtons.Right) {
                try {
                    CallStackDataGridView.CurrentCell = CallStackDataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    CallStackDataGridView.Rows[e.RowIndex].Selected = true;
                    CallStackDataGridView.Focus();
                }
                catch (Exception) {

                }
            }
        }

        private void ShowLineNumbersToolStripMenuItemClickEvent(object sender, EventArgs e) {
            CallStackDataGridView.InvalidateColumn(2);
            CallStackDataGridView.Refresh();
        }

        private void ShowFilenameToolStripMenuItemClickEvent(object sender, EventArgs e) {
            CallStackDataGridView.InvalidateColumn(2);
            CallStackDataGridView.Refresh();
        }
    }
}
