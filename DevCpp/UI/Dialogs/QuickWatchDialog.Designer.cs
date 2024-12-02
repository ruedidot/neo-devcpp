
namespace DevCpp.UI.Dialogs {
	partial class QuickWatchDialog {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(QuickWatchDialog));
            this.CloseButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.VariableTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.EvaluateButton = new System.Windows.Forms.Button();
            this.ContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.AddWatchToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.CopyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.CopyValueToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.buttonSpecAny1 = new Krypton.Toolkit.ButtonSpecAny();
            this.NameColumn = ((BrightIdeasSoftware.OLVColumn)(new BrightIdeasSoftware.OLVColumn()));
            this.ValueColumn = ((BrightIdeasSoftware.OLVColumn)(new BrightIdeasSoftware.OLVColumn()));
            this.EvaluationDataTreeListView = new BrightIdeasSoftware.DataTreeListView();
            this.TypeColumn = ((BrightIdeasSoftware.OLVColumn)(new BrightIdeasSoftware.OLVColumn()));
            this.IdColumn = ((BrightIdeasSoftware.OLVColumn)(new BrightIdeasSoftware.OLVColumn()));
            this.KeyColumn = ((BrightIdeasSoftware.OLVColumn)(new BrightIdeasSoftware.OLVColumn()));
            this.ContextMenuStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.EvaluationDataTreeListView)).BeginInit();
            this.SuspendLayout();
            // 
            // CloseButton
            // 
            this.CloseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.CloseButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.OK;
            this.CloseButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CloseButton.Image = ((System.Drawing.Image)(resources.GetObject("CloseButton.Image")));
            this.CloseButton.Location = new System.Drawing.Point(417, 226);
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
            this.VariableTextBox.Location = new System.Drawing.Point(12, 32);
            this.VariableTextBox.MaxLength = 50;
            this.VariableTextBox.Name = "VariableTextBox";
            this.VariableTextBox.Size = new System.Drawing.Size(399, 22);
            this.VariableTextBox.TabIndex = 1;
            this.VariableTextBox.TextChanged += new System.EventHandler(this.VariableTextBoxTextChangedEvent);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Variable:";
            // 
            // EvaluateButton
            // 
            this.EvaluateButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.EvaluateButton.Enabled = false;
            this.EvaluateButton.Location = new System.Drawing.Point(417, 32);
            this.EvaluateButton.Name = "EvaluateButton";
            this.EvaluateButton.Size = new System.Drawing.Size(75, 23);
            this.EvaluateButton.TabIndex = 3;
            this.EvaluateButton.Text = "Evaluate";
            this.EvaluateButton.UseVisualStyleBackColor = true;
            this.EvaluateButton.Click += new System.EventHandler(this.EvaluateButtonClickEvent);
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
            this.AddWatchToolStripMenuItem.Click += new System.EventHandler(this.AddWatchToolStripMenuItemClickEvent);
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
            // NameColumn
            // 
            this.NameColumn.AspectName = "DisplayName";
            this.NameColumn.IsEditable = false;
            this.NameColumn.Text = "Name";
            this.NameColumn.UseFiltering = false;
            this.NameColumn.Width = 100;
            // 
            // ValueColumn
            // 
            this.ValueColumn.AspectName = "WatchModelValue.Value";
            this.ValueColumn.ButtonSizing = BrightIdeasSoftware.OLVColumn.ButtonSizingMode.CellBounds;
            this.ValueColumn.ImageAspectName = "Type";
            this.ValueColumn.Text = "Value";
            this.ValueColumn.UseFiltering = false;
            this.ValueColumn.Width = 119;
            // 
            // EvaluationDataTreeListView
            // 
            this.EvaluationDataTreeListView.AllColumns.Add(this.NameColumn);
            this.EvaluationDataTreeListView.AllColumns.Add(this.ValueColumn);
            this.EvaluationDataTreeListView.AllColumns.Add(this.TypeColumn);
            this.EvaluationDataTreeListView.AllColumns.Add(this.IdColumn);
            this.EvaluationDataTreeListView.AllColumns.Add(this.KeyColumn);
            this.EvaluationDataTreeListView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.EvaluationDataTreeListView.CellEditUseWholeCell = false;
            this.EvaluationDataTreeListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.NameColumn,
            this.ValueColumn,
            this.TypeColumn,
            this.IdColumn,
            this.KeyColumn});
            this.EvaluationDataTreeListView.Cursor = System.Windows.Forms.Cursors.Default;
            this.EvaluationDataTreeListView.DataSource = null;
            this.EvaluationDataTreeListView.FullRowSelect = true;
            this.EvaluationDataTreeListView.HideSelection = false;
            this.EvaluationDataTreeListView.KeyAspectName = "Id";
            this.EvaluationDataTreeListView.Location = new System.Drawing.Point(12, 60);
            this.EvaluationDataTreeListView.MultiSelect = false;
            this.EvaluationDataTreeListView.Name = "EvaluationDataTreeListView";
            this.EvaluationDataTreeListView.ParentKeyAspectName = "Parent";
            this.EvaluationDataTreeListView.RootKeyValueString = "";
            this.EvaluationDataTreeListView.ShowGroups = false;
            this.EvaluationDataTreeListView.ShowKeyColumns = false;
            this.EvaluationDataTreeListView.ShowSortIndicators = false;
            this.EvaluationDataTreeListView.Size = new System.Drawing.Size(480, 160);
            this.EvaluationDataTreeListView.TabIndex = 5;
            this.EvaluationDataTreeListView.UseCompatibleStateImageBehavior = false;
            this.EvaluationDataTreeListView.View = System.Windows.Forms.View.Details;
            this.EvaluationDataTreeListView.VirtualMode = true;
            this.EvaluationDataTreeListView.SelectedIndexChanged += new System.EventHandler(this.EvaluationDataTreeListView_SelectedIndexChanged);
            // 
            // TypeColumn
            // 
            this.TypeColumn.AspectName = "Type";
            this.TypeColumn.FillsFreeSpace = true;
            this.TypeColumn.Text = "Type";
            // 
            // IdColumn
            // 
            this.IdColumn.AspectName = "Id";
            this.IdColumn.Text = "Id";
            // 
            // KeyColumn
            // 
            this.KeyColumn.AspectName = "Key";
            this.KeyColumn.Text = "Key";
            // 
            // QuickWatchDialog
            // 
            this.AcceptButton = this.EvaluateButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.CloseButton;
            this.ClientSize = new System.Drawing.Size(504, 261);
            this.Controls.Add(this.EvaluationDataTreeListView);
            this.Controls.Add(this.EvaluateButton);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.VariableTextBox);
            this.Controls.Add(this.CloseButton);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(400, 300);
            this.Name = "QuickWatchDialog";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Evaluate";
            this.Shown += new System.EventHandler(this.QuickWatchDialogShownEvent);
            this.ContextMenuStrip.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.EvaluationDataTreeListView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		#endregion

		private Controls.Generic.ButtonEx CloseButton;
		private System.Windows.Forms.TextBox VariableTextBox;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button EvaluateButton;
		private System.Windows.Forms.ContextMenuStrip ContextMenuStrip;
		private System.Windows.Forms.ToolStripMenuItem AddWatchToolStripMenuItem;
		private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
		private System.Windows.Forms.ToolStripMenuItem CopyToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem CopyValueToolStripMenuItem;
		private Krypton.Toolkit.ButtonSpecAny buttonSpecAny1;
		private BrightIdeasSoftware.OLVColumn NameColumn;
		private BrightIdeasSoftware.OLVColumn ValueColumn;
		private BrightIdeasSoftware.DataTreeListView EvaluationDataTreeListView;
		private BrightIdeasSoftware.OLVColumn TypeColumn;
		private BrightIdeasSoftware.OLVColumn IdColumn;
		private BrightIdeasSoftware.OLVColumn KeyColumn;
    }
}