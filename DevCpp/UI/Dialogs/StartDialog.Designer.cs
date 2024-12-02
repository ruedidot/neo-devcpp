namespace DevCpp.UI.Dialogs {
	partial class StartDialog {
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StartDialog));
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.ProjectsListView = new BrightIdeasSoftware.ObjectListView();
			this.olvColumn1 = ((BrightIdeasSoftware.OLVColumn)(new BrightIdeasSoftware.OLVColumn()));
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.LinkLabel = new System.Windows.Forms.LinkLabel();
			this.label8 = new System.Windows.Forms.Label();
			this.NewButton = new System.Windows.Forms.Button();
			this.OpenButton = new System.Windows.Forms.Button();
			this.BuildVersionLabel = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.ProjectsListView)).BeginInit();
			this.SuspendLayout();
			// 
			// pictureBox1
			// 
			this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
			this.pictureBox1.Location = new System.Drawing.Point(12, 12);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(46, 46);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox1.TabIndex = 0;
			this.pictureBox1.TabStop = false;
			// 
			// ProjectsListView
			// 
			this.ProjectsListView.AllColumns.Add(this.olvColumn1);
			this.ProjectsListView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.ProjectsListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.olvColumn1});
			this.ProjectsListView.Cursor = System.Windows.Forms.Cursors.Default;
			this.ProjectsListView.FullRowSelect = true;
			this.ProjectsListView.HasCollapsibleGroups = false;
			this.ProjectsListView.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
			this.ProjectsListView.HideSelection = false;
			this.ProjectsListView.IsSearchOnSortColumn = false;
			this.ProjectsListView.Location = new System.Drawing.Point(12, 96);
			this.ProjectsListView.Name = "ProjectsListView";
			this.ProjectsListView.PersistentCheckBoxes = false;
			this.ProjectsListView.RowHeight = 42;
			this.ProjectsListView.SelectedBackColor = System.Drawing.Color.LightSkyBlue;
			this.ProjectsListView.ShowGroups = false;
			this.ProjectsListView.Size = new System.Drawing.Size(600, 345);
			this.ProjectsListView.TabIndex = 1;
			this.ProjectsListView.UseCellFormatEvents = true;
			this.ProjectsListView.UseCompatibleStateImageBehavior = false;
			this.ProjectsListView.UseHotItem = true;
			this.ProjectsListView.UseOverlays = false;
			this.ProjectsListView.UseTranslucentHotItem = true;
			this.ProjectsListView.View = System.Windows.Forms.View.Details;
			this.ProjectsListView.FormatCell += new System.EventHandler<BrightIdeasSoftware.FormatCellEventArgs>(this.objectListView1_FormatCell);
			this.ProjectsListView.MouseClick += new System.Windows.Forms.MouseEventHandler(this.ProjectsListViewMouseClickEvent);
			// 
			// olvColumn1
			// 
			this.olvColumn1.AspectName = "Title";
			this.olvColumn1.FillsFreeSpace = true;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(9, 80);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(164, 13);
			this.label1.TabIndex = 4;
			this.label1.Text = "Select a recent project to open";
			// 
			// label2
			// 
			this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.label2.Location = new System.Drawing.Point(1, 67);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(621, 1);
			this.label2.TabIndex = 6;
			this.label2.Text = "label2";
			// 
			// LinkLabel
			// 
			this.LinkLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.LinkLabel.Location = new System.Drawing.Point(453, 479);
			this.LinkLabel.Name = "LinkLabel";
			this.LinkLabel.Size = new System.Drawing.Size(159, 29);
			this.LinkLabel.TabIndex = 8;
			this.LinkLabel.TabStop = true;
			this.LinkLabel.Text = "Just open the workspace...";
			this.LinkLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.LinkLabel.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LinkLabelLinkClicked);
			// 
			// label8
			// 
			this.label8.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label8.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
			this.label8.Location = new System.Drawing.Point(64, 7);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(134, 25);
			this.label8.TabIndex = 9;
			this.label8.Text = "Neo Dev-C++";
			// 
			// NewButton
			// 
			this.NewButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.NewButton.Image = global::DevCpp.Properties.Resources.newproject;
			this.NewButton.Location = new System.Drawing.Point(12, 481);
			this.NewButton.Name = "NewButton";
			this.NewButton.Size = new System.Drawing.Size(123, 25);
			this.NewButton.TabIndex = 7;
			this.NewButton.Text = "&New Project";
			this.NewButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.NewButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.NewButton.UseVisualStyleBackColor = true;
			this.NewButton.Click += new System.EventHandler(this.NewButtonClickEvent);
			// 
			// OpenButton
			// 
			this.OpenButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.OpenButton.Image = global::DevCpp.Properties.Resources.explorer;
			this.OpenButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.OpenButton.Location = new System.Drawing.Point(141, 481);
			this.OpenButton.Name = "OpenButton";
			this.OpenButton.Size = new System.Drawing.Size(123, 25);
			this.OpenButton.TabIndex = 5;
			this.OpenButton.Text = "&Open From";
			this.OpenButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.OpenButton.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
			this.OpenButton.UseVisualStyleBackColor = true;
			this.OpenButton.Click += new System.EventHandler(this.OpenButtonClickEvent);
			// 
			// BuildVersionLabel
			// 
			this.BuildVersionLabel.AutoSize = true;
			this.BuildVersionLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.BuildVersionLabel.ForeColor = System.Drawing.Color.MidnightBlue;
			this.BuildVersionLabel.Location = new System.Drawing.Point(66, 34);
			this.BuildVersionLabel.Name = "BuildVersionLabel";
			this.BuildVersionLabel.Size = new System.Drawing.Size(117, 13);
			this.BuildVersionLabel.TabIndex = 10;
			this.BuildVersionLabel.Text = "Version {0} (Build {1})";
			// 
			// label3
			// 
			this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.label3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.label3.Location = new System.Drawing.Point(12, 453);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(600, 1);
			this.label3.TabIndex = 11;
			// 
			// label4
			// 
			this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(9, 463);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(80, 13);
			this.label4.TabIndex = 12;
			this.label4.Text = "Other options";
			// 
			// StartDialog
			// 
			this.AllowFormChrome = false;
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			this.ClientSize = new System.Drawing.Size(624, 518);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.BuildVersionLabel);
			this.Controls.Add(this.label8);
			this.Controls.Add(this.LinkLabel);
			this.Controls.Add(this.NewButton);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.OpenButton);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.ProjectsListView);
			this.Controls.Add(this.pictureBox1);
			this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.MaximizeBox = false;
			this.MaximumSize = new System.Drawing.Size(1024, 768);
			this.MinimumSize = new System.Drawing.Size(640, 480);
			this.Name = "StartDialog";
			this.ShowIcon = false;
			this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Neo Dev-C++";
			this.UseDropShadow = false;
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.ProjectsListView)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.PictureBox pictureBox1;
		private BrightIdeasSoftware.ObjectListView ProjectsListView;
		private BrightIdeasSoftware.OLVColumn olvColumn1;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button OpenButton;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Button NewButton;
		private System.Windows.Forms.LinkLabel LinkLabel;
		private System.Windows.Forms.Label label8;
		private System.Windows.Forms.Label BuildVersionLabel;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label4;
	}
}