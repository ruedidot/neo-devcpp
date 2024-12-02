using DevCpp.Release;
using System;
using System.ComponentModel;
using System.Text;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
    public partial class NewMenuResourceDialog : Form {
        private int mCounterId = 100;

        internal abstract class BaseItem {
            internal protected string mId = string.Empty;
            internal protected string mCaption = string.Empty;

            [BrowsableAttribute(true)]
            [CategoryAttribute("General")]
            [DescriptionAttribute("The name of the menu item")]
            public string Caption {
                get {
                    return mCaption;
                }
                set {
                    mCaption = value;
                }
            }
        }

        internal class PopupItem : BaseItem {
            public override string ToString() {
                return string.IsNullOrEmpty(mCaption) ? "POPUP" : string.Format("POPUP \"{0}\"", mCaption);
            }
        }

        internal class MenuItem : BaseItem {
            internal protected bool mIsSeparator = false;

            [BrowsableAttribute(true)]
            [CategoryAttribute("General")]
            [DescriptionAttribute("Unique string or a unique 16-bit unsigned integer value")]
            public string Id {
                get {
                    return mId;
                }
                set {
                    mId = value;
                }
            }

            [BrowsableAttribute(true)]
            [CategoryAttribute("General")]
            [DescriptionAttribute("An inactive menu item that serves as a dividing bar between two active menu items")]
            public bool IsSeparator {
                get {
                    return mIsSeparator;
                }
                set {
                    mIsSeparator = value;
                    if (mIsSeparator) {
                        mCaption = "-";
                    }
                    else {
                        mCaption = "Menu &Item";
                    }
                }
            }

            public override string ToString() {
                return (string.IsNullOrEmpty(mId) && string.IsNullOrEmpty(mCaption) ? "MENUITEM" : 
                    (!IsSeparator) ? 
                        string.Format("MENUITEM \"{0}\", {1}", mCaption, mId)
                        :
                        string.Format("MENUITEM SEPARATOR")
                    );
            }
        }

        internal class BaseMenu {
            private string mId;

            [BrowsableAttribute(true)]
            [CategoryAttribute("General")]
            [DescriptionAttribute("Unique string or a unique 16-bit unsigned integer value")]
            public string Id {
                get {
                    return mId;
                }
                set {
                    mId = value;
                }
            }

            public override string ToString() {
                return string.IsNullOrEmpty(mId) ? "MENU" : string.Format("{0} MENU", mId);
            }
        }

        public NewMenuResourceDialog() {
            InitializeComponent();
        }

        public string FormattedResource {
            get {
                StringBuilder sb = new StringBuilder();
                Traverse(MenuPreviewTreeView.Nodes[0], sb, 0);
                return sb.ToString();
            }
        }

        private void Traverse(TreeNode parentNode, StringBuilder sb, int level) {
            string indent = level == 0 ? string.Empty : new String('\t', level);
            sb.AppendLine(string.Concat(indent, parentNode.Tag.ToString()));

            if (parentNode.Tag is BaseMenu || parentNode.Tag is PopupItem) {
                sb.AppendLine(string.Concat(indent, "{"));
            }
            foreach (TreeNode treeNode in parentNode.Nodes) {
                Traverse(treeNode, sb, level + 1);
            }
            if (parentNode.Tag is BaseMenu || parentNode.Tag is PopupItem) {
                sb.AppendLine(string.Concat(indent, "}"));
            }
        }

        private void AddMenuButtonClickEvent(object sender, EventArgs e) {
            BaseMenu baseMenu = new BaseMenu();
            baseMenu.Id = GetMenuItemId();

            TreeNode node = new TreeNode() { Text = baseMenu.ToString(), Tag = baseMenu };
            MenuPreviewTreeView.Nodes.Add(node);

            MenuPropertyGrid.SelectedObject = baseMenu;
            MenuPreviewTreeView.SelectedNode = node;

            AddMenuButton.Enabled = false;
            OKButton.Enabled = true;
            RemoveButton.Enabled = true;
        }

        private void OKButtonClickEvent(object sender, EventArgs e) {
            DialogResult = DialogResult.OK;
        }

        private void CancelButtonClickEvent(object sender, EventArgs e) {
            DialogResult = DialogResult.Cancel;
        }

        private void AddMenuItemButtonClickEvent(object sender, EventArgs e) {
            TreeNode selectedNode = MenuPreviewTreeView.SelectedNode;
            if (selectedNode.Tag is BaseMenu || selectedNode.Tag is PopupItem) {
                MenuItem menuItem = new MenuItem();
                menuItem.Caption = "Menu &Item";
                menuItem.Id = GetMenuItemId();

                TreeNode node = new TreeNode() { Text = menuItem.ToString(), Tag = menuItem };
                selectedNode.Nodes.Add(node);
                MenuPropertyGrid.SelectedObject = menuItem;
                MenuPreviewTreeView.SelectedNode = node;
            }
            else {
                return;
            }
        }

        private void MenuPreviewTreeViewNodeMouseClickEvent(object sender, TreeNodeMouseClickEventArgs e) {
            MenuPropertyGrid.SelectedObject = e.Node.Tag;
            if (e.Node.Tag is BaseMenu || e.Node.Tag is PopupItem) {
                AddPopupMenuButton.Enabled = true;
                AddMenuItemButton.Enabled = true;
            }
            else {
                AddPopupMenuButton.Enabled = false;
                AddMenuItemButton.Enabled = false;
            }
        }

        private void MenuPropertyGridPropertyValueChangedEvent(object s, PropertyValueChangedEventArgs e) {
            if (string.IsNullOrWhiteSpace(e.ChangedItem.Value.ToString())) {
                e.ChangedItem.PropertyDescriptor.SetValue(MenuPropertyGrid.SelectedObject, e.OldValue);
                MessageBox.Show("Value cannot be empty string.", BuildConfig.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            object selectedObject = MenuPropertyGrid.SelectedObject;
            MenuPreviewTreeView.SelectedNode.Tag = selectedObject;
            MenuPreviewTreeView.SelectedNode.Text = selectedObject.ToString();
        }

        private void AddPopupMenuButtonClickEvent(object sender, EventArgs e) {
            TreeNode selectedNode = MenuPreviewTreeView.SelectedNode;
            if (selectedNode.Tag is BaseMenu || selectedNode.Tag is PopupItem) {
                PopupItem popupItem = new PopupItem();
                popupItem.Caption = "Popup &Item";

                TreeNode node = new TreeNode() { Text = popupItem.ToString(), Tag = popupItem };
                selectedNode.Nodes.Add(node);
                MenuPropertyGrid.SelectedObject = popupItem;
                MenuPreviewTreeView.SelectedNode = node;
            }
            else {
                return;
            }
        }

        private void RemoveMenuEntryButtonClickEvent(object sender, EventArgs e) {
            TreeNode selectedNode = MenuPreviewTreeView.SelectedNode;
            if (selectedNode != null) {
                MenuPreviewTreeView.Nodes.Remove(selectedNode);
                if (MenuPreviewTreeView.Nodes.Count == 0) {
                    AddMenuButton.Enabled = true;
                    OKButton.Enabled = false;
                    RemoveButton.Enabled = false;
                    AddPopupMenuButton.Enabled = false;
                    AddMenuItemButton.Enabled = false;
                    MenuPropertyGrid.SelectedObject = null;
                }
            }
        }

        private void MenuPreviewTreeViewAfterSelectEvent(object sender, TreeViewEventArgs e) {
            if (e.Node == null) {
                return;
            }
            MenuPropertyGrid.SelectedObject = e.Node.Tag;
            if (e.Node.Tag is BaseMenu || e.Node.Tag is PopupItem) {
                AddPopupMenuButton.Enabled = true;
                AddMenuItemButton.Enabled = true;
            }
            else {
                AddPopupMenuButton.Enabled = false;
                AddMenuItemButton.Enabled = false;
            }
        }

        private string GetMenuItemId() {
            return mCounterId++.ToString();
        }
    }
}
