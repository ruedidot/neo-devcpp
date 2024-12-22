using DevCpp.Models.Entities;
using System.Collections.ObjectModel;

namespace DevCpp.Models {
	public static class DefaultEditorThemes {
		private static readonly Collection<EditorTheme> mThemes = new Collection<EditorTheme>();

		static DefaultEditorThemes() {
		}

		public static Collection<EditorTheme> GetDefaultThemes() {
			mThemes.Clear();
			mThemes.Add(ClassicTheme());
			mThemes.Add(OceanTheme());
			mThemes.Add(VisualStudioTheme());
			mThemes.Add(BorlandTheme());
			mThemes.Add(TwilightTheme());
			mThemes.Add(MatrixTheme());
			mThemes.Add(ObsidianTheme());
			mThemes.Add(ObvilionTheme());
			return mThemes;
		}

		public static EditorTheme GetTheme(string name) {
			foreach (EditorTheme theme in GetDefaultThemes()) {
				if (theme.Name.Equals(name)) {
					return theme;
				}
			}
			return null;
		}

		#region Classic theme
		private static EditorTheme ClassicTheme() {
			EditorTheme theme = new EditorTheme("Classic", true);
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Character) {
					Foreground = "#000000",
					Background = "#FFFFFF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Comment) {
					Foreground = "#3399FF",
					Background = "#FFFFFF",
					IsBold = false,
					IsItalic = true,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Identifier) {
					Foreground = "#000000",
					Background = "#FFFFFF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Number) {
					Foreground = "#800080",
					Background = "#FFFFFF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Preprocessor) {
					Foreground = "#008000",
					Background = "#FFFFFF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.ReservedWord) {
					Foreground = "#000000",
					Background = "#FFFFFF",
					IsBold = true,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Space) {
					Foreground = "#000000",
					Background = "#FFFFFF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.String) {
					Foreground = "#F00000",
					Background = "#FFFFFF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Symbol) {
					Foreground = "#000000",
					Background = "#FFFFFF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.SelectedText) {
					Foreground = "#FFFFFF",
					Background = "#000080",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.ErrorLine) {
					Foreground = "#FFFFFF",
					Background = "#800000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Breakpoint) {
					Foreground = "#FFFFFF",
					Background = "#FF0000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.ExecutionLine) {
					Foreground = "#FFFFFF",
					Background = "#0000FF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Backtrace) {
					Foreground = "#FFFFFF",
					Background = "#0093D9",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			return theme;
		}

		#endregion

		#region Visual Studio (TM) theme
		private static EditorTheme VisualStudioTheme() {
			EditorTheme theme = new EditorTheme("Visual Studio (TM)", true);
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Character) {
					Foreground = "#000000",
					Background = "#FFFFFF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Comment) {
					Foreground = "#008000",
					Background = "#FFFFFF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Identifier) {
					Foreground = "#000000",
					Background = "#FFFFFF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Number) {
					Foreground = "#000000",
					Background = "#FFFFFF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Preprocessor) {
					Foreground = "#0000FF",
					Background = "#FFFFFF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.ReservedWord) {
					Foreground = "#0000FF",
					Background = "#FFFFFF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Space) {
					Foreground = "#000000",
					Background = "#FFFFFF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.String) {
					Foreground = "#000000",
					Background = "#FFFFFF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Symbol) {
					Foreground = "#000000",
					Background = "#FFFFFF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.SelectedText) {
					Foreground = "#FFFFFF",
					Background = "#000080",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.ErrorLine) {
					Foreground = "#FFFFFF",
					Background = "#FF0000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Breakpoint) {
					Foreground = "#FFFFFF",
					Background = "#FF0000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.ExecutionLine) {
					Foreground = "#FFFFFF",
					Background = "#0000FF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Backtrace) {
					Foreground = "#FFFFFF",
					Background = "#0093D9",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			return theme;
		}
		#endregion

		#region Borland theme
		private static EditorTheme BorlandTheme() {
			EditorTheme theme = new EditorTheme("Borland", true);
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Character) {
					Foreground = "#FFFF00",
					Background = "#000080",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Comment) {
					Foreground = "#C0C0C0",
					Background = "#000080",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Identifier) {
					Foreground = "#FFFF00",
					Background = "#000080",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Number) {
					Foreground = "#FFFF00",
					Background = "#000080",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Preprocessor) {
					Foreground = "#FFFF00",
					Background = "#000080",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.ReservedWord) {
					Foreground = "#FFFFFF",
					Background = "#000080",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Space) {
					Foreground = "#FFFF00",
					Background = "#000080",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.String) {
					Foreground = "#FFFF00",
					Background = "#000080",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Symbol) {
					Foreground = "#FFFF00",
					Background = "#000080",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.SelectedText) {
					Foreground = "#080808",
					Background = "#C0C0C0",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.ErrorLine) {
					Foreground = "#FFFFFF",
					Background = "#800000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Breakpoint) {
					Foreground = "#FFFFFF",
					Background = "#FF0000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.ExecutionLine) {
					Foreground = "#FFFFFF",
					Background = "#0000FF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Backtrace) {
					Foreground = "#FFFFFF",
					Background = "#0093D9",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			return theme;
		}
		#endregion

