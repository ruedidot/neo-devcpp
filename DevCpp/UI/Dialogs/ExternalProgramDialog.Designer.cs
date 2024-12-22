namespace DevCpp.UI.Dialogs
{
    partial class ExternalProgramDialog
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ExternalProgramDialog));
			this.ExtensionText = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.ExternalProgramText = new System.Windows.Forms.TextBox();
			this.label4 = new System.Windows.Forms.Label();
			this.BrowseButton = new System.Windows.Forms.Button();
			this.OKButton = new DevCpp.UI.Controls.Generic.ButtonEx();
			this.CancelButton = new DevCpp.UI.Controls.Generic.ButtonEx();
			this.SuspendLayout();
			// 
			// ExtensionText
			// 
			this.ExtensionText.Location = new System.Drawing.Point(15, 25);
			this.ExtensionText.Name = "ExtensionText";
			this.ExtensionText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.ExtensionText.Size = new System.Drawing.Size(98, 22);
			this.ExtensionText.TabIndex = 0;
			this.ExtensionText.TextChanged += new System.EventHandler(this.InputTextChangedEvent);
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(12, 9);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(60, 13);
			this.label1.TabIndex = 1;
			this.label1.Text = "Extension:";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(12, 56);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(98, 13);
			this.label2.TabIndex = 2;
			this.label2.Text = "External program:";
			// 
			// ExternalProgramText
			// 
			this.ExternalProgramText.Location = new System.Drawing.Point(15, 72);
			this.ExternalProgramText.Name = "ExternalProgramText";
			this.ExternalProgramText.Size = new System.Drawing.Size(287, 22);
			this.ExternalProgramText.TabIndex = 3;
			this.ExternalProgramText.TextChanged += new System.EventHandler(this.InputTextChangedEvent);
			// 
			// label4
			// 
			this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.label4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.label4.Location = new System.Drawing.Point(-46, 110);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(445, 1);
			this.label4.TabIndex = 8;
			// 
			// BrowseButton
			// 
			this.BrowseButton.Image = global::DevCpp.Properties.Resources.explorer;
			this.BrowseButton.Location = new System.Drawing.Point(308, 72);
			this.BrowseButton.Name = "BrowseButton";
			this.BrowseButton.Size = new System.Drawing.Size(75, 23);
			this.BrowseButton.TabIndex = 9;
			this.BrowseButton.Text = "Browse";
			this.BrowseButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.BrowseButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.BrowseButton.UseVisualStyleBackColor = true;
			this.BrowseButton.Click += new System.EventHandler(this.BrowseButtonClickEvent);
			// 
			// OKButton
			// 
			this.OKButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.OKButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.OK;
			this.OKButton.Enabled = false;
			this.OKButton.Image = ((System.Drawing.Image)(resources.GetObject("OKButton.Image")));
			this.OKButton.Location = new System.Drawing.Point(227, 121);
			this.OKButton.Name = "OKButton";
			this.OKButton.Size = new System.Drawing.Size(75, 23);
			this.OKButton.TabIndex = 5;
			this.OKButton.Text = "OK";
			this.OKButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.OKButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.OKButton.UseVisualStyleBackColor = true;
			this.OKButton.Click += new System.EventHandler(this.OKButtonClickEvent);
			// 
			// CancelButton
			// 
			this.CancelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.CancelButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.Cancel;
			this.CancelButton.Image = ((System.Drawing.Image)(resources.GetObject("CancelButton.Image")));
			this.CancelButton.Location = new System.Drawing.Point(308, 121);
			this.CancelButton.Name = "CancelButton";
			this.CancelButton.Size = new System.Drawing.Size(75, 23);
			this.CancelButton.TabIndex = 4;
			this.CancelButton.Text = "Cancel";
			this.CancelButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.CancelButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.CancelButton.UseVisualStyleBackColor = true;
			this.CancelButton.Click += new System.EventHandler(this.CancelButtonClickEvent);
			// 
			// ExternalProgramDialog
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(395, 156);
			this.Controls.Add(this.BrowseButton);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.OKButton);
			this.Controls.Add(this.CancelButton);
			this.Controls.Add(this.ExternalProgramText);
			this.Controls.Add(this.ExtensionText);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.label2);
			this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "ExternalProgramDialog";
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Add External Program";
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox ExtensionText;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox ExternalProgramText;
        private DevCpp.UI.Controls.Generic.ButtonEx CancelButton;
        private DevCpp.UI.Controls.Generic.ButtonEx OKButton;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button BrowseButton;
    }
}