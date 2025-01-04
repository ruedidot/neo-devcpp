namespace DevCpp.UI.Dialogs
{
    partial class GoToFunctionDialog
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GoToFunctionDialog));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.CloseButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.label1 = new System.Windows.Forms.Label();
            this.SearchText = new System.Windows.Forms.TextBox();
            this.ImageList = new System.Windows.Forms.ImageList(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.FunctionDataGridView = new System.Windows.Forms.DataGridView();
            this.ScopeColumnHidden = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ScopeColumn = new System.Windows.Forms.DataGridViewImageColumn();
            this.TypeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FunctionColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LineColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.FunctionDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // CloseButton
            // 
            this.CloseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.CloseButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.Close;
            this.CloseButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CloseButton.Image = ((System.Drawing.Image)(resources.GetObject("CloseButton.Image")));
            this.CloseButton.Location = new System.Drawing.Point(638, 317);
            this.CloseButton.Name = "CloseButton";
            this.CloseButton.Size = new System.Drawing.Size(75, 23);
            this.CloseButton.TabIndex = 0;
            this.CloseButton.Text = "Close";
            this.CloseButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.CloseButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.CloseButton.UseVisualStyleBackColor = true;
            this.CloseButton.Click += new System.EventHandler(this.CloseButtonClickEvent);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Search for:";
            // 
            // SearchText
            // 
            this.SearchText.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.SearchText.Location = new System.Drawing.Point(93, 9);
            this.SearchText.Name = "SearchText";
            this.SearchText.Size = new System.Drawing.Size(620, 22);
            this.SearchText.TabIndex = 2;
            this.SearchText.TextChanged += new System.EventHandler(this.SearchTextTextChangedEvent);
            this.SearchText.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SearchTextKeyDownEvent);
            this.SearchText.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.SearchTextKeyPressEvent);
            // 
            // ImageList
            // 
            this.ImageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ImageList.ImageStream")));
            this.ImageList.TransparentColor = System.Drawing.Color.Magenta;
            this.ImageList.Images.SetKeyName(0, "class.bmp");
            this.ImageList.Images.SetKeyName(1, "var_private.bmp");
            this.ImageList.Images.SetKeyName(2, "var_protected.bmp");
            this.ImageList.Images.SetKeyName(3, "var_public.bmp");
            this.ImageList.Images.SetKeyName(4, "method_private.bmp");
            this.ImageList.Images.SetKeyName(5, "method_protected.bmp");
            this.ImageList.Images.SetKeyName(6, "method_public.bmp");
            this.ImageList.Images.SetKeyName(7, "method_inherited_protected.bmp");
            this.ImageList.Images.SetKeyName(8, "var_inherited_protected.bmp");
            this.ImageList.Images.SetKeyName(9, "method_inherited.bmp");
            this.ImageList.Images.SetKeyName(10, "var_inherited.bmp");
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label2.Location = new System.Drawing.Point(0, 304);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(724, 1);
            this.label2.TabIndex = 4;
            // 
            // FunctionDataGridView
            // 
            this.FunctionDataGridView.AllowUserToAddRows = false;
            this.FunctionDataGridView.AllowUserToDeleteRows = false;
            this.FunctionDataGridView.AllowUserToResizeColumns = false;
            this.FunctionDataGridView.AllowUserToResizeRows = false;
            this.FunctionDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.FunctionDataGridView.BackgroundColor = System.Drawing.SystemColors.Window;
            this.FunctionDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.FunctionDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.FunctionDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.FunctionDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.FunctionDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.FunctionDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ScopeColumnHidden,
            this.ScopeColumn,
            this.TypeColumn,
            this.FunctionColumn,
            this.LineColumn});
            this.FunctionDataGridView.EnableHeadersVisualStyles = false;
            this.FunctionDataGridView.Location = new System.Drawing.Point(15, 37);
            this.FunctionDataGridView.MultiSelect = false;
            this.FunctionDataGridView.Name = "FunctionDataGridView";
            this.FunctionDataGridView.ReadOnly = true;
            this.FunctionDataGridView.RowHeadersVisible = false;
            this.FunctionDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.FunctionDataGridView.ShowCellErrors = false;
            this.FunctionDataGridView.ShowCellToolTips = false;
            this.FunctionDataGridView.ShowEditingIcon = false;
            this.FunctionDataGridView.ShowRowErrors = false;
            this.FunctionDataGridView.Size = new System.Drawing.Size(698, 254);
            this.FunctionDataGridView.TabIndex = 5;
            this.FunctionDataGridView.MouseClick += new System.Windows.Forms.MouseEventHandler(this.FunctionDataGridViewMouseClickEvent);
            this.FunctionDataGridView.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.FunctionDataGridViewMouseDoubleClickEvent);
            // 
            // ScopeColumnHidden
            // 
            dataGridViewCellStyle2.NullValue = null;
            this.ScopeColumnHidden.DefaultCellStyle = dataGridViewCellStyle2;
            this.ScopeColumnHidden.Frozen = true;
            this.ScopeColumnHidden.HeaderText = "Scope";
            this.ScopeColumnHidden.Name = "ScopeColumnHidden";
            this.ScopeColumnHidden.ReadOnly = true;
            this.ScopeColumnHidden.Visible = false;
            // 
            // ScopeColumn
            // 
            this.ScopeColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.ScopeColumn.Frozen = true;
            this.ScopeColumn.HeaderText = "";
            this.ScopeColumn.MinimumWidth = 18;
            this.ScopeColumn.Name = "ScopeColumn";
            this.ScopeColumn.ReadOnly = true;
            this.ScopeColumn.Width = 18;
            // 
            // TypeColumn
            // 
            this.TypeColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.TypeColumn.Frozen = true;
            this.TypeColumn.HeaderText = "Type";
            this.TypeColumn.Name = "TypeColumn";
            this.TypeColumn.ReadOnly = true;
            this.TypeColumn.Width = 226;
            // 
            // FunctionColumn
            // 
            this.FunctionColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.FunctionColumn.HeaderText = "Function";
            this.FunctionColumn.Name = "FunctionColumn";
            this.FunctionColumn.ReadOnly = true;
            // 
            // LineColumn
            // 
            this.LineColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.LineColumn.HeaderText = "Line";
            this.LineColumn.Name = "LineColumn";
            this.LineColumn.ReadOnly = true;
            this.LineColumn.Width = 70;
            // 
            // GoToFunctionDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.CloseButton;
            this.ClientSize = new System.Drawing.Size(725, 352);
            this.Controls.Add(this.FunctionDataGridView);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.SearchText);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.CloseButton);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GoToFunctionDialog";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Go To Function";
            this.Shown += new System.EventHandler(this.GoToFunctionDialogShownEvent);
            ((System.ComponentModel.ISupportInitialize)(this.FunctionDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox SearchText;
        private System.Windows.Forms.Label label2;
		private System.Windows.Forms.ImageList ImageList;
		private System.Windows.Forms.DataGridView FunctionDataGridView;
        private Controls.Generic.ButtonEx CloseButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn ScopeColumnHidden;
        private System.Windows.Forms.DataGridViewImageColumn ScopeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TypeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn FunctionColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn LineColumn;
    }
}