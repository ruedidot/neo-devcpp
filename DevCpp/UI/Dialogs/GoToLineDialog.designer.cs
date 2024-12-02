namespace DevCpp.UI.Dialogs
{
    partial class GoToLineDialog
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GoToLineDialog));
			this.GoText = new System.Windows.Forms.TextBox();
			this.GoLabel = new System.Windows.Forms.Label();
			this.CancelButton = new DevCpp.UI.Controls.Generic.ButtonEx();
			this.OKButton = new DevCpp.UI.Controls.Generic.ButtonEx();
			this.SuspendLayout();
			// 
			// GoText
			// 
			resources.ApplyResources(this.GoText, "GoText");
			this.GoText.Name = "GoText";
			this.GoText.TextChanged += new System.EventHandler(this.LineTextChanged);
			this.GoText.KeyDown += new System.Windows.Forms.KeyEventHandler(this.GotoTextKeyDownEvent);
			this.GoText.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.GotoTextKeyPressEvent);
			// 
			// GoLabel
			// 
			resources.ApplyResources(this.GoLabel, "GoLabel");
			this.GoLabel.Name = "GoLabel";
			// 
			// CancelButton
			// 
			this.CancelButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.Cancel;
			resources.ApplyResources(this.CancelButton, "CancelButton");
			this.CancelButton.Name = "CancelButton";
			this.CancelButton.UseVisualStyleBackColor = true;
			this.CancelButton.Click += new System.EventHandler(this.CancelButtonClickEvent);
			// 
			// OKButton
			// 
			this.OKButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.OK;
			resources.ApplyResources(this.OKButton, "OKButton");
			this.OKButton.Name = "OKButton";
			this.OKButton.UseVisualStyleBackColor = true;
			this.OKButton.Click += new System.EventHandler(this.OKButtonClickEvent);
			// 
			// GoToLineDialog
			// 
			this.AcceptButton = this.OKButton;
			resources.ApplyResources(this, "$this");
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this.OKButton);
			this.Controls.Add(this.CancelButton);
			this.Controls.Add(this.GoText);
			this.Controls.Add(this.GoLabel);
			this.DoubleBuffered = true;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.KeyPreview = true;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "GoToLineDialog";
			this.ShowInTaskbar = false;
			this.Activated += new System.EventHandler(this.GotoFormActivatedEvent);
			this.Shown += new System.EventHandler(this.GotoFormShownEvent);
			this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.GoToDialogKeyUp);
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox GoText;
        private System.Windows.Forms.Label GoLabel;
        private DevCpp.UI.Controls.Generic.ButtonEx CancelButton;
        private DevCpp.UI.Controls.Generic.ButtonEx OKButton;
    }
}