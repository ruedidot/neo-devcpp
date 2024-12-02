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
using System.Collections.Specialized;
using System.IO;

namespace DevCpp.UI.Views {

    public partial class BreakpointsView : DevCppViewBase {

        private BindingSource mBindingSource;
        private DevProject mProject;

        public event EventHandler<UnitArgs> ViewItemDoubleClick;
        public event EventHandler<UnitArgs> ViewItemClick;

        public BreakpointsView(string viewName) : base(viewName) {

            InitializeComponent();
            Name = "Breakpoints";
            Dock = DockStyle.Fill;
            
            BreakpointsDataGridView.AutoGenerateColumns = false;
            BreakpointsDataGridView.AllowUserToResizeColumns = true;

            EnabledIconColumn.DataPropertyName = "Enabled";
            FilenameColumn.DataPropertyName = "Filename";
            LineColumn.DataPropertyName = "Line";
            PathColumn.DataPropertyName = "Path";

            mBindingSource = new BindingSource();
        }

        public DevProject Project {
            set {
                mProject = value;
                mBindingSource.Clear();
                mBindingSource.DataSource = mProject.UnitCollection
                    .SelectMany(unit => unit.Breakpoints, (Unit, Breakpoint) => new {
                        Unit,
                        Breakpoint
                    })
                    .Select(b => new {
                        Enabled = b.Breakpoint.Enabled,
                        Filename = b.Unit.Filename,
                        Line = b.Breakpoint.Line,
                        Path = Path.GetDirectoryName(b.Unit.FullPath),
                        FullPath = b.Unit.FullPath
                    }).ToList();
                BreakpointsDataGridView.DataSource = mBindingSource;
                mProject.UnitCollection.CollectionChanged += UnitCollectionCollectionChangedEvent;
                foreach (Unit unit in mProject.UnitCollection) {
                    unit.Breakpoints.CollectionChanged += delegate (object sender, NotifyCollectionChangedEventArgs e) {
                        UnitCollectionCollectionChangedEvent(sender, e);
                    };
                }
            }
        }

        private void UnitCollectionCollectionChangedEvent(object sender, NotifyCollectionChangedEventArgs e) {
            mBindingSource.DataSource = mProject.UnitCollection
                .SelectMany(unit => unit.Breakpoints, (Unit, Breakpoint) => new {
                    Unit,
                    Breakpoint
                })
                .Select(b => new {
                    Enabled = b.Breakpoint.Enabled,
                    Filename = b.Unit.Filename,
                    Line = b.Breakpoint.Line,
                    Path = Path.GetDirectoryName(b.Unit.FullPath),
                    FullPath = b.Unit.FullPath
                }).ToList();
        }

        private void LineToolStripMenuItemClickEvent(object sender, EventArgs e) {
            BreakpointsDataGridView.Columns[3].Visible = LineToolStripMenuItem.Checked;
        }

        private void PathToolStripMenuItemClickEvent(object sender, EventArgs e) {
            BreakpointsDataGridView.Columns[4].Visible = PathToolStripMenuItem.Checked;
        }

        private void BreakpointsDataGridViewDoubleClickEvent(object sender, DataGridViewCellEventArgs e) {
            object breakpoint = mBindingSource.Current;
            if (breakpoint != null) {
                var typed = Cast(breakpoint, new {
                    Enabled = true,
                    Filename = "",
                    Line = -1,
                    Path = "",
                    FullPath = ""
                });
                ViewItemDoubleClick?.Invoke(this, new UnitArgs(typed.FullPath, typed.Line, -1, -1, MarkerTypeEnum.None));
            }
        }

        private void GoToToolStripMenuItemClickEvent(object sender, EventArgs e) {
            BreakpointsDataGridViewDoubleClickEvent(this, null);
        }

        private T Cast<T>(object o, T type) {
            return (T)o;
        }

        public override void Clear() {
            base.Clear();
            foreach (Unit unit in mProject.UnitCollection) {
                unit.Breakpoints.Clear();
            }
        }

        private void DeleteToolStripMenuItemClickEvent(object sender, EventArgs e) {
            object breakpoint = mBindingSource.Current;
            if (breakpoint != null) {
                var typed = Cast(breakpoint, new {
                    Enabled = true,
                    Filename = "",
                    Line = -1,
                    Path = "",
                    FullPath = ""
                });
                Unit unit = mProject.UnitCollection.FindByFilename(typed.FullPath);
                if (unit != null) {
                    unit.Breakpoints.Remove(typed.Line);
                }
            }
        }
	}
}
