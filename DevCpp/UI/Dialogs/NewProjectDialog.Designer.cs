namespace DevCpp.UI.Dialogs
{
    partial class NewProjectDialog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NewProjectDialog));
            this.TemplateTabControl = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.ProjectNameText = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ProjectDescriptionText = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.ProjectPathText = new System.Windows.Forms.TextBox();
            this.ExplorerButton = new System.Windows.Forms.Button();
            this.OKButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.CancelButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.HelpButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.HelpProvider = new System.Windows.Forms.HelpProvider();
            this.TemplateTabControl.SuspendLayout();
            this.SuspendLayout();
            // 
            // TemplateTabControl
            // 
            this.TemplateTabControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TemplateTabControl.Controls.Add(this.tabPage1);
            this.TemplateTabControl.Location = new System.Drawing.Point(12, 12);
            this.TemplateTabControl.Name = "TemplateTabControl";
            this.TemplateTabControl.SelectedIndex = 0;
            this.TemplateTabControl.Size = new System.Drawing.Size(485, 182);
            this.TemplateTabControl.TabIndex = 0;
            this.TemplateTabControl.Click += new System.EventHandler(this.TemplateTabControlClickEvent);
            this.TemplateTabControl.Enter += new System.EventHandler(this.TemplateTabControlEnterEvent);
            // 
            // tabPage1
            // 
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(477, 156);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Basic";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // ProjectNameText
            // 
            this.ProjectNameText.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ProjectNameText.Location = new System.Drawing.Point(105, 260);
            this.ProjectNameText.Name = "ProjectNameText";
            this.ProjectNameText.Size = new System.Drawing.Size(392, 22);
            this.ProjectNameText.TabIndex = 2;
            this.ProjectNameText.TextChanged += new System.EventHandler(this.ProjectNameTextChangedEvent);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 263);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Project Name:";
            // 
            // ProjectDescriptionText
            // 
            this.ProjectDescriptionText.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ProjectDescriptionText.Location = new System.Drawing.Point(12, 200);
            this.ProjectDescriptionText.Name = "ProjectDescriptionText";
            this.ProjectDescriptionText.ReadOnly = true;
            this.ProjectDescriptionText.Size = new System.Drawing.Size(485, 22);
            this.ProjectDescriptionText.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label2.Location = new System.Drawing.Point(0, 296);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(514, 1);
            this.label2.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 235);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 13);
            this.label3.TabIndex = 9;
            this.label3.Text = "Project Path:";
            // 
            // ProjectPathText
            // 
            this.ProjectPathText.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ProjectPathText.Location = new System.Drawing.Point(105, 232);
            this.ProjectPathText.Name = "ProjectPathText";
            this.ProjectPathText.Size = new System.Drawing.Size(362, 22);
            this.ProjectPathText.TabIndex = 8;
            this.ProjectPathText.TextChanged += new System.EventHandler(this.ProjectPathTextChangedEvent);
            // 
            // ExplorerButton
            // 
            this.ExplorerButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.ExplorerButton.Image = global::DevCpp.Properties.Resources.explorer;
            this.ExplorerButton.Location = new System.Drawing.Point(473, 231);
            this.ExplorerButton.Name = "ExplorerButton";
            this.ExplorerButton.Size = new System.Drawing.Size(24, 24);
            this.ExplorerButton.TabIndex = 10;
            this.ExplorerButton.UseVisualStyleBackColor = true;
            this.ExplorerButton.Click += new System.EventHandler(this.ExplorerButtonClickEvent);
            // 
            // OKButton
            // 
            this.OKButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.OKButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.OK;
            this.OKButton.Enabled = false;
            this.OKButton.Image = ((System.Drawing.Image)(resources.GetObject("OKButton.Image")));
            this.OKButton.Location = new System.Drawing.Point(260, 309);
            this.OKButton.Name = "OKButton";
            this.OKButton.Size = new System.Drawing.Size(75, 23);
            this.OKButton.TabIndex = 6;
            this.OKButton.Text = "OK";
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
            this.CancelButton.Location = new System.Drawing.Point(341, 309);
            this.CancelButton.Name = "CancelButton";
            this.CancelButton.Size = new System.Drawing.Size(75, 23);
            this.CancelButton.TabIndex = 5;
            this.CancelButton.Text = "Cancel";
            this.CancelButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.CancelButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.CancelButton.UseVisualStyleBackColor = true;
            this.CancelButton.Click += new System.EventHandler(this.CancelButtonClickEvent);
            // 
            // HelpButton
            // 
            this.HelpButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.HelpButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.Help;
            this.HelpProvider.SetHelpKeyword(this.HelpButton, "");
            this.HelpProvider.SetHelpNavigator(this.HelpButton, System.Windows.Forms.HelpNavigator.Topic);
            this.HelpButton.Image = ((System.Drawing.Image)(resources.GetObject("HelpButton.Image")));
            this.HelpButton.Location = new System.Drawing.Point(422, 309);
            this.HelpButton.Name = "HelpButton";
            this.HelpProvider.SetShowHelp(this.HelpButton, true);
            this.HelpButton.Size = new System.Drawing.Size(75, 23);
            this.HelpButton.TabIndex = 1;
            this.HelpButton.Text = "Help";
            this.HelpButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.HelpButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.HelpButton.UseVisualStyleBackColor = true;
            this.HelpButton.Click += new System.EventHandler(this.HelpButtonClickEvent);
            // 
            // HelpProvider
            // 
            this.HelpProvider.HelpNamespace = "Help\\Neo Dev-C++.chm";
            // 
            // NewProjectDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(508, 342);
            this.Controls.Add(this.ExplorerButton);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.ProjectPathText);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.OKButton);
            this.Controls.Add(this.CancelButton);
            this.Controls.Add(this.ProjectDescriptionText);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ProjectNameText);
            this.Controls.Add(this.HelpButton);
            this.Controls.Add(this.TemplateTabControl);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.HelpProvider.SetHelpKeyword(this, "CreatingAProject.html");
            this.HelpProvider.SetHelpNavigator(this, System.Windows.Forms.HelpNavigator.Topic);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "NewProjectDialog";
            this.HelpProvider.SetShowHelp(this, true);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "New Project";
            this.Shown += new System.EventHandler(this.NewProjectDialogShownEvent);
            this.TemplateTabControl.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl TemplateTabControl;
        private System.Windows.Forms.TabPage tabPage1;
        private DevCpp.UI.Controls.Generic.ButtonEx HelpButton;
        private System.Windows.Forms.TextBox ProjectNameText;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox ProjectDescriptionText;
        private DevCpp.UI.Controls.Generic.ButtonEx CancelButton;
        private DevCpp.UI.Controls.Generic.ButtonEx OKButton;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox ProjectPathText;
        private System.Windows.Forms.Button ExplorerButton;
        private System.Windows.Forms.HelpProvider HelpProvider;
    }
}