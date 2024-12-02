using DevCpp.Release;
using DevCpp.UI.Dialogs.Generics;
using DevCpp.Utils;
using Newtonsoft.Json;
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.Serialization;
using System.Text;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
    public partial class ExceptionDialog : Form {
        private Exception mException;

        [DataContract()]
        public class Report {
            [DataMember()]
            public string Message {
                get; set;
            }

            [DataMember()]
            public string Stacktrace {
                get; set;
            }

            [DataMember()]
            public string Version {
                get; set;
            }

            [DataMember()]
            public string Platform {
                get; set;
            }

            [DataMember()]
            public string System {
                get; set;
            }

            [DataMember()]
            public string Architecture {
                get; set;
            }

            [DataMember()]
            public string Build {
                get; set;
            }

            [DataMember()]
            public string Framework {
                get; set;
            }
        }

        public ExceptionDialog() {
            InitializeComponent();

            Bitmap icon = Bitmap.FromHicon(SystemIcons.Error.Handle);
            IconPictureBox.Image = icon;
        }

        public Exception Exception {
            set {
                mException = value;
            }
        }

        private void HelpButtonClickEvent(object sender, EventArgs e) {
            StringBuilder sb = new StringBuilder();

            sb.Append("An error has occured in the application and this window popped-up. ");
            sb.AppendLine("Here is a description of the available options:");
            sb.AppendLine();
            sb.AppendLine("Terminate:");
            sb.AppendLine("Closes this window and terminates the application execution.");
            sb.AppendLine();
            sb.AppendLine("Details:");
            sb.AppendLine("Shows the stacktrace where the problem occurred.");
            sb.AppendLine();
            sb.AppendLine("Send:");
            sb.AppendLine("Sends the stacktrace to analysis by the support team. No personal and no sensitive information will be collected or sent when you press \"Send\".");
            sb.AppendLine();
            sb.AppendLine("Help:");
            sb.AppendLine("Displays this window.");

            MessageBox.Show(sb.ToString(), BuildConfig.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ExceptionDialogLoadEvent(object sender, EventArgs e) {
            ExceptionLabel.Text = mException.Message;
        }

        private void TerminateButtonClickEvent(object sender, EventArgs e) {
            DialogResult result = MessageBoxEx.Show("Are you sure you want to terminate the application?",
                Constants.ApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (result == System.Windows.Forms.DialogResult.Yes) {
                Process p = Process.GetCurrentProcess();
                DialogResult = DialogResult.None;
                if (p != null) {
                    p.Kill();
                }
            }
        }

        private void StacktraceButtonClickEvent(object sender, EventArgs e) {
            var result = StackTraceParser.Parse(mException.StackTrace,
                (f, t, m, pl, ps, fn, ln) => new {
                    Frame = f,
                    Type = t,
                    Method = m,
                    ParameterList = pl,
                    Parameters = ps,
                    File = fn,
                    Line = ln,
                });

            StringBuilder sb = new StringBuilder();
            foreach (var frame in result) {
                sb.AppendLine(frame.Frame);
            }
            string stacktrace = sb.ToString();

            Report report = new Report();
            report.Message = mException.Message;
            report.Stacktrace = sb.ToString().Trim();
            report.Version = BuildConfig.Version.VersionAsString();
            report.Platform = BuildConfig.OSArchitecture;
            report.Architecture = System.Runtime.InteropServices.RuntimeInformation.OSArchitecture.ToString();
            report.Build = BuildConfig.BuildMode;
            report.Framework = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription;
            report.System = System.Runtime.InteropServices.RuntimeInformation.OSDescription;

            (new CrashReportDialog() { CrashReport = report }).ShowDialog();
        }

        private void SendButtonClickEvent(object sender, EventArgs e) {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
