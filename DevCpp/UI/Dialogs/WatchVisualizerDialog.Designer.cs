
namespace DevCpp.UI.Dialogs {
	partial class WatchVisualizerDialog {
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WatchVisualizerDialog));
            this.CloseButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.VariableTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.AddWatchToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.CopyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.CopyValueToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.buttonSpecAny1 = new Krypton.Toolkit.ButtonSpecAny();
            this.HasChildrenColumn = ((BrightIdeasSoftware.OLVColumn)(new BrightIdeasSoftware.OLVColumn()));
            this.KeyColumn = ((BrightIdeasSoftware.OLVColumn)(new BrightIdeasSoftware.OLVColumn()));
            this.WatchColumn = ((BrightIdeasSoftware.OLVColumn)(new BrightIdeasSoftware.OLVColumn()));
            this.VisualizationTextBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.ConvertToComboBox = new System.Windows.Forms.ComboBox();
            this.ValueLabel = new System.Windows.Forms.Label();
            this.WordWrapCheckBox = new System.Windows.Forms.CheckBox();
            this.ErrorLabel = new System.Windows.Forms.Label();
            this.ContextMenuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // CloseButton
            // 
            this.CloseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.CloseButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.OK;
            this.CloseButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CloseButton.Image = ((System.Drawing.Image)(resources.GetObject("CloseButton.Image")));
            this.CloseButton.Location = new System.Drawing.Point(399, 302);
            this.CloseButton.Name = "CloseButton";
            this.CloseButton.Size = new System.Drawing.Size(75, 23);
            this.CloseButton.TabIndex = 0;
            this.CloseButton.Text = "&Close";
            this.CloseButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.CloseButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.CloseButton.UseVisualStyleBackColor = true;
            this.CloseButton.Click += new System.EventHandler(this.CloseButtonClickEvent);
            // 
            // VariableTextBox
            // 
            this.VariableTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.VariableTextBox.BackColor = System.Drawing.SystemColors.Window;
            this.VariableTextBox.Location = new System.Drawing.Point(89, 12);
            this.VariableTextBox.MaxLength = 50;
            this.VariableTextBox.Name = "VariableTextBox";
            this.VariableTextBox.ReadOnly = true;
            this.VariableTextBox.Size = new System.Drawing.Size(384, 22);
            this.VariableTextBox.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Variable:";
            // 
            // ContextMenuStrip
            // 
            this.ContextMenuStrip.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.AddWatchToolStripMenuItem,
            this.toolStripMenuItem1,
            this.CopyToolStripMenuItem,
            this.CopyValueToolStripMenuItem});
            this.ContextMenuStrip.Name = "contextMenuStrip1";
            this.ContextMenuStrip.Size = new System.Drawing.Size(134, 76);
            // 
            // AddWatchToolStripMenuItem
            // 
            this.AddWatchToolStripMenuItem.Name = "AddWatchToolStripMenuItem";
            this.AddWatchToolStripMenuItem.Size = new System.Drawing.Size(133, 22);
            this.AddWatchToolStripMenuItem.Text = "Add Watch";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(130, 6);
            // 
            // CopyToolStripMenuItem
            // 
            this.CopyToolStripMenuItem.Name = "CopyToolStripMenuItem";
            this.CopyToolStripMenuItem.Size = new System.Drawing.Size(133, 22);
            this.CopyToolStripMenuItem.Text = "Copy";
            // 
            // CopyValueToolStripMenuItem
            // 
            this.CopyValueToolStripMenuItem.Name = "CopyValueToolStripMenuItem";
            this.CopyValueToolStripMenuItem.Size = new System.Drawing.Size(133, 22);
            this.CopyValueToolStripMenuItem.Text = "Copy Value";
            // 
            // buttonSpecAny1
            // 
            this.buttonSpecAny1.UniqueName = "5e95831fc45d400ba0646b98b44769a0";
            // 
            // HasChildrenColumn
            // 
            this.HasChildrenColumn.IsVisible = false;
            // 
            // KeyColumn
            // 
            this.KeyColumn.IsVisible = false;
            // 
            // WatchColumn
            // 
            this.WatchColumn.IsVisible = false;
            // 
            // VisualizationTextBox
            // 
            this.VisualizationTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.VisualizationTextBox.BackColor = System.Drawing.SystemColors.Window;
            this.VisualizationTextBox.Location = new System.Drawing.Point(13, 140);
            this.VisualizationTextBox.Multiline = true;
            this.VisualizationTextBox.Name = "VisualizationTextBox";
            this.VisualizationTextBox.ReadOnly = true;
            this.VisualizationTextBox.Size = new System.Drawing.Size(461, 126);
            this.VisualizationTextBox.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 43);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Convert to:";
            // 
            // ConvertToComboBox
            // 
            this.ConvertToComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ConvertToComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ConvertToComboBox.FormattingEnabled = true;
            this.ConvertToComboBox.Location = new System.Drawing.Point(89, 40);
            this.ConvertToComboBox.Name = "ConvertToComboBox";
            this.ConvertToComboBox.Size = new System.Drawing.Size(384, 21);
            this.ConvertToComboBox.TabIndex = 6;
            // 
            // ValueLabel
            // 
            this.ValueLabel.AutoSize = true;
            this.ValueLabel.Location = new System.Drawing.Point(12, 121);
            this.ValueLabel.Name = "ValueLabel";
            this.ValueLabel.Size = new System.Drawing.Size(38, 13);
            this.ValueLabel.TabIndex = 7;
            this.ValueLabel.Text = "Value:";
            // 
            // WordWrapCheckBox
            // 
            this.WordWrapCheckBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.WordWrapCheckBox.AutoSize = true;
            this.WordWrapCheckBox.Location = new System.Drawing.Point(13, 272);
            this.WordWrapCheckBox.Name = "WordWrapCheckBox";
            this.WordWrapCheckBox.Size = new System.Drawing.Size(86, 17);
            this.WordWrapCheckBox.TabIndex = 2;
            this.WordWrapCheckBox.Text = "Word Wrap";
            this.WordWrapCheckBox.UseVisualStyleBackColor = true;
            this.WordWrapCheckBox.CheckedChanged += new System.EventHandler(this.WordWrapCheckBoxCheckedChangedEvent);
            // 
            // ErrorLabel
            // 
            this.ErrorLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ErrorLabel.BackColor = System.Drawing.SystemColors.Info;
            this.ErrorLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ErrorLabel.Location = new System.Drawing.Point(15, 67);
            this.ErrorLabel.Name = "ErrorLabel";
            this.ErrorLabel.Size = new System.Drawing.Size(458, 44);
            this.ErrorLabel.TabIndex = 8;
            this.ErrorLabel.Text = "label4";
            // 
            // WatchVisualizerDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.CloseButton;
            this.ClientSize = new System.Drawing.Size(486, 337);
            this.Controls.Add(this.ErrorLabel);
            this.Controls.Add(this.WordWrapCheckBox);
            this.Controls.Add(this.ValueLabel);
            this.Controls.Add(this.ConvertToComboBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.VisualizationTextBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.VariableTextBox);
            this.Controls.Add(this.CloseButton);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(400, 300);
            this.Name = "WatchVisualizerDialog";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Visualize Variable";
            this.Shown += new System.EventHandler(this.WatchVisualizerDialogShownEvent);
            this.ContextMenuStrip.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		#endregion

		private Controls.Generic.ButtonEx CloseButton;
		private System.Windows.Forms.TextBox VariableTextBox;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.ContextMenuStrip ContextMenuStrip;
		private System.Windows.Forms.ToolStripMenuItem AddWatchToolStripMenuItem;
		private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
		private System.Windows.Forms.ToolStripMenuItem CopyToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem CopyValueToolStripMenuItem;
		private Krypton.Toolkit.ButtonSpecAny buttonSpecAny1;
		private BrightIdeasSoftware.OLVColumn HasChildrenColumn;
		private BrightIdeasSoftware.OLVColumn KeyColumn;
        private BrightIdeasSoftware.OLVColumn WatchColumn;
        private System.Windows.Forms.TextBox VisualizationTextBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox ConvertToComboBox;
        private System.Windows.Forms.Label ValueLabel;
        private System.Windows.Forms.CheckBox WordWrapCheckBox;
        private System.Windows.Forms.Label ErrorLabel;
    }
}