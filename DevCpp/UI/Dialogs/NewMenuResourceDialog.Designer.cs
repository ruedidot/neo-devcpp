
namespace DevCpp.UI.Dialogs {
    partial class NewMenuResourceDialog {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NewMenuResourceDialog));
            this.AddMenuButton = new System.Windows.Forms.Button();
            this.MenuPreviewTreeView = new System.Windows.Forms.TreeView();
            this.RemoveButton = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.MenuPropertyGrid = new System.Windows.Forms.PropertyGrid();
            this.label1 = new System.Windows.Forms.Label();
            this.AddPopupMenuButton = new System.Windows.Forms.Button();
            this.AddMenuItemButton = new System.Windows.Forms.Button();
            this.OKButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.CancelButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.SuspendLayout();
            // 
            // AddMenuButton
            // 
            this.AddMenuButton.Image = global::DevCpp.Properties.Resources.add;
            this.AddMenuButton.Location = new System.Drawing.Point(222, 24);
            this.AddMenuButton.Name = "AddMenuButton";
            this.AddMenuButton.Size = new System.Drawing.Size(108, 23);
            this.AddMenuButton.TabIndex = 2;
            this.AddMenuButton.Text = "&Menu";
            this.AddMenuButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.AddMenuButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.AddMenuButton.UseVisualStyleBackColor = true;
            this.AddMenuButton.Click += new System.EventHandler(this.AddMenuButtonClickEvent);
            // 
            // MenuPreviewTreeView
            // 
            this.MenuPreviewTreeView.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.MenuPreviewTreeView.HideSelection = false;
            this.MenuPreviewTreeView.Location = new System.Drawing.Point(12, 24);
            this.MenuPreviewTreeView.Name = "MenuPreviewTreeView";
            this.MenuPreviewTreeView.Size = new System.Drawing.Size(204, 272);
            this.MenuPreviewTreeView.TabIndex = 3;
            this.MenuPreviewTreeView.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.MenuPreviewTreeViewAfterSelectEvent);
            this.MenuPreviewTreeView.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.MenuPreviewTreeViewNodeMouseClickEvent);
            // 
            // RemoveButton
            // 
            this.RemoveButton.Enabled = false;
            this.RemoveButton.Location = new System.Drawing.Point(222, 111);
            this.RemoveButton.Name = "RemoveButton";
            this.RemoveButton.Size = new System.Drawing.Size(108, 23);
            this.RemoveButton.TabIndex = 4;
            this.RemoveButton.Text = "Remove";
            this.RemoveButton.UseVisualStyleBackColor = true;
            this.RemoveButton.Click += new System.EventHandler(this.RemoveMenuEntryButtonClickEvent);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(9, 8);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(79, 13);
            this.label4.TabIndex = 11;
            this.label4.Text = "Menu Preview";
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label5.Location = new System.Drawing.Point(-4, 304);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(557, 1);
            this.label5.TabIndex = 12;
            this.label5.Text = "label5";
            // 
            // MenuPropertyGrid
            // 
            this.MenuPropertyGrid.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.MenuPropertyGrid.Location = new System.Drawing.Point(336, 24);
            this.MenuPropertyGrid.Name = "MenuPropertyGrid";
            this.MenuPropertyGrid.Size = new System.Drawing.Size(204, 272);
            this.MenuPropertyGrid.TabIndex = 18;
            this.MenuPropertyGrid.ToolbarVisible = false;
            this.MenuPropertyGrid.PropertyValueChanged += new System.Windows.Forms.PropertyValueChangedEventHandler(this.MenuPropertyGridPropertyValueChangedEvent);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(333, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 13);
            this.label1.TabIndex = 19;
            this.label1.Text = "Menu Properties";
            // 
            // AddPopupMenuButton
            // 
            this.AddPopupMenuButton.Enabled = false;
            this.AddPopupMenuButton.Image = global::DevCpp.Properties.Resources.add;
            this.AddPopupMenuButton.Location = new System.Drawing.Point(222, 53);
            this.AddPopupMenuButton.Name = "AddPopupMenuButton";
            this.AddPopupMenuButton.Size = new System.Drawing.Size(108, 23);
            this.AddPopupMenuButton.TabIndex = 20;
            this.AddPopupMenuButton.Text = "&Popup Menu";
            this.AddPopupMenuButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.AddPopupMenuButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.AddPopupMenuButton.UseVisualStyleBackColor = true;
            this.AddPopupMenuButton.Click += new System.EventHandler(this.AddPopupMenuButtonClickEvent);
            // 
            // AddMenuItemButton
            // 
            this.AddMenuItemButton.Enabled = false;
            this.AddMenuItemButton.Image = global::DevCpp.Properties.Resources.add;
            this.AddMenuItemButton.Location = new System.Drawing.Point(222, 82);
            this.AddMenuItemButton.Name = "AddMenuItemButton";
            this.AddMenuItemButton.Size = new System.Drawing.Size(108, 23);
            this.AddMenuItemButton.TabIndex = 21;
            this.AddMenuItemButton.Text = "Menu &Item";
            this.AddMenuItemButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.AddMenuItemButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.AddMenuItemButton.UseVisualStyleBackColor = true;
            this.AddMenuItemButton.Click += new System.EventHandler(this.AddMenuItemButtonClickEvent);
            // 
            // OKButton
            // 
            this.OKButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.OKButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.OK;
            this.OKButton.Enabled = false;
            this.OKButton.Image = ((System.Drawing.Image)(resources.GetObject("OKButton.Image")));
            this.OKButton.Location = new System.Drawing.Point(384, 316);
            this.OKButton.Name = "OKButton";
            this.OKButton.Size = new System.Drawing.Size(75, 23);
            this.OKButton.TabIndex = 14;
            this.OKButton.Text = "&OK";
            this.OKButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.OKButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.OKButton.UseVisualStyleBackColor = true;
            this.OKButton.Click += new System.EventHandler(this.OKButtonClickEvent);
            // 
            // CancelButton
            // 
            this.CancelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.CancelButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.Cancel;
            this.CancelButton.Image = ((System.Drawing.Image)(resources.GetObject("CancelButton.Image")));
            this.CancelButton.Location = new System.Drawing.Point(465, 316);
            this.CancelButton.Name = "CancelButton";
            this.CancelButton.Size = new System.Drawing.Size(75, 23);
            this.CancelButton.TabIndex = 13;
            this.CancelButton.Text = "&Cancel";
            this.CancelButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.CancelButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.CancelButton.UseVisualStyleBackColor = true;
            this.CancelButton.Click += new System.EventHandler(this.CancelButtonClickEvent);
            // 
            // NewMenuResourceDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(551, 351);
            this.Controls.Add(this.AddMenuItemButton);
            this.Controls.Add(this.AddPopupMenuButton);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.MenuPropertyGrid);
            this.Controls.Add(this.OKButton);
            this.Controls.Add(this.CancelButton);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.RemoveButton);
            this.Controls.Add(this.MenuPreviewTreeView);
            this.Controls.Add(this.AddMenuButton);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "NewMenuResourceDialog";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "New Menu Resource";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button AddMenuButton;
        private System.Windows.Forms.TreeView MenuPreviewTreeView;
        private System.Windows.Forms.Button RemoveButton;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private Controls.Generic.ButtonEx CancelButton;
        private Controls.Generic.ButtonEx OKButton;
        private System.Windows.Forms.PropertyGrid MenuPropertyGrid;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button AddPopupMenuButton;
        private System.Windows.Forms.Button AddMenuItemButton;
    }
}