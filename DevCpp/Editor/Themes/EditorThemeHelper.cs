using DevCpp.Models.Entities;
using ScintillaNET;
using System.Drawing;
using System.Linq;

namespace DevCpp.Editor.Themes {
    public class EditorThemeHelper {
        public static void ApplyFont(Scintilla editor, Font font) {
            editor.Styles[Style.Default].Font = font.Name;
            editor.Styles[Style.Default].Size = (int)font.Size;
            editor.Font = font;
        }

        public static void ResetTheme(Scintilla editor) {
            string font = editor.Styles[Style.Default].Font;
            int size = editor.Styles[Style.Default].Size;

            editor.StyleResetDefault();
            editor.Styles[Style.Default].Font = font;
            editor.Styles[Style.Default].Size = size;

            editor.Styles[Style.LineNumber].ForeColor = Color.Black; // Black & white are the default colors for no theme
            editor.Styles[Style.LineNumber].BackColor = ColorTranslator.FromHtml("#F0F0F0");

            editor.Styles[Style.Default].ForeColor = Color.Black; // Black & white are the default colors for no theme
            editor.Styles[Style.Default].BackColor = ColorTranslator.FromHtml("#FFFFFF");

            editor.StyleClearAll();
        }

        public static void ApplyTheme(Scintilla editor, EditorTheme theme) {
            // keep font and size
            string font = editor.Styles[Style.Default].Font;
            int size = editor.Styles[Style.Default].Size;

            editor.StyleResetDefault();
            editor.Styles[Style.Default].Font = font;
            editor.Styles[Style.Default].Size = size;

            editor.StyleClearAll();

            SyntaxType def = theme.SyntaxTypeCollection.FirstOrDefault(y => y.Type == SyntaxTypeEnum.Space);
            editor.Styles[Style.Default].ForeColor = ColorTranslator.FromHtml(def.Foreground);
            editor.Styles[Style.Default].BackColor = ColorTranslator.FromHtml(def.Background);

            editor.Styles[Style.LineNumber].ForeColor = Color.Black; // Black & white are the default colors for no theme
            editor.Styles[Style.LineNumber].BackColor = ColorTranslator.FromHtml("#F0F0F0");

            // set colors for all folding markers
            for (int i = 25; i <= 31; i++) {
                editor.Markers[i].SetForeColor(ColorTranslator.FromHtml("#F0F0F0"));
                editor.Markers[i].SetBackColor(Color.Black);
            }

            editor.SetFoldMarginColor(true, ColorTranslator.FromHtml("#F0F0F0"));
            editor.SetFoldMarginHighlightColor(true, ColorTranslator.FromHtml("#F0F0F0"));

            editor.Styles[Style.CallTip].BackColor = ColorTranslator.FromHtml("#FFFFE1");
            editor.Styles[Style.CallTip].ForeColor = Color.Black;

            foreach (SyntaxType st in theme.SyntaxTypeCollection) {
                switch (st.Type) {
                    case SyntaxTypeEnum.Space:
                        FormatDefaultDocument(editor, st);
                        break;
                    case SyntaxTypeEnum.Character:
                        FormatCharacter(editor, st);
                        break;
                    case SyntaxTypeEnum.Number:
                        FormatNumber(editor, st);
                        break;
                    case SyntaxTypeEnum.ReservedWord:
                        FormatReservedWord(editor, st);
                        break;
                    case SyntaxTypeEnum.String:
                        FormatString(editor, st);
                        break;
                    case SyntaxTypeEnum.Preprocessor:
                        FormatPreprocessor(editor, st);
                        break;
                    case SyntaxTypeEnum.Comment:
                        FormatComment(editor, st);
                        break;
                    case SyntaxTypeEnum.Identifier:
                        FormatIdentifier(editor, st);
                        break;
                    case SyntaxTypeEnum.Symbol:
                        FormatSymbol(editor, st);
                        break;
                    case SyntaxTypeEnum.SelectedText:
                        FormatSelectedText(editor, st);
                        break;
                    case SyntaxTypeEnum.ErrorLine:
                        FormatErrorLine(editor, st);
                        break;
                    case SyntaxTypeEnum.Breakpoint:
                        FormatBreakpoint(editor, st);
                        break;
                    case SyntaxTypeEnum.ExecutionLine:
                        FormatExecutionLine(editor, st);
                        break;
                    case SyntaxTypeEnum.Backtrace:
                        FormatBacktrace(editor, st);
                        break;
                    default:
                        break;
                }
            }

            // set keywords and lexer (C/C++)
            editor.SetKeywords(0, "asm auto bool break case catch cdecl char class const const_cast continue default delete do double dynamic_cast else enum explicit extern false " +
                "float for friend goto if inline int interface long mutable namespace new operator pascal private protected public register reinterpret_cast return short signed sizeof" +
                "static static_cast struct switch template this throw true try typedef typeid typename union unsigned using virtual void volatile wchar_t while");
            editor.SetKeywords(1, "__asm __automated __cdecl __classid __closure  __declspec __dispid __except __export __fastcall __finally __import __int16 __int32 __int64" +
                "__int8 __pascal __property __published __rtti __stdcall __thread __try _asm _cdecl _export _fastcall _import _pascal _stdcall");

            editor.SetKeywords(4, ""); // empty for now.
            editor.Lexer = Lexer.Cpp;

            // set properties
            editor.SetProperty("fold", "1");
            editor.SetProperty("fold.compact", "0");
            editor.AutomaticFold = (AutomaticFold.Show | AutomaticFold.Click | AutomaticFold.Change);
        }

