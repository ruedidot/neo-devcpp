namespace DevCpp.UI.Dialogs
{
    partial class RemoveFromProjectDialog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RemoveFromProjectDialog));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.CancelButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.OKButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.UnitsDataGridView = new System.Windows.Forms.DataGridView();
            this.FilenameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PathColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.UnitsDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label2.Name = "label2";
            // 
            // CancelButton
            // 
            resources.ApplyResources(this.CancelButton, "CancelButton");
            this.CancelButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.Cancel;
            this.CancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CancelButton.Name = "CancelButton";
            this.CancelButton.Click += new System.EventHandler(this.CancelButtonClickEvent);
            // 
            // OKButton
            // 
            resources.ApplyResources(this.OKButton, "OKButton");
            this.OKButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.OK;
            this.OKButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.OKButton.Name = "OKButton";
            this.OKButton.Click += new System.EventHandler(this.OKButtonClickEvent);
            // 
            // UnitsDataGridView
            // 
            this.UnitsDataGridView.AllowUserToAddRows = false;
            this.UnitsDataGridView.AllowUserToDeleteRows = false;
            this.UnitsDataGridView.AllowUserToResizeRows = false;
            resources.ApplyResources(this.UnitsDataGridView, "UnitsDataGridView");
            this.UnitsDataGridView.BackgroundColor = System.Drawing.SystemColors.Window;
            this.UnitsDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.UnitsDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.UnitsDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.UnitsDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.UnitsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.UnitsDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.FilenameColumn,
            this.PathColumn});
            this.UnitsDataGridView.Name = "UnitsDataGridView";
            this.UnitsDataGridView.ReadOnly = true;
            this.UnitsDataGridView.RowHeadersVisible = false;
            this.UnitsDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.UnitsDataGridView.ShowCellErrors = false;
            this.UnitsDataGridView.ShowCellToolTips = false;
            this.UnitsDataGridView.ShowEditingIcon = false;
            this.UnitsDataGridView.ShowRowErrors = false;
            // 
            // FilenameColumn
            // 
            this.FilenameColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.FilenameColumn.FillWeight = 60F;
            resources.ApplyResources(this.FilenameColumn, "FilenameColumn");
            this.FilenameColumn.Name = "FilenameColumn";
            this.FilenameColumn.ReadOnly = true;
            // 
            // PathColumn
            // 
            this.PathColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            resources.ApplyResources(this.PathColumn, "PathColumn");
            this.PathColumn.Name = "PathColumn";
            this.PathColumn.ReadOnly = true;
            // 
            // RemoveFromProjectDialog
            // 
            this.AcceptButton = this.CancelButton;
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.UnitsDataGridView);
            this.Controls.Add(this.OKButton);
            this.Controls.Add(this.CancelButton);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RemoveFromProjectDialog";
            this.ShowInTaskbar = false;
            this.Shown += new System.EventHandler(this.RemoveFromProjectDialogShownEvent);
            ((System.ComponentModel.ISupportInitialize)(this.UnitsDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private DevCpp.UI.Controls.Generic.ButtonEx CancelButton;
        private Controls.Generic.ButtonEx OKButton;
        private System.Windows.Forms.DataGridView UnitsDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn FilenameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn PathColumn;
    }
}