namespace DevCpp.UI.Views.Left
{
    partial class ClassView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ClassView));
            this.ClassTreeView = new System.Windows.Forms.TreeView();
            this.ClassViewContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.GoToDeclarationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.GoToImplementationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.NewClassToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.viewModeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.AllFilesToolStripMenuItem = new DevCpp.UI.Controls.Generic.ToolStripRadioButtonMenuItem(this.components);
            this.AllProjectFilesToolStripMenuItem = new DevCpp.UI.Controls.Generic.ToolStripRadioButtonMenuItem(this.components);
            this.OnlyCurrentFileToolStripMenuItem = new DevCpp.UI.Controls.Generic.ToolStripRadioButtonMenuItem(this.components);
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripSeparator();
            this.ShowDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ShowInheritedMembersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ImageList = new System.Windows.Forms.ImageList(this.components);
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripDropDownButton1 = new System.Windows.Forms.ToolStripDropDownButton();
            this.ClassViewContextMenuStrip.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ClassTreeView
            // 
            this.ClassTreeView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ClassTreeView.HideSelection = false;
            this.ClassTreeView.Location = new System.Drawing.Point(0, 25);
            this.ClassTreeView.Name = "ClassTreeView";
            this.ClassTreeView.Size = new System.Drawing.Size(300, 375);
            this.ClassTreeView.TabIndex = 0;
            this.ClassTreeView.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.ClassTreeView_AfterSelect);
            // 
            // ClassViewContextMenuStrip
            // 
            this.ClassViewContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.GoToDeclarationToolStripMenuItem,
            this.GoToImplementationToolStripMenuItem,
            this.toolStripMenuItem1,
            this.NewClassToolStripMenuItem,
            this.toolStripMenuItem2,
            this.viewModeToolStripMenuItem});
            this.ClassViewContextMenuStrip.Name = "ContextMenuStrip";
            this.ClassViewContextMenuStrip.ShowImageMargin = false;
            this.ClassViewContextMenuStrip.Size = new System.Drawing.Size(173, 104);
            this.ClassViewContextMenuStrip.Opening += new System.ComponentModel.CancelEventHandler(this.ClassViewContextMenuStripOpeningEvent);
            // 
            // GoToDeclarationToolStripMenuItem
            // 
            this.GoToDeclarationToolStripMenuItem.Name = "GoToDeclarationToolStripMenuItem";
            this.GoToDeclarationToolStripMenuItem.Size = new System.Drawing.Size(172, 22);
            this.GoToDeclarationToolStripMenuItem.Text = "Go to declaration";
            this.GoToDeclarationToolStripMenuItem.Click += new System.EventHandler(this.GoToDeclarationToolStripMenuItemClickEvent);
            // 
            // GoToImplementationToolStripMenuItem
            // 
            this.GoToImplementationToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.GoToImplementationToolStripMenuItem.Name = "GoToImplementationToolStripMenuItem";
            this.GoToImplementationToolStripMenuItem.Size = new System.Drawing.Size(172, 22);
            this.GoToImplementationToolStripMenuItem.Text = "Go to implementation";
            this.GoToImplementationToolStripMenuItem.Click += new System.EventHandler(this.GoToImplementationToolStripMenuItemClickEvent);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(169, 6);
            // 
            // NewClassToolStripMenuItem
            // 
            this.NewClassToolStripMenuItem.Name = "NewClassToolStripMenuItem";
            this.NewClassToolStripMenuItem.Size = new System.Drawing.Size(172, 22);
            this.NewClassToolStripMenuItem.Text = "New class";
            this.NewClassToolStripMenuItem.Click += new System.EventHandler(this.NewClassToolStripMenuItemClickEvent);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(169, 6);
            // 
            // viewModeToolStripMenuItem
            // 
            this.viewModeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.AllFilesToolStripMenuItem,
            this.AllProjectFilesToolStripMenuItem,
            this.OnlyCurrentFileToolStripMenuItem,
            this.toolStripMenuItem3,
            this.ShowDetailsToolStripMenuItem,
            this.ShowInheritedMembersToolStripMenuItem});
            this.viewModeToolStripMenuItem.Name = "viewModeToolStripMenuItem";
            this.viewModeToolStripMenuItem.Size = new System.Drawing.Size(172, 22);
            this.viewModeToolStripMenuItem.Text = "View mode...";
            // 
            // AllFilesToolStripMenuItem
            // 
            this.AllFilesToolStripMenuItem.Checked = true;
            this.AllFilesToolStripMenuItem.CheckOnClick = true;
            this.AllFilesToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.AllFilesToolStripMenuItem.Name = "AllFilesToolStripMenuItem";
            this.AllFilesToolStripMenuItem.Size = new System.Drawing.Size(206, 22);
            this.AllFilesToolStripMenuItem.Text = "All files";
            this.AllFilesToolStripMenuItem.Click += new System.EventHandler(this.AllFilesToolStripMenuItemClickEvent);
            // 
            // AllProjectFilesToolStripMenuItem
            // 
            this.AllProjectFilesToolStripMenuItem.CheckOnClick = true;
            this.AllProjectFilesToolStripMenuItem.Name = "AllProjectFilesToolStripMenuItem";
            this.AllProjectFilesToolStripMenuItem.Size = new System.Drawing.Size(206, 22);
            this.AllProjectFilesToolStripMenuItem.Text = "All project files";
            this.AllProjectFilesToolStripMenuItem.Click += new System.EventHandler(this.AllProjectFilesToolStripMenuItemClickEvent);
            // 
            // OnlyCurrentFileToolStripMenuItem
            // 
            this.OnlyCurrentFileToolStripMenuItem.CheckOnClick = true;
            this.OnlyCurrentFileToolStripMenuItem.Name = "OnlyCurrentFileToolStripMenuItem";
            this.OnlyCurrentFileToolStripMenuItem.Size = new System.Drawing.Size(206, 22);
            this.OnlyCurrentFileToolStripMenuItem.Text = "Only current file";
            this.OnlyCurrentFileToolStripMenuItem.Click += new System.EventHandler(this.OnlyCurrentFileToolStripMenuItemClickEvent);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(203, 6);
            // 
            // ShowDetailsToolStripMenuItem
            // 
            this.ShowDetailsToolStripMenuItem.Name = "ShowDetailsToolStripMenuItem";
            this.ShowDetailsToolStripMenuItem.Size = new System.Drawing.Size(206, 22);
            this.ShowDetailsToolStripMenuItem.Text = "Show details";
            this.ShowDetailsToolStripMenuItem.Click += new System.EventHandler(this.DetailedViewToolStripMenuItemClickEvent);
            // 
            // ShowInheritedMembersToolStripMenuItem
            // 
            this.ShowInheritedMembersToolStripMenuItem.Name = "ShowInheritedMembersToolStripMenuItem";
            this.ShowInheritedMembersToolStripMenuItem.Size = new System.Drawing.Size(206, 22);
            this.ShowInheritedMembersToolStripMenuItem.Text = "Show inherited members";
            this.ShowInheritedMembersToolStripMenuItem.Click += new System.EventHandler(this.ShowInheritedMembersToolStripMenuItemClickEvent);
            // 
            // ImageList
            // 
            this.ImageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ImageList.ImageStream")));
            this.ImageList.TransparentColor = System.Drawing.Color.Magenta;
            this.ImageList.Images.SetKeyName(0, "class.bmp");
            this.ImageList.Images.SetKeyName(1, "class_folder.bmp");
            this.ImageList.Images.SetKeyName(2, "method_inherited.bmp");
            this.ImageList.Images.SetKeyName(3, "method_inherited_protected.bmp");
            this.ImageList.Images.SetKeyName(4, "method_private.bmp");
            this.ImageList.Images.SetKeyName(5, "method_protected.bmp");
            this.ImageList.Images.SetKeyName(6, "method_public.bmp");
            this.ImageList.Images.SetKeyName(7, "var_inherited.bmp");
            this.ImageList.Images.SetKeyName(8, "var_inherited_protected.bmp");
            this.ImageList.Images.SetKeyName(9, "var_private.bmp");
            this.ImageList.Images.SetKeyName(10, "var_protected.bmp");
            this.ImageList.Images.SetKeyName(11, "var_public.bmp");
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton1,
            this.toolStripSeparator1,
            this.toolStripDropDownButton1});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(300, 25);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";
            this.toolStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.toolStrip1_ItemClicked);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton1.Text = "toolStripButton1";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripDropDownButton1
            // 
            this.toolStripDropDownButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripDropDownButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripDropDownButton1.Image")));
            this.toolStripDropDownButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripDropDownButton1.Name = "toolStripDropDownButton1";
            this.toolStripDropDownButton1.Size = new System.Drawing.Size(29, 22);
            this.toolStripDropDownButton1.Text = "toolStripDropDownButton1";
            // 
            // ClassView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.Controls.Add(this.ClassTreeView);
            this.Controls.Add(this.toolStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "ClassView";
            this.Size = new System.Drawing.Size(300, 400);
            this.Load += new System.EventHandler(this.ClassViewLoadEvent);
            this.ClassViewContextMenuStrip.ResumeLayout(false);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TreeView ClassTreeView;
        private System.Windows.Forms.ImageList ImageList;
        private System.Windows.Forms.ContextMenuStrip ClassViewContextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem GoToDeclarationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem GoToImplementationToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem NewClassToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem viewModeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ShowDetailsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ShowInheritedMembersToolStripMenuItem;
        private UI.Controls.Generic.ToolStripRadioButtonMenuItem AllFilesToolStripMenuItem;
        private UI.Controls.Generic.ToolStripRadioButtonMenuItem AllProjectFilesToolStripMenuItem;
        private UI.Controls.Generic.ToolStripRadioButtonMenuItem OnlyCurrentFileToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem3;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripDropDownButton toolStripDropDownButton1;
    }
}
