using DevCpp.Win32;
using System;
using System.Collections.ObjectModel;
using System.Drawing;

namespace DevCpp.Editor {
    public class FontManager {
        private static FontManager mInstance;
        private Collection<string> mFonts;

        private FontManager() {
            mFonts = new Collection<string>();
        }

        public static FontManager Instance {
            get {
                if (mInstance == null) {
                    mInstance = new FontManager();
                }
                return mInstance;
            }
        }

        public Collection<string> FixedWidthFonts {
            get {
                return mFonts;
            }
        }

        public void LoadFonts() {
            Graphics graphics = Graphics.FromHwnd(IntPtr.Zero);
            IntPtr hdc = graphics.GetHdc();
            var logfont = new NativeWin32.LOGFONT() {
                lfCharSet = NativeWin32.ANSI_CHARSET
            };
            NativeWin32.EnumFontFamiliesExW(hdc, ref logfont, new NativeWin32.FONTENUMPROC(EnumFontFamilyExProc), IntPtr.Zero, 0);
            graphics.ReleaseHdc();
        }

        private int EnumFontFamilyExProc(ref NativeWin32.ENUMLOGFONT lpelf, ref NativeWin32.NEWTEXTMETRIC lpntm, uint FontType, IntPtr lParam) {
            if ((lpelf.elfLogFont.lfPitchAndFamily & 0x3) == NativeWin32.FIXED_PITCH) {
                mFonts.Add(lpelf.elfLogFont.lfFaceName);
            }
            return 1;
        }
    }
}
