using System.IO;
using System.Text;
using System.Windows.Forms;

namespace DevCpp.Environment {
	public static class Environment {
		private static string mPath;

		static Environment() {
			mPath = System.Environment.GetEnvironmentVariable("PATH");
		}

		public static string ApplicationDirectory {
			get {
				return Path.GetDirectoryName(Application.ExecutablePath);
			}
		}

		public static string TemplatesDirectory {
			get {
				return Path.Combine(ApplicationDirectory, "Templates");
			}
		}

		public static string UserTemplatesDirectory {
			get {
				return Path.Combine(ApplicationPersonalDirectory, "Templates");
			}
		}

		public static string UserProjectsDirectory {
			get {
				return Path.Combine(ApplicationPersonalDirectory, "Projects");
			}
		}

		public static string ApplicationPersonalDirectory { // MyDocuments/Neo Dev-C++/ special folder
			get {
				return Path.Combine(WorkingDirectory, "Neo Dev-C++");
			}
		}

		public static string UserDefaultDirectory {
			get {
				return System.Environment.GetFolderPath(System.Environment.SpecialFolder.UserProfile);
			}
		}

		public static string WorkingDirectory {
			get {
				return System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments);
			}
		}

		public static string ConfigurationDirectory {
			get {
				return System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData);
			}
		}

		public static string ApplicationExecutablePath {
			get {
				return Application.ExecutablePath;
			}
		}

		public static string ApplicationExecutable {
			get {
				return Path.GetFileName(ApplicationExecutablePath);
			}
		}

		public static void SetApplicationPath(string[] paths) {
			StringBuilder p = new StringBuilder();
			foreach (string path in paths) {
				p.Append(path);
				p.Append(";");
			}
			string pPath = p + mPath;
			System.Environment.SetEnvironmentVariable("PATH", pPath);
		}

		public static void RestoreApplicationPath() {
			System.Environment.SetEnvironmentVariable("PATH", mPath);
		}

		public static bool Is64BitProcess {
			get {
				return System.Environment.Is64BitProcess;
			}
		}

		public static bool Is64BitOperatingSystem {
			get {
				return System.Environment.Is64BitOperatingSystem;
			}
		}

		public static string ProcessArchitecture {
			get {
				return System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture.ToString();
			}
		}
	}
}
