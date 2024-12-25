using DevCpp.Models.Entities;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.Serialization;

namespace DevCpp.Configuration {
	[DataContract(Namespace = "")]
	[Serializable()]
	public class Editor : INotifyPropertyChanged {
		private bool mAutoIndent = true;
		private bool mInsertMode = true;
		private bool mUseTabs = true;
		private bool mSmartTabs = false;
		private int mTabSize = 2;
		private int mIndentSize = 2;
		private bool mBackspaceUnindents = true;
		private bool mShowHiddenLineCharacters = false;
		private CaretFormatEnum mInsertCaret = CaretFormatEnum.Line;
		private CaretFormatEnum mOverwriteCaret = CaretFormatEnum.Block;

		private RightMargin mRightMargin = new RightMargin();

		private bool mSyntaxHighlight = true;
		private string mSyntaxExtensions = ".c;.cpp;.h;.hpp;.cc;.cxx;.cp;.hp;.rh;";
		private bool mHighlightCurrentLine = false;
		private string mCurrentLineColor = "#000000";
		private bool mMatchBraces = true;

		private string mFontFamily = "Courier New";
		private float mFontSize = 8;
		private Gutter mGutter = new Gutter();
		private bool mUseDefaultCode;
		private string mDefaultCode;
		private string mTheme = "Classic";
		private Collection<EditorTheme> mThemes = new Collection<EditorTheme>();

		private bool mUseCodeCompletion = true;
		private string mCodeCompletionWords = string.Empty;

		private CodeFormatting mCodeFormatting;

		private Collection<EditorTheme> mThemes = new Collection<EditorTheme>();
    private Collection<CodeSnippet> mCodeSnippets = new Collection<CodeSnippet>();

		private AutoSave mAutoSave;

    [field: NonSerialized()]
		public event PropertyChangedEventHandler PropertyChanged;

		public Editor() {
		}

		[DataMember()]
		public bool AutoIndent {
			get {
				return mAutoIndent;
			}
			set {
				mAutoIndent = value;
			}
		}

		[DataMember()]
		public bool InsertModeAtStart {
			get {
				return mInsertMode;
			}
			set {
				mInsertMode = value;
			}
		}

		[DataMember()]
		public bool UseTabs {
			get {
				return mUseTabs;
			}
			set {
				mUseTabs = value;
			}
		}

		[DataMember()]
		public bool SmartTab {
			get {
				return mSmartTabs;
			}
			set {
				mSmartTabs = value;
			}
		}

		[DataMember()]
		public int TabSize {
			get {
				return mTabSize;
			}
			set {
				mTabSize = value;
			}
		}

		[DataMember()]
		public int IndentSize {
			get {
				return mIndentSize;
			}
			set {
				mIndentSize = value;
			}
		}

		[DataMember()]
		public bool BackspaceUnindents {
			get {
				return mBackspaceUnindents;
			}
			set {
				mBackspaceUnindents = value;
			}
		}

		[DataMember()]
		public bool ShowHiddenLineCharacters {
			get {
				return mShowHiddenLineCharacters;
			}
			set {
				mShowHiddenLineCharacters = value;
			}
		}

		[DataMember()]
		public CaretFormatEnum InsertCaret {
			get {
				return mInsertCaret;
			}
			set {
				mInsertCaret = value;
			}
		}

		[DataMember()]
		public CaretFormatEnum OverwriteCaret {
			get {
				return mOverwriteCaret;
			}
			set {
				mOverwriteCaret = value;
			}
		}

		[DataMember()]
		public RightMargin RightMargin {
			get {
				return mRightMargin;
			}
			set {
				mRightMargin = value;
			}
		}

		[DataMember()]
		public bool SyntaxHighlighting {
			get {
				return mSyntaxHighlight;
			}
			set {
				mSyntaxHighlight = value;
			}
		}

		[DataMember()]
		public string SyntaxHighlightingExtensions {
			get {
				return mSyntaxExtensions;
			}
			set {
				mSyntaxExtensions = value;
				RaisePropertyChanged("SyntaxHighlightingExtensions");
			}
		}

		[DataMember()]
		public bool HighlightCurrentLine {
			get {
				return mHighlightCurrentLine;
			}
			set {
				mHighlightCurrentLine = value;
			}
		}

		[DataMember()]
		public string CurrentLineColor {
			get {
				return mCurrentLineColor;
			}
			set {
				mCurrentLineColor = value;
				RaisePropertyChanged("CurrentLineColor");
			}
		}

