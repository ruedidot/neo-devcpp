using System;
using System.Text;
using System.Windows.Forms;
using static DevCpp.UI.Dialogs.ExceptionDialog;

namespace DevCpp.UI.Dialogs {
    public partial class CrashReportDialog : Form {
        public CrashReportDialog() {
            InitializeComponent();
        }

        public Report CrashReport {
            set {
                Report report = value;
                if (report != null) {
                
                }
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Message:");
                sb.AppendLine(report.Message).AppendLine();
                sb.AppendLine("Stacktrace:");
                sb.AppendLine(report.Stacktrace).AppendLine();
                sb.AppendLine("Version:");
                sb.AppendLine(report.Version).AppendLine();
                sb.AppendLine("System:");
                sb.AppendLine(report.System).AppendLine();
                sb.AppendLine("Platform:");
                sb.AppendLine(report.Platform).AppendLine();
                sb.AppendLine("Framework:");
                sb.AppendLine(report.Framework).AppendLine();
                sb.AppendLine("Architecture:");
                sb.AppendLine(report.Architecture);
                
                CrashReportTextBox.Text = sb.ToString();
            }
        }

        private void CloseButtonClickEvent(object sender, EventArgs e) {
        }
    }
}
