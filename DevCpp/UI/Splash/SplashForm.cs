using DevCpp.Utils;
using System.Windows.Forms;

namespace DevCpp.UI.Splash {
    public partial class SplashForm : Form {
        private delegate void UpdateStatusStrip(string message);
        private UpdateStatusStrip uss;

        public SplashForm() {
            InitializeComponent();
            StatusStrip.Items[0].Text = Constants.ApplicationName;
            uss = InvokeUpdateStatusStrip;
        }

        private void InvokeUpdateStatusStrip(string message) {
            if (Handle == null) {
                return;
            }
            StatusStrip.Items[0].Text = Constants.ApplicationName + ": " + message;
        }

        public void UpdateProgress(string message) {
            Invoke(uss, message);
        }
    }
}
