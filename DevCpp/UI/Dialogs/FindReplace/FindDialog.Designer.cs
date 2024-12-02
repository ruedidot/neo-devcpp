namespace DevCpp.UI.Dialogs.FindReplace
{
    partial class FindDialog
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
            this.CloseButton = new System.Windows.Forms.Button();
            this.FindButton = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.TextFindComboBox = new System.Windows.Forms.ComboBox();
            this.OptionsGroupBox = new System.Windows.Forms.GroupBox();
            this.FindWholeWordsCheckBox = new System.Windows.Forms.CheckBox();
            this.FindCaseSensitiveCheckBox = new System.Windows.Forms.CheckBox();
            this.DirectionGroupBox = new System.Windows.Forms.GroupBox();
            this.BackwardRadioButton = new System.Windows.Forms.RadioButton();
            this.ForwardRadioButton = new System.Windows.Forms.RadioButton();
            this.ScopeGroupBox = new System.Windows.Forms.GroupBox();
            this.SelectionRadioButton = new System.Windows.Forms.RadioButton();
            this.GlobalRadioButton = new System.Windows.Forms.RadioButton();
            this.OriginGroupBox = new System.Windows.Forms.GroupBox();
            this.EntireScopeRadioButton = new System.Windows.Forms.RadioButton();
            this.FromCursorRadioButton = new System.Windows.Forms.RadioButton();
            this.FindTabControl = new System.Windows.Forms.TabControl();
            this.FindTabPage = new System.Windows.Forms.TabPage();
            this.FindInFilesTabPage = new System.Windows.Forms.TabPage();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.FindInFilesGlobalRadioButton = new System.Windows.Forms.RadioButton();
            this.FindInFilesOpenFilesRadioButton = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.TextFindInFilesComboBox = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.FindInFilesWholeWordsCheckBox = new System.Windows.Forms.CheckBox();
            this.FindInFilesCaseSensitiveCheckBox = new System.Windows.Forms.CheckBox();
            this.OptionsGroupBox.SuspendLayout();
            this.DirectionGroupBox.SuspendLayout();
            this.ScopeGroupBox.SuspendLayout();
            this.OriginGroupBox.SuspendLayout();
            this.FindTabControl.SuspendLayout();
            this.FindTabPage.SuspendLayout();
            this.FindInFilesTabPage.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // CloseButton
            // 
            this.CloseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.CloseButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CloseButton.Location = new System.Drawing.Point(270, 280);
            this.CloseButton.Name = "CloseButton";
            this.CloseButton.Size = new System.Drawing.Size(75, 23);
            this.CloseButton.TabIndex = 1;
            this.CloseButton.Text = "&Cancel";
            this.CloseButton.UseVisualStyleBackColor = true;
            this.CloseButton.Click += new System.EventHandler(this.CloseButtonClickEvent);
            // 
            // FindButton
            // 
            this.FindButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.FindButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.FindButton.Location = new System.Drawing.Point(189, 280);
            this.FindButton.Name = "FindButton";
            this.FindButton.Size = new System.Drawing.Size(75, 23);
            this.FindButton.TabIndex = 2;
            this.FindButton.Text = "&Find";
            this.FindButton.UseVisualStyleBackColor = true;
            this.FindButton.Click += new System.EventHandler(this.FindButtonClickEvent);
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label3.Location = new System.Drawing.Point(0, 267);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(360, 1);
            this.label3.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(9, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 13);
            this.label1.TabIndex = 14;
            this.label1.Text = "&Text to find";
            // 
            // TextFindComboBox
            // 
            this.TextFindComboBox.FormattingEnabled = true;
            this.TextFindComboBox.Location = new System.Drawing.Point(12, 28);
            this.TextFindComboBox.Name = "TextFindComboBox";
            this.TextFindComboBox.Size = new System.Drawing.Size(304, 21);
            this.TextFindComboBox.TabIndex = 15;
            // 
            // OptionsGroupBox
            // 
            this.OptionsGroupBox.Controls.Add(this.FindWholeWordsCheckBox);
            this.OptionsGroupBox.Controls.Add(this.FindCaseSensitiveCheckBox);
            this.OptionsGroupBox.Location = new System.Drawing.Point(12, 55);
            this.OptionsGroupBox.Name = "OptionsGroupBox";
            this.OptionsGroupBox.Size = new System.Drawing.Size(154, 75);
            this.OptionsGroupBox.TabIndex = 16;
            this.OptionsGroupBox.TabStop = false;
            this.OptionsGroupBox.Text = "Options";
            // 
            // FindWholeWordsCheckBox
            // 
            this.FindWholeWordsCheckBox.AutoSize = true;
            this.FindWholeWordsCheckBox.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.FindWholeWordsCheckBox.Location = new System.Drawing.Point(10, 44);
            this.FindWholeWordsCheckBox.Name = "FindWholeWordsCheckBox";
            this.FindWholeWordsCheckBox.Size = new System.Drawing.Size(120, 17);
            this.FindWholeWordsCheckBox.TabIndex = 1;
            this.FindWholeWordsCheckBox.Text = "&Whole words only";
            this.FindWholeWordsCheckBox.UseVisualStyleBackColor = true;
            // 
            // FindCaseSensitiveCheckBox
            // 
            this.FindCaseSensitiveCheckBox.AutoSize = true;
            this.FindCaseSensitiveCheckBox.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.FindCaseSensitiveCheckBox.Location = new System.Drawing.Point(10, 21);
            this.FindCaseSensitiveCheckBox.Name = "FindCaseSensitiveCheckBox";
            this.FindCaseSensitiveCheckBox.Size = new System.Drawing.Size(97, 17);
            this.FindCaseSensitiveCheckBox.TabIndex = 0;
            this.FindCaseSensitiveCheckBox.Text = "Case &sensitive";
            this.FindCaseSensitiveCheckBox.UseVisualStyleBackColor = true;
            // 
            // DirectionGroupBox
            // 
            this.DirectionGroupBox.Controls.Add(this.BackwardRadioButton);
            this.DirectionGroupBox.Controls.Add(this.ForwardRadioButton);
            this.DirectionGroupBox.Location = new System.Drawing.Point(172, 55);
            this.DirectionGroupBox.Name = "DirectionGroupBox";
            this.DirectionGroupBox.Size = new System.Drawing.Size(144, 75);
            this.DirectionGroupBox.TabIndex = 17;
            this.DirectionGroupBox.TabStop = false;
            this.DirectionGroupBox.Text = "Direction";
            // 
            // BackwardRadioButton
            // 
            this.BackwardRadioButton.AutoSize = true;
            this.BackwardRadioButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.BackwardRadioButton.Location = new System.Drawing.Point(10, 43);
            this.BackwardRadioButton.Name = "BackwardRadioButton";
            this.BackwardRadioButton.Size = new System.Drawing.Size(74, 17);
            this.BackwardRadioButton.TabIndex = 1;
            this.BackwardRadioButton.TabStop = true;
            this.BackwardRadioButton.Text = "Backward";
            this.BackwardRadioButton.UseVisualStyleBackColor = true;
            // 
            // ForwardRadioButton
            // 
            this.ForwardRadioButton.AutoSize = true;
            this.ForwardRadioButton.Checked = true;
            this.ForwardRadioButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.ForwardRadioButton.Location = new System.Drawing.Point(10, 21);
            this.ForwardRadioButton.Name = "ForwardRadioButton";
            this.ForwardRadioButton.Size = new System.Drawing.Size(68, 17);
            this.ForwardRadioButton.TabIndex = 0;
            this.ForwardRadioButton.TabStop = true;
            this.ForwardRadioButton.Text = "Forward";
            this.ForwardRadioButton.UseVisualStyleBackColor = true;
            // 
            // ScopeGroupBox
            // 
            this.ScopeGroupBox.Controls.Add(this.SelectionRadioButton);
            this.ScopeGroupBox.Controls.Add(this.GlobalRadioButton);
            this.ScopeGroupBox.Location = new System.Drawing.Point(12, 136);
            this.ScopeGroupBox.Name = "ScopeGroupBox";
            this.ScopeGroupBox.Size = new System.Drawing.Size(154, 75);
            this.ScopeGroupBox.TabIndex = 18;
            this.ScopeGroupBox.TabStop = false;
            this.ScopeGroupBox.Text = "Scope";
            // 
            // SelectionRadioButton
            // 
            this.SelectionRadioButton.AutoSize = true;
            this.SelectionRadioButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.SelectionRadioButton.Location = new System.Drawing.Point(10, 44);
            this.SelectionRadioButton.Name = "SelectionRadioButton";
            this.SelectionRadioButton.Size = new System.Drawing.Size(93, 17);
            this.SelectionRadioButton.TabIndex = 1;
            this.SelectionRadioButton.TabStop = true;
            this.SelectionRadioButton.Text = "Selected &only";
            this.SelectionRadioButton.UseVisualStyleBackColor = true;
            // 
            // GlobalRadioButton
            // 
            this.GlobalRadioButton.AutoSize = true;
            this.GlobalRadioButton.Checked = true;
            this.GlobalRadioButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.GlobalRadioButton.Location = new System.Drawing.Point(10, 21);
            this.GlobalRadioButton.Name = "GlobalRadioButton";
            this.GlobalRadioButton.Size = new System.Drawing.Size(59, 17);
            this.GlobalRadioButton.TabIndex = 0;
            this.GlobalRadioButton.TabStop = true;
            this.GlobalRadioButton.Text = "&Global";
            this.GlobalRadioButton.UseVisualStyleBackColor = true;
            // 
            // OriginGroupBox
            // 
            this.OriginGroupBox.Controls.Add(this.EntireScopeRadioButton);
            this.OriginGroupBox.Controls.Add(this.FromCursorRadioButton);
            this.OriginGroupBox.Location = new System.Drawing.Point(172, 136);
            this.OriginGroupBox.Name = "OriginGroupBox";
            this.OriginGroupBox.Size = new System.Drawing.Size(144, 75);
            this.OriginGroupBox.TabIndex = 19;
            this.OriginGroupBox.TabStop = false;
            this.OriginGroupBox.Text = "Origin";
            // 
            // EntireScopeRadioButton
            // 
            this.EntireScopeRadioButton.AutoSize = true;
            this.EntireScopeRadioButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.EntireScopeRadioButton.Location = new System.Drawing.Point(10, 44);
            this.EntireScopeRadioButton.Name = "EntireScopeRadioButton";
            this.EntireScopeRadioButton.Size = new System.Drawing.Size(88, 17);
            this.EntireScopeRadioButton.TabIndex = 1;
            this.EntireScopeRadioButton.TabStop = true;
            this.EntireScopeRadioButton.Text = "Entire scope";
            this.EntireScopeRadioButton.UseVisualStyleBackColor = true;
            // 
            // FromCursorRadioButton
            // 
            this.FromCursorRadioButton.AutoSize = true;
            this.FromCursorRadioButton.Checked = true;
            this.FromCursorRadioButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.FromCursorRadioButton.Location = new System.Drawing.Point(10, 21);
            this.FromCursorRadioButton.Name = "FromCursorRadioButton";
            this.FromCursorRadioButton.Size = new System.Drawing.Size(86, 17);
            this.FromCursorRadioButton.TabIndex = 0;
            this.FromCursorRadioButton.TabStop = true;
            this.FromCursorRadioButton.Text = "From cursor";
            this.FromCursorRadioButton.UseVisualStyleBackColor = true;
            // 
            // FindTabControl
            // 
            this.FindTabControl.Controls.Add(this.FindTabPage);
            this.FindTabControl.Controls.Add(this.FindInFilesTabPage);
            this.FindTabControl.Location = new System.Drawing.Point(12, 12);
            this.FindTabControl.Name = "FindTabControl";
            this.FindTabControl.SelectedIndex = 0;
            this.FindTabControl.Size = new System.Drawing.Size(335, 249);
            this.FindTabControl.TabIndex = 20;
            this.FindTabControl.SelectedIndexChanged += new System.EventHandler(this.FindTabControlSelectedIndexChangedEvent);
            // 
            // FindTabPage
            // 
            this.FindTabPage.Controls.Add(this.label1);
            this.FindTabPage.Controls.Add(this.TextFindComboBox);
            this.FindTabPage.Controls.Add(this.OriginGroupBox);
            this.FindTabPage.Controls.Add(this.ScopeGroupBox);
            this.FindTabPage.Controls.Add(this.DirectionGroupBox);
            this.FindTabPage.Controls.Add(this.OptionsGroupBox);
            this.FindTabPage.Location = new System.Drawing.Point(4, 22);
            this.FindTabPage.Name = "FindTabPage";
            this.FindTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.FindTabPage.Size = new System.Drawing.Size(327, 223);
            this.FindTabPage.TabIndex = 0;
            this.FindTabPage.Text = "Find";
            this.FindTabPage.UseVisualStyleBackColor = true;
            // 
            // FindInFilesTabPage
            // 
            this.FindInFilesTabPage.Controls.Add(this.groupBox2);
            this.FindInFilesTabPage.Controls.Add(this.label2);
            this.FindInFilesTabPage.Controls.Add(this.TextFindInFilesComboBox);
            this.FindInFilesTabPage.Controls.Add(this.groupBox1);
            this.FindInFilesTabPage.Location = new System.Drawing.Point(4, 22);
            this.FindInFilesTabPage.Name = "FindInFilesTabPage";
            this.FindInFilesTabPage.Size = new System.Drawing.Size(327, 223);
            this.FindInFilesTabPage.TabIndex = 1;
            this.FindInFilesTabPage.Text = "Find In Files";
            this.FindInFilesTabPage.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.FindInFilesGlobalRadioButton);
            this.groupBox2.Controls.Add(this.FindInFilesOpenFilesRadioButton);
            this.groupBox2.Location = new System.Drawing.Point(172, 55);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(144, 75);
            this.groupBox2.TabIndex = 20;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Where";
            // 
            // FindInFilesGlobalRadioButton
            // 
            this.FindInFilesGlobalRadioButton.AutoSize = true;
            this.FindInFilesGlobalRadioButton.Checked = true;
            this.FindInFilesGlobalRadioButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.FindInFilesGlobalRadioButton.Location = new System.Drawing.Point(10, 43);
            this.FindInFilesGlobalRadioButton.Name = "FindInFilesGlobalRadioButton";
            this.FindInFilesGlobalRadioButton.Size = new System.Drawing.Size(100, 17);
            this.FindInFilesGlobalRadioButton.TabIndex = 1;
            this.FindInFilesGlobalRadioButton.TabStop = true;
            this.FindInFilesGlobalRadioButton.Text = "Files in project";
            this.FindInFilesGlobalRadioButton.UseVisualStyleBackColor = true;
            // 
            // FindInFilesOpenFilesRadioButton
            // 
            this.FindInFilesOpenFilesRadioButton.AutoSize = true;
            this.FindInFilesOpenFilesRadioButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.FindInFilesOpenFilesRadioButton.Location = new System.Drawing.Point(10, 21);
            this.FindInFilesOpenFilesRadioButton.Name = "FindInFilesOpenFilesRadioButton";
            this.FindInFilesOpenFilesRadioButton.Size = new System.Drawing.Size(78, 17);
            this.FindInFilesOpenFilesRadioButton.TabIndex = 0;
            this.FindInFilesOpenFilesRadioButton.Text = "Open files";
            this.FindInFilesOpenFilesRadioButton.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(9, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 13);
            this.label2.TabIndex = 18;
            this.label2.Text = "&Text to find";
            // 
            // TextFindInFilesComboBox
            // 
            this.TextFindInFilesComboBox.FormattingEnabled = true;
            this.TextFindInFilesComboBox.Location = new System.Drawing.Point(12, 28);
            this.TextFindInFilesComboBox.Name = "TextFindInFilesComboBox";
            this.TextFindInFilesComboBox.Size = new System.Drawing.Size(304, 21);
            this.TextFindInFilesComboBox.TabIndex = 19;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.FindInFilesWholeWordsCheckBox);
            this.groupBox1.Controls.Add(this.FindInFilesCaseSensitiveCheckBox);
            this.groupBox1.Location = new System.Drawing.Point(12, 55);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(154, 75);
            this.groupBox1.TabIndex = 17;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Options";
            // 
            // FindInFilesWholeWordsCheckBox
            // 
            this.FindInFilesWholeWordsCheckBox.AutoSize = true;
            this.FindInFilesWholeWordsCheckBox.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.FindInFilesWholeWordsCheckBox.Location = new System.Drawing.Point(10, 44);
            this.FindInFilesWholeWordsCheckBox.Name = "FindInFilesWholeWordsCheckBox";
            this.FindInFilesWholeWordsCheckBox.Size = new System.Drawing.Size(120, 17);
            this.FindInFilesWholeWordsCheckBox.TabIndex = 1;
            this.FindInFilesWholeWordsCheckBox.Text = "&Whole words only";
            this.FindInFilesWholeWordsCheckBox.UseVisualStyleBackColor = true;
            // 
            // FindInFilesCaseSensitiveCheckBox
            // 
            this.FindInFilesCaseSensitiveCheckBox.AutoSize = true;
            this.FindInFilesCaseSensitiveCheckBox.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.FindInFilesCaseSensitiveCheckBox.Location = new System.Drawing.Point(10, 21);
            this.FindInFilesCaseSensitiveCheckBox.Name = "FindInFilesCaseSensitiveCheckBox";
            this.FindInFilesCaseSensitiveCheckBox.Size = new System.Drawing.Size(97, 17);
            this.FindInFilesCaseSensitiveCheckBox.TabIndex = 0;
            this.FindInFilesCaseSensitiveCheckBox.Text = "Case &sensitive";
            this.FindInFilesCaseSensitiveCheckBox.UseVisualStyleBackColor = true;
            // 
            // FindDialog
            // 
            this.AcceptButton = this.FindButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.CloseButton;
            this.ClientSize = new System.Drawing.Size(357, 315);
            this.Controls.Add(this.FindTabControl);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.FindButton);
            this.Controls.Add(this.CloseButton);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FindDialog";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Find Text";
            this.Activated += new System.EventHandler(this.FindDialogActivatedEvent);
            this.OptionsGroupBox.ResumeLayout(false);
            this.OptionsGroupBox.PerformLayout();
            this.DirectionGroupBox.ResumeLayout(false);
            this.DirectionGroupBox.PerformLayout();
            this.ScopeGroupBox.ResumeLayout(false);
            this.ScopeGroupBox.PerformLayout();
            this.OriginGroupBox.ResumeLayout(false);
            this.OriginGroupBox.PerformLayout();
            this.FindTabControl.ResumeLayout(false);
            this.FindTabPage.ResumeLayout(false);
            this.FindTabPage.PerformLayout();
            this.FindInFilesTabPage.ResumeLayout(false);
            this.FindInFilesTabPage.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button CloseButton;
        private System.Windows.Forms.Button FindButton;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox TextFindComboBox;
        private System.Windows.Forms.GroupBox OptionsGroupBox;
        private System.Windows.Forms.CheckBox FindWholeWordsCheckBox;
        private System.Windows.Forms.CheckBox FindCaseSensitiveCheckBox;
        private System.Windows.Forms.GroupBox DirectionGroupBox;
        private System.Windows.Forms.RadioButton BackwardRadioButton;
        private System.Windows.Forms.RadioButton ForwardRadioButton;
        private System.Windows.Forms.GroupBox ScopeGroupBox;
        private System.Windows.Forms.RadioButton SelectionRadioButton;
        private System.Windows.Forms.RadioButton GlobalRadioButton;
        private System.Windows.Forms.GroupBox OriginGroupBox;
        private System.Windows.Forms.RadioButton EntireScopeRadioButton;
        private System.Windows.Forms.RadioButton FromCursorRadioButton;
        private System.Windows.Forms.TabControl FindTabControl;
        private System.Windows.Forms.TabPage FindTabPage;
        private System.Windows.Forms.TabPage FindInFilesTabPage;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton FindInFilesGlobalRadioButton;
        private System.Windows.Forms.RadioButton FindInFilesOpenFilesRadioButton;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox TextFindInFilesComboBox;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox FindInFilesWholeWordsCheckBox;
        private System.Windows.Forms.CheckBox FindInFilesCaseSensitiveCheckBox;
    }
}