using DevCpp.Win32;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static DevCpp.Win32.NativeWin32;

namespace DevCpp.Utils {
    internal class IconHelper {

        public enum ShellIconSize {
            Small,
            Large
        }

        // See https://www.brad-smith.info/blog/archives/164

        /// <summary>
        /// Returns an icon representation of the specified file.
        /// </summary>
        /// <param name="filename">The path to the file.</param>
        /// <param name="size">The desired size of the icon.</param>
        /// <returns>An icon that represents the file.</returns>
        public static Icon GetIconForFile(string filename, ShellIconSize size) {
            SHFILEINFO shinfo = new SHFILEINFO();
            SHGFI flags;
            if (size == ShellIconSize.Small)
                flags = SHGFI.Icon | SHGFI.SmallIcon | SHGFI.UseFileAttributes;
            else
                flags = SHGFI.Icon | SHGFI.LargeIcon | SHGFI.UseFileAttributes;
            NativeWin32.SHGetFileInfo(filename, 0, ref shinfo, (uint)Marshal.SizeOf(shinfo), flags);

            Icon icon = null;

            if (shinfo.hIcon.ToInt32() != 0) {
                // create the icon from the native handle and make a managed copy of it
                icon = (Icon)Icon.FromHandle(shinfo.hIcon).Clone();

                // release the native handle
                NativeWin32.DestroyIcon(shinfo.hIcon);
            }

            return icon;
        }

        /// <summary>
        /// Returns the default icon representation for files with the specified extension.
        /// </summary>
        /// <param name="extension">File extension (including the leading period).</param>
        /// <param name="size">The desired size of the icon.</param>
        /// <returns>The default icon for files with the specified extension.</returns>
        public static Icon GetIconForExtension(string extension, ShellIconSize size) {
            // repeat the process used for files, but instruct the API not to access the file
            return GetIconForFile(extension, size);
        }
        
    }
}