        private static void FormatDefaultDocument(Scintilla editor, SyntaxType format) {
            editor.Styles[Style.Cpp.Default].ForeColor = ColorTranslator.FromHtml(format.Foreground);
            editor.Styles[Style.Cpp.Default].BackColor = ColorTranslator.FromHtml(format.Background);

            // setup preprocessor disabled section (+64)
            editor.Styles[Style.Cpp.Default + 64].ForeColor = Color.SlateGray;
            editor.Styles[Style.Cpp.Default + 64].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.Preprocessor + 64].ForeColor = Color.SlateGray;
            editor.Styles[Style.Cpp.Preprocessor + 64].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.PreprocessorComment + 64].ForeColor = Color.SlateGray;
            editor.Styles[Style.Cpp.PreprocessorComment + 64].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.Comment + 64].ForeColor = Color.SlateGray;
            editor.Styles[Style.Cpp.Comment + 64].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.CommentLine + 64].ForeColor = Color.SlateGray;
            editor.Styles[Style.Cpp.CommentLine + 64].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.CommentLineDoc + 64].ForeColor = Color.SlateGray;
            editor.Styles[Style.Cpp.CommentLineDoc + 64].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.PreprocessorCommentDoc + 64].ForeColor = Color.SlateGray;
            editor.Styles[Style.Cpp.PreprocessorCommentDoc + 64].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.Character + 64].ForeColor = Color.SlateGray;
            editor.Styles[Style.Cpp.Character + 64].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.Identifier + 64].ForeColor = Color.SlateGray;
            editor.Styles[Style.Cpp.Identifier + 64].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.Number + 64].ForeColor = Color.SlateGray;
            editor.Styles[Style.Cpp.Number + 64].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.Operator + 64].ForeColor = Color.SlateGray;
            editor.Styles[Style.Cpp.Operator + 64].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.Word + 64].ForeColor = Color.SlateGray;
            editor.Styles[Style.Cpp.Word + 64].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.Word2 + 64].ForeColor = Color.SlateGray;
            editor.Styles[Style.Cpp.Word2 + 64].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.String + 64].ForeColor = Color.SlateGray;
            editor.Styles[Style.Cpp.String + 64].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.StringEol + 64].ForeColor = Color.SlateGray;
            editor.Styles[Style.Cpp.StringEol + 64].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.Verbatim + 64].ForeColor = Color.SlateGray;
            editor.Styles[Style.Cpp.Verbatim + 64].BackColor = ColorTranslator.FromHtml(format.Background);

            editor.CaretForeColor = ColorTranslator.FromHtml(format.Foreground);
        }

        private static void FormatCharacter(Scintilla editor, SyntaxType format) {
            editor.Styles[Style.Cpp.Character].ForeColor = ColorTranslator.FromHtml(format.Foreground);
            editor.Styles[Style.Cpp.Character].BackColor = ColorTranslator.FromHtml(format.Background);
        }

        private static void FormatNumber(Scintilla editor, SyntaxType format) {
            editor.Styles[Style.Cpp.Number].ForeColor = ColorTranslator.FromHtml(format.Foreground);
            editor.Styles[Style.Cpp.Number].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.Number].Bold = format.IsBold;
            editor.Styles[Style.Cpp.Number].Italic = format.IsItalic;
        }

        private static void FormatIdentifier(Scintilla editor, SyntaxType format) {
            editor.Styles[Style.Cpp.Identifier].ForeColor = ColorTranslator.FromHtml(format.Foreground);
            editor.Styles[Style.Cpp.Identifier].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.Identifier].Bold = format.IsBold;
            editor.Styles[Style.Cpp.Identifier].Italic = format.IsItalic;
        }

        private static void FormatSymbol(Scintilla editor, SyntaxType format) {
            editor.Styles[Style.Cpp.Operator].ForeColor = ColorTranslator.FromHtml(format.Foreground);
            editor.Styles[Style.Cpp.Operator].BackColor = ColorTranslator.FromHtml(format.Background);
        }

        private static void FormatComment(Scintilla editor, SyntaxType format) {
            editor.Styles[Style.Cpp.Comment].ForeColor = ColorTranslator.FromHtml(format.Foreground);
            editor.Styles[Style.Cpp.Comment].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.Comment].Italic = format.IsItalic;
            editor.Styles[Style.Cpp.Comment].Bold = format.IsBold;
            editor.Styles[Style.Cpp.CommentLine].ForeColor = ColorTranslator.FromHtml(format.Foreground);
            editor.Styles[Style.Cpp.CommentLine].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.CommentLine].Italic = format.IsItalic;
            editor.Styles[Style.Cpp.CommentLine].Bold = format.IsBold;
            editor.Styles[Style.Cpp.CommentLineDoc].ForeColor = ColorTranslator.FromHtml(format.Foreground);
            editor.Styles[Style.Cpp.CommentLineDoc].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.CommentLineDoc].Italic = format.IsItalic;
            editor.Styles[Style.Cpp.CommentLineDoc].Bold = format.IsBold;
            editor.Styles[Style.Cpp.CommentDoc].ForeColor = ColorTranslator.FromHtml(format.Foreground);
            editor.Styles[Style.Cpp.CommentDoc].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.CommentDoc].Italic = format.IsItalic;
            editor.Styles[Style.Cpp.CommentDoc].Bold = format.IsBold;
            editor.Styles[Style.Cpp.CommentDocKeyword].ForeColor = ColorTranslator.FromHtml(format.Foreground);
            editor.Styles[Style.Cpp.CommentDocKeyword].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.CommentDocKeyword].Italic = format.IsItalic;
            editor.Styles[Style.Cpp.CommentDocKeyword].Bold = format.IsBold;
        }

        private static void FormatPreprocessor(Scintilla editor, SyntaxType format) {
            editor.Styles[Style.Cpp.Preprocessor].ForeColor = ColorTranslator.FromHtml(format.Foreground);
            editor.Styles[Style.Cpp.Preprocessor].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.Preprocessor].Bold = format.IsBold;
            editor.Styles[Style.Cpp.PreprocessorComment].ForeColor = ColorTranslator.FromHtml(format.Foreground);
            editor.Styles[Style.Cpp.PreprocessorComment].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.PreprocessorComment].Bold = format.IsBold;
            editor.Styles[Style.Cpp.PreprocessorCommentDoc].ForeColor = ColorTranslator.FromHtml(format.Foreground);
            editor.Styles[Style.Cpp.PreprocessorCommentDoc].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.PreprocessorCommentDoc].Bold = format.IsBold;
        }

        private static void FormatReservedWord(Scintilla editor, SyntaxType format) {
            editor.Styles[Style.Cpp.Word].ForeColor = ColorTranslator.FromHtml(format.Foreground);
            editor.Styles[Style.Cpp.Word].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.Word].Bold = format.IsBold;
            editor.Styles[Style.Cpp.Word].Italic = format.IsItalic;
            editor.Styles[Style.Cpp.Word2].ForeColor = ColorTranslator.FromHtml(format.Foreground);
            editor.Styles[Style.Cpp.Word2].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.Word2].Bold = format.IsBold;
            editor.Styles[Style.Cpp.Word2].Italic = format.IsItalic;

            // let's define also the brace matching colors
            editor.Styles[Style.BraceLight].ForeColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.BraceLight].BackColor = ColorTranslator.FromHtml(format.Foreground);
        }

        private static void FormatString(Scintilla editor, SyntaxType format) {
            editor.Styles[Style.Cpp.String].ForeColor = ColorTranslator.FromHtml(format.Foreground);
            editor.Styles[Style.Cpp.String].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.StringEol].ForeColor = ColorTranslator.FromHtml(format.Foreground);
            editor.Styles[Style.Cpp.StringEol].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Styles[Style.Cpp.StringRaw].ForeColor = ColorTranslator.FromHtml(format.Foreground);
            editor.Styles[Style.Cpp.StringRaw].BackColor = ColorTranslator.FromHtml(format.Background);
        }

        private static void FormatGutter(Scintilla editor, SyntaxType format) {
            editor.Margins[TextEditor.MARGIN_BOOKMARKS].BackColor = ColorTranslator.FromHtml(format.Background);
            editor.Margins[TextEditor.MARGIN_LINENUMBERS].BackColor = ColorTranslator.FromHtml(format.Background);
        }

        private static void FormatSelectedText(Scintilla editor, SyntaxType format) {
            editor.SetSelectionBackColor(true, ColorTranslator.FromHtml(format.Background));
            editor.SetSelectionForeColor(true, ColorTranslator.FromHtml(format.Foreground));

            // only valid for code sample on editor optons dialog
            editor.Markers[TextEditor.MARKER_SELECTEDTEXT_BACKGROUND].SetBackColor(ColorTranslator.FromHtml(format.Background));
            editor.Markers[TextEditor.MARKER_SELECTEDTEXT_BACKGROUND].SetForeColor(ColorTranslator.FromHtml(format.Foreground));
        }

        private static void FormatErrorLine(Scintilla editor, SyntaxType format) {
            editor.Markers[TextEditor.MARKER_ERRORLINE_BACKGROUND].SetBackColor(ColorTranslator.FromHtml(format.Background));
            editor.Markers[TextEditor.MARKER_ERRORLINE_BACKGROUND].SetForeColor(ColorTranslator.FromHtml(format.Foreground));
        }

        private static void FormatBreakpoint(Scintilla editor, SyntaxType format) {
            editor.Markers[TextEditor.MARKER_BREAKPOINT_SET_BACKGROUND].SetBackColor(ColorTranslator.FromHtml(format.Background));
            editor.Markers[TextEditor.MARKER_BREAKPOINT_SET_BACKGROUND].SetForeColor(ColorTranslator.FromHtml(format.Foreground));

            //editor.Markers[TextEditor.MARKER_BREAKPOINT_SET_IMAGE].DefineRgbaImage(ChangeColor(new Bitmap(Properties.Resources.breakpoint), ColorTranslator.FromHtml(format.Background)));
        }

        private static void FormatExecutionLine(Scintilla editor, SyntaxType format) {
            editor.Markers[TextEditor.MARKER_BACKTRACE_CURRENT_LINE_BACKGROUND].SetBackColor(ColorTranslator.FromHtml(format.Background));
            editor.Markers[TextEditor.MARKER_BACKTRACE_CURRENT_LINE_BACKGROUND].SetForeColor(ColorTranslator.FromHtml(format.Foreground));
        }

        private static void FormatBacktrace(Scintilla editor, SyntaxType format) {
            editor.Markers[TextEditor.MARKER_BACKTRACE_BACKGROUND].SetBackColor(ColorTranslator.FromHtml(format.Background));
            editor.Markers[TextEditor.MARKER_BACKTRACE_BACKGROUND].SetForeColor(ColorTranslator.FromHtml(format.Foreground));
        }

        private static Bitmap ChangeColor(Bitmap bitmap, Color color) {
            Color actualColor;
            Bitmap newBitmap = new Bitmap(bitmap.Width, bitmap.Height);
            for (int i = 0; i < bitmap.Width; i++) {
                for (int j = 0; j < bitmap.Height; j++) {
                    actualColor = bitmap.GetPixel(i, j);
                    if (actualColor.A > 150)
                        newBitmap.SetPixel(i, j, color);
                    else
                        newBitmap.SetPixel(i, j, actualColor);
                }
            }
            return newBitmap;
        }
    }
}