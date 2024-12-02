namespace DevCpp.UI.Dialogs
{
    partial class ImportLegacyDevCppDialog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImportLegacyDevCppDialog));
            this.label1 = new System.Windows.Forms.Label();
            this.ImportButton = new System.Windows.Forms.Button();
            this.CancelButton = new System.Windows.Forms.Button();
            this.DevCppFilenameTextBox = new System.Windows.Forms.TextBox();
            this.BrowseButton = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.DevCppProjectTextBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.ImportVirtualFoldersCheckBox = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // ImportButton
            // 
            resources.ApplyResources(this.ImportButton, "ImportButton");
            this.ImportButton.Name = "ImportButton";
            this.ImportButton.UseVisualStyleBackColor = true;
            this.ImportButton.Click += new System.EventHandler(this.ImportButtonClickEvent);
            // 
            // CancelButton
            // 
            resources.ApplyResources(this.CancelButton, "CancelButton");
            this.CancelButton.Name = "CancelButton";
            this.CancelButton.UseVisualStyleBackColor = true;
            this.CancelButton.Click += new System.EventHandler(this.CancelButtonClickEvent);
            // 
            // DevCppFilenameTextBox
            // 
            resources.ApplyResources(this.DevCppFilenameTextBox, "DevCppFilenameTextBox");
            this.DevCppFilenameTextBox.Name = "DevCppFilenameTextBox";
            // 
            // BrowseButton
            // 
            this.BrowseButton.Image = global::DevCpp.Properties.Resources.explorer;
            resources.ApplyResources(this.BrowseButton, "BrowseButton");
            this.BrowseButton.Name = "BrowseButton";
            this.BrowseButton.UseVisualStyleBackColor = true;
            this.BrowseButton.Click += new System.EventHandler(this.BrowseButtonClickEvent);
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // DevCppProjectTextBox
            // 
            resources.ApplyResources(this.DevCppProjectTextBox, "DevCppProjectTextBox");
            this.DevCppProjectTextBox.Name = "DevCppProjectTextBox";
            this.DevCppProjectTextBox.TextChanged += new System.EventHandler(this.DevCppProjectTextBoxTextChangedEvent);
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label4.Name = "label4";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // ImportVirtualFoldersCheckBox
            // 
            resources.ApplyResources(this.ImportVirtualFoldersCheckBox, "ImportVirtualFoldersCheckBox");
            this.ImportVirtualFoldersCheckBox.Checked = true;
            this.ImportVirtualFoldersCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ImportVirtualFoldersCheckBox.Name = "ImportVirtualFoldersCheckBox";
            this.ImportVirtualFoldersCheckBox.UseVisualStyleBackColor = true;
            // 
            // ImportLegacyDevCppDialog
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.ImportVirtualFoldersCheckBox);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.DevCppProjectTextBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.BrowseButton);
            this.Controls.Add(this.DevCppFilenameTextBox);
            this.Controls.Add(this.CancelButton);
            this.Controls.Add(this.ImportButton);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label5);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ImportLegacyDevCppDialog";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button ImportButton;
        private System.Windows.Forms.Button CancelButton;
        private System.Windows.Forms.TextBox DevCppFilenameTextBox;
        private System.Windows.Forms.Button BrowseButton;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox DevCppProjectTextBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox ImportVirtualFoldersCheckBox;
    }
}