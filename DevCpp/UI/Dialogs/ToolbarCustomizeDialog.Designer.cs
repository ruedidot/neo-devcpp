
namespace DevCpp.UI.Dialogs {
	partial class ToolbarCustomizeDialog {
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ToolbarCustomizeDialog));
			this.tabControl1 = new System.Windows.Forms.TabControl();
			this.ToolbarsTabPage = new System.Windows.Forms.TabPage();
			this.ToolbarsCheckedListView = new DevCpp.UI.Controls.Generic.ListViewEx();
			this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
			this.ResetButton = new DevCpp.UI.Controls.Generic.ButtonEx();
			this.OptionsTabPage = new System.Windows.Forms.TabPage();
			this.ShowShortcutKeysCheckBox = new System.Windows.Forms.CheckBox();
			this.ShowToolTipsCheckBox = new System.Windows.Forms.CheckBox();
			this.CloseButton = new DevCpp.UI.Controls.Generic.ButtonEx();
			this.tabControl1.SuspendLayout();
			this.ToolbarsTabPage.SuspendLayout();
			this.OptionsTabPage.SuspendLayout();
			this.SuspendLayout();
			// 
			// tabControl1
			// 
			this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.tabControl1.Controls.Add(this.ToolbarsTabPage);
			this.tabControl1.Controls.Add(this.OptionsTabPage);
			this.tabControl1.Location = new System.Drawing.Point(12, 12);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new System.Drawing.Size(329, 202);
			this.tabControl1.TabIndex = 0;
			// 
			// ToolbarsTabPage
			// 
			this.ToolbarsTabPage.Controls.Add(this.ToolbarsCheckedListView);
			this.ToolbarsTabPage.Controls.Add(this.ResetButton);
			this.ToolbarsTabPage.Location = new System.Drawing.Point(4, 22);
			this.ToolbarsTabPage.Name = "ToolbarsTabPage";
			this.ToolbarsTabPage.Padding = new System.Windows.Forms.Padding(3);
			this.ToolbarsTabPage.Size = new System.Drawing.Size(321, 176);
			this.ToolbarsTabPage.TabIndex = 0;
			this.ToolbarsTabPage.Text = "Toolbars";
			this.ToolbarsTabPage.UseVisualStyleBackColor = true;
			// 
			// ToolbarsCheckedListView
			// 
			this.ToolbarsCheckedListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1});
			this.ToolbarsCheckedListView.FullRowSelect = true;
			this.ToolbarsCheckedListView.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
			this.ToolbarsCheckedListView.HideSelection = false;
			this.ToolbarsCheckedListView.Location = new System.Drawing.Point(6, 6);
			this.ToolbarsCheckedListView.MultiSelect = false;
			this.ToolbarsCheckedListView.Name = "ToolbarsCheckedListView";
			this.ToolbarsCheckedListView.OwnerDraw = true;
			this.ToolbarsCheckedListView.ShowGroups = false;
			this.ToolbarsCheckedListView.Size = new System.Drawing.Size(228, 164);
			this.ToolbarsCheckedListView.TabIndex = 2;
			this.ToolbarsCheckedListView.UseCompatibleStateImageBehavior = false;
			this.ToolbarsCheckedListView.View = System.Windows.Forms.View.Details;
			// 
			// columnHeader1
			// 
			this.columnHeader1.Width = 224;
			// 
			// ResetButton
			// 
			this.ResetButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.ResetButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.None;
			this.ResetButton.Location = new System.Drawing.Point(240, 6);
			this.ResetButton.Name = "ResetButton";
			this.ResetButton.Size = new System.Drawing.Size(75, 23);
			this.ResetButton.TabIndex = 1;
			this.ResetButton.Text = "Reset";
			this.ResetButton.UseVisualStyleBackColor = true;
			this.ResetButton.Click += new System.EventHandler(this.ResetButtonClickEvent);
			// 
			// OptionsTabPage
			// 
			this.OptionsTabPage.Controls.Add(this.ShowShortcutKeysCheckBox);
			this.OptionsTabPage.Controls.Add(this.ShowToolTipsCheckBox);
			this.OptionsTabPage.Location = new System.Drawing.Point(4, 22);
			this.OptionsTabPage.Name = "OptionsTabPage";
			this.OptionsTabPage.Padding = new System.Windows.Forms.Padding(3);
			this.OptionsTabPage.Size = new System.Drawing.Size(321, 176);
			this.OptionsTabPage.TabIndex = 1;
			this.OptionsTabPage.Text = "Options";
			this.OptionsTabPage.UseVisualStyleBackColor = true;
			// 
			// ShowShortcutKeysCheckBox
			// 
			this.ShowShortcutKeysCheckBox.AutoSize = true;
			this.ShowShortcutKeysCheckBox.Location = new System.Drawing.Point(20, 47);
			this.ShowShortcutKeysCheckBox.Name = "ShowShortcutKeysCheckBox";
			this.ShowShortcutKeysCheckBox.Size = new System.Drawing.Size(186, 17);
			this.ShowShortcutKeysCheckBox.TabIndex = 1;
			this.ShowShortcutKeysCheckBox.Text = "Show shortcut keys on tooltips";
			this.ShowShortcutKeysCheckBox.UseVisualStyleBackColor = true;
			// 
			// ShowToolTipsCheckBox
			// 
			this.ShowToolTipsCheckBox.AutoSize = true;
			this.ShowToolTipsCheckBox.Location = new System.Drawing.Point(20, 24);
			this.ShowToolTipsCheckBox.Name = "ShowToolTipsCheckBox";
			this.ShowToolTipsCheckBox.Size = new System.Drawing.Size(98, 17);
			this.ShowToolTipsCheckBox.TabIndex = 0;
			this.ShowToolTipsCheckBox.Text = "Show tooltips";
			this.ShowToolTipsCheckBox.UseVisualStyleBackColor = true;
			// 
			// CloseButton
			// 
			this.CloseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.CloseButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.Close;
			this.CloseButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.CloseButton.Image = ((System.Drawing.Image)(resources.GetObject("CloseButton.Image")));
			this.CloseButton.Location = new System.Drawing.Point(266, 220);
			this.CloseButton.Name = "CloseButton";
			this.CloseButton.Size = new System.Drawing.Size(75, 23);
			this.CloseButton.TabIndex = 1;
			this.CloseButton.Text = "&Close";
			this.CloseButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.CloseButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.CloseButton.UseVisualStyleBackColor = true;
			// 
			// ToolbarCustomizeDialog
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.CancelButton = this.CloseButton;
			this.ClientSize = new System.Drawing.Size(353, 255);
			this.Controls.Add(this.CloseButton);
			this.Controls.Add(this.tabControl1);
			this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "ToolbarCustomizeDialog";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Customize";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ToolbarCustomizeDialogFormClosingEvent);
			this.tabControl1.ResumeLayout(false);
			this.ToolbarsTabPage.ResumeLayout(false);
			this.OptionsTabPage.ResumeLayout(false);
			this.OptionsTabPage.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.TabControl tabControl1;
		private System.Windows.Forms.TabPage ToolbarsTabPage;
		private Controls.Generic.ButtonEx ResetButton;
		private System.Windows.Forms.TabPage OptionsTabPage;
		private System.Windows.Forms.CheckBox ShowShortcutKeysCheckBox;
		private System.Windows.Forms.CheckBox ShowToolTipsCheckBox;
		private Controls.Generic.ButtonEx CloseButton;
		private Controls.Generic.ListViewEx ToolbarsCheckedListView;
		private System.Windows.Forms.ColumnHeader columnHeader1;
	}
}