		#region Ocean theme
		private static EditorTheme OceanTheme() {
			EditorTheme theme = new EditorTheme("Ocean", true);
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Character) {
					Foreground = "#800080",
					Background = "#00FFFF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Comment) {
					Foreground = "#008080",
					Background = "#00FFFF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Identifier) {
					Foreground = "#0000FF",
					Background = "#00FFFF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Number) {
					Foreground = "#808000",
					Background = "#00FFFF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Preprocessor) {
					Foreground = "#000000",
					Background = "#00FFFF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.ReservedWord) {
					Foreground = "#000000",
					Background = "#00FFFF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Space) {
					Foreground = "#0000FF",
					Background = "#00FFFF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.String) {
					Foreground = "#800080",
					Background = "#00FFFF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Symbol) {
					Foreground = "#000000",
					Background = "#00FFFF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.SelectedText) {
					Foreground = "#FFFFFF",
					Background = "#000080",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.ErrorLine) {
					Foreground = "#FFFFFF",
					Background = "#800000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Breakpoint) {
					Foreground = "#FFFFFF",
					Background = "#FF0000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.ExecutionLine) {
					Foreground = "#FFFFFF",
					Background = "#0000FF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Backtrace) {
					Foreground = "#FFFFFF",
					Background = "#0093D9",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			return theme;
		}
		#endregion

		#region Twilight theme
		private static EditorTheme TwilightTheme() {
			EditorTheme theme = new EditorTheme("Twilight", true);
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Character) {
					Foreground = "#FFFF00",
					Background = "#000000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Comment) {
					Foreground = "#C0C0C0",
					Background = "#000000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Identifier) {
					Foreground = "#FFFFFF",
					Background = "#000000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Number) {
					Foreground = "#FF00FF",
					Background = "#000000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Preprocessor) {
					Foreground = "#008000",
					Background = "#000000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.ReservedWord) {
					Foreground = "#00FFFF",
					Background = "#000000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Space) {
					Foreground = "#FFFFFF",
					Background = "#000000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.String) {
					Foreground = "#FFFF00",
					Background = "#000000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Symbol) {
					Foreground = "#00FFFF",
					Background = "#000000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.SelectedText) {
					Foreground = "#FFFFFF",
					Background = "#000080",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.ErrorLine) {
					Foreground = "#FFFFFF",
					Background = "#800000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Breakpoint) {
					Foreground = "#FFFFFF",
					Background = "#FF0000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.ExecutionLine) {
					Foreground = "#FFFFFF",
					Background = "#0000FF",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Backtrace) {
					Foreground = "#FFFFFF",
					Background = "#FEA400",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			return theme;
		}
        #endregion

