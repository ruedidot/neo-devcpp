using System;
using System.Windows.Forms;

namespace DevCpp.UI.Views {
    class ViewContainerControl : UserControl {
        private TabControl _tabControl;
        private ViewControlCollection _views;
        private ImageList ImageList;
        private System.ComponentModel.IContainer components;
        private bool _collapse;
        private bool _collapsed;

        public delegate void TabCloseSelectedHandler(EventArgs e);
        public event TabCloseSelectedHandler TabCloseSelected;

        public delegate void TabSelectedHandler(EventArgs e);
        public event TabSelectedHandler TabSelected;

        public ViewContainerControl()
            : base() {
            InitializeComponent();
            _tabControl = new TabControl();
            _tabControl.Dock = DockStyle.Fill;
            Controls.Add(_tabControl);

            _views = new ViewControlCollection();
            _views.CollectionChanged += ViewsCollectionChanged;

            _tabControl.ImageList = this.ImageList;
        }

        private void TabControlSelectingEvent(object sender, TabControlCancelEventArgs e) {
            if (e.TabPageIndex == _tabControl.TabCount - 1 && _collapsed == false) // TabPage is "Close"
            {
                _tabControl.TabPages.RemoveAt(_tabControl.TabCount - 1);
                //_tabControl.TabPages[_tabControl.TabCount - 1].Hide();
                _collapsed = true;
                //this.Height = 30;
                OnTabCloseSelected();
            }
            else {

            }
        }

        public bool AllowCollapse {
            get {
                return _collapse;
            }
            set {
                _collapse = value;
            }
        }

        public bool Collapsed {
            get {
                return _collapsed;
            }
            set {
                _collapsed = value;
            }
        }

        public int TabHeight {
            get {
                return _tabControl.ItemSize.Height;
            }
        }

        private void ViewsCollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) {
            if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Add) {
                TabPage tabClose = null;
                if (_tabControl.TabCount == 0 && _collapse == true) {
                    tabClose = new TabPage("Close");
                    tabClose.ImageIndex = 0;
                    _tabControl.TabPages.Add(tabClose);
                    _tabControl.Selecting += TabControlSelectingEvent;
                }

                ViewControl vc = (ViewControl)e.NewItems[0];
                TabPage tabPage = new TabPage(vc.Name);
                if (vc.Icon != null) {
                    this.ImageList.Images.Add(vc.Name, vc.Icon);
                    int index = this.ImageList.Images.IndexOfKey(vc.Name);
                    tabPage.ImageIndex = index;
                }
                tabPage.Controls.Add(vc);

                if (_collapse == true) {
                    IntPtr i = _tabControl.Handle;
                    _tabControl.TabPages.Insert(_tabControl.TabCount - 1, tabPage);
                }
                else {
                    _tabControl.TabPages.Add(tabPage);
                }
            }
        }

        public ViewControlCollection Views {
            get {
                return _views;
            }
        }

        public void SelectView(int index) {
            TabPage page = _tabControl.TabPages[index];
            _tabControl.SelectedTab = page;
        }

        private void OnTabCloseSelected() {
            if (TabCloseSelected != null) {
                TabCloseSelected(new EventArgs());
            }
        }

        private void OnTabSelected() {
            if (TabSelected != null) {
                TabSelected(new EventArgs());
            }
        }

        private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViewContainerControl));
            this.ImageList = new System.Windows.Forms.ImageList(this.components);
            this.SuspendLayout();
            // 
            // ImageList
            // 
            this.ImageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ImageList.ImageStream")));
            this.ImageList.TransparentColor = System.Drawing.Color.Transparent;
            this.ImageList.Images.SetKeyName(0, "quit.png");
            // 
            // ViewContainerControl
            // 
            this.Name = "ViewContainerControl";
            this.Size = new System.Drawing.Size(310, 188);
            this.ResumeLayout(false);

        }
    }
}
