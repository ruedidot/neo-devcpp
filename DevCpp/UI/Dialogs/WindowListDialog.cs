using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevCpp.Project.Entities;

namespace DevCpp.UI.Dialogs
{
    public partial class WindowListDialog : Form
    {
        public WindowListDialog()
        {
            InitializeComponent();
        }

        public Collection<Unit> Units
        {
            set 
            {
                Collection<Unit> units = value;
                string filename = string.Empty;
                string path = string.Empty;
                foreach (Unit unit in units)
                {
                    filename = Path.GetFileName(unit.Filename);
                    path = unit.IsNew ? string.Empty : Path.GetDirectoryName(unit.FullPath);
                    string[] row = { filename, path };
                    UnitListView.Items.Add(new ListViewItem(row) { Tag = unit });
                }
            }
        }

        public Unit SelectedUnit
        {
            get
            {
                if (UnitListView.SelectedItems.Count > 0)
                {
                    return (Unit)UnitListView.SelectedItems[0].Tag;
                }
                return null;
            }
        }

        private void OKButtonClickEvent(object sender, EventArgs e)
        {
            DialogResult = System.Windows.Forms.DialogResult.OK;
            Close();
        }

        private void UnitListBoxDoubleClickEvent(object sender, EventArgs e)
        {
            if (UnitListView.Items.Count == 0)
            {
                return;
            }
            OKButtonClickEvent(sender, null);
        }

        private void UnitListViewSizeChangedEvent(object sender, EventArgs e)
        {
            UnitListView.Columns[1].Width = -2;
        }
    }
}
