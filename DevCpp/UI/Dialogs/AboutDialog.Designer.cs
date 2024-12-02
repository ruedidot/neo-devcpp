namespace DevCpp.UI.Dialogs
{
    partial class AboutDialog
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AboutDialog));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.OKButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label2 = new System.Windows.Forms.Label();
            this.SiteLinkLabel = new System.Windows.Forms.LinkLabel();
            this.label7 = new System.Windows.Forms.Label();
            this.DonationLinkLabel = new System.Windows.Forms.LinkLabel();
            this.CheckUpdatesButton = new System.Windows.Forms.Button();
            this.AuthorsButton = new System.Windows.Forms.Button();
            this.IconPictureBox = new System.Windows.Forms.PictureBox();
            this.label8 = new System.Windows.Forms.Label();
            this.BuildVersionLabel = new System.Windows.Forms.Label();
            this.CompilerLabel = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.ProjectLinkLabel = new System.Windows.Forms.LinkLabel();
            this.EasterEggContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.letsTheEggBeginToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.EasterEggToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.EasterEggImageList = new System.Windows.Forms.ImageList(this.components);
            this.LibrariesButton = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.IconPictureBox)).BeginInit();
            this.EasterEggContextMenuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Location = new System.Drawing.Point(12, 186);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(405, 192);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "GNU General Public License";
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.SystemColors.Window;
            this.textBox1.Location = new System.Drawing.Point(6, 21);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox1.Size = new System.Drawing.Size(393, 165);
            this.textBox1.TabIndex = 0;
            this.textBox1.TabStop = false;
            this.textBox1.Text = resources.GetString("textBox1.Text");
            // 
            // OKButton
            // 
            this.OKButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.Close;
            this.OKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.OKButton.Image = ((System.Drawing.Image)(resources.GetObject("OKButton.Image")));
            this.OKButton.Location = new System.Drawing.Point(342, 523);
            this.OKButton.Name = "OKButton";
            this.OKButton.Size = new System.Drawing.Size(75, 23);
            this.OKButton.TabIndex = 3;
            this.OKButton.Text = "&OK";
            this.OKButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.OKButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.OKButton.UseVisualStyleBackColor = true;
            this.OKButton.Click += new System.EventHandler(this.OKButtonClickEvent);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tableLayoutPanel1);
            this.groupBox2.Location = new System.Drawing.Point(12, 384);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(405, 90);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Contact Information";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 39.69466F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60.30534F));
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.SiteLinkLabel, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.label7, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.DonationLinkLabel, 1, 2);
            this.tableLayoutPanel1.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(6, 21);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(393, 64);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Neo Dev-C++ site:";
            // 
            // SiteLinkLabel
            // 
            this.SiteLinkLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.SiteLinkLabel.AutoSize = true;
            this.SiteLinkLabel.Location = new System.Drawing.Point(159, 3);
            this.SiteLinkLabel.Name = "SiteLinkLabel";
            this.SiteLinkLabel.Size = new System.Drawing.Size(218, 13);
            this.SiteLinkLabel.TabIndex = 5;
            this.SiteLinkLabel.TabStop = true;
            this.SiteLinkLabel.Text = "https://github.com/ruedidot/neo-devcpp";
            this.SiteLinkLabel.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.SiteLinkLabelLinkClickedEvent);
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label7.AutoSize = true;
            this.tableLayoutPanel1.SetColumnSpan(this.label7, 2);
            this.label7.Location = new System.Drawing.Point(3, 23);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(275, 13);
            this.label7.TabIndex = 6;
            this.label7.Text = "Please support Neo Dev-C++ by making a donation:";
            // 
            // DonationLinkLabel
            // 
            this.DonationLinkLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.DonationLinkLabel.AutoSize = true;
            this.DonationLinkLabel.Location = new System.Drawing.Point(159, 45);
            this.DonationLinkLabel.Name = "DonationLinkLabel";
            this.DonationLinkLabel.Size = new System.Drawing.Size(218, 13);
            this.DonationLinkLabel.TabIndex = 11;
            this.DonationLinkLabel.TabStop = true;
            this.DonationLinkLabel.Text = "https://github.com/ruedidot/neo-devcpp\r\n";
            this.DonationLinkLabel.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.DonationLinkLabelLinkClickedEvent);
            // 
            // CheckUpdatesButton
            // 
            this.CheckUpdatesButton.Image = global::DevCpp.Properties.Resources.webupdate1;
            this.CheckUpdatesButton.Location = new System.Drawing.Point(12, 523);
            this.CheckUpdatesButton.Name = "CheckUpdatesButton";
            this.CheckUpdatesButton.Size = new System.Drawing.Size(157, 23);
            this.CheckUpdatesButton.TabIndex = 6;
            this.CheckUpdatesButton.Text = "Check for updates";
            this.CheckUpdatesButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.CheckUpdatesButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.CheckUpdatesButton.UseVisualStyleBackColor = true;
            this.CheckUpdatesButton.Click += new System.EventHandler(this.CheckUpdatesButtonClickEvent);
            // 
            // AuthorsButton
            // 
            this.AuthorsButton.AllowDrop = true;
            this.AuthorsButton.Image = ((System.Drawing.Image)(resources.GetObject("AuthorsButton.Image")));
            this.AuthorsButton.Location = new System.Drawing.Point(261, 480);
            this.AuthorsButton.Name = "AuthorsButton";
            this.AuthorsButton.Size = new System.Drawing.Size(75, 23);
            this.AuthorsButton.TabIndex = 5;
            this.AuthorsButton.Text = "Authors";
            this.AuthorsButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.AuthorsButton.UseVisualStyleBackColor = true;
            this.AuthorsButton.Click += new System.EventHandler(this.AuthorsButtonClickEvent);
            this.AuthorsButton.DragDrop += new System.Windows.Forms.DragEventHandler(this.AuthorsButton_DragDrop);
            this.AuthorsButton.DragEnter += new System.Windows.Forms.DragEventHandler(this.AuthorsButton_DragEnter);
            // 
            // IconPictureBox
            // 
            this.IconPictureBox.Image = ((System.Drawing.Image)(resources.GetObject("IconPictureBox.Image")));
            this.IconPictureBox.Location = new System.Drawing.Point(12, 12);
            this.IconPictureBox.Name = "IconPictureBox";
            this.IconPictureBox.Size = new System.Drawing.Size(46, 46);
            this.IconPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.IconPictureBox.TabIndex = 7;
            this.IconPictureBox.TabStop = false;
            this.IconPictureBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.IconPictureBox_MouseDown);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.label8.Location = new System.Drawing.Point(64, 7);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(134, 25);
            this.label8.TabIndex = 8;
            this.label8.Text = "Neo Dev-C++";
            // 
            // BuildVersionLabel
            // 
            this.BuildVersionLabel.AutoSize = true;
            this.BuildVersionLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BuildVersionLabel.ForeColor = System.Drawing.Color.MidnightBlue;
            this.BuildVersionLabel.Location = new System.Drawing.Point(66, 34);
            this.BuildVersionLabel.Name = "BuildVersionLabel";
            this.BuildVersionLabel.Size = new System.Drawing.Size(117, 13);
            this.BuildVersionLabel.TabIndex = 9;
            this.BuildVersionLabel.Text = "Version {0} (Build {1})";
            // 
            // CompilerLabel
            // 
            this.CompilerLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CompilerLabel.Location = new System.Drawing.Point(9, 67);
            this.CompilerLabel.Name = "CompilerLabel";
            this.CompilerLabel.Size = new System.Drawing.Size(402, 39);
            this.CompilerLabel.TabIndex = 10;
            this.CompilerLabel.Text = "TDM-GCC compiler {0}";
            // 
            // label11
            // 
            this.label11.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label11.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label11.Location = new System.Drawing.Point(12, 115);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(405, 2);
            this.label11.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(9, 128);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(408, 37);
            this.label1.TabIndex = 13;
            this.label1.Text = "This program is free software. If you like it and want to support further develop" +
    "ment, please donate!";
            // 
            // ProjectLinkLabel
            // 
            this.ProjectLinkLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ProjectLinkLabel.AutoSize = true;
            this.ProjectLinkLabel.Location = new System.Drawing.Point(9, 161);
            this.ProjectLinkLabel.Name = "ProjectLinkLabel";
            this.ProjectLinkLabel.Size = new System.Drawing.Size(218, 13);
            this.ProjectLinkLabel.TabIndex = 14;
            this.ProjectLinkLabel.TabStop = true;
            this.ProjectLinkLabel.Text = "https://github.com/ruedidot/neo-devcpp";
            this.ProjectLinkLabel.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.ProjectLinkLabelLinkClickedEvent);
            // 
            // EasterEggContextMenuStrip
            // 
            this.EasterEggContextMenuStrip.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.EasterEggContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.letsTheEggBeginToolStripMenuItem});
            this.EasterEggContextMenuStrip.Name = "EasterEggContextMenuStrip";
            this.EasterEggContextMenuStrip.ShowImageMargin = false;
            this.EasterEggContextMenuStrip.Size = new System.Drawing.Size(165, 26);
            this.EasterEggContextMenuStrip.Click += new System.EventHandler(this.EasterEggContextMenuStripClickEvent);
            // 
            // letsTheEggBeginToolStripMenuItem
            // 
            this.letsTheEggBeginToolStripMenuItem.Name = "letsTheEggBeginToolStripMenuItem";
            this.letsTheEggBeginToolStripMenuItem.Size = new System.Drawing.Size(164, 22);
            this.letsTheEggBeginToolStripMenuItem.Text = "Let\'s the egg begin ;-)";
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Magenta;
            this.imageList1.Images.SetKeyName(0, "egg.png");
            // 
            // EasterEggImageList
            // 
            this.EasterEggImageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("EasterEggImageList.ImageStream")));
            this.EasterEggImageList.TransparentColor = System.Drawing.Color.Transparent;
            this.EasterEggImageList.Images.SetKeyName(0, "devcpp_cyan.ico");
            this.EasterEggImageList.Images.SetKeyName(1, "devcpp_blue.ico");
            this.EasterEggImageList.Images.SetKeyName(2, "devcpp_brown.ico");
            this.EasterEggImageList.Images.SetKeyName(3, "devcpp_red.ico");
            this.EasterEggImageList.Images.SetKeyName(4, "devcpp_green.ico");
            this.EasterEggImageList.Images.SetKeyName(5, "devcpp_yellow.ico");
            // 
            // LibrariesButton
            // 
            this.LibrariesButton.AllowDrop = true;
            this.LibrariesButton.Image = global::DevCpp.Properties.Resources.compilerun;
            this.LibrariesButton.Location = new System.Drawing.Point(342, 480);
            this.LibrariesButton.Name = "LibrariesButton";
            this.LibrariesButton.Size = new System.Drawing.Size(75, 23);
            this.LibrariesButton.TabIndex = 15;
            this.LibrariesButton.Text = "Libraries";
            this.LibrariesButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.LibrariesButton.UseVisualStyleBackColor = true;
            this.LibrariesButton.Click += new System.EventHandler(this.LibrariesButtonClickEvent);
            // 
            // label3
            // 
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(12, 511);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(405, 2);
            this.label3.TabIndex = 16;
            // 
            // AboutDialog
            // 
            this.AcceptButton = this.OKButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.OKButton;
            this.ClientSize = new System.Drawing.Size(429, 558);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.LibrariesButton);
            this.Controls.Add(this.ProjectLinkLabel);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.CompilerLabel);
            this.Controls.Add(this.BuildVersionLabel);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.IconPictureBox);
            this.Controls.Add(this.CheckUpdatesButton);
            this.Controls.Add(this.AuthorsButton);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.OKButton);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AboutDialog";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "About Neo Dev-C++ :-)";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.AboutDialogFormClosedEvent);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.IconPictureBox)).EndInit();
            this.EasterEggContextMenuStrip.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox textBox1;
        private DevCpp.UI.Controls.Generic.ButtonEx OKButton;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.LinkLabel SiteLinkLabel;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button AuthorsButton;
        private System.Windows.Forms.Button CheckUpdatesButton;
        private System.Windows.Forms.LinkLabel DonationLinkLabel;
        private System.Windows.Forms.PictureBox IconPictureBox;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label BuildVersionLabel;
        private System.Windows.Forms.Label CompilerLabel;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.LinkLabel ProjectLinkLabel;
        private System.Windows.Forms.ContextMenuStrip EasterEggContextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem letsTheEggBeginToolStripMenuItem;
        private System.Windows.Forms.ToolTip EasterEggToolTip;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.ImageList EasterEggImageList;
        private System.Windows.Forms.Button LibrariesButton;
        private System.Windows.Forms.Label label3;
    }
}