        #region Matrix theme
        private static EditorTheme MatrixTheme() {
            EditorTheme theme = new EditorTheme("Matrix", true);
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.Character) {
                    Foreground = "#3366FF",
                    Background = "#000000",
                    IsBold = false,
                    IsItalic = false,
                    IsUnderline = false
                });
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.Comment) {
                    Foreground = "#3366FF",
                    Background = "#000000",
                    IsBold = false,
                    IsItalic = true,
                    IsUnderline = false
                });
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.Identifier) {
                    Foreground = "#00FF00",
                    Background = "#000000",
                    IsBold = false,
                    IsItalic = false,
                    IsUnderline = false
                });
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.Number) {
                    Foreground = "#0000FF",
                    Background = "#000000",
                    IsBold = false,
                    IsItalic = false,
                    IsUnderline = false
                });
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.Preprocessor) {
                    Foreground = "#33CCCC",
                    Background = "#000000",
                    IsBold = false,
                    IsItalic = false,
                    IsUnderline = false
                });
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.ReservedWord) {
                    Foreground = "#008000",
                    Background = "#000000",
                    IsBold = false,
                    IsItalic = false,
                    IsUnderline = false
                });
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.Space) {
                    Foreground = "#FFFFFF",
                    Background = "#000000",
                    IsBold = false,
                    IsItalic = false,
                    IsUnderline = false
                });
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.String) {
                    Foreground = "#C3C3C3",
                    Background = "#000000",
                    IsBold = false,
                    IsItalic = false,
                    IsUnderline = false
                });
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.Symbol) {
                    Foreground = "#FF0000",
                    Background = "#000000",
                    IsBold = false,
                    IsItalic = false,
                    IsUnderline = false
                });
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.SelectedText) {
                    Foreground = "#FFFFFF",
                    Background = "#000080",
                    IsBold = false,
                    IsItalic = false,
                    IsUnderline = false
                });
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.ErrorLine) {
                    Foreground = "#FF0000",
                    Background = "#000000",
                    IsBold = false,
                    IsItalic = false,
                    IsUnderline = false
                });
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.Breakpoint) {
                    Foreground = "#FFFFFF",
                    Background = "#808080",
                    IsBold = false,
                    IsItalic = false,
                    IsUnderline = false
                });
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.ExecutionLine) {
                    Foreground = "#0000FF",
                    Background = "#000000",
                    IsBold = false,
                    IsItalic = false,
                    IsUnderline = false
                });
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.Backtrace) {
                    Foreground = "#FFFFFF",
                    Background = "#FEA400",
                    IsBold = false,
                    IsItalic = false,
                    IsUnderline = false
                });
            return theme;
        }
        #endregion

        #region Obsidian theme
        private static EditorTheme ObsidianTheme() {
            EditorTheme theme = new EditorTheme("Obsidian", true);
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.Character) {
                    Foreground = "#FF8409",
                    Background = "#293134",
                    IsBold = false,
                    IsItalic = false,
                    IsUnderline = false
                });
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.Comment) {
                    Foreground = "#66747B",
                    Background = "#293134",
                    IsBold = false,
                    IsItalic = true,
                    IsUnderline = false
                });
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.Identifier) {
                    Foreground = "#E0E2E4",
                    Background = "#293134",
                    IsBold = false,
                    IsItalic = false,
                    IsUnderline = false
                });
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.Number) {
                    Foreground = "#FFCD22",
                    Background = "#293134",
                    IsBold = false,
                    IsItalic = false,
                    IsUnderline = false
                });
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.Preprocessor) {
                    Foreground = "#A082BD",
                    Background = "#293134",
                    IsBold = false,
                    IsItalic = false,
                    IsUnderline = false
                });
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.ReservedWord) {
                    Foreground = "#678CB1",
                    Background = "#293134",
                    IsBold = false,
                    IsItalic = false,
                    IsUnderline = false
                });
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.Space) {
                    Foreground = "#FFFFFF",
                    Background = "#293134",
                    IsBold = false,
                    IsItalic = false,
                    IsUnderline = false
                });
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.String) {
                    Foreground = "#EC7600",
                    Background = "#293134",
                    IsBold = false,
                    IsItalic = false,
                    IsUnderline = false
                });
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.Symbol) {
                    Foreground = "#E8E2B7",
                    Background = "#293134",
                    IsBold = false,
                    IsItalic = false,
                    IsUnderline = false
                });
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.SelectedText) {
                    Foreground = "#FFFFFF",
                    Background = "#404E51",
                    IsBold = false,
                    IsItalic = false,
                    IsUnderline = false
                });
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.ErrorLine) {
                    Foreground = "#FFFFFF",
                    Background = "#D51212",
                    IsBold = false,
                    IsItalic = false,
                    IsUnderline = false
                });
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.Breakpoint) {
                    Foreground = "#FFFFFF",
                    Background = "#99CC00",
                    IsBold = false,
                    IsItalic = false,
                    IsUnderline = false
                });
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.ExecutionLine) {
                    Foreground = "#FFFFFF",
                    Background = "#00CCFF",
                    IsBold = false,
                    IsItalic = false,
                    IsUnderline = false
                });
            theme.SyntaxTypeCollection.Add(
                new SyntaxType(SyntaxTypeEnum.Backtrace) {
                    Foreground = "#FFFFFF",
                    Background = "#FEA400",
                    IsBold = false,
                    IsItalic = false,
                    IsUnderline = false
                });
            return theme;
        }
		#endregion

		#region Obvilion theme
		private static EditorTheme ObvilionTheme() {
			EditorTheme theme = new EditorTheme("Obvilion", true);
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Character) {
					Foreground = "#D25252",
					Background = "#000000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Comment) {
					Foreground = "#C7DD0C",
					Background = "#000000",
					IsBold = false,
					IsItalic = true,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Identifier) {
					Foreground = "#BED6FF",
					Background = "#000000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Number) {
					Foreground = "#7FB347",
					Background = "#000000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Preprocessor) {
					Foreground = "#79ABFF",
					Background = "#000000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.ReservedWord) {
					Foreground = "#FFFFFF",
					Background = "#000000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Space) {
					Foreground = "#FFFFFF",
					Background = "#000000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.String) {
					Foreground = "#FFC600",
					Background = "#000000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Symbol) {
					Foreground = "#D9E577",
					Background = "#000000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.SelectedText) {
					Foreground = "#D0D0D0",
					Background = "#000000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.ErrorLine) {
					Foreground = "#FFFFFF",
					Background = "#FF2A55",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Breakpoint) {
					Foreground = "#FFFFFF",
					Background = "#808000",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.ExecutionLine) {
					Foreground = "#FFFFFF",
					Background = "#33CCCC",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			theme.SyntaxTypeCollection.Add(
				new SyntaxType(SyntaxTypeEnum.Backtrace) {
					Foreground = "#FFFFFF",
					Background = "#FEA400",
					IsBold = false,
					IsItalic = false,
					IsUnderline = false
				});
			return theme;
		}
		#endregion

	}
}
