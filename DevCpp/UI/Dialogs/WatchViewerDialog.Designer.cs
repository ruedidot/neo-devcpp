
namespace DevCpp.UI.Dialogs {
	partial class WatchViewerDialog {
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WatchViewerDialog));
			this.CloseButton = new DevCpp.UI.Controls.Generic.ButtonEx();
			this.WatchValueTextBox = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.WatchNameTextBox = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// CloseButton
			// 
			this.CloseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.CloseButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.Close;
			this.CloseButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.CloseButton.Image = ((System.Drawing.Image)(resources.GetObject("CloseButton.Image")));
			this.CloseButton.Location = new System.Drawing.Point(363, 183);
			this.CloseButton.Name = "CloseButton";
			this.CloseButton.Size = new System.Drawing.Size(75, 23);
			this.CloseButton.TabIndex = 0;
			this.CloseButton.Text = "&Close";
			this.CloseButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.CloseButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.CloseButton.UseVisualStyleBackColor = true;
			// 
			// WatchValueTextBox
			// 
			this.WatchValueTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.WatchValueTextBox.BackColor = System.Drawing.SystemColors.Window;
			this.WatchValueTextBox.Location = new System.Drawing.Point(12, 52);
			this.WatchValueTextBox.Multiline = true;
			this.WatchValueTextBox.Name = "WatchValueTextBox";
			this.WatchValueTextBox.ReadOnly = true;
			this.WatchValueTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Both;
			this.WatchValueTextBox.Size = new System.Drawing.Size(426, 125);
			this.WatchValueTextBox.TabIndex = 1;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(12, 9);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(43, 13);
			this.label1.TabIndex = 2;
			this.label1.Text = "Watch:";
			// 
			// WatchNameTextBox
			// 
			this.WatchNameTextBox.Location = new System.Drawing.Point(61, 6);
			this.WatchNameTextBox.Name = "WatchNameTextBox";
			this.WatchNameTextBox.ReadOnly = true;
			this.WatchNameTextBox.Size = new System.Drawing.Size(195, 22);
			this.WatchNameTextBox.TabIndex = 3;
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(12, 36);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(38, 13);
			this.label2.TabIndex = 4;
			this.label2.Text = "Value:";
			// 
			// StringVariableViewerDialog
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.CancelButton = this.CloseButton;
			this.ClientSize = new System.Drawing.Size(450, 218);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.WatchNameTextBox);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.WatchValueTextBox);
			this.Controls.Add(this.CloseButton);
			this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "StringVariableViewerDialog";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "String Viewer";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private Controls.Generic.ButtonEx CloseButton;
		private System.Windows.Forms.TextBox WatchValueTextBox;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox WatchNameTextBox;
		private System.Windows.Forms.Label label2;
	}
}