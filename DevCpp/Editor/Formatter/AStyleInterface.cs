using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Editor.Formatter {
    public class AStyleInterface {

        private static AStyleInterface mInstance;
        private IntPtr mModuleHandle;

        private Native.AStyleMainUtf16 fpAStyleMainUtf16 = null;
        private Native.AStyleGetVersion fpAStyleGetVersion = null;

        private AStyleInterface() {
            if (mModuleHandle == IntPtr.Zero) {
                var path = Win32.NativeWin32.GetModulePath("AStyle32");

                // Load the native Scintilla library
                mModuleHandle = Win32.NativeWin32.LoadLibrary(path);
                if (mModuleHandle == IntPtr.Zero) {
                    var message = string.Format(CultureInfo.InvariantCulture, "Could not load the AStyle module at the path '{0}'.", path);
                    throw new Win32Exception(message, new Win32Exception()); // Calls GetLastError
                }
            }

            // get the procedure address for AStyleGetVersion
            var astyleVersionHandle = Win32.NativeWin32.GetProcAddress(mModuleHandle, "AStyleGetVersion");
            if (astyleVersionHandle == IntPtr.Zero) {
                Console.WriteLine("Cannot find the symbol AStyleGetVersion");
                Error("The function must be undecorated in the library.");
            }
            fpAStyleGetVersion = (Native.AStyleGetVersion)Marshal.GetDelegateForFunctionPointer(
                                     astyleVersionHandle, typeof(Native.AStyleGetVersion));

            // get the procedure address for AStyleMainUtf16
            var astyleMainUtf16Handle = Win32.NativeWin32.GetProcAddress(mModuleHandle, "AStyleMainUtf16");
            if (astyleMainUtf16Handle == IntPtr.Zero) {
                Console.WriteLine("Cannot find the symbol AStyleMainUtf16");
                Error("The function must be undecorated in the library.");
            }
            fpAStyleMainUtf16 = (Native.AStyleMainUtf16)Marshal.GetDelegateForFunctionPointer(
                                    astyleMainUtf16Handle, typeof(Native.AStyleMainUtf16));
        }

        public static AStyleInterface Instance {
            get {
                if (mInstance == null) {
                    mInstance = new AStyleInterface();
                }
                return mInstance;
            }
        }

        static class Native {
            /// AStyleGetVersion function call.
            /// NOTE: Wide strings are NOT returned here.
            public delegate IntPtr AStyleGetVersion();

            /// AStyleError callback in AStyle.
            /// NOTE: Wide strings are NOT used here.
            public delegate void AStyleErrorDelgate(int errorNumber,
                                             [MarshalAs(UnmanagedType.LPStr)] string error);

            /// AStyleMemAlloc callback in AStyle.
            public delegate IntPtr AStyleMemAllocDelgate(int size);

            /// AStyleMainUtf16 function call.
            /// NOTE: Wide strings ARE used here (UTF-16 in BOTH Windows and Linux).
            public delegate IntPtr AStyleMainUtf16([MarshalAs(UnmanagedType.LPWStr)] string textIn,
                                            [MarshalAs(UnmanagedType.LPWStr)] string options,
                                            AStyleErrorDelgate AStyleError,
                                            AStyleMemAllocDelgate AStyleMemAlloc);
        }

        /// Error handler to abort the program.
        private void Error(string message) {
            Console.WriteLine(message);
            Console.WriteLine("The program has terminated!");
            //Environment.Exit(1);
        }

        /// Call the AStyleMainUtf16 function in Artistic Style.
        /// An empty string is returned on error.
        public string FormatSource(string textIn, string options) {   

            // Return the allocated string
            // Memory space is allocated by AStyleMemAlloc, a callback function
            string textOut = String.Empty;
            try {   // NOTE: a Unicode string IS returned here.
                IntPtr fpText = fpAStyleMainUtf16(textIn, options,
                                                  AStyleError, AStyleMemAlloc);
                if (fpText != IntPtr.Zero) {
                    textOut = Marshal.PtrToStringUni(fpText);
                    Marshal.FreeHGlobal(fpText);
                }
            }
            catch (Exception e) {
                Console.WriteLine(e.ToString());
            }
            return textOut;
        }

        /// Get the Artistic Style version number.
        public string GetVersion() {
            string version = String.Empty;
            try {   // NOTE: a Unicode string is NOT returned here.
                IntPtr fpVersion = fpAStyleGetVersion();
                if (fpVersion != IntPtr.Zero) {
                    version = Marshal.PtrToStringAnsi(fpVersion);
                }
            }
            catch (Exception e) {
                Error(e.ToString());
            }
            return version;
        }

        /// AStyleMainUtf16 callback to allocate memory for the return string.
        private IntPtr AStyleMemAlloc(int size) {
            return Marshal.AllocHGlobal(size);
        }

        /// AStyleMainUtf16 callback to display errors from Artistic Style.
        private void AStyleError(int errorNumber, string error) {
            Console.WriteLine("AStyle error " + errorNumber + "\n" + error);
        }
    }   // class AStyleInterfac
}
