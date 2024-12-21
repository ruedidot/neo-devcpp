using AutocompleteMenuNS;
using DevCpp.Configuration;
using DevCpp.Editor.Themes;
using DevCpp.Models.Entities;
using DevCpp.Project.Entities;
using DevCpp.UI.Forms;
using DevCpp.Utils;
using ScintillaNET;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using UtfUnknown;
using static DevCpp.Editor.Breakpoint;

namespace DevCpp.Editor
{
    public class TextEditor
    {
        public static int MARKER_ERRORLINE_IMAGE = 12;
        public static int MARKER_ERRORLINE_BACKGROUND = 13;

        // only used for code sample on theme selection (editor options dialog)
        public static int MARKER_SELECTEDTEXT_IMAGE = 14;
        public static int MARKER_SELECTEDTEXT_BACKGROUND = 15;

        public static int MARKER_BREAKPOINT_SET_IMAGE = 16;
        public static int MARKER_BREAKPOINT_SET_BACKGROUND = 17;

        public static int MARKER_BACKTRACE_CURRENT_LINE_IMAGE = 18;
        public static int MARKER_BACKTRACE_CURRENT_LINE_BACKGROUND = 19;

        public static int MARKER_BACKTRACE_IMAGE = 20;
        public static int MARKER_BACKTRACE_BACKGROUND = 21;

        public static int MARKER_BREAKPOINT_INVALID_IMAGE = 22;
        public static int MARKER_BREAKPOINT_INVALID_BACKGROUND = 23;

        public static int MARKER_BREAKPOINT_IMAGE = 10;
        public static int MARKER_BREAKPOINT_BACKGROUND = 17;

        public static int MARGIN_BOOKMARKS = 1;
        public static int MARGIN_OTHER_SYMBOLS = 0; // error mark or breakpoints
        public static int MARGIN_CODE_FOLDING = 3;
        public static int MARGIN_LINENUMBERS = 2;

        public class Position
        {
            public int Line
            {
                get; set;
            }
            public int Column
            {
                get; set;
            }
        }

        public enum TextEditorMarkerEnum
        {
            None,
            Error,
            Breakpoint,
            Selection,
        }

        private Scintilla mScintilla;
        private AutocompleteMenuNS.AutocompleteMenu mAutoComplete;
        private ImageList mImageList; // for autocomplete

        private Control mParent;
        private Unit mUnit;
        private bool mModified;
        private Bookmark[] mBookmarks;
        private Bitmap[] mBitmaps;
        private CaretFormatEnum mInsertCaret;
        private CaretFormatEnum mOvertypeCaret;
        private bool mDoubleClickLine = false;
        private bool mAutoIndent;
        private bool mSmartTabs = false;
        private bool mBraceMatching;
        private int mLastPosition;
        private int mMarkedErrorLine = -1;
        private int mMarkedBreakpointLine = -1;
        private bool mCaretLineVisible = false;
        private bool mAutoWidth = false;

        // we need to map MarkerHandle from Scintilla and our breakpoint object, using the line number
        // breakpoint objects are already available in the Unit object
        private Dictionary<MarkerHandle, int> mBreakpointMarkers = new Dictionary<MarkerHandle, int>();

        private FileStream mFileStream;
        private StreamWriter mStreamWriter;

        private Utils.EncodingInfo mEncoding;

        public delegate void EditorTextChangeHandler(EditorTextNotificationEventArgs e);
        public event EditorTextChangeHandler EditorTextChanged;

        public delegate void EditorCaretPositionChangeHandler(KeyEventArgs e);
        public event EditorCaretPositionChangeHandler EditorCaretPositionChanged;

        public delegate void EditorMarginClickHandler(EditorMarginClickEventArgs e);
        public event EditorMarginClickHandler EditorMarginClicked;

        // incremental search reference
        private IncrementalSearchForm mIncrementalSearchForm;

        public TextEditor() : this(null, null)
        {
        }

        public TextEditor(Control parent, ContextMenuStrip contextMenu)
        {
            // create the Scintilla editor instance
            mScintilla = new Scintilla();
            mScintilla.BorderStyle = BorderStyle.None;

            // set properties
            mScintilla.SetProperty("fold", "1");
            mScintilla.SetProperty("fold.compact", "0");

            mImageList = new ImageList();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TextEditor));
            mImageList.TransparentColor = System.Drawing.Color.Transparent;
            mImageList.Images.Add("internal.png", Properties.Resources._internal);
            mImageList.Images.Add("userdefined.png", Properties.Resources.userdefined);

            if (parent != null && contextMenu != null)
            {
                mScintilla.ContextMenuStrip = contextMenu;
                mScintilla.Parent = parent;
                mParent = parent;
            }

            // set margins
            // bookmarks...
            mScintilla.Margins[MARGIN_BOOKMARKS].Type = MarginType.Symbol;
            mScintilla.Margins[MARGIN_BOOKMARKS].Width = 12;
            mScintilla.Margins[MARGIN_BOOKMARKS].Mask = 0x3FF;

            // line numbers...
            mScintilla.Margins[MARGIN_LINENUMBERS].Type = MarginType.Number;
            mScintilla.Margins[MARGIN_LINENUMBERS].Width = 32;

            // code folding
            mScintilla.Margins[MARGIN_CODE_FOLDING].Type = MarginType.Symbol;
            mScintilla.Margins[MARGIN_CODE_FOLDING].Mask = Marker.MaskFolders;
            mScintilla.Margins[MARGIN_CODE_FOLDING].Sensitive = true;
            mScintilla.Margins[MARGIN_CODE_FOLDING].Width = 12;

            mScintilla.Margins[MARGIN_OTHER_SYMBOLS].Type = MarginType.Symbol;
            mScintilla.Margins[MARGIN_OTHER_SYMBOLS].Width = 14;
            mScintilla.Margins[MARGIN_OTHER_SYMBOLS].Mask = 0x1FFFC00;
            mScintilla.Margins[MARGIN_OTHER_SYMBOLS].Sensitive = true; // sensitive for breakpoints

            mScintilla.Margins[4].Width = 0;

            // default values for brace matching
            mScintilla.Styles[Style.BraceLight].ForeColor = Color.White;
            mScintilla.Styles[Style.BraceLight].BackColor = Color.Black;

            // enable margin click
            mScintilla.MarginClick += TextEditorMarginClickEvent;

            mScintilla.CaretForeColor = Color.Black;

            mScintilla.PhasesDraw = Phases.Multiple;

            // initialize markers
            mScintilla.Markers[MARKER_ERRORLINE_IMAGE].Symbol = MarkerSymbol.RgbaImage;
            mScintilla.Markers[MARKER_ERRORLINE_IMAGE].DefineRgbaImage(new Bitmap(Properties.Resources.errorline));
            mScintilla.Markers[MARKER_ERRORLINE_IMAGE].SetForeColor(Color.White);
            mScintilla.Markers[MARKER_ERRORLINE_BACKGROUND].Symbol = MarkerSymbol.Background;
            mScintilla.Markers[MARKER_ERRORLINE_BACKGROUND].SetBackColor(Color.Red);
            mScintilla.Markers[MARKER_ERRORLINE_BACKGROUND].SetForeColor(Color.White);

            mScintilla.Markers[MARKER_BREAKPOINT_SET_IMAGE].Symbol = MarkerSymbol.RgbaImage;
            mScintilla.Markers[MARKER_BREAKPOINT_SET_IMAGE].DefineRgbaImage(new Bitmap(Properties.Resources.breakpointset));
            mScintilla.Markers[MARKER_BREAKPOINT_SET_IMAGE].SetForeColor(Color.White);
            mScintilla.Markers[MARKER_BREAKPOINT_SET_IMAGE].SetBackColor(Color.White);
            mScintilla.Markers[MARKER_BREAKPOINT_SET_IMAGE].SetAlpha(100);
            mScintilla.Markers[MARKER_BREAKPOINT_SET_BACKGROUND].Symbol = MarkerSymbol.Background;
            mScintilla.Markers[MARKER_BREAKPOINT_SET_BACKGROUND].SetBackColor(Color.Red);
            mScintilla.Markers[MARKER_BREAKPOINT_SET_BACKGROUND].SetForeColor(Color.Red);

