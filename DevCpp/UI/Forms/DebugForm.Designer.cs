using DevCpp.UI.Controls.Generic;

namespace DevCpp.UI.Forms
{
    partial class VariablesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VariablesForm));
            this.VariablesListView = new DevCpp.UI.Controls.Generic.ListViewEx();
            this.VariableColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ValueColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.CloseButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.SuspendLayout();
            // 
            // VariablesListView
            // 
            this.VariablesListView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.VariablesListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.VariableColumn,
            this.ValueColumn});
            this.VariablesListView.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.VariablesListView.FullRowSelect = true;
            this.VariablesListView.GridLines = true;
            this.VariablesListView.HideSelection = false;
            this.VariablesListView.Location = new System.Drawing.Point(2, 1);
            this.VariablesListView.MultiSelect = false;
            this.VariablesListView.Name = "VariablesListView";
            this.VariablesListView.OwnerDraw = true;
            this.VariablesListView.Size = new System.Drawing.Size(606, 346);
            this.VariablesListView.TabIndex = 1;
            this.VariablesListView.UseCompatibleStateImageBehavior = false;
            this.VariablesListView.View = System.Windows.Forms.View.Details;
            // 
            // VariableColumn
            // 
            this.VariableColumn.Text = "Variable";
            this.VariableColumn.Width = 120;
            // 
            // ValueColumn
            // 
            this.ValueColumn.Text = "Value";
            this.ValueColumn.Width = 394;
            // 
            // CloseButton
            // 
            this.CloseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.CloseButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.Close;
            this.CloseButton.Image = ((System.Drawing.Image)(resources.GetObject("CloseButton.Image")));
            this.CloseButton.Location = new System.Drawing.Point(526, 355);
            this.CloseButton.Name = "CloseButton";
            this.CloseButton.Size = new System.Drawing.Size(75, 23);
            this.CloseButton.TabIndex = 0;
            this.CloseButton.Text = "&Close";
            this.CloseButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.CloseButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.CloseButton.UseVisualStyleBackColor = true;
            this.CloseButton.Click += new System.EventHandler(this.CloseButtonClickEvent);
            // 
            // VariablesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(610, 387);
            this.Controls.Add(this.VariablesListView);
            this.Controls.Add(this.CloseButton);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "VariablesForm";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.Text = "System Information Window";
            this.Load += new System.EventHandler(this.DebugFormLoadEvent);
            this.ResumeLayout(false);

        }

        #endregion

        private ButtonEx CloseButton;
        private DevCpp.UI.Controls.Generic.ListViewEx VariablesListView;
        private System.Windows.Forms.ColumnHeader VariableColumn;
        private System.Windows.Forms.ColumnHeader ValueColumn;
    }
}