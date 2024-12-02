using DevCpp.Release;
using System;
using System.Windows.Forms;

namespace DevCpp.UI.Forms {
    public partial class VariablesForm : Form {
        public VariablesForm() {
            InitializeComponent();
        }

        private void CloseButtonClickEvent(object sender, EventArgs e) {
            Close();
        }

        private void DebugFormLoadEvent(object sender, EventArgs e) {
            AddItem("Startup path", Application.StartupPath);
            AddItem("64 bit operating system", Environment.Environment.Is64BitOperatingSystem.ToString());
            AddItem("64 bit process", Environment.Environment.Is64BitProcess.ToString());
            AddItem("OS description", System.Runtime.InteropServices.RuntimeInformation.OSDescription);
            AddItem("Framework", System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription);
            AddItem("OS architecture", System.Runtime.InteropServices.RuntimeInformation.OSArchitecture.ToString());
            AddItem("Process architecture", System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture.ToString());
            AddItem("Application directory", Environment.Environment.ApplicationDirectory);
            AddItem("Application executable", Environment.Environment.ApplicationExecutablePath);
            AddItem("User default directory", Environment.Environment.UserDefaultDirectory);
            AddItem("Working directory", Environment.Environment.WorkingDirectory);
            AddItem("Configuration file directory", Environment.Environment.ConfigurationDirectory);
            AddItem("Application name", BuildConfig.ApplicationName);
            AddItem("Application version", BuildConfig.Version.VersionAsString());
            AddItem("Build mode", BuildConfig.BuildMode);
            AddItem("Current culture", Application.CurrentCulture.DisplayName);
            AddItem("Machine name", System.Environment.MachineName);
            AddItem("Command line args", string.Concat(System.Environment.GetCommandLineArgs()));
        }

        private void AddItem(string variable, string value) {
            ListViewItem item = new ListViewItem(new string[] { variable, value });
            VariablesListView.Items.Add(item);
        }

        private void ListViewSizeChangedEvent(object sender, EventArgs e) {
            VariablesListView.Columns[1].Width = -2;
        }
    }
}
