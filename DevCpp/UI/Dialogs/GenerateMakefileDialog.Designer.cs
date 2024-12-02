
namespace DevCpp.UI.Dialogs {
    partial class GenerateMakefileDialog {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GenerateMakefileDialog));
            this.GenerateMakefileButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.CompilerNameButton = new System.Windows.Forms.Button();
            this.CompilerNameTextBox = new System.Windows.Forms.TextBox();
            this.ParametersTextBox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.ContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.CancelButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // GenerateMakefileButton
            // 
            this.GenerateMakefileButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.GenerateMakefileButton.Image = global::DevCpp.Properties.Resources.compile;
            this.GenerateMakefileButton.Location = new System.Drawing.Point(167, 154);
            this.GenerateMakefileButton.Name = "GenerateMakefileButton";
            this.GenerateMakefileButton.Size = new System.Drawing.Size(129, 25);
            this.GenerateMakefileButton.TabIndex = 1;
            this.GenerateMakefileButton.Text = "Generate Makefile";
            this.GenerateMakefileButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.GenerateMakefileButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.GenerateMakefileButton.UseVisualStyleBackColor = true;
            this.GenerateMakefileButton.Click += new System.EventHandler(this.GenerateMakefileButtonClickEvent);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Location = new System.Drawing.Point(0, 141);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(386, 2);
            this.label1.TabIndex = 2;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.CompilerNameButton);
            this.groupBox1.Controls.Add(this.CompilerNameTextBox);
            this.groupBox1.Controls.Add(this.ParametersTextBox);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(9, 7);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(368, 123);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Makefile Options";
            // 
            // CompilerNameButton
            // 
            this.CompilerNameButton.Location = new System.Drawing.Point(213, 37);
            this.CompilerNameButton.Name = "CompilerNameButton";
            this.CompilerNameButton.Size = new System.Drawing.Size(27, 24);
            this.CompilerNameButton.TabIndex = 5;
            this.CompilerNameButton.Text = "...";
            this.CompilerNameButton.UseVisualStyleBackColor = true;
            this.CompilerNameButton.Click += new System.EventHandler(this.CompilerNameButtonClickEvent);
            // 
            // CompilerNameTextBox
            // 
            this.CompilerNameTextBox.Location = new System.Drawing.Point(14, 38);
            this.CompilerNameTextBox.Name = "CompilerNameTextBox";
            this.CompilerNameTextBox.Size = new System.Drawing.Size(193, 22);
            this.CompilerNameTextBox.TabIndex = 4;
            this.CompilerNameTextBox.TextChanged += new System.EventHandler(this.CompilerNameTextBoxTextChangedEvent);
            // 
            // ParametersTextBox
            // 
            this.ParametersTextBox.Location = new System.Drawing.Point(14, 87);
            this.ParametersTextBox.Name = "ParametersTextBox";
            this.ParametersTextBox.Size = new System.Drawing.Size(343, 22);
            this.ParametersTextBox.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(11, 71);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(269, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Extra parameters to pass to the compiler (optional):";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Compiler name:";
            // 
            // ContextMenuStrip
            // 
            this.ContextMenuStrip.Name = "ContextMenuStrip";
            this.ContextMenuStrip.ShowImageMargin = false;
            this.ContextMenuStrip.Size = new System.Drawing.Size(156, 26);
            this.ContextMenuStrip.Tag = "cc";
            // 
            // CancelButton
            // 
            this.CancelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.CancelButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.Cancel;
            this.CancelButton.Image = ((System.Drawing.Image)(resources.GetObject("CancelButton.Image")));
            this.CancelButton.Location = new System.Drawing.Point(302, 154);
            this.CancelButton.Name = "CancelButton";
            this.CancelButton.Size = new System.Drawing.Size(75, 25);
            this.CancelButton.TabIndex = 0;
            this.CancelButton.Text = "&Cancel";
            this.CancelButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.CancelButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.CancelButton.UseVisualStyleBackColor = true;
            this.CancelButton.Click += new System.EventHandler(this.CloseButtonClickEvent);
            // 
            // GenerateMakefileDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(385, 189);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.GenerateMakefileButton);
            this.Controls.Add(this.CancelButton);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GenerateMakefileDialog";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Generate Makefile";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.Generic.ButtonEx CancelButton;
        private System.Windows.Forms.Button GenerateMakefileButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox ParametersTextBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button CompilerNameButton;
        private System.Windows.Forms.TextBox CompilerNameTextBox;
        private System.Windows.Forms.ContextMenuStrip ContextMenuStrip;
    }
}