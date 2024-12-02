
namespace DevCpp.Support.Tools {
	partial class GenerateGuidDialog {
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GenerateGuidDialog));
			this.CopyButton = new System.Windows.Forms.Button();
			this.NewGuidButton = new System.Windows.Forms.Button();
			this.CloseButton = new System.Windows.Forms.Button();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.GuidOption6RadioButton = new System.Windows.Forms.RadioButton();
			this.GuidOption5RadioButton = new System.Windows.Forms.RadioButton();
			this.GuidOption4RadioButton = new System.Windows.Forms.RadioButton();
			this.GuidOption3RadioButton = new System.Windows.Forms.RadioButton();
			this.GuidOption2RadioButton = new System.Windows.Forms.RadioButton();
			this.GuidOption1RadioButton = new System.Windows.Forms.RadioButton();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.GeneratedGuidLabel = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.groupBox1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.SuspendLayout();
			// 
			// CopyButton
			// 
			this.CopyButton.Location = new System.Drawing.Point(265, 9);
			this.CopyButton.Name = "CopyButton";
			this.CopyButton.Size = new System.Drawing.Size(75, 23);
			this.CopyButton.TabIndex = 0;
			this.CopyButton.Text = "Copy";
			this.CopyButton.UseVisualStyleBackColor = true;
			this.CopyButton.Click += new System.EventHandler(this.CopyButtonClickEvent);
			// 
			// NewGuidButton
			// 
			this.NewGuidButton.Location = new System.Drawing.Point(265, 38);
			this.NewGuidButton.Name = "NewGuidButton";
			this.NewGuidButton.Size = new System.Drawing.Size(75, 23);
			this.NewGuidButton.TabIndex = 1;
			this.NewGuidButton.Text = "New GUID";
			this.NewGuidButton.UseVisualStyleBackColor = true;
			this.NewGuidButton.Click += new System.EventHandler(this.NewGuidButtonClickEvent);
			// 
			// CloseButton
			// 
			this.CloseButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.CloseButton.Location = new System.Drawing.Point(265, 67);
			this.CloseButton.Name = "CloseButton";
			this.CloseButton.Size = new System.Drawing.Size(75, 23);
			this.CloseButton.TabIndex = 2;
			this.CloseButton.Text = "Close";
			this.CloseButton.UseVisualStyleBackColor = true;
			this.CloseButton.Click += new System.EventHandler(this.CloseButtonClickEvent);
			// 
			// groupBox1
			// 
			this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.groupBox1.Controls.Add(this.GuidOption6RadioButton);
			this.groupBox1.Controls.Add(this.GuidOption5RadioButton);
			this.groupBox1.Controls.Add(this.GuidOption4RadioButton);
			this.groupBox1.Controls.Add(this.GuidOption3RadioButton);
			this.groupBox1.Controls.Add(this.GuidOption2RadioButton);
			this.groupBox1.Controls.Add(this.GuidOption1RadioButton);
			this.groupBox1.Location = new System.Drawing.Point(12, 57);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(247, 165);
			this.groupBox1.TabIndex = 3;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "GUID Format";
			// 
			// GuidOption6RadioButton
			// 
			this.GuidOption6RadioButton.AutoSize = true;
			this.GuidOption6RadioButton.Location = new System.Drawing.Point(6, 136);
			this.GuidOption6RadioButton.Name = "GuidOption6RadioButton";
			this.GuidOption6RadioButton.Size = new System.Drawing.Size(195, 17);
			this.GuidOption6RadioButton.TabIndex = 5;
			this.GuidOption6RadioButton.Text = "<Guid(\"00000000-0000 ... 0000\")>";
			this.GuidOption6RadioButton.UseVisualStyleBackColor = true;
			this.GuidOption6RadioButton.CheckedChanged += new System.EventHandler(this.GuidOptionRadioButtonCheckedChangedEvent);
			// 
			// GuidOption5RadioButton
			// 
			this.GuidOption5RadioButton.AutoSize = true;
			this.GuidOption5RadioButton.Location = new System.Drawing.Point(6, 113);
			this.GuidOption5RadioButton.Name = "GuidOption5RadioButton";
			this.GuidOption5RadioButton.Size = new System.Drawing.Size(185, 17);
			this.GuidOption5RadioButton.TabIndex = 4;
			this.GuidOption5RadioButton.Text = "[Guid(\"00000000-0000 ... 0000\")]";
			this.GuidOption5RadioButton.UseVisualStyleBackColor = true;
			this.GuidOption5RadioButton.CheckedChanged += new System.EventHandler(this.GuidOptionRadioButtonCheckedChangedEvent);
			// 
			// GuidOption4RadioButton
			// 
			this.GuidOption4RadioButton.AutoSize = true;
			this.GuidOption4RadioButton.Location = new System.Drawing.Point(6, 90);
			this.GuidOption4RadioButton.Name = "GuidOption4RadioButton";
			this.GuidOption4RadioButton.Size = new System.Drawing.Size(155, 17);
			this.GuidOption4RadioButton.TabIndex = 3;
			this.GuidOption4RadioButton.Text = "Windows Registry format";
			this.GuidOption4RadioButton.UseVisualStyleBackColor = true;
			this.GuidOption4RadioButton.CheckedChanged += new System.EventHandler(this.GuidOptionRadioButtonCheckedChangedEvent);
			// 
			// GuidOption3RadioButton
			// 
			this.GuidOption3RadioButton.AutoSize = true;
			this.GuidOption3RadioButton.Location = new System.Drawing.Point(6, 67);
			this.GuidOption3RadioButton.Name = "GuidOption3RadioButton";
			this.GuidOption3RadioButton.Size = new System.Drawing.Size(174, 17);
			this.GuidOption3RadioButton.TabIndex = 2;
			this.GuidOption3RadioButton.Text = "GUID struct const static = {...}";
			this.GuidOption3RadioButton.UseVisualStyleBackColor = true;
			this.GuidOption3RadioButton.CheckedChanged += new System.EventHandler(this.GuidOptionRadioButtonCheckedChangedEvent);
			// 
			// GuidOption2RadioButton
			// 
			this.GuidOption2RadioButton.AutoSize = true;
			this.GuidOption2RadioButton.Location = new System.Drawing.Point(6, 44);
			this.GuidOption2RadioButton.Name = "GuidOption2RadioButton";
			this.GuidOption2RadioButton.Size = new System.Drawing.Size(109, 17);
			this.GuidOption2RadioButton.TabIndex = 1;
			this.GuidOption2RadioButton.Text = "DEFINE_GUID(...)";
			this.GuidOption2RadioButton.UseVisualStyleBackColor = true;
			this.GuidOption2RadioButton.CheckedChanged += new System.EventHandler(this.GuidOptionRadioButtonCheckedChangedEvent);
			// 
			// GuidOption1RadioButton
			// 
			this.GuidOption1RadioButton.AutoSize = true;
			this.GuidOption1RadioButton.Checked = true;
			this.GuidOption1RadioButton.Location = new System.Drawing.Point(6, 21);
			this.GuidOption1RadioButton.Name = "GuidOption1RadioButton";
			this.GuidOption1RadioButton.Size = new System.Drawing.Size(163, 17);
			this.GuidOption1RadioButton.TabIndex = 0;
			this.GuidOption1RadioButton.TabStop = true;
			this.GuidOption1RadioButton.Text = "IMPLEMENT_OLECREATE(...)";
			this.GuidOption1RadioButton.UseVisualStyleBackColor = true;
			this.GuidOption1RadioButton.CheckedChanged += new System.EventHandler(this.GuidOptionRadioButtonCheckedChangedEvent);
			// 
			// groupBox2
			// 
			this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.groupBox2.Controls.Add(this.GeneratedGuidLabel);
			this.groupBox2.Location = new System.Drawing.Point(12, 228);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(328, 91);
			this.groupBox2.TabIndex = 4;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "Generated GUID";
			// 
			// GeneratedGuidLabel
			// 
			this.GeneratedGuidLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.GeneratedGuidLabel.Location = new System.Drawing.Point(6, 18);
			this.GeneratedGuidLabel.Name = "GeneratedGuidLabel";
			this.GeneratedGuidLabel.Size = new System.Drawing.Size(316, 65);
			this.GeneratedGuidLabel.TabIndex = 0;
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(12, 9);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(247, 45);
			this.label1.TabIndex = 5;
			this.label1.Text = "Choose the GUID format below, then click on Copy button to copy the generated GUI" +
    "D to the Clipboard. Click Close after finish.";
			// 
			// GenerateGuidDialog
			// 
			this.AcceptButton = this.CopyButton;
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.CancelButton = this.CloseButton;
			this.ClientSize = new System.Drawing.Size(352, 331);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.groupBox2);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.CloseButton);
			this.Controls.Add(this.NewGuidButton);
			this.Controls.Add(this.CopyButton);
			this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MaximizeBox = false;
			this.Name = "GenerateGuidDialog";
			this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Generate GUID";
			this.Load += new System.EventHandler(this.GenerateGUIDDialogLoadEvent);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Button CopyButton;
		private System.Windows.Forms.Button NewGuidButton;
		private System.Windows.Forms.Button CloseButton;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.RadioButton GuidOption6RadioButton;
		private System.Windows.Forms.RadioButton GuidOption5RadioButton;
		private System.Windows.Forms.RadioButton GuidOption4RadioButton;
		private System.Windows.Forms.RadioButton GuidOption3RadioButton;
		private System.Windows.Forms.RadioButton GuidOption2RadioButton;
		private System.Windows.Forms.RadioButton GuidOption1RadioButton;
		private System.Windows.Forms.GroupBox groupBox2;
		private System.Windows.Forms.Label GeneratedGuidLabel;
		private System.Windows.Forms.Label label1;
	}
}