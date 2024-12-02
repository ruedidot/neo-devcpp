using DevCpp.Project.Entities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace DevCpp.UI.Views.Left {
    public partial class ProjectView : DevCppViewBase {

        private DevProject mProject;
        private TreeNode mRoot;
        private bool mViewType = true;
        private bool mShowEmptyFolders = true;
        private Unit lastSelectedUnit;

        public delegate void NodeClickHandler(object sender, TreeNodeMouseClickEventArgs e);
        public event NodeClickHandler NodeClick;

        public delegate void NodeDoubleClickHandler(object sender, TreeNodeMouseClickEventArgs e);
        public event NodeDoubleClickHandler NodeDoubleClick;

        public delegate void NodeMoveHandler(object sender, TreeNodeMoveEventArgs e);
        public event NodeMoveHandler NodeMove;

        private class ProjectViewSorter : IComparer {
            public int Compare(object x, object y) {
                TreeNode a = x as TreeNode;
                TreeNode b = y as TreeNode;

                if (a.Tag == null || b.Tag == null) {
                    return string.Compare(a.Text, b.Text);
                }

                if (typeof(Unit) == a.Tag.GetType() &&
                    typeof(Folder) == b.Tag.GetType()) {
                    return 1;
                }
                if (typeof(Folder) == a.Tag.GetType() &&
                    typeof(Unit) == b.Tag.GetType()) {
                    return -1;
                }
                if (typeof(Unit) == a.Tag.GetType() &&
                    typeof(Unit) == b.Tag.GetType()) {
                    return string.Compare(a.Text, b.Text);
                }
                if (typeof(Folder) == a.Tag.GetType() &&
                    typeof(Folder) == b.Tag.GetType()) {
                    return string.Compare(a.Text, b.Text);
                }
                return 0;
            }
        }

        public ProjectView(string viewName) : base(viewName) {

            Dock = DockStyle.Fill;
            InitializeComponent();
            Name = "Project";

            ProjectTreeView.MouseMove += TreeViewNodeMouseHoverEvent;
            ProjectTreeView.MouseDown += TreeViewMouseDownEvent;
            ProjectTreeView.NodeMouseClick += TreeViewNodeMouseClickEvent;
            ProjectTreeView.NodeMouseDoubleClick += TreeViewNodeMouseDoubleClickEvent;

            ProjectTreeView.TreeViewNodeSorter = new ProjectViewSorter();
            ProjectTreeView.Sorted = true;

            ShowEmptyFoldersToolStripButton.Enabled = mShowEmptyFolders;
            ShowEmptyFoldersToolStripButton.Checked = mShowEmptyFolders;
        }

        private void TreeViewNodeMouseDoubleClickEvent(object sender, TreeNodeMouseClickEventArgs e) {
            if (NodeDoubleClick != null) {
                NodeDoubleClick(sender, e);
            }
        }

        private void TreeViewNodeMouseClickEvent(object sender, TreeNodeMouseClickEventArgs e) {
            if (NodeClick != null) {
                this.BeginInvoke(new NodeClickHandler(NodeClick), sender, e);
            }
        }

        private void TreeViewMouseDownEvent(object sender, MouseEventArgs e) {
            ProjectTreeView.SelectedNode = ProjectTreeView.GetNodeAt(e.X, e.Y);
        }

        private void TreeViewNodeMouseHoverEvent(object sender, MouseEventArgs e) {
            //TreeNode node = ProjectTreeView.GetNodeAt(e.X, e.Y);
            //if (node == null) {
            //    ProjectTreeView.Cursor = Cursors.Default;
            //}
            //else {
            //    ProjectTreeView.Cursor = Cursors.Hand;
            //}
        }

        public void RefreshNodes() {
            ProjectTreeView.BeginUpdate();
            ProjectTreeView.Nodes.Clear();
            if (mProject == null) {
                return;
            }

            ProjectTreeView.ImageList = ImageList;
            ProjectTreeView.ItemHeight = 18;
            ProjectTreeView.PathSeparator = @"\";

            DirectoryInfo rootDirectory = new DirectoryInfo(mProject.BaseDir);
            mRoot = new TreeNode(mProject.ProjectName) { Name = Path.GetFileName(mProject.BaseDir), Tag = mProject, ImageIndex = 0, ContextMenuStrip = this.ContextMenuStrip };

            ProjectTreeView.Nodes.Add(mRoot);

            if (mViewType) {
                int sources = mProject.UnitCollection.CountByType(UnitTypeEnum.CSource);
                sources += mProject.UnitCollection.CountByType(UnitTypeEnum.CppSource);
                int headers = mProject.UnitCollection.CountByType(UnitTypeEnum.Header);
                int resources = mProject.UnitCollection.CountByType(UnitTypeEnum.Resource);
                int others = mProject.UnitCollection.CountByType(UnitTypeEnum.Other);

                if (sources > 0 || mShowEmptyFolders) {
                    AddFolder(new Folder("Sources"));
                }
                if (headers > 0 || mShowEmptyFolders) {
                    AddFolder(new Folder("Headers"));
                }
                if (resources > 0 || mShowEmptyFolders) {
                    AddFolder(new Folder("Resources"));
                }
                if (others > 0 || mShowEmptyFolders) {
                    AddFolder(new Folder("Others"));
                }

                List<Unit> tu = new List<Unit>();
                foreach (Unit unit in mProject.UnitCollection) {
                    // check if the file really exists on file system
                    if (!File.Exists(unit.FullPath)) {
                        tu.Add(unit); // add for future removal
                        continue;
                    }

                    string folder = GetFolderPath(unit);
                    TreeNode[] collection = ProjectTreeView.Nodes.Find(folder, true);
                    if (collection != null && collection.Length > 0) {
                        TreeNode refs = collection[0];
                        refs.Nodes.Add(new TreeNode(unit.Filename) {
                            Name = unit.Filename,
                            ImageIndex = 2,
                            SelectedImageIndex = 2,
                            ContextMenuStrip = this.ContextMenuStrip,
                            Tag = unit
                        });
                    }
                }

                foreach (Unit u in tu) {
                    mProject.UnitCollection.Remove(u);
                }
            }
            else {
                // virtual folders... no need to verify the file system
                foreach (Folder folder in mProject.FolderCollection) {
                    AddFolder(folder);
                }

                List<Unit> unitsForRemoval = new List<Unit>();
                foreach (Unit unit in mProject.UnitCollection) {
                    // check if the file really exists on file system
                    if (!File.Exists(unit.FullPath)) {
                        unitsForRemoval.Add(unit); // add for future removal
                        continue;
                    }

                    // check if the file is inside an existing virtual folder; if it is but the virtual folder does not exist, place it under root
                    if (unit.Folder != null) {
                        if (!mProject.FolderCollection.Contains(unit.Folder)) {
                            unit.Folder = null;
                        }
                    }

                    TreeNode newNode = new TreeNode(unit.Filename) {
                        Name = unit.Filename,
                        ImageIndex = 2,
                        SelectedImageIndex = 2,
                        ContextMenuStrip = this.ContextMenuStrip,
                        Tag = unit
                    };
                    string folder = GetFolderPath(unit);
                    if (folder == null) {
                        ProjectTreeView.Nodes[0].Nodes.Add(newNode);
                    }
                    else {
                        TreeNode[] collection = ProjectTreeView.Nodes[0].Nodes.Find(folder, true);
                        if (collection != null && collection.Length > 0) {
                            TreeNode refs = collection[0];
                            refs.Nodes.Add(newNode);
                        }
                    }
                }

                foreach (Unit u in unitsForRemoval) {
                    mProject.UnitCollection.Remove(u);
                }
            }
            ProjectTreeView.EndUpdate();
            ProjectTreeView.Nodes[0].ExpandAll();
        }

        private void AddFolder(Folder folder) {
            TreeNode last = null;
            string p = string.Empty;
            string fullname = folder.Name;
            string[] folders = fullname.Split(new char[] { '\\' });

            if (folders != null && folders.Length > 0) {
                foreach (string path in folders) {
                    if (string.IsNullOrWhiteSpace(p)) {
                        p += path;
                    }
                    else {
                        p += @"\" + path;
                    }

                    // we start looking from level[0] onwards (root excluded)
                    TreeNode[] collection = ProjectTreeView.Nodes[0].Nodes.Find(p, true);

                    if (collection == null || collection.Length == 0) {
                        if (last == null) {
                            TreeNode node = new TreeNode() {
                                Name = p,
                                Text = path,
                                ContextMenuStrip = this.ContextMenuStrip,
                                Tag = folder,
                                ImageIndex = 1,
                                SelectedImageIndex = 1
                            };

                            mRoot.Nodes.Insert(0, node);
                            last = node;
                        }
                        else {
                            TreeNode node = new TreeNode() {
                                Name = p,
                                Text = path,
                                ContextMenuStrip = this.ContextMenuStrip,
                                Tag = folder,
                                ImageIndex = 1,
                                SelectedImageIndex = 1
                            };

                            last.Nodes.Insert(0, node);
                            last = node;
                        }
                    }
                    else {
                        last = collection[0];
                    }
                }
                ProjectTreeView.SelectedNode = last;
            }
        }

        void FolderCollectionChangedEvent(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) {
            switch (e.Action) {
                case System.Collections.Specialized.NotifyCollectionChangedAction.Add:
                    AddFolder(e.NewItems);
                    break;
                case System.Collections.Specialized.NotifyCollectionChangedAction.Replace:
                    ReplaceFolder(e.OldItems, e.NewItems);
                    break;
                case System.Collections.Specialized.NotifyCollectionChangedAction.Remove:
                    RemoveFolder(e.OldItems);
                    break;
            }
        }

        void UnitCollectionChangedEvent(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) {
            switch (e.Action) {
                case System.Collections.Specialized.NotifyCollectionChangedAction.Add:
                    AddUnit(e.NewItems);
                    break;
                case System.Collections.Specialized.NotifyCollectionChangedAction.Replace:
                    ReplaceUnit(e.OldItems, e.NewItems);
                    break;
                case System.Collections.Specialized.NotifyCollectionChangedAction.Move:
                    MoveUnit(e.OldItems, e.NewItems);
                    break;
                case System.Collections.Specialized.NotifyCollectionChangedAction.Remove:
                    RemoveUnit(e.OldItems);
                    break;
            }
        }

        private void AddUnit(IList units) {
            ProjectTreeView.BeginUpdate();
            
            foreach (Unit unit in units) {
                string folder = GetFolderPath(unit);

                TreeNode newNode = new TreeNode(unit.Filename) {
                    Name = unit.Filename,
                    ImageIndex = 2,
                    SelectedImageIndex = 2,
                    ContextMenuStrip = this.ContextMenuStrip,
                    Tag = unit
                };

                if (folder == null) { // if folder = null then add unit to root
                    ProjectTreeView.Nodes[0].Nodes.Add(newNode);
                    ProjectTreeView.SelectedNode = newNode;
                    ProjectTreeView.Nodes[0].Expand();
                }
                else {
                    TreeNode[] collection = ProjectTreeView.Nodes[0].Nodes.Find(folder, true);
                    if (collection != null && collection.Length > 0) {
                        TreeNode refs = collection[0];
                        int i = refs.Nodes.Add(newNode);
                        ProjectTreeView.SelectedNode = refs;
                        refs.Expand();
                    }
                }
            }

            ProjectTreeView.EndUpdate();
        }

        private void MoveUnit(IList oldUnits, IList targetFolders) {
            ProjectTreeView.BeginUpdate();
            foreach (Unit unit in oldUnits) {
                Unit oldUnit = (Unit)oldUnits[0];
                TreeNode[] nodeCollection = ProjectTreeView.Nodes.Find(oldUnit.Filename, true);
                if (nodeCollection != null && nodeCollection.Length > 0) {
                    TreeNode node = nodeCollection[0];
                    //node.Tag = 
                }
            }
            ProjectTreeView.EndUpdate();
        }

        private void RemoveUnit(IList units) {
            ProjectTreeView.BeginUpdate();

            foreach (Unit unit in units) {
                TreeNode[] collection = ProjectTreeView.Nodes.Find(unit.Filename, true);
                if (collection != null && collection.Length > 0) {
                    for (int i = 0; i < collection.Length; i++) {
                        Unit selectedUnit = (Unit)collection[i].Tag;
                        if (selectedUnit.Equals(unit)) {
                            TreeNode refs = collection[i];
                            ProjectTreeView.Nodes.Remove(refs);
                        }
                    }
                }
            }

            ProjectTreeView.Invalidate();
            ProjectTreeView.EndUpdate();
        }

        private void ReplaceUnit(IList oldUnits, IList newUnits) {
            ProjectTreeView.BeginUpdate();

            foreach (Unit oldUnit in oldUnits) {
                Unit newUnit = (Unit)newUnits[0]; // we consider just one single new unit
                TreeNode[] oldCollection = ProjectTreeView.Nodes.Find(oldUnit.Filename, true);
                if (oldCollection != null && oldCollection.Length > 0) {
                    for (int i = 0; i < oldCollection.Length; i++) {
                        Unit selectedUnit = (Unit)oldCollection[i].Tag;
                        if (!selectedUnit.Equals(oldUnit)) {
                            continue;
                        }
                        TreeNode parent = oldCollection[i].Parent;
                        int index = oldCollection[i].Index;

                        TreeNode newNode = new TreeNode(newUnit.Filename) {
                            Name = newUnit.Filename,
                            ImageIndex = 2,
                            SelectedImageIndex = 2,
                            ContextMenuStrip = this.ContextMenuStrip,
                            Tag = newUnit
                        };

                        // remove from old parent
                        parent.Nodes.RemoveAt(index);

                        // user has changed file extension? if so, we need to find the new location to insert
                        string oldExtension = Path.GetExtension(oldUnit.Filename);
                        string newExtension = Path.GetExtension(newUnit.Filename);
                        if (oldExtension.Equals(newExtension) && (oldUnit.Folder != null && newUnit.Folder != null) && oldUnit.Folder.Name.Equals(newUnit.Folder.Name)) {
                            // no change, just insert back
                            parent.Nodes.Insert(index, newNode);
                        }
                        else {
                            // check if we need to change folder due to extension rename
                            string folder = GetFolderPath(newUnit);
                            if (folder == null) {
                                ProjectTreeView.Nodes[0].Nodes.Add(newNode);
                                ProjectTreeView.SelectedNode = newNode;
                                ProjectTreeView.Nodes[0].Expand();
                            }
                            else {
                                TreeNode[] newCollection = ProjectTreeView.Nodes[0].Nodes.Find(folder, true);
                                if (newCollection != null && newCollection.Length > 0) {
                                    TreeNode refs = newCollection[0];
                                    int j = refs.Nodes.Add(newNode); // variable 'i'; need to check result
                                    ProjectTreeView.SelectedNode = refs;
                                    refs.Expand();
                                }
                            }
                        }
                    }
                }
            }

            ProjectTreeView.EndUpdate();
        }

        private void ReplaceFolder(IList oldFolders, IList newFolders) {
            ProjectTreeView.BeginUpdate();
            for (int i = 0; i < oldFolders.Count; i++) {
                Folder oldFolder = (Folder)oldFolders[i];
                Folder newFolder = (Folder)newFolders[i];
                TreeNode[] oldCollection = ProjectTreeView.Nodes.Find(oldFolder.Name, true);
                if (oldCollection != null && oldCollection.Length > 0) {
                    TreeNode node = oldCollection[0];
                    node.Text = newFolder.DisplayName;
                    node.Name = newFolder.Name;
                    node.Tag = newFolder;
                }
            }
            ProjectTreeView.EndUpdate();
        }

        private string GetFolderPath(Unit unit) {
            string folder = "";
            if (mViewType) {
                switch (unit.Type) {
                    case UnitTypeEnum.CppSource:
                    case UnitTypeEnum.CSource:
                        folder = Path.GetFileName(unit.BaseFolder + @"\Sources");
                        break;
                    case UnitTypeEnum.Header:
                        folder = Path.GetFileName(unit.BaseFolder + @"\Headers");
                        break;
                    case UnitTypeEnum.Resource:
                        folder = Path.GetFileName(unit.BaseFolder + @"\Resources");
                        break;
                    default:
                        folder = Path.GetFileName(unit.BaseFolder + @"\Others");
                        break;
                }
            }
            else {
                if (unit.Folder != null && !string.IsNullOrEmpty(unit.Folder.Name)) {
                    folder = unit.Folder.Name;
                }
                else {
                    //folder = Path.GetFileName(unit.BaseFolder);
                    folder = null;
                }
            }
            return folder;
        }



        private void AddFolder(IList folders) {
            foreach (Folder folder in folders) {
                AddFolder(folder);
            }
        }

        private void RemoveFolder(IList folders) {
            ProjectTreeView.BeginUpdate();
            foreach (Folder folder in folders) {
                TreeNode[] collection = ProjectTreeView.Nodes[0].Nodes.Find(folder.Name, true);
                if (collection != null && collection.Length > 0) {
                    TreeNode refs = collection[0];
                    ProjectTreeView.Nodes.Remove(refs);
                }
            }
            ProjectTreeView.EndUpdate();
        }

        public DevProject Project {
            get {
                return mProject;
            }
            set {
                mProject = value;
                if (mProject == null) {
                    ProjectTreeView.Nodes.Clear();
                }
                else {
                    RefreshNodes();
                    ProjectTreeView.SelectedNode = mRoot;
                    ExpandFirstLevel();
                    mProject.UnitCollection.CollectionChanged += UnitCollectionChangedEvent;
                    mProject.FolderCollection.CollectionChanged += FolderCollectionChangedEvent;
                }
            }
        }

        public void ExpandFirstLevel() {
            mRoot.Expand();
        }

        public object SelectedItem {
            get {
                if (ProjectTreeView == null || ProjectTreeView.SelectedNode == null) {
                    return null;
                }
                return ProjectTreeView.SelectedNode.Tag;
            }
            set {
                if (value is Unit) {
                    lastSelectedUnit = (Unit) value;
                }
            }
        }

        public bool IsCategoryView {
            get {
                return mViewType;
            }
        }

        private bool ContainsNode(TreeNode node1, TreeNode node2) {
            if (node2.Parent == null)
                return false;
            if (node2.Parent.Equals(node1))
                return true;

            return ContainsNode(node1, node2.Parent);
        }

        private void CollapseExpandAllToolStripButtonClickEvent(object sender, EventArgs e) {
            if (ProjectTreeView.Nodes.Count == 0) {
                return;
            }
            if (ProjectTreeView.Nodes[0].IsExpanded) {
                ProjectTreeView.Nodes[0].Collapse(false);
            }
            else {
                ProjectTreeView.Nodes[0].ExpandAll();
            }
        }

        private void CategoryViewToolStripMenuItemClickEvent(object sender, EventArgs e) {
            if (CategoryViewToolStripMenuItem.Checked) {
                return;
            }
            mViewType = !mViewType;
            CategoryViewToolStripMenuItem.Checked = true;
            VirtualFolderViewToolStripMenuItem.Checked = false;
            ShowEmptyFoldersToolStripButton.Enabled = true;
            RefreshNodes();
        }

        private void VirtualFolderViewToolStripMenuItemClickEvent(object sender, EventArgs e) {
            if (VirtualFolderViewToolStripMenuItem.Checked) {
                return;
            }
            mViewType = !mViewType;
            CategoryViewToolStripMenuItem.Checked = false;
            VirtualFolderViewToolStripMenuItem.Checked = true;
            ShowEmptyFoldersToolStripButton.Enabled = false;
            RefreshNodes();
        }

        private void ShowEmptyFoldersToolStripButtonClickEvent(object sender, EventArgs e) {
            mShowEmptyFolders = !mShowEmptyFolders;
            RefreshNodes();
        }

        private void SyncActiveEditorToolStripButtonClickEvent(object sender, EventArgs e) {
            if (lastSelectedUnit is Unit && lastSelectedUnit != null) {
                TreeNode[] collection = ProjectTreeView.Nodes.Find(lastSelectedUnit.Filename, true);
                if (collection != null && collection.Length > 0) {
                    TreeNode refs = collection[0];
                    ProjectTreeView.SelectedNode = refs;
                    ProjectTreeView.SelectedNode.EnsureVisible();
                    this.Focus();
                }
            }
        }

        private void ProjectTreeViewItemDragEvent(object sender, ItemDragEventArgs e) {
            if (IsCategoryView) {
                return;
            }
            TreeNode selectedNode = (TreeNode) e.Item;
            if (selectedNode.Tag != null && selectedNode.Tag is Unit) {
                DoDragDrop(e.Item, DragDropEffects.Move);
            }
        }

        private void ProjectTreeViewDragEnterEvent(object sender, DragEventArgs e) {
            e.Effect = e.AllowedEffect;
        }

        private void ProjectTreeViewDragOverEvent(object sender, DragEventArgs e) {
            Point targetPoint = ProjectTreeView.PointToClient(new Point(e.X, e.Y));
            TreeNode targetNode = ProjectTreeView.GetNodeAt(targetPoint);
            if (targetNode == null) {
                return;
            }
            object selectedNodeObject = targetNode.Tag;
            if (selectedNodeObject is Folder || selectedNodeObject is DevProject) {
                ProjectTreeView.SelectedNode = targetNode;
                e.Effect = DragDropEffects.Move;
            }
            else {
                e.Effect = DragDropEffects.None;            
            }
        }

        private void ProjectTreeViewDragDropEvent(object sender, DragEventArgs e) {
            Point targetPoint = ProjectTreeView.PointToClient(new Point(e.X, e.Y));
            TreeNode targetNode = ProjectTreeView.GetNodeAt(targetPoint);

            if (targetNode == null) {
                return;
            }
            object selectedNodeObject = targetNode.Tag;

            TreeNode draggedNode = (TreeNode)e.Data.GetData(typeof(TreeNode));

            if (!draggedNode.Equals(targetNode) && (selectedNodeObject is Folder || selectedNodeObject is DevProject) && draggedNode.Tag is Unit) {
                Unit unit = (Unit)draggedNode.Tag;
                Folder folder = null;

                if (selectedNodeObject is Folder) {
                    folder = (Folder)selectedNodeObject;
                }

                // folder is null if target destionation is root (DevProject object type)
                NodeMove?.Invoke(this, new TreeNodeMoveEventArgs(unit, folder));
            }
        }

        public override void OnActivate() {
            
        }
    }
}
