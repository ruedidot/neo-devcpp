namespace DevCpp.UI.Controls
{
    partial class DirectoriesPanelControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.UpButton = new System.Windows.Forms.Button();
            this.DownButton = new System.Windows.Forms.Button();
            this.DirectoriesList = new DevCpp.UI.Controls.Generic.ListBoxEx();
            this.DirectoryText = new System.Windows.Forms.TextBox();
            this.BrowseButton = new System.Windows.Forms.Button();
            this.DeleteInvalidButton = new System.Windows.Forms.Button();
            this.DeleteButton = new System.Windows.Forms.Button();
            this.AddButton = new System.Windows.Forms.Button();
            this.ReplaceButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // UpButton
            // 
            this.UpButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.UpButton.Location = new System.Drawing.Point(349, 0);
            this.UpButton.Name = "UpButton";
            this.UpButton.Size = new System.Drawing.Size(70, 24);
            this.UpButton.TabIndex = 0;
            this.UpButton.Text = "Up";
            this.UpButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.UpButton.UseVisualStyleBackColor = true;
            this.UpButton.Click += new System.EventHandler(this.UpButtonClickEvent);
            // 
            // DownButton
            // 
            this.DownButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.DownButton.Location = new System.Drawing.Point(349, 30);
            this.DownButton.Name = "DownButton";
            this.DownButton.Size = new System.Drawing.Size(70, 24);
            this.DownButton.TabIndex = 1;
            this.DownButton.Text = "Down";
            this.DownButton.UseVisualStyleBackColor = true;
            this.DownButton.Click += new System.EventHandler(this.DownButtonClickEvent);
            // 
            // DirectoriesList
            // 
            this.DirectoriesList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DirectoriesList.FormattingEnabled = true;
            this.DirectoriesList.HorizontalScrollbar = true;
            this.DirectoriesList.IntegralHeight = false;
            this.DirectoriesList.Location = new System.Drawing.Point(1, 1);
            this.DirectoriesList.Name = "DirectoriesList";
            this.DirectoriesList.Size = new System.Drawing.Size(342, 154);
            this.DirectoriesList.TabIndex = 2;
            this.DirectoriesList.SelectedIndexChanged += new System.EventHandler(this.DirectoriesListSelectedIndexChangedEvent);
            // 
            // DirectoryText
            // 
            this.DirectoryText.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DirectoryText.Location = new System.Drawing.Point(1, 160);
            this.DirectoryText.Name = "DirectoryText";
            this.DirectoryText.Size = new System.Drawing.Size(310, 22);
            this.DirectoryText.TabIndex = 3;
            this.DirectoryText.TextChanged += new System.EventHandler(this.DirectoryTextChangedEvent);
            // 
            // BrowseButton
            // 
            this.BrowseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.BrowseButton.Image = global::DevCpp.Properties.Resources.explorer;
            this.BrowseButton.Location = new System.Drawing.Point(317, 160);
            this.BrowseButton.Name = "BrowseButton";
            this.BrowseButton.Size = new System.Drawing.Size(27, 23);
            this.BrowseButton.TabIndex = 8;
            this.BrowseButton.UseVisualStyleBackColor = true;
            this.BrowseButton.Click += new System.EventHandler(this.BrowseButtonClickEvent);
            // 
            // DeleteInvalidButton
            // 
            this.DeleteInvalidButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.DeleteInvalidButton.Location = new System.Drawing.Point(349, 115);
            this.DeleteInvalidButton.Name = "DeleteInvalidButton";
            this.DeleteInvalidButton.Size = new System.Drawing.Size(70, 40);
            this.DeleteInvalidButton.TabIndex = 11;
            this.DeleteInvalidButton.Text = "Delete Invalid";
            this.DeleteInvalidButton.UseVisualStyleBackColor = true;
            this.DeleteInvalidButton.Click += new System.EventHandler(this.DeleteInvalidButtonClickEvent);
            // 
            // DeleteButton
            // 
            this.DeleteButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.DeleteButton.Location = new System.Drawing.Point(349, 86);
            this.DeleteButton.Name = "DeleteButton";
            this.DeleteButton.Size = new System.Drawing.Size(70, 23);
            this.DeleteButton.TabIndex = 12;
            this.DeleteButton.Text = "Delete";
            this.DeleteButton.UseVisualStyleBackColor = true;
            this.DeleteButton.Click += new System.EventHandler(this.DeleteButtonClickEvent);
            // 
            // AddButton
            // 
            this.AddButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.AddButton.Location = new System.Drawing.Point(188, 188);
            this.AddButton.Name = "AddButton";
            this.AddButton.Size = new System.Drawing.Size(75, 23);
            this.AddButton.TabIndex = 13;
            this.AddButton.Text = "Add";
            this.AddButton.UseVisualStyleBackColor = true;
            this.AddButton.Click += new System.EventHandler(this.AddButtonClickEvent);
            // 
            // ReplaceButton
            // 
            this.ReplaceButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.ReplaceButton.Location = new System.Drawing.Point(269, 188);
            this.ReplaceButton.Name = "ReplaceButton";
            this.ReplaceButton.Size = new System.Drawing.Size(75, 23);
            this.ReplaceButton.TabIndex = 14;
            this.ReplaceButton.Text = "Replace";
            this.ReplaceButton.UseVisualStyleBackColor = true;
            this.ReplaceButton.Click += new System.EventHandler(this.ReplaceButtonClickEvent);
            // 
            // DirectoriesPanelControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.ReplaceButton);
            this.Controls.Add(this.AddButton);
            this.Controls.Add(this.DeleteButton);
            this.Controls.Add(this.DeleteInvalidButton);
            this.Controls.Add(this.BrowseButton);
            this.Controls.Add(this.DirectoryText);
            this.Controls.Add(this.DirectoriesList);
            this.Controls.Add(this.DownButton);
            this.Controls.Add(this.UpButton);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.Name = "DirectoriesPanelControl";
            this.Padding = new System.Windows.Forms.Padding(3);
            this.Size = new System.Drawing.Size(420, 212);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button UpButton;
        private System.Windows.Forms.Button DownButton;
        private DevCpp.UI.Controls.Generic.ListBoxEx DirectoriesList;
        private System.Windows.Forms.TextBox DirectoryText;
        private System.Windows.Forms.Button BrowseButton;
        private System.Windows.Forms.Button DeleteInvalidButton;
        private System.Windows.Forms.Button DeleteButton;
        private System.Windows.Forms.Button AddButton;
        private System.Windows.Forms.Button ReplaceButton;
    }
}
