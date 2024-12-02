
namespace DevCpp.Support.Tools
{
    partial class ErrorLookupDialog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ErrorLookupDialog));
            this.CloseButton = new System.Windows.Forms.Button();
            this.SearchButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.ErrorCodeTextBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.bevelPanel1 = new DevCpp.Support.Controls.BevelPanel();
            this.ErrorMessageText = new System.Windows.Forms.TextBox();
            this.bevelPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // CloseButton
            // 
            this.CloseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.CloseButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CloseButton.Location = new System.Drawing.Point(275, 136);
            this.CloseButton.Name = "CloseButton";
            this.CloseButton.Size = new System.Drawing.Size(75, 23);
            this.CloseButton.TabIndex = 0;
            this.CloseButton.Text = "Close";
            this.CloseButton.UseVisualStyleBackColor = true;
            this.CloseButton.Click += new System.EventHandler(this.CloseButtonClickEvent);
            // 
            // SearchButton
            // 
            this.SearchButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.SearchButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.SearchButton.Location = new System.Drawing.Point(194, 136);
            this.SearchButton.Name = "SearchButton";
            this.SearchButton.Size = new System.Drawing.Size(75, 23);
            this.SearchButton.TabIndex = 1;
            this.SearchButton.Text = "Search";
            this.SearchButton.UseVisualStyleBackColor = true;
            this.SearchButton.Click += new System.EventHandler(this.SearchButtonClickEvent);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Error code:";
            // 
            // ErrorCodeTextBox
            // 
            this.ErrorCodeTextBox.ImeMode = System.Windows.Forms.ImeMode.Off;
            this.ErrorCodeTextBox.Location = new System.Drawing.Point(76, 9);
            this.ErrorCodeTextBox.MaxLength = 10;
            this.ErrorCodeTextBox.Name = "ErrorCodeTextBox";
            this.ErrorCodeTextBox.Size = new System.Drawing.Size(100, 22);
            this.ErrorCodeTextBox.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 39);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Error message:";
            // 
            // bevelPanel1
            // 
            this.bevelPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.bevelPanel1.Controls.Add(this.ErrorMessageText);
            this.bevelPanel1.Location = new System.Drawing.Point(12, 55);
            this.bevelPanel1.Name = "bevelPanel1";
            this.bevelPanel1.Shape = ((System.Windows.Forms.Border3DSide)(((((System.Windows.Forms.Border3DSide.Left | System.Windows.Forms.Border3DSide.Top) 
            | System.Windows.Forms.Border3DSide.Right) 
            | System.Windows.Forms.Border3DSide.Bottom) 
            | System.Windows.Forms.Border3DSide.Middle)));
            this.bevelPanel1.Size = new System.Drawing.Size(338, 72);
            this.bevelPanel1.Style = DevCpp.Support.Controls.BevelStyleEnum.Raised;
            this.bevelPanel1.TabIndex = 5;
            // 
            // ErrorMessageText
            // 
            this.ErrorMessageText.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ErrorMessageText.Location = new System.Drawing.Point(5, 7);
            this.ErrorMessageText.Multiline = true;
            this.ErrorMessageText.Name = "ErrorMessageText";
            this.ErrorMessageText.ReadOnly = true;
            this.ErrorMessageText.Size = new System.Drawing.Size(328, 58);
            this.ErrorMessageText.TabIndex = 1;
            // 
            // ErrorLookupDialog
            // 
            this.AcceptButton = this.SearchButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.CloseButton;
            this.ClientSize = new System.Drawing.Size(362, 171);
            this.Controls.Add(this.bevelPanel1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.ErrorCodeTextBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.SearchButton);
            this.Controls.Add(this.CloseButton);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(378, 600);
            this.MinimumSize = new System.Drawing.Size(378, 210);
            this.Name = "ErrorLookupDialog";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Error Lookup";
            this.Activated += new System.EventHandler(this.ErrorLookupDialogActivatedEvent);
            this.bevelPanel1.ResumeLayout(false);
            this.bevelPanel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button CloseButton;
        private System.Windows.Forms.Button SearchButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox ErrorCodeTextBox;
        private System.Windows.Forms.Label label2;
        private DevCpp.Support.Controls.BevelPanel bevelPanel1;
        private System.Windows.Forms.TextBox ErrorMessageText;
    }
}