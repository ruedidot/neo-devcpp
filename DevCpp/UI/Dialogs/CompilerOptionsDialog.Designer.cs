namespace DevCpp.UI.Dialogs
{
    partial class CompilerOptionsDialog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CompilerOptionsDialog));
            this.OptionsTabControl = new System.Windows.Forms.TabControl();
            this.CompilerPage = new System.Windows.Forms.TabPage();
            this.label9 = new System.Windows.Forms.Label();
            this.AdditionalIncludesTextBox = new System.Windows.Forms.TextBox();
            this.LinkerArgumentsCheckBox = new System.Windows.Forms.CheckBox();
            this.label8 = new System.Windows.Forms.Label();
            this.LibrariesTextBox = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.CppIncludesTextBox = new System.Windows.Forms.TextBox();
            this.CIncludesTextBox = new System.Windows.Forms.TextBox();
            this.BinariesTextBox = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.CompilerArgumentsTextBox = new System.Windows.Forms.TextBox();
            this.CompilerArgumentsCheckBox = new System.Windows.Forms.CheckBox();
            this.LinkerArgumentsTextBox = new System.Windows.Forms.TextBox();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.NoStandardIncludesCheckBox = new System.Windows.Forms.CheckBox();
            this.NoGNUKeywordsCheckBox = new System.Windows.Forms.CheckBox();
            this.NoAccessControlCheckBox = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.NoAsmCheckBox = new System.Windows.Forms.CheckBox();
            this.TraditionalCheckBox = new System.Windows.Forms.CheckBox();
            this.AnsiCheckBox = new System.Windows.Forms.CheckBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.MaxOptimizationLevelCheckBox = new System.Windows.Forms.CheckBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.VerboseAsmCheckBox = new System.Windows.Forms.CheckBox();
            this.EnableExceptionHandlingCheckBox = new System.Windows.Forms.CheckBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.StripExecutableCheckBox = new System.Windows.Forms.CheckBox();
            this.LinkObjetiveCCheckBox = new System.Windows.Forms.CheckBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.CreateGUIApplicationCheckBox = new System.Windows.Forms.CheckBox();
            this.NoStandardLibrariesCheckBox = new System.Windows.Forms.CheckBox();
            this.GenerateDebuggingCheckBox = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ResetButton = new System.Windows.Forms.Button();
            this.CancelButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.OKButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.HelpButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.OptionsTabControl.SuspendLayout();
            this.CompilerPage.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // OptionsTabControl
            // 
            this.OptionsTabControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.OptionsTabControl.Controls.Add(this.CompilerPage);
            this.OptionsTabControl.Controls.Add(this.tabPage1);
            this.OptionsTabControl.Controls.Add(this.tabPage2);
            this.OptionsTabControl.Controls.Add(this.tabPage3);
            this.OptionsTabControl.Location = new System.Drawing.Point(12, 12);
            this.OptionsTabControl.Name = "OptionsTabControl";
            this.OptionsTabControl.SelectedIndex = 0;
            this.OptionsTabControl.Size = new System.Drawing.Size(439, 362);
            this.OptionsTabControl.TabIndex = 0;
            // 
            // CompilerPage
            // 
            this.CompilerPage.Controls.Add(this.label9);
            this.CompilerPage.Controls.Add(this.AdditionalIncludesTextBox);
            this.CompilerPage.Controls.Add(this.LinkerArgumentsCheckBox);
            this.CompilerPage.Controls.Add(this.label8);
            this.CompilerPage.Controls.Add(this.LibrariesTextBox);
            this.CompilerPage.Controls.Add(this.label7);
            this.CompilerPage.Controls.Add(this.CppIncludesTextBox);
            this.CompilerPage.Controls.Add(this.CIncludesTextBox);
            this.CompilerPage.Controls.Add(this.BinariesTextBox);
            this.CompilerPage.Controls.Add(this.label6);
            this.CompilerPage.Controls.Add(this.label5);
            this.CompilerPage.Controls.Add(this.label2);
            this.CompilerPage.Controls.Add(this.CompilerArgumentsTextBox);
            this.CompilerPage.Controls.Add(this.CompilerArgumentsCheckBox);
            this.CompilerPage.Controls.Add(this.LinkerArgumentsTextBox);
            this.CompilerPage.Location = new System.Drawing.Point(4, 22);
            this.CompilerPage.Name = "CompilerPage";
            this.CompilerPage.Padding = new System.Windows.Forms.Padding(3);
            this.CompilerPage.Size = new System.Drawing.Size(431, 336);
            this.CompilerPage.TabIndex = 0;
            this.CompilerPage.Text = "Directories";
            this.CompilerPage.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(8, 283);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(204, 13);
            this.label9.TabIndex = 19;
            this.label9.Text = "Additional directories for include files:";
            // 
            // AdditionalIncludesTextBox
            // 
            this.AdditionalIncludesTextBox.Location = new System.Drawing.Point(11, 299);
            this.AdditionalIncludesTextBox.Name = "AdditionalIncludesTextBox";
            this.AdditionalIncludesTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.AdditionalIncludesTextBox.Size = new System.Drawing.Size(407, 22);
            this.AdditionalIncludesTextBox.TabIndex = 18;
            // 
            // LinkerArgumentsCheckBox
            // 
            this.LinkerArgumentsCheckBox.AutoSize = true;
            this.LinkerArgumentsCheckBox.Location = new System.Drawing.Point(11, 69);
            this.LinkerArgumentsCheckBox.Name = "LinkerArgumentsCheckBox";
            this.LinkerArgumentsCheckBox.Size = new System.Drawing.Size(302, 17);
            this.LinkerArgumentsCheckBox.TabIndex = 17;
            this.LinkerArgumentsCheckBox.Text = "Add the following commands when calling the linker:";
            this.LinkerArgumentsCheckBox.UseVisualStyleBackColor = true;
            this.LinkerArgumentsCheckBox.CheckedChanged += new System.EventHandler(this.LinkerArgumentsCheckBoxCheckedChangedEvent);
            // 
            // label8
            // 
            this.label8.Location = new System.Drawing.Point(8, 125);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(410, 37);
            this.label8.TabIndex = 16;
            this.label8.Text = "You can change the directory paths of your GCC compiler system. You can add multi" +
    "ple directories by separating them with a semi-colon (;)";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LibrariesTextBox
            // 
            this.LibrariesTextBox.Location = new System.Drawing.Point(115, 251);
            this.LibrariesTextBox.Name = "LibrariesTextBox";
            this.LibrariesTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.LibrariesTextBox.Size = new System.Drawing.Size(303, 22);
            this.LibrariesTextBox.TabIndex = 15;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(8, 254);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(101, 13);
            this.label7.TabIndex = 14;
            this.label7.Text = "Libraries directory:";
            // 
            // CppIncludesTextBox
            // 
            this.CppIncludesTextBox.Location = new System.Drawing.Point(115, 223);
            this.CppIncludesTextBox.Name = "CppIncludesTextBox";
            this.CppIncludesTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.CppIncludesTextBox.Size = new System.Drawing.Size(303, 22);
            this.CppIncludesTextBox.TabIndex = 13;
            // 
            // CIncludesTextBox
            // 
            this.CIncludesTextBox.Location = new System.Drawing.Point(115, 195);
            this.CIncludesTextBox.Name = "CIncludesTextBox";
            this.CIncludesTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.CIncludesTextBox.Size = new System.Drawing.Size(303, 22);
            this.CIncludesTextBox.TabIndex = 12;
            // 
            // BinariesTextBox
            // 
            this.BinariesTextBox.Location = new System.Drawing.Point(115, 167);
            this.BinariesTextBox.Name = "BinariesTextBox";
            this.BinariesTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.BinariesTextBox.Size = new System.Drawing.Size(303, 22);
            this.BinariesTextBox.TabIndex = 11;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(8, 226);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(98, 13);
            this.label6.TabIndex = 10;
            this.label6.Text = "C++ include files:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(8, 198);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(82, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "C include files:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 170);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "Bin directory:";
            // 
            // CompilerArgumentsTextBox
            // 
            this.CompilerArgumentsTextBox.Location = new System.Drawing.Point(11, 39);
            this.CompilerArgumentsTextBox.Name = "CompilerArgumentsTextBox";
            this.CompilerArgumentsTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.CompilerArgumentsTextBox.Size = new System.Drawing.Size(407, 22);
            this.CompilerArgumentsTextBox.TabIndex = 7;
            // 
            // CompilerArgumentsCheckBox
            // 
            this.CompilerArgumentsCheckBox.AutoSize = true;
            this.CompilerArgumentsCheckBox.Location = new System.Drawing.Point(11, 16);
            this.CompilerArgumentsCheckBox.Name = "CompilerArgumentsCheckBox";
            this.CompilerArgumentsCheckBox.Size = new System.Drawing.Size(317, 17);
            this.CompilerArgumentsCheckBox.TabIndex = 6;
            this.CompilerArgumentsCheckBox.Text = "Add the following commands when calling the compiler:";
            this.CompilerArgumentsCheckBox.UseVisualStyleBackColor = true;
            this.CompilerArgumentsCheckBox.CheckedChanged += new System.EventHandler(this.CompilerArgumentsCheckBoxCheckedChangedEvent);
            // 
            // LinkerArgumentsTextBox
            // 
            this.LinkerArgumentsTextBox.Location = new System.Drawing.Point(11, 92);
            this.LinkerArgumentsTextBox.Name = "LinkerArgumentsTextBox";
            this.LinkerArgumentsTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.LinkerArgumentsTextBox.Size = new System.Drawing.Size(407, 22);
            this.LinkerArgumentsTextBox.TabIndex = 2;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.groupBox2);
            this.tabPage1.Controls.Add(this.groupBox1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(431, 336);
            this.tabPage1.TabIndex = 2;
            this.tabPage1.Text = "C/C++ Compiler";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.NoStandardIncludesCheckBox);
            this.groupBox2.Controls.Add(this.NoGNUKeywordsCheckBox);
            this.groupBox2.Controls.Add(this.NoAccessControlCheckBox);
            this.groupBox2.Location = new System.Drawing.Point(8, 112);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(414, 100);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "C++ Compiler";
            // 
            // NoStandardIncludesCheckBox
            // 
            this.NoStandardIncludesCheckBox.AutoSize = true;
            this.NoStandardIncludesCheckBox.Location = new System.Drawing.Point(10, 47);
            this.NoStandardIncludesCheckBox.Name = "NoStandardIncludesCheckBox";
            this.NoStandardIncludesCheckBox.Size = new System.Drawing.Size(392, 17);
            this.NoStandardIncludesCheckBox.TabIndex = 3;
            this.NoStandardIncludesCheckBox.Text = "Do not search for header files in the standard directories (-nostdinc++)";
            this.NoStandardIncludesCheckBox.UseVisualStyleBackColor = true;
            // 
            // NoGNUKeywordsCheckBox
            // 
            this.NoGNUKeywordsCheckBox.AutoSize = true;
            this.NoGNUKeywordsCheckBox.Location = new System.Drawing.Point(10, 70);
            this.NoGNUKeywordsCheckBox.Name = "NoGNUKeywordsCheckBox";
            this.NoGNUKeywordsCheckBox.Size = new System.Drawing.Size(346, 17);
            this.NoGNUKeywordsCheckBox.TabIndex = 2;
            this.NoGNUKeywordsCheckBox.Text = "Do not recognise GNU defined keywords (-fno-gnu-keywords)";
            this.NoGNUKeywordsCheckBox.UseVisualStyleBackColor = true;
            // 
            // NoAccessControlCheckBox
            // 
            this.NoAccessControlCheckBox.AutoSize = true;
            this.NoAccessControlCheckBox.Location = new System.Drawing.Point(10, 24);
            this.NoAccessControlCheckBox.Name = "NoAccessControlCheckBox";
            this.NoAccessControlCheckBox.Size = new System.Drawing.Size(275, 17);
            this.NoAccessControlCheckBox.TabIndex = 0;
            this.NoAccessControlCheckBox.Text = "Turn off all access checking (-fno-access-control)";
            this.NoAccessControlCheckBox.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.NoAsmCheckBox);
            this.groupBox1.Controls.Add(this.TraditionalCheckBox);
            this.groupBox1.Controls.Add(this.AnsiCheckBox);
            this.groupBox1.Location = new System.Drawing.Point(8, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(414, 100);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "C Compiler";
            // 
            // NoAsmCheckBox
            // 
            this.NoAsmCheckBox.AutoSize = true;
            this.NoAsmCheckBox.Location = new System.Drawing.Point(10, 70);
            this.NoAsmCheckBox.Name = "NoAsmCheckBox";
            this.NoAsmCheckBox.Size = new System.Drawing.Size(342, 17);
            this.NoAsmCheckBox.TabIndex = 2;
            this.NoAsmCheckBox.Text = "Do not recognize asm, inline, or typeof as keyword (-fno-asm)";
            this.NoAsmCheckBox.UseVisualStyleBackColor = true;
            // 
            // TraditionalCheckBox
            // 
            this.TraditionalCheckBox.AutoSize = true;
            this.TraditionalCheckBox.Location = new System.Drawing.Point(10, 47);
            this.TraditionalCheckBox.Name = "TraditionalCheckBox";
            this.TraditionalCheckBox.Size = new System.Drawing.Size(284, 17);
            this.TraditionalCheckBox.TabIndex = 1;
            this.TraditionalCheckBox.Text = "Enable traditional preprocessing (-traditional-cpp)";
            this.TraditionalCheckBox.UseVisualStyleBackColor = true;
            // 
            // AnsiCheckBox
            // 
            this.AnsiCheckBox.AutoSize = true;
            this.AnsiCheckBox.Location = new System.Drawing.Point(10, 24);
            this.AnsiCheckBox.Name = "AnsiCheckBox";
            this.AnsiCheckBox.Size = new System.Drawing.Size(179, 17);
            this.AnsiCheckBox.TabIndex = 0;
            this.AnsiCheckBox.Text = "Compile just for ANSI C (-ansi)";
            this.AnsiCheckBox.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.groupBox4);
            this.tabPage2.Controls.Add(this.groupBox3);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(431, 336);
            this.tabPage2.TabIndex = 3;
            this.tabPage2.Text = "Code Generation";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.MaxOptimizationLevelCheckBox);
            this.groupBox4.Location = new System.Drawing.Point(8, 88);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(414, 53);
            this.groupBox4.TabIndex = 1;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Optimization";
            // 
            // MaxOptimizationLevelCheckBox
            // 
            this.MaxOptimizationLevelCheckBox.AutoSize = true;
            this.MaxOptimizationLevelCheckBox.Location = new System.Drawing.Point(10, 24);
            this.MaxOptimizationLevelCheckBox.Name = "MaxOptimizationLevelCheckBox";
            this.MaxOptimizationLevelCheckBox.Size = new System.Drawing.Size(164, 17);
            this.MaxOptimizationLevelCheckBox.TabIndex = 1;
            this.MaxOptimizationLevelCheckBox.Text = "Set optimisation level (-O3)";
            this.MaxOptimizationLevelCheckBox.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.VerboseAsmCheckBox);
            this.groupBox3.Controls.Add(this.EnableExceptionHandlingCheckBox);
            this.groupBox3.Location = new System.Drawing.Point(8, 6);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(414, 76);
            this.groupBox3.TabIndex = 0;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Code Generation";
            // 
            // VerboseAsmCheckBox
            // 
            this.VerboseAsmCheckBox.AutoSize = true;
            this.VerboseAsmCheckBox.Location = new System.Drawing.Point(10, 47);
            this.VerboseAsmCheckBox.Name = "VerboseAsmCheckBox";
            this.VerboseAsmCheckBox.Size = new System.Drawing.Size(325, 17);
            this.VerboseAsmCheckBox.TabIndex = 2;
            this.VerboseAsmCheckBox.Text = "Put comments in generated assembly code (-fverbose-asm)";
            this.VerboseAsmCheckBox.UseVisualStyleBackColor = true;
            // 
            // EnableExceptionHandlingCheckBox
            // 
            this.EnableExceptionHandlingCheckBox.AutoSize = true;
            this.EnableExceptionHandlingCheckBox.Location = new System.Drawing.Point(10, 24);
            this.EnableExceptionHandlingCheckBox.Name = "EnableExceptionHandlingCheckBox";
            this.EnableExceptionHandlingCheckBox.Size = new System.Drawing.Size(231, 17);
            this.EnableExceptionHandlingCheckBox.TabIndex = 0;
            this.EnableExceptionHandlingCheckBox.Text = "Enable exception handling (-fexception)";
            this.EnableExceptionHandlingCheckBox.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.StripExecutableCheckBox);
            this.tabPage3.Controls.Add(this.LinkObjetiveCCheckBox);
            this.tabPage3.Controls.Add(this.panel1);
            this.tabPage3.Controls.Add(this.label3);
            this.tabPage3.Controls.Add(this.CreateGUIApplicationCheckBox);
            this.tabPage3.Controls.Add(this.NoStandardLibrariesCheckBox);
            this.tabPage3.Controls.Add(this.GenerateDebuggingCheckBox);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(431, 336);
            this.tabPage3.TabIndex = 4;
            this.tabPage3.Text = "Linker";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // StripExecutableCheckBox
            // 
            this.StripExecutableCheckBox.AutoSize = true;
            this.StripExecutableCheckBox.Location = new System.Drawing.Point(15, 108);
            this.StripExecutableCheckBox.Name = "StripExecutableCheckBox";
            this.StripExecutableCheckBox.Size = new System.Drawing.Size(126, 17);
            this.StripExecutableCheckBox.TabIndex = 7;
            this.StripExecutableCheckBox.Text = "Strip executable (-s)";
            this.StripExecutableCheckBox.UseVisualStyleBackColor = true;
            // 
            // LinkObjetiveCCheckBox
            // 
            this.LinkObjetiveCCheckBox.AutoSize = true;
            this.LinkObjetiveCCheckBox.Location = new System.Drawing.Point(15, 16);
            this.LinkObjetiveCCheckBox.Name = "LinkObjetiveCCheckBox";
            this.LinkObjetiveCCheckBox.Size = new System.Drawing.Size(236, 17);
            this.LinkObjetiveCCheckBox.TabIndex = 6;
            this.LinkObjetiveCCheckBox.Text = "Link an Objective C/C++ program (-lobjc)";
            this.LinkObjetiveCCheckBox.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Info;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label4);
            this.panel1.Location = new System.Drawing.Point(15, 163);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(258, 72);
            this.panel1.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label4.Location = new System.Drawing.Point(8, 3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(239, 59);
            this.label4.TabIndex = 4;
            this.label4.Text = "If you want the compiler to generate debug information in your executable (to be " +
    "able to DEBUG it), check \"Generate debugging information\"";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Blue;
            this.label3.Location = new System.Drawing.Point(12, 147);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(36, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Hint !";
            // 
            // CreateGUIApplicationCheckBox
            // 
            this.CreateGUIApplicationCheckBox.AutoSize = true;
            this.CreateGUIApplicationCheckBox.Location = new System.Drawing.Point(15, 85);
            this.CreateGUIApplicationCheckBox.Name = "CreateGUIApplicationCheckBox";
            this.CreateGUIApplicationCheckBox.Size = new System.Drawing.Size(211, 17);
            this.CreateGUIApplicationCheckBox.TabIndex = 2;
            this.CreateGUIApplicationCheckBox.Text = "Create GUI application (-mwindows)";
            this.CreateGUIApplicationCheckBox.UseVisualStyleBackColor = true;
            // 
            // NoStandardLibrariesCheckBox
            // 
            this.NoStandardLibrariesCheckBox.AutoSize = true;
            this.NoStandardLibrariesCheckBox.Location = new System.Drawing.Point(15, 62);
            this.NoStandardLibrariesCheckBox.Name = "NoStandardLibrariesCheckBox";
            this.NoStandardLibrariesCheckBox.Size = new System.Drawing.Size(269, 17);
            this.NoStandardLibrariesCheckBox.TabIndex = 1;
            this.NoStandardLibrariesCheckBox.Text = "Do not use standard system libraries (-nostdlib)";
            this.NoStandardLibrariesCheckBox.UseVisualStyleBackColor = true;
            // 
            // GenerateDebuggingCheckBox
            // 
            this.GenerateDebuggingCheckBox.AutoSize = true;
            this.GenerateDebuggingCheckBox.Location = new System.Drawing.Point(15, 39);
            this.GenerateDebuggingCheckBox.Name = "GenerateDebuggingCheckBox";
            this.GenerateDebuggingCheckBox.Size = new System.Drawing.Size(224, 17);
            this.GenerateDebuggingCheckBox.TabIndex = 0;
            this.GenerateDebuggingCheckBox.Text = "Generate debugging information (-g3)";
            this.GenerateDebuggingCheckBox.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Location = new System.Drawing.Point(0, 388);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(464, 1);
            this.label1.TabIndex = 4;
            // 
            // ResetButton
            // 
            this.ResetButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.ResetButton.Image = global::DevCpp.Properties.Resources.leftarrow;
            this.ResetButton.Location = new System.Drawing.Point(12, 401);
            this.ResetButton.Name = "ResetButton";
            this.ResetButton.Size = new System.Drawing.Size(75, 23);
            this.ResetButton.TabIndex = 6;
            this.ResetButton.Text = "&Default";
            this.ResetButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ResetButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ResetButton.UseVisualStyleBackColor = true;
            this.ResetButton.Click += new System.EventHandler(this.ResetButtonClickEvent);
            // 
            // CancelButton
            // 
            this.CancelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.CancelButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.Cancel;
            this.CancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CancelButton.Image = ((System.Drawing.Image)(resources.GetObject("CancelButton.Image")));
            this.CancelButton.Location = new System.Drawing.Point(295, 401);
            this.CancelButton.Name = "CancelButton";
            this.CancelButton.Size = new System.Drawing.Size(75, 23);
            this.CancelButton.TabIndex = 5;
            this.CancelButton.Text = "&Cancel";
            this.CancelButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.CancelButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.CancelButton.UseVisualStyleBackColor = true;
            this.CancelButton.Click += new System.EventHandler(this.CancelButtonClickEvent);
            // 
            // OKButton
            // 
            this.OKButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.OKButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.OK;
            this.OKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.OKButton.Image = ((System.Drawing.Image)(resources.GetObject("OKButton.Image")));
            this.OKButton.Location = new System.Drawing.Point(214, 401);
            this.OKButton.Name = "OKButton";
            this.OKButton.Size = new System.Drawing.Size(75, 23);
            this.OKButton.TabIndex = 3;
            this.OKButton.Text = "&OK";
            this.OKButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.OKButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.OKButton.UseVisualStyleBackColor = true;
            this.OKButton.Click += new System.EventHandler(this.OKButtonClickEvent);
            // 
            // HelpButton
            // 
            this.HelpButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.HelpButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.Help;
            this.HelpButton.Image = ((System.Drawing.Image)(resources.GetObject("HelpButton.Image")));
            this.HelpButton.Location = new System.Drawing.Point(376, 401);
            this.HelpButton.Name = "HelpButton";
            this.HelpButton.Size = new System.Drawing.Size(75, 23);
            this.HelpButton.TabIndex = 1;
            this.HelpButton.Text = "&Help";
            this.HelpButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.HelpButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.HelpButton.UseVisualStyleBackColor = true;
            // 
            // CompilerOptionsDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(463, 436);
            this.Controls.Add(this.ResetButton);
            this.Controls.Add(this.CancelButton);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.OKButton);
            this.Controls.Add(this.HelpButton);
            this.Controls.Add(this.OptionsTabControl);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CompilerOptionsDialog";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Compiler Options";
            this.OptionsTabControl.ResumeLayout(false);
            this.CompilerPage.ResumeLayout(false);
            this.CompilerPage.PerformLayout();
            this.tabPage1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl OptionsTabControl;
        private System.Windows.Forms.TabPage CompilerPage;
        private DevCpp.UI.Controls.Generic.ButtonEx HelpButton;
        private DevCpp.UI.Controls.Generic.ButtonEx OKButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox LinkerArgumentsTextBox;
        private DevCpp.UI.Controls.Generic.ButtonEx CancelButton;
        private System.Windows.Forms.TextBox CompilerArgumentsTextBox;
        private System.Windows.Forms.CheckBox CompilerArgumentsCheckBox;
        private System.Windows.Forms.Button ResetButton;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox NoGNUKeywordsCheckBox;
        private System.Windows.Forms.CheckBox NoAccessControlCheckBox;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox NoAsmCheckBox;
        private System.Windows.Forms.CheckBox TraditionalCheckBox;
        private System.Windows.Forms.CheckBox AnsiCheckBox;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.CheckBox MaxOptimizationLevelCheckBox;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.CheckBox VerboseAsmCheckBox;
        private System.Windows.Forms.CheckBox EnableExceptionHandlingCheckBox;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.CheckBox CreateGUIApplicationCheckBox;
        private System.Windows.Forms.CheckBox NoStandardLibrariesCheckBox;
        private System.Windows.Forms.CheckBox GenerateDebuggingCheckBox;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox LibrariesTextBox;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox CppIncludesTextBox;
        private System.Windows.Forms.TextBox CIncludesTextBox;
        private System.Windows.Forms.TextBox BinariesTextBox;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox AdditionalIncludesTextBox;
        private System.Windows.Forms.CheckBox LinkerArgumentsCheckBox;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.CheckBox LinkObjetiveCCheckBox;
        private System.Windows.Forms.CheckBox StripExecutableCheckBox;
        private System.Windows.Forms.CheckBox NoStandardIncludesCheckBox;
    }
}