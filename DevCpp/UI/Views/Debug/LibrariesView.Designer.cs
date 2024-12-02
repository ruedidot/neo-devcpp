namespace DevCpp.UI.Views
{
    partial class LibrariesView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LibrariesView));
            this.LibraryDataGridView = new System.Windows.Forms.DataGridView();
            this.LibraryIconColumn = new System.Windows.Forms.DataGridViewImageColumn();
            this.NameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PathColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SymbolsLoadedColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ImageList = new System.Windows.Forms.ImageList(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.LibraryDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // LibraryDataGridView
            // 
            this.LibraryDataGridView.AllowUserToAddRows = false;
            this.LibraryDataGridView.AllowUserToDeleteRows = false;
            this.LibraryDataGridView.AllowUserToResizeColumns = false;
            this.LibraryDataGridView.AllowUserToResizeRows = false;
            this.LibraryDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.LibraryDataGridView.BackgroundColor = System.Drawing.SystemColors.Window;
            this.LibraryDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.LibraryDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.LibraryDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.LibraryDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.LibraryDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.LibraryDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.LibraryIconColumn,
            this.NameColumn,
            this.PathColumn,
            this.SymbolsLoadedColumn});
            this.LibraryDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LibraryDataGridView.GridColor = System.Drawing.SystemColors.ControlLight;
            this.LibraryDataGridView.Location = new System.Drawing.Point(0, 0);
            this.LibraryDataGridView.MultiSelect = false;
            this.LibraryDataGridView.Name = "LibraryDataGridView";
            this.LibraryDataGridView.ReadOnly = true;
            this.LibraryDataGridView.RowHeadersVisible = false;
            this.LibraryDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.LibraryDataGridView.ShowCellErrors = false;
            this.LibraryDataGridView.ShowCellToolTips = false;
            this.LibraryDataGridView.ShowEditingIcon = false;
            this.LibraryDataGridView.ShowRowErrors = false;
            this.LibraryDataGridView.Size = new System.Drawing.Size(586, 213);
            this.LibraryDataGridView.TabIndex = 2;
            // 
            // LibraryIconColumn
            // 
            this.LibraryIconColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.LibraryIconColumn.FillWeight = 1F;
            this.LibraryIconColumn.HeaderText = "";
            this.LibraryIconColumn.MinimumWidth = 24;
            this.LibraryIconColumn.Name = "LibraryIconColumn";
            this.LibraryIconColumn.ReadOnly = true;
            this.LibraryIconColumn.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.LibraryIconColumn.Width = 24;
            // 
            // NameColumn
            // 
            this.NameColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.NameColumn.HeaderText = "Name";
            this.NameColumn.Name = "NameColumn";
            this.NameColumn.ReadOnly = true;
            this.NameColumn.Width = 61;
            // 
            // PathColumn
            // 
            this.PathColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.PathColumn.FillWeight = 101.5228F;
            this.PathColumn.HeaderText = "Path";
            this.PathColumn.MinimumWidth = 300;
            this.PathColumn.Name = "PathColumn";
            this.PathColumn.ReadOnly = true;
            this.PathColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // SymbolsLoadedColumn
            // 
            this.SymbolsLoadedColumn.HeaderText = "Symbols Loaded";
            this.SymbolsLoadedColumn.Name = "SymbolsLoadedColumn";
            this.SymbolsLoadedColumn.ReadOnly = true;
            // 
            // ImageList
            // 
            this.ImageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ImageList.ImageStream")));
            this.ImageList.TransparentColor = System.Drawing.Color.Transparent;
            this.ImageList.Images.SetKeyName(0, "compile.png");
            // 
            // LibrariesView
            // 
            this.Controls.Add(this.LibraryDataGridView);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "LibrariesView";
            this.Size = new System.Drawing.Size(586, 213);
            ((System.ComponentModel.ISupportInitialize)(this.LibraryDataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView LibraryDataGridView;
		private System.Windows.Forms.ImageList ImageList;
		private System.Windows.Forms.DataGridViewImageColumn LibraryIconColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn NameColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn PathColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn SymbolsLoadedColumn;
	}
}
