using DevCpp.Utils;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.Serialization;
using static DevCpp.Resources.Themes.DefaultUIThemes;

namespace DevCpp.Configuration {
    [DataContract(Namespace = "")]
    [Serializable()]
    public class Application {
        private bool mDelphiButtons = true;
        private bool mUpperCaseMenus = false;
        private UIThemeEnum mTheme;
        private bool mMaximized = true;
        private int mX, mY = 0;
        private int mDw, mDh;

        private bool mShowStatusbar = true;
        private Collection<Toolbar> mToolbars = new Collection<Toolbar>();
        private bool mShowToolbarTooltips;
        private bool mShowToolbarShortcutKeys;
        private bool mViewProjectBrowser = true;

        private bool mShowSplashScreen = true;
        private bool mConfirmOnExit = true;
        private bool mMinimizeOnRun = false;
        private bool mDoubleClick = false;
        private bool mTipsAtStartup = true;
        private OnStartBehaviorEnum mOnStartBehavior = OnStartBehaviorEnum.EmptyWorkspace;

        // standalone property
        private bool mShowDebugWarning = true;

        private Collection<FileAssociation> mFileAssociations = new Collection<FileAssociation>();
        private Collection<ExternalProgram> mExternalPrograms = new Collection<ExternalProgram>();
        private MRUCollection mHistoryProjects = new MRUCollection();
        private MRUCollection mHistoryFiles = new MRUCollection();

        [field: NonSerialized()]
        public event PropertyChangedEventHandler PropertyChanged;

        [DataMember()]
        public bool DelphiButtons {
            get {
                return mDelphiButtons;
            }
            set {
                mDelphiButtons = value;
            }
        }

        [DataMember(EmitDefaultValue = false)]
        public bool ConfirmOnExit {
            get {
                return mConfirmOnExit;
            }
            set {
                mConfirmOnExit = value;
            }
        }

        [DataMember(EmitDefaultValue = false)]
        public bool ShowTipsAtStartup {
            get {
                return mTipsAtStartup;
            }
            set {
                mTipsAtStartup = value;
            }
        }

        [DataMember(EmitDefaultValue = false)]
        public UIThemeEnum UITheme {
            get {
                return mTheme;
            }
            set {
                mTheme = value;
            }
        }

        [DataMember()]
        public bool UpperCaseMenus {
            get {
                return mUpperCaseMenus;
            }
            set {
                mUpperCaseMenus = value;
            }
        }

        [DataMember()]
        public bool ShowDebugWarning {
            get {
                return mShowDebugWarning;
            }
            set {
                mShowDebugWarning = value;
            }
        }

        [DataMember()]
        public bool Maximized {
            get {
                return mMaximized;
            }
            set {
                mMaximized = value;
            }
        }

        [DataMember()]
        public int X {
            get {
                return mX;
            }
            set {
                mX = value;
            }
        }

        [DataMember()]
        public int Y {
            get {
                return mY;
            }
            set {
                mY = value;
            }
        }

        [DataMember()]
        public int Height {
            get {
                return mDh;
            }
            set {
                mDh = value;
            }
        }

        [DataMember()]
        public int Width {
            get {
                return mDw;
            }
            set {
                mDw = value;
            }
        }

        [DataMember()]
        public bool Statusbar {
            get {
                return mShowStatusbar;
            }
            set {
                mShowStatusbar = value;
            }
        }

        [DataMember(Name = "Toolbars", EmitDefaultValue = false)]
        public Collection<Toolbar> ToolbarsCollection {
            get {
                return mToolbars;
            }
            set {
                mToolbars = value;
            }
        }

        [DataMember()]
        public bool ShowToolbarTooltips {
            get {
                return mShowToolbarTooltips;
            }
            set {
                mShowToolbarTooltips = value;
            }
        }

        [DataMember()]
        public bool ShowToolbarShortcutKeys {
            get {
                return mShowToolbarShortcutKeys;
            }
            set {
                mShowToolbarShortcutKeys = value;
            }
        }

        [DataMember()]
        public bool ViewProjectBrowser {
            get {
                return mViewProjectBrowser;
            }
            set {
                mViewProjectBrowser = value;
            }
        }

        [DataMember]
        public bool ShowSplashScreen {
            get {
                return mShowSplashScreen;
            }
            set {
                mShowSplashScreen = value;
            }
        }

        [DataMember()]
        public bool MinimizeOnRun {
            get {
                return mMinimizeOnRun;
            }
            set {
                mMinimizeOnRun = value;
            }
        }

        [DataMember()]
        public bool DoubleClickToOpenFiles {
            get {
                return mDoubleClick;
            }
            set {
                mDoubleClick = value;
            }
        }

        [DataMember()]
        public OnStartBehaviorEnum OnStartBehavior {
            get {
                return mOnStartBehavior;
            }
            set {
                mOnStartBehavior = value;
            }
        }

        [DataMember(Name = "HistoryProjects", EmitDefaultValue = false)]
        public MRUCollection HistoryProjectsCollection {
            get {
                return mHistoryProjects;
            }
            set {
                mHistoryProjects = value;
            }
        }

        [DataMember(Name = "HistoryFiles", EmitDefaultValue = false)]
        public MRUCollection HistoryFilesCollection {
            get {
                return mHistoryFiles;
            }
            set {
                mHistoryFiles = value;
            }
        }

        //
        // non serialized 'cos values come from system registry
        // [DataMember(Name="FileAssociation")]
        //
        public Collection<FileAssociation> FileAssociationCollection {
            get {
                return mFileAssociations;
            }
            set {
                mFileAssociations = value;
            }
        }

        [DataMember(Name = "ExternalPrograms")]
        public Collection<ExternalProgram> ExternalPrograms {
            get {
                return mExternalPrograms;
            }
            set {
                mExternalPrograms = value;
            }
        }

        [OnDeserializing]
        private void OnDeserializing(StreamingContext context) {
            if (mHistoryProjects == null) {
                mHistoryProjects = new MRUCollection();
            }
            if (mHistoryFiles == null) {
                mHistoryFiles = new MRUCollection();
            }
            if (mExternalPrograms == null) {
                mExternalPrograms = new Collection<ExternalProgram>();
            }
            mFileAssociations = new Collection<FileAssociation>();
            mToolbars = new Collection<Toolbar>();
        }
    }
}
