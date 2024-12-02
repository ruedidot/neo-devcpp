using DevCpp.Project.Entities;
using System;
using System.IO;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
    public partial class RemoveFromProjectDialog : Form {
        private UnitCollection mUnits;

        public RemoveFromProjectDialog() {
            InitializeComponent();
            UnitsDataGridView.AutoGenerateColumns = false;
            UnitsDataGridView.AllowUserToResizeColumns = true;
        }

        public UnitCollection Units {
            set {
                mUnits = value;
            }
        }

        public Unit[] SelectedUnits {
            get {
                Unit[] units = new Unit[UnitsDataGridView.SelectedRows.Count];
                int i = 0;
                foreach (DataGridViewRow row in UnitsDataGridView.SelectedRows) {
                    units[i] = (Unit) row.Tag;
                    i++;
                }
                return units;
            }
        }

        private void OKButtonClickEvent(object sender, EventArgs e) {
            DialogResult = System.Windows.Forms.DialogResult.OK;
            Close();
        }

        private void CancelButtonClickEvent(object sender, EventArgs e) {
            DialogResult = System.Windows.Forms.DialogResult.Cancel;
            Close();
        }

        private void RemoveFromProjectDialogShownEvent(object sender, EventArgs e) {
            foreach (Unit unit in mUnits) {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(UnitsDataGridView);
                row.Cells[0].Value = unit.Filename;
                row.Cells[1].Value = string.IsNullOrEmpty(unit.FullPath) ? "" : Path.GetDirectoryName(unit.FullPath);
                row.Tag = unit;
                UnitsDataGridView.Rows.Add(row);
            }
            UnitsDataGridView.ClearSelection();
        }
    }
}
