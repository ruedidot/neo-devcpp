namespace DevCpp.UI.Views
{
    partial class BreakpointsView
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.ContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.GoToToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.DeleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.columnsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.FilenameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.LineToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.PathToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MessageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStrip = new System.Windows.Forms.ToolStrip();
            this.DeleteToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.GoToToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.BreakpointsDataGridView = new System.Windows.Forms.DataGridView();
            this.EnabledIconColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EnabledColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FilenameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LineColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PathColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ContextMenuStrip.SuspendLayout();
            this.ToolStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BreakpointsDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // ContextMenuStrip
            // 
            this.ContextMenuStrip.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.GoToToolStripMenuItem,
            this.DeleteToolStripMenuItem,
            this.toolStripMenuItem2,
            this.columnsToolStripMenuItem});
            this.ContextMenuStrip.Name = "ContextMenuStrip";
            this.ContextMenuStrip.Size = new System.Drawing.Size(123, 76);
            // 
            // GoToToolStripMenuItem
            // 
            this.GoToToolStripMenuItem.Name = "GoToToolStripMenuItem";
            this.GoToToolStripMenuItem.Size = new System.Drawing.Size(122, 22);
            this.GoToToolStripMenuItem.Text = "Go To...";
            this.GoToToolStripMenuItem.Click += new System.EventHandler(this.GoToToolStripMenuItemClickEvent);
            // 
            // DeleteToolStripMenuItem
            // 
            this.DeleteToolStripMenuItem.Name = "DeleteToolStripMenuItem";
            this.DeleteToolStripMenuItem.Size = new System.Drawing.Size(122, 22);
            this.DeleteToolStripMenuItem.Text = "Delete";
            this.DeleteToolStripMenuItem.Click += new System.EventHandler(this.DeleteToolStripMenuItemClickEvent);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(119, 6);
            // 
            // columnsToolStripMenuItem
            // 
            this.columnsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.FilenameToolStripMenuItem,
            this.LineToolStripMenuItem,
            this.PathToolStripMenuItem});
            this.columnsToolStripMenuItem.Name = "columnsToolStripMenuItem";
            this.columnsToolStripMenuItem.Size = new System.Drawing.Size(122, 22);
            this.columnsToolStripMenuItem.Text = "Columns";
            // 
            // FilenameToolStripMenuItem
            // 
            this.FilenameToolStripMenuItem.Checked = true;
            this.FilenameToolStripMenuItem.CheckOnClick = true;
            this.FilenameToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.FilenameToolStripMenuItem.Enabled = false;
            this.FilenameToolStripMenuItem.Name = "FilenameToolStripMenuItem";
            this.FilenameToolStripMenuItem.Size = new System.Drawing.Size(122, 22);
            this.FilenameToolStripMenuItem.Text = "Filename";
            // 
            // LineToolStripMenuItem
            // 
            this.LineToolStripMenuItem.Checked = true;
            this.LineToolStripMenuItem.CheckOnClick = true;
            this.LineToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.LineToolStripMenuItem.Name = "LineToolStripMenuItem";
            this.LineToolStripMenuItem.Size = new System.Drawing.Size(122, 22);
            this.LineToolStripMenuItem.Text = "Line";
            this.LineToolStripMenuItem.Click += new System.EventHandler(this.LineToolStripMenuItemClickEvent);
            // 
            // PathToolStripMenuItem
            // 
            this.PathToolStripMenuItem.Checked = true;
            this.PathToolStripMenuItem.CheckOnClick = true;
            this.PathToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.PathToolStripMenuItem.Name = "PathToolStripMenuItem";
            this.PathToolStripMenuItem.Size = new System.Drawing.Size(122, 22);
            this.PathToolStripMenuItem.Text = "Path";
            this.PathToolStripMenuItem.Click += new System.EventHandler(this.PathToolStripMenuItemClickEvent);
            // 
            // MessageToolStripMenuItem
            // 
            this.MessageToolStripMenuItem.Name = "MessageToolStripMenuItem";
            this.MessageToolStripMenuItem.Size = new System.Drawing.Size(32, 19);
            // 
            // ToolStrip
            // 
            this.ToolStrip.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ToolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.ToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.DeleteToolStripButton,
            this.GoToToolStripButton,
            this.toolStripSeparator2});
            this.ToolStrip.Location = new System.Drawing.Point(0, 0);
            this.ToolStrip.Name = "ToolStrip";
            this.ToolStrip.Size = new System.Drawing.Size(586, 25);
            this.ToolStrip.TabIndex = 1;
            this.ToolStrip.Text = "toolStrip1";
            // 
            // DeleteToolStripButton
            // 
            this.DeleteToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.DeleteToolStripButton.Image = global::DevCpp.Properties.Resources.quit;
            this.DeleteToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.DeleteToolStripButton.Name = "DeleteToolStripButton";
            this.DeleteToolStripButton.Size = new System.Drawing.Size(23, 22);
            this.DeleteToolStripButton.ToolTipText = "Delete selected breakpoint";
            this.DeleteToolStripButton.Click += new System.EventHandler(this.DeleteToolStripMenuItemClickEvent);
            // 
            // GoToToolStripButton
            // 
            this.GoToToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.GoToToolStripButton.Image = global::DevCpp.Properties.Resources.menu;
            this.GoToToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.GoToToolStripButton.Name = "GoToToolStripButton";
            this.GoToToolStripButton.Size = new System.Drawing.Size(23, 22);
            this.GoToToolStripButton.ToolTipText = "Go to source";
            this.GoToToolStripButton.Click += new System.EventHandler(this.GoToToolStripMenuItemClickEvent);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // BreakpointsDataGridView
            // 
            this.BreakpointsDataGridView.AllowUserToAddRows = false;
            this.BreakpointsDataGridView.AllowUserToDeleteRows = false;
            this.BreakpointsDataGridView.AllowUserToResizeRows = false;
            this.BreakpointsDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.BreakpointsDataGridView.BackgroundColor = System.Drawing.SystemColors.Window;
            this.BreakpointsDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.BreakpointsDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.BreakpointsDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.BreakpointsDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.BreakpointsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.BreakpointsDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.EnabledColumn,
            this.EnabledIconColumn,
            this.FilenameColumn,
            this.LineColumn,
            this.PathColumn});
            this.BreakpointsDataGridView.ContextMenuStrip = this.ContextMenuStrip;
            this.BreakpointsDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BreakpointsDataGridView.Location = new System.Drawing.Point(0, 25);
            this.BreakpointsDataGridView.MultiSelect = false;
            this.BreakpointsDataGridView.Name = "BreakpointsDataGridView";
            this.BreakpointsDataGridView.ReadOnly = true;
            this.BreakpointsDataGridView.RowHeadersVisible = false;
            this.BreakpointsDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.BreakpointsDataGridView.ShowCellErrors = false;
            this.BreakpointsDataGridView.ShowCellToolTips = false;
            this.BreakpointsDataGridView.ShowEditingIcon = false;
            this.BreakpointsDataGridView.ShowRowErrors = false;
            this.BreakpointsDataGridView.Size = new System.Drawing.Size(586, 188);
            this.BreakpointsDataGridView.TabIndex = 2;
            this.BreakpointsDataGridView.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.BreakpointsDataGridViewDoubleClickEvent);
            // 
            // EnabledIconColumn
            // 
            this.EnabledIconColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.EnabledIconColumn.HeaderText = "";
            this.EnabledIconColumn.MinimumWidth = 28;
            this.EnabledIconColumn.Name = "EnabledIconColumn";
            this.EnabledIconColumn.ReadOnly = true;
            this.EnabledIconColumn.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.EnabledIconColumn.Width = 28;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "Enabled";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.Visible = false;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn2.FillWeight = 101.5228F;
            this.dataGridViewTextBoxColumn2.HeaderText = "Filename";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 300;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dataGridViewTextBoxColumn3.FillWeight = 124.3298F;
            this.dataGridViewTextBoxColumn3.HeaderText = "Line";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 50;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn3.Width = 50;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn4.FillWeight = 91.38243F;
            this.dataGridViewTextBoxColumn4.HeaderText = "Path";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // EnabledColumn
            // 
            this.EnabledColumn.HeaderText = "Enabled";
            this.EnabledColumn.Name = "EnabledColumn";
            this.EnabledColumn.ReadOnly = true;
            this.EnabledColumn.Visible = false;
            // 
            // FilenameColumn
            // 
            this.FilenameColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.FilenameColumn.FillWeight = 101.5228F;
            this.FilenameColumn.HeaderText = "Filename";
            this.FilenameColumn.MinimumWidth = 300;
            this.FilenameColumn.Name = "FilenameColumn";
            this.FilenameColumn.ReadOnly = true;
            this.FilenameColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // LineColumn
            // 
            this.LineColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.LineColumn.FillWeight = 124.3298F;
            this.LineColumn.HeaderText = "Line";
            this.LineColumn.MinimumWidth = 50;
            this.LineColumn.Name = "LineColumn";
            this.LineColumn.ReadOnly = true;
            this.LineColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.LineColumn.Width = 50;
            // 
            // PathColumn
            // 
            this.PathColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.PathColumn.FillWeight = 91.38243F;
            this.PathColumn.HeaderText = "Path";
            this.PathColumn.Name = "PathColumn";
            this.PathColumn.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.HeaderText = "Fullpath";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.Width = 109;
            // 
            // BreakpointsView
            // 
            this.Controls.Add(this.BreakpointsDataGridView);
            this.Controls.Add(this.ToolStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "BreakpointsView";
            this.Size = new System.Drawing.Size(586, 213);
            this.ContextMenuStrip.ResumeLayout(false);
            this.ToolStrip.ResumeLayout(false);
            this.ToolStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BreakpointsDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ToolStrip ToolStrip;
        private System.Windows.Forms.ContextMenuStrip ContextMenuStrip;
        private System.Windows.Forms.DataGridView BreakpointsDataGridView;
        private System.Windows.Forms.ToolStripMenuItem columnsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MessageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem FilenameToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem LineToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem PathToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem GoToToolStripMenuItem;
		private System.Windows.Forms.ToolStripButton DeleteToolStripButton;
		private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
		private System.Windows.Forms.ToolStripMenuItem DeleteToolStripMenuItem;
		private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
		private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
		private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
		private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
		private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
		private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
		private System.Windows.Forms.DataGridViewTextBoxColumn EnabledColumn;
		private System.Windows.Forms.DataGridViewCheckBoxColumn EnabledIconColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn FilenameColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn LineColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn PathColumn;
		private System.Windows.Forms.ToolStripButton GoToToolStripButton;
	}
}
