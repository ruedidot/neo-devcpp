using Krypton.Toolkit;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;
using System.Resources;

namespace DevCpp.Resources.Themes {
    public class DefaultUIThemes {
        public enum UIThemeEnum {
            [Description("Blue")]
            Blue,
            [Description("Silver")]
            Silver,
            [Description("System")]
            System,
        }

        public enum IconEnum {
            NewProject,
            NewSource,
            Delete,
            NewTemplate,
            Resource,
            Save,
            SaveAs,
            OpenProject
        }

        public class UITheme {
            private UIThemeEnum mTheme;
            private PaletteModeManager mPaletteMode;
            private Image mSampleUpperCase;
            private Image mSampleLowerCase;

            public UITheme(UIThemeEnum theme, PaletteModeManager paletteMode, Image sampleUpperCase, Image sampleLowerCase) {
                mTheme = theme;
                mPaletteMode = paletteMode;
                mSampleUpperCase = sampleUpperCase;
                mSampleLowerCase = sampleLowerCase;
            }

            public UIThemeEnum Theme {
                get {
                    return mTheme;
                }
            }

            public PaletteModeManager PaletteMode {
                get {
                    return mPaletteMode;
                }
            }

            public Image UpperCaseSampleImage {
                get {
                    return mSampleUpperCase;
                }
            }

            public Image LowerCaseSampleImage {
                get {
                    return mSampleLowerCase;
                }
            }

            /*
            public string ThemeAsString {
                get {
                    return EnumHelper.GetDescription<UIThemeEnum>(mTheme);
                }
            }
            */
        }

        private static Collection<UITheme> mThemes = new Collection<UITheme>();

        static DefaultUIThemes() {
            ResourceManager rm = new ResourceManager("DevCpp.Resources.Themes.Resources", Assembly.GetExecutingAssembly());

            mThemes.Add(new UITheme(UIThemeEnum.Blue,
                PaletteModeManager.Office2010Blue, (Image)rm.GetObject("DBU"), (Image)rm.GetObject("DBL"))
            );
            mThemes.Add(new UITheme(UIThemeEnum.Silver,
                PaletteModeManager.Office2010Silver, (Image)rm.GetObject("DSU"), (Image)rm.GetObject("DSL"))
            );
            mThemes.Add(new UITheme(UIThemeEnum.System,
                PaletteModeManager.ProfessionalSystem, (Image)rm.GetObject("DPU"), (Image)rm.GetObject("DPL"))
            );
        }

        public static Collection<UITheme> GetUIThemes() {
            return mThemes;
        }

        public static PaletteModeManager PaletteModeFromUITheme(UIThemeEnum themeEnum) {
            foreach (UITheme theme in mThemes) {
                if (theme.Theme == themeEnum) {
                    return theme.PaletteMode;
                }
            }
            // fallback to professional system
            return PaletteModeManager.ProfessionalSystem;
        }
    }
}
