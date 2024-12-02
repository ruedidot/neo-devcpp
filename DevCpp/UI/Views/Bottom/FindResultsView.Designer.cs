namespace DevCpp.UI.Views
{
    partial class FindResultsView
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
            this.OpenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.CopyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.columnsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MessageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.LineToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ColumnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.FileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.PathToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.LockColumnsWidthToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStrip = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.UnitFilterToolStripComboBox = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.CopyStripButton = new System.Windows.Forms.ToolStripButton();
            this.FindResultsDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MessageColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LineColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FileColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PathColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ContextMenuStrip.SuspendLayout();
            this.ToolStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.FindResultsDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // ContextMenuStrip
            // 
            this.ContextMenuStrip.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.OpenToolStripMenuItem,
            this.CopyToolStripMenuItem,
            this.toolStripMenuItem1,
            this.columnsToolStripMenuItem,
            this.LockColumnsWidthToolStripMenuItem});
            this.ContextMenuStrip.Name = "ContextMenuStrip";
            this.ContextMenuStrip.Size = new System.Drawing.Size(186, 98);
            // 
            // OpenToolStripMenuItem
            // 
            this.OpenToolStripMenuItem.Name = "OpenToolStripMenuItem";
            this.OpenToolStripMenuItem.Size = new System.Drawing.Size(185, 22);
            this.OpenToolStripMenuItem.Text = "Open";
            this.OpenToolStripMenuItem.Click += new System.EventHandler(this.OpenToolStripMenuItemClickEvent);
            // 
            // CopyToolStripMenuItem
            // 
            this.CopyToolStripMenuItem.Name = "CopyToolStripMenuItem";
            this.CopyToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.C)));
            this.CopyToolStripMenuItem.Size = new System.Drawing.Size(185, 22);
            this.CopyToolStripMenuItem.Text = "&Copy";
            this.CopyToolStripMenuItem.Click += new System.EventHandler(this.CopyStripButtonClickEvent);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(182, 6);
            // 
            // columnsToolStripMenuItem
            // 
            this.columnsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MessageToolStripMenuItem,
            this.LineToolStripMenuItem,
            this.ColumnToolStripMenuItem,
            this.FileToolStripMenuItem,
            this.PathToolStripMenuItem});
            this.columnsToolStripMenuItem.Name = "columnsToolStripMenuItem";
            this.columnsToolStripMenuItem.Size = new System.Drawing.Size(185, 22);
            this.columnsToolStripMenuItem.Text = "Columns";
            // 
            // MessageToolStripMenuItem
            // 
            this.MessageToolStripMenuItem.Checked = true;
            this.MessageToolStripMenuItem.CheckOnClick = true;
            this.MessageToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.MessageToolStripMenuItem.Name = "MessageToolStripMenuItem";
            this.MessageToolStripMenuItem.Size = new System.Drawing.Size(120, 22);
            this.MessageToolStripMenuItem.Text = "Message";
            this.MessageToolStripMenuItem.Click += new System.EventHandler(this.MessageToolStripMenuItemClickEvent);
            // 
            // LineToolStripMenuItem
            // 
            this.LineToolStripMenuItem.Checked = true;
            this.LineToolStripMenuItem.CheckOnClick = true;
            this.LineToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.LineToolStripMenuItem.Name = "LineToolStripMenuItem";
            this.LineToolStripMenuItem.Size = new System.Drawing.Size(120, 22);
            this.LineToolStripMenuItem.Text = "Line";
            this.LineToolStripMenuItem.Click += new System.EventHandler(this.LineToolStripMenuItemClickEvent);
            // 
            // ColumnToolStripMenuItem
            // 
            this.ColumnToolStripMenuItem.Checked = true;
            this.ColumnToolStripMenuItem.CheckOnClick = true;
            this.ColumnToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ColumnToolStripMenuItem.Name = "ColumnToolStripMenuItem";
            this.ColumnToolStripMenuItem.Size = new System.Drawing.Size(120, 22);
            this.ColumnToolStripMenuItem.Text = "Column";
            this.ColumnToolStripMenuItem.Click += new System.EventHandler(this.ColumnToolStripMenuItemClickEvent);
            // 
            // FileToolStripMenuItem
            // 
            this.FileToolStripMenuItem.Checked = true;
            this.FileToolStripMenuItem.CheckOnClick = true;
            this.FileToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.FileToolStripMenuItem.Name = "FileToolStripMenuItem";
            this.FileToolStripMenuItem.Size = new System.Drawing.Size(120, 22);
            this.FileToolStripMenuItem.Text = "File";
            this.FileToolStripMenuItem.Click += new System.EventHandler(this.FileToolStripMenuItemClickEvent);
            // 
            // PathToolStripMenuItem
            // 
            this.PathToolStripMenuItem.Checked = true;
            this.PathToolStripMenuItem.CheckOnClick = true;
            this.PathToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.PathToolStripMenuItem.Name = "PathToolStripMenuItem";
            this.PathToolStripMenuItem.Size = new System.Drawing.Size(120, 22);
            this.PathToolStripMenuItem.Text = "Path";
            this.PathToolStripMenuItem.Click += new System.EventHandler(this.PathToolStripMenuItemClickEvent);
            // 
            // LockColumnsWidthToolStripMenuItem
            // 
            this.LockColumnsWidthToolStripMenuItem.CheckOnClick = true;
            this.LockColumnsWidthToolStripMenuItem.Name = "LockColumnsWidthToolStripMenuItem";
            this.LockColumnsWidthToolStripMenuItem.Size = new System.Drawing.Size(185, 22);
            this.LockColumnsWidthToolStripMenuItem.Text = "Lock Columns Width";
            this.LockColumnsWidthToolStripMenuItem.Click += new System.EventHandler(this.LockColumnsWidthToolStripMenuItemClickEvent);
            // 
            // ToolStrip
            // 
            this.ToolStrip.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ToolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.ToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLabel1,
            this.UnitFilterToolStripComboBox,
            this.toolStripSeparator1,
            this.CopyStripButton});
            this.ToolStrip.Location = new System.Drawing.Point(0, 0);
            this.ToolStrip.Name = "ToolStrip";
            this.ToolStrip.Size = new System.Drawing.Size(586, 25);
            this.ToolStrip.TabIndex = 1;
            this.ToolStrip.Text = "toolStrip1";
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(49, 22);
            this.toolStripLabel1.Text = "Filter by";
            // 
            // UnitFilterToolStripComboBox
            // 
            this.UnitFilterToolStripComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.UnitFilterToolStripComboBox.Name = "UnitFilterToolStripComboBox";
            this.UnitFilterToolStripComboBox.Size = new System.Drawing.Size(121, 25);
            this.UnitFilterToolStripComboBox.SelectedIndexChanged += new System.EventHandler(this.UnitFilterToolStripComboBoxSelectedIndexChangedEvent);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // CopyStripButton
            // 
            this.CopyStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.CopyStripButton.Image = global::DevCpp.Properties.Resources.copy;
            this.CopyStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.CopyStripButton.Name = "CopyStripButton";
            this.CopyStripButton.Size = new System.Drawing.Size(23, 22);
            this.CopyStripButton.ToolTipText = "Copy";
            this.CopyStripButton.Click += new System.EventHandler(this.CopyStripButtonClickEvent);
            // 
            // FindResultsDataGridView
            // 
            this.FindResultsDataGridView.AllowUserToAddRows = false;
            this.FindResultsDataGridView.AllowUserToDeleteRows = false;
            this.FindResultsDataGridView.AllowUserToResizeRows = false;
            this.FindResultsDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.FindResultsDataGridView.BackgroundColor = System.Drawing.SystemColors.Window;
            this.FindResultsDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.FindResultsDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.FindResultsDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.FindResultsDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.FindResultsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.FindResultsDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MessageColumn,
            this.LineColumn,
            this.ColColumn,
            this.FileColumn,
            this.PathColumn});
            this.FindResultsDataGridView.ContextMenuStrip = this.ContextMenuStrip;
            this.FindResultsDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FindResultsDataGridView.Location = new System.Drawing.Point(0, 25);
            this.FindResultsDataGridView.MultiSelect = false;
            this.FindResultsDataGridView.Name = "FindResultsDataGridView";
            this.FindResultsDataGridView.ReadOnly = true;
            this.FindResultsDataGridView.RowHeadersVisible = false;
            this.FindResultsDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.FindResultsDataGridView.ShowCellErrors = false;
            this.FindResultsDataGridView.ShowCellToolTips = false;
            this.FindResultsDataGridView.ShowEditingIcon = false;
            this.FindResultsDataGridView.ShowRowErrors = false;
            this.FindResultsDataGridView.Size = new System.Drawing.Size(586, 188);
            this.FindResultsDataGridView.TabIndex = 2;
            this.FindResultsDataGridView.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.FindResultsDataGridViewDoubleClickEvent);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn1.FillWeight = 101.5228F;
            this.dataGridViewTextBoxColumn1.HeaderText = "Message";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 300;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dataGridViewTextBoxColumn2.FillWeight = 124.3298F;
            this.dataGridViewTextBoxColumn2.HeaderText = "Line";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 50;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn2.Width = 50;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dataGridViewTextBoxColumn3.FillWeight = 91.38243F;
            this.dataGridViewTextBoxColumn3.HeaderText = "Col";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 50;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.Width = 50;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn4.FillWeight = 91.38243F;
            this.dataGridViewTextBoxColumn4.HeaderText = "File";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 100;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            this.dataGridViewTextBoxColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn5.FillWeight = 91.38243F;
            this.dataGridViewTextBoxColumn5.HeaderText = "Path";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // MessageColumn
            // 
            this.MessageColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.MessageColumn.FillWeight = 101.5228F;
            this.MessageColumn.HeaderText = "Message";
            this.MessageColumn.MinimumWidth = 300;
            this.MessageColumn.Name = "MessageColumn";
            this.MessageColumn.ReadOnly = true;
            this.MessageColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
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
            // ColColumn
            // 
            this.ColColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.ColColumn.FillWeight = 91.38243F;
            this.ColColumn.HeaderText = "Col";
            this.ColColumn.MinimumWidth = 50;
            this.ColColumn.Name = "ColColumn";
            this.ColColumn.ReadOnly = true;
            this.ColColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ColColumn.Width = 50;
            // 
            // FileColumn
            // 
            this.FileColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.FileColumn.FillWeight = 91.38243F;
            this.FileColumn.HeaderText = "File";
            this.FileColumn.MinimumWidth = 100;
            this.FileColumn.Name = "FileColumn";
            this.FileColumn.ReadOnly = true;
            this.FileColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // PathColumn
            // 
            this.PathColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.PathColumn.FillWeight = 91.38243F;
            this.PathColumn.HeaderText = "Path";
            this.PathColumn.Name = "PathColumn";
            this.PathColumn.ReadOnly = true;
            this.PathColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // FindResultsView
            // 
            this.Controls.Add(this.FindResultsDataGridView);
            this.Controls.Add(this.ToolStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FindResultsView";
            this.Size = new System.Drawing.Size(586, 213);
            this.ContextMenuStrip.ResumeLayout(false);
            this.ToolStrip.ResumeLayout(false);
            this.ToolStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.FindResultsDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ToolStrip ToolStrip;
        private System.Windows.Forms.ToolStripButton CopyStripButton;
        private System.Windows.Forms.ContextMenuStrip ContextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem CopyToolStripMenuItem;
        private System.Windows.Forms.DataGridView FindResultsDataGridView;
        private System.Windows.Forms.ToolStripMenuItem columnsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MessageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem FileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem LineToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ColumnToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem PathToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripComboBox UnitFilterToolStripComboBox;
        private System.Windows.Forms.ToolStripMenuItem OpenToolStripMenuItem;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripMenuItem LockColumnsWidthToolStripMenuItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn MessageColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn LineColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn FileColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn PathColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
    }
}
