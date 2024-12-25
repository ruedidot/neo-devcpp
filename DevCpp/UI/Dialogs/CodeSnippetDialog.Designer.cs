namespace DevCpp.UI.Dialogs
{
    partial class CodeSnippetDialog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CodeSnippetDialog));
            this.CancelButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.OKButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.label1 = new System.Windows.Forms.Label();
            this.MenuEntryText = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.MenuSectionNumeric = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.DescriptionText = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.CodeSnippetScintilla = new ScintillaNET.Scintilla();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.MenuSectionNumeric)).BeginInit();
            this.SuspendLayout();
            // 
            // CancelButton
            // 
            this.CancelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.CancelButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.Cancel;
            this.CancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CancelButton.Image = ((System.Drawing.Image)(resources.GetObject("CancelButton.Image")));
            this.CancelButton.Location = new System.Drawing.Point(342, 301);
            this.CancelButton.Name = "CancelButton";
            this.CancelButton.Size = new System.Drawing.Size(75, 23);
            this.CancelButton.TabIndex = 0;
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
            this.OKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.OKButton.Image = ((System.Drawing.Image)(resources.GetObject("OKButton.Image")));
            this.OKButton.Location = new System.Drawing.Point(261, 301);
            this.OKButton.Name = "OKButton";
            this.OKButton.Size = new System.Drawing.Size(75, 23);
            this.OKButton.TabIndex = 1;
            this.OKButton.Text = "OK";
            this.OKButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.OKButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.OKButton.UseVisualStyleBackColor = true;
            this.OKButton.Click += new System.EventHandler(this.OKButtonClickEvent);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Menu Entry:";
            // 
            // MenuEntryText
            // 
            this.MenuEntryText.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.MenuEntryText.BackColor = System.Drawing.SystemColors.Window;
            this.MenuEntryText.Location = new System.Drawing.Point(15, 25);
            this.MenuEntryText.Name = "MenuEntryText";
            this.MenuEntryText.Size = new System.Drawing.Size(402, 22);
            this.MenuEntryText.TabIndex = 3;
            this.MenuEntryText.TextChanged += new System.EventHandler(this.TextChangedEvent);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 52);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Menu Section:";
            // 
            // MenuSectionNumeric
            // 
            this.MenuSectionNumeric.Location = new System.Drawing.Point(15, 68);
            this.MenuSectionNumeric.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.MenuSectionNumeric.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.MenuSectionNumeric.Name = "MenuSectionNumeric";
            this.MenuSectionNumeric.Size = new System.Drawing.Size(87, 22);
            this.MenuSectionNumeric.TabIndex = 5;
            this.MenuSectionNumeric.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.MenuSectionNumeric.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(113, 52);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Description:";
            // 
            // DescriptionText
            // 
            this.DescriptionText.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DescriptionText.Location = new System.Drawing.Point(116, 68);
            this.DescriptionText.Name = "DescriptionText";
            this.DescriptionText.Size = new System.Drawing.Size(301, 22);
            this.DescriptionText.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label4.Location = new System.Drawing.Point(1, 289);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(426, 1);
            this.label4.TabIndex = 8;
            // 
            // CodeSnippetScintilla
            // 
            this.CodeSnippetScintilla.AutoCMaxHeight = 9;
            this.CodeSnippetScintilla.Lexer = ScintillaNET.Lexer.Cpp;
            this.CodeSnippetScintilla.Location = new System.Drawing.Point(15, 111);
            this.CodeSnippetScintilla.Margins.Left = 0;
            this.CodeSnippetScintilla.Name = "CodeSnippetScintilla";
            this.CodeSnippetScintilla.ScrollWidth = 200;
            this.CodeSnippetScintilla.Size = new System.Drawing.Size(402, 166);
            this.CodeSnippetScintilla.TabIndex = 9;
            this.CodeSnippetScintilla.TextChanged += new System.EventHandler(this.TextChangedEvent);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 95);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(37, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "Code:";
            // 
            // CodeSnippetDialog
            // 
            this.AcceptButton = this.OKButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(429, 336);
            this.Controls.Add(this.CodeSnippetScintilla);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.DescriptionText);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.MenuSectionNumeric);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.MenuEntryText);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.OKButton);
            this.Controls.Add(this.CancelButton);
            this.Controls.Add(this.label5);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CodeSnippetDialog";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Code Snippet";
            this.Load += new System.EventHandler(this.CodeSnippetDialogLoadEvent);
            ((System.ComponentModel.ISupportInitialize)(this.MenuSectionNumeric)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevCpp.UI.Controls.Generic.ButtonEx CancelButton;
        private DevCpp.UI.Controls.Generic.ButtonEx OKButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox MenuEntryText;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown MenuSectionNumeric;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox DescriptionText;
        private System.Windows.Forms.Label label4;
        private ScintillaNET.Scintilla CodeSnippetScintilla;
        private System.Windows.Forms.Label label5;
    }
}