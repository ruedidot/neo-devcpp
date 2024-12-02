namespace DevCpp.UI.Views
{
    partial class WatchView {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WatchView));
            BrightIdeasSoftware.HeaderStateStyle headerStateStyle1 = new BrightIdeasSoftware.HeaderStateStyle();
            BrightIdeasSoftware.HeaderStateStyle headerStateStyle2 = new BrightIdeasSoftware.HeaderStateStyle();
            BrightIdeasSoftware.HeaderStateStyle headerStateStyle3 = new BrightIdeasSoftware.HeaderStateStyle();
            this.ContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.AddWatchToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.DeleteWatchToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.CopyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.CopyValueToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.ShowHexadecimalValuesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ShowLinesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.WatchesDataTreeListView = new BrightIdeasSoftware.DataTreeListView();
            this.NameColumn = ((BrightIdeasSoftware.OLVColumn)(new BrightIdeasSoftware.OLVColumn()));
            this.ValueColumn = ((BrightIdeasSoftware.OLVColumn)(new BrightIdeasSoftware.OLVColumn()));
            this.TypeColumn = ((BrightIdeasSoftware.OLVColumn)(new BrightIdeasSoftware.OLVColumn()));
            this.IdColumn = ((BrightIdeasSoftware.OLVColumn)(new BrightIdeasSoftware.OLVColumn()));
            this.KeyColumn = ((BrightIdeasSoftware.OLVColumn)(new BrightIdeasSoftware.OLVColumn()));
            this.headerFormatStyle1 = new BrightIdeasSoftware.HeaderFormatStyle();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxAndImageColumn1 = new DevCpp.UI.Controls.Generic.DataGridViewTextBoxAndImageColumn();
            this.ContextMenuStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.WatchesDataTreeListView)).BeginInit();
            this.SuspendLayout();
            // 
            // ContextMenuStrip
            // 
            this.ContextMenuStrip.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.AddWatchToolStripMenuItem,
            this.DeleteWatchToolStripMenuItem,
            this.toolStripMenuItem2,
            this.CopyToolStripMenuItem,
            this.CopyValueToolStripMenuItem,
            this.toolStripMenuItem1,
            this.ShowHexadecimalValuesToolStripMenuItem,
            this.ShowLinesToolStripMenuItem});
            this.ContextMenuStrip.Name = "ContextMenuStrip";
            this.ContextMenuStrip.Size = new System.Drawing.Size(176, 148);
            this.ContextMenuStrip.Opening += new System.ComponentModel.CancelEventHandler(this.ContextMenuStripOpeningEvent);
            // 
            // AddWatchToolStripMenuItem
            // 
            this.AddWatchToolStripMenuItem.Name = "AddWatchToolStripMenuItem";
            this.AddWatchToolStripMenuItem.Size = new System.Drawing.Size(175, 22);
            this.AddWatchToolStripMenuItem.Text = "Add Watch";
            this.AddWatchToolStripMenuItem.Click += new System.EventHandler(this.AddWatchToolStripMenuItemClickEvent);
            // 
            // DeleteWatchToolStripMenuItem
            // 
            this.DeleteWatchToolStripMenuItem.Image = global::DevCpp.Properties.Resources.closefile;
            this.DeleteWatchToolStripMenuItem.Name = "DeleteWatchToolStripMenuItem";
            this.DeleteWatchToolStripMenuItem.Size = new System.Drawing.Size(175, 22);
            this.DeleteWatchToolStripMenuItem.Text = "Delete Watch";
            this.DeleteWatchToolStripMenuItem.Click += new System.EventHandler(this.DeleteWatchToolStripMenuItemClickEvent);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(172, 6);
            // 
            // CopyToolStripMenuItem
            // 
            this.CopyToolStripMenuItem.Name = "CopyToolStripMenuItem";
            this.CopyToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.C)));
            this.CopyToolStripMenuItem.Size = new System.Drawing.Size(175, 22);
            this.CopyToolStripMenuItem.Text = "&Copy";
            this.CopyToolStripMenuItem.Click += new System.EventHandler(this.CopyToolStripMenuItemClickEvent);
            // 
            // CopyValueToolStripMenuItem
            // 
            this.CopyValueToolStripMenuItem.Name = "CopyValueToolStripMenuItem";
            this.CopyValueToolStripMenuItem.Size = new System.Drawing.Size(175, 22);
            this.CopyValueToolStripMenuItem.Text = "Copy &Value";
            this.CopyValueToolStripMenuItem.Click += new System.EventHandler(this.CopyValueToolStripMenuItemClickEvent);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(172, 6);
            // 
            // ShowHexadecimalValuesToolStripMenuItem
            // 
            this.ShowHexadecimalValuesToolStripMenuItem.CheckOnClick = true;
            this.ShowHexadecimalValuesToolStripMenuItem.Name = "ShowHexadecimalValuesToolStripMenuItem";
            this.ShowHexadecimalValuesToolStripMenuItem.Size = new System.Drawing.Size(175, 22);
            this.ShowHexadecimalValuesToolStripMenuItem.Text = "Show Hexadecimal";
            this.ShowHexadecimalValuesToolStripMenuItem.Click += new System.EventHandler(this.ShowHexadecimalValuesToolStripMenuItemClickEvent);
            // 
            // ShowLinesToolStripMenuItem
            // 
            this.ShowLinesToolStripMenuItem.Checked = true;
            this.ShowLinesToolStripMenuItem.CheckOnClick = true;
            this.ShowLinesToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ShowLinesToolStripMenuItem.Name = "ShowLinesToolStripMenuItem";
            this.ShowLinesToolStripMenuItem.Size = new System.Drawing.Size(175, 22);
            this.ShowLinesToolStripMenuItem.Text = "Show Lines";
            this.ShowLinesToolStripMenuItem.Click += new System.EventHandler(this.ShowLinesToolStripMenuItemClickEvent);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Magenta;
            this.imageList1.Images.SetKeyName(0, "var_private.bmp");
            // 
            // WatchesDataTreeListView
            // 
            this.WatchesDataTreeListView.AllColumns.Add(this.NameColumn);
            this.WatchesDataTreeListView.AllColumns.Add(this.ValueColumn);
            this.WatchesDataTreeListView.AllColumns.Add(this.TypeColumn);
            this.WatchesDataTreeListView.AllColumns.Add(this.IdColumn);
            this.WatchesDataTreeListView.AllColumns.Add(this.KeyColumn);
            this.WatchesDataTreeListView.CellEditUseWholeCell = false;
            this.WatchesDataTreeListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.NameColumn,
            this.ValueColumn,
            this.TypeColumn,
            this.IdColumn,
            this.KeyColumn});
            this.WatchesDataTreeListView.ContextMenuStrip = this.ContextMenuStrip;
            this.WatchesDataTreeListView.Cursor = System.Windows.Forms.Cursors.Default;
            this.WatchesDataTreeListView.DataSource = null;
            this.WatchesDataTreeListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.WatchesDataTreeListView.FullRowSelect = true;
            this.WatchesDataTreeListView.HeaderMaximumHeight = 23;
            this.WatchesDataTreeListView.HeaderUsesThemes = true;
            this.WatchesDataTreeListView.HideSelection = false;
            this.WatchesDataTreeListView.KeyAspectName = "Id";
            this.WatchesDataTreeListView.Location = new System.Drawing.Point(0, 0);
            this.WatchesDataTreeListView.MultiSelect = false;
            this.WatchesDataTreeListView.Name = "WatchesDataTreeListView";
            this.WatchesDataTreeListView.ParentKeyAspectName = "Parent";
            this.WatchesDataTreeListView.RootKeyValueString = "";
            this.WatchesDataTreeListView.ShowGroups = false;
            this.WatchesDataTreeListView.ShowKeyColumns = false;
            this.WatchesDataTreeListView.ShowSortIndicators = false;
            this.WatchesDataTreeListView.Size = new System.Drawing.Size(586, 213);
            this.WatchesDataTreeListView.TabIndex = 3;
            this.WatchesDataTreeListView.UseCellFormatEvents = true;
            this.WatchesDataTreeListView.UseCompatibleStateImageBehavior = false;
            this.WatchesDataTreeListView.View = System.Windows.Forms.View.Details;
            this.WatchesDataTreeListView.VirtualMode = true;
            // 
            // NameColumn
            // 
            this.NameColumn.AspectName = "DisplayName";
            this.NameColumn.IsEditable = false;
            this.NameColumn.Text = "Name";
            this.NameColumn.UseFiltering = false;
            this.NameColumn.Width = 100;
            // 
            // ValueColumn
            // 
            this.ValueColumn.AspectName = "WatchModelValue.Value";
            this.ValueColumn.FillsFreeSpace = true;
            this.ValueColumn.Text = "Value";
            // 
            // TypeColumn
            // 
            this.TypeColumn.AspectName = "Type";
            this.TypeColumn.FillsFreeSpace = true;
            this.TypeColumn.Text = "Type";
            // 
            // IdColumn
            // 
            this.IdColumn.AspectName = "Id";
            this.IdColumn.Text = "Id";
            // 
            // KeyColumn
            // 
            this.KeyColumn.AspectName = "Key";
            this.KeyColumn.Text = "Key";
            // 
            // headerFormatStyle1
            // 
            this.headerFormatStyle1.Hot = headerStateStyle1;
            headerStateStyle2.BackColor = System.Drawing.SystemColors.Control;
            this.headerFormatStyle1.Normal = headerStateStyle2;
            this.headerFormatStyle1.Pressed = headerStateStyle3;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn1.FillWeight = 101.5228F;
            this.dataGridViewTextBoxColumn1.HeaderText = "Name";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 300;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "Value";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.Width = 95;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.HeaderText = "Type";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.Width = 96;
            // 
            // dataGridViewTextBoxAndImageColumn1
            // 
            this.dataGridViewTextBoxAndImageColumn1.HeaderText = "Column1";
            this.dataGridViewTextBoxAndImageColumn1.Image = null;
            this.dataGridViewTextBoxAndImageColumn1.Name = "dataGridViewTextBoxAndImageColumn1";
            this.dataGridViewTextBoxAndImageColumn1.Width = 95;
            // 
            // WatchView
            // 
            this.Controls.Add(this.WatchesDataTreeListView);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "WatchView";
            this.Size = new System.Drawing.Size(586, 213);
            this.ContextMenuStrip.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.WatchesDataTreeListView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ContextMenuStrip ContextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem CopyToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem OpenToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem LockColumnsWidthToolStripMenuItem;
		private System.Windows.Forms.ToolStrip toolStrip1;
		private System.Windows.Forms.ToolStripLabel toolStripLabel1;
		private System.Windows.Forms.ToolStripMenuItem AddWatchToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem DeleteWatchToolStripMenuItem;
		private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
		private System.Windows.Forms.ToolStripMenuItem ShowHexadecimalValuesToolStripMenuItem;
		private System.Windows.Forms.ImageList imageList1;
		private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
		private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
		private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
		private Controls.Generic.DataGridViewTextBoxAndImageColumn dataGridViewTextBoxAndImageColumn1;
		private BrightIdeasSoftware.DataTreeListView WatchesDataTreeListView;
		private BrightIdeasSoftware.OLVColumn NameColumn;
		private BrightIdeasSoftware.OLVColumn ValueColumn;
		private BrightIdeasSoftware.OLVColumn TypeColumn;
		private BrightIdeasSoftware.OLVColumn IdColumn;
		private BrightIdeasSoftware.OLVColumn KeyColumn;
        private BrightIdeasSoftware.HeaderFormatStyle headerFormatStyle1;
        private System.Windows.Forms.ToolStripMenuItem CopyValueToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ShowLinesToolStripMenuItem;
    }
}
