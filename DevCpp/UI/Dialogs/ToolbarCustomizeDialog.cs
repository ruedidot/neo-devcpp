using DevCpp.Configuration;
using DevCpp.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
	public partial class ToolbarCustomizeDialog : Form {

		private ToolbarCollectionHelper mToolbars;
		private Configuration.DevCpp mConfiguration;

		internal ToolbarCustomizeDialog(ToolbarCollectionHelper toolbars) {
			InitializeComponent();

			mToolbars = toolbars;
			ToolbarsCheckedListView.CheckBoxes = true;
			mConfiguration = ConfigurationSingleton.Instance.DevCpp;
			ShowToolTipsCheckBox.DataBindings.Add("Checked", mConfiguration, "Application.ShowToolbarTooltips");
			ShowShortcutKeysCheckBox.DataBindings.Add("Checked", mConfiguration, "Application.ShowToolbarShortcutKeys");

			foreach (ToolStrip toolbar in toolbars.Keys) {
				ListViewItem item = new ListViewItem(EnumHelper.GetEnumDescription((ToolbarEnum)toolbar.Tag));
				item.Tag = toolbar.Tag;
				item.Checked = toolbar.Visible;
				ToolbarsCheckedListView.Items.Add(item);
			}

			ToolbarsCheckedListView.ItemCheck += delegate (object sender, ItemCheckEventArgs e) {
				ToolStrip toolbar = GetToolbar((ToolbarEnum) ToolbarsCheckedListView.Items[e.Index].Tag);
				if (toolbar != null) {
					toolbar.Visible = e.NewValue == CheckState.Unchecked ? false : true;
				}
			};

			ShowToolTipsCheckBox.CheckedChanged += delegate (object sender, EventArgs e) {
				ToolbarHelper.ShowTooltips(mToolbars, ShowToolTipsCheckBox.Checked, ShowShortcutKeysCheckBox.Checked);
			};

			ShowShortcutKeysCheckBox.CheckedChanged += delegate (object sender, EventArgs e) {
				ToolbarHelper.ShowTooltips(mToolbars, ShowToolTipsCheckBox.Checked, ShowShortcutKeysCheckBox.Checked);
			};
		}

		private ToolStrip GetToolbar(ToolbarEnum toolbar) {
			foreach (ToolStrip toolStrip in mToolbars.Keys) {
				if (((ToolbarEnum) toolStrip.Tag) == toolbar) {
					return toolStrip;
				}
			}
			return null;
		}

		private void ResetButtonClickEvent(object sender, EventArgs e) {
			foreach (ListViewItem item in ToolbarsCheckedListView.Items) {
				item.Checked = true;
			}

			ToolStrip toolbar = GetToolbar((ToolbarEnum)ToolbarsCheckedListView.Items[0].Tag);
			ToolStripPanel toolStripPanel = (ToolStripPanel)toolbar.Parent;
			toolStripPanel.Controls.Clear();

			for (int i = ToolbarsCheckedListView.Items.Count - 1; i >= 0; i--) {
				ToolStrip toolStrip = GetToolbar((ToolbarEnum)ToolbarsCheckedListView.Items[i].Tag);
				toolStripPanel.Join(toolStrip, 0);
			}
		}

		private void ToolbarCustomizeDialogFormClosingEvent(object sender, FormClosingEventArgs e) {
			ConfigurationSingleton.Instance.DevCpp = mConfiguration;
			ConfigurationSingleton.Instance.Save();
		}
	}
}
