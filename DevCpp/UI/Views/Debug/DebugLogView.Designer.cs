namespace DevCpp.UI.Views
{
    partial class DebugLogView {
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
			this.components = new System.ComponentModel.Container();
			this.ContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.CopyMenu = new System.Windows.Forms.ToolStripMenuItem();
			this.SelectAllMenu = new System.Windows.Forms.ToolStripMenuItem();
			this.ClearAllMenu = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
			this.WordWrapMenu = new System.Windows.Forms.ToolStripMenuItem();
			this.OutputTextBox = new System.Windows.Forms.TextBox();
			this.ToolStrip = new System.Windows.Forms.ToolStrip();
			this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
			this.LogOutputToolStripComboBox = new System.Windows.Forms.ToolStripComboBox();
			this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
			this.CopyStripButton = new System.Windows.Forms.ToolStripButton();
			this.ClearAllToolStripButton = new System.Windows.Forms.ToolStripButton();
			this.ContextMenuStrip.SuspendLayout();
			this.ToolStrip.SuspendLayout();
			this.SuspendLayout();
			// 
			// ContextMenuStrip
			// 
			this.ContextMenuStrip.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.ContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.CopyMenu,
            this.SelectAllMenu,
            this.ClearAllMenu,
            this.toolStripMenuItem1,
            this.WordWrapMenu});
			this.ContextMenuStrip.Name = "ContextMenuStrip";
			this.ContextMenuStrip.Size = new System.Drawing.Size(135, 98);
			// 
			// CopyMenu
			// 
			this.CopyMenu.Name = "CopyMenu";
			this.CopyMenu.Size = new System.Drawing.Size(134, 22);
			this.CopyMenu.Text = "&Copy";
			this.CopyMenu.Click += new System.EventHandler(this.CopyMenuClickEvent);
			// 
			// SelectAllMenu
			// 
			this.SelectAllMenu.Name = "SelectAllMenu";
			this.SelectAllMenu.Size = new System.Drawing.Size(134, 22);
			this.SelectAllMenu.Text = "&Select All";
			this.SelectAllMenu.Click += new System.EventHandler(this.SelectAllMenuClickEvent);
			// 
			// ClearAllMenu
			// 
			this.ClearAllMenu.Name = "ClearAllMenu";
			this.ClearAllMenu.Size = new System.Drawing.Size(134, 22);
			this.ClearAllMenu.Text = "Clear &All";
			this.ClearAllMenu.Click += new System.EventHandler(this.ClearAllMenuClickEvent);
			// 
			// toolStripMenuItem1
			// 
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new System.Drawing.Size(131, 6);
			// 
			// WordWrapMenu
			// 
			this.WordWrapMenu.CheckOnClick = true;
			this.WordWrapMenu.Name = "WordWrapMenu";
			this.WordWrapMenu.Size = new System.Drawing.Size(134, 22);
			this.WordWrapMenu.Text = "&Word Wrap";
			this.WordWrapMenu.Click += new System.EventHandler(this.WordWrapMenuClickEvent);
			// 
			// OutputTextBox
			// 
			this.OutputTextBox.AcceptsReturn = true;
			this.OutputTextBox.AcceptsTab = true;
			this.OutputTextBox.BackColor = System.Drawing.SystemColors.Window;
			this.OutputTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.OutputTextBox.ContextMenuStrip = this.ContextMenuStrip;
			this.OutputTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
			this.OutputTextBox.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.OutputTextBox.Location = new System.Drawing.Point(0, 25);
			this.OutputTextBox.MaxLength = 32767999;
			this.OutputTextBox.Multiline = true;
			this.OutputTextBox.Name = "OutputTextBox";
			this.OutputTextBox.ReadOnly = true;
			this.OutputTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Both;
			this.OutputTextBox.Size = new System.Drawing.Size(623, 163);
			this.OutputTextBox.TabIndex = 3;
			this.OutputTextBox.WordWrap = false;
			// 
			// ToolStrip
			// 
			this.ToolStrip.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.ToolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
			this.ToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLabel1,
            this.LogOutputToolStripComboBox,
            this.toolStripSeparator1,
            this.CopyStripButton,
            this.ClearAllToolStripButton});
			this.ToolStrip.Location = new System.Drawing.Point(0, 0);
			this.ToolStrip.Name = "ToolStrip";
			this.ToolStrip.Size = new System.Drawing.Size(623, 25);
			this.ToolStrip.TabIndex = 2;
			this.ToolStrip.Text = "toolStrip1";
			// 
			// toolStripLabel1
			// 
			this.toolStripLabel1.Name = "toolStripLabel1";
			this.toolStripLabel1.Size = new System.Drawing.Size(80, 22);
			this.toolStripLabel1.Text = "Show Output:";
			// 
			// LogOutputToolStripComboBox
			// 
			this.LogOutputToolStripComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.LogOutputToolStripComboBox.Items.AddRange(new object[] {
            "All (Console, Log)",
            "Console",
            "Log"});
			this.LogOutputToolStripComboBox.Name = "LogOutputToolStripComboBox";
			this.LogOutputToolStripComboBox.Size = new System.Drawing.Size(121, 25);
			// 
			// toolStripSeparator1
			// 
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
			// 
			// CopyStripButton
			// 
			this.CopyStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.CopyStripButton.Image = global::DevCpp.Properties.Resources.copy;
			this.CopyStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.CopyStripButton.Name = "CopyStripButton";
			this.CopyStripButton.Size = new System.Drawing.Size(23, 22);
			this.CopyStripButton.ToolTipText = "Copy Text";
			// 
			// ClearAllToolStripButton
			// 
			this.ClearAllToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.ClearAllToolStripButton.Image = global::DevCpp.Properties.Resources.closefile;
			this.ClearAllToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.ClearAllToolStripButton.Name = "ClearAllToolStripButton";
			this.ClearAllToolStripButton.Size = new System.Drawing.Size(23, 22);
			this.ClearAllToolStripButton.ToolTipText = "Clear All";
			this.ClearAllToolStripButton.Click += new System.EventHandler(this.ClearAllMenuClickEvent);
			// 
			// DebugLogView
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Window;
			this.Controls.Add(this.OutputTextBox);
			this.Controls.Add(this.ToolStrip);
			this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Name = "DebugLogView";
			this.Size = new System.Drawing.Size(623, 188);
			this.ContextMenuStrip.ResumeLayout(false);
			this.ToolStrip.ResumeLayout(false);
			this.ToolStrip.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip ToolStrip;
        private System.Windows.Forms.ToolStripButton CopyStripButton;
        private System.Windows.Forms.ToolStripButton ClearAllToolStripButton;
        private System.Windows.Forms.TextBox OutputTextBox;
        private System.Windows.Forms.ContextMenuStrip ContextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem CopyMenu;
        private System.Windows.Forms.ToolStripMenuItem ClearAllMenu;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem WordWrapMenu;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem SelectAllMenu;
		private System.Windows.Forms.ToolStripLabel toolStripLabel1;
		private System.Windows.Forms.ToolStripComboBox LogOutputToolStripComboBox;
	}
}
