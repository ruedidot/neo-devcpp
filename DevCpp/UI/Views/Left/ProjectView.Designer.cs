namespace DevCpp.UI.Views.Left
{
    partial class ProjectView
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProjectView));
            this.ProjectTreeView = new System.Windows.Forms.TreeView();
            this.ImageList = new System.Windows.Forms.ImageList(this.components);
            this.ToolStrip = new System.Windows.Forms.ToolStrip();
            this.toolStripDropDownButton1 = new System.Windows.Forms.ToolStripDropDownButton();
            this.VirtualFolderViewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.CategoryViewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ShowEmptyFoldersToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.CollapseExpandAllToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.SyncActiveEditorToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.ToolStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // ProjectTreeView
            // 
            this.ProjectTreeView.AllowDrop = true;
            this.ProjectTreeView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ProjectTreeView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ProjectTreeView.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProjectTreeView.FullRowSelect = true;
            this.ProjectTreeView.HideSelection = false;
            this.ProjectTreeView.Location = new System.Drawing.Point(0, 25);
            this.ProjectTreeView.Name = "ProjectTreeView";
            this.ProjectTreeView.Size = new System.Drawing.Size(300, 375);
            this.ProjectTreeView.TabIndex = 0;
            this.ProjectTreeView.ItemDrag += new System.Windows.Forms.ItemDragEventHandler(this.ProjectTreeViewItemDragEvent);
            this.ProjectTreeView.DragDrop += new System.Windows.Forms.DragEventHandler(this.ProjectTreeViewDragDropEvent);
            this.ProjectTreeView.DragEnter += new System.Windows.Forms.DragEventHandler(this.ProjectTreeViewDragEnterEvent);
            this.ProjectTreeView.DragOver += new System.Windows.Forms.DragEventHandler(this.ProjectTreeViewDragOverEvent);
            // 
            // ImageList
            // 
            this.ImageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ImageList.ImageStream")));
            this.ImageList.TransparentColor = System.Drawing.Color.Transparent;
            this.ImageList.Images.SetKeyName(0, "newproject.png");
            this.ImageList.Images.SetKeyName(1, "openproject.png");
            this.ImageList.Images.SetKeyName(2, "newsourcefile.png");
            // 
            // ToolStrip
            // 
            this.ToolStrip.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ToolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.ToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripDropDownButton1,
            this.ShowEmptyFoldersToolStripButton,
            this.toolStripSeparator1,
            this.CollapseExpandAllToolStripButton,
            this.toolStripSeparator2,
            this.SyncActiveEditorToolStripButton});
            this.ToolStrip.Location = new System.Drawing.Point(0, 0);
            this.ToolStrip.Name = "ToolStrip";
            this.ToolStrip.Size = new System.Drawing.Size(300, 25);
            this.ToolStrip.TabIndex = 1;
            this.ToolStrip.Text = "toolStrip1";
            // 
            // toolStripDropDownButton1
            // 
            this.toolStripDropDownButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripDropDownButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.VirtualFolderViewToolStripMenuItem,
            this.CategoryViewToolStripMenuItem});
            this.toolStripDropDownButton1.Image = global::DevCpp.Properties.Resources.explorer;
            this.toolStripDropDownButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripDropDownButton1.Name = "toolStripDropDownButton1";
            this.toolStripDropDownButton1.Size = new System.Drawing.Size(29, 22);
            this.toolStripDropDownButton1.Text = "toolStripDropDownButton1";
            this.toolStripDropDownButton1.ToolTipText = "Project Explorer View";
            // 
            // VirtualFolderViewToolStripMenuItem
            // 
            this.VirtualFolderViewToolStripMenuItem.Name = "VirtualFolderViewToolStripMenuItem";
            this.VirtualFolderViewToolStripMenuItem.Size = new System.Drawing.Size(190, 22);
            this.VirtualFolderViewToolStripMenuItem.Text = "Virtual Folder View";
            this.VirtualFolderViewToolStripMenuItem.Click += new System.EventHandler(this.VirtualFolderViewToolStripMenuItemClickEvent);
            // 
            // CategoryViewToolStripMenuItem
            // 
            this.CategoryViewToolStripMenuItem.Checked = true;
            this.CategoryViewToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CategoryViewToolStripMenuItem.Name = "CategoryViewToolStripMenuItem";
            this.CategoryViewToolStripMenuItem.Size = new System.Drawing.Size(190, 22);
            this.CategoryViewToolStripMenuItem.Text = "C/C++ Category View";
            this.CategoryViewToolStripMenuItem.Click += new System.EventHandler(this.CategoryViewToolStripMenuItemClickEvent);
            // 
            // ShowEmptyFoldersToolStripButton
            // 
            this.ShowEmptyFoldersToolStripButton.CheckOnClick = true;
            this.ShowEmptyFoldersToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.ShowEmptyFoldersToolStripButton.Image = global::DevCpp.Properties.Resources.environment;
            this.ShowEmptyFoldersToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ShowEmptyFoldersToolStripButton.Name = "ShowEmptyFoldersToolStripButton";
            this.ShowEmptyFoldersToolStripButton.Size = new System.Drawing.Size(23, 22);
            this.ShowEmptyFoldersToolStripButton.Text = "toolStripButton1";
            this.ShowEmptyFoldersToolStripButton.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.ShowEmptyFoldersToolStripButton.ToolTipText = "Show Empty Folders";
            this.ShowEmptyFoldersToolStripButton.Click += new System.EventHandler(this.ShowEmptyFoldersToolStripButtonClickEvent);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // CollapseExpandAllToolStripButton
            // 
            this.CollapseExpandAllToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.CollapseExpandAllToolStripButton.Image = global::DevCpp.Properties.Resources.copy;
            this.CollapseExpandAllToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.CollapseExpandAllToolStripButton.Name = "CollapseExpandAllToolStripButton";
            this.CollapseExpandAllToolStripButton.Size = new System.Drawing.Size(23, 22);
            this.CollapseExpandAllToolStripButton.Text = "toolStripButton1";
            this.CollapseExpandAllToolStripButton.ToolTipText = "Expand/Collapse All";
            this.CollapseExpandAllToolStripButton.Click += new System.EventHandler(this.CollapseExpandAllToolStripButtonClickEvent);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // SyncActiveEditorToolStripButton
            // 
            this.SyncActiveEditorToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.SyncActiveEditorToolStripButton.Image = global::DevCpp.Properties.Resources._goto;
            this.SyncActiveEditorToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.SyncActiveEditorToolStripButton.Name = "SyncActiveEditorToolStripButton";
            this.SyncActiveEditorToolStripButton.Size = new System.Drawing.Size(23, 22);
            this.SyncActiveEditorToolStripButton.Text = "Sync with Active Unit";
            this.SyncActiveEditorToolStripButton.Click += new System.EventHandler(this.SyncActiveEditorToolStripButtonClickEvent);
            // 
            // ProjectView
            // 
            this.Controls.Add(this.ProjectTreeView);
            this.Controls.Add(this.ToolStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "ProjectView";
            this.Size = new System.Drawing.Size(300, 400);
            this.ToolStrip.ResumeLayout(false);
            this.ToolStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ImageList ImageList;
        private System.Windows.Forms.TreeView ProjectTreeView;
        private System.Windows.Forms.ToolStrip ToolStrip;
        private System.Windows.Forms.ToolStripDropDownButton toolStripDropDownButton1;
        private System.Windows.Forms.ToolStripMenuItem VirtualFolderViewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem CategoryViewToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton CollapseExpandAllToolStripButton;
        private System.Windows.Forms.ToolStripButton ShowEmptyFoldersToolStripButton;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton SyncActiveEditorToolStripButton;
    }
}