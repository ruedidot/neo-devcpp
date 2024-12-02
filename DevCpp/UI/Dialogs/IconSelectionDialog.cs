using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
    public partial class IconSelectionDialog : Form {
        private Icon mIcon;
        private List<Icon> mIconList = new List<Icon>();

        public IconSelectionDialog() {
            InitializeComponent();
            LoadIcons();
        }

        public Icon SelectedIcon {
            get {
                return mIcon;
            }
        }

        private void CancelButtonClickEvent(object sender, EventArgs e) {
            DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void SelectButtonClickEvent(object sender, EventArgs e) {
            if (IconListView.SelectedIndices.Count > 0) {
                int index = IconListView.SelectedIndices[0];
                mIcon = mIconList[index];
                //_filename = (string)IconListView.Items[index].Tag;
                DialogResult = System.Windows.Forms.DialogResult.OK;
            }
        }

        private void LoadIcons() {
            var resources = DevCpp.Properties.IconLibrary.ResourceManager.GetResourceSet(CultureInfo.InvariantCulture, true, true).Cast<DictionaryEntry>()
                       .Where(x => x.Value.GetType() == typeof(Icon))
                       .Select(x => new { Name = x.Key.ToString(), Image = x.Value })
                       .ToList();

            int index = 0;
            IconList.ImageSize = new Size(32, 32);
            foreach (var resource in resources) {
                mIconList.Add((Icon)resource.Image);
                IconList.Images.Add((Icon)resource.Image);

                IconListView.Items.Add(new ListViewItem(resource.Name, index++) {
                    Tag = resource.Image
                });
            }
        }
    }
}
