using DevCpp.Release;
using DevCpp.Utils;
using DevCpp.Win32;
using System;
using System.IO;

namespace DevCpp.Registry {
    public class RegistryHelper {
        public static void Register(FileAssociation file) {
            string root = @"HKEY_CLASSES_ROOT\" + file.Extension;
            string value = Constants.RegistryKey + file.Extension;
            Microsoft.Win32.Registry.SetValue(root, String.Empty,
                value, Microsoft.Win32.RegistryValueKind.String);

            string entry = @"HKEY_CLASSES_ROOT\" + value;
            Microsoft.Win32.Registry.SetValue(entry, string.Empty,
                file.Description, Microsoft.Win32.RegistryValueKind.String);

            string shell = @"HKEY_CLASSES_ROOT\" + value + @"\shell\open\command";
            string command = string.Format("{0} \"%1\"", Environment.Environment.ApplicationExecutablePath);
            Microsoft.Win32.Registry.SetValue(shell, string.Empty,
                command, Microsoft.Win32.RegistryValueKind.String);

            string defaultIcon = @"HKEY_CLASSES_ROOT\" + value + @"\DefaultIcon";
            string icon = string.Format("{0},{1}", Environment.Environment.ApplicationExecutablePath, file.IconIndex);
            Microsoft.Win32.Registry.SetValue(defaultIcon, string.Empty,
                icon, Microsoft.Win32.RegistryValueKind.String);

            NativeWin32.SHChangeNotify(DevCpp.Win32.NativeWin32.HChangeNotifyEventID.SHCNE_ASSOCCHANGED,
                DevCpp.Win32.NativeWin32.HChangeNotifyFlags.SHCNF_IDLIST, IntPtr.Zero, IntPtr.Zero);
        }

        public static void Unregister(FileAssociation file) {
            string root = file.Extension;
            Microsoft.Win32.Registry.ClassesRoot.DeleteSubKeyTree(root);
            Microsoft.Win32.Registry.ClassesRoot.DeleteSubKeyTree(Constants.RegistryKey + file.Extension);

            NativeWin32.SHChangeNotify(DevCpp.Win32.NativeWin32.HChangeNotifyEventID.SHCNE_ASSOCCHANGED,
                DevCpp.Win32.NativeWin32.HChangeNotifyFlags.SHCNF_IDLIST, IntPtr.Zero, IntPtr.Zero);
        }

        public static bool IsRegistered(FileAssociation file) {
            string installationDir = GetInstallationDir();
            string executablePath = Path.Combine(installationDir, Environment.Environment.ApplicationExecutable);

            string root = @"HKEY_CLASSES_ROOT\" + file.Extension;
            string value = (string)Microsoft.Win32.Registry.GetValue(root, String.Empty, null);
            if (value != null && value.Equals(Constants.RegistryKey + file.Extension)) {
                string entry = @"HKEY_CLASSES_ROOT\" + value + @"\shell\open\command";
                string shell = (string)Microsoft.Win32.Registry.GetValue(entry, string.Empty, null);
                string command = string.Format("{0} \"%1\"", executablePath);

                if (shell != null && shell.Equals(command)) {
                    entry = @"HKEY_CLASSES_ROOT\" + value + @"\DefaultIcon";
                    string icon = string.Format("{0},{1}", executablePath, file.IconIndex);
                    command = (string)Microsoft.Win32.Registry.GetValue(entry, string.Empty, null);

                    if (command != null && command.Equals(icon)) {
                        return true;
                    }
                }
            }
            return false;
        }

        private static string GetInstallationDir() {
            // first installation path
            string root = @"HKEY_LOCAL_MACHINE\SOFTWARE\" + BuildConfig.ApplicationName;
            string value = (string)Microsoft.Win32.Registry.GetValue(root, "Install_Dir", null);

            return (string.IsNullOrEmpty(value) ? @"C:\Program Files\Neo Dev-C++" : value);
        }
    }
}
