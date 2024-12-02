namespace DevCpp.UI.Views
{
    partial class CallStackView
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.ContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.GoToSourceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.ShowFilenameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ShowLineNumbersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripSeparator();
            this.UppercaseModeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.CallStackDataGridView = new System.Windows.Forms.DataGridView();
            this.ActiveColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.CurrentLineIconColumn = new System.Windows.Forms.DataGridViewImageColumn();
            this.AddressColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FunctionColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ContextMenuStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CallStackDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // ContextMenuStrip
            // 
            this.ContextMenuStrip.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.GoToSourceToolStripMenuItem,
            this.toolStripMenuItem1,
            this.ShowFilenameToolStripMenuItem,
            this.ShowLineNumbersToolStripMenuItem,
            this.toolStripMenuItem3,
            this.UppercaseModeToolStripMenuItem});
            this.ContextMenuStrip.Name = "ContextMenuStrip";
            this.ContextMenuStrip.Size = new System.Drawing.Size(181, 126);
            this.ContextMenuStrip.Opening += new System.ComponentModel.CancelEventHandler(this.ContextMenuStripOpeningEvent);
            // 
            // GoToSourceToolStripMenuItem
            // 
            this.GoToSourceToolStripMenuItem.Name = "GoToSourceToolStripMenuItem";
            this.GoToSourceToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.GoToSourceToolStripMenuItem.Text = "Go To";
            this.GoToSourceToolStripMenuItem.Click += new System.EventHandler(this.GoToToolStripMenuItemClickEvent);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(177, 6);
            // 
            // ShowFilenameToolStripMenuItem
            // 
            this.ShowFilenameToolStripMenuItem.CheckOnClick = true;
            this.ShowFilenameToolStripMenuItem.Name = "ShowFilenameToolStripMenuItem";
            this.ShowFilenameToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.ShowFilenameToolStripMenuItem.Text = "Show Filename";
            this.ShowFilenameToolStripMenuItem.Click += new System.EventHandler(this.ShowFilenameToolStripMenuItemClickEvent);
            // 
            // ShowLineNumbersToolStripMenuItem
            // 
            this.ShowLineNumbersToolStripMenuItem.Checked = true;
            this.ShowLineNumbersToolStripMenuItem.CheckOnClick = true;
            this.ShowLineNumbersToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ShowLineNumbersToolStripMenuItem.Name = "ShowLineNumbersToolStripMenuItem";
            this.ShowLineNumbersToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.ShowLineNumbersToolStripMenuItem.Text = "Show Line Numbers";
            this.ShowLineNumbersToolStripMenuItem.Click += new System.EventHandler(this.ShowLineNumbersToolStripMenuItemClickEvent);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(177, 6);
            // 
            // UppercaseModeToolStripMenuItem
            // 
            this.UppercaseModeToolStripMenuItem.CheckOnClick = true;
            this.UppercaseModeToolStripMenuItem.Name = "UppercaseModeToolStripMenuItem";
            this.UppercaseModeToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.UppercaseModeToolStripMenuItem.Text = "Uppercase Mode";
            this.UppercaseModeToolStripMenuItem.Click += new System.EventHandler(this.UppercaseModeToolStripMenuItemClickEvent);
            // 
            // CallStackDataGridView
            // 
            this.CallStackDataGridView.AllowUserToAddRows = false;
            this.CallStackDataGridView.AllowUserToDeleteRows = false;
            this.CallStackDataGridView.AllowUserToResizeColumns = false;
            this.CallStackDataGridView.AllowUserToResizeRows = false;
            this.CallStackDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.CallStackDataGridView.BackgroundColor = System.Drawing.SystemColors.Window;
            this.CallStackDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.CallStackDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.CallStackDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.CallStackDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.CallStackDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.CallStackDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ActiveColumn,
            this.CurrentLineIconColumn,
            this.AddressColumn,
            this.FunctionColumn});
            this.CallStackDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CallStackDataGridView.Location = new System.Drawing.Point(0, 0);
            this.CallStackDataGridView.MultiSelect = false;
            this.CallStackDataGridView.Name = "CallStackDataGridView";
            this.CallStackDataGridView.ReadOnly = true;
            this.CallStackDataGridView.RowHeadersVisible = false;
            this.CallStackDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.CallStackDataGridView.ShowCellErrors = false;
            this.CallStackDataGridView.ShowCellToolTips = false;
            this.CallStackDataGridView.ShowEditingIcon = false;
            this.CallStackDataGridView.ShowRowErrors = false;
            this.CallStackDataGridView.Size = new System.Drawing.Size(586, 213);
            this.CallStackDataGridView.TabIndex = 2;
            this.CallStackDataGridView.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.CallStackDataGridViewDoubleClickEvent);
            this.CallStackDataGridView.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.CallStackDataGridViewCellMouseDownEvent);
            this.CallStackDataGridView.MouseClick += new System.Windows.Forms.MouseEventHandler(this.CallStackDataGridViewMouseClickEvent);
            // 
            // ActiveColumn
            // 
            this.ActiveColumn.HeaderText = "";
            this.ActiveColumn.Name = "ActiveColumn";
            this.ActiveColumn.ReadOnly = true;
            this.ActiveColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ActiveColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.ActiveColumn.Visible = false;
            // 
            // CurrentLineIconColumn
            // 
            this.CurrentLineIconColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.CurrentLineIconColumn.FillWeight = 1F;
            this.CurrentLineIconColumn.HeaderText = "";
            this.CurrentLineIconColumn.MinimumWidth = 24;
            this.CurrentLineIconColumn.Name = "CurrentLineIconColumn";
            this.CurrentLineIconColumn.ReadOnly = true;
            this.CurrentLineIconColumn.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.CurrentLineIconColumn.Width = 24;
            // 
            // AddressColumn
            // 
            this.AddressColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.AddressColumn.HeaderText = "Address";
            this.AddressColumn.Name = "AddressColumn";
            this.AddressColumn.ReadOnly = true;
            this.AddressColumn.Width = 73;
            // 
            // FunctionColumn
            // 
            this.FunctionColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.FunctionColumn.FillWeight = 101.5228F;
            this.FunctionColumn.HeaderText = "Function";
            this.FunctionColumn.MinimumWidth = 300;
            this.FunctionColumn.Name = "FunctionColumn";
            this.FunctionColumn.ReadOnly = true;
            this.FunctionColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.dataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewTextBoxColumn1.HeaderText = "Address";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn2.FillWeight = 101.5228F;
            this.dataGridViewTextBoxColumn2.HeaderText = "Function";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 300;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // CallStackView
            // 
            this.Controls.Add(this.CallStackDataGridView);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "CallStackView";
            this.Size = new System.Drawing.Size(586, 213);
            this.ContextMenuStrip.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.CallStackDataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ContextMenuStrip ContextMenuStrip;
        private System.Windows.Forms.DataGridView CallStackDataGridView;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem GoToSourceToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem ShowFilenameToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem ShowLineNumbersToolStripMenuItem;
		private System.Windows.Forms.ToolStripSeparator toolStripMenuItem3;
		private System.Windows.Forms.ToolStripMenuItem UppercaseModeToolStripMenuItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ActiveColumn;
        private System.Windows.Forms.DataGridViewImageColumn CurrentLineIconColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn AddressColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn FunctionColumn;
    }
}
