
namespace DevCpp.UI.Dialogs {
    partial class InsertResourceDialog {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InsertResourceDialog));
            this.label1 = new System.Windows.Forms.Label();
            this.ResourceGroupBox = new System.Windows.Forms.GroupBox();
            this.PreviewCheckBox = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.BrowseButton = new System.Windows.Forms.Button();
            this.NameIdTextBox = new System.Windows.Forms.TextBox();
            this.FilenameTextBox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.OKButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.CancelButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.PreviewGroupBox = new System.Windows.Forms.GroupBox();
            this.ResourceGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Location = new System.Drawing.Point(0, 188);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(445, 2);
            this.label1.TabIndex = 2;
            // 
            // ResourceGroupBox
            // 
            this.ResourceGroupBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.ResourceGroupBox.Controls.Add(this.PreviewCheckBox);
            this.ResourceGroupBox.Controls.Add(this.label4);
            this.ResourceGroupBox.Controls.Add(this.BrowseButton);
            this.ResourceGroupBox.Controls.Add(this.NameIdTextBox);
            this.ResourceGroupBox.Controls.Add(this.FilenameTextBox);
            this.ResourceGroupBox.Controls.Add(this.label3);
            this.ResourceGroupBox.Controls.Add(this.label2);
            this.ResourceGroupBox.Location = new System.Drawing.Point(9, 7);
            this.ResourceGroupBox.Name = "ResourceGroupBox";
            this.ResourceGroupBox.Size = new System.Drawing.Size(427, 172);
            this.ResourceGroupBox.TabIndex = 3;
            this.ResourceGroupBox.TabStop = false;
            this.ResourceGroupBox.Text = "Icon";
            // 
            // PreviewCheckBox
            // 
            this.PreviewCheckBox.AutoSize = true;
            this.PreviewCheckBox.Enabled = false;
            this.PreviewCheckBox.Location = new System.Drawing.Point(14, 144);
            this.PreviewCheckBox.Name = "PreviewCheckBox";
            this.PreviewCheckBox.Size = new System.Drawing.Size(65, 17);
            this.PreviewCheckBox.TabIndex = 7;
            this.PreviewCheckBox.Text = "&Preview";
            this.PreviewCheckBox.UseVisualStyleBackColor = true;
            this.PreviewCheckBox.CheckedChanged += new System.EventHandler(this.PreviewCheckBoxCheckedChangedEvent);
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(11, 84);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(348, 32);
            this.label4.TabIndex = 6;
            this.label4.Text = "(It must be a full path if the file is not in the current working directory)";
            // 
            // BrowseButton
            // 
            this.BrowseButton.Image = global::DevCpp.Properties.Resources.explorer;
            this.BrowseButton.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.BrowseButton.Location = new System.Drawing.Point(338, 115);
            this.BrowseButton.Name = "BrowseButton";
            this.BrowseButton.Size = new System.Drawing.Size(75, 23);
            this.BrowseButton.TabIndex = 5;
            this.BrowseButton.Text = "&Browse";
            this.BrowseButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.BrowseButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.BrowseButton.UseVisualStyleBackColor = true;
            this.BrowseButton.Click += new System.EventHandler(this.BrowseButtonClickEvent);
            // 
            // NameIdTextBox
            // 
            this.NameIdTextBox.Location = new System.Drawing.Point(14, 38);
            this.NameIdTextBox.Name = "NameIdTextBox";
            this.NameIdTextBox.Size = new System.Drawing.Size(193, 22);
            this.NameIdTextBox.TabIndex = 4;
            this.NameIdTextBox.TextChanged += new System.EventHandler(this.FilenameTextBoxTextChangedEvent);
            // 
            // FilenameTextBox
            // 
            this.FilenameTextBox.Location = new System.Drawing.Point(14, 116);
            this.FilenameTextBox.Name = "FilenameTextBox";
            this.FilenameTextBox.Size = new System.Drawing.Size(318, 22);
            this.FilenameTextBox.TabIndex = 3;
            this.FilenameTextBox.TextChanged += new System.EventHandler(this.FilenameTextBoxTextChangedEvent);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(11, 71);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Filename:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Name ID:";
            // 
            // OKButton
            // 
            this.OKButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.OKButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.OK;
            this.OKButton.Image = ((System.Drawing.Image)(resources.GetObject("OKButton.Image")));
            this.OKButton.Location = new System.Drawing.Point(280, 201);
            this.OKButton.Name = "OKButton";
            this.OKButton.Size = new System.Drawing.Size(75, 25);
            this.OKButton.TabIndex = 4;
            this.OKButton.Text = "&OK";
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
            this.CancelButton.Location = new System.Drawing.Point(361, 201);
            this.CancelButton.Name = "CancelButton";
            this.CancelButton.Size = new System.Drawing.Size(75, 25);
            this.CancelButton.TabIndex = 0;
            this.CancelButton.Text = "&Cancel";
            this.CancelButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.CancelButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.CancelButton.UseVisualStyleBackColor = true;
            this.CancelButton.Click += new System.EventHandler(this.CloseButtonClickEvent);
            // 
            // PreviewGroupBox
            // 
            this.PreviewGroupBox.Location = new System.Drawing.Point(445, 7);
            this.PreviewGroupBox.Name = "PreviewGroupBox";
            this.PreviewGroupBox.Size = new System.Drawing.Size(187, 172);
            this.PreviewGroupBox.TabIndex = 6;
            this.PreviewGroupBox.TabStop = false;
            this.PreviewGroupBox.Text = "Preview";
            // 
            // InsertResourceDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(444, 236);
            this.Controls.Add(this.PreviewGroupBox);
            this.Controls.Add(this.OKButton);
            this.Controls.Add(this.ResourceGroupBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.CancelButton);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "InsertResourceDialog";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Insert Resource";
            this.ResourceGroupBox.ResumeLayout(false);
            this.ResourceGroupBox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.Generic.ButtonEx CancelButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox ResourceGroupBox;
        private System.Windows.Forms.TextBox FilenameTextBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox NameIdTextBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button BrowseButton;
        private Controls.Generic.ButtonEx OKButton;
        private System.Windows.Forms.CheckBox PreviewCheckBox;
        private System.Windows.Forms.GroupBox PreviewGroupBox;
    }
}