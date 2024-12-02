using DevCpp.Configuration;
using DevCpp.Editor;
using DevCpp.Editor.Formatter;
using DevCpp.UI.Dialogs;
using DevCpp.UI.Dialogs.Generics;
using DevCpp.UI.Dialogs.Wizard;
using DevCpp.UI.Splash;
using DevCpp.Utils;
using Sentry;
using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using System.Windows.Forms;

namespace DevCpp {
    static class Program {
        private static SplashForm mSplashForm;
        private static string mArguments;

        private static StartDialog mStartDialog;

        private static BackgroundWorker mWorker;
        private static SynchronizationContext mContext;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        [SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.ControlAppDomain)]
        static void Main(string[] args) {
            // Init the Sentry SDK
            SentrySdk.Init(o =>
            {
                // Tells which project in Sentry to send events to:
                o.Dsn = "https://51dbe638f0922e1f9dc79060ec34ea25@o4504736236896256.ingest.us.sentry.io/4508368272687104";
                // When configuring for the first time, to see what the SDK is doing:
#if DEBUG
                o.Debug = true;
#endif
                // Set TracesSampleRate to 1.0 to capture 100% of transactions for tracing.
                // We recommend adjusting this value in production.
                o.TracesSampleRate = 0.1;

                o.SetBeforeSend((sentryEvent, hint) =>
                {
                    ExceptionDialog dialog = new ExceptionDialog();
                    dialog.Exception = (Exception)sentryEvent.Exception;
                    if (dialog.ShowDialog() == DialogResult.OK) {
                        sentryEvent.ServerName = null; // Never send Server Name to Sentry
                        return sentryEvent;
                    }

                    return null; // Don't send this event to Sentry
                });
            });
            // Configure WinForms to throw exceptions so Sentry can capture them.
            System.Windows.Forms.Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);

            //
            // https://stackoverflow.com/questions/51513396/breaking-change-in-datagridview-between-net-4-0-and-net-4-7-2-header-selection
            //
            AppContext.SetSwitch("Switch.UseLegacyAccessibilityFeatures.3", true);
            AppContext.SetSwitch("Switch.UseLegacyAccessibilityFeatures.2", true);
            AppContext.SetSwitch("Switch.UseLegacyAccessibilityFeatures", true);

            System.Windows.Forms.Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

            CultureInfo cultureInfo = CultureInfo.CreateSpecificCulture("en-US");
            Thread.CurrentThread.CurrentUICulture = cultureInfo;
            Thread.CurrentThread.CurrentCulture = cultureInfo;

            //
            // checks for command line arguments, in this case the filename to be opened (.ndev or others)
            //
            if (args.Length >= 1) {
                string path = args[0];
                if (Path.IsPathRooted(path) && File.Exists(path)) {
                    mArguments = path;
                }
            }
            //
            // starts the configuration check and file creation if needed.
            //
            string applicationData = System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData);
            string configDirectory = Path.Combine(applicationData, Constants.ConfigurationDirectory);
            string configFile = Path.Combine(configDirectory, Constants.ConfigurationFilename);

            ConfigurationSingleton.Instance.Filename = configFile;

            if (!Directory.Exists(configDirectory)) {
                try {
                    Directory.CreateDirectory(configDirectory);
                }
                catch {
                    MessageBoxEx.Show("Could not create configuration file " + configFile + ". " +
                        "Please, verify you have access and write permissions to the specified directory. " +
                        Constants.ApplicationName + " will now exit.",
                        Constants.ApplicationName,
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    System.Windows.Forms.Application.Exit();
                }
            }

            // loads the configuration
            ConfigurationSingleton.Instance.Load();
            DevCpp.Configuration.DevCpp config = ConfigurationSingleton.Instance.DevCpp;

            ConfigurationSingleton.Instance.DevCpp = config;

            if (config.IsNew) {
                FirstTimeConfigurationDialog dialog = new FirstTimeConfigurationDialog();
                dialog.Configuration = config;
                if (dialog.ShowDialog() == DialogResult.Cancel) {
                    return;
                }
            }

            // then create (if needed) user specific folders under MyDocuments
            try {
                Directory.CreateDirectory(Environment.Environment.ApplicationPersonalDirectory);
                Directory.CreateDirectory(Environment.Environment.UserProjectsDirectory);
                Directory.CreateDirectory(Environment.Environment.UserTemplatesDirectory);
            }
            catch {
                MessageBoxEx.Show(string.Format("Could not create user specific folders under {0}. " +
                    "Please, verify you have access and write permissions and try again.\r\n{1} will now exit.",
                    Environment.Environment.WorkingDirectory, Constants.ApplicationName),
                    Constants.ApplicationName,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Windows.Forms.Application.Exit();
            }

            mContext = SynchronizationContext.Current;

            Cursor.Current = Cursors.WaitCursor;
            mWorker = new BackgroundWorker();
            mWorker.WorkerReportsProgress = false;
            mWorker.DoWork += WorkerStartupApplication;
            mWorker.WorkerSupportsCancellation = false;
            mWorker.RunWorkerAsync();

            while (mWorker.IsBusy) {
                System.Windows.Forms.Application.DoEvents();
            }

            Cursor.Current = Cursors.Default;
            if (!string.IsNullOrWhiteSpace(mArguments)) { // a command line argument overrides every start option
                System.Windows.Forms.Application.Run(new DevCppForm(mArguments));
            }
            else {
                switch (config.Application.OnStartBehavior) {
                    case OnStartBehaviorEnum.EmptyWorkspace:
						System.Windows.Forms.Application.Run(new DevCppForm(mArguments));
                        break;
                    case OnStartBehaviorEnum.StartWindow:
						mStartDialog = new StartDialog();
						System.Windows.Forms.Application.Run(mStartDialog);
                        break;
                    case OnStartBehaviorEnum.LastProject:
                        if (config.Application.HistoryProjectsCollection.Count > 0) {
                            string lastProject = config.Application.HistoryProjectsCollection[0];
                            if (File.Exists(lastProject)) {
                                System.Windows.Forms.Application.Run(new DevCppForm(lastProject));
                            }
                            else {
                                System.Windows.Forms.Application.Run(new DevCppForm());
                            }
                        }
                        else {
							System.Windows.Forms.Application.Run(new DevCppForm());
						}
						break;
				}
			}
		}

        static void WorkerStartupApplication(object sender, DoWorkEventArgs e) {
            if (ConfigurationSingleton.Instance.DevCpp.Application.ShowSplashScreen) {
                mSplashForm = new SplashForm();
                new Thread(new ThreadStart(ShowSplashScreen)).Start();

                Thread.Sleep(500);
                mSplashForm.UpdateProgress("Verifying configuration ...");

                Thread.Sleep(500);
                mSplashForm.UpdateProgress("Loading native DLLs ...");
                _ = AStyleInterface.Instance;

                // preload fixed width fonts in cache 
                mSplashForm.UpdateProgress("Pre-loading system fonts...");
                FontManager.Instance.LoadFonts();

                // create the complete form.
                mSplashForm.UpdateProgress("Creating workspace...");
                Thread.Sleep(500);
            }
            else {
                FontManager.Instance.LoadFonts();
            }
        }

        private static void ShowSplashScreen() {
            mSplashForm.Show();
            while (mWorker.IsBusy) {
                System.Windows.Forms.Application.DoEvents();
            }
            mSplashForm.Close();
            mSplashForm.Dispose();
        }
    }
}
