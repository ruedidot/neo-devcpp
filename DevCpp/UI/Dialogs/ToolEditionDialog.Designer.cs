namespace DevCpp.UI.Dialogs
{
    partial class ToolEditionDialog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ToolEditionDialog));
            this.CancelButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.OKButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.label1 = new System.Windows.Forms.Label();
            this.TitleText = new System.Windows.Forms.TextBox();
            this.ProgramText = new System.Windows.Forms.TextBox();
            this.WorkingDirText = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.ParametersText = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.InvokeText = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.MacroList = new System.Windows.Forms.ListBox();
            this.DescriptionText = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.HelpButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.WorkingDirButton = new System.Windows.Forms.Button();
            this.ProgramButton = new System.Windows.Forms.Button();
            this.InsertMacroButton = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // CancelButton
            // 
            this.CancelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.CancelButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.Cancel;
            this.CancelButton.Image = ((System.Drawing.Image)(resources.GetObject("CancelButton.Image")));
            this.CancelButton.Location = new System.Drawing.Point(286, 307);
            this.CancelButton.Name = "CancelButton";
            this.CancelButton.Size = new System.Drawing.Size(75, 23);
            this.CancelButton.TabIndex = 1;
            this.CancelButton.Text = "Cancel";
            this.CancelButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.CancelButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.CancelButton.UseVisualStyleBackColor = true;
            this.CancelButton.Click += new System.EventHandler(this.CancelButtonClickEvent);
            // 
            // OKButton
            // 
            this.OKButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.OKButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.OK;
            this.OKButton.Enabled = false;
            this.OKButton.Image = ((System.Drawing.Image)(resources.GetObject("OKButton.Image")));
            this.OKButton.Location = new System.Drawing.Point(205, 307);
            this.OKButton.Name = "OKButton";
            this.OKButton.Size = new System.Drawing.Size(75, 23);
            this.OKButton.TabIndex = 2;
            this.OKButton.Text = "OK";
            this.OKButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.OKButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.OKButton.UseVisualStyleBackColor = true;
            this.OKButton.Click += new System.EventHandler(this.OKButtonClickEvent);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Title";
            // 
            // TitleText
            // 
            this.TitleText.Location = new System.Drawing.Point(120, 12);
            this.TitleText.Name = "TitleText";
            this.TitleText.Size = new System.Drawing.Size(322, 22);
            this.TitleText.TabIndex = 4;
            this.TitleText.TextChanged += new System.EventHandler(this.TitleTextChangedEvent);
            // 
            // ProgramText
            // 
            this.ProgramText.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.ProgramText.Location = new System.Drawing.Point(120, 38);
            this.ProgramText.Name = "ProgramText";
            this.ProgramText.ShortcutsEnabled = false;
            this.ProgramText.Size = new System.Drawing.Size(292, 22);
            this.ProgramText.TabIndex = 5;
            this.ProgramText.WordWrap = false;
            // 
            // WorkingDirText
            // 
            this.WorkingDirText.Location = new System.Drawing.Point(120, 64);
            this.WorkingDirText.Name = "WorkingDirText";
            this.WorkingDirText.Size = new System.Drawing.Size(292, 22);
            this.WorkingDirText.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Program";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 67);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Working Directory";
            // 
            // ParametersText
            // 
            this.ParametersText.Location = new System.Drawing.Point(120, 90);
            this.ParametersText.Name = "ParametersText";
            this.ParametersText.Size = new System.Drawing.Size(322, 22);
            this.ParametersText.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 93);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(63, 13);
            this.label4.TabIndex = 10;
            this.label4.Text = "Parameters";
            // 
            // InvokeText
            // 
            this.InvokeText.Location = new System.Drawing.Point(15, 123);
            this.InvokeText.Name = "InvokeText";
            this.InvokeText.ReadOnly = true;
            this.InvokeText.Size = new System.Drawing.Size(427, 22);
            this.InvokeText.TabIndex = 11;
            this.InvokeText.TabStop = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 167);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(93, 13);
            this.label5.TabIndex = 12;
            this.label5.Text = "Available Macros";
            // 
            // MacroList
            // 
            this.MacroList.FormattingEnabled = true;
            this.MacroList.IntegralHeight = false;
            this.MacroList.Location = new System.Drawing.Point(15, 183);
            this.MacroList.Name = "MacroList";
            this.MacroList.Size = new System.Drawing.Size(184, 98);
            this.MacroList.TabIndex = 13;
            this.MacroList.SelectedIndexChanged += new System.EventHandler(this.MacroListSelectedIndexChanged);
            this.MacroList.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.MacroListFormat);
            // 
            // DescriptionText
            // 
            this.DescriptionText.Enabled = false;
            this.DescriptionText.Location = new System.Drawing.Point(205, 183);
            this.DescriptionText.Multiline = true;
            this.DescriptionText.Name = "DescriptionText";
            this.DescriptionText.ReadOnly = true;
            this.DescriptionText.Size = new System.Drawing.Size(237, 69);
            this.DescriptionText.TabIndex = 15;
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label6.Location = new System.Drawing.Point(0, 294);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(455, 1);
            this.label6.TabIndex = 16;
            // 
            // HelpButton
            // 
            this.HelpButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.HelpButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.Help;
            this.HelpButton.Image = ((System.Drawing.Image)(resources.GetObject("HelpButton.Image")));
            this.HelpButton.Location = new System.Drawing.Point(367, 307);
            this.HelpButton.Name = "HelpButton";
            this.HelpButton.Size = new System.Drawing.Size(75, 23);
            this.HelpButton.TabIndex = 0;
            this.HelpButton.Text = "Help";
            this.HelpButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.HelpButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.HelpButton.UseVisualStyleBackColor = true;
            this.HelpButton.Click += new System.EventHandler(this.HelpButtonClickEvent);
            // 
            // WorkingDirButton
            // 
            this.WorkingDirButton.Image = global::DevCpp.Properties.Resources.explorer;
            this.WorkingDirButton.Location = new System.Drawing.Point(418, 64);
            this.WorkingDirButton.Name = "WorkingDirButton";
            this.WorkingDirButton.Size = new System.Drawing.Size(24, 23);
            this.WorkingDirButton.TabIndex = 18;
            this.WorkingDirButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.WorkingDirButton.UseVisualStyleBackColor = true;
            this.WorkingDirButton.Click += new System.EventHandler(this.WorkingDirButtonClickEvent);
            // 
            // ProgramButton
            // 
            this.ProgramButton.Image = global::DevCpp.Properties.Resources.explorer;
            this.ProgramButton.Location = new System.Drawing.Point(418, 37);
            this.ProgramButton.Name = "ProgramButton";
            this.ProgramButton.Size = new System.Drawing.Size(24, 23);
            this.ProgramButton.TabIndex = 17;
            this.ProgramButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.ProgramButton.UseVisualStyleBackColor = true;
            this.ProgramButton.Click += new System.EventHandler(this.ProgramButtonClickEvent);
            // 
            // InsertMacroButton
            // 
            this.InsertMacroButton.Image = global::DevCpp.Properties.Resources.macro;
            this.InsertMacroButton.Location = new System.Drawing.Point(205, 258);
            this.InsertMacroButton.Name = "InsertMacroButton";
            this.InsertMacroButton.Size = new System.Drawing.Size(106, 23);
            this.InsertMacroButton.TabIndex = 14;
            this.InsertMacroButton.Text = "Insert Macro";
            this.InsertMacroButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.InsertMacroButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.InsertMacroButton.UseVisualStyleBackColor = true;
            this.InsertMacroButton.Click += new System.EventHandler(this.InsertMacroButtonClickEvent);
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label7.Location = new System.Drawing.Point(15, 157);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(427, 1);
            this.label7.TabIndex = 19;
            // 
            // ToolEditionDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(454, 342);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.WorkingDirButton);
            this.Controls.Add(this.ProgramButton);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.DescriptionText);
            this.Controls.Add(this.InsertMacroButton);
            this.Controls.Add(this.MacroList);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.InvokeText);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.ParametersText);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.WorkingDirText);
            this.Controls.Add(this.ProgramText);
            this.Controls.Add(this.TitleText);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.OKButton);
            this.Controls.Add(this.CancelButton);
            this.Controls.Add(this.HelpButton);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ToolEditionDialog";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Edit Tool Entry";
            this.Shown += new System.EventHandler(this.ToolEditionDialogShownEvent);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevCpp.UI.Controls.Generic.ButtonEx HelpButton;
        private DevCpp.UI.Controls.Generic.ButtonEx CancelButton;
        private DevCpp.UI.Controls.Generic.ButtonEx OKButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TitleText;
        private System.Windows.Forms.TextBox ProgramText;
        private System.Windows.Forms.TextBox WorkingDirText;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox ParametersText;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox InvokeText;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ListBox MacroList;
        private System.Windows.Forms.Button InsertMacroButton;
        private System.Windows.Forms.TextBox DescriptionText;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button ProgramButton;
        private System.Windows.Forms.Button WorkingDirButton;
        private System.Windows.Forms.Label label7;
    }
}