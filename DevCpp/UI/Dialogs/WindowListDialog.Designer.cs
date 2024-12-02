namespace DevCpp.UI.Dialogs
{
    partial class WindowListDialog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WindowListDialog));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.OKButton = new DevCpp.UI.Controls.Generic.ButtonEx();
            this.UnitListView = new System.Windows.Forms.ListView();
            this.FilenameColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.PathColumnHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SuspendLayout();
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label2.Name = "label2";
            // 
            // OKButton
            // 
            resources.ApplyResources(this.OKButton, "OKButton");
            this.OKButton.DelphiStyle = DevCpp.UI.Controls.Generic.ButtonEx.StyledButtonExEnum.OK;
            this.OKButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.OKButton.Name = "OKButton";
            this.OKButton.Click += new System.EventHandler(this.OKButtonClickEvent);
            // 
            // UnitListView
            // 
            resources.ApplyResources(this.UnitListView, "UnitListView");
            this.UnitListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.FilenameColumnHeader,
            this.PathColumnHeader});
            this.UnitListView.FullRowSelect = true;
            this.UnitListView.HideSelection = false;
            this.UnitListView.MultiSelect = false;
            this.UnitListView.Name = "UnitListView";
            this.UnitListView.UseCompatibleStateImageBehavior = false;
            this.UnitListView.View = System.Windows.Forms.View.Details;
            this.UnitListView.SizeChanged += new System.EventHandler(this.UnitListViewSizeChangedEvent);
            this.UnitListView.DoubleClick += new System.EventHandler(this.UnitListBoxDoubleClickEvent);
            // 
            // FilenameColumnHeader
            // 
            resources.ApplyResources(this.FilenameColumnHeader, "FilenameColumnHeader");
            // 
            // PathColumnHeader
            // 
            resources.ApplyResources(this.PathColumnHeader, "PathColumnHeader");
            // 
            // WindowListDialog
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.OKButton;
            this.Controls.Add(this.UnitListView);
            this.Controls.Add(this.OKButton);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "WindowListDialog";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private DevCpp.UI.Controls.Generic.ButtonEx OKButton;
        private System.Windows.Forms.ListView UnitListView;
        private System.Windows.Forms.ColumnHeader FilenameColumnHeader;
        private System.Windows.Forms.ColumnHeader PathColumnHeader;
    }
}