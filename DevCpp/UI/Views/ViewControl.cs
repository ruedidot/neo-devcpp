using System.Drawing;
using System.Windows.Forms;

namespace DevCpp.UI.Views {
    public class ViewControl : UserControl {
        
        public virtual object SelectedItem {
            get; set;
        }
        private Image _image;

        private void InitializeComponent() {
            this.SuspendLayout();
            // 
            // ViewControl
            // 
            this.AutoSize = true;
            this.DoubleBuffered = true;
            this.Name = "ViewControl";
            this.Size = new System.Drawing.Size(620, 170);
            this.ResumeLayout(false);

        }

        internal Image Icon {
            get {
                return _image;
            }
            set {
                _image = value;
            }
        }
    }
}