		[DataMember()]
		public bool MatchBraces {
			get {
				return mMatchBraces;
			}
			set {
				mMatchBraces = value;
			}
		}

		[DataMember(EmitDefaultValue = true)]
		public string EditorFont {
			get {
				return mFontFamily;
			}
			set {
				mFontFamily = value;
			}
		}

		[DataMember()]
		public float EditorFontSize {
			get {
				return mFontSize;
			}
			set {
				mFontSize = value;
			}
		}

		[DataMember()]
		public Gutter Gutter {
			get {
				return mGutter;
			}
			set {
				mGutter = value;
			}
		}

		[DataMember()]
		public bool UseDefaultCode {
			get {
				return mUseDefaultCode;
			}
			set {
				mUseDefaultCode = value;
			}
		}

		[DataMember(EmitDefaultValue = false)]
		public string DefaultCode {
			get {
				return mDefaultCode;
			}
			set {
				mDefaultCode = value;
				RaisePropertyChanged("DefaultCode");
			}
		}

		[DataMember()]
		public bool CodeCompletion {
			get {
				return mUseCodeCompletion;
			}
			set {
				mUseCodeCompletion = value;
			}
		}

		[DataMember()]
		public string CodeCompletionWords {
			get {
				return mCodeCompletionWords;
			}
			set {
				mCodeCompletionWords = value;
				RaisePropertyChanged("CodeCompletionWords");
			}
		}

		[DataMember()]
		public string Theme {
			get {
				return mTheme;
			}
			set {
				mTheme = value;
			}
		}

		[DataMember(Name = "Themes")]
		public Collection<EditorTheme> Themes {
			get {
				return mThemes;
			}
			set {
				mThemes = value;
			}
		}

        [DataMember(Name = "CodeSnippets", EmitDefaultValue = true)]
        public Collection<CodeSnippet> CodeSnippets {
            get {
                return mCodeSnippets;
            }
            set {
                mCodeSnippets = value;
            }
        }

        [DataMember()]
		public CodeFormatting CodeFormatting {
			get {
				return mCodeFormatting;
			}
			set {
				mCodeFormatting = value;
			}
		}

		[DataMember()]
		public AutoSave AutoSave {
			get {
				return mAutoSave;
			}
			set {
				mAutoSave = value;
			}
		}

		private void RaisePropertyChanged(string propertyName) {
			var handler = PropertyChanged;
			if (handler != null) {
				handler(this, new PropertyChangedEventArgs(propertyName));
			}
		}

		[OnDeserializing()]
		private void OnDeserializing(StreamingContext context) {
			if (String.IsNullOrWhiteSpace(mFontFamily)) {
				mFontFamily = "Courier New";
				mFontSize = 8;
			}
			if (mRightMargin == null) {
				mRightMargin = new RightMargin();
			}
			if (String.IsNullOrWhiteSpace(mSyntaxExtensions)) {
				mSyntaxExtensions = ".c;.cpp;.h;.hpp;.cc;.cxx;.cp;.hp;.rh;.rc;";
			}
			if (mCodeFormatting == null) {
				mCodeFormatting = new CodeFormatting();
				mCodeFormatting.BracketStyle = BracketStyleEnum.A1;
			}
			if (mCodeSnippets == null) {
          mCodeSnippets = new Collection<CodeSnippet>();
      }
			if (mAutoSave == null) {
				mAutoSave = new AutoSave();
				mAutoSave.Enabled = false;
				mAutoSave.Interval = 10;
				mAutoSave.Mode = AutoSaveModeEnum.CurrentOpenFile;
				mAutoSave.Format = AutoSaveFormatEnum.Original;
			}
		}

        [OnDeserialized()]
        public void OnDeserialized(StreamingContext context) {
			if (TabSize < 2 || TabSize > 20) {
				mTabSize = 4;
			}

			if (IndentSize < 2 || IndentSize > 20) {
				mIndentSize = 4;
			}
		}

		[OnSerializing()]
		public void OnSerializing(StreamingContext context) {
			foreach (EditorTheme theme in mThemes) {
				theme.IsCustomized = true;
			}
			/*
            for (int j = _themes.Count - 1; j == 0; j--) {
                EditorTheme theme = _themes[j];
                if (theme.IsDefault) {
                    _themes.RemoveAt(j);
                }
            }
            */
		}
	}
}