            mScintilla.Markers[MARKER_BREAKPOINT_INVALID_IMAGE].Symbol = MarkerSymbol.RgbaImage;
            mScintilla.Markers[MARKER_BREAKPOINT_INVALID_IMAGE].DefineRgbaImage(new Bitmap(Properties.Resources.breakpointinvalid));
            mScintilla.Markers[MARKER_BREAKPOINT_INVALID_IMAGE].SetForeColor(Color.White);
            mScintilla.Markers[MARKER_BREAKPOINT_INVALID_IMAGE].SetBackColor(Color.White);
            mScintilla.Markers[MARKER_BREAKPOINT_INVALID_IMAGE].SetAlpha(100);
            mScintilla.Markers[MARKER_BREAKPOINT_INVALID_BACKGROUND].Symbol = MarkerSymbol.Background;
            mScintilla.Markers[MARKER_BREAKPOINT_INVALID_BACKGROUND].SetBackColor(Color.Red);
            mScintilla.Markers[MARKER_BREAKPOINT_INVALID_BACKGROUND].SetForeColor(Color.Red);

            mScintilla.Markers[MARKER_BREAKPOINT_IMAGE].Symbol = MarkerSymbol.RgbaImage;
            mScintilla.Markers[MARKER_BREAKPOINT_IMAGE].DefineRgbaImage(new Bitmap(Properties.Resources.breakpoint));
            mScintilla.Markers[MARKER_BREAKPOINT_IMAGE].SetForeColor(Color.White);
            mScintilla.Markers[MARKER_BREAKPOINT_IMAGE].SetBackColor(Color.White);
            mScintilla.Markers[MARKER_BREAKPOINT_IMAGE].SetAlpha(100);
            mScintilla.Markers[MARKER_BREAKPOINT_BACKGROUND].Symbol = MarkerSymbol.Background;
            mScintilla.Markers[MARKER_BREAKPOINT_BACKGROUND].SetBackColor(Color.Red);
            mScintilla.Markers[MARKER_BREAKPOINT_BACKGROUND].SetForeColor(Color.Red);

            mScintilla.Markers[MARKER_BACKTRACE_CURRENT_LINE_IMAGE].Symbol = MarkerSymbol.RgbaImage;
            mScintilla.Markers[MARKER_BACKTRACE_CURRENT_LINE_IMAGE].DefineRgbaImage(new Bitmap(Properties.Resources.activebreakpoint));
            mScintilla.Markers[MARKER_BACKTRACE_CURRENT_LINE_IMAGE].SetForeColor(Color.Aqua);
            mScintilla.Markers[MARKER_BACKTRACE_CURRENT_LINE_BACKGROUND].Symbol = MarkerSymbol.Background;
            mScintilla.Markers[MARKER_BACKTRACE_CURRENT_LINE_BACKGROUND].SetBackColor(Color.Aqua);
            mScintilla.Markers[MARKER_BACKTRACE_CURRENT_LINE_BACKGROUND].SetForeColor(Color.White);

            mScintilla.Markers[MARKER_BACKTRACE_IMAGE].Symbol = MarkerSymbol.RgbaImage;
            mScintilla.Markers[MARKER_BACKTRACE_IMAGE].DefineRgbaImage(new Bitmap(Properties.Resources.backtrace));
            mScintilla.Markers[MARKER_BACKTRACE_IMAGE].SetForeColor(Color.GreenYellow);
            mScintilla.Markers[MARKER_BACKTRACE_BACKGROUND].Symbol = MarkerSymbol.Background;
            mScintilla.Markers[MARKER_BACKTRACE_BACKGROUND].SetBackColor(Color.GreenYellow);
            mScintilla.Markers[MARKER_BACKTRACE_BACKGROUND].SetForeColor(Color.White);

            mScintilla.Markers[Marker.Folder].Symbol = MarkerSymbol.BoxPlus;
            mScintilla.Markers[Marker.FolderOpen].Symbol = MarkerSymbol.BoxMinus;
            mScintilla.Markers[Marker.FolderEnd].Symbol = MarkerSymbol.BoxPlusConnected;
            mScintilla.Markers[Marker.FolderMidTail].Symbol = MarkerSymbol.TCorner;
            mScintilla.Markers[Marker.FolderOpenMid].Symbol = MarkerSymbol.BoxMinusConnected;
            mScintilla.Markers[Marker.FolderSub].Symbol = MarkerSymbol.VLine;
            mScintilla.Markers[Marker.FolderTail].Symbol = MarkerSymbol.LCorner;

            // enable automatic folding
            mScintilla.AutomaticFold = (AutomaticFold.Show | AutomaticFold.Click | AutomaticFold.Change);

            // Fix ScintillaNET missing message (SCI_SETSELEOLFILLED = 2480)
            mScintilla.DirectMessage(2480, (IntPtr)1, IntPtr.Zero);
            mScintilla.ScrollWidth = 1000;

            // initialize bookmarks
            mBookmarks = new Bookmark[9]; // TODO: change 9 for a constant
            for (int i = 0; i < 9; i++)
            {
                mBookmarks[i] = null;
            }

            mBitmaps = new Bitmap[9];
            mBitmaps[0] = new Bitmap(Properties.Resources.bookmark1);
            mBitmaps[1] = new Bitmap(Properties.Resources.bookmark2);
            mBitmaps[2] = new Bitmap(Properties.Resources.bookmark3);
            mBitmaps[3] = new Bitmap(Properties.Resources.bookmark4);
            mBitmaps[4] = new Bitmap(Properties.Resources.bookmark5);
            mBitmaps[5] = new Bitmap(Properties.Resources.bookmark6);
            mBitmaps[6] = new Bitmap(Properties.Resources.bookmark7);
            mBitmaps[7] = new Bitmap(Properties.Resources.bookmark8);
            mBitmaps[8] = new Bitmap(Properties.Resources.bookmark9);

            mScintilla.CurrentPosition = 0;

            // TODO: change method name
            mScintilla.TextChanged += InternalEditorTextChanged;
            mScintilla.KeyDown += TextEditorKeyDownEvent;
            mScintilla.KeyUp += TextEditorKeyUpEvent;
            mScintilla.MouseClick += TextEditorMouseClickEvent;
            mScintilla.MouseDoubleClick += TextEditorMouseDoubleClickEvent;
            mScintilla.CharAdded += TextEditorCharAddedEvent;
            mScintilla.InsertCheck += TextEditorInsertCheckEvent;
            mScintilla.UpdateUI += TextEditorUpdateUIEvent;
            mScintilla.GotFocus += TextEditorGotFocusEvent;

            // default encoding (utf-8 for now)
            mEncoding = EncodingsHelper.GetEncoding(Encoding.UTF8.HeaderName);

