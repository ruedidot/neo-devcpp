namespace DevCpp.UI.Dialogs.Wizard
{
    partial class FirstTimeConfigurationDialog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FirstTimeConfigurationDialog));
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.UpperCaseMenuCheckBox = new System.Windows.Forms.CheckBox();
            this.DelphiStyleCheckBox = new System.Windows.Forms.CheckBox();
            this.DevThemeComboBox = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.SamplePictureBox = new System.Windows.Forms.PictureBox();
            this.OKButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.CancelButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.ConfirmApplicationExitCheckBox = new System.Windows.Forms.CheckBox();
            this.ShowTipsAtStartupCheckBox = new System.Windows.Forms.CheckBox();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SamplePictureBox)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.UpperCaseMenuCheckBox);
            this.groupBox2.Controls.Add(this.DelphiStyleCheckBox);
            this.groupBox2.Controls.Add(this.DevThemeComboBox);
            resources.ApplyResources(this.groupBox2, "groupBox2");
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.TabStop = false;
            // 
            // UpperCaseMenuCheckBox
            // 
            resources.ApplyResources(this.UpperCaseMenuCheckBox, "UpperCaseMenuCheckBox");
            this.UpperCaseMenuCheckBox.Checked = true;
            this.UpperCaseMenuCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.UpperCaseMenuCheckBox.Name = "UpperCaseMenuCheckBox";
            this.UpperCaseMenuCheckBox.UseVisualStyleBackColor = true;
            this.UpperCaseMenuCheckBox.CheckedChanged += new System.EventHandler(this.UpperCaseMenuCheckBoxCheckedChangedEvent);
            // 
            // DelphiStyleCheckBox
            // 
            resources.ApplyResources(this.DelphiStyleCheckBox, "DelphiStyleCheckBox");
            this.DelphiStyleCheckBox.Checked = true;
            this.DelphiStyleCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.DelphiStyleCheckBox.Name = "DelphiStyleCheckBox";
            this.DelphiStyleCheckBox.UseVisualStyleBackColor = true;
            this.DelphiStyleCheckBox.CheckedChanged += new System.EventHandler(this.DelphiStyleCheckBoxCheckedChangedEvent);
            // 
            // DevThemeComboBox
            // 
            this.DevThemeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.DevThemeComboBox.FormattingEnabled = true;
            this.DevThemeComboBox.Items.AddRange(new object[] {
            resources.GetString("DevThemeComboBox.Items")});
            resources.ApplyResources(this.DevThemeComboBox, "DevThemeComboBox");
            this.DevThemeComboBox.Name = "DevThemeComboBox";
            this.DevThemeComboBox.SelectedIndexChanged += new System.EventHandler(this.DevThemeComboBoxSelectedIndexChangedEvent);
            // 
            // label2
            // 
            this.label2.ForeColor = System.Drawing.Color.Red;
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label3.Name = "label3";
            // 
            // SamplePictureBox
            // 
            this.SamplePictureBox.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            resources.ApplyResources(this.SamplePictureBox, "SamplePictureBox");
            this.SamplePictureBox.Name = "SamplePictureBox";
            this.SamplePictureBox.TabStop = false;
            // 
            // OKButton
            // 
            this.OKButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.OK;
            resources.ApplyResources(this.OKButton, "OKButton");
            this.OKButton.Name = "OKButton";
            this.OKButton.UseVisualStyleBackColor = true;
            this.OKButton.Click += new System.EventHandler(this.OKButtonClickEvent);
            // 
            // CancelButton
            // 
            this.CancelButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.Cancel;
            resources.ApplyResources(this.CancelButton, "CancelButton");
            this.CancelButton.Name = "CancelButton";
            this.CancelButton.UseVisualStyleBackColor = true;
            this.CancelButton.Click += new System.EventHandler(this.CancelButtonClickEvent);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.ConfirmApplicationExitCheckBox);
            this.groupBox1.Controls.Add(this.ShowTipsAtStartupCheckBox);
            resources.ApplyResources(this.groupBox1, "groupBox1");
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.TabStop = false;
            // 
            // ConfirmApplicationExitCheckBox
            // 
            resources.ApplyResources(this.ConfirmApplicationExitCheckBox, "ConfirmApplicationExitCheckBox");
            this.ConfirmApplicationExitCheckBox.Checked = true;
            this.ConfirmApplicationExitCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ConfirmApplicationExitCheckBox.Name = "ConfirmApplicationExitCheckBox";
            this.ConfirmApplicationExitCheckBox.UseVisualStyleBackColor = true;
            // 
            // ShowTipsAtStartupCheckBox
            // 
            resources.ApplyResources(this.ShowTipsAtStartupCheckBox, "ShowTipsAtStartupCheckBox");
            this.ShowTipsAtStartupCheckBox.Checked = true;
            this.ShowTipsAtStartupCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ShowTipsAtStartupCheckBox.Name = "ShowTipsAtStartupCheckBox";
            this.ShowTipsAtStartupCheckBox.UseVisualStyleBackColor = true;
            // 
            // FirstTimeConfigurationDialog
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            resources.ApplyResources(this, "$this");
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.CancelButton);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.OKButton);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.SamplePictureBox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FirstTimeConfigurationDialog";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FirstTimeConfigurationDialogClosingEvent);
            this.Shown += new System.EventHandler(this.FirstTimeConfigurationDialogShownEvent);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SamplePictureBox)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox SamplePictureBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox DelphiStyleCheckBox;
        private System.Windows.Forms.ComboBox DevThemeComboBox;
        private System.Windows.Forms.Label label2;
        private Controls.Generic.ButtonEx OKButton;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox UpperCaseMenuCheckBox;
        private Controls.Generic.ButtonEx CancelButton;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox ShowTipsAtStartupCheckBox;
        private System.Windows.Forms.CheckBox ConfirmApplicationExitCheckBox;
    }
}