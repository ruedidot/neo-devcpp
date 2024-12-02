using DevCpp.Release;
using DevCpp.UI.Dialogs.Generics;
using DevCpp.Utils;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Net;
using System.Runtime.Serialization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DevCpp.UI.Forms {
    public partial class WebUpdateForm : Form {

        [DataContract()]
        private class Update {

            [DataMember()]
            public string Version {
                get; set;
            }

            [DataMember()]
            public string Description{
                get; set;
            }

            [DataMember()]
            public string Platform {
                get; set;
            }

            [DataMember()]
            public string Channel {
                get; set;
            }

            [DataMember()]
            public string Build {
                get; set;
            }
        }

        private CancellationTokenSource tokenSource = new CancellationTokenSource();
        private CancellationToken token;

        public WebUpdateForm() {
            InitializeComponent();
        }

        private void CloseButtonClickEvent(object sender, EventArgs e) {
            DialogResult = DialogResult.OK;
        }

        private void EnableControls(bool enable) {
            CloseButton.Enabled = enable;
            NewVersionProgressBar.Style = enable ? ProgressBarStyle.Blocks : ProgressBarStyle.Marquee;
            CancelButton.Enabled = !enable;
            CloseButton.Enabled = enable;
        }

        private Update DoConnection(object obj, IProgress<string> progress) {
            Update update = null;
            string server = (string)obj;
            progress.Report("Connecting...");

            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            WebRequest request = WebRequest.Create(server);

            ((HttpWebRequest)request).ServerCertificateValidationCallback = delegate {
                return true;
            };

            try {
                WebResponse response = request.GetResponse();
                progress.Report("Connected.");
                Console.WriteLine("response=" + ((HttpWebResponse)response).StatusDescription);
                Stream stream = response.GetResponseStream();
                StreamReader reader = new StreamReader(stream);
                progress.Report("Checking...");
                string output = reader.ReadToEnd();
                Console.WriteLine("output=" + output);
                progress.Report("Done.");

                update = JsonConvert.DeserializeObject<Update>(output);
                reader.Close();
                response.Close();
            }
            catch (WebException we) {
                if (token.IsCancellationRequested) {
                    token.ThrowIfCancellationRequested();
                }
                throw we;
            }
            catch (Exception e) {
                update = null;
            }
            return update;
        }

        private async void WebUpdateFormShownEvent(object sender, EventArgs e) {
            EnableControls(false);
            token = tokenSource.Token;

#if DEBUG
            string server = "https://localhost:443/support/getupdates";
#else
            string server = null; //BuildConfig.UpdatesUrl;
#endif
            var progress = new Progress<string>(s => StatusLabel.Text = string.Format("{0}", s));

            await Task<Update>.Run(() => {
                return DoConnection(server, progress);
            }, token).ContinueWith((Task<Update> task) => {
                if (task.Status == TaskStatus.Canceled) {
                    EnableControls(true);
                    StatusLabel.Text = "Cancelled/Aborted";
                    MessageBoxEx.Show("Operation cancelled.", Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (task.IsFaulted) {
                    EnableControls(true);
                    StatusLabel.Text = "Error/Exception";
                    MessageBoxEx.Show("Could not connect to the update server.", Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (task.IsCompleted) {
                    Update update = task.Result;
                    if (update != null) {
                        string[] tokens = update.Version.Split(new string[] { "." }, StringSplitOptions.RemoveEmptyEntries);
                        int buildNumber = Int32.Parse(tokens[2]);
                        int revisionNumber = Int32.Parse(tokens[3]);

                        if ((BuildConfig.Version.BuildNumber > buildNumber) || (BuildConfig.Version.BuildNumber == buildNumber && BuildConfig.Version.RevisionNumber > revisionNumber)) {
                            MessageBox.Show(string.Format("A new version of {0} has been released!\n\rVersion {1} (build {2}) is available at channel '{3}'.\r\n\r\nPlease download the new version from {4}.", 
                                BuildConfig.ApplicationName, update.Version, update.Build, update.Channel,
                                BuildConfig.ApplicationHomeUrl), BuildConfig.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else {
                            MessageBoxEx.Show("No updates are available at this time. Check again later.", BuildConfig.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    else {
                        MessageBoxEx.Show("No updates are available at this time. Check again later.", BuildConfig.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    EnableControls(true);
                    Close();
                }
            }, 
            TaskScheduler.FromCurrentSynchronizationContext());
        }

        private void CancelButtonClickEvent(object sender, EventArgs e) {
            tokenSource.Cancel();
        }
    }
}
