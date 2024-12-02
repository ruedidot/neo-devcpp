namespace DevCpp.UI.Dialogs
{
    partial class ReplaceDialog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReplaceDialog));
            this.ReplaceAllButton = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.ReplaceButton = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.EntireScopeRadioButton = new System.Windows.Forms.RadioButton();
            this.FromCursorRadioButton = new System.Windows.Forms.RadioButton();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.SelectionRadioButton = new System.Windows.Forms.RadioButton();
            this.GlobalRadioButton = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.BackwardRadioButton = new System.Windows.Forms.RadioButton();
            this.ForwardRadioButton = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.WholeWordsCheckBox = new System.Windows.Forms.CheckBox();
            this.CaseSensitiveCheckBox = new System.Windows.Forms.CheckBox();
            this.SearchTextComboBox = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ReplaceTextComboBox = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.FindNextButton = new System.Windows.Forms.Button();
            this.CloseButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ReplaceAllButton
            // 
            this.ReplaceAllButton.Location = new System.Drawing.Point(93, 283);
            this.ReplaceAllButton.Name = "ReplaceAllButton";
            this.ReplaceAllButton.Size = new System.Drawing.Size(75, 23);
            this.ReplaceAllButton.TabIndex = 2;
            this.ReplaceAllButton.Text = "Replace &All";
            this.ReplaceAllButton.UseVisualStyleBackColor = true;
            this.ReplaceAllButton.Click += new System.EventHandler(this.ReplaceAllButtonClickEvent);
            // 
            // label3
            // 
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label3.Location = new System.Drawing.Point(-2, 242);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(335, 1);
            this.label3.TabIndex = 3;
            // 
            // ReplaceButton
            // 
            this.ReplaceButton.Location = new System.Drawing.Point(12, 283);
            this.ReplaceButton.Name = "ReplaceButton";
            this.ReplaceButton.Size = new System.Drawing.Size(75, 23);
            this.ReplaceButton.TabIndex = 4;
            this.ReplaceButton.Text = "&Replace";
            this.ReplaceButton.UseVisualStyleBackColor = true;
            this.ReplaceButton.Click += new System.EventHandler(this.ReplaceButtonClickEvent);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.EntireScopeRadioButton);
            this.groupBox4.Controls.Add(this.FromCursorRadioButton);
            this.groupBox4.Location = new System.Drawing.Point(165, 157);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(150, 75);
            this.groupBox4.TabIndex = 11;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Origin";
            // 
            // EntireScopeRadioButton
            // 
            this.EntireScopeRadioButton.AutoSize = true;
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
            this.FromCursorRadioButton.Location = new System.Drawing.Point(10, 21);
            this.FromCursorRadioButton.Name = "FromCursorRadioButton";
            this.FromCursorRadioButton.Size = new System.Drawing.Size(86, 17);
            this.FromCursorRadioButton.TabIndex = 0;
            this.FromCursorRadioButton.TabStop = true;
            this.FromCursorRadioButton.Text = "From cursor";
            this.FromCursorRadioButton.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.SelectionRadioButton);
            this.groupBox3.Controls.Add(this.GlobalRadioButton);
            this.groupBox3.Location = new System.Drawing.Point(12, 157);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(144, 75);
            this.groupBox3.TabIndex = 10;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Scope";
            // 
            // SelectionRadioButton
            // 
            this.SelectionRadioButton.AutoSize = true;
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
            this.GlobalRadioButton.Location = new System.Drawing.Point(10, 21);
            this.GlobalRadioButton.Name = "GlobalRadioButton";
            this.GlobalRadioButton.Size = new System.Drawing.Size(59, 17);
            this.GlobalRadioButton.TabIndex = 0;
            this.GlobalRadioButton.TabStop = true;
            this.GlobalRadioButton.Text = "&Global";
            this.GlobalRadioButton.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.BackwardRadioButton);
            this.groupBox2.Controls.Add(this.ForwardRadioButton);
            this.groupBox2.Location = new System.Drawing.Point(165, 77);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(150, 74);
            this.groupBox2.TabIndex = 9;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Direction";
            // 
            // BackwardRadioButton
            // 
            this.BackwardRadioButton.AutoSize = true;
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
            this.ForwardRadioButton.Location = new System.Drawing.Point(10, 21);
            this.ForwardRadioButton.Name = "ForwardRadioButton";
            this.ForwardRadioButton.Size = new System.Drawing.Size(68, 17);
            this.ForwardRadioButton.TabIndex = 0;
            this.ForwardRadioButton.TabStop = true;
            this.ForwardRadioButton.Text = "Forward";
            this.ForwardRadioButton.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.WholeWordsCheckBox);
            this.groupBox1.Controls.Add(this.CaseSensitiveCheckBox);
            this.groupBox1.Location = new System.Drawing.Point(12, 77);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(144, 74);
            this.groupBox1.TabIndex = 8;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Options";
            // 
            // WholeWordsCheckBox
            // 
            this.WholeWordsCheckBox.AutoSize = true;
            this.WholeWordsCheckBox.Location = new System.Drawing.Point(10, 44);
            this.WholeWordsCheckBox.Name = "WholeWordsCheckBox";
            this.WholeWordsCheckBox.Size = new System.Drawing.Size(120, 17);
            this.WholeWordsCheckBox.TabIndex = 1;
            this.WholeWordsCheckBox.Text = "&Whole words only";
            this.WholeWordsCheckBox.UseVisualStyleBackColor = true;
            // 
            // CaseSensitiveCheckBox
            // 
            this.CaseSensitiveCheckBox.AutoSize = true;
            this.CaseSensitiveCheckBox.Location = new System.Drawing.Point(10, 21);
            this.CaseSensitiveCheckBox.Name = "CaseSensitiveCheckBox";
            this.CaseSensitiveCheckBox.Size = new System.Drawing.Size(97, 17);
            this.CaseSensitiveCheckBox.TabIndex = 0;
            this.CaseSensitiveCheckBox.Text = "Case &sensitive";
            this.CaseSensitiveCheckBox.UseVisualStyleBackColor = true;
            // 
            // SearchTextComboBox
            // 
            this.SearchTextComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
            this.SearchTextComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.SearchTextComboBox.FormattingEnabled = true;
            this.SearchTextComboBox.Location = new System.Drawing.Point(93, 12);
            this.SearchTextComboBox.Name = "SearchTextComboBox";
            this.SearchTextComboBox.Size = new System.Drawing.Size(222, 21);
            this.SearchTextComboBox.TabIndex = 6;
            this.SearchTextComboBox.SelectedIndexChanged += new System.EventHandler(this.TextComboBoxTextChangedEvent);
            this.SearchTextComboBox.TextChanged += new System.EventHandler(this.TextComboBoxTextChangedEvent);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "Text to find";
            // 
            // ReplaceTextComboBox
            // 
            this.ReplaceTextComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
            this.ReplaceTextComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.ReplaceTextComboBox.FormattingEnabled = true;
            this.ReplaceTextComboBox.Location = new System.Drawing.Point(93, 42);
            this.ReplaceTextComboBox.Name = "ReplaceTextComboBox";
            this.ReplaceTextComboBox.Size = new System.Drawing.Size(222, 21);
            this.ReplaceTextComboBox.TabIndex = 7;
            this.ReplaceTextComboBox.SelectedIndexChanged += new System.EventHandler(this.TextComboBoxTextChangedEvent);
            this.ReplaceTextComboBox.TextChanged += new System.EventHandler(this.TextComboBoxTextChangedEvent);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 13);
            this.label2.TabIndex = 13;
            this.label2.Text = "Replace with";
            // 
            // FindNextButton
            // 
            this.FindNextButton.Location = new System.Drawing.Point(12, 254);
            this.FindNextButton.Name = "FindNextButton";
            this.FindNextButton.Size = new System.Drawing.Size(75, 23);
            this.FindNextButton.TabIndex = 14;
            this.FindNextButton.Text = "&Find Next";
            this.FindNextButton.UseVisualStyleBackColor = true;
            this.FindNextButton.Click += new System.EventHandler(this.FindButtonClickEvent);
            // 
            // CloseButton
            // 
            this.CloseButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.Close;
            this.CloseButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CloseButton.Image = ((System.Drawing.Image)(resources.GetObject("CloseButton.Image")));
            this.CloseButton.Location = new System.Drawing.Point(240, 283);
            this.CloseButton.Name = "CloseButton";
            this.CloseButton.Size = new System.Drawing.Size(75, 23);
            this.CloseButton.TabIndex = 1;
            this.CloseButton.Text = "&Close";
            this.CloseButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.CloseButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.CloseButton.UseVisualStyleBackColor = true;
            this.CloseButton.Click += new System.EventHandler(this.CancelButtonClickEvent);
            // 
            // ReplaceDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.CloseButton;
            this.ClientSize = new System.Drawing.Size(327, 318);
            this.ControlBox = false;
            this.Controls.Add(this.FindNextButton);
            this.Controls.Add(this.ReplaceTextComboBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.SearchTextComboBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ReplaceButton);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.ReplaceAllButton);
            this.Controls.Add(this.CloseButton);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ReplaceDialog";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Replace Text";
            this.Shown += new System.EventHandler(this.ReplaceDialogShownEvent);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Controls.Generic.ButtonEx CloseButton;
        private System.Windows.Forms.Button ReplaceAllButton;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button ReplaceButton;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.RadioButton EntireScopeRadioButton;
        private System.Windows.Forms.RadioButton FromCursorRadioButton;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.RadioButton SelectionRadioButton;
        private System.Windows.Forms.RadioButton GlobalRadioButton;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton BackwardRadioButton;
        private System.Windows.Forms.RadioButton ForwardRadioButton;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox WholeWordsCheckBox;
        private System.Windows.Forms.CheckBox CaseSensitiveCheckBox;
        private System.Windows.Forms.ComboBox SearchTextComboBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox ReplaceTextComboBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button FindNextButton;
    }
}