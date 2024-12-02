namespace DevCpp.UI.Views
{
    partial class MessageListView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MessageListView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.ContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.OpenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.CopyMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.ClearAllMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.columnsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MessageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.FileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.LineToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ColumnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStrip = new System.Windows.Forms.ToolStrip();
            this.CopyStripButton = new System.Windows.Forms.ToolStripButton();
            this.ClearAllToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.ErrorToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.WarningToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.ImageList = new System.Windows.Forms.ImageList(this.components);
            this.MessagesDataGridView = new System.Windows.Forms.DataGridView();
            this.TypeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TypeIconColumn = new System.Windows.Forms.DataGridViewImageColumn();
            this.MessageColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FilenameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LineColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ContextMenuStrip.SuspendLayout();
            this.ToolStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MessagesDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // ContextMenuStrip
            // 
            this.ContextMenuStrip.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.OpenToolStripMenuItem,
            this.toolStripMenuItem2,
            this.CopyMenu,
            this.ClearAllMenu,
            this.toolStripMenuItem1,
            this.columnsToolStripMenuItem});
            this.ContextMenuStrip.Name = "ContextMenuStrip";
            this.ContextMenuStrip.Size = new System.Drawing.Size(123, 104);
            // 
            // OpenToolStripMenuItem
            // 
            this.OpenToolStripMenuItem.Name = "OpenToolStripMenuItem";
            this.OpenToolStripMenuItem.Size = new System.Drawing.Size(122, 22);
            this.OpenToolStripMenuItem.Text = "Open";
            this.OpenToolStripMenuItem.Click += new System.EventHandler(this.OpenToolStripMenuItemClickEvent);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(119, 6);
            // 
            // CopyMenu
            // 
            this.CopyMenu.Name = "CopyMenu";
            this.CopyMenu.Size = new System.Drawing.Size(122, 22);
            this.CopyMenu.Text = "&Copy";
            this.CopyMenu.Click += new System.EventHandler(this.CopyMenuClickEvent);
            // 
            // ClearAllMenu
            // 
            this.ClearAllMenu.Name = "ClearAllMenu";
            this.ClearAllMenu.Size = new System.Drawing.Size(122, 22);
            this.ClearAllMenu.Text = "Clear &All";
            this.ClearAllMenu.Click += new System.EventHandler(this.ClearAllMenuClickEvent);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(119, 6);
            // 
            // columnsToolStripMenuItem
            // 
            this.columnsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MessageToolStripMenuItem,
            this.FileToolStripMenuItem,
            this.LineToolStripMenuItem,
            this.ColumnToolStripMenuItem});
            this.columnsToolStripMenuItem.Name = "columnsToolStripMenuItem";
            this.columnsToolStripMenuItem.Size = new System.Drawing.Size(122, 22);
            this.columnsToolStripMenuItem.Text = "Columns";
            // 
            // MessageToolStripMenuItem
            // 
            this.MessageToolStripMenuItem.Checked = true;
            this.MessageToolStripMenuItem.CheckOnClick = true;
            this.MessageToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.MessageToolStripMenuItem.Enabled = false;
            this.MessageToolStripMenuItem.Name = "MessageToolStripMenuItem";
            this.MessageToolStripMenuItem.Size = new System.Drawing.Size(120, 22);
            this.MessageToolStripMenuItem.Text = "Message";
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
            // ToolStrip
            // 
            this.ToolStrip.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ToolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.ToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.CopyStripButton,
            this.ClearAllToolStripButton,
            this.toolStripSeparator1,
            this.ErrorToolStripButton,
            this.WarningToolStripButton});
            this.ToolStrip.Location = new System.Drawing.Point(0, 0);
            this.ToolStrip.Name = "ToolStrip";
            this.ToolStrip.Size = new System.Drawing.Size(623, 25);
            this.ToolStrip.TabIndex = 2;
            this.ToolStrip.Text = "toolStrip1";
            // 
            // CopyStripButton
            // 
            this.CopyStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.CopyStripButton.Image = global::DevCpp.Properties.Resources.copy;
            this.CopyStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.CopyStripButton.Name = "CopyStripButton";
            this.CopyStripButton.Size = new System.Drawing.Size(23, 22);
            this.CopyStripButton.ToolTipText = "Copy Text";
            // 
            // ClearAllToolStripButton
            // 
            this.ClearAllToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.ClearAllToolStripButton.Image = global::DevCpp.Properties.Resources.closefile;
            this.ClearAllToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ClearAllToolStripButton.Name = "ClearAllToolStripButton";
            this.ClearAllToolStripButton.Size = new System.Drawing.Size(23, 22);
            this.ClearAllToolStripButton.ToolTipText = "Clear All";
            this.ClearAllToolStripButton.Click += new System.EventHandler(this.ClearAllMenuClickEvent);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // ErrorToolStripButton
            // 
            this.ErrorToolStripButton.AutoSize = false;
            this.ErrorToolStripButton.Checked = true;
            this.ErrorToolStripButton.CheckOnClick = true;
            this.ErrorToolStripButton.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ErrorToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("ErrorToolStripButton.Image")));
            this.ErrorToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ErrorToolStripButton.Name = "ErrorToolStripButton";
            this.ErrorToolStripButton.Size = new System.Drawing.Size(85, 22);
            this.ErrorToolStripButton.Text = "Errors";
            this.ErrorToolStripButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ErrorToolStripButton.Click += new System.EventHandler(this.ErrorToolStripButtonClickEvent);
            // 
            // WarningToolStripButton
            // 
            this.WarningToolStripButton.AutoSize = false;
            this.WarningToolStripButton.CheckOnClick = true;
            this.WarningToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("WarningToolStripButton.Image")));
            this.WarningToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.WarningToolStripButton.Name = "WarningToolStripButton";
            this.WarningToolStripButton.Size = new System.Drawing.Size(85, 22);
            this.WarningToolStripButton.Text = "Warnings";
            this.WarningToolStripButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.WarningToolStripButton.Click += new System.EventHandler(this.WarningToolStripButtonClickEvent);
            // 
            // ImageList
            // 
            this.ImageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ImageList.ImageStream")));
            this.ImageList.TransparentColor = System.Drawing.Color.White;
            this.ImageList.Images.SetKeyName(0, "error.png");
            this.ImageList.Images.SetKeyName(1, "warning.png");
            this.ImageList.Images.SetKeyName(2, "information.png");
            // 
            // MessagesDataGridView
            // 
            this.MessagesDataGridView.AllowUserToAddRows = false;
            this.MessagesDataGridView.AllowUserToDeleteRows = false;
            this.MessagesDataGridView.AllowUserToResizeColumns = false;
            this.MessagesDataGridView.AllowUserToResizeRows = false;
            this.MessagesDataGridView.BackgroundColor = System.Drawing.SystemColors.Window;
            this.MessagesDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.MessagesDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.MessagesDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.MessagesDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.MessagesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.MessagesDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.TypeColumn,
            this.TypeIconColumn,
            this.MessageColumn,
            this.FilenameColumn,
            this.LineColumn,
            this.ColColumn});
            this.MessagesDataGridView.ContextMenuStrip = this.ContextMenuStrip;
            this.MessagesDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MessagesDataGridView.Location = new System.Drawing.Point(0, 25);
            this.MessagesDataGridView.MultiSelect = false;
            this.MessagesDataGridView.Name = "MessagesDataGridView";
            this.MessagesDataGridView.ReadOnly = true;
            this.MessagesDataGridView.RowHeadersVisible = false;
            this.MessagesDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.MessagesDataGridView.ShowCellErrors = false;
            this.MessagesDataGridView.ShowCellToolTips = false;
            this.MessagesDataGridView.ShowEditingIcon = false;
            this.MessagesDataGridView.ShowRowErrors = false;
            this.MessagesDataGridView.Size = new System.Drawing.Size(623, 163);
            this.MessagesDataGridView.TabIndex = 3;
            this.MessagesDataGridView.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.MessagesDataGridViewCellDoubleClickEvent);
            // 
            // TypeColumn
            // 
            this.TypeColumn.HeaderText = "Type";
            this.TypeColumn.Name = "TypeColumn";
            this.TypeColumn.ReadOnly = true;
            this.TypeColumn.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.TypeColumn.Visible = false;
            // 
            // TypeIconColumn
            // 
            this.TypeIconColumn.HeaderText = "";
            this.TypeIconColumn.Name = "TypeIconColumn";
            this.TypeIconColumn.ReadOnly = true;
            this.TypeIconColumn.Width = 28;
            // 
            // MessageColumn
            // 
            this.MessageColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.MessageColumn.HeaderText = "Message";
            this.MessageColumn.Name = "MessageColumn";
            this.MessageColumn.ReadOnly = true;
            this.MessageColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // FilenameColumn
            // 
            this.FilenameColumn.HeaderText = "File";
            this.FilenameColumn.MinimumWidth = 50;
            this.FilenameColumn.Name = "FilenameColumn";
            this.FilenameColumn.ReadOnly = true;
            this.FilenameColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.FilenameColumn.Width = 200;
            // 
            // LineColumn
            // 
            this.LineColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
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
            this.ColColumn.HeaderText = "Col";
            this.ColColumn.MinimumWidth = 50;
            this.ColColumn.Name = "ColColumn";
            this.ColColumn.ReadOnly = true;
            this.ColColumn.Width = 50;
            // 
            // MessageListView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.MessagesDataGridView);
            this.Controls.Add(this.ToolStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "MessageListView";
            this.Size = new System.Drawing.Size(623, 188);
            this.ContextMenuStrip.ResumeLayout(false);
            this.ToolStrip.ResumeLayout(false);
            this.ToolStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MessagesDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip ToolStrip;
        private System.Windows.Forms.ToolStripButton CopyStripButton;
        private System.Windows.Forms.ToolStripButton ClearAllToolStripButton;
        private System.Windows.Forms.ContextMenuStrip ContextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem CopyMenu;
        private System.Windows.Forms.ToolStripMenuItem ClearAllMenu;
        private System.Windows.Forms.ImageList ImageList;
        private System.Windows.Forms.DataGridView MessagesDataGridView;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton ErrorToolStripButton;
        private System.Windows.Forms.ToolStripButton WarningToolStripButton;
		private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
		private System.Windows.Forms.ToolStripMenuItem columnsToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem MessageToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem FileToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem LineToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem ColumnToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem OpenToolStripMenuItem;
		private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
		private System.Windows.Forms.DataGridViewTextBoxColumn TypeColumn;
		private System.Windows.Forms.DataGridViewImageColumn TypeIconColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn MessageColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn FilenameColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn LineColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn ColColumn;
	}
}