            // preparing for inline watch... not read yet
            mScintilla.MouseDwellTime = 5000;
            mScintilla.DwellStart += delegate (object sender, DwellEventArgs e)
            {
                mScintilla.GetWordFromPosition(e.Position);
            };
        }

        private void TextEditorDeleteEvent(object sender, ModificationEventArgs e)
        {
            if (e.LinesAdded == 0 || mUnit.Breakpoints.Count == 0)
            {
                return;
            }

            foreach (var entry in mBreakpointMarkers.ToArray())
            {
                int line = mScintilla.MarkerLineFromHandle(entry.Key);
                int currentLine = entry.Value;
                Breakpoint breakpoint = mUnit.Breakpoints.Get(currentLine);
                
                // update the breakpoint line information if needed so this will reflect in all places/views
                if (line >= 0 && breakpoint != null)
                {
                    // update the breakpoint line number
                    breakpoint.Line = line + 1; // MarkerLineFromHandle return a zero-based line index;
                    
                    // and update the internal mapping
                    mBreakpointMarkers[entry.Key] = line + 1;
                }
                else
                {
                    // otherwise, we need to remove the breakpoint as it is now invalid
                    mUnit.Breakpoints.Remove(currentLine);
                }
            }
        }

        private void TextEditorInsertEvent(object sender, ModificationEventArgs e)
        {
            if (e.LinesAdded == 0 || mUnit.Breakpoints.Count == 0)
            {
                return;
            }

            foreach (var entry in mBreakpointMarkers.ToArray())
            {
                int line = mScintilla.MarkerLineFromHandle(entry.Key);
                int currentLine = entry.Value;
                Breakpoint breakpoint = mUnit.Breakpoints.Get(currentLine);

                // update the breakpoint line information if needed so this will reflect in all places/views
                if (line >= 0 && breakpoint != null)
                {
                    // update the breakpoint line number
                    breakpoint.Line = line + 1; // MarkerLineFromHandle return a zero-based line index;

                    // and update the internal mapping
                    mBreakpointMarkers[entry.Key] = line + 1;
                }
                else
                {
                    // otherwise, we need to remove the breakpoint as it is now invalid
                    mUnit.Breakpoints.Remove(currentLine);
                }
            }
        }

        private void TextEditorGotFocusEvent(object sender, EventArgs e)
        {
            EditorTextChanged?.Invoke(new EditorTextNotificationEventArgs(EditorTextNotificationEventArgs.EnumEditorEvent.Focused, mUnit, 0));
        }

        public void ClearSelection()
        {
            mScintilla.SetEmptySelection(mScintilla.CurrentPosition);
        }

        private void TextEditorKeyDownEvent(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
            {
                if (mSmartTabs)
                {
                    string line = mScintilla.Lines[mScintilla.CurrentLine].Text;

                    // process smart tab only if position is 0 on the current line
                    if (mScintilla.GetColumn(mScintilla.CurrentPosition) != 0)
                    {
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(line.Trim()))
                    {
                        int l = mScintilla.CurrentLine - 1;
                        while (l > 0)
                        {
                            if (string.IsNullOrWhiteSpace(mScintilla.Lines[l].Text))
                            {
                                l--;
                                continue;
                            }
                            char[] text = mScintilla.Lines[l].Text.ToCharArray();
                            // if first element is a char then no smart tab needed
                            if (Char.IsLetterOrDigit(text[0]))
                            {
                                return;
                            }

                            int i = 0;
                            do
                            {
                                i++;
                            } while (i < text.Length && !Char.IsLetterOrDigit(text[i]));

                            if (i == text.Length)
                            {
                                l--;
                                continue;
                            }

                            // replace '\t', if any, by current indentation size
                            int indent = 0;
                            for (int j = 0; j < i; j++)
                            {
                                if (text[j].Equals('\t'))
                                {
                                    indent += mScintilla.IndentWidth;

                                }
                                else
                                {
                                    indent++;
                                }
                            }
                            mScintilla.Lines[mScintilla.CurrentLine].Indentation = indent;
                            mScintilla.GotoPosition(mScintilla.CurrentPosition + indent);

                            e.Handled = true;
                            e.SuppressKeyPress = true;
                            break;
                        }
                    }
                }
            }
            else if (e.KeyCode == Keys.Escape)
            {
                // clear selection and...
                mScintilla.SetEmptySelection(mScintilla.CurrentPosition);

                // clear incremental search findings (indicator number 8)
                mScintilla.IndicatorCurrent = 8;
                mScintilla.IndicatorClearRange(0, mScintilla.TextLength);
            }
        }

        private void TextEditorUpdateUIEvent(object sender, UpdateUIEventArgs e)
        {
            if (!mBraceMatching)
            {
                return;
            }

            // check if we need to delete error line marker
            int currentLine = mScintilla.LineFromPosition(mScintilla.CurrentPosition);
            if (currentLine != mMarkedErrorLine)
            {
                uint mask = (uint)1 << MARKER_ERRORLINE_IMAGE;
                var line = mScintilla.Lines[mMarkedErrorLine];
                if ((line.MarkerGet() & mask) > 0)
                {
                    line.MarkerDelete(MARKER_ERRORLINE_IMAGE);
                    line.MarkerDelete(MARKER_ERRORLINE_BACKGROUND);
                    mScintilla.CaretLineVisible = mCaretLineVisible;
                    mMarkedErrorLine = -1;
                }
            }

            // Has the caret changed position?
            var caretPos = mScintilla.CurrentPosition;
            if (mLastPosition != caretPos)
            {
                mLastPosition = caretPos;
                var bracePos1 = -1;
                var bracePos2 = -1;

                // Is there a brace to the left or right?
                if (caretPos > 0 && IsBrace(mScintilla.GetCharAt(caretPos - 1)))
                {
                    bracePos1 = (caretPos - 1);
                }
                else if (IsBrace(mScintilla.GetCharAt(caretPos)))
                {
                    bracePos1 = caretPos;
                }

                if (bracePos1 >= 0)
                {
                    // Find the matching brace
                    bracePos2 = mScintilla.BraceMatch(bracePos1);
                    if (bracePos2 == Scintilla.InvalidPosition)
                    {
                        // no brace highlight for bad matching; maybe in the future
                        /* 
						mScintilla.BraceBadLight(bracePos1);
						mScintilla.HighlightGuide = 0;
						*/
                    }
                    else
                    {
                        mScintilla.BraceHighlight(bracePos1, bracePos2);
                        mScintilla.HighlightGuide = mScintilla.GetColumn(bracePos1);
                    }
                }
                else
                {
                    // Turn off brace matching
                    mScintilla.BraceHighlight(Scintilla.InvalidPosition, Scintilla.InvalidPosition);
                    mScintilla.HighlightGuide = 0;
                }
            }
        }

        private static bool IsBrace(int c)
        {
            switch (c)
            {
                case '(':
                case ')':
                case '[':
                case ']':
                case '{':
                case '}':
                case '<':
                case '>':
                    return true;
            }

            return false;
        }

        private void TextEditorMouseDoubleClickEvent(object sender, MouseEventArgs e)
        {
            if (mDoubleClickLine)
            {
                int position = mScintilla.CurrentPosition;
                if (position > 0)
                {
                    int line = mScintilla.LineFromPosition(position);
                    int start = mScintilla.Lines[line].Position;
                    int end = mScintilla.Lines[line].EndPosition;
                    mScintilla.SelectionStart = start;
                    mScintilla.SelectionEnd = end;
                }
            }
        }

        private void TextEditorInsertCheckEvent(object sender, InsertCheckEventArgs e)
        {
            if (!mAutoIndent)
            {
                return;
            }
            if ((e.Text.EndsWith("\r") || e.Text.EndsWith("\n")))
            {
                int startPos = mScintilla.Lines[mScintilla.LineFromPosition(mScintilla.CurrentPosition)].Position;
                int endPos = e.Position;
                string curLineText = mScintilla.GetTextRange(startPos, (endPos - startPos)); //Text until the caret so that the whitespace is always equal in every line.

                /*				Match indent = Regex.Match(curLineText, "^[ \\t]*");
								e.Text = (e.Text + indent.Value);
								if (Regex.IsMatch(curLineText, "{\\s*$")) {
									e.Text = e.Text + (mScintilla.UseTabs ? "\t" : new string(' ', mScintilla.TabWidth));
								}
				*/
                Match indent = Regex.Match(curLineText, "^[\\s]*");
                e.Text = e.Text + indent.Value;
                if (Regex.IsMatch(curLineText, "{\\s*$"))
                {
                    e.Text = e.Text + new string(' ', mScintilla.IndentWidth);
                }
            }
        }

        private void TextEditorCharAddedEvent(object sender, CharAddedEventArgs e)
        {
            if (!mAutoIndent)
            {
                return;
            }
            //The '}' char.
            if (e.Char == 125)
            {
                int curLine = mScintilla.LineFromPosition(mScintilla.CurrentPosition);

                if (mScintilla.Lines[curLine].Text.Trim() == "}")
                {
                    //Check whether the bracket is the only thing on the line.. For cases like "if() { }".
                    //SetIndent(_scintilla, curLine, GetIndent(_scintilla, curLine) - 4);
                    mScintilla.Lines[curLine].Indentation = mScintilla.Lines[curLine].Indentation - mScintilla.TabWidth;
                }
            }
        }

        void TextEditorMouseClickEvent(object sender, MouseEventArgs e)
        {
            if (EditorCaretPositionChanged != null)
            {
                EditorCaretPositionChanged(null);
            }
        }

        void TextEditorKeyUpEvent(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Insert)
            {
                // overtype key is already handled by the editor itself, we just need to notify the main form
                bool overtype = mScintilla.Overtype;
                ApplyCaretFormat(overtype == true ? CaretFormatEnum.Block : CaretFormatEnum.Line);
                if (EditorTextChanged != null)
                {
                    EditorTextChanged(new EditorTextNotificationEventArgs(overtype == true ?
                            EditorTextNotificationEventArgs.EnumEditorEvent.Overtype :
                            EditorTextNotificationEventArgs.EnumEditorEvent.Insert,
                            mUnit, 0));
                    return;
                }
            }
            if (EditorCaretPositionChanged != null)
            {
                EditorCaretPositionChanged(e);
            }
        }

        void TextEditorMarginClickEvent(object sender, MarginClickEventArgs e)
        {
            if (e.Margin == MARGIN_OTHER_SYMBOLS)
            {
                int line = mScintilla.LineFromPosition(e.Position);
                EditorMarginClicked?.Invoke(new EditorMarginClickEventArgs(mUnit, line + 1));
            }
        }

        void InternalEditorTextChanged(object sender, EventArgs e)
        {
            if (EditorTextChanged != null && mScintilla.Modified)
            {
                EditorTextChanged(new EditorTextNotificationEventArgs(EditorTextNotificationEventArgs.EnumEditorEvent.Modified, mUnit, 0));
                mModified = true;
            }

            if (mAutoWidth && mScintilla.Margins[MARGIN_LINENUMBERS].Width != 0)
            {
                int len = mScintilla.Lines.Count.ToString().Length;
                const int padding = 2;
                int pixels = mScintilla.TextWidth(Style.LineNumber, new string('9', len + 1)) + padding;
                mScintilla.Margins[MARGIN_LINENUMBERS].Width = 32;//pixels;
            }
        }

        public Unit Unit
        {
            get
            {
                return mUnit;
            }
            set
            {
                mUnit = value;
                mUnit.Markers.CollectionChanged += UnitMarkerCollectionChangedHandler;

                mAutoComplete = new AutocompleteMenu();
                mAutoComplete.Colors.SelectedBackColor = ColorTranslator.FromHtml("#C4D5FF");
                mAutoComplete.Colors.SelectedBackColor2 = ColorTranslator.FromHtml("#C4D5FF");
                mAutoComplete.Font = new Font("Segoe UI", 9);
                mAutoComplete.ImageList = mImageList;

                mAutoComplete.Enabled = mUnit.IsReadOnly ? false : true;
                mAutoComplete.AutoPopup = mUnit.IsReadOnly ? false : true;

                if (!mUnit.IsReadOnly)
                {
                    mAutoComplete.TargetControlWrapper = new ScintillaWrapper(mScintilla);
                    mAutoComplete.AllowsTabKey = true;
                }

                if (!mUnit.InProject)
                {
                    mScintilla.CurrentPosition = 0;
                    mScintilla.EmptyUndoBuffer();
                    mScintilla.SetSavePoint();
                }
            }
        }

        private void UnitMarkerCollectionChangedHandler(object sender, NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    foreach (UnitMarker marker in e.NewItems)
                    {
                        switch (marker.MarkerType)
                        {
                            case MarkerTypeEnum.InvalidBreakpoint:
                                ToggleBreakpoint(marker.Position.Line, false, true);
                                break;
                            case MarkerTypeEnum.BreakpointSet:
                                ToggleBreakpoint(marker.Position.Line, true, false);
                                break;
                            case MarkerTypeEnum.Breakpoint:
                                ToggleBreakpoint(marker.Position.Line, false);
                                break;
                            case MarkerTypeEnum.ExecutionFrame:
                                ToggleBackstackMarkerCurrentLine(marker.Position.Line);
                                break;
                            case MarkerTypeEnum.Backtrace:
                                ToggleBackstackMarker(marker.Position.Line);
                                break;
                            case MarkerTypeEnum.Error:
                                ToggleErrorLine(marker.Position.Line);
                                break;
                        }
                    }
                    break;

                case NotifyCollectionChangedAction.Remove:
                    foreach (UnitMarker marker in e.OldItems)
                    {
                        switch (marker.MarkerType)
                        {
                            case MarkerTypeEnum.InvalidBreakpoint:
                                ToggleBreakpoint(marker.Position.Line, false, true);
                                break;
                            case MarkerTypeEnum.BreakpointSet:
                                ToggleBreakpoint(marker.Position.Line, true, false);
                                break;
                            case MarkerTypeEnum.Breakpoint:
                                ToggleBreakpoint(marker.Position.Line, false, false);
                                break;
                            case MarkerTypeEnum.ExecutionFrame:
                                ToggleBackstackMarkerCurrentLine(marker.Position.Line);
                                break;
                            case MarkerTypeEnum.Backtrace:
                                ToggleBackstackMarker(marker.Position.Line);
                                break;
                            case MarkerTypeEnum.Error:
                                ToggleErrorLine(marker.Position.Line);
                                break;
                        }
                    }
                    break;
            }
        }

        public Point Location
        {
            get
            {
                return mScintilla.Location;
            }
        }

        public Size Size
        {
            get
            {
                return mScintilla.Size;
            }
        }

        internal void Reload(DevCpp.Utils.EncodingInfo encodingInfo)
        {
            Load(FileAccess.ReadWrite, FileShare.ReadWrite, encodingInfo);
        }

        public void Load(bool readOnly)
        {
            if (readOnly)
            {
                Load(FileAccess.Read, FileShare.Read);
            }
            else
            {
                Load();
            }

            // apply markers, if any
            foreach (UnitMarker marker in Unit.Markers)
            {
                if (marker.MarkerType == MarkerTypeEnum.ExecutionFrame)
                {
                    ToggleBackstackMarkerCurrentLine(marker.Position.Line);
                }
                else if (marker.MarkerType == MarkerTypeEnum.Backtrace)
                {
                    // TODO
                }
            }
        }

        public void ReadOnly(bool readOnly)
        {
            mScintilla.ReadOnly = readOnly;
        }

        private void Load(FileAccess fileAccess = FileAccess.ReadWrite, FileShare fileShare = FileShare.ReadWrite, DevCpp.Utils.EncodingInfo encodingInfo = null)
        {
            if (string.IsNullOrWhiteSpace(mUnit.Filename))
            {
                return;
            }

            // remove file change event before loading new content...
            mScintilla.TextChanged -= InternalEditorTextChanged;
            mScintilla.Insert -= TextEditorInsertEvent;
            mScintilla.Delete -= TextEditorDeleteEvent;
            mUnit.Bookmarks.CollectionChanged -= BookmarksCollectionChangedEventHandler;

            string filename = mUnit.FullPath;

            using (var fileStream = File.Open(filename, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite))
            {

                if (encodingInfo == null)
                { // auto detect
                    DetectionResult encoding = CharsetDetector.DetectFromStream(fileStream);
                    if (encoding.Detected == null || encoding.Details.Count == 0)
                    {
                        mEncoding = EncodingsHelper.GetEncoding(Encoding.UTF8.HeaderName);
                    }
                    else
                    {
                        // if it's us-ascii then probably (not sure) we can assume utf-8
                        if (encoding.Details[0].HasBOM == false && encoding.Details[0].Encoding.HeaderName.Equals("us-ascii"))
                        {
                            mEncoding = EncodingsHelper.GetEncoding(Encoding.UTF8.HeaderName);
                        }
                        else
                        {
                            mEncoding = EncodingsHelper.GetEncoding(encoding.Details[0].Encoding.HeaderName);

                            // fallback to utf-8
                            if (mEncoding == null)
                            {
                                mEncoding = EncodingsHelper.GetEncoding(Encoding.UTF8.HeaderName);
                            }
                        }
                    }
                }
                else
                {
                    mEncoding = encodingInfo;
                }

                fileStream.Position = 0;
                using (var streamReader = new StreamReader(fileStream, Encoding.GetEncoding(mEncoding.HeaderName)))
                {
                    string text = streamReader.ReadToEnd();
                    SetText(text);
                    mScintilla.CurrentPosition = 0;
                    mScintilla.ReadOnly = Unit.IsReadOnly;
                    mScintilla.EmptyUndoBuffer();
                    mScintilla.SetSavePoint();
                    mScintilla.TextChanged += InternalEditorTextChanged;
                    mScintilla.Insert += TextEditorInsertEvent;
                    mScintilla.Delete += TextEditorDeleteEvent;
                }
            }

            foreach (Bookmark bookmark in mUnit.Bookmarks)
            {
                int number = bookmark.Number;
                int line = bookmark.Line;

                mScintilla.Markers[number].Symbol = MarkerSymbol.RgbaImage;
                mScintilla.Markers[number].DefineRgbaImage(new Bitmap(mBitmaps[number])); // TODO: do we need to create a new Bitmap??

                Line textLine = mScintilla.Lines[line - 1];
                textLine.MarkerAdd(number);

                mBookmarks[number] = bookmark;
            }
            mUnit.Bookmarks.CollectionChanged += BookmarksCollectionChangedEventHandler;

            List<Breakpoint> invalidBreakpoints = new List<Breakpoint>();
            foreach (Breakpoint breakpoint in mUnit.Breakpoints)
            {
                // check if it is a valid breakpoint (filename max line number vs breakpoint line)
                int maxLines = mScintilla.Lines.Count;
                int line = breakpoint.Line;

                if (line > maxLines)
                {
                    // discard breakpoint
                    invalidBreakpoints.Add(breakpoint);
                    continue;
                }

                Line textLine = mScintilla.Lines[line - 1];

                // is it duplicated?
                uint mask = (uint)1 << MARKER_BREAKPOINT_IMAGE;
                if ((textLine.MarkerGet() & mask) > 0)
                {
                    invalidBreakpoints.Add(breakpoint);
                    continue;
                }

                if (breakpoint.State == BreakpointStateEnum.Invalid)
                {
                    textLine.MarkerAdd(MARKER_BREAKPOINT_INVALID_IMAGE);
                    textLine.MarkerAdd(MARKER_BREAKPOINT_BACKGROUND);
                }
                else if (breakpoint.State == BreakpointStateEnum.Created)
                {
                    textLine.MarkerAdd(MARKER_BREAKPOINT_SET_IMAGE);
                    textLine.MarkerAdd(MARKER_BREAKPOINT_BACKGROUND);
                }
                else if (breakpoint.State == BreakpointStateEnum.NotInitialized)
                {
                    // let's get the internal Scintilla handle so we can track breakpoint's line changes
                    // we only add not initialized breakpoint as after a debug session starts, units become read-only
                    MarkerHandle handle = textLine.MarkerAdd(MARKER_BREAKPOINT_IMAGE);
                    mBreakpointMarkers.Add(handle, breakpoint.Line);

                    textLine.MarkerAdd(MARKER_BREAKPOINT_BACKGROUND);
                }
            }

            // before setting up event, remove invalid breakpoints
            foreach (Breakpoint breakpoint in invalidBreakpoints)
            {
                mUnit.Breakpoints.Remove(breakpoint);
            }
        }

        public void Dispose()
        {
            mScintilla.TextChanged -= InternalEditorTextChanged;
            mScintilla.Insert -= TextEditorInsertEvent;
            mScintilla.Delete -= TextEditorDeleteEvent;

            mUnit.Bookmarks.CollectionChanged -= BookmarksCollectionChangedEventHandler;
            mUnit.Markers.CollectionChanged -= UnitMarkerCollectionChangedHandler;

            mUnit = null;
            mScintilla.Dispose();
        }

        private void BookmarksCollectionChangedEventHandler(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (Bookmark bookmark in e.NewItems)
                {
                    ToggleBookmark(bookmark);
                }
            }
            else if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                foreach (Bookmark bookmark in e.OldItems)
                {
                    ToggleBookmark(bookmark);
                }
            }
        }

        public void Save(bool force = false)
        {
            if (mModified == false && force == false)
            {
                return;
            }
            string text = GetText();
            string filename = mUnit.FullPath;
            mFileStream = File.Open(filename, FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite);
            mStreamWriter = new StreamWriter(mFileStream, Encoding.GetEncoding(mEncoding.HeaderName));
            mStreamWriter.Write(text);
            mStreamWriter.Flush();
            mScintilla.SetSavePoint();
            mModified = false;

            mStreamWriter.Close();
            mFileStream.Close();

            if (EditorTextChanged != null)
            {
                EditorTextChanged(new EditorTextNotificationEventArgs(
                    EditorTextNotificationEventArgs.EnumEditorEvent.Saved, mUnit, 0));
            }
        }

        public Utils.EncodingInfo GetEncoding()
        {
            return mEncoding;
        }

        public void SetFocus()
        {
            mParent.Select();
            mParent.Focus();
            mScintilla.Focus();
            mScintilla.Select();
        }

        public Control Owner
        {
            get
            {
                return mParent;
            }
            set
            {
                mParent = value;
                mParent.Controls.Add(mScintilla);
            }
        }

        public Scintilla RawHandle
        {
            get
            {
                return mScintilla;
            }
        }

        public bool IsModified()
        {
            return mScintilla.Modified;
        }

        public void SetText(string text, bool keepPosition = false)
        {
            if (keepPosition)
            {
                int firstLineVisible = mScintilla.FirstVisibleLine;
                mScintilla.Text = text;
                mScintilla.FirstVisibleLine = firstLineVisible;
            }
            else
            {
                mScintilla.Text = text;
            }
        }

        public string GetText()
        {
            return mScintilla.Text;
        }

        public bool IsEmptyLine(int line)
        {
            return mScintilla.Lines[line - 1].Length == 0 || mScintilla.Lines[line - 1].Text.Trim().Length == 0;
        }

        public Position GetCursorPosition()
        {
            int position = mScintilla.CurrentPosition;
            Position p = new Position();
            p.Column = mScintilla.GetColumn(position) + 1;
            p.Line = mScintilla.CurrentLine + 1;

            return p;
        }

        public void InsertText(string text, int position = -1)
        {
            if (!string.IsNullOrEmpty(text))
            {
                mScintilla.InsertText(mScintilla.CurrentPosition, text);
                if (position != -1) {
                    mScintilla.GotoPosition(mScintilla.CurrentPosition + position);
                }
                else {
                    mScintilla.GotoPosition(mScintilla.CurrentPosition + text.Length);
                }
                
            }
        }

        public void DeleteLine()
        {
            int position = mScintilla.CurrentPosition;
            if (position > 0)
            {
                int line = mScintilla.LineFromPosition(position);
                int start = mScintilla.Lines[line].Position;
                int length = mScintilla.Lines[line].Text.Length;
                mScintilla.DeleteRange(start, length);
            }
        }

        public void Delete()
        {
            // send a DEL keystroke to the component
            SendKeys.Send("{Delete}");
        }

        public void DuplicateLine()
        {
            int position = mScintilla.CurrentPosition;
            if (position > 0)
            {
                int line = mScintilla.LineFromPosition(position);
                mScintilla.InsertText(mScintilla.Lines[line].Position, mScintilla.Lines[line].Text);
            }
        }

        public void Comment()
        {
            // TODO: check for C or Cpp file type.
            int start = mScintilla.SelectionStart;
            int end = mScintilla.SelectionEnd;

            int ls = mScintilla.LineFromPosition(start);
            int le = mScintilla.LineFromPosition(end);

            if (ls == le)
            {
                int position = mScintilla.Lines[ls].Position;
                string line = mScintilla.Lines[ls].Text;
                char[] array = line.ToCharArray();
                int i = 0;
                for (i = 0; i < line.Length; i++)
                {
                    if (Char.IsWhiteSpace(array[i]) || Char.IsControl(array[i]))
                    {
                        continue;
                    }
                    break;
                }
                mScintilla.InsertText(position + i, "//");
            }
            else
            {
                if (mScintilla.Lines[le].Position == end)
                {
                    le--;
                }

                int min = -1;
                for (int j = ls; j <= le; j++)
                {
                    string line = mScintilla.Lines[j].Text;
                    if (string.IsNullOrEmpty(line.TrimStart(new char[] { '\t' }).Trim()))
                    {
                        continue;
                    }
                    char[] array = line.ToCharArray();
                    int i = 0;
                    for (i = 0; i < line.Length; i++)
                    {
                        if (Char.IsWhiteSpace(array[i]) || Char.IsControl(array[i]))
                        {
                            continue;
                        }
                        break;
                    }

                    if (min == -1)
                    {
                        min = i;
                    }
                    if (i < min)
                    {
                        min = i;
                    }
                }
                for (int k = ls; k <= le; k++)
                {
                    string line = mScintilla.Lines[k].Text;
                    if (string.IsNullOrEmpty(line.TrimStart(new char[] { '\t' }).Trim()))
                    {
                        continue;
                    }

                    int position = mScintilla.Lines[k].Position;
                    mScintilla.InsertText(position + min, "//");
                }
            }
        }

        public void Uncomment()
        {
            int start = mScintilla.SelectionStart;
            int end = mScintilla.SelectionEnd;

            int ls = mScintilla.LineFromPosition(start);
            int le = mScintilla.LineFromPosition(end);

            if (mScintilla.Lines[le].Position == end && start != end)
            {
                le--;
            }

            for (int j = ls; j <= le; j++)
            {
                int index = mScintilla.Lines[j].Text.IndexOf(@"//");
                if (index != -1)
                {
                    int len = mScintilla.Lines[j].Length;
                    int position = mScintilla.Lines[j].Position;
                    mScintilla.DeleteRange(position + index, 2);//. = mScintilla.Lines[j].Text.Remove(index, 2);
                }
            }
        }

        public void ToggleInlineComment()
        {
            if (!HasSelection())
            {
                return;
            }
            int start = mScintilla.SelectionStart;
            int end = mScintilla.SelectionEnd;

            string selectedText = mScintilla.SelectedText;

            if (selectedText.StartsWith("/*") && selectedText.EndsWith("*/"))
            {
                mScintilla.DeleteRange(end - 2, 2);
                mScintilla.DeleteRange(start, 2);
                mScintilla.SetEmptySelection(end - 4);
            }
            else
            {
                mScintilla.InsertText(end, "*/");
                mScintilla.InsertText(start, "/*");
                mScintilla.SetEmptySelection(end + 4);
            }
        }

        public void FoldAll()
        {
            mScintilla.FoldAll(FoldAction.Contract);
        }

        public void UnfoldAll()
        {
            mScintilla.FoldAll(FoldAction.Expand);
        }

        public bool CanPaste()
        {
            return mScintilla.CanPaste;
        }

        public void Paste()
        {
            if (mScintilla.CanPaste)
            {
                mScintilla.Paste();
            }
        }

        public bool CanCopy()
        {
            return !string.IsNullOrEmpty(mScintilla.SelectedText);
        }

        public void Copy()
        {
            // TODO: need to verify if we have a selected text somewhere
            mScintilla.Copy();
        }

        public void Cut()
        {
            // TODO: need to verify if we have a selected text somewhere
            mScintilla.Cut();
        }

        public void SelectAll()
        {
            mScintilla.SelectAll();
        }

        public bool CanUndo()
        {
            return mScintilla.CanUndo;
        }

        public void Undo()
        {
            if (mScintilla.CanUndo)
            {
                mScintilla.Undo();

                // check if we are back to original state
                if (!mScintilla.Modified)
                {
                    EditorTextChanged(new EditorTextNotificationEventArgs(EditorTextNotificationEventArgs.EnumEditorEvent.Restored, mUnit, 0));
                    mModified = false;
                }
            }
        }

        public bool CanRedo()
        {
            return mScintilla.CanRedo;
        }

        public void Redo()
        {
            if (mScintilla.CanRedo)
            {
                mScintilla.Redo();

                // check if we are back to original state
                if (!mScintilla.Modified)
                {
                    EditorTextChanged(new EditorTextNotificationEventArgs(EditorTextNotificationEventArgs.EnumEditorEvent.Restored, mUnit, 0));
                    mModified = false;
                }
            }
        }

        public bool HasSelection()
        {
            return !string.IsNullOrEmpty(mScintilla.SelectedText);
        }

        public string GetWordFromCursor()
        {
            int position = mScintilla.CurrentPosition;
            return mScintilla.GetWordFromPosition(position);
        }

        public LineCollection Lines
        {
            get
            {
                return mScintilla.Lines;
            }
        }

        public void GoToLine(int line)
        {
            mScintilla.Lines[line - 1].Goto();
            mScintilla.Lines[line - 1].EnsureVisible();
            mScintilla.Focus();
        }

        public void GoToPosition(int position)
        {
            mScintilla.GotoPosition(position);
            mScintilla.Focus();
        }

        public void ShowIncrementalSearch()
        {
            mIncrementalSearchForm = new IncrementalSearchForm();
            mIncrementalSearchForm.TextEditor = this;
            mIncrementalSearchForm.Show(RawHandle);
        }

        public bool FindNext(string text, bool caseSensitive, bool wholeWord, bool forward, bool selectedText, bool fromCursor)
        {
            return FindText(text, caseSensitive, wholeWord, forward, selectedText, fromCursor);
        }

        public bool IncrementalSearch(string text, bool forward, bool fromCursor)
        {
            // first, find all occurrences and mark them with the theme indicator style
            FindAll(text, false, false, false, true /* use indicators to highlight words */);

            // then, find the first ocurrence and select it
            return FindText(text, false, false, forward, false, fromCursor, true);
        }

        public List<FindInFilesMatch> FindAll(string text, bool caseSensitive, bool wholeWord, bool selectedText, bool useIndicators = false)
        {
            SearchFlags flags = SearchFlags.None;
            if (caseSensitive)
            {
                flags |= SearchFlags.MatchCase;
            }
            if (wholeWord)
            {
                flags |= SearchFlags.WholeWord;
            }

            List<FindInFilesMatch> results = new List<FindInFilesMatch>();
            if (string.IsNullOrWhiteSpace(text))
            {
                return results;
            }

            // Indicators 0-7 could be in use by a lexer
            // so we'll use indicator 8 to highlight words.
            const int NUM = 8;

            // Remove all uses of our indicator
            mScintilla.IndicatorCurrent = NUM;
            mScintilla.IndicatorClearRange(0, mScintilla.TextLength);

            // Update indicator appearance
            mScintilla.Indicators[NUM].Style = IndicatorStyle.FullBox;
            mScintilla.Indicators[NUM].Under = true;
            mScintilla.Indicators[NUM].ForeColor = ColorTranslator.FromHtml("#F6B94D");
            mScintilla.Indicators[NUM].OutlineAlpha = 0;
            mScintilla.Indicators[NUM].Alpha = 200;

            int targetEndWhenSelection = -1;
            if (selectedText)
            {
                mScintilla.TargetFromSelection();
                targetEndWhenSelection = mScintilla.TargetEnd;
            }
            else
            {
                mScintilla.TargetStart = 0;
                mScintilla.TargetEnd = mScintilla.TextLength;
            }
            mScintilla.SearchFlags = flags;
            while (mScintilla.SearchInTarget(text) != -1)
            {
                int line = mScintilla.LineFromPosition(mScintilla.TargetStart);
                string s = mScintilla.Lines[line].Text.TrimStart(new char[] { '\t', ' ' }); // this is just for a better display in the find results view
                results.Add(new FindInFilesMatch()
                {
                    Line = line + 1,
                    Column = mScintilla.GetColumn(mScintilla.TargetStart) + 1, // we need to add +1 to the column as first column starts at zero (0)
                    Position = mScintilla.TargetStart,
                    Filename = mUnit.FullPath,
                    Text = s.TrimEnd('\r', '\n')
                });

                if (useIndicators)
                {
                    // Mark the search results with the current indicator
                    mScintilla.IndicatorFillRange(mScintilla.TargetStart, mScintilla.TargetEnd - mScintilla.TargetStart);
                }

                mScintilla.TargetStart = mScintilla.TargetEnd;
                if (selectedText)
                {
                    mScintilla.TargetEnd = targetEndWhenSelection;
                }
                else
                {
                    mScintilla.TargetEnd = mScintilla.TextLength;
                }
            }
            return results;
        }

        public bool FindText(string text, bool caseSensitive, bool wholeWord, bool forward, bool selectedText, bool fromCursor, bool incremental = false)
        {
            SearchFlags flags = SearchFlags.None;
            int result = 0;
            if (caseSensitive)
            {
                flags |= SearchFlags.MatchCase;
            }
            if (wholeWord)
            {
                flags |= SearchFlags.WholeWord;
            }
            if (selectedText)
            {
                mScintilla.TargetFromSelection();
                result = mScintilla.SearchInTarget(text);
            }
            else
            {
                mScintilla.SearchFlags = flags;
                if (fromCursor)
                {
                    int start = mScintilla.CurrentPosition;
                    if (forward)
                    {
                        mScintilla.TargetStart = start;
                        mScintilla.TargetEnd = mScintilla.TextLength;
                        ;
                        result = mScintilla.SearchInTarget(text);
                    }
                    else
                    {
                        mScintilla.TargetStart = start - 1; // just to avoid find itself
                        mScintilla.TargetEnd = 0;
                        result = mScintilla.SearchInTarget(text);
                    }
                }
                else
                {
                    mScintilla.TargetStart = 0;
                    mScintilla.TargetEnd = mScintilla.TextLength;
                    result = mScintilla.SearchInTarget(text);
                }
            }

            if (result != -1)
            {
                mScintilla.ClearSelections();
                mScintilla.GotoPosition(mScintilla.TargetEnd);

                mScintilla.SelectionStart = mScintilla.TargetStart;
                mScintilla.SelectionEnd = mScintilla.TargetEnd;

                mScintilla.TargetStart = mScintilla.TargetEnd;
                mScintilla.TargetEnd = mScintilla.TextLength;
                return true;
            }
            return false;
        }

        public bool Replace(string from, string to, bool caseSensitive, bool wholeWord, bool forward = true, bool selectedText = false, bool fromCursor = false)
        {
            SearchFlags flags = SearchFlags.None;
            int result = 0;
            if (caseSensitive)
            {
                flags |= SearchFlags.MatchCase;
            }
            if (wholeWord)
            {
                flags |= SearchFlags.WholeWord;
            }

            int targetEndWhenSelection = -1;
            if (selectedText)
            {
                mScintilla.TargetFromSelection();
                targetEndWhenSelection = mScintilla.TargetEnd;
                result = mScintilla.SearchInTarget(from);
            }
            else
            {
                mScintilla.SearchFlags = flags;
                if (fromCursor)
                {
                    int start = mScintilla.CurrentPosition;
                    if (forward)
                    {
                        mScintilla.TargetStart = start;
                        mScintilla.TargetEnd = mScintilla.TextLength;
                        result = mScintilla.SearchInTarget(from);
                    }
                    else
                    {
                        mScintilla.TargetStart = start;
                        mScintilla.TargetEnd = 0;
                        result = mScintilla.SearchInTarget(from);
                    }
                }
                else
                {
                    mScintilla.TargetWholeDocument();
                    result = mScintilla.SearchInTarget(from);
                }
            }
            if (result != -1)
            {
                //mScintilla.ClearSelections();
                mScintilla.ReplaceTarget(to);

                if (selectedText)
                {
                    //mScintilla.Targ
                }
                else
                {
                    mScintilla.SelectionStart = mScintilla.TargetStart;
                    mScintilla.SelectionEnd = mScintilla.TargetEnd;

                    mScintilla.TargetStart = mScintilla.TargetEnd;
                    mScintilla.TargetEnd = mScintilla.TextLength;
                }
                return true;
            }
            return false;
        }

        public int ReplaceAll(string from, string to, bool caseSensitive, bool wholeWord, bool selectedText)
        {
            int i = 0;
            bool replaced = false;
            while (true)
            {
                replaced = Replace(from, to, caseSensitive, wholeWord, true, selectedText, false);
                if (replaced == false)
                {
                    break;
                }
                i++;
            }
            return i;
        }

        public void ClearErrorMarkers()
        {
            if (mMarkedErrorLine != -1)
            {
                Line line = mScintilla.Lines[mMarkedErrorLine];

                // check if marked line has already an error marker
                uint mask = (uint)1 << MARKER_ERRORLINE_IMAGE;
                if ((line.MarkerGet() & mask) > 0)
                {
                    line.MarkerDelete(MARKER_ERRORLINE_IMAGE);
                    line.MarkerDelete(MARKER_ERRORLINE_BACKGROUND);
                }
            }
        }

        public void ToggleErrorLine(int lineNumber)
        {
            Line line = mScintilla.Lines[mMarkedErrorLine];

            // avoid duplicate set error line marker
            if (mMarkedErrorLine != -1 && lineNumber - 1 != mMarkedErrorLine)
            {
                line.MarkerDelete(MARKER_ERRORLINE_IMAGE);
                line.MarkerDelete(MARKER_ERRORLINE_BACKGROUND);
            }
            // check if current line has already an error marker; if so, just return
            uint mask = (uint)1 << MARKER_ERRORLINE_IMAGE;
            if ((line.MarkerGet() & mask) > 0)
            {
                return;
            }

            // otherwise, set line marker; we need to disable caret line before
            mCaretLineVisible = mScintilla.CaretLineVisible;
            mScintilla.CaretLineVisible = false;
            line = mScintilla.Lines[lineNumber - 1];
            line.MarkerAdd(MARKER_ERRORLINE_IMAGE);
            line.MarkerAdd(MARKER_ERRORLINE_BACKGROUND);
            mMarkedErrorLine = lineNumber - 1;
        }

        public void ToggleBackstackMarkerCurrentLine(int lineNumber)
        {
            Line line = mScintilla.Lines[lineNumber - 1];

            // check if current line has already a backstack current line marker; if so, remove it and return
            uint mask = (uint)1 << MARKER_BACKTRACE_CURRENT_LINE_IMAGE;
            if ((line.MarkerGet() & mask) > 0)
            {
                line.MarkerDelete(MARKER_BACKTRACE_CURRENT_LINE_IMAGE);
                line.MarkerDelete(MARKER_BACKTRACE_CURRENT_LINE_BACKGROUND);

                // check if we have a previous breakpoint marker set
                if (mUnit.Breakpoints.Contains(lineNumber))
                {
                    // if so, then restore
                    line.MarkerAdd(MARKER_BREAKPOINT_SET_IMAGE);
                    line.MarkerAdd(MARKER_BREAKPOINT_SET_BACKGROUND);
                }
                return;
            }

            // set backstack current line marker
            line.MarkerAdd(MARKER_BACKTRACE_CURRENT_LINE_IMAGE);
            line.MarkerAdd(MARKER_BACKTRACE_CURRENT_LINE_BACKGROUND);

            // here we delete the breakpoint marker to avoid overlapping by the backtrace current line marker; we will restore it later
            line.MarkerDelete(MARKER_BREAKPOINT_SET_IMAGE);
            line.MarkerDelete(MARKER_BREAKPOINT_SET_BACKGROUND);

            line.MarkerDelete(MARKER_BREAKPOINT_IMAGE);
            line.MarkerDelete(MARKER_BREAKPOINT_SET_BACKGROUND);

            line.MarkerDelete(MARKER_BREAKPOINT_INVALID_IMAGE);
            line.MarkerDelete(MARKER_BREAKPOINT_SET_BACKGROUND);

            // force line number position
            GoToLine(lineNumber);
        }

        private void ToggleBackstackMarker(int lineNumber)
        {
            Line line = mScintilla.Lines[lineNumber - 1];

            // check if current line has already a backstack marker; if so, remove it and return
            uint mask = (uint)1 << MARKER_BACKTRACE_IMAGE;
            if ((line.MarkerGet() & mask) > 0)
            {
                line.MarkerDelete(MARKER_BACKTRACE_IMAGE);
                line.MarkerDelete(MARKER_BACKTRACE_BACKGROUND);

                // check if we have a previous breakpoint marker set
                if (mUnit.Breakpoints.Contains(lineNumber))
                {
                    // if so, then restore
                    line.MarkerAdd(MARKER_BREAKPOINT_SET_IMAGE);
                    line.MarkerAdd(MARKER_BREAKPOINT_SET_BACKGROUND);
                }
                return;
            }

            // set line marker
            line.MarkerAdd(MARKER_BACKTRACE_IMAGE);
            line.MarkerAdd(MARKER_BACKTRACE_BACKGROUND);

            // here we delete the breakpoint marker to avoid overlapping by the backtrace current line marker; we will restore it later
            line.MarkerDelete(MARKER_BREAKPOINT_SET_IMAGE);
            line.MarkerDelete(MARKER_BREAKPOINT_SET_BACKGROUND);

            // force line number position
            GoToLine(lineNumber);
        }

        private void ToggleBreakpoint(int lineNumber, bool active = false, bool invalid = false)
        {
            // check for empty line
            Line line = mScintilla.Lines[lineNumber - 1];

            uint mask;

            // check if current line has already a breakpoint marker; if so, remove it and return
            mask = (uint)1 << MARKER_BREAKPOINT_SET_IMAGE;
            if ((line.MarkerGet() & mask) > 0)
            {
                line.MarkerDelete(MARKER_BREAKPOINT_SET_IMAGE);
                line.MarkerDelete(MARKER_BREAKPOINT_SET_BACKGROUND);
                return;
            }

            mask = (uint)1 << MARKER_BREAKPOINT_INVALID_IMAGE;
            if ((line.MarkerGet() & mask) > 0)
            {
                line.MarkerDelete(MARKER_BREAKPOINT_INVALID_IMAGE);
                line.MarkerDelete(MARKER_BREAKPOINT_BACKGROUND);
                return;
            }

            mask = (uint)1 << MARKER_BREAKPOINT_IMAGE;
            if ((line.MarkerGet() & mask) > 0)
            {
                line.MarkerDelete(MARKER_BREAKPOINT_IMAGE);

                var markerHandle = mBreakpointMarkers.FirstOrDefault(h => h.Value == lineNumber);
                if (markerHandle.Key != null)
                {
                    mBreakpointMarkers.Remove((MarkerHandle)markerHandle.Key);
                }

                line.MarkerDelete(MARKER_BREAKPOINT_BACKGROUND);
                return;
            }

            if (active)
            {
                // otherwise, set line marker
                line.MarkerAdd(MARKER_BREAKPOINT_SET_IMAGE);
                line.MarkerAdd(MARKER_BREAKPOINT_SET_BACKGROUND);
            }
            else if (invalid)
            {
                line.MarkerAdd(MARKER_BREAKPOINT_INVALID_IMAGE);
                line.MarkerAdd(MARKER_BREAKPOINT_BACKGROUND);
            }
            else
            {
                // otherwise, set line marker
                MarkerHandle handle = line.MarkerAdd(MARKER_BREAKPOINT_IMAGE);
                mBreakpointMarkers.Add(handle, lineNumber);

                line.MarkerAdd(MARKER_BREAKPOINT_BACKGROUND);
            }
        }

        public List<Bookmark> GetBookmarks()
        {
            List<Bookmark> b = new List<Bookmark>();
            for (int i = 0; i < mBookmarks.Length; i++)
            {
                if (mBookmarks[i] != null)
                {
                    b.Add(new Bookmark(i, mBookmarks[i].Number));
                }
                else
                {
                    b.Add(new Bookmark(i, -1));
                }
            }
            return b;
        }

        public void ToggleBookmark(Bookmark bookmark)
        {
            if (bookmark != null && (bookmark.Number < 0 || bookmark.Number >= 9))
            {
                return;
            }
            int number = bookmark.Number;

            if (mBookmarks[number] == null)
            {
                mScintilla.Markers[number].Symbol = MarkerSymbol.RgbaImage;
                mScintilla.Markers[number].DefineRgbaImage(new Bitmap(mBitmaps[number])); // TODO: do we need to create a new Bitmap??

                Line line = mScintilla.Lines[mScintilla.CurrentLine];
                line.MarkerAdd(number);

                mBookmarks[number] = bookmark;
            }
            else
            {
                if (bookmark != null)
                {
                    int line = bookmark.Line;
                    if (line != -1)
                    {
                        mScintilla.Lines[line - 1].MarkerDelete(number);
                        mBookmarks[number] = null;
                    }
                }
            }
        }

        public void GotoBookmark(int number)
        {
            if (number < 0 || number >= 9)
            {
                return;
            }
            if (mBookmarks[number] == null)
            {
                return;
            }
            int line = mBookmarks[number].Line;
            GoToLine(line);
        }

        public void SetHighlightCurrentLine(bool show)
        {
            mScintilla.CaretLineVisible = show;
        }

        public void SetHighlightCurrentLineColor(Color color)
        {
            mScintilla.CaretLineBackColor = color;
        }

        public void ShowMatchBraces(bool show)
        {
            mBraceMatching = show;
        }

        public void SetTabSize(int size)
        {
            mScintilla.TabWidth = size;
        }

        public void SetIndentSize(int size)
        {
            mScintilla.IndentWidth = size;
        }

        public void UseTabCharacter(bool useTabs)
        {
            mScintilla.UseTabs = useTabs;
        }

        public void SetSmartTab(bool smartTab)
        {
            mSmartTabs = smartTab;
        }

        public void BackspaceUnindents(bool bsUnindents)
        {
            var backspaceUnindents = (bsUnindents ? new IntPtr(1) : IntPtr.Zero);
            mScintilla.DirectMessage(2262 /*SCI_SETBACKSPACEUNINDENTS*/, backspaceUnindents, IntPtr.Zero);
        }

        public void ShowHiddenLineCharacters(bool showHiddenLineCharacters)
        {
            mScintilla.ViewWhitespace = showHiddenLineCharacters ? WhitespaceMode.VisibleAlways : WhitespaceMode.Invisible;
        }

        public void AutoIndent(bool autoIndent)
        {
            mAutoIndent = autoIndent;
        }

        public void SetGutter(bool visible, bool codeFolding, bool lineNumbers)
        {
            // bookmarks margin is always visible, at least for now
            // and error markers margin is always visible too
            mScintilla.Margins[MARGIN_LINENUMBERS].Width = lineNumbers ? 32 /* fixed width */ : 0;
            mScintilla.Margins[MARGIN_CODE_FOLDING].Width = codeFolding ? 12 /* fixed width */ : 0;
        }

        public void SetGutterFont(Font font)
        {
            mScintilla.Styles[Style.LineNumber].Font = font.Name;
            mScintilla.Styles[Style.LineNumber].SizeF = font.Size;
        }

        public void SetLineNumbers(bool show)
        {
            mAutoWidth = true;
            if (show && mAutoWidth)
            {
                int len = mScintilla.Lines.Count.ToString().Length;
                const int padding = 2;
                int pixels = mScintilla.TextWidth(Style.LineNumber, new string('9', len + 1)) + padding;
                mScintilla.Margins[MARGIN_LINENUMBERS].Width = 32;//pixels;
                return;
            }
            else
            {
                mScintilla.Margins[MARGIN_LINENUMBERS].Width = 0;
            }
        }

        public void ShowRightMargin(bool show, int column, Color color)
        {
            mScintilla.EdgeMode = show == true ? ScintillaNET.EdgeMode.Line :
                                                                            ScintillaNET.EdgeMode.None;
            mScintilla.EdgeColor = color;
            mScintilla.EdgeColumn = column;
        }

        public void SetCursorPastEof(bool cursorPastEof)
        {
            mScintilla.EndAtLastLine = !cursorPastEof;
        }

        public void SetCodeCompletion(bool enable, List<string> items)
        {
            if (mUnit.IsReadOnly)
            {
                return;
            }
            if (enable == false)
            { // disable auto-complete
                mAutoComplete.AutoPopup = false;
                mAutoComplete.SetAutocompleteItems(new string[] { });
                return;
            }

            // otherwise, make sure the auto popup is enabled
            mAutoComplete.AutoPopup = true;

            List<AutocompleteItem> autoCompleteItems = new List<AutocompleteItem>();

            foreach (var item in DefaultCodeCompletionCollection.GetDefaultCodeCompletionCollection())
            {
                autoCompleteItems.Add(new AutocompleteItem(item) { ImageIndex = 0 });
            }

            if (items != null)
            {
                foreach (var item in items)
                {
                    autoCompleteItems.Add(new AutocompleteItem(item) { ImageIndex = 1 });
                }
            }

            mAutoComplete.SetAutocompleteItems(autoCompleteItems.OrderBy(w => w.Text).ToList<AutocompleteItem>());
        }

        public void SetTextFont(Font font)
        {
            mScintilla.Lexer = Lexer.Cpp;
            mScintilla.Styles[32].Font = font.Name;
            mScintilla.Styles[34].Font = font.Name;
            mScintilla.Styles[35].Font = font.Name;
            mScintilla.Styles[Style.Default].Font = font.Name;
            mScintilla.Styles[Style.Default].Size = (int)font.Size;
            mScintilla.Styles[Style.Cpp.Default].Font = font.Name;
            mScintilla.Styles[Style.Default].Font = font.Name;
            mScintilla.Styles[Style.Cpp.Number].Font = font.Name;
            mScintilla.Styles[Style.Cpp.Word].Font = font.Name;
            mScintilla.Styles[Style.Cpp.Word2].Font = font.Name;
            mScintilla.Styles[Style.Cpp.String].Font = font.Name;
            mScintilla.Styles[Style.Cpp.Character].Font = font.Name;
            mScintilla.Styles[Style.Cpp.Uuid].Font = font.Name;
            mScintilla.Styles[Style.Cpp.Preprocessor].Font = font.Name;
            mScintilla.Styles[Style.Cpp.Operator].Font = font.Name;
            mScintilla.Styles[Style.Cpp.Identifier].Font = font.Name;
            mScintilla.Styles[Style.Cpp.StringEol].Font = font.Name;
            mScintilla.Styles[Style.Cpp.Verbatim].Font = font.Name;
            mScintilla.Styles[Style.Cpp.Regex].Font = font.Name;
            mScintilla.Styles[Style.Cpp.Comment].Font = font.Name;
            mScintilla.Styles[Style.Cpp.CommentLine].Font = font.Name;
            mScintilla.Styles[Style.Cpp.CommentLineDoc].Font = font.Name;
            mScintilla.Font = font;
        }

        public void SetOvertype(bool overtype)
        {
            mScintilla.Overtype = overtype;
            ApplyCaretFormat(overtype == true ? CaretFormatEnum.Block : CaretFormatEnum.Line);
        }

        public void SetCaretFormat(CaretFormatEnum insert, CaretFormatEnum overtype)
        {
            mInsertCaret = insert;
            mOvertypeCaret = overtype;
            ApplyCaretFormat(insert);
        }

        private void ApplyCaretFormat(CaretFormatEnum caret)
        {
            switch (caret)
            {
                case CaretFormatEnum.Block:
                    mScintilla.CaretStyle = CaretStyle.Block;
                    break;
                case CaretFormatEnum.Invisible:
                    mScintilla.CaretStyle = CaretStyle.Invisible;
                    break;
                case CaretFormatEnum.Line:
                    mScintilla.CaretStyle = CaretStyle.Line;
                    break;
                default:
                    mScintilla.CaretStyle = CaretStyle.Line;
                    break;
            }
        }

        public void SetTheme(EditorTheme theme)
        {
            if (theme == null)
            {
                EditorThemeHelper.ResetTheme(mScintilla);
            }
            else
            {
                EditorThemeHelper.ApplyTheme(mScintilla, theme);

                SyntaxType space = (SyntaxType)theme.SyntaxTypeCollection.First(s => s.Type == SyntaxTypeEnum.Space);
                SyntaxType character = (SyntaxType)theme.SyntaxTypeCollection.First(s => s.Type == SyntaxTypeEnum.Character);

                mAutoComplete.Colors.BackColor = ColorTranslator.FromHtml(space.Background);
                mAutoComplete.Colors.ForeColor = ColorTranslator.FromHtml(character.Foreground);
            }
        }

        public void SetPreprocessorDefinitions(string[] definitions)
        {
            if (definitions == null)
            {
                return;
            }

            StringBuilder sb = new StringBuilder();
            foreach (string define in definitions)
            {
                sb.Append(define).Append(" ");
            }
            mScintilla.SetKeywords(4, sb.ToString());
        }
    }
}
