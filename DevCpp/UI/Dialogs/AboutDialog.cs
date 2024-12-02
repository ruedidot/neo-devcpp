using DevCpp.UI.Dialogs.Generics;
using DevCpp.UI.Forms;
using DevCpp.Utils;
using DevCpp.Release;
using System;
using System.Windows.Forms;
using System.Text;
using static DevCpp.Release.BuildConfig;

namespace DevCpp.UI.Dialogs {
    public partial class AboutDialog : Form {
        private System.Threading.Timer mTimer;
        private int mIndex;

        public AboutDialog() {
            InitializeComponent();
            BuildVersionLabel.Text = BuildConfig.Version.VersionAsString() + " (" + BuildConfig.BuildMode + ")";
            CompilerLabel.Text = string.Format("{0} ({1}) | {2}", BuildConfig.Compiler.Name, BuildConfig.Compiler.Platform, string.Join(", ", BuildConfig.Compiler.Components));
        }

        private void AuthorsButtonClickEvent(object sender, EventArgs e) {
            string message = "Authors\r\n\r\n" +
                  "Original Dev-C++ Delphi\u2122 version:\r\n\r\n" +
                  "- Development: Colin Laplace, Mike Berg, Hongli Lai, Yiannis Mandravellos\r\n" +
                  "- Contributors: Peter Schraut, Marek Januszewski, Anonymous\r\n" +
                  "- MinGW compiler system: Mumit Khan, J.J. Var Der Heidjen, Colin Hendrix and GNU developers\r\n" +
                  "- Splash screen and association icons: Matthijs Crielaard\r\n" +
                  "- New Look theme: Gerard Caulfield\r\n" +
                  "- Gnome icons: Gnome designers\r\n" +
                  "- Blue theme: Thomas Thron\r\n" +
                  "- Post-4.9.9.2 development: Johan Mes\r\n\r\n" +
                  "Ported Neo Dev-C++ C# version:\r\n\r\n" +
                  "- Development: Rue Didot";

            MessageBox.Show(message, Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void OKButtonClickEvent(object sender, EventArgs e) {
            DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void CheckUpdatesButtonClickEvent(object sender, EventArgs e) {
            MessageBoxEx.Show("This feature is not implemented yet.", BuildConfig.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
        }

        private void IconPictureBox_MouseDown(object sender, MouseEventArgs e) {
            DoDragDrop(IconPictureBox.Image, DragDropEffects.Move);
        }

        private void AuthorsButton_DragEnter(object sender, DragEventArgs e) {
            if (e.Data.GetDataPresent(DataFormats.Bitmap)) {
                e.Effect = DragDropEffects.Move;
            }
        }

        private void AuthorsButton_DragDrop(object sender, DragEventArgs e) {
            AuthorsButton.MouseUp += (s, ev) => {
                if (ev.Button == MouseButtons.Right) {
                    EasterEggContextMenuStrip.Show(Cursor.Position.X, Cursor.Position.Y);
                }
            };
            AuthorsButton.Image = imageList1.Images[0];
            EasterEggToolTip.SetToolTip(AuthorsButton, "You have nearly found the egg, do you know what a popup menu is?");
        }

        private void EasterEggContextMenuStripClickEvent(object sender, EventArgs e) {
            DialogResult result = MessageBoxEx.Show("Hi, I'm the Egg. Is it easter yet?", "Hi!", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (result == DialogResult.Yes) {
                MessageBoxEx.Show("And the colors shall set you free!", Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Information);
                mIndex = 0;
                mTimer = new System.Threading.Timer(ChangeIcon, null, 0, 2000);
            }
            else {
                MessageBoxEx.Show("Bad answer ;-)", Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ChangeIcon(object state) {
            if (mIndex == EasterEggImageList.Images.Count) {
                mIndex = 0;
            }
            IconPictureBox.Image = EasterEggImageList.Images[mIndex];
            mIndex++;
        }

        private void AboutDialogFormClosedEvent(object sender, FormClosedEventArgs e) {
            mTimer?.Dispose();
        }

        private void LibrariesButtonClickEvent(object sender, EventArgs e) {
            StringBuilder sb = new StringBuilder();
            foreach (Library library in BuildConfig.Libraries) {
                sb.AppendLine(string.Format("{0} ({1})", library.Name, library.Version));
            }
            string message = "Third-party libraries:\r\n\r\n" + sb.ToString();
            MessageBox.Show(message, Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DonationLinkLabelLinkClickedEvent(object sender, LinkLabelLinkClickedEventArgs e) {
            System.Diagnostics.Process.Start(DonationLinkLabel.Text);
        }

        private void SiteLinkLabelLinkClickedEvent(object sender, LinkLabelLinkClickedEventArgs e) {
            System.Diagnostics.Process.Start(SiteLinkLabel.Text);
        }

        private void ProjectLinkLabelLinkClickedEvent(object sender, LinkLabelLinkClickedEventArgs e) {
            System.Diagnostics.Process.Start(ProjectLinkLabel.Text);
        }
    }
}
