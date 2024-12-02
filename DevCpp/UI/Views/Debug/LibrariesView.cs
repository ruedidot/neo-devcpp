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
	public partial class LibrariesView : DevCppViewBase {

		private BindingSource mBindingSource;
		private BindingList<Library> mLibrariesCollection = new BindingList<Library>();

        public event EventHandler<UnitArgs> ViewItemDoubleClick;
		public event EventHandler<UnitArgs> ViewItemClick;

		private DebugSessionLibraryLoaded mLibraryLoadedEventHandler;

		public LibrariesView(string viewName) : base(viewName) {

			InitializeComponent();
			Name = "Libraries";
			Dock = DockStyle.Fill;

			LibraryDataGridView.AutoGenerateColumns = false;
			LibraryDataGridView.AllowUserToResizeColumns = true;

			mBindingSource = new BindingSource();

			LibraryDataGridView.Columns["LibraryIconColumn"].Resizable = DataGridViewTriState.False;
			mBindingSource.DataSource = mLibrariesCollection;
			LibraryDataGridView.DataSource = mBindingSource;

			LibraryDataGridView.Columns["LibraryIconColumn"].DefaultCellStyle.NullValue = null;

			NameColumn.DataPropertyName = "TargetName";
			PathColumn.DataPropertyName = "TargetName";
			SymbolsLoadedColumn.DataPropertyName = "SymbolsLoaded";

			LibraryDataGridView.CellFormatting += delegate (object sender, DataGridViewCellFormattingEventArgs e) {
				Library library = (Library)LibraryDataGridView.Rows[e.RowIndex].DataBoundItem;

				if (LibraryDataGridView.Columns[e.ColumnIndex].Name.Equals("LibraryIconColumn")) {
					e.Value = ImageList.Images[0];
				}

				if (LibraryDataGridView.Columns[e.ColumnIndex].Name.Equals("NameColumn")) {
					e.Value = Path.GetFileName(library.TargetName);
				}

				if (LibraryDataGridView.Columns[e.ColumnIndex].Name.Equals("SymbolsLoadedColumn")) {
					e.Value = library.SymbolsLoaded ? "Yes" : "No";
				}
			};
        }

        public override void OnDeactivate() {
            base.OnDeactivate();
            DebugSession.Instance.LibraryLoaded -= mLibraryLoadedEventHandler;

            mLibrariesCollection.Clear();
            LibraryDataGridView.Rows.Clear();
        }

        public override void OnActivate() {
            base.OnActivate();

			mLibraryLoadedEventHandler = delegate (DebugSessionLibraryLoadedEventArgs e) {
            
                Invoke((MethodInvoker)(() => {
                    // TODO: begin update?
                    mLibrariesCollection.Add(e.Library);
                }));
            };
            DebugSession.Instance.LibraryLoaded += mLibraryLoadedEventHandler;
        }
	}
}
