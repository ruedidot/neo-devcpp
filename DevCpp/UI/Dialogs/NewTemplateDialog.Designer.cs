namespace DevCpp.UI.Dialogs
{
    partial class NewTemplateDialog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NewTemplateDialog));
            this.ImageList = new System.Windows.Forms.ImageList(this.components);
            this.CreateButton = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.CancelButton = new System.Windows.Forms.Button();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.ProjectTypeComboBox = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.IsCppCheckBox = new System.Windows.Forms.CheckBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.ExtraLinkerOptionsTextBox = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.CppCompilerOptionsTextBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.CCompilerOptionsTextBox = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.TemplateNameTextBox = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.TemplateLibraryButton = new System.Windows.Forms.Button();
            this.CategoryComboBox = new System.Windows.Forms.ComboBox();
            this.TemplateBrowseButton = new System.Windows.Forms.Button();
            this.TemplateIconBox = new System.Windows.Forms.PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.DescriptionText = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.OptionsTab = new System.Windows.Forms.TabControl();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.CCodeScintilla = new ScintillaNET.Scintilla();
            this.EnableCCodeCheckBox = new System.Windows.Forms.CheckBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.CppCodeScintilla = new ScintillaNET.Scintilla();
            this.EnableCppCodeCheckBox = new System.Windows.Forms.CheckBox();
            this.tabPage1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TemplateIconBox)).BeginInit();
            this.OptionsTab.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.SuspendLayout();
            // 
            // ImageList
            // 
            this.ImageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ImageList.ImageStream")));
            this.ImageList.TransparentColor = System.Drawing.Color.Transparent;
            this.ImageList.Images.SetKeyName(0, "package.png");
            // 
            // CreateButton
            // 
            this.CreateButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.CreateButton.Enabled = false;
            this.CreateButton.Image = global::DevCpp.Properties.Resources.compile;
            this.CreateButton.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.CreateButton.Location = new System.Drawing.Point(321, 515);
            this.CreateButton.Name = "CreateButton";
            this.CreateButton.Size = new System.Drawing.Size(75, 25);
            this.CreateButton.TabIndex = 3;
            this.CreateButton.Text = "Create";
            this.CreateButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.CreateButton.UseVisualStyleBackColor = true;
            this.CreateButton.Click += new System.EventHandler(this.CreateButtonClickEvent);
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label5.Location = new System.Drawing.Point(0, 504);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(491, 1);
            this.label5.TabIndex = 4;
            this.label5.Text = "label5";
            // 
            // CancelButton
            // 
            this.CancelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.CancelButton.Location = new System.Drawing.Point(402, 515);
            this.CancelButton.Name = "CancelButton";
            this.CancelButton.Size = new System.Drawing.Size(75, 25);
            this.CancelButton.TabIndex = 5;
            this.CancelButton.Text = "&Cancel";
            this.CancelButton.UseVisualStyleBackColor = true;
            this.CancelButton.Click += new System.EventHandler(this.CancelButtonClickEvent);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.groupBox2);
            this.tabPage1.Controls.Add(this.groupBox4);
            this.tabPage1.Controls.Add(this.groupBox1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(10);
            this.tabPage1.Size = new System.Drawing.Size(457, 457);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Template Info";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.ProjectTypeComboBox);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.IsCppCheckBox);
            this.groupBox2.Location = new System.Drawing.Point(9, 179);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(435, 85);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Project Type/Build";
            // 
            // ProjectTypeComboBox
            // 
            this.ProjectTypeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ProjectTypeComboBox.FormattingEnabled = true;
            this.ProjectTypeComboBox.Location = new System.Drawing.Point(84, 25);
            this.ProjectTypeComboBox.Name = "ProjectTypeComboBox";
            this.ProjectTypeComboBox.Size = new System.Drawing.Size(140, 21);
            this.ProjectTypeComboBox.TabIndex = 14;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(8, 28);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(70, 13);
            this.label10.TabIndex = 16;
            this.label10.Text = "Project type:";
            // 
            // IsCppCheckBox
            // 
            this.IsCppCheckBox.AutoSize = true;
            this.IsCppCheckBox.Location = new System.Drawing.Point(84, 52);
            this.IsCppCheckBox.Name = "IsCppCheckBox";
            this.IsCppCheckBox.Size = new System.Drawing.Size(153, 17);
            this.IsCppCheckBox.TabIndex = 15;
            this.IsCppCheckBox.Text = "Build as C++ application";
            this.IsCppCheckBox.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            this.groupBox4.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox4.Controls.Add(this.ExtraLinkerOptionsTextBox);
            this.groupBox4.Controls.Add(this.label9);
            this.groupBox4.Controls.Add(this.CppCompilerOptionsTextBox);
            this.groupBox4.Controls.Add(this.label4);
            this.groupBox4.Controls.Add(this.label1);
            this.groupBox4.Controls.Add(this.CCompilerOptionsTextBox);
            this.groupBox4.Location = new System.Drawing.Point(9, 270);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(435, 174);
            this.groupBox4.TabIndex = 10;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Project Options";
            // 
            // ExtraLinkerOptionsTextBox
            // 
            this.ExtraLinkerOptionsTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ExtraLinkerOptionsTextBox.Location = new System.Drawing.Point(11, 138);
            this.ExtraLinkerOptionsTextBox.Name = "ExtraLinkerOptionsTextBox";
            this.ExtraLinkerOptionsTextBox.Size = new System.Drawing.Size(412, 22);
            this.ExtraLinkerOptionsTextBox.TabIndex = 10;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(8, 122);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(185, 13);
            this.label9.TabIndex = 13;
            this.label9.Text = "Object (.o) files and linker options:";
            // 
            // CppCompilerOptionsTextBox
            // 
            this.CppCompilerOptionsTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.CppCompilerOptionsTextBox.Location = new System.Drawing.Point(11, 90);
            this.CppCompilerOptionsTextBox.Name = "CppCompilerOptionsTextBox";
            this.CppCompilerOptionsTextBox.Size = new System.Drawing.Size(412, 22);
            this.CppCompilerOptionsTextBox.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(8, 74);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(123, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "C++ compiler options:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "C compiler options:";
            // 
            // CCompilerOptionsTextBox
            // 
            this.CCompilerOptionsTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.CCompilerOptionsTextBox.Location = new System.Drawing.Point(11, 43);
            this.CCompilerOptionsTextBox.Name = "CCompilerOptionsTextBox";
            this.CCompilerOptionsTextBox.Size = new System.Drawing.Size(412, 22);
            this.CCompilerOptionsTextBox.TabIndex = 7;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.TemplateNameTextBox);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.TemplateLibraryButton);
            this.groupBox1.Controls.Add(this.CategoryComboBox);
            this.groupBox1.Controls.Add(this.TemplateBrowseButton);
            this.groupBox1.Controls.Add(this.TemplateIconBox);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.DescriptionText);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(9, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(435, 167);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "General";
            // 
            // TemplateNameTextBox
            // 
            this.TemplateNameTextBox.Location = new System.Drawing.Point(95, 20);
            this.TemplateNameTextBox.Name = "TemplateNameTextBox";
            this.TemplateNameTextBox.Size = new System.Drawing.Size(328, 22);
            this.TemplateNameTextBox.TabIndex = 0;
            this.TemplateNameTextBox.TextChanged += new System.EventHandler(this.TemplateNameTextBoxTextChangedEvent);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(7, 123);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(81, 13);
            this.label8.TabIndex = 10;
            this.label8.Text = "Template icon:";
            // 
            // TemplateLibraryButton
            // 
            this.TemplateLibraryButton.Location = new System.Drawing.Point(153, 132);
            this.TemplateLibraryButton.Name = "TemplateLibraryButton";
            this.TemplateLibraryButton.Size = new System.Drawing.Size(84, 23);
            this.TemplateLibraryButton.TabIndex = 4;
            this.TemplateLibraryButton.Text = "Icon Library";
            this.TemplateLibraryButton.UseVisualStyleBackColor = true;
            this.TemplateLibraryButton.Click += new System.EventHandler(this.IconLibraryButtonClickEvent);
            // 
            // CategoryComboBox
            // 
            this.CategoryComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.CategoryComboBox.FormattingEnabled = true;
            this.CategoryComboBox.Location = new System.Drawing.Point(95, 76);
            this.CategoryComboBox.Name = "CategoryComboBox";
            this.CategoryComboBox.Size = new System.Drawing.Size(328, 21);
            this.CategoryComboBox.TabIndex = 2;
            this.CategoryComboBox.SelectedIndexChanged += new System.EventHandler(this.CategoryComboBoxSelectedIndexChangedEvent);
            this.CategoryComboBox.TextChanged += new System.EventHandler(this.TemplateNameTextBoxTextChangedEvent);
            // 
            // TemplateBrowseButton
            // 
            this.TemplateBrowseButton.Image = global::DevCpp.Properties.Resources.explorer;
            this.TemplateBrowseButton.Location = new System.Drawing.Point(153, 103);
            this.TemplateBrowseButton.Name = "TemplateBrowseButton";
            this.TemplateBrowseButton.Size = new System.Drawing.Size(84, 23);
            this.TemplateBrowseButton.TabIndex = 3;
            this.TemplateBrowseButton.Text = "Browse";
            this.TemplateBrowseButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.TemplateBrowseButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.TemplateBrowseButton.UseVisualStyleBackColor = true;
            this.TemplateBrowseButton.Click += new System.EventHandler(this.IconBrowseButtonClickEvent);
            // 
            // TemplateIconBox
            // 
            this.TemplateIconBox.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.TemplateIconBox.Location = new System.Drawing.Point(95, 103);
            this.TemplateIconBox.Name = "TemplateIconBox";
            this.TemplateIconBox.Size = new System.Drawing.Size(52, 53);
            this.TemplateIconBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.TemplateIconBox.TabIndex = 5;
            this.TemplateIconBox.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 79);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Category:";
            // 
            // DescriptionText
            // 
            this.DescriptionText.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DescriptionText.Location = new System.Drawing.Point(95, 48);
            this.DescriptionText.Name = "DescriptionText";
            this.DescriptionText.Size = new System.Drawing.Size(328, 22);
            this.DescriptionText.TabIndex = 1;
            this.DescriptionText.TextChanged += new System.EventHandler(this.DescriptionTextTextChangedEvent);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(8, 51);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(69, 13);
            this.label6.TabIndex = 1;
            this.label6.Text = "Description:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(39, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Name:";
            // 
            // OptionsTab
            // 
            this.OptionsTab.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.OptionsTab.Controls.Add(this.tabPage1);
            this.OptionsTab.Controls.Add(this.tabPage2);
            this.OptionsTab.Controls.Add(this.tabPage3);
            this.OptionsTab.Location = new System.Drawing.Point(12, 12);
            this.OptionsTab.Name = "OptionsTab";
            this.OptionsTab.SelectedIndex = 0;
            this.OptionsTab.Size = new System.Drawing.Size(465, 483);
            this.OptionsTab.TabIndex = 1;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.CCodeScintilla);
            this.tabPage2.Controls.Add(this.EnableCCodeCheckBox);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(457, 457);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "C Code";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // CCodeScintilla
            // 
            this.CCodeScintilla.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.CCodeScintilla.AutoCMaxHeight = 9;
            this.CCodeScintilla.Location = new System.Drawing.Point(3, 24);
            this.CCodeScintilla.Name = "CCodeScintilla";
            this.CCodeScintilla.ScrollWidth = 400;
            this.CCodeScintilla.Size = new System.Drawing.Size(451, 430);
            this.CCodeScintilla.TabIndex = 0;
            this.CCodeScintilla.Text = "#include <stdio.h>\r\n#include <stdlib.h>\r\n#include <windows.h>\r\n\r\nint main(int arg" +
    "c, char *argv[])\r\n{\r\n    /* Put your C code here */\r\n    return 0;\r\n}";
            // 
            // EnableCCodeCheckBox
            // 
            this.EnableCCodeCheckBox.AutoSize = true;
            this.EnableCCodeCheckBox.Location = new System.Drawing.Point(4, 8);
            this.EnableCCodeCheckBox.Name = "EnableCCodeCheckBox";
            this.EnableCCodeCheckBox.Size = new System.Drawing.Size(99, 17);
            this.EnableCCodeCheckBox.TabIndex = 1;
            this.EnableCCodeCheckBox.Text = "Enable C code";
            this.EnableCCodeCheckBox.UseVisualStyleBackColor = true;
            this.EnableCCodeCheckBox.CheckedChanged += new System.EventHandler(this.EnableCCodeCheckBoxCheckedChangedEvent);
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.CppCodeScintilla);
            this.tabPage3.Controls.Add(this.EnableCppCodeCheckBox);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(457, 457);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "C++ Code";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // CppCodeScintilla
            // 
            this.CppCodeScintilla.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.CppCodeScintilla.AutoCMaxHeight = 9;
            this.CppCodeScintilla.Lexer = ScintillaNET.Lexer.Cpp;
            this.CppCodeScintilla.Location = new System.Drawing.Point(3, 24);
            this.CppCodeScintilla.Name = "CppCodeScintilla";
            this.CppCodeScintilla.ScrollWidth = 400;
            this.CppCodeScintilla.Size = new System.Drawing.Size(451, 430);
            this.CppCodeScintilla.TabIndex = 0;
            this.CppCodeScintilla.Text = "#include <iostream>\r\n#include <stdlib.h>\r\n#include <windows.h>\r\n\r\nint main(int ar" +
    "gc, char *argv[])\r\n{\r\n    /* Put your C++ code here */\r\n    return 0;\r\n}\r\n";
            this.CppCodeScintilla.UseTabs = true;
            // 
            // EnableCppCodeCheckBox
            // 
            this.EnableCppCodeCheckBox.AutoSize = true;
            this.EnableCppCodeCheckBox.Location = new System.Drawing.Point(4, 8);
            this.EnableCppCodeCheckBox.Name = "EnableCppCodeCheckBox";
            this.EnableCppCodeCheckBox.Size = new System.Drawing.Size(115, 17);
            this.EnableCppCodeCheckBox.TabIndex = 1;
            this.EnableCppCodeCheckBox.Text = "Enable C++ code";
            this.EnableCppCodeCheckBox.UseVisualStyleBackColor = true;
            this.EnableCppCodeCheckBox.CheckedChanged += new System.EventHandler(this.EnableCppCodeCheckBoxCheckedChangedEvent);
            // 
            // NewTemplateDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(489, 550);
            this.Controls.Add(this.CancelButton);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.CreateButton);
            this.Controls.Add(this.OptionsTab);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "NewTemplateDialog";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "New Template";
            this.Shown += new System.EventHandler(this.NewTemplateDialogShownEvent);
            this.tabPage1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TemplateIconBox)).EndInit();
            this.OptionsTab.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button CreateButton;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ImageList ImageList;
        private System.Windows.Forms.Button CancelButton;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Button TemplateLibraryButton;
        private System.Windows.Forms.Button TemplateBrowseButton;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox CategoryComboBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox DescriptionText;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TabControl OptionsTab;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox CppCompilerOptionsTextBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox CCompilerOptionsTextBox;
        private System.Windows.Forms.PictureBox TemplateIconBox;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TextBox ExtraLinkerOptionsTextBox;
        private System.Windows.Forms.Label label9;
        private ScintillaNET.Scintilla CCodeScintilla;
        private System.Windows.Forms.CheckBox EnableCCodeCheckBox;
        private ScintillaNET.Scintilla CppCodeScintilla;
        private System.Windows.Forms.CheckBox EnableCppCodeCheckBox;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox ProjectTypeComboBox;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.CheckBox IsCppCheckBox;
        private System.Windows.Forms.TextBox TemplateNameTextBox;
    }
}