using DevCpp.Build;
using DevCpp.Build.Entities;
using DevCpp.Commands;
using DevCpp.Configuration;
using DevCpp.Debugger;
using DevCpp.Debugger.Entities;
using DevCpp.Editor;
using DevCpp.Editor.Formatter;
using DevCpp.Models;
using DevCpp.Models.Entities;
using DevCpp.Parser;
using DevCpp.Project.Entities;
using DevCpp.Project.Helpers;
using DevCpp.Project.Templates;
using DevCpp.Project.User;
using DevCpp.Release;
using DevCpp.Resources.Themes;
using DevCpp.Tools;
using DevCpp.Tools.Entities;
using DevCpp.UI.Controls.Generic;
using DevCpp.UI.Dialogs;
using DevCpp.UI.Dialogs.FindReplace;
using DevCpp.UI.Dialogs.Generics;
using DevCpp.UI.Dialogs.Import;
using DevCpp.UI.Forms;
using DevCpp.UI.Views;
using DevCpp.UI.Views.Bottom;
using DevCpp.UI.Views.Left;
using DevCpp.Utils;
using DevCpp.Workspace;
using DevCpp.Workspace.Workspaces;
using Krypton.Docking;
using Krypton.Navigator;
using Krypton.Toolkit;
using Krypton.Workspace;
using Microsoft.WindowsAPICodePack.Taskbar;
using NuGet.Packaging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Reflection;
using System.Security.Principal;
using System.Threading;
using System.Timers;
using System.Windows.Forms;
using static DevCpp.Debugger.DebugSession;
using static DevCpp.Editor.Breakpoint;
using static DevCpp.Resources.Themes.DefaultUIThemes;
using static DevCpp.UI.Dialogs.FindReplace.FindDialog;
using static DevCpp.Win32.NativeWin32;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;
using Application = System.Windows.Forms.Application;
using Breakpoint = DevCpp.Editor.Breakpoint;

namespace DevCpp {
    public partial class DevCppForm : KryptonForm {
        enum IDEStateEnum {
            Idle,
            Running,
            Building,
            Debugging,
            Processing // used by parsing operations, mostly
        }

        enum FindStateEnum {
            None,
            NoMatch,
            Match,
            NextMatch,
            NoMoreMatch,
        }

        private IDEStateEnum mIDEState = IDEStateEnum.Idle;
        private bool? mNeedBuildBeforeDebug = false;
        private bool mBreakpointMovedDontShow = false;
        private bool mBreakpointInvalidDontShow = false;

        private FindStateEnum mFindState = FindStateEnum.None;
        private bool mFindMessageBoxDontShow = false;

        private ToolbarCollectionHelper mToolbars;
        private MenuActionManager mMenuActionManager = MenuActionManager.Instance;
        private Collection<ToolStripMenuItem> mExternalTools = new Collection<ToolStripMenuItem>();
        private Collection<ToolStripMenuItem> mRecentFiles = new Collection<ToolStripMenuItem>();
        private MRUCollection mMRUFiles = new MRUCollection();
        private MRUCollection mMRUProjects = new MRUCollection();

        private Collection<string> mFindHistory = new Collection<string>();

        private DevProject mProject = null;

        private string mFilenameOnStart = null;
        private bool mShowWizardOnStart = false;
        private ScintillaPrinting.Printing mPrinter;
        private ScintillaPrinting.PageSettings mPageSettings;

        private Rectangle mBounds;
        private ProjectView mProjectView;
        private ClassView mClassView;
        private CompilerOutputView mCompilerOutputView;
        private MessageListView mMessageListView;
        private FindResultsView mFindResultsView;
        private BreakpointsView mBreakpointsView;
        private CallStackView mCallStackView;
        private WatchView mWatchView;
        private LibrariesView mLibrariesView;
        private DebugLogView mDebugLogView;

        private bool mOvertype = false;
        private Compiler mCompiler;

        private DebugSession mDebugSession;
        private ParserManager mParserManager;
        private Stopwatch mStopWatch;

        private DevCppWorkspaceManager mDevCppWorkspaceManager;

        private System.Timers.Timer mAutoSaveTimer;

        public DevCppForm(string filename = null, bool showWizard = false) {
            InitializeComponent();

            // apply Windows 11 rounded menus
            var attribute = DWMWINDOWATTRIBUTE.DWMWA_WINDOW_CORNER_PREFERENCE;
            var preference = DWM_WINDOW_CORNER_PREFERENCE.DWMWCP_ROUND;
            DwmSetWindowAttribute(this.Handle, attribute, ref preference, sizeof(uint));

            DevCpp.Configuration.DevCpp config = ConfigurationSingleton.Instance.DevCpp;

            KryptonManager.GlobalPaletteMode = DefaultUIThemes.PaletteModeFromUITheme(config.Application.UITheme);

            // store filename to defer loading...
            mFilenameOnStart = filename;

            // show new project wizard on start?
            mShowWizardOnStart = showWizard;

            // fix problem with toolstripstatusbar grip lost space
            StatusStrip.Padding = new Padding(StatusStrip.Padding.Left, StatusStrip.Padding.Top,
                StatusStrip.Padding.Left, StatusStrip.Padding.Bottom);

            mToolbars = new ToolbarCollectionHelper();
            // file menu
            mToolbars.Add(MainToolStrip, new List<KeyValuePair<ToolStripButton, ToolStripMenuItem>>() {
                new KeyValuePair<ToolStripButton, ToolStripMenuItem>(OpenProjectToolStripButton, OpenProjectToolStripMenuItem),
                new KeyValuePair<ToolStripButton, ToolStripMenuItem>(NewFileToolStripButton, NewFileToolStripMenuItem),
                new KeyValuePair<ToolStripButton, ToolStripMenuItem>(CloseFileToolStripButton, CloseFileToolStripMenuItem),
                new KeyValuePair<ToolStripButton, ToolStripMenuItem>(SaveFileToolStripButton, SaveFileToolStripMenuItem),
                new KeyValuePair<ToolStripButton, ToolStripMenuItem>(SaveAllToolStripButton, SaveAllToolStripMenuItem),
                new KeyValuePair<ToolStripButton, ToolStripMenuItem>(PrintFileToolStripButton, PrintFileToolStripMenuItem),
            });
            // edit menu
            mToolbars.Add(EditToolStrip, new List<KeyValuePair<ToolStripButton, ToolStripMenuItem>>() {
                new KeyValuePair<ToolStripButton, ToolStripMenuItem>(UndoToolStripButton, UndoToolStripMenuItem),
                new KeyValuePair<ToolStripButton, ToolStripMenuItem>(RedoToolStripButton, RedoToolStripMenuItem),
            });
            // search menu
            mToolbars.Add(SearchToolStrip, new List<KeyValuePair<ToolStripButton, ToolStripMenuItem>>() { });
            // project menu
            mToolbars.Add(ProjectToolStrip, new List<KeyValuePair<ToolStripButton, ToolStripMenuItem>>() {
                new KeyValuePair<ToolStripButton, ToolStripMenuItem>(AddToProjectToolStripButton, AddToProjectToolStripMenuItem),
                new KeyValuePair<ToolStripButton, ToolStripMenuItem>(RemoveFromProjectToolStripButton, RemoveFromProjectToolStripMenuItem),
                new KeyValuePair<ToolStripButton, ToolStripMenuItem>(ProjectOptionsToolStripButton, ProjectOptionsToolStripMenuItem),
            });
            // build menu
            mToolbars.Add(CompileRunToolStrip, new List<KeyValuePair<ToolStripButton, ToolStripMenuItem>>() {
                new KeyValuePair<ToolStripButton, ToolStripMenuItem>(CompileToolStripButton, CompileToolStripMenu),
                new KeyValuePair<ToolStripButton, ToolStripMenuItem>(RunToolStripButton, RunToolStripMenuItem),
                new KeyValuePair<ToolStripButton, ToolStripMenuItem>(CompileAndRunToolStripButton, CompileAndRunToolStripMenuItem),
                new KeyValuePair<ToolStripButton, ToolStripMenuItem>(RebuildAllToolStripButton, RebuildAllToolStripMenuItem),
            });
            // special menu
            mToolbars.Add(SpecialToolStrip, new List<KeyValuePair<ToolStripButton, ToolStripMenuItem>>() { });
            // resource menu
            mToolbars.Add(ResourceToolStrip, new List<KeyValuePair<ToolStripButton, ToolStripMenuItem>>() { });
            //options menu
            mToolbars.Add(OptionsToolStrip, new List<KeyValuePair<ToolStripButton, ToolStripMenuItem>>() {
                new KeyValuePair<ToolStripButton, ToolStripMenuItem>(HelpToolStripButton, HelpDevCppToolStripMenuItem),
                new KeyValuePair<ToolStripButton, ToolStripMenuItem>(AboutToolStripButton, AboutToolStripMenuItem),
            });

            // set up toolbars and shortcutkeys
            ToolbarHelper.ShowTooltips(mToolbars, config.Application.ShowToolbarTooltips, config.Application.ShowToolbarShortcutKeys);

            // file menu
            mMenuActionManager.Bind(NewProjectToolStripMenuItem, NewProjectMenuOnExecute, NewProjectMenuOnUpdate);
            mMenuActionManager.Bind(NewProjectTemplateToolStripMenuItem, NewProjectTemplateMenuOnExecute, NewProjectTemplateMenuOnUpdate);
            mMenuActionManager.Bind(NewFileToolStripMenuItem, NewFileMenuOnExecute, NewFileMenuOnUpdate);
            mMenuActionManager.Bind(OpenProjectToolStripMenuItem, OpenProjectMenuOnExecute, null);
            mMenuActionManager.Bind(OpenFileToolStripMenuItem, OpenFileMenuOnExecute, null);
            mMenuActionManager.Bind(ReopenMenuToolStripMenuItem, null, ReopenMenuOnUpdate);
            mMenuActionManager.Bind(SaveFileToolStripMenuItem, SaveFileMenuOnExecute, SaveFileMenuOnUpdate);
            mMenuActionManager.Bind(SaveAsMenuToolStripMenuItem, SaveAsMenuOnExecute, SaveAsMenuOnUpdate);
            mMenuActionManager.Bind(SaveAllToolStripMenuItem, SaveAllMenuOnExecute, SaveAllMenuOnUpdate);
            mMenuActionManager.Bind(FilePropertiesToolStripMenuItem, FilePropertiesMenuOnExecute, FilePropertiesMenuOnUpdate);
            mMenuActionManager.Bind(CloseFileToolStripMenuItem, CloseFileMenuOnExecute, CloseFileMenuOnUpdate);
            mMenuActionManager.Bind(CloseProjectToolStripMenuItem, CloseProjectMenuOnExecute, CloseProjectMenuOnUpdate);
            mMenuActionManager.Bind(ImportFomFileSystemToolStripMenuItem, ImportFromFileSystemOnExecute, ImportFromFileSystemOnUpdate);
            mMenuActionManager.Bind(LegacyDevCppProjectToolStripMenuItem, ImportLegacyDevCppProjectOnExecute, ImportLegacyDevCppProjectOnUpdate);
            mMenuActionManager.Bind(PrintFileToolStripMenuItem, PrintMenuOnExecute, PrintMenuOnUpdate);
            mMenuActionManager.Bind(PrintSetupToolStripMenuItem, PrintSetupMenuOnExecute, PrintSetupMenuOnUpdate);

            // edit menu
            mMenuActionManager.Bind(UndoToolStripMenuItem, UndoMenuOnExecute, UndoMenuOnUpdate);
            mMenuActionManager.Bind(RedoToolStripMenuItem, RedoMenuOnExecute, RedoMenuOnUpdate);
            mMenuActionManager.Bind(CutToolStripMenuItem, CutMenuOnExecute, CutMenuOnUpdate);
            mMenuActionManager.Bind(CopyToolStripMenuItem, CopyMenuOnExecute, CopyMenuOnUpdate);
            mMenuActionManager.Bind(PasteToolStripMenuItem, PasteMenuOnExecute, PasteMenuOnUpdate);
            mMenuActionManager.Bind(SelectAllToolStripMenuItem, SelectAllMenuOnExecute, SelectAllMenuOnUpdate);
            mMenuActionManager.Bind(FormatCodeToolStripMenuItem, FormatCodeMenuOnExecute, FormatCodeMenuOnUpdate);
            mMenuActionManager.Bind(DeleteLineToolStripMenuItem, DeleteLineMenuOnExecute, DeleteLineMenuOnUpdate);
            mMenuActionManager.Bind(DuplicateLineToolStripMenuItem, DuplicateLineMenuOnExecute, DuplicateLineMenuOnUpdate);
            mMenuActionManager.Bind(CommentToolStripMenuItem, CommentMenuOnExecute, CommentMenuOnUpdate);
            mMenuActionManager.Bind(UncommentToolStripMenuItem, UncommentMenuOnExecute, UncommentMenuOnUpdate);
            mMenuActionManager.Bind(FoldAllToolStripMenuItem, FoldAllMenuOnExecute, FoldAllMenuOnUpdate);
            mMenuActionManager.Bind(UnfoldAllToolStripMenuItem, UnfoldAllMenuOnExecute, UnfoldAllMenuOnUpdate);
            mMenuActionManager.Bind(ToggleInlineCommentToolStripMenuItem, ToggleInlineCommentMenuOnExecute, ToggleInlineCommentMenuOnUpdate);

            // search menu
            mMenuActionManager.Bind(FindToolStripMenuItem, FindMenuOnExecute, FindMenuOnUpdate);
            mMenuActionManager.Bind(FindInFilesToolStripMenuItem, FindInFilesMenuOnExecute, FindInFilesMenuOnUpdate);
            mMenuActionManager.Bind(FindNextToolStripMenuItem, FindNextOnExecute, FindNextOnUpdate);
            mMenuActionManager.Bind(ReplaceToolStripMenuItem, ReplaceMenuOnExecute, ReplaceMenuOnUpdate);
            mMenuActionManager.Bind(IncrementalSearchToolStripMenuItem, IncrementalSearchMenuOnExecute, IncrementalSearchMenuOnUpdate);
            mMenuActionManager.Bind(GoToLineToolStripMenuItem, GoToLineMenuOnExecute, GoToLineMenuOnUpdate);
            mMenuActionManager.Bind(GoToFunctionToolStripMenuItem, GoToFunctionMenuOnExecute, GoToFunctionMenuOnUpdate);

            // view menu
            mMenuActionManager.Bind(ProjectExplorerToolStripMenuItem, ViewProjectExplorerMenuOnExecute, ViewProjectExplorerMenuOnUpdate);
            mMenuActionManager.Bind(BuildOutputToolStripMenuItem, ViewBuildOutputMenuOnExecute, ViewBuildOutputMenuOnUpdate);
            mMenuActionManager.Bind(ErrorListToolStripMenuItem, ViewErrorListMenuOnExecute, ViewErrorListMenuOnUpdate);
            mMenuActionManager.Bind(FindResultsToolStripMenuItem, FindResultsMenuOnExecute, FindResultsMenuOnUpdate);
            mMenuActionManager.Bind(ToDoListToolStripMenuItem, ToDoListMenuOnExecute, ToDoListMenuOnUpdate);
            mMenuActionManager.Bind(BreakpointsToolStripMenuItem, BreakpointsViewMenuOnExecute, BreakpointsViewMenuOnUpdate);
            mMenuActionManager.Bind(ShowStatusBarMenuItem, ShowStatusBarMenuOnExecute, ShowStatusBarMenuOnUpdate);
            mMenuActionManager.Bind(ResourceToolStripMenu, ResouceMenuItemOnExecute, ResourceMenuItemOnUpdate);
            mMenuActionManager.Bind(CustomizeToolbarsToolStripMenuItem, CustomizeToolbarsMenuOnExecute, CustomizeToolbarsMenuOnUpdate);

            // project menu
            mMenuActionManager.Bind(NewSourceFileToolStripMenuItem, NewSourceFileMenuOnExecute, NewSourceFileMenuOnUpdate);
            mMenuActionManager.Bind(AddToProjectToolStripMenuItem, AddToProjectMenuOnExecute, AddToProjectMenuOnUpdate);
            mMenuActionManager.Bind(NewResourceFileToolStripMenuItem, NewResourceFileMenuOnExecute, NewResourceFileMenuOnUpdate);
            mMenuActionManager.Bind(RemoveFromProjectToolStripMenuItem, RemoveFromProjectMenuOnExecute, RemoveFromProjectMenuOnUpdate);
            mMenuActionManager.Bind(GenerateMakefileToolStripMenuItem, GenerateMakefileOnExecute, GenerateMakefileOnUpdate);
            mMenuActionManager.Bind(ProjectOptionsToolStripMenuItem, ProjectOptionsMenuOnExecute, ProjectOptionsMenuOnUpdate);
            mMenuActionManager.Bind(ProjectOptionsToolStripContextMenuItem, ProjectOptionsMenuOnExecute, ProjectOptionsMenuOnUpdate);

            // build menu
            mMenuActionManager.Bind(CompileToolStripMenu, CompileMenuOnExecute, CompileMenuOnUpdate);
            mMenuActionManager.Bind(RunToolStripMenuItem, RunMenuOnExecute, RunMenuOnUpdate);
            mMenuActionManager.Bind(ParametersToolStripMenuItem, ProgramParametersOnExecute, ProgramParametersOnUpdate);
            mMenuActionManager.Bind(CompileAndRunToolStripMenuItem, CompileAndRunMenuOnExecute, CompileAndRunMenuOnUpdate);
            mMenuActionManager.Bind(RebuildAllToolStripMenuItem, RebuildMenuOnExecute, RebuildMenuOnUpdate);
            mMenuActionManager.Bind(CleanToolStripMenuItem, CleanMenuOnExecute, CleanMenuOnUpdate);
            mMenuActionManager.Bind(ToggleBreakpointToolStripMenuItem, ToggleBreakpointOnExecute, ToggleBreakpointOnUpdate);
            mMenuActionManager.Bind(DebugToolStripMenuItem, DebugMenuOnExecute, DebugMenuOnUpdate);
            mMenuActionManager.Bind(DebugContinueToolStripMenuItem, DebugContinueOnExecute, DebugContinueOnUpdate);
            mMenuActionManager.Bind(DebugStepOverToolStripMenuItem, DebugStepOverOnExecute, DebugStepOverOnUpdate);
            mMenuActionManager.Bind(DebugStepIntoToolStripMenuItem, DebugStepIntoOnExecute, DebugStepIntoOnUpdate);
            mMenuActionManager.Bind(DebugStepOutToolStripMenuItem, DebugStepOutOnExecute, DebugStepOutOnUpdate);
            mMenuActionManager.Bind(EvaluateVariableToolStripMenuItem, EvaluateVariableMenuOnExecute, EvaluateVariableMenuOnUpdate);
            mMenuActionManager.Bind(ProgramResetToolStripMenuItem, ProgramResetMenuOnExecute, ProgramResetMenuOnUpdate);
            mMenuActionManager.Bind(CancelBuildToolStripMenuItem, CancelBuildMenuOnExecute, CancelBuildMenuOnUpdate);
            mMenuActionManager.Bind(StopDebuggingToolStripMenuItem, StopDebuggingMenuOnExecute, StopDebuggingMenuOnUpdate);
            // build menu | windows submenu
            mMenuActionManager.Bind(CallStackToolStripMenuItem, CallStackMenuOnExecute, CallStackMenuOnUpdate);
            mMenuActionManager.Bind(WatchesToolStripMenuItem, WatchesMenuOnExecute, WatchesMenuOnUpdate);
            mMenuActionManager.Bind(LibrariesToolStripMenuItem, LibrariesMenuOnExecute, LibrariesMenuOnUpdate);
            mMenuActionManager.Bind(DebugLogToolStripMenuItem, DebugLogMenuOnExecute, DebugLogMenuOnUpdate);

            // window menu
            mMenuActionManager.Bind(CloseAllWindowsToolStripMenuItem, CloseAllWindowsMenuOnExecute, CloseAllWindowsMenuOnUpdate);
            mMenuActionManager.Bind(NextWindowToolStripMenuItem, NextWindowMenuOnExecute, NextWindowMenuOnUpdate);
            mMenuActionManager.Bind(PreviousWindowToolStripMenuItem, PreviousWindowMenuOnExecute, PreviousWindowMenuOnUpdate);
            mMenuActionManager.Bind(WindowListToolStripMenuItem, WindowListMenuOnExecute, WindowListMenuOnUpdate);

            // help menu
            mMenuActionManager.Bind(AboutToolStripMenuItem, AboutToolStripMenuOnExecute, null);
            mMenuActionManager.Bind(TipOfTheDayToolStripMenuItem, TipOfTheDayToolStripMenuItemOnExecute, TipOfTheDayToolStripMenuItemOnUpdate);
            mMenuActionManager.Bind(HelpDevCppToolStripMenuItem, HelpDevCppMenuOnExecute, HelpDevCppMenuOnUpdate);
            mMenuActionManager.Bind(CheckForUpdatesToolStripMenuItem, CheckForUpdatesToolStripMenuItemOnExecute, CheckForUpdatesToolStripMenuItemOnUpdate);

            // project browser context menu
            mMenuActionManager.Bind(OpenToolStripContextMenuItem, OpenMenuOnExecute, null);
            mMenuActionManager.Bind(NewFileToolStripContextMenuItem, NewSourceFileMenuOnExecute, NewSourceFileMenuOnUpdate);
            mMenuActionManager.Bind(AddExistingFileToolStripContextMenuItem, AddToProjectMenuOnExecute, AddToProjectMenuOnUpdate);
            mMenuActionManager.Bind(NewVirtualFolderToolStripContextMenuItem, NewVirtualFolderContextMenuOnExecute, null);
            mMenuActionManager.Bind(DeleteToolStripContextMenuItem, DeleteContextMenuOnExecute, null);
            mMenuActionManager.Bind(RemoveFileToolStripContextMenuItem, RemoveFileContextMenuOnExecute, RemoveFileContextMenuOnUpdate);
            mMenuActionManager.Bind(RenameToolStripContextMenuItem, RenameContextMenuOnExecute, null);
            mMenuActionManager.Bind(FilePropertiesToolStripContextMenuItem, FilePropertiesContextMenuOnExecute, FilePropertiesContextMenuOnUpdate);

            // project browser context menu | open with
            mMenuActionManager.Bind(ChooseToolStripMenuItem, ChooseExternalProgramOpenWithMenuOnExecute, null);

            // editor context menu
            mMenuActionManager.Bind(CloseToolStripContextMenuItem, CloseFileContextMenuOnExecute, CloseFileContextMenuOnUpdate);
            mMenuActionManager.Bind(CloseAllToolStripContextMenuItem, CloseAllWindowsMenuOnExecute, CloseAllWindowsMenuOnUpdate);
            mMenuActionManager.Bind(CloseAllExceptThisToolStripContextMenuItem, CloseAllExceptThisMenuOnExecute, CloseAllExceptThisMenuOnUpdate);
            mMenuActionManager.Bind(UndoContextMenuItem, UndoMenuOnExecute, UndoMenuOnUpdate);
            mMenuActionManager.Bind(RedoContextMenuItem, RedoMenuOnExecute, RedoMenuOnUpdate);
            mMenuActionManager.Bind(CutContextMenuItem, CutMenuOnExecute, CutMenuOnUpdate);
            mMenuActionManager.Bind(CopyContextMenuItem, CopyMenuOnExecute, CopyMenuOnUpdate);
            mMenuActionManager.Bind(PasteContextMenuItem, PasteMenuOnExecute, PasteMenuOnUpdate);
            mMenuActionManager.Bind(ToggleBreakpointContextMenuItem, ToggleBreakpointOnExecute, ToggleBreakpointOnUpdate);
            mMenuActionManager.Bind(RunToCursorContextMenuItem, DebugRunToCursorOnExecute, DebugRunToCursorOnUpdate);
            mMenuActionManager.Bind(SelectAllContextMenuItem, SelectAllMenuOnExecute, SelectAllMenuOnUpdate);
            mMenuActionManager.Bind(DeleteLineToolStripContextMenuItem, DeleteLineMenuOnExecute, DeleteLineMenuOnUpdate);
            mMenuActionManager.Bind(DuplicateLineToolStripContextMenuItem, DuplicateLineMenuOnExecute, DuplicateLineMenuOnUpdate);
            mMenuActionManager.Bind(AddToDoItemToolStripContextMenuItem, AddToDoItemMenuOnExecute, AddToDoItemMenuOnUpdate);
            mMenuActionManager.Bind(PropertiesToolStripContextMenuItem, FilePropertiesMenuOnExecute, FilePropertiesMenuOnUpdate);

            // toolstrip bar
            mMenuActionManager.Bind(NewFileToolStripButton, NewFileMenuOnExecute, NewFileMenuOnUpdate);
            mMenuActionManager.Bind(OpenProjectToolStripButton, OpenProjectMenuOnExecute, null);
            mMenuActionManager.Bind(SaveFileToolStripButton, SaveFileMenuOnExecute, SaveFileMenuOnUpdate);
            mMenuActionManager.Bind(SaveAllToolStripButton, SaveAllMenuOnExecute, SaveAllMenuOnUpdate);
            mMenuActionManager.Bind(CloseFileToolStripButton, CloseFileMenuOnExecute, CloseFileMenuOnUpdate);

            mMenuActionManager.Bind(UndoToolStripButton, UndoMenuOnExecute, UndoMenuOnUpdate);
            mMenuActionManager.Bind(RedoToolStripButton, RedoMenuOnExecute, RedoMenuOnUpdate);

            mMenuActionManager.Bind(FindToolStripButton, FindMenuOnExecute, FindMenuOnUpdate);
            mMenuActionManager.Bind(ReplaceToolStripButton, ReplaceMenuOnExecute, ReplaceMenuOnUpdate);
            mMenuActionManager.Bind(GoToLineToolStripButton, GoToLineMenuOnExecute, GoToLineMenuOnUpdate);

            mMenuActionManager.Bind(NewProjectDropDownMenuItem, NewProjectMenuOnExecute, null);
            mMenuActionManager.Bind(NewSourceFileDropDownMenuItem, NewSourceFileMenuOnExecute, NewSourceFileMenuOnUpdate);
            mMenuActionManager.Bind(NewResourceFileDropDownMenuItem, NewResourceFileMenuOnExecute, NewResourceFileMenuOnUpdate);
            mMenuActionManager.Bind(AddToProjectToolStripButton, AddToProjectMenuOnExecute, AddToProjectMenuOnUpdate);
            mMenuActionManager.Bind(RemoveFromProjectToolStripButton, RemoveFromProjectMenuOnExecute, RemoveFromProjectMenuOnUpdate);
            mMenuActionManager.Bind(ProjectOptionsToolStripButton, ProjectOptionsMenuOnExecute, ProjectOptionsMenuOnUpdate);

            mMenuActionManager.Bind(CompileToolStripButton, CompileMenuOnExecute, CompileMenuOnUpdate);
            mMenuActionManager.Bind(RunToolStripButton, RunMenuOnExecute, RunMenuOnUpdate);
            mMenuActionManager.Bind(CompileAndRunToolStripButton, CompileAndRunMenuOnExecute, CompileAndRunMenuOnUpdate);
            mMenuActionManager.Bind(RebuildAllToolStripButton, RebuildMenuOnExecute, RebuildMenuOnUpdate);

            mMenuActionManager.Bind(DialogToolStripButton, InsertDialogResourceOnExecute, InsertDialogResourceOnUpdate);
            mMenuActionManager.Bind(MenuResourceToolStripButton, InsertMenuResourceOnExecute, InsertMenuResourceOnUpdate);
            mMenuActionManager.Bind(BitmapToolStripButton, InsertBitmapResourceOnExecute, InsertBitmapResourceOnUpdate);
            mMenuActionManager.Bind(IconToolStripButton, InsertIconResourceOnExecute, InsertIconResourceOnUpdate);
            mMenuActionManager.Bind(FontToolStripButton, InsertFontResourceOnExecute, InsertFontResourceOnUpdate);

            mMenuActionManager.Bind(AboutToolStripButton, AboutToolStripMenuOnExecute, null);
            mMenuActionManager.Bind(HelpToolStripButton, HelpDevCppMenuOnExecute, HelpDevCppMenuOnUpdate);

#if DEBUG
            ToolStripItem forceCrashMenuItem = new ToolStripMenuItem();
            forceCrashMenuItem.Text = "Force Exception";
            forceCrashMenuItem.Click += delegate (object sender, EventArgs e) {
                throw new Exception("A Neo Dev-C++ thrown exception.");
            };
            HelpToolStripMenuItem.DropDownItems.Add(new ToolStripSeparator());
            HelpToolStripMenuItem.DropDownItems.Add(forceCrashMenuItem);
#endif
            SetUpperCaseMenus(config.Application.UpperCaseMenus);

            MainToolStrip.Tag = ToolbarEnum.Main;
            EditToolStrip.Tag = ToolbarEnum.Edit;
            SearchToolStrip.Tag = ToolbarEnum.Search;
            ProjectToolStrip.Tag = ToolbarEnum.Project;
            CompileRunToolStrip.Tag = ToolbarEnum.Compile;
            SpecialToolStrip.Tag = ToolbarEnum.Special;
            OptionsToolStrip.Tag = ToolbarEnum.Options;
            ResourceToolStrip.Tag = ToolbarEnum.Resource;

            // let's clear the controls and re-add the toolstrips manually so we have them aligned and in the correct order.
            MainToolStripPanel.Controls.Clear();
            MainToolStripPanel.Join(OptionsToolStrip, 0);
            MainToolStripPanel.Join(ResourceToolStrip, 0);
            MainToolStripPanel.Join(SpecialToolStrip, 0);
            MainToolStripPanel.Join(CompileRunToolStrip, 0);
            MainToolStripPanel.Join(ProjectToolStrip, 0);
            MainToolStripPanel.Join(SearchToolStrip, 0);
            MainToolStripPanel.Join(EditToolStrip, 0);
            MainToolStripPanel.Join(MainToolStrip, 0);

            if (config.Application.ToolbarsCollection.Count == Enum.GetValues(typeof(ToolbarEnum)).Length) {
                Collection<Toolbar> _toolbars = config.Application.ToolbarsCollection;
                foreach (Toolbar toolbar in _toolbars.Reverse()) {
                    switch (toolbar.Type) {
                        case ToolbarEnum.Main:
                            MainToolStrip.Top = toolbar.Top;
                            MainToolStrip.Left = toolbar.Left;
                            MainToolStrip.Visible = toolbar.Visible;
                            break;
                        case ToolbarEnum.Edit:
                            EditToolStrip.Top = toolbar.Top;
                            EditToolStrip.Left = toolbar.Left;
                            EditToolStrip.Visible = toolbar.Visible;
                            break;
                        case ToolbarEnum.Search:
                            SearchToolStrip.Top = toolbar.Top;
                            SearchToolStrip.Left = toolbar.Left;
                            SearchToolStrip.Visible = toolbar.Visible;
                            break;
                        case ToolbarEnum.Project:
                            ProjectToolStrip.Top = toolbar.Top;
                            ProjectToolStrip.Left = toolbar.Left;
                            ProjectToolStrip.Visible = toolbar.Visible;
                            break;
                        case ToolbarEnum.Compile:
                            CompileRunToolStrip.Top = toolbar.Top;
                            CompileRunToolStrip.Left = toolbar.Left;
                            CompileRunToolStrip.Visible = toolbar.Visible;
                            break;
                        case ToolbarEnum.Special:
                            SpecialToolStrip.Top = toolbar.Top;
                            SpecialToolStrip.Left = toolbar.Left;
                            SpecialToolStrip.Visible = toolbar.Visible;
                            break;
                        case ToolbarEnum.Options:
                            OptionsToolStrip.Top = toolbar.Top;
                            OptionsToolStrip.Left = toolbar.Left;
                            OptionsToolStrip.Visible = toolbar.Visible;
                            break;
                        case ToolbarEnum.Resource:
                            ResourceToolStrip.Top = toolbar.Top;
                            ResourceToolStrip.Left = toolbar.Left;
                            ResourceToolStrip.Visible = toolbar.Visible;
                            break;
                        default:
                            break;
                    }
                }
            }

            ProjectExplorerToolStripMenuItem.Checked = config.Application.ViewProjectBrowser;

            StatusStrip.Visible = config.Application.Statusbar;
            ShowStatusBarMenuItem.Checked = config.Application.Statusbar;

            if (config.Application.Maximized) {
                WindowState = FormWindowState.Maximized;
            }
            else {
                Width = config.Application.Width;
                Height = config.Application.Height;
                Location = new Point(config.Application.X, config.Application.Y);
            }

            mMRUFiles = config.Application.HistoryFilesCollection;
            mMRUProjects = config.Application.HistoryProjectsCollection;

            mMRUFiles.SetLimit(Constants.MaxReopenFiles);
            mMRUProjects.SetLimit(Constants.MaxReopenFiles);

            // Auto save setup
            mAutoSaveTimer = new System.Timers.Timer();
            mAutoSaveTimer.Interval = config.Editor.AutoSave.Interval * 1000 * 60;
            mAutoSaveTimer.AutoReset = true;
            mAutoSaveTimer.Enabled = true;
            mAutoSaveTimer.Elapsed += new System.Timers.ElapsedEventHandler(AutoSaveTimerEvent);

            KryptonDockingWorkspace w = KryptonDockingManager.ManageWorkspace(KryptonDockableWorkspace);
            KryptonDockingManager.ManageControl(KryptonPanel, w);
            KryptonDockingManager.ManageFloating(this);

            mProjectView = new ProjectView("Project View");
            mProjectView.Dock = DockStyle.Fill;
            mProjectView.ContextMenuStrip = CommonContextMenu;
            mProjectView.NodeClick += new DevCpp.UI.Views.Left.ProjectView.NodeClickHandler(ProjectViewNodeClickEvent);
            mProjectView.NodeDoubleClick += new DevCpp.UI.Views.Left.ProjectView.NodeDoubleClickHandler(ProjectViewNodeDoubleClickEvent);
            mProjectView.NodeMove += new DevCpp.UI.Views.Left.ProjectView.NodeMoveHandler(ProjectViewNodeMoveEvent);

            mClassView = new ClassView("Class View");
            mClassView.Dock = DockStyle.Fill;
            mClassView.ViewItemClick += ClassViewNodeClickedHandler;

            mCompilerOutputView = new CompilerOutputView("Build Output");
            mMessageListView = new MessageListView("Error List");
            mFindResultsView = new FindResultsView("Find Results");
            mCallStackView = new CallStackView("Call Stack");
            mBreakpointsView = new BreakpointsView("Breakpoints");
            mWatchView = new WatchView("Watches");
            mLibrariesView = new LibrariesView("Libraries");
            mDebugLogView = new DebugLogView("Debug Log");

            mDevCppWorkspaceManager = new DevCppWorkspaceManager(KryptonDockingManager);
            DebugWorkspace debugWorkspace = new DebugWorkspace("Debug", KryptonDockingManager);
            debugWorkspace.Register(new DevCppView[] {
                new DevCppView(mProjectView, DevCppView.DevCppViewPositionEnum.Left, true, true),
                new DevCppView(mClassView, DevCppView.DevCppViewPositionEnum.Left, false, true),
                new DevCppView(mCompilerOutputView, DevCppView.DevCppViewPositionEnum.Bottom, true, true),
                new DevCppView(mMessageListView, DevCppView.DevCppViewPositionEnum.Bottom, false, true),
                new DevCppView(mFindResultsView, DevCppView.DevCppViewPositionEnum.Bottom, false, true),
                new DevCppView(mDebugLogView, DevCppView.DevCppViewPositionEnum.Bottom, true, true),
                new DevCppView(mWatchView, DevCppView.DevCppViewPositionEnum.Bottom, true, true),
                new DevCppView(mBreakpointsView, DevCppView.DevCppViewPositionEnum.Bottom, true, true),
                new DevCppView(mLibrariesView, DevCppView.DevCppViewPositionEnum.Bottom, false, true),
                new DevCppView(mCallStackView, DevCppView.DevCppViewPositionEnum.Bottom, true, true),
            });

            DevelopmentWorkspace baseWorkspace = new DevelopmentWorkspace("Development", KryptonDockingManager);
            baseWorkspace.Register(new DevCppView[] {
                new DevCppView(mProjectView, DevCppView.DevCppViewPositionEnum.Left, true, true),
                new DevCppView(mClassView, DevCppView.DevCppViewPositionEnum.Left, true, true),
                new DevCppView(mCompilerOutputView, DevCppView.DevCppViewPositionEnum.Bottom, true, true),
                new DevCppView(mMessageListView, DevCppView.DevCppViewPositionEnum.Bottom, true, true),
                new DevCppView(mFindResultsView, DevCppView.DevCppViewPositionEnum.Bottom, false, true),
                new DevCppView(mDebugLogView, DevCppView.DevCppViewPositionEnum.Bottom, false, false),
                new DevCppView(mWatchView, DevCppView.DevCppViewPositionEnum.Bottom, false, false),
                new DevCppView(mBreakpointsView, DevCppView.DevCppViewPositionEnum.Bottom, false, true),
                new DevCppView(mLibrariesView, DevCppView.DevCppViewPositionEnum.Bottom, false, false),
                new DevCppView(mCallStackView, DevCppView.DevCppViewPositionEnum.Bottom, false, false),
            });

            mDevCppWorkspaceManager.Register(baseWorkspace);
            mDevCppWorkspaceManager.Register(debugWorkspace);
            mDevCppWorkspaceManager.Init(baseWorkspace);

            KryptonDockableWorkspace.WorkspaceCellAdding += DockableWorkspaceCellAddingEvent;

            mMessageListView.ViewItemDoubleClick += MessageListViewItemDoubleClickedEvent;
            mFindResultsView.ViewItemDoubleClick += MessageListViewItemDoubleClickedEvent;

            mCallStackView.ViewItemDoubleClick += MessageListViewItemDoubleClickedEvent;
            mBreakpointsView.ViewItemDoubleClick += MessageListViewItemDoubleClickedEvent;

            UpdateApplicationTitle();

            mDebugSession = DebugSession.Instance;
        }

        private void AutoSaveTimerEvent(object sender, ElapsedEventArgs e) {
            // TODO: move this to a separate/isolated class

            if (mProject == null) {
                return;
            }

            string backupFolder = Path.Combine(mProject.BaseDir, Constants.BackupFolderName);

            // First, make sure we have the __backup folder created (this folder should be hidden)
            if (!System.IO.Directory.Exists(backupFolder)) {
                try {
                    DirectoryInfo di = System.IO.Directory.CreateDirectory(backupFolder);

                    // Make it hidden
                    di.Attributes |= FileAttributes.Hidden;
                }
                catch {
                    // TODO: find a way to report the issue
                    return;
                }
            }

            DevCpp.Configuration.DevCpp config = ConfigurationSingleton.Instance.DevCpp;
            List<TextEditor> editorsToBackup = new List<TextEditor>();

            Invoke((MethodInvoker)(() => {
                switch (config.Editor.AutoSave.Mode) {
                    case AutoSaveModeEnum.CurrentOpenFile:
                        if (GetActiveEditor() != null) {
                            TextEditor textEditor = GetActiveEditor();
                            if (textEditor != null && textEditor.IsModified()) {
                                editorsToBackup.Add(textEditor);
                            }
                        }
                        break;
                    case AutoSaveModeEnum.AllOpenFiles:
                        foreach (TextEditor textEditor in GetOpenEditors()) {
                            if (textEditor != null && textEditor.IsModified()) {
                                editorsToBackup.Add(textEditor);
                            }
                        }
                        break;
                }

                try {

                    foreach (TextEditor textEditor in editorsToBackup) {
                        switch (config.Editor.AutoSave.Format) {
                            case AutoSaveFormatEnum.Original:
                                string destinationFile = Path.Combine(backupFolder, Path.GetFileName(textEditor.Unit.Filename));
                                textEditor.Export(destinationFile);
                                break;
                            case AutoSaveFormatEnum.UnixTimestamp:
                                var timeSpan = (DateTime.Now - new DateTime(1970, 1, 1, 0, 0, 0));
                                long unixTime = (long)timeSpan.TotalSeconds;

                                destinationFile = Path.Combine(new string[] {
                            backupFolder,
                            string.Format("{0}.{1}{2}",
                                Path.GetFileNameWithoutExtension(textEditor.Unit.Filename),
                                unixTime.ToString(),
                                Path.GetExtension(textEditor.Unit.Filename)
                            )
                        });
                                textEditor.Export(destinationFile);
                                break;
                            case AutoSaveFormatEnum.FormattedTimestamp:
                                destinationFile = Path.Combine(new string[] {
                            backupFolder,
                            string.Format("{0}.{1}{2}",
                                Path.GetFileNameWithoutExtension(textEditor.Unit.Filename),
                                DateTime.Now.ToString("yyyyMMdd_HHmmss"),
                                Path.GetExtension(textEditor.Unit.Filename)
                            )
                        });
                                textEditor.Export(destinationFile);
                                break;
                        }
                    }
                }
                catch {
                    // TODO: find a way to report the issue
                    return;
                }

                if (editorsToBackup.Count > 0) {
                    TextOperationToolStripStatusLabel.Text = "Files(s) autosaved.";
                }
            }));
        }

        private void DockableWorkspaceCellAddingEvent(object sender, WorkspaceCellEventArgs e) {
            SetupWorkspaceCell(e.Cell);
        }

        private void SetupWorkspaceCell(KryptonWorkspaceCell workspaceCell) {
            workspaceCell.Bar.TabStyle = TabStyle.DockAutoHidden;
            workspaceCell.Bar.TabBorderStyle = TabBorderStyle.DockEqual;
            workspaceCell.Bar.CheckButtonStyle = ButtonStyle.LowProfile;
            workspaceCell.StateSelected.Tab.Back.ColorStyle = PaletteColorStyle.Switch25;
            workspaceCell.StateSelected.Tab.Content.ShortText.Font = new Font("Segoe UI", 9F);
            workspaceCell.Button.ContextButtonDisplay = ButtonDisplay.Hide;
            workspaceCell.ToolTips.AllowPageToolTips = true;
            workspaceCell.AllowDroppingPages = true;
            workspaceCell.AllowPageReorder = true;
            workspaceCell.AllowPageDrag = true;

            workspaceCell.ShowContextMenu += delegate (object sender, ShowContextMenuArgs e) {
                e.Cancel = true;
            };

            workspaceCell.CloseAction += (o, e) => {
                if (DoClose(e.Item) == true) {
                    if (e.Item.Tag == null) {
                        e.Action = CloseButtonAction.None;
                    }
                    else {
                        e.Action = CloseButtonAction.RemovePageAndDispose;

                        if (KryptonDockableWorkspace.PageCount == 0) {
                            // clear document indicators (line, col, state, total lines)
                            TextModifiedToolStripStatusLabel.Text = string.Empty;
                            TextPositionToolStripStatusLabel.Text = string.Empty;
                            FileLengthToolStripStatusLabel.Text = string.Empty;
                            EncodingToolStripStatusLabel.Enabled = false;
                        }
                    }
                }
                else {
                    e.Action = CloseButtonAction.None;
                }
            };

            KryptonDockableWorkspace.ActivePageChanged += (o, e) => {
                KryptonPage selectedPage = e.NewPage;
                TextEditor textEditor = (TextEditor)selectedPage?.Tag;
                if (textEditor == null) {
                    return;
                }

                TextModifiedToolStripStatusLabel.Text = textEditor.IsModified() ? "Modified" : string.Empty;
                TextEditor.Position p = textEditor.GetCursorPosition();
                TextPositionToolStripStatusLabel.Text = string.Format("{0}:{1}", p.Line, p.Column);
                FileLengthToolStripStatusLabel.Text = string.Format("{0} lines", textEditor.Lines.Count);
                EncodingToolStripStatusLabel.Enabled = true;
                EncodingToolStripStatusLabel.Text = textEditor.GetEncoding().CapitalizedHeaderName;

                // notify project view for active editor sync
                mProjectView.SelectedItem = textEditor.Unit;
                textEditor.SetFocus();
            };

            workspaceCell.Selected += (o, e) => {
                KryptonPage selectedPage = e.Item;
                TextEditor textEditor = (TextEditor)selectedPage?.Tag;
                if (textEditor == null) {
                    return;
                }

                TextModifiedToolStripStatusLabel.Text = textEditor.IsModified() ? "Modified" : string.Empty;
                TextEditor.Position p = textEditor.GetCursorPosition();
                TextPositionToolStripStatusLabel.Text = string.Format("{0}:{1}", p.Line, p.Column);
                FileLengthToolStripStatusLabel.Text = string.Format("{0} lines", textEditor.Lines.Count);
                EncodingToolStripStatusLabel.Enabled = true;
                EncodingToolStripStatusLabel.Text = textEditor.GetEncoding().CapitalizedHeaderName;

                // notify project view for active editor sync
                mProjectView.SelectedItem = textEditor.Unit;
                textEditor.SetFocus();
            };
        }

        private KryptonPage NewPage(string title, Control control, bool visible = true) {
            KryptonPage page = new KryptonPage();
            page.Text = title;
            page.UniqueName = title;
            page.TextTitle = title;
            page.KryptonContextMenu = null;
            page.ContextMenu = null;
            page.ClearFlags(KryptonPageFlags.DockingAllowFloating | KryptonPageFlags.DockingAllowDropDown
                | KryptonPageFlags.DockingAllowWorkspace);
            page.Controls.Add(control);
            page.LastVisibleSet = visible;

            return page;
        }

        private void InsertMenuResourceOnUpdate(object sender, EventArgs e) {
            MenuResourceToolStripButton.Enabled = GetActiveEditor()?.Unit.IsResource ?? false;
        }

        private void InsertMenuResourceOnExecute(object sender, EventArgs e) {
            NewMenuResourceDialog menuResourceDialog = new NewMenuResourceDialog();
            if (menuResourceDialog.ShowDialog() == DialogResult.OK) {
                GetActiveEditor()?.InsertText("\n\r" + menuResourceDialog.FormattedResource + "\n\r");
            }
        }

        private void ResourceMenuItemOnUpdate(object sender, EventArgs e) {
            //nothing
        }

        private void ResouceMenuItemOnExecute(object sender, EventArgs e) {
            ResourceToolStrip.Visible = !ResourceToolStrip.Visible;
        }

        private void ProgramParametersOnExecute(object sender, EventArgs e) {
            if (mProject == null) {
                return;
            }
            ParametersDialog dialog = new ParametersDialog();
            dialog.Parameters = mProject.ExecuteParameters;
            if (dialog.ShowDialog() == DialogResult.OK) {
                mProject.ExecuteParameters = dialog.Parameters;
            }
        }

        private void ProgramParametersOnUpdate(object sender, EventArgs e) {
            ParametersToolStripMenuItem.Enabled = (mProject != null ? true : false);
        }

        private void InsertBitmapResourceOnUpdate(object sender, EventArgs e) {
            BitmapToolStripButton.Enabled = GetActiveEditor()?.Unit.IsResource ?? false;
        }

        private void InsertBitmapResourceOnExecute(object sender, EventArgs e) {
            InsertResourceDialog dialogFont = new InsertResourceDialog(mProject.BaseDir, InsertResourceDialog.Win32ResourceTypeEnum.Bitmap);
            if (dialogFont.ShowDialog() == DialogResult.OK) {
                GetActiveEditor()?.InsertText("\n\r" + dialogFont.FormattedResource + "\n\r");
            }
        }

        private void InsertFontResourceOnUpdate(object sender, EventArgs e) {
            FontToolStripButton.Enabled = GetActiveEditor()?.Unit.IsResource ?? false;
        }

        private void InsertFontResourceOnExecute(object sender, EventArgs e) {
            InsertResourceDialog dialogFont = new InsertResourceDialog(mProject.BaseDir, InsertResourceDialog.Win32ResourceTypeEnum.Font);
            if (dialogFont.ShowDialog() == DialogResult.OK) {
                GetActiveEditor()?.InsertText("\n\r" + dialogFont.FormattedResource + "\n\r");
            }
        }

        private void InsertIconResourceOnUpdate(object sender, EventArgs e) {
            IconToolStripButton.Enabled = GetActiveEditor()?.Unit.IsResource ?? false;
        }

        private void InsertIconResourceOnExecute(object sender, EventArgs e) {
            InsertResourceDialog dialogIcon = new InsertResourceDialog(mProject.BaseDir, InsertResourceDialog.Win32ResourceTypeEnum.Icon);
            if (dialogIcon.ShowDialog() == DialogResult.OK) {
                GetActiveEditor()?.InsertText("\n\r" + dialogIcon.FormattedResource + "\n\r");
            }
        }

        private void InsertDialogResourceOnUpdate(object sender, EventArgs e) {
            DialogToolStripButton.Enabled = GetActiveEditor()?.Unit.IsResource ?? false;
        }

        private void InsertDialogResourceOnExecute(object sender, EventArgs e) {
            InsertDialogResourceDialog dialogFont = new InsertDialogResourceDialog();
            if (dialogFont.ShowDialog() == DialogResult.OK) {
                GetActiveEditor()?.InsertText("\n\r" + dialogFont.FormattedResource + "\n\r");
            }
        }

        private void ClassViewNodeClickedHandler(object sender, UnitArgs e) {
            Unit unit = mProject.UnitCollection.FindByFilename(Path.Combine(mProject.BaseDir, e.Filename));
            if (unit != null) {
                DoOpenUnit(unit, e.Line, 1);
            }
        }

        private void NewVirtualFolderContextMenuOnExecute(object sender, EventArgs e) {
            object selectedItem = mProjectView.SelectedItem;
            Folder parentFolder = null;
            if (selectedItem is Folder) {
                parentFolder = (Folder)selectedItem;
            }
            InputDialog dialog = new InputDialog() {
                Title = "Virtual Folder",
                Label = "Enter the new virtual folder name:",
                AllowEmpty = false,
                AllowPath = false
            };

            DialogResult result = dialog.ShowDialog();

            if (result == DialogResult.OK) {
                string folderName = dialog.Input;

                Folder folder;
                if (parentFolder == null) {
                    folder = new Folder(folderName);
                }
                else {
                    folder = new Folder(folderName, parentFolder.Name);
                }
                if (!mProject.FolderCollection.Contains(folder)) {
                    mProject.FolderCollection.Add(folder);
                }
            }
        }

        public void DeleteContextMenuOnExecute(object sender, EventArgs e) {
            object o = mProjectView.SelectedItem;
            if (typeof(Folder) != o.GetType()) { // it's a folder
                return;
            }
            Folder folderToRemove = (Folder)o;
            DialogResult result = MessageBox.Show("Are you sure you want to remove the virtual folder \"" + folderToRemove.DisplayName + "\"? All its contents will be removed from the project.",
                DevCpp.Utils.Constants.ApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (result == DialogResult.No) {
                return;
            }
            // remove all descendants (units and folders)
            if (mProject.FolderCollection.Contains(folderToRemove)) {
                // units
                Unit[] units = mProject.UnitCollection.FindByFolder(folderToRemove.Name, true);
                foreach (Unit unit in units) {
                    KryptonPage page = GetPageFromUnit(unit);
                    if (page != null) {
                        SelectPageByUniqueName(unit.FullPath);
                        DoClose(page, true);
                    }
                    mProject.UnitCollection.Remove(unit);
                }

                // folders
                Folder[] folders = mProject.FolderCollection.FindByFolder(folderToRemove.Name, true);
                foreach (Folder folder in folders) {
                    mProject.FolderCollection.Remove(folder);
                }
            }
            ProjectHelper.Save(mProject);
        }

        private void RenameContextMenuOnExecute(object sender, EventArgs e) {
            object selectedItem = mProjectView.SelectedItem;
            if (selectedItem == null || (!(selectedItem is Folder) && !(selectedItem is Unit))) {
                return;
            }

            if (selectedItem is Unit) {
                Unit unit = (Unit)selectedItem;
                InputDialog dialog = new InputDialog() {
                    Title = "Rename File",
                    Label = "Enter the new source file name:",
                    AllowEmpty = false,
                    DefaultText = unit.Filename,
                    SelectedDefaultText = true
                };
                DialogResult result = dialog.ShowDialog();
                if (result == DialogResult.OK) {
                    try {
                        // TODO: check if new name is same as old name

                        string filename = dialog.Input;
                        System.IO.File.Move(unit.FullPath, Path.Combine(Path.GetDirectoryName(unit.FullPath), filename));

                        // find index of current unit
                        int index = mProject.UnitCollection.IndexOf(unit);

                        // clone current unit
                        Unit newUnit = unit.DeepClone<Unit>();

                        // change filename
                        newUnit.Filename = filename;

                        // do we need to change unit properties?
                        string extension = Path.GetExtension(filename).ToLowerInvariant();
                        switch (extension) {
                            case ".cpp":
                            case ".cxx":
                            case ".c++":
                                newUnit.IsCpp = true;
                                goto case ".c";
                            case ".c":
                            case ".cc":
                                newUnit.DoCompile = true;
                                newUnit.DoLink = true;
                                newUnit.IsResource = false;
                                break;
                            case ".h":
                            case ".hpp":
                                newUnit.DoCompile = false;
                                newUnit.DoLink = false;
                                newUnit.IsResource = false;
                                break;
                            case ".rc":
                                newUnit.DoCompile = true;
                                newUnit.DoLink = true;
                                newUnit.IsResource = true;
                                break;
                            default:
                                newUnit.DoCompile = false;
                                newUnit.DoLink = false;
                                newUnit.IsResource = false;
                                break;
                        }

                        // replace unit in collection
                        mProject.UnitCollection[index] = newUnit;

                        // and update tab control and text editor internals
                        KryptonPage page = GetPageFromUnit(unit);
                        if (page != null) {
                            TextEditor editor = (TextEditor)page.Tag;
                            editor.Unit = newUnit;
                            page.Text = newUnit.Filename;
                        }
                    }
                    catch (Exception ex) {
                        MessageBox.Show(ex.Message, Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else if (selectedItem is Folder) {
                Folder folder = (Folder)selectedItem;
                InputDialog dialog = new InputDialog() {
                    Title = "Rename Folder",
                    Label = "Enter the new virtual folder name:",
                    AllowEmpty = false,
                    DefaultText = folder.DisplayName,
                    SelectedDefaultText = true
                };

                DialogResult result = dialog.ShowDialog();
                if (result == DialogResult.OK) {
                    try {
                        string input = dialog.Input;

                        // if both names are equal, then just return
                        if (input.ToUpper().Equals(folder.DisplayName)) {
                            return;
                        }

                        // create a new folder object
                        string baseFolder = Path.GetDirectoryName(folder.Name);
                        Folder newFolder = new Folder(input, baseFolder);

                        if (mProject.FolderCollection.Contains(newFolder)) {
                            return;
                        }

                        // find units that need to be "moved", i.e. change folder property, after folder rename
                        Unit[] units = mProject.UnitCollection.FindByFolder(folder.Name, true);
                        mProject.FolderCollection.Replace(folder, newFolder);
                        foreach (Unit unit in units) {
                            // replace old part of folder name to the new one
                            string baseName = unit.Folder.Name.Replace(folder.Name, newFolder.Name);
                            Folder newUnitFolder = new Folder(baseName);
                            mProject.UnitCollection.Move(unit, newUnitFolder);
                        }
                    }
                    catch (Exception ex) {
                        MessageBox.Show(ex.Message, Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void FilePropertiesMenuOnExecute(object sender, EventArgs e) {
            TextEditor textEditor = GetActiveEditor();
            if (textEditor != null && !textEditor.Unit.IsNew) {
                PropertiesDialog propertiesDialog = new PropertiesDialog();
                propertiesDialog.Unit = (Unit)textEditor.Unit;
                propertiesDialog.Project = textEditor.Unit.InProject ? mProject : null;
                propertiesDialog.ShowDialog();
            }
        }

        private void FilePropertiesMenuOnUpdate(object sender, EventArgs e) {
            TextEditor textEditor = GetActiveEditor();
            FilePropertiesToolStripMenuItem.Enabled = textEditor != null && !textEditor.Unit.IsNew;
        }

        private void FilePropertiesContextMenuOnExecute(object sender, EventArgs e) {
            object selectedItem = mProjectView.SelectedItem;
            if (selectedItem != null && selectedItem is Unit) {
                PropertiesDialog propertiesDialog = new PropertiesDialog();
                propertiesDialog.Unit = (Unit)selectedItem;
                propertiesDialog.Project = mProject;
                propertiesDialog.ShowDialog();
            }
        }

        private void FilePropertiesContextMenuOnUpdate(object sender, EventArgs e) {
            // nothing
        }

        private void ImportFromFileSystemOnUpdate(object sender, EventArgs e) {
            // nothing
        }

        private void ImportFromFileSystemOnExecute(object sender, EventArgs e) {
            ImportFromFileSystemDialog importFromFileSystemDialog = new ImportFromFileSystemDialog();
            if (importFromFileSystemDialog.ShowDialog() == DialogResult.Yes) {
                DoOpenProject(importFromFileSystemDialog.ProjectFilename);
            }
        }

        private void ImportLegacyDevCppProjectOnExecute(object sender, EventArgs e) {
            ImportLegacyDevCppDialog importLegacyDevCppDialog = new ImportLegacyDevCppDialog();
            if (importLegacyDevCppDialog.ShowDialog() == DialogResult.Yes) {
                DoOpenProject(importLegacyDevCppDialog.ProjectFilename);
            }
        }

        private void ImportLegacyDevCppProjectOnUpdate(object sender, EventArgs e) {
        }

        private void MessageListViewItemDoubleClickedEvent(object sender, UnitArgs e) {
            Unit unit = mProject.UnitCollection.FindByFilename(Path.Combine(mProject.BaseDir, e.Filename));
            if (unit == null) {
                // let's check if this unit is already opened
                Collection<TextEditor> openEditors = GetOpenEditors();
                if (openEditors != null) {
                    for (int i = 0; i < openEditors.Count; i++) {
                        TextEditor textEditor = openEditors[i];
                        if (textEditor != null && textEditor.Unit.FullPath.Equals(e.Filename)) {
                            unit = textEditor.Unit;
                        }
                    }
                }
            }

            bool externalFile = false;
            // is Unit still null?
            if (unit == null) {
                // unit is not in the current project, but it may be an included file from library
                // let's check if the file exists at first place
                if (System.IO.File.Exists(e.Filename)) {
                    DoOpenUnit(e.Filename, e.Line, -1, true, false);
                    TextEditor textEditor = GetActiveEditor();
                    unit = textEditor.Unit;
                    externalFile = true;
                }
            }

            // still null??
            if (unit == null) {
                // nothing to do
                return;
            }

            if (externalFile) {
                DoOpenUnit(e.Filename, e.Line, -1, true, false);
            }
            else {
                DoOpenUnit(unit, e.Line);
            }

            if (e.Marker == MarkerTypeEnum.Backtrace) {
                unit?.Markers.Clear(MarkerTypeEnum.Backtrace);
                unit?.Markers.Add(new UnitMarker() {
                    MarkerType = MarkerTypeEnum.Backtrace,
                    Position = new MarkerPosition() {
                        Line = e.Line
                    }
                });
            }
            else if (e.Marker == MarkerTypeEnum.Error) {
                unit.Markers.Clear(MarkerTypeEnum.Error);
                unit.Markers.Add(new UnitMarker() {
                    MarkerType = MarkerTypeEnum.Error,
                    Position = new MarkerPosition() {
                        Line = e.Line
                    }
                });
            }
            else if (e.Marker == MarkerTypeEnum.ExecutionFrame) {
                unit.Markers.Clear(MarkerTypeEnum.ExecutionFrame);
                unit.Markers.Add(new UnitMarker() {
                    MarkerType = MarkerTypeEnum.ExecutionFrame,
                    Position = new MarkerPosition() {
                        Line = e.Line
                    }
                });
            }
            else {
                // nothing
            }
        }

        private void MainFormLoadEvent(object sender, EventArgs e) {
            TextOperationToolStripStatusLabel.Text = "Ready";
            TextModifiedToolStripStatusLabel.Text = string.Empty;
            TextPositionToolStripStatusLabel.Text = string.Empty;
            FileLengthToolStripStatusLabel.Text = string.Empty;

            DevCpp.Configuration.DevCpp config = ConfigurationSingleton.Instance.DevCpp;

            ParserManager.Instance.ParseProgressHandler += new ParserManager.ParseProgress(ParseProgressHandler);
        }

        public void SetStatusbarMessage(string message) {
            TextOperationToolStripStatusLabel.Text = message;
        }

        private void MainFormShownEvent(object sender, EventArgs e) {

            // if filename is not null then we must open file and forget about new project wizard
            if (string.IsNullOrWhiteSpace(mFilenameOnStart) && mShowWizardOnStart == true) {
                NewProjectMenuOnExecute(sender, e);
            }
            else {
                DevCpp.Configuration.DevCpp config = ConfigurationSingleton.Instance.DevCpp;

                if (config.Application.ShowTipsAtStartup && string.IsNullOrWhiteSpace(mFilenameOnStart)) {
                    TipOfTheDayToolStripMenuItemOnExecute(this, null);
                }
                else if (!string.IsNullOrWhiteSpace(mFilenameOnStart)) {
                    DoOpen(mFilenameOnStart);
                }
            }
        }

        private void ShowStatusBarMenuOnExecute(object sender, EventArgs e) {
            StatusStrip.Visible = !StatusStrip.Visible;
            ShowStatusBarMenuItem.Checked = StatusStrip.Visible;
        }

        private void ShowStatusBarMenuOnUpdate(object sender, EventArgs e) {
            // nothing here
        }

        private void CustomizeToolbarsMenuOnExecute(object sender, EventArgs e) {
            new ToolbarCustomizeDialog(mToolbars).ShowDialog();
        }

        private void CustomizeToolbarsMenuOnUpdate(object sender, EventArgs e) {
            // nothing
        }

        private void ViewProjectExplorerMenuOnExecute(object sender, EventArgs e) {
            if (ProjectExplorerToolStripMenuItem.Checked) {
                mDevCppWorkspaceManager.GetCurrentWorkspace().ShowView(mProjectView.ViewName);
            }
            else {
                mDevCppWorkspaceManager.GetCurrentWorkspace().HideView(mProjectView.ViewName);
            }
        }

        private void ViewProjectExplorerMenuOnUpdate(object sender, EventArgs e) {
            // nothing here
        }

        private void ViewBuildOutputMenuOnExecute(object sender, EventArgs e) {
            KryptonPage page = KryptonDockingManager.PageForUniqueName("Build Output");

            if (BuildOutputToolStripMenuItem.Checked) {
                KryptonDockingManager.ShowPage(page);
                SelectPageByUniqueName(page.UniqueName);
            }
            else {
                KryptonDockingManager.HidePage(page);
            }
        }

        private void ViewBuildOutputMenuOnUpdate(object sender, EventArgs e) {
            // nothing here
        }

        private void ViewErrorListMenuOnExecute(object sender, EventArgs e) {
            if (ErrorListToolStripMenuItem.Checked) {
                mDevCppWorkspaceManager.GetCurrentWorkspace().ShowView(mMessageListView.ViewName);
            }
            else {
                mDevCppWorkspaceManager.GetCurrentWorkspace().HideView(mMessageListView.ViewName);
            }
        }

        private void ViewErrorListMenuOnUpdate(object sender, EventArgs e) {
            // nothing here
        }

        private void FindResultsMenuOnExecute(object sender, EventArgs e) {
            if (FindResultsToolStripMenuItem.Checked) {
                mDevCppWorkspaceManager.SelectView(mFindResultsView.ViewName);
                //mDevCppWorkspaceManager.GetCurrentWorkspace().ShowView(mFindResultsView.ViewName);
            }
            else {
                mDevCppWorkspaceManager.GetCurrentWorkspace().HideView(mFindResultsView.ViewName);
            }
        }

        private void FindResultsMenuOnUpdate(object sender, EventArgs e) {
            // nothing here
        }

        private void BreakpointsViewMenuOnExecute(object sender, EventArgs e) {
            if (BreakpointsToolStripMenuItem.Checked) {
                mDevCppWorkspaceManager.SelectView(mBreakpointsView.ViewName);
                //mDevCppWorkspaceManager.GetCurrentWorkspactee().ShowView(mBreakpointsView.ViewName);
            }
            else {
                mDevCppWorkspaceManager.GetCurrentWorkspace().HideView(mBreakpointsView.ViewName);
            }
        }

        private void BreakpointsViewMenuOnUpdate(object sender, EventArgs e) {
            BreakpointsToolStripMenuItem.Enabled = mProject != null;
        }

        private void ToDoListMenuOnExecute(object sender, EventArgs e) {
            ToDoListDialog toDoListDialog = new ToDoListDialog();
            toDoListDialog.Units = mProject.UnitCollection;
            toDoListDialog.TextEditors = GetOpenEditors();
            toDoListDialog.CurrentUnit = GetActiveEditor()?.Unit;
            if (toDoListDialog.ShowDialog() == DialogResult.OK) {
                ToDoItem todoItem = toDoListDialog.SelectedToDoItem;
                Unit unit = mProject.UnitCollection.FindByFilename(todoItem.Filename);
                if (unit != null) {
                    DoOpenUnit(unit, -1, -1, todoItem.Position);
                }
            }
        }

        private void ToDoListMenuOnUpdate(object sender, EventArgs e) {
            ToDoListToolStripMenuItem.Enabled = mProject != null;
        }

        private void ToolbarsMenuDropDownOpeningEvent(object sender, EventArgs e) {
            MainToolStripMenu.Checked = MainToolStrip.Visible;
            EditToolStripMenu.Checked = EditToolStrip.Visible;
            SearchToolStripMenu.Checked = SearchToolStrip.Visible;
            ProjectToolStripMenu.Checked = ProjectToolStrip.Visible;
            CompileRunToolStripMenu.Checked = CompileRunToolStrip.Visible;
            SpecialToolStripMenu.Checked = SpecialToolStrip.Visible;
            OptionsToolStripMenu.Checked = OptionsToolStrip.Visible;
            ResourceToolStripMenu.Checked = ResourceToolStrip.Visible;
        }

        private void MainToolStripMenuClickEvent(object sender, EventArgs e) {
            MainToolStrip.Visible = !MainToolStrip.Visible;
        }

        private void EditToolStripMenuClickEvent(object sender, EventArgs e) {
            EditToolStrip.Visible = !EditToolStrip.Visible;
        }

        private void SearchToolStripMenuClickEvent(object sender, EventArgs e) {
            SearchToolStrip.Visible = !SearchToolStrip.Visible;
        }

        private void ProjectToolStripMenuClickEvent(object sender, EventArgs e) {
            ProjectToolStrip.Visible = !ProjectToolStrip.Visible;
        }

        private void CompileRunToolStripMenuClickEvent(object sender, EventArgs e) {
            CompileRunToolStrip.Visible = !CompileRunToolStrip.Visible;
        }

        private void AboutToolStripMenuOnExecute(object sender, EventArgs e) {
            new AboutDialog().ShowDialog();
        }

        private void OptionsToolStripMenu_Click(object sender, EventArgs e) {
            OptionsToolStrip.Visible = !OptionsToolStrip.Visible;
        }

        private void SpecialsToolStripMenuClickEvent(object sender, EventArgs e) {
            SpecialToolStrip.Visible = !SpecialToolStrip.Visible;
        }

        private void NewProjectMenuOnUpdate(object sender, EventArgs e) {
            //nothing
        }

        private void NewProjectMenuOnExecute(object sender, EventArgs e) {
            if (mProject != null) {
                DialogResult result = MessageBox.Show("A project is already opened. Do you want to close it?",
                    DevCpp.Utils.Constants.ApplicationName,
                    MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (result == System.Windows.Forms.DialogResult.OK) {
                    CloseProjectMenuOnExecute(this, null);
                }
                else {
                    return;
                }
            }

            NewProjectDialog dialog = new NewProjectDialog();
            if (dialog.ShowDialog() == DialogResult.OK) {
                try {
                    mProject = dialog.Project;
                    mProjectView.Project = mProject;
                    mBreakpointsView.Project = mProject;

                    if (mProject.UserOptions == null) {
                        mProject.UserOptions = new UserOptions();
                    }

                    // set project to recent collection
                    mMRUProjects.AddFirst(Path.Combine(mProject.BaseDir, mProject.FileName));

                    // force project browser to be showed
                    if (!ProjectExplorerToolStripMenuItem.Checked) {
                        ViewProjectExplorerMenuOnExecute(this, null);
                    }
                    UpdateApplicationTitle();
                    SetStatusbarMessage(string.Format("Project template created ({0})", mProject.ProjectType));
                }
                catch {
                    // TODO: display exception
                    mProject = null;
                    MessageBox.Show("Project could not be created. Please, check disk permissions and try again.",
                        DevCpp.Utils.Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void OpenMenuOnExecute(object sender, EventArgs e) {
            object selectedItem = mProjectView.SelectedItem;
            if (selectedItem != null && selectedItem is Unit) {
                DoOpenUnit((Unit)selectedItem, -1, -1, -1);
            }
        }

        private void ChooseExternalProgramOpenWithMenuOnExecute(object sender, EventArgs e) {
            object selectedItem = mProjectView.SelectedItem;
            if (selectedItem != null && selectedItem is Unit) {
                Unit unit = (Unit)selectedItem;
                Process p = Process.Start("rundll32.exe", "shell32.dll, OpenAs_RunDLL " + unit.FullPath);
            }
        }

        private void NewSourceFileMenuOnUpdate(object sender, EventArgs e) {
            NewSourceFileToolStripMenuItem.Enabled = NewSourceFileDropDownMenuItem.Enabled = mProject != null ? true : false;
        }

        private void NewSourceFileMenuOnExecute(object sender, EventArgs e) {
            DevCpp.Configuration.DevCpp config = ConfigurationSingleton.Instance.DevCpp;

            InputDialog dialog = new InputDialog();
            dialog.AllowEmpty = false;
            dialog.AllowPath = false;
            dialog.CheckExistingFilename = true;
            dialog.BaseDirectory = mProject.BaseDir;
            dialog.Title = "New Source File";
            dialog.Label = "New source file name:";
            DialogResult result = dialog.ShowDialog();

            if (result == System.Windows.Forms.DialogResult.OK) {
                string filename = dialog.Input;
                string defaultCode = null;

                if (Utils.Extensions.HasSourceExtension(filename) && ConfigurationSingleton.Instance.DevCpp.Editor.UseDefaultCode) {
                    defaultCode = ConfigurationSingleton.Instance.DevCpp.Editor.DefaultCode;
                }

                string folder = null;
                object item = mProjectView.SelectedItem;
                if (item != null) {
                    if (item.GetType() == typeof(Folder) && !mProjectView.IsCategoryView) {
                        folder = ((Folder)item).Name;
                    }
                }

                Unit unit = Unit.UnitHelper.CreateNew(Path.Combine(mProject.BaseDir, filename), mProject, folder, defaultCode);
                mProject.UnitCollection.Add(unit);
                DoOpenUnit(unit);
            }
        }

        private void NewResourceFileMenuOnExecute(object sender, EventArgs e) {
            InputDialog dialog = new InputDialog();
            dialog.AllowEmpty = false;
            dialog.AllowPath = false;
            dialog.CheckExtension = true;
            dialog.Extensions = new string[] { ".rc" };
            dialog.CheckExistingFilename = true;
            dialog.BaseDirectory = mProject.BaseDir;
            dialog.Title = "New Resource File";
            dialog.Label = "New resource file name:";
            DialogResult result = dialog.ShowDialog();

            if (result == System.Windows.Forms.DialogResult.OK) {
                string filename = dialog.Input;

                Unit unit = Unit.UnitHelper.CreateNew(Path.Combine(mProject.BaseDir, filename), mProject, "#include <windows.h>"); // here we use default #include content for resource files
                mProject.UnitCollection.Add(unit);
                DoOpenUnit(unit);
            }
        }

        private void NewResourceFileMenuOnUpdate(object sender, EventArgs e) {
            NewResourceFileToolStripMenuItem.Enabled = NewResourceFileDropDownMenuItem.Enabled = mProject != null ? true : false;
        }

        private bool DoSaveAll(bool onlyProject) {
            if (GetOpenEditors()?.Count == 0) {
                return false;
            }
            KryptonPage[] pages = KryptonDockableWorkspace.AllPages();
            foreach (KryptonPage page in pages) {
                TextEditor editor = (TextEditor)page.Tag;
                if (editor == null || editor.IsModified() == false || (onlyProject == true && editor.Unit.InProject == false)) {
                    continue;
                }
                Unit unit = editor.Unit;
                try {
                    if (unit.IsNew) {
                        // bring tab to front as the user can see content
                        SelectPageByUniqueName(unit.FullPath);
                        //KryptonWorkspaceCell.SelectedPage = page;

                        // user must select file location and name
                        SaveFileDialog dialog = new SaveFileDialog();
                        dialog.InitialDirectory = Environment.Environment.UserDefaultDirectory;
                        dialog.CheckFileExists = false;
                        dialog.CheckPathExists = true;
                        dialog.CreatePrompt = false;
                        dialog.OverwritePrompt = true;
                        dialog.ValidateNames = true;
                        dialog.Title = "Save File";
                        dialog.AddExtension = false;
                        dialog.FileName = unit.Filename;
                        dialog.Filter = FilterBuilder.FilterBuilderHelper.GetAllFilesFilter();
                        DialogResult result = dialog.ShowDialog();
                        if (result == DialogResult.OK) {
                            string filename = dialog.FileName;
                            unit.Filename = Path.GetFileName(filename);
                            unit.BaseFolder = Path.GetDirectoryName(dialog.FileName);
                        }
                        else {
                            continue;
                        }
                    }
                    editor.Save();
                    page.UniqueName = unit.FullPath;
                    page.Text = editor.Unit.Filename;
                }
                catch (Exception) {
                    MessageBox.Show("Problem when saving " + unit.Filename + ". Please, verify permissions and disk access and try again.",
                        DevCpp.Utils.Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            if (mProject != null) {
                ProjectHelper.Save(mProject);
            }
            TextOperationToolStripStatusLabel.Text = "All saved";
            return true;
        }

        private void SaveAllMenuOnExecute(object sender, EventArgs e) {
            DoSaveAll(false);
        }

        private void SaveAllMenuOnUpdate(object sender, EventArgs e) {
            SaveAllToolStripMenuItem.Enabled = SaveAllToolStripButton.Enabled = GetOpenEditors()?.Count > 0 || (mProject != null && GetOpenEditors()?.Count > 0);
        }

        #region Save File
        private void SaveFileMenuOnExecute(object sender, EventArgs e) {
            TextEditor editor = GetActiveEditor();
            if (editor == null || editor.IsModified() == false) {
                return;
            }
            Unit unit = editor.Unit;
            try {
                if (unit.IsNew) {
                    // user must select file location and name
                    SaveFileDialog dialog = new SaveFileDialog();
                    dialog.InitialDirectory = Environment.Environment.UserDefaultDirectory;
                    dialog.CheckFileExists = false;
                    dialog.CheckPathExists = true;
                    dialog.CreatePrompt = false;
                    dialog.OverwritePrompt = true;
                    dialog.ValidateNames = true;
                    dialog.Title = "Save File";
                    dialog.AddExtension = false;
                    dialog.FileName = unit.Filename;
                    dialog.Filter = FilterBuilder.FilterBuilderHelper.GetAllFilesFilter();
                    DialogResult result = dialog.ShowDialog();
                    if (result == DialogResult.OK) {
                        string filename = dialog.FileName;
                        unit.Filename = Path.GetFileName(filename);
                        unit.BaseFolder = Path.GetDirectoryName(dialog.FileName);
                    }
                    else {
                        // abort and don't save
                        return;
                    }
                }
                DoSave(editor);
                if (KryptonWorkspaceCell.SelectedPage != null) {
                    KryptonWorkspaceCell.SelectedPage.Text = editor.Unit.Filename;
                }
            }
            catch (Exception) {
                MessageBox.Show("Problem when saving current file. Please, verify permissions and disk access and try again.",
                    DevCpp.Utils.Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveFileMenuOnUpdate(object sender, EventArgs e) {
            SaveFileToolStripMenuItem.Enabled = SaveFileToolStripButton.Enabled = GetActiveEditor() != null && GetActiveEditor().IsModified();
        }
        #endregion

        private void UpdateApplicationTitle(IDEStateEnum state = IDEStateEnum.Idle) {
            string title = string.Empty;
            if (mProject != null) {
                if (state == IDEStateEnum.Running) {
                    title = String.Format("{0} - [{1}] (Running)", DevCpp.Utils.Constants.ApplicationName,
                        mProject.ProjectName);
                }
                else if (state == IDEStateEnum.Debugging) {
                    title = String.Format("{0} - [{1}] (Debugging)", DevCpp.Utils.Constants.ApplicationName,
                        mProject.ProjectName);
                }
                else if (state == IDEStateEnum.Building) {
                    title = String.Format("{0} - [{1}] (Building)", DevCpp.Utils.Constants.ApplicationName,
                        mProject.ProjectName);
                }
                else // idle IDE
                {
                    title = String.Format("{0} - [{1}]", DevCpp.Utils.Constants.ApplicationName,
                        mProject.ProjectName);
                    mIDEState = IDEStateEnum.Idle;
                }
            }
            else {
                title = String.Format("{0}", DevCpp.Utils.Constants.ApplicationName);
            }

            bool adm = (new WindowsPrincipal(WindowsIdentity.GetCurrent())).IsInRole(WindowsBuiltInRole.Administrator);

            if (this.InvokeRequired) {
                this.Invoke((MethodInvoker)(() => {
                    Text = title + (adm == true ? " (Administrator)" : string.Empty);
                }));
            }
            else {
                Text = title + (adm == true ? " (Administrator)" : string.Empty);
            }
        }

        #region Project Template Menu
        private void NewProjectTemplateMenuOnExecute(object sender, EventArgs e) {
            NewTemplateDialog dialog = new NewTemplateDialog();
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK) {
                TemplateManager.Instance.ReloadTemplates();
            }
        }

        private void NewProjectTemplateMenuOnUpdate(object sender, EventArgs e) {
            // nothing
        }
        #endregion

        private void WindowMenuDropDownOpeningEvent(object sender, EventArgs e) {
            int index = WindowToolStripMenuItem.DropDownItems.IndexOf(WindowsPlaceholderToolStripSeparatorMenuItem);

            int j = 0;
            for (j = WindowToolStripMenuItem.DropDownItems.Count - 2 /* we have the "List..." menu item at the end */;
                j > index; j--) {
                WindowToolStripMenuItem.DropDownItems.RemoveAt(j);
            }

            KryptonPage[] workspacePages = KryptonDockableWorkspace.AllPages();
            if (workspacePages == null || workspacePages.Length == 0) {
                WindowToolStripMenuItem.DropDownItems[index + 1].Enabled = false;
                return;
            }

            WindowToolStripMenuItem.DropDownItems[index + 1].Enabled = true;

            int k = index + 1;
            int m = 0;
            TextEditor activeTextEditor = GetActiveEditor();
            foreach (KryptonPage page in workspacePages) {
                TextEditor textEditor = (TextEditor)page.Tag;
                if (textEditor == null) {
                    continue;
                }
                Unit unit = textEditor.Unit;
                string name = unit.FullPath;
                ToolStripMenuItem mi = new ToolStripMenuItem("&" + (m + 1) + " " + name);
                mi.Tag = m;
                mi.Click += delegate (object sender2, EventArgs e2) {
                    int selected = (int)mi.Tag;
                    SelectPageByUniqueName(unit.FullPath);
                };

                if (unit.Equals(activeTextEditor.Unit)) {
                    mi.Checked = true;
                }
                m++;

                WindowToolStripMenuItem.DropDownItems.Insert(k++, mi);

                if (m >= 10) {
                    return;
                }
            }
        }

        private void OpenFileMenuOnExecute(object sender, EventArgs e) {
            DevCpp.Configuration.DevCpp config = ConfigurationSingleton.Instance.DevCpp;

            OpenFileDialog dialog = new OpenFileDialog();
            dialog.CheckFileExists = true;
            dialog.CheckPathExists = true;
            dialog.Multiselect = false;
            dialog.Title = "Open File...";

            if (mProject == null) {
                dialog.InitialDirectory = Environment.Environment.UserDefaultDirectory;
            }
            else {
                dialog.InitialDirectory = mProject.BaseDir;
            }
            dialog.Filter = FilterBuilder.FilterBuilderHelper.GetAllFilters();
            DialogResult result = dialog.ShowDialog();
            if (result == DialogResult.OK) {
                string filename = dialog.FileName;
                string path = dialog.FileName;

                Unit unit = Unit.UnitHelper.CreateFrom(filename);
                DoOpenUnit(unit);
            }
        }

        private void OpenProjectMenuOnExecute(object sender, EventArgs e) {
            DevCpp.Configuration.DevCpp config = ConfigurationSingleton.Instance.DevCpp;

            OpenFileDialog dialog = new OpenFileDialog();
            dialog.CheckFileExists = true;
            dialog.CheckPathExists = true;
            dialog.Multiselect = false;
            dialog.Title = "Open Project...";

            if (mProject == null) {
                dialog.InitialDirectory = Environment.Environment.UserDefaultDirectory;
            }
            else {
                dialog.InitialDirectory = mProject.BaseDir;
            }
            FilterBuilder fb = new FilterBuilder();
            fb.Append(FileFilterEnum.ProjectFiles);
            dialog.Filter = fb.ToString();
            DialogResult result = dialog.ShowDialog();
            if (result == DialogResult.OK) {
                string filename = dialog.FileName;
                DoOpenProject(filename);
            }
        }

        private void DoOpen(string filename) {
            if (string.IsNullOrWhiteSpace(filename)) {
                return;
            }
            if (Path.HasExtension(filename)) {
                string extension = Path.GetExtension(filename);
                if (extension.Equals(".ndev")) {
                    DoOpenProject(filename);
                }
                else {
                    DoOpenUnit(filename);
                }
            }
        }

        private void DoOpenProject(string filename) {
            if (string.IsNullOrWhiteSpace(filename)) {
                return;
            }

            // check if there is already an open project
            if (mProject != null) {
                DialogResult result = MessageBoxEx.Show("Save all changes and close current project?", DevCpp.Utils.Constants.ApplicationName, MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (result == System.Windows.Forms.DialogResult.Cancel) {
                    return;
                }
                CloseProjectMenuOnExecute(this, null);
            }

            try {
                mProject = ProjectHelper.Load(filename);
                mProjectView.Project = mProject;
                mBreakpointsView.Project = mProject;

                ParserManager parserManager = ParserManager.Instance;
                parserManager.Enqueue(mProject.UnitCollection.ToList<Unit>());

                // set project to recent collection
                mMRUProjects.AddFirst(Path.Combine(mProject.BaseDir, mProject.FileName));

                if (mProject.UserOptions == null) {
                    mProject.UserOptions = new UserOptions();
                }

                // force project browser to be showed
                if (!ProjectExplorerToolStripMenuItem.Checked) {
                    ViewProjectExplorerMenuOnExecute(this, null);
                }

                // Start AutoSave?
                DevCpp.Configuration.DevCpp config = ConfigurationSingleton.Instance.DevCpp;
                if (config.Editor.AutoSave.Enabled) {
                    mAutoSaveTimer.Start();
                }
                UpdateApplicationTitle();
            }
            catch (UnauthorizedAccessException) {
                MessageBoxEx.Show("You do not have write permissions for this project location. Please, check permissions and try again.",
                    BuildConfig.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception) {
                MessageBoxEx.Show("The selected project file is invalid or corrupted and could not be opened.",
                    BuildConfig.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ParseProgressHandler(object sender, ParseProgressEventArgs e) {
            switch (e.Stage) {
                case ParseProgressEventArgs.ParseStageEnum.Started:
                    mStopWatch = new Stopwatch();
                    mStopWatch.Start();

                    // update IDE state
                    mIDEState = IDEStateEnum.Processing;

                    // make them visible
                    Invoke(new MethodInvoker(delegate () {
                        BuildStageToolStripStatusLabel.Visible = true;
                        BuildProgressToolStripProgressBar.Visible = true;
                        TextOperationToolStripStatusLabel.Text = "Loading project...";
                    }));
                    break;

                case ParseProgressEventArgs.ParseStageEnum.Parsing:
                    Invoke(new MethodInvoker(delegate () {
                        BuildStageToolStripStatusLabel.Text = e.Stage.ToString() + " " + e.Filename;
                        BuildProgressToolStripProgressBar.Value = (int)e.Progress;
                    }));
                    break;

                case ParseProgressEventArgs.ParseStageEnum.Finished:
                    mStopWatch.Stop();
                    TimeSpan ts = mStopWatch.Elapsed;

                    Invoke(new MethodInvoker(delegate () {
                        // make them invisible again
                        BuildStageToolStripStatusLabel.Visible = false;
                        BuildProgressToolStripProgressBar.Visible = false;
                        lock (mProject) {
                            TextOperationToolStripStatusLabel.Text = string.Format("Project loaded ({0} files parsed in {1:0}.{2:0000} seconds)", mProject.UnitCollection.Count,
                                ts.Seconds, ts.Milliseconds / 10);
                        }
                    }));

                    // update IDE state
                    mIDEState = IDEStateEnum.Idle;
                    break;
            }
            return;
        }

        #region I/O support methods
        private bool DoSave(TextEditor editor, bool force = false) {
            if (editor == null) {
                return false;
            }
            try {
                editor.Save(force);

                string filename = editor.Unit.Filename;

                if (mProject.UserOptions?.Bookmarks.ContainsKey(filename) == false) {
                    mProject.UserOptions?.Bookmarks.Add(filename, editor.Unit.Bookmarks.ToList());
                }
                if (mProject.UserOptions?.Breakpoints.ContainsKey(filename) == false) {
                    mProject.UserOptions?.Breakpoints.Add(filename, editor.Unit.Breakpoints.ToList());
                }

                return true;
            }
            catch {
                MessageBox.Show("Problem when saving current file. Please, verify permissions and disk access and try again.",
                    DevCpp.Utils.Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void SelectPageByUniqueName(string uniqueName) {
            KryptonPage page = KryptonDockingManager.PageForUniqueName(uniqueName);
            if (page == null) {
                return;
            }
            foreach (var workspaceCell in KryptonDockingManager.Cells) {
                foreach (var workspacePage in workspaceCell.Pages) {
                    if (page.UniqueName.Equals(workspacePage.UniqueName)) {
                        workspaceCell.SelectedPage = page;
                        workspaceCell.Focus();
                        return;
                    }
                }
            }
        }

        //private void DoOpenUnit(string filename, int line = 1, int column = 1, bool markError = false)
        //{
        //    Unit unit = Unit.UnitHelper.CreateFrom(filename);
        //    DoOpenUnit(unit, line, column, 1, markError);
        //}

        private void DoOpenUnit(string filename, int line = 1, int column = 1, bool readOnly = false, bool ephemeral = false) {
            Unit unit = Unit.UnitHelper.CreateFrom(filename, readOnly, ephemeral);
            DoOpenUnit(unit, line, column, 1);
        }

        private void DoOpenUnit(Unit unit, int line = 1, int column = 1, int position = -1) {
            // check if the unit is already opened
            Collection<TextEditor> openEditors = GetOpenEditors();
            if (openEditors != null) {
                for (int i = 0; i < openEditors.Count; i++) {
                    TextEditor textEditor = openEditors[i];
                    if (textEditor != null && textEditor.Unit.Equals(unit)) {
                        SelectPageByUniqueName(unit.FullPath);
                        textEditor.SetFocus();

                        if (position == -1) {
                            textEditor.GoToLine(line);
                        }
                        else {
                            textEditor.GoToPosition(position);
                        }
                        return;
                    }
                }
            }

            KryptonPage page = CreatePageAndSetupEditor(unit);
            if (page == null) {
                return;
            }

            TextEditor editor = (TextEditor)page.Tag;
            editor.SetFocus();

            // make editor read-only if we are debugging
            if (mDebugSession.State != DebugSessionStateEnum.Idle) {
                editor.ReadOnly(true);
            }

            if (position != -1) {
                editor.GoToPosition(position);
            }
            else if (line != -1) {
                editor.GoToLine(line);
            }

            // force resource toolstrip to be visible
            if (unit.IsResource) {
                ResourceToolStripMenu.Checked = ResourceToolStrip.Visible = true;
            }

            if (KryptonDockableWorkspace.CellCount == 0) {
                KryptonWorkspaceCell = new KryptonWorkspaceCell();
                KryptonDockableWorkspace.Root.Children.Add(KryptonWorkspaceCell);
                KryptonDockableWorkspace.ActiveCell = KryptonWorkspaceCell;
            }

            KryptonDockableWorkspace.FirstCell().Pages.Add(page);
            SelectPageByUniqueName(unit.FullPath);
        }

        private KryptonPage CreatePageAndSetupEditor(Unit unit) {
            KryptonPage page = new KryptonPage();
            page.Text = unit.Filename;
            TextEditor editor = new TextEditor(page, EditorContextMenu);
            page.Tag = editor;
            page.ContextMenuStrip = EditorContextMenu;
            page.Controls[0].Dock = DockStyle.Fill;
            page.ToolTipStyle = LabelStyle.ToolTip;
            page.ToolTipTitle = unit.FullPath;
            page.ClearFlags(KryptonPageFlags.DockingAllowClose | KryptonPageFlags.DockingAllowFloating /*| KryptonPageFlags.AllowPageDrag*/ | KryptonPageFlags.DockingAllowDropDown
                | KryptonPageFlags.DockingAllowDocked | KryptonPageFlags.DockingAllowNavigator | KryptonPageFlags.DockingAllowAutoHidden);
            page.UniqueName = unit.FullPath;
            page.TextTitle = unit.Filename;
            page.KryptonContextMenu = null;
            page.ContextMenu = null;

            editor.Unit = unit;

            try {
                editor.EditorTextChanged += EditorTextChangedEvent;
                editor.EditorCaretPositionChanged += EditorCaretPositionChangedEvent;
                editor.EditorMarginClicked += EditorMarginClickedEvent;
                editor.SetOvertype(mOvertype);

                if (!unit.IsNew) {
                    editor.Load(unit.IsReadOnly);
                }

                EncodingToolStripStatusLabel.Text = editor.GetEncoding().CapitalizedHeaderName;
                EditorCaretPositionChangedEvent(null);
            }
            catch (Exception) {
                MessageBox.Show("Could not load unit file. Please, check permissions and disk access and try again.",
                    DevCpp.Utils.Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            DevCpp.Configuration.DevCpp config = ConfigurationSingleton.Instance.DevCpp;

            EditorUtils.ApplyConfiguration(editor, config.Editor);
            if (mProject != null) {
                EditorUtils.ApplyPreprocessorDefinitions(editor, mProject);
            }

            return page;
        }
        #endregion

        private void EditorCaretPositionChangedEvent(KeyEventArgs e) {
            TextEditor editor = GetActiveEditor();
            if (editor == null) {
                return;
            }
            TextEditor.Position p = editor.GetCursorPosition();
            TextPositionToolStripStatusLabel.Text = string.Format("{0}:{1}", p.Line, p.Column);
            FileLengthToolStripStatusLabel.Text = editor.Lines.Count + " lines";
        }

        public void EditorTextChangedEvent(EditorTextNotificationEventArgs e) {
            Unit unit = e.Unit;
            KryptonPage page = GetPageFromUnit(unit);
            string caption = unit.Filename;
            if (e.Event == EditorTextNotificationEventArgs.EnumEditorEvent.Modified) {
                caption = "[*] " + unit.Filename;
                TextModifiedToolStripStatusLabel.Text = "Modified";
            }
            else if (e.Event == EditorTextNotificationEventArgs.EnumEditorEvent.Restored) {
                TextModifiedToolStripStatusLabel.Text = string.Empty;
            }
            else if (e.Event == EditorTextNotificationEventArgs.EnumEditorEvent.Saved) {
                TextOperationToolStripStatusLabel.Text = "File saved";
                TextModifiedToolStripStatusLabel.Text = string.Empty;
            }
            else if (e.Event == EditorTextNotificationEventArgs.EnumEditorEvent.Insert) {
                TextInsertToolStripStatusLabel.Text = "Insert";
                // apply insert/overtype mode to all open editors
                Collection<TextEditor> textEditors = GetOpenEditors();
                foreach (var textEditor in textEditors) {
                    textEditor.SetOvertype(false);
                }
                mOvertype = false;
            }
            else if (e.Event == EditorTextNotificationEventArgs.EnumEditorEvent.Overtype) {
                TextInsertToolStripStatusLabel.Text = "Overtype";
                // apply insert/overtype mode to all open editors
                Collection<TextEditor> textEditors = GetOpenEditors();
                foreach (var textEditor in textEditors) {
                    textEditor.SetOvertype(true);
                }
                mOvertype = true;
            }
            else if (e.Event == EditorTextNotificationEventArgs.EnumEditorEvent.Focused) {
                mProjectView.SelectedItem = e.Unit;
                return;
            }
            page.Text = caption;
            page.ToolTipBody = unit.FullPath;
        }

        private void EditorMarginClickedEvent(EditorMarginClickEventArgs e) {
            if (!e.Unit.InProject) {
                return; // do nothing
            }
            // otherwise, set a breakpoint (the only action when clicking a margin for now)
            ToggleBreakpoint(e.Unit, e.Line);
        }

        private void ProjectOptionsMenuOnUpdate(object sender, EventArgs e) {
            ProjectOptionsToolStripMenuItem.Enabled = ProjectOptionsToolStripButton.Enabled = ProjectOptionsToolStripContextMenuItem.Enabled =
                mProject != null ? true : false;
        }

        private void ProjectOptionsMenuOnExecute(object sender, EventArgs e) {
            ProjectOptionsDialog dialog = new ProjectOptionsDialog();
            dialog.DevProject = mProject;
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK) {
                mProject = dialog.DevProject;

                // make project 'dirty' to force rebuild.
                mProject.IsDirty = true;

                foreach (TextEditor editor in GetOpenEditors()) {
                    EditorUtils.ApplyPreprocessorDefinitions(editor, mProject);
                }
                // auto-save project
                ProjectHelper.Save(mProject);
            }
        }

        private void ExitMenuClickEvent(object sender, EventArgs e) {
            this.Close();
        }

        private void MainFormClosingEvent(object sender, FormClosingEventArgs e) {
            DevCpp.Configuration.DevCpp config = ConfigurationSingleton.Instance.DevCpp;

            if (config.Application.ConfirmOnExit) {
                bool check = false;
                DialogResult result = MessageBoxEx.Show("Are you sure you want to quit?", Constants.ApplicationName, "Don't show me again", ref check,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                if (result == DialogResult.No) {
                    e.Cancel = true;
                    return;
                }
                if (check == true) { // don't show me again
                    config.Application.ConfirmOnExit = false;
                }
            }

            if (mIDEState != IDEStateEnum.Idle) {
                string message = string.Empty;
                if (mIDEState == IDEStateEnum.Running) {
                    message = "Your program is running. Stop and close?";
                }
                else if (mIDEState == IDEStateEnum.Debugging) {
                    message = "A debugging session is active. Stop all tasks and close?";
                }
                else if (mIDEState == IDEStateEnum.Building) {
                    message = "Project is currently building. Stop all tasks and close?";
                }
                DialogResult result = MessageBox.Show(message, Constants.ApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (result == DialogResult.No) {
                    e.Cancel = true;
                    return;
                }
            }

            // stop pending tasks (debug and/or executable)
            if (ProcessHelper.Instance.IsRunning) {
                ProcessHelper.Instance.Stop();
                Thread.Sleep(2000); // give time to finish all events
            }

            // close any pending debugger sessions
            try {
                mDebugSession.Disconnect();
            }
            catch (Exception) {
                // just ignore
            }

            // close current project if any
            if (DoCloseAll() == false) {
                e.Cancel = true;
                return;
            }

            if (mProject != null) {
                ProjectHelper.Save(mProject);

                mProjectView.Project = null;
                mProject = null;

                UpdateApplicationTitle();
            }

            // save toolbars' positions
            Collection<Toolbar> toolbars = new Collection<Toolbar>();
            toolbars.Add(new Toolbar() {
                Type = ToolbarEnum.Main,
                Top = MainToolStrip.Top,
                Left = MainToolStrip.Left,
                Visible = MainToolStrip.Visible
            });
            toolbars.Add(new Toolbar() {
                Type = ToolbarEnum.Edit,
                Top = EditToolStrip.Top,
                Left = EditToolStrip.Left,
                Visible = EditToolStrip.Visible
            });
            toolbars.Add(new Toolbar() {
                Type = ToolbarEnum.Search,
                Top = SearchToolStrip.Top,
                Left = SearchToolStrip.Left,
                Visible = SearchToolStrip.Visible
            });
            toolbars.Add(new Toolbar() {
                Type = ToolbarEnum.Project,
                Top = ProjectToolStrip.Top,
                Left = ProjectToolStrip.Left,
                Visible = ProjectToolStrip.Visible
            });
            toolbars.Add(new Toolbar() {
                Type = ToolbarEnum.Compile,
                Top = CompileRunToolStrip.Top,
                Left = CompileRunToolStrip.Left,
                Visible = CompileRunToolStrip.Visible
            });
            toolbars.Add(new Toolbar() {
                Type = ToolbarEnum.Special,
                Top = SpecialToolStrip.Top,
                Left = SpecialToolStrip.Left,
                Visible = SpecialToolStrip.Visible
            });
            toolbars.Add(new Toolbar() {
                Type = ToolbarEnum.Resource,
                Top = ResourceToolStrip.Top,
                Left = ResourceToolStrip.Left,
                Visible = ResourceToolStrip.Visible
            });
            toolbars.Add(new Toolbar() {
                Type = ToolbarEnum.Options,
                Top = OptionsToolStrip.Top,
                Left = OptionsToolStrip.Left,
                Visible = OptionsToolStrip.Visible
            });

            config.Application.ViewProjectBrowser = ProjectExplorerToolStripMenuItem.Checked;
            config.Application.Statusbar = StatusStrip.Visible;
            config.Application.ToolbarsCollection = toolbars;

            config.Application.Maximized = (WindowState == FormWindowState.Maximized ? true : false);
            config.Application.Width = Width;
            config.Application.Height = Height;
            config.Application.X = Location.X;
            config.Application.Y = Location.Y;

            // save history files
            config.Application.HistoryFilesCollection = mMRUFiles;
            config.Application.HistoryProjectsCollection = mMRUProjects;

            ConfigurationSingleton.Instance.DevCpp = config;
            ConfigurationSingleton.Instance.Save();
        }

        private void AddToProjectMenuOnUpdate(object sender, EventArgs e) {
            AddToProjectToolStripMenuItem.Enabled = AddToProjectToolStripButton.Enabled = (mProject != null ? true : false);
        }

        private void AddToProjectMenuOnExecute(object sender, EventArgs e) {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.CheckFileExists = true;
            dialog.CheckPathExists = true;
            dialog.Title = "Add File";
            dialog.Multiselect = true;

            if (mProject == null) {
                dialog.InitialDirectory = Environment.Environment.UserDefaultDirectory;
            }
            else {
                dialog.InitialDirectory = mProject.BaseDir;
            }
            dialog.Filter = FilterBuilder.FilterBuilderHelper.GetAllKnownFilesFilter();
            DialogResult result = dialog.ShowDialog();
            if (result == DialogResult.OK) {
                string[] filenames = dialog.FileNames;

                string folder = String.Empty;
                object item = mProjectView.SelectedItem;
                if (item != null) {
                    if (item.GetType() == typeof(Folder)) {
                        folder = ((Folder)item).Name;
                    }
                }

                foreach (string filename in filenames) {
                    //string path = Utils.Util.GetPathRelativeTo(_project.BaseDir, filename);
                    Unit unit = Unit.UnitHelper.CreateFrom(filename, mProject, folder);

                    if (mProject.UnitCollection.Contains(unit)) {
                        MessageBox.Show("The file " + filename +
                            " already exists in the current project.\r\n\r\nPlease, select a different one.",
                            DevCpp.Utils.Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        continue;
                    }
                    mProject.UnitCollection.Add(unit);
                }
                ProjectHelper.Save(mProject);
            }
        }

        private void GoToLineMenuOnExecute(object sender, EventArgs e) {
            TextEditor editor = GetActiveEditor();
            int lines = editor.Lines.Count;
            GoToLineDialog dialog = new GoToLineDialog(1, lines);
            DialogResult result = dialog.ShowDialog();
            if (result == System.Windows.Forms.DialogResult.OK) {
                editor.GoToLine(dialog.Line);
            }
        }

        private void GoToLineMenuOnUpdate(object sender, EventArgs e) {
            GoToLineToolStripMenuItem.Enabled = GoToLineToolStripButton.Enabled = GetActiveEditor() != null;
        }

        private void GoToFunctionMenuOnExecute(object sender, EventArgs e) {
            GoToFunctionDialog dialog = new GoToFunctionDialog();
            dialog.Unit = GetActiveEditor().Unit;
            dialog.ShowDialog();
        }

        private void GoToFunctionMenuOnUpdate(object sender, EventArgs e) {
            GoToFunctionToolStripMenuItem.Enabled = GoToLineToolStripButton.Enabled = GetActiveEditor() != null;
        }

        private void CopyMenuOnExecute(object sender, EventArgs e) {
            TextEditor editor = GetActiveEditor();
            editor.Copy();
        }

        private void CopyMenuOnUpdate(object sender, EventArgs e) {
            CopyToolStripMenuItem.Enabled = GetActiveEditor() != null && GetActiveEditor().CanCopy();
        }

        private void CutMenuOnExecute(object sender, EventArgs e) {
            TextEditor editor = GetActiveEditor();
            editor.Cut();
        }

        private void CutMenuOnUpdate(object sender, EventArgs e) {
            CutToolStripMenuItem.Enabled = GetActiveEditor() != null && GetActiveEditor().HasSelection();
        }

        private void PasteMenuOnExecute(object sender, EventArgs e) {
            TextEditor editor = GetActiveEditor();
            editor.Paste();
        }

        private void PasteMenuOnUpdate(object sender, EventArgs e) {
            PasteToolStripMenuItem.Enabled = GetActiveEditor() != null && GetActiveEditor().CanPaste();
        }

        private void ToggleBreakpointOnExecute(object sender, EventArgs e) {
            TextEditor editor = GetActiveEditor();
            if (editor == null) {
                return;
            }
            int line = editor.GetCursorPosition().Line;
            ToggleBreakpoint(editor.Unit, line);
        }

        private void ToggleBreakpoint(Unit unit, int line) {
            if (DebugSession.Instance.State == DebugSessionStateEnum.Running) {
                MessageBoxEx.Show("You cannot add or remove breakpoints while a debug session is running.", BuildConfig.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                return;
            }

            if (GetActiveEditor().IsEmptyLine(line)) {
                // we may have a breakpoint set on an empty line, so let's remove it in this case
                if (unit.Breakpoints.Contains(line)) {
                    // then, remove rather than add
                    unit.Breakpoints.Remove(line);
                    return;
                }

                // ... and just return
                return;
            }
            if (DebugSession.Instance.State == DebugSessionStateEnum.Stopped) {

                // check if breakpoint already exists for this line
                if (unit.Breakpoints.Contains(line)) {
                    // then, remove rather than add
                    Breakpoint oldBreakpoint = unit.Breakpoints.Get(line);
                    mDebugSession.UnsetBreakpoint(oldBreakpoint.Number);
                    unit.Breakpoints.Remove(line);
                    return;
                }
                Breakpoint breakpoint = new Breakpoint() {
                    Enabled = true,
                    Line = line
                };
                unit.Breakpoints.Add(breakpoint);

                Debugger.Entities.Breakpoint bp = mDebugSession.SetBreakpoint(unit.FullPath, line);

                unit.Breakpoints.Remove(breakpoint);

                Breakpoint newBreakpoint = new Breakpoint();
                if (bp == null) { // breakpoint is invalid
                    newBreakpoint.Enabled = false;
                    newBreakpoint.Number = 0;
                    newBreakpoint.Line = line;
                    newBreakpoint.State = BreakpointStateEnum.Invalid;
                }
                else {
                    // update the breakpoints with proper information
                    newBreakpoint.Number = bp.Number;
                    newBreakpoint.Enabled = bp.Enabled;
                    newBreakpoint.Line = bp.Line; // do we have a line change?
                    newBreakpoint.Filename = bp.Filename;

                    if (bp.Line != breakpoint.Line) { // breakpoint has moved
                        newBreakpoint.State = BreakpointStateEnum.Moved;
                    }
                    else {
                        newBreakpoint.State = BreakpointStateEnum.Created;
                    }
                }

                // TODO: if a breakpoint is in moved state, then we need to check if a breakpoint already exists in that new position

                // this will trigger a collection change that will update markers in the text editor,
                // but do not add the breakpoint if another one exists in the same line
                if (!unit.Breakpoints.Contains(newBreakpoint.Line)) {
                    unit.Breakpoints.Add(newBreakpoint);
                }

                // if debug session is on going and breakpoint is invalid, then we don't store it for later, we just remove it
                if (newBreakpoint.State == BreakpointStateEnum.Invalid && DebugSession.Instance.State == DebugSessionStateEnum.Stopped) {
                    if (mBreakpointInvalidDontShow == false) {
                        MessageBoxEx.Show("The breakpoint is invalid and it will be removed from this debug session.", BuildConfig.ApplicationName, "Don't show me again", ref mBreakpointInvalidDontShow, MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    }
                    unit.Breakpoints.Remove(newBreakpoint);
                    return;
                }

                if (newBreakpoint.State == BreakpointStateEnum.Moved && mBreakpointMovedDontShow == false) {
                    MessageBoxEx.Show("The breakpoint has moved to line " + newBreakpoint.Line + ".", BuildConfig.ApplicationName, "Don't show me again", ref mBreakpointMovedDontShow, MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
            }
            else {
                if (unit.Breakpoints.Contains(line)) {
                    unit.Breakpoints.Remove(line);
                }
                else {
                    unit.Breakpoints.Add(new Breakpoint() {
                        Enabled = true,
                        Line = line
                    });
                }
            }
        }

        private void ToggleBreakpointOnUpdate(object sender, EventArgs e) {
            ToggleBreakpointToolStripMenuItem.Enabled = GetActiveEditor() != null && GetActiveEditor().Unit.InProject;
        }

        private void UndoMenuOnExecute(object sender, EventArgs e) {
            TextEditor editor = GetActiveEditor();
            editor.Undo();
        }

        private void UndoMenuOnUpdate(object sender, EventArgs e) {
            UndoToolStripMenuItem.Enabled = UndoContextMenuItem.Enabled = UndoToolStripButton.Enabled = GetActiveEditor() != null && GetActiveEditor().CanUndo();
        }

        private void RedoMenuOnExecute(object sender, EventArgs e) {
            TextEditor editor = GetActiveEditor();
            editor.Redo();
        }

        private void RedoMenuOnUpdate(object sender, EventArgs e) {
            RedoToolStripMenuItem.Enabled = RedoContextMenuItem.Enabled = RedoToolStripButton.Enabled = GetActiveEditor() != null && GetActiveEditor().CanRedo();
        }

        private void SelectAllMenuOnExecute(object sender, EventArgs e) {
            TextEditor editor = GetActiveEditor();
            editor.SelectAll();
        }

        private void SelectAllMenuOnUpdate(object sender, EventArgs e) {
            SelectAllToolStripMenuItem.Enabled = GetActiveEditor() != null;
        }

        private void FormatCodeMenuOnExecute(object sender, EventArgs e) {
            TextEditor textEditor = GetActiveEditor();
            if (textEditor == null) {
                return;
            }
            string formattedText = AStyleInterface.Instance.FormatSource(textEditor.GetText(),
                AStyleFormattingOptions.Builder(ConfigurationSingleton.Instance.DevCpp.Editor.CodeFormatting, ConfigurationSingleton.Instance.DevCpp.Editor.IndentSize));
            if (string.IsNullOrWhiteSpace(formattedText)) {
                return;
            }

            textEditor.SetText(formattedText, true);

            TextOperationToolStripStatusLabel.Text = "Document formatted";
        }

        private void FormatCodeMenuOnUpdate(object sender, EventArgs e) {
            FormatCodeToolStripMenuItem.Enabled = GetActiveEditor() != null;
        }

        private void DeleteLineMenuOnExecute(object sender, EventArgs e) {
            TextEditor textEditor = GetActiveEditor();
            if (textEditor == null) {
                return;
            }
            if (textEditor.HasSelection()) {
                textEditor.Delete();
            }
            else {
                textEditor.DeleteLine();
            }
        }

        private void DeleteLineMenuOnUpdate(object sender, EventArgs e) {
            DeleteLineToolStripMenuItem.Enabled = GetActiveEditor() != null && GetActiveEditor().Lines.Count > 0;
        }

        private void DuplicateLineMenuOnExecute(object sender, EventArgs e) {
            TextEditor textEditor = GetActiveEditor();
            if (textEditor == null) {
                return;
            }
            textEditor.DuplicateLine();
        }

        private void DuplicateLineMenuOnUpdate(object sender, EventArgs e) {
            DuplicateLineToolStripMenuItem.Enabled = GetActiveEditor() != null && GetActiveEditor().Lines.Count > 0;
        }

        private void AddToDoItemMenuOnExecute(object sender, EventArgs e) {
            AddToDoDialog addToDoItemDialog = new AddToDoDialog();
            if (addToDoItemDialog.ShowDialog() == DialogResult.OK) {
                TextEditor textEditor = GetActiveEditor();
                textEditor?.InsertText(addToDoItemDialog.ToDo.ToString());
            }
        }

        private void AddToDoItemMenuOnUpdate(object sender, EventArgs e) {

        }

        private void CommentMenuOnExecute(object sender, EventArgs e) {
            GetActiveEditor()?.Comment();
        }

        private void CommentMenuOnUpdate(object sender, EventArgs e) {
            CommentToolStripMenuItem.Enabled = GetActiveEditor() != null && GetActiveEditor().Lines.Count > 0;
        }

        private void UncommentMenuOnExecute(object sender, EventArgs e) {
            GetActiveEditor()?.Uncomment();
        }

        private void UncommentMenuOnUpdate(object sender, EventArgs e) {
            UncommentToolStripMenuItem.Enabled = GetActiveEditor() != null && GetActiveEditor().Lines.Count > 0;
        }

        private void FoldAllMenuOnExecute(object sender, EventArgs e) {
            GetActiveEditor()?.FoldAll();
        }
        private void ToggleInlineCommentMenuOnExecute(object sender, EventArgs e) {
            GetActiveEditor()?.ToggleInlineComment();
        }

        private void ToggleInlineCommentMenuOnUpdate(object sender, EventArgs e) {
            ToggleInlineCommentToolStripMenuItem.Enabled = GetActiveEditor() != null && GetActiveEditor().HasSelection();
        }
        private void FoldAllMenuOnUpdate(object sender, EventArgs e) {
            FoldAllToolStripMenuItem.Enabled = GetActiveEditor() != null && ConfigurationSingleton.Instance.DevCpp.Editor.Gutter.ShowCodeFolding;
        }

        private void UnfoldAllMenuOnExecute(object sender, EventArgs e) {
            GetActiveEditor()?.UnfoldAll();
        }

        private void UnfoldAllMenuOnUpdate(object sender, EventArgs e) {
            UnfoldAllToolStripMenuItem.Enabled = GetActiveEditor() != null && ConfigurationSingleton.Instance.DevCpp.Editor.Gutter.ShowCodeFolding;
        }

        private void InsertCodeSnippet(string snippet) {
            TextEditor editor = GetActiveEditor();
            if (editor != null) {
                // do we have a placeholder for position? "*|*"
                int index = snippet.IndexOf("*|*");
                if (index != -1) {
                    snippet = snippet.Replace("*|*", "");
                    editor.InsertText(snippet, index);
                }
                else {
                    editor.InsertText(snippet);
                }
            }
        }

        private void WindowListMenuOnExecute(object sender, EventArgs e) {
            KryptonPage[] workspacePages = KryptonDockableWorkspace.AllPages();
            if (workspacePages == null || workspacePages.Length == 0) {
                return;
            }

            Collection<Unit> units = new Collection<Unit>();
            foreach (KryptonPage page in workspacePages) {
                TextEditor textEditor = (TextEditor)page.Tag;
                if (textEditor == null) {
                    continue;
                }
                units.Add(textEditor.Unit);
            }

            WindowListDialog dialog = new WindowListDialog();
            dialog.Units = units;
            DialogResult result = dialog.ShowDialog();
            if (result == System.Windows.Forms.DialogResult.OK && dialog.SelectedUnit != null) {
                SelectPageByUniqueName(dialog.SelectedUnit.FullPath);
            }
        }

        private void WindowListMenuOnUpdate(object sender, EventArgs e) {
            // nothing
        }

        #region Next Window
        private void NextWindowMenuOnExecute(object sender, EventArgs e) {
            KryptonPage[] workspacePages = KryptonDockableWorkspace.AllPages();

            if (workspacePages.Length <= 1) {
                return;
            }
            KryptonWorkspaceCell activeCell = KryptonDockableWorkspace.ActiveCell;
            KryptonPage activePage = activeCell.SelectedPage;
            int i = -1;
            for (i = 0; i < workspacePages.Length; i++) {
                KryptonPage page = workspacePages[i];
                if (page.UniqueName.Equals(activePage.UniqueName)) {
                    break;
                }
            }

            if (i != -1) {
                if (i < workspacePages.Length - 1) {
                    i++;
                }
                else { // wrap around
                    i = 0;
                }
            }
            else {
                return;
            }

            KryptonPage nextPage = workspacePages[i];
            SelectPageByUniqueName(nextPage.UniqueName);
        }

        private void NextWindowMenuOnUpdate(object sender, EventArgs e) {
            NextWindowToolStripMenuItem.Enabled = GetOpenEditors().Count == 0 ? false : true;
        }
        #endregion

        #region Previous Window
        private void PreviousWindowMenuOnExecute(object sender, EventArgs e) {
            KryptonPage[] workspacePages = KryptonDockableWorkspace.AllPages();

            if (workspacePages.Length <= 1) {
                return;
            }
            KryptonWorkspaceCell activeCell = KryptonDockableWorkspace.ActiveCell;
            KryptonPage activePage = activeCell.SelectedPage;
            int i = -1;
            for (i = 0; i < workspacePages.Length; i++) {
                KryptonPage page = workspacePages[i];
                if (page.UniqueName.Equals(activePage.UniqueName)) {
                    break;
                }
            }

            if (i != -1) {
                if (i > 0) {
                    i--;
                }
                else { // wrap around
                    i = workspacePages.Length - 1;
                }
            }
            else {
                return;
            }

            KryptonPage nextPage = workspacePages[i];
            SelectPageByUniqueName(nextPage.UniqueName);
        }

        private void PreviousWindowMenuOnUpdate(object sender, EventArgs e) {
            PreviousWindowToolStripMenuItem.Enabled = GetOpenEditors().Count == 0 ? false : true;
        }
        #endregion

        private bool DoCloseAll() {
            KryptonPage activePage = KryptonDockableWorkspace.ActivePage;

            bool cancel = DoClose(activePage); // closes the current tab first
            if (!cancel) {
                return false;
            }

            KryptonPage[] pages = KryptonDockableWorkspace.AllPages();
            foreach (KryptonPage page in pages) {
                cancel = DoClose(page);
                if (!cancel) {
                    return false;
                }
            }
            return true;
        }

        private bool DoCloseAllExceptThis(KryptonPage currentPage) {
            bool cancel = false;
            KryptonPage[] pages = KryptonDockableWorkspace.AllPages();
            for (int i = pages.Length - 1; i >= 0; i--) {
                if (pages[i].UniqueName.Equals(currentPage.UniqueName)) {
                    continue;
                }

                TextEditor textEditor = (TextEditor)pages[i].Tag;
                if (textEditor == null) {
                    continue;
                }
                if (textEditor.IsModified()) { // if editor is dirty (modified) then focus tab/page to allow user to see content before saving it
                    SelectPageByUniqueName(textEditor.Unit.FullPath);
                    //workspaceCell.SelectedPage = pages[i];
                }
                cancel = DoClose(pages[i]);
                if (!cancel) {
                    return false;
                }
            }
            return true;
        }

        #region Close All Menu
        private void CloseAllWindowsMenuOnExecute(object sender, EventArgs e) {
            DoCloseAll();
        }

        private void CloseAllWindowsMenuOnUpdate(object sender, EventArgs e) {
            CloseAllWindowsToolStripMenuItem.Enabled =
                CloseAllWindowsToolStripMenuItem.Enabled = GetOpenEditors().Count == 0 ? false : true;
        }
        #endregion

        #region Close Menu
        private void CloseFileMenuOnExecute(object sender, EventArgs e) {
            KryptonPage activePage = KryptonDockableWorkspace.ActivePage;
            if (activePage != null) {
                DoClose(activePage);
            }
        }

        private void CloseFileMenuOnUpdate(object sender, EventArgs e) {
            CloseFileToolStripMenuItem.Enabled =
                CloseFileToolStripButton.Enabled = GetOpenEditors().Count != 0 ? true : false;
        }
        #endregion

        #region Close All But This Menu
        private void CloseAllExceptThisMenuOnExecute(object sender, EventArgs e) {
            KryptonPage activePage = KryptonDockableWorkspace.ActivePage;
            if (activePage != null) {
                DoCloseAllExceptThis(activePage);
            }
        }

        private void CloseAllExceptThisMenuOnUpdate(object sender, EventArgs e) {
            CloseAllExceptThisToolStripContextMenuItem.Enabled = GetOpenEditors().Count > 1 ? true : false;
        }
        #endregion

        private void CloseFileContextMenuOnExecute(object sender, EventArgs e) {
            KryptonPage activePage = KryptonDockableWorkspace.ActivePage;
            if (activePage != null) {
                DoClose(activePage);
            }
            /*
            object selectedItem = mProjectView.SelectedItem;
            if (selectedItem is Unit) {
                Unit unit = (Unit)selectedItem;
                if (unit == null) {
                    return;
                }
                KryptonPage page = GetPageFromUnit(unit);
                DoClose(page);
            }
            */
        }

        private void CloseFileContextMenuOnUpdate(object sender, EventArgs e) {
            ; //CloseFileContextMenuItem.Enabled = GetOpenEditors().Count != 0 ? true : false;
        }

        private bool DoClose(KryptonPage page, bool forceRemoval = false) {
            if (page == null || page.Tag == null) {
                return true;
            }
            TextEditor editor = (TextEditor)page.Tag;
            string filename = editor.Unit.Filename;

            Unit unit = editor.Unit;
            if (mProject != null) {
                if (unit.Bookmarks.Count == 0) {
                    mProject.UserOptions.Bookmarks.Remove(unit.Filename);
                }
                else {
                    mProject.UserOptions.Bookmarks[unit.Filename] = unit.Bookmarks.ToList();
                }

                if (unit.Breakpoints.Count == 0) {
                    mProject.UserOptions.Breakpoints.Remove(unit.Filename);
                }
                else {
                    mProject.UserOptions.Breakpoints[unit.Filename] = unit.Breakpoints.ToList();
                }
            }

            if (!editor.Unit.InProject && !editor.Unit.IsNew) {
                mMRUFiles.AddFirst(editor.Unit.FullPath);
            }
            if (editor.IsModified()) {
                DialogResult result = MessageBox.Show("Save changes to \"" + filename + "\" before closing it?",
                    DevCpp.Utils.Constants.ApplicationName,
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button1);

                if (result == System.Windows.Forms.DialogResult.Cancel) {
                    if (forceRemoval) {
                        KryptonDockingManager.RemovePage(page, true);
                        editor.Dispose();
                    }
                    return false;
                }
                else if (result == System.Windows.Forms.DialogResult.No) {
                    KryptonDockingManager.RemovePage(page, true);
                    editor.Dispose();
                    return true;
                }
                else {
                    if (unit.IsNew) {
                        // user must select file location and name
                        SaveFileDialog dialog = new SaveFileDialog();
                        dialog.InitialDirectory = Environment.Environment.UserDefaultDirectory;
                        dialog.CheckFileExists = false;
                        dialog.CheckPathExists = true;
                        dialog.CreatePrompt = false;
                        dialog.OverwritePrompt = true;
                        dialog.ValidateNames = true;
                        dialog.Title = "Save File";
                        dialog.AddExtension = false;
                        dialog.FileName = unit.Filename;
                        dialog.Filter = FilterBuilder.FilterBuilderHelper.GetAllFilesFilter();
                        result = dialog.ShowDialog();
                        if (result == DialogResult.OK) {
                            filename = dialog.FileName;
                            unit.Filename = Path.GetFileName(filename);
                            unit.BaseFolder = Path.GetDirectoryName(dialog.FileName);
                        }
                        else {
                            KryptonDockingManager.RemovePage(page, true);
                            editor.Dispose();
                            return true;
                        }
                    }
                    DoSave(editor);
                    KryptonDockingManager.RemovePage(page, true);
                    editor.Dispose();
                }
            }
            else {
                KryptonDockingManager.RemovePage(page, true);
                editor.Dispose();
            }

            return true;
        }

        private void ClearHistoryMenuClickEvent(object sender, EventArgs e) {
            mMRUFiles.Clear();
            mMRUProjects.Clear();
        }

        private void ReopenMenuOnUpdate(object sender, EventArgs e) {
            if (mMRUFiles.Count == 0 && mMRUProjects.Count == 0) {
                ReopenMenuToolStripMenuItem.Enabled = false;
            }
            else {
                ReopenMenuToolStripMenuItem.Enabled = true;
            }
        }

        private void ReopenMenuDropDownOpeningEvent(object sender, EventArgs e) {
            int index = ReopenMenuToolStripMenuItem.DropDownItems.IndexOf(HistoryPlaceholderMenu);
            int j = 0;
            for (j = ReopenMenuToolStripMenuItem.DropDownItems.Count - 1; j > index; j--) {
                ReopenMenuToolStripMenuItem.DropDownItems.RemoveAt(j);
            }

            HistorySeparatorMenu.Visible = true;
            int m = 0;
            int k = index + 1;
            foreach (string entry in mMRUProjects) {
                string project = Path.GetFileName(entry);
                string path = Path.GetDirectoryName(entry);
                ToolStripMenuItem mi = new ToolStripMenuItem("&" + m++ + " " + project + " (" + path + ")");
                mi.Click += ReopenMenuClickEvent;
                mi.Tag = entry;
                ReopenMenuToolStripMenuItem.DropDownItems.Insert(k++, mi);
            }

            if (mMRUProjects.Count > 0 && mMRUFiles.Count > 0) {
                ReopenMenuToolStripMenuItem.DropDownItems.Insert(k++, new ToolStripSeparator());
            }

            foreach (string entry in mMRUFiles) {
                ToolStripMenuItem mi = new ToolStripMenuItem("&" + m++ + " " + entry);
                mi.Click += ReopenMenuClickEvent;
                mi.Tag = entry;
                ReopenMenuToolStripMenuItem.DropDownItems.Insert(k++, mi);
            }
            if (mMRUProjects.Count == 0 && mMRUFiles.Count == 0) {
                HistorySeparatorMenu.Visible = false;
            }
        }

        private void ReopenMenuClickEvent(object sender, EventArgs e) {
            if (sender == null) {
                return;
            }
            if (typeof(ToolStripMenuItem) != sender.GetType()) {
                return;
            }
            ToolStripMenuItem item = (ToolStripMenuItem)sender;
            string filename = (string)item.Tag;
            if (filename == null) {
                return;
            }

            string extension = Path.GetExtension(filename);
            bool isProject = extension.ToLower().Equals(Constants.ProjectExtension);
            if (!System.IO.File.Exists(filename)) {
                DialogResult result = MessageBoxEx.Show("File does not exist. Would you like to remove it from Recent Files list?", BuildConfig.ApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                if (result == DialogResult.Yes) {
                    if (isProject) {
                        mMRUProjects.Remove(filename);
                    }
                    else {
                        mMRUFiles.Remove(filename);
                    }
                }
                return;
            }
            if (isProject) {
                DoOpenProject(filename);
            }
            else {
                DoOpenUnit(filename);
            }
        }

        private void ToolsMenuDropDownOpeningEvent(object sender, EventArgs e) {
            int index = ToolsToolStripMenuItem.DropDownItems.IndexOf(ToolsPlaceholderMenu);

            int j = 0;
            for (j = ToolsToolStripMenuItem.DropDownItems.Count - 1; j > index; j--) {
                ToolsToolStripMenuItem.DropDownItems.RemoveAt(j);
            }

            index++;
            Collection<ExternalTool> tools = ConfigurationSingleton.Instance.DevCpp.Environment.ExternalToolCollection;
            if (tools.Count > 0) {
                ToolsMenuSeparator.Visible = true;
            }
            else {
                ToolsMenuSeparator.Visible = false;
            }
            foreach (ExternalTool tool in tools) {
                ToolStripMenuItem mi = new ToolStripMenuItem(tool.Name);
                mi.Click += delegate (object sender2, EventArgs e2) {
                    string program = tool.Program;
                    if (!System.IO.File.Exists(program)) {
                        MessageBoxEx.Show("The specified program file does not exist!",
                            BuildConfig.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    try {
                        ExternalToolHelper.Launch(tool, mProject, GetActiveEditor());
                    }
                    catch (ProcessRunnerException) {
                        MessageBoxEx.Show("Could not run the specified program. Please check permissions and operating system requirements.", BuildConfig.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };
                ToolsToolStripMenuItem.DropDownItems.Insert(index++, mi);
            }
        }

        private void ConfigureToolsMenuClickEvent(object sender, EventArgs e) {
            DevCpp.Configuration.DevCpp config = ConfigurationSingleton.Instance.DevCpp;

            ToolsConfigurationDialog dialog = new ToolsConfigurationDialog();
            dialog.DevProject = mProject;
            dialog.TextEditor = GetActiveEditor();
            dialog.ExternalToolCollection = config.Environment.ExternalToolCollection;
            DialogResult result = dialog.ShowDialog();

            if (result == DialogResult.OK) {
                config.Environment.ExternalToolCollection = dialog.ExternalToolCollection;
                ConfigurationSingleton.Instance.DevCpp = config;
                ConfigurationSingleton.Instance.Save();
            }
        }

        private Compiler CheckForValidCompiler() {
            Compiler compiler = new Compiler();
            compiler.CompilerSet = ConfigurationSingleton.Instance.DevCpp.Environment.GetDefaultCompilerSet();
            if (!compiler.Validate()) {
                MessageBox.Show("There is no valid compiler set defined. " +
                    "Please, go to Options | Compiler Options menu and verify all compiler paths and parameters.",
                    DevCpp.Utils.Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return null;
            }
            return compiler;
        }

        private void CompileMenuOnUpdate(object sender, EventArgs e) {
            CompileToolStripMenu.Enabled = CompileToolStripButton.Enabled =
                (mProject != null && mIDEState == IDEStateEnum.Idle);
        }

        private void CompileMenuOnExecute(object sender, EventArgs e) {
            mCompilerOutputView.OnActivate();
            mMessageListView.OnActivate();
            ClearMarkers();
            DoSaveAll(true);

            if (!IsCompilable()) {
                return;
            }

            mCompiler = CheckForValidCompiler();
            if (mCompiler == null) {
                return;
            }

            mCompiler.LogOutput = mProject.LogOutput.Enabled;
            mCompiler.LogOuputFolder = mProject.LogOutput.LogDirectory;
            mCompiler.CompilerOutputHandler += CompilerLogOutputHandler;
            mCompiler.BuildProgressHandler += BuildProgressHandler;

            mDevCppWorkspaceManager.SelectView("Build Output");

            // we don't support standalone file compilation
            if (mProject != null) {
                if (mProject.IncludeVersionInfo && mProject.VersionInfo.AutoIncrement) {
                    mProject.VersionInfo.IncrementBuildNumber();
                }
                mCompiler.SetProject(mProject);
                if (mProject.IsDirty) {
                    // reset 'dirty'
                    mProject.IsDirty = false;
                    mCompiler.Rebuild();
                }
                else {
                    mCompiler.Compile();
                }
            }
        }

        private void CompileAndRunMenuOnUpdate(object sender, EventArgs e) {
            CompileAndRunToolStripMenuItem.Enabled = CompileAndRunToolStripButton.Enabled =
                (mProject != null && mIDEState == IDEStateEnum.Idle);
        }

        private void CompileAndRunMenuOnExecute(object sender, EventArgs e) {
            mCompilerOutputView.OnActivate();
            mMessageListView.OnActivate();
            ClearMarkers();
            DoSaveAll(true);

            if (!IsCompilable()) {
                return;
            }

            mCompiler = CheckForValidCompiler();
            if (mCompiler == null) {
                return;
            }

            mCompiler.LogOutput = mProject.LogOutput.Enabled;
            mCompiler.LogOuputFolder = mProject.LogOutput.LogDirectory;
            mCompiler.CompilerOutputHandler += CompilerLogOutputHandler;
            mCompiler.BuildProgressHandler += BuildProgressHandler;

            // subscribe to an additional event to run application if build succeeded
            mCompiler.BuildProgressHandler += (bpe) => {
                if (bpe.BuildResult == 0) {
                    this.Invoke((MethodInvoker)(() => {
                        RunMenuOnExecute(this, e);
                    }));
                }
            };

            mDevCppWorkspaceManager.SelectView("Build Output");
            //BringConsoleOutput();

            // we don't support standalone file compilation
            if (mProject != null) {
                if (mProject.IncludeVersionInfo && mProject.VersionInfo.AutoIncrement) {
                    mProject.VersionInfo.IncrementBuildNumber();
                }
                mCompiler.SetProject(mProject);
                if (mProject.IsDirty) {
                    // reset 'dirty'
                    mProject.IsDirty = false;
                    mCompiler.Rebuild();
                }
                else {
                    mCompiler.Compile();
                }
            }
        }

        private void RebuildMenuOnExecute(object sender, EventArgs e) {
            mCompilerOutputView.OnActivate();
            mMessageListView.OnActivate();
            ClearMarkers();
            DoSaveAll(true);

            if (!IsCompilable()) {
                return;
            }

            mCompiler = CheckForValidCompiler();
            if (mCompiler == null) {
                return;
            }

            mCompiler.LogOutput = mProject.LogOutput.Enabled;
            mCompiler.LogOuputFolder = mProject.LogOutput.LogDirectory;
            mCompiler.CompilerOutputHandler += CompilerLogOutputHandler;
            mCompiler.BuildProgressHandler += BuildProgressHandler;

            mDevCppWorkspaceManager.SelectView("Build Output");

            // we don't support standalone file compilation
            if (mProject != null) {
                if (mProject.IncludeVersionInfo && mProject.VersionInfo.AutoIncrement) {
                    mProject.VersionInfo.IncrementBuildNumber();
                }

                mCompiler.SetProject(mProject);
                // reset 'dirty'
                mProject.IsDirty = false;
                mCompiler.Rebuild();
            }
        }

        private void CleanMenuOnExecute(object sender, EventArgs e) {
            mCompilerOutputView.OnActivate();
            mMessageListView.OnActivate();
            ClearMarkers();
            DoSaveAll(true);

            if (!IsCompilable()) {
                return;
            }

            mCompiler = CheckForValidCompiler();
            if (mCompiler == null) {
                return;
            }

            mCompiler.LogOutput = mProject.LogOutput.Enabled;
            mCompiler.LogOuputFolder = mProject.LogOutput.LogDirectory;
            mCompiler.CompilerOutputHandler += CompilerLogOutputHandler;
            mCompiler.BuildProgressHandler += BuildProgressHandler;

            mDevCppWorkspaceManager.SelectView("Build Output");

            // we don't support standalone file compilation
            if (mProject != null) {
                mCompiler.SetProject(mProject);
                // reset 'dirty'
                mProject.IsDirty = false;
                mCompiler.Clean();
            }
        }

        private void CleanMenuOnUpdate(object sender, EventArgs e) {
            CleanToolStripMenuItem.Enabled = (mProject != null && mIDEState == IDEStateEnum.Idle);
        }

        private bool IsCompilable() {
            // is it an empty project?
            if (mProject != null && mProject.UnitCollection.Count == 0) {
                MessageBoxEx.Show("Why in the world are you trying to compile an empty project? ;-)", "Huh?", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            // check for at least one single source file to compile
            if (mProject != null && (mProject.UnitCollection.CountByType(UnitTypeEnum.CppSource) == 0 && mProject.UnitCollection.CountByType(UnitTypeEnum.CSource) == 0)) {
                MessageBoxEx.Show("No source files to compile.", BuildConfig.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }
            return true;
        }

        private void BuildProgressHandler(BuildProgressEventArgs e) {
            this.Invoke((MethodInvoker)(() => {
                switch (e.Stage) {
                    case BuildProgressEventArgs.BuildStageEnum.Started:
                        // update IDE state
                        mIDEState = IDEStateEnum.Building;
                        UpdateApplicationTitle(IDEStateEnum.Building);
                        // make them visible
                        BuildStageToolStripStatusLabel.Visible = true;
                        BuildProgressToolStripProgressBar.Visible = true;
                        TextOperationToolStripStatusLabel.Text = "Build started";

                        TaskbarManager.Instance.SetProgressState(TaskbarProgressBarState.Normal, Handle);
                        break;

                    case BuildProgressEventArgs.BuildStageEnum.Compiling:
                        BuildStageToolStripStatusLabel.Text = e.Stage.ToString() + " " + e.Filename;
                        BuildProgressToolStripProgressBar.Value = (int)e.Progress;

                        TaskbarManager.Instance.SetProgressValue((int)e.Progress, 100, Handle);
                        break;

                    case BuildProgressEventArgs.BuildStageEnum.Cleaning:
                    case BuildProgressEventArgs.BuildStageEnum.Resourcing:
                    case BuildProgressEventArgs.BuildStageEnum.Linking:
                        BuildStageToolStripStatusLabel.Text = e.Stage.ToString();
                        BuildProgressToolStripProgressBar.Value = (int)e.Progress;

                        TaskbarManager.Instance.SetProgressValue((int)e.Progress, 100, Handle);
                        break;

                    case BuildProgressEventArgs.BuildStageEnum.Finished:
                        // make them invisible again
                        BuildStageToolStripStatusLabel.Visible = false;
                        BuildProgressToolStripProgressBar.Visible = false;

                        // update IDE state
                        mIDEState = IDEStateEnum.Idle;
                        UpdateApplicationTitle(IDEStateEnum.Idle);

                        if (e.BuildResult != 0) {
                            TextOperationToolStripStatusLabel.Text = "Build failed";
                        }
                        else {
                            TextOperationToolStripStatusLabel.Text = "Build succeeded";
                            if (mNeedBuildBeforeDebug != null && mNeedBuildBeforeDebug == true) {
                                mNeedBuildBeforeDebug = false;
                                DoDebug();
                            }
                        }

                        TaskbarManager.Instance.SetProgressState(TaskbarProgressBarState.NoProgress, Handle);
                        break;
                    case BuildProgressEventArgs.BuildStageEnum.Cancelled:
                        // make them invisible again
                        BuildStageToolStripStatusLabel.Visible = false;
                        BuildProgressToolStripProgressBar.Visible = false;

                        if (e.BuildResult == -1) {
                            TextOperationToolStripStatusLabel.Text = "Build cancelled";
                        }
                        // reset debug state
                        mNeedBuildBeforeDebug = false;

                        // update IDE state
                        mIDEState = IDEStateEnum.Idle;
                        UpdateApplicationTitle(IDEStateEnum.Idle);

                        TaskbarManager.Instance.SetProgressState(TaskbarProgressBarState.NoProgress, Handle);
                        break;
                }
            }));
        }

        private void RebuildMenuOnUpdate(object sender, EventArgs e) {
            RebuildAllToolStripMenuItem.Enabled = RebuildAllToolStripButton.Enabled =
                (mProject != null && mIDEState == IDEStateEnum.Idle);
        }

        #region Remove From Project Menu
        private void RemoveFromProjectMenuOnExecute(object sender, EventArgs e) {
            RemoveFromProjectDialog dialog = new RemoveFromProjectDialog();
            dialog.Units = mProject.UnitCollection;
            DialogResult result = dialog.ShowDialog();
            if (result == System.Windows.Forms.DialogResult.OK) {
                Unit[] units = dialog.SelectedUnits;
                foreach (Unit unit in units) {
                    if (unit != null && mProject.UnitCollection.Contains(unit)) {
                        mProject.UnitCollection.Remove(unit);
                        KryptonPage page = GetPageFromUnit(unit);
                        if (page != null) {
                            KryptonDockingManager.RemovePage(page, true);
                        }
                    }
                }
            }
        }

        private void RemoveFromProjectMenuOnUpdate(object sender, EventArgs e) {
            RemoveFromProjectToolStripMenuItem.Enabled =
                RemoveFromProjectToolStripButton.Enabled = mProject == null ? false : true;
        }
        #endregion

        private void RunMenuOnExecute(object sender, EventArgs e) {
            if (mProject.ProjectType == ProjectTypeEnum.DLL ||
                mProject.ProjectType == ProjectTypeEnum.Lib) {
                MessageBox.Show("The project is not executable.",
                    DevCpp.Utils.Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string executable = mProject.GetOutputFilename();

            if (!System.IO.File.Exists(executable)) {
                MessageBox.Show("The project is not compiled.", DevCpp.Utils.Constants.ApplicationName,
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            UpdateApplicationTitle(IDEStateEnum.Running);
            if (ConfigurationSingleton.Instance.DevCpp.Application.MinimizeOnRun == true) {
                this.WindowState = FormWindowState.Minimized;
            }

            void RunAndDebugProcessTerminatedHandler(int errorCode) {
                this.Invoke((MethodInvoker)(() => {
                    // restore PATHs
                    Environment.Environment.RestoreApplicationPath();

                    if (WindowState == FormWindowState.Minimized) {
                        // Win32 method to restore window to its previous state
                        Win32.NativeWin32.ShowWindow(this.Handle, Win32.NativeWin32.WindowShowStyle.Restore);
                    }
                    UpdateApplicationTitle(IDEStateEnum.Idle);
                    mIDEState = IDEStateEnum.Idle;

                    TextOperationToolStripStatusLabel.Text = string.Format("Program exited (0x{0:x})", errorCode);
                }));
            };

            CompilerSet compilerSet = ConfigurationSingleton.Instance.DevCpp.Environment.GetDefaultCompilerSet();
            List<string> binaries = new List<string>();
            foreach (DevCpp.Build.Entities.Directory directory in
                compilerSet.CompilerSetDirectories.BinariesCollection) {
                binaries.Add(directory.Name);
            }

            Environment.Environment.SetApplicationPath(binaries.ToArray());

            TextOperationToolStripStatusLabel.Text = string.Format("Run program {0}", executable);
            mIDEState = IDEStateEnum.Running;

            // is a console app?
            bool isConsole = false;
            if (mProject.ProjectType == ProjectTypeEnum.Console) {
                isConsole = true;
            }
            ProcessHelper.Instance.RunAsync(executable.Quote(),
                Path.GetDirectoryName(executable),
                mProject.ExecuteParameters == null ? "" : mProject.ExecuteParameters.Parameters,
                isConsole,
                RunAndDebugProcessTerminatedHandler);
        }

        private void RunMenuOnUpdate(object sender, EventArgs e) {
            RunToolStripMenuItem.Enabled = RunToolStripButton.Enabled =
                (mProject != null && mIDEState == IDEStateEnum.Idle);
        }

        private void EnvironmentOptionsMenuClickEvent(object sender, EventArgs e) {
            DevCpp.Configuration.DevCpp config = ConfigurationSingleton.Instance.DevCpp;

            EnvironmentOptionsDialog dialog = new EnvironmentOptionsDialog();
            dialog.Application = config.Application;
            DialogResult result = dialog.ShowDialog();

            if (result == DialogResult.OK) {
                config.Application = dialog.Application;

                // in the case of changing the upper/lower case titles
                SetUpperCaseMenus(config.Application.UpperCaseMenus);
                SetUITheme(config.Application.UITheme);

                ConfigurationSingleton.Instance.DevCpp = config;
                ConfigurationSingleton.Instance.Save();
            }
        }

        private void SetUITheme(UIThemeEnum theme) {
            KryptonManager.GlobalPaletteMode = DefaultUIThemes.PaletteModeFromUITheme(theme);
        }

        private void SetUpperCaseMenus(bool enabled) {
            foreach (ToolStripMenuItem item in MainMenuStrip.Items) {
                if (enabled) {
                    item.Text = item.Text.ToUpper();
                }
                else {
                    item.Text = Utils.Util.ToTitleCase(item.Text);
                }
            }
        }

        private void CompilerOptionsMenuClickEvent(object sender, EventArgs e) {
            DevCpp.Configuration.DevCpp config = ConfigurationSingleton.Instance.DevCpp;

            CompilerOptionsDialog dialog = new CompilerOptionsDialog();
            dialog.CompilerSetCollection = config.Environment.CompilerSetCollection;
            DialogResult result = dialog.ShowDialog();

            if (result == DialogResult.OK) {
                config.Environment.CompilerSetCollection = dialog.CompilerSetCollection;
                ConfigurationSingleton.Instance.DevCpp = config;
                ConfigurationSingleton.Instance.Save();

                if (mProject != null) {
                    // make project 'dirty' to force rebuild as we may have changed compiler parameters.
                    mProject.IsDirty = true;
                }
            }
        }

        private void EditorOptionsMenuClickEvent(object sender, EventArgs e) {
            DevCpp.Configuration.DevCpp config = ConfigurationSingleton.Instance.DevCpp;

            EditorOptionsDialog dialog = new EditorOptionsDialog(config.Editor);
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK) {
                config.Editor = dialog.EditorConfig;
                ConfigurationSingleton.Instance.DevCpp = config;
                ConfigurationSingleton.Instance.Save();

                foreach (TextEditor editor in GetOpenEditors()) {
                    EditorUtils.ApplyConfiguration(editor, config.Editor);
                }

                // enable/disable auto save
                if (config.Editor.AutoSave.Enabled) {
                    mAutoSaveTimer.Interval = config.Editor.AutoSave.Interval * 1000 * 60;
                    mAutoSaveTimer.Enabled = true;
                }
                else {
                    mAutoSaveTimer.Enabled = false;
                }
            }
        }

        private void BookmarkMenuClickEvent(object sender, EventArgs e) {
            TextEditor editor = GetActiveEditor();
            if (editor == null) {
                return;
            }
            if (sender.GetType() == typeof(ToolStripMenuItem)) {
                ToolStripMenuItem mi = (ToolStripMenuItem)sender;
                List<Bookmark> bookmarks = editor.GetBookmarks();

                // the bookmark number is stored in the tag property of the menu item
                int number = int.Parse((string)mi.Tag);

                Bookmark bookmark = new Bookmark(number, editor.GetCursorPosition().Line);
                if (editor.Unit.Bookmarks.Contains(bookmark)) {
                    editor.Unit.Bookmarks.Remove(bookmark);
                }
                else {
                    editor.Unit.Bookmarks.Add(bookmark);
                    //editor.ToggleBookmark(number);
                }
            }
        }

        private void GotoBookmarkMenuClickEvent(object sender, EventArgs e) {
            TextEditor editor = GetActiveEditor();
            if (editor == null) {
                return;
            }
            if (sender.GetType() == typeof(ToolStripMenuItem)) {
                ToolStripMenuItem mi = (ToolStripMenuItem)sender;
                // the bookmark number is stored in the tag property of the menu item
                int number = int.Parse((string)mi.Tag);
                editor.GotoBookmark(number);
            }
        }

        private void GoToBookmarksMenuOpeningEvent(object sender, EventArgs e) {
            TextEditor editor = GetActiveEditor();
            if (editor == null) {
                return;
            }

            ToolStripDropDownItem m = (ToolStripDropDownItem)sender;

            List<Bookmark> bookmarks = editor.GetBookmarks();
            List<ToolStripMenuItem> items = m.DropDownItems.Cast<ToolStripMenuItem>().ToList();

            var tuples = bookmarks.Zip(items, (b, i) => new { b, i });
            foreach (var tuple in tuples) {
                tuple.i.Enabled = tuple.b.Line == -1 ? false : true;
            }
        }

        private void ToggleBookmarksMenuOpeningEvent(object sender, EventArgs e) {
            TextEditor editor = GetActiveEditor();
            if (editor == null) {
                return;
            }

            ToolStripDropDownItem m = (ToolStripDropDownItem)sender;

            BookmarkCollection bookmarks = editor.Unit.Bookmarks;
            List<ToolStripMenuItem> items = m.DropDownItems.Cast<ToolStripMenuItem>().ToList();

            for (int i = 0; i < items.Count; i++) {
                if (bookmarks.FirstOrDefault(bookmark => bookmark.Number == i) != null) {
                    items[i].Checked = true;
                }
                else {
                    items[i].Checked = false;
                }
            }
            /*
            var tuples = items.Zip(items, (b, i) => new { b, i });
            foreach (var tuple in tuples) {
                tuple.i.Checked = tuple.b.Line == -1 ? false : true;
            }
            */
        }

        private void FindNextOnExecute(object sender, EventArgs e) {
            TextEditor editor = GetActiveEditor();
            if (editor == null) {
                return;
            }
            FindDialog findDialog = FindDialog.Instance;
            string textToSearch = findDialog.SearchString;
            bool caseSensitive = findDialog.IsCaseSensitive;
            bool wholeWords = findDialog.IsWholeWord;
            bool forward = findDialog.IsForwardSearch;
            bool found = editor.FindNext(textToSearch, caseSensitive, wholeWords, forward, false, true);

            if (!found) {
                if (mFindState == FindStateEnum.NoMatch) {
                    MessageBoxEx.Show("Search string \"" + findDialog.SearchString + "\" not found.",
                        DevCpp.Utils.Constants.ApplicationName,
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                else if (mFindMessageBoxDontShow == false) {
                    MessageBoxEx.Show("Find for string \"" + textToSearch + "\" reached the end of the document.",
                        DevCpp.Utils.Constants.ApplicationName, "Don't show me again", ref mFindMessageBoxDontShow,
                        MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
                else {
                    TextOperationToolStripStatusLabel.Text = string.Format("Find for string \"{0}\" reached the end of the document", textToSearch);
                    SystemSounds.Beep.Play();
                }
                mFindState = FindStateEnum.NoMoreMatch;
            }
        }

        private void FindNextOnUpdate(object sender, EventArgs e) {
            FindNextToolStripMenuItem.Enabled = !string.IsNullOrWhiteSpace(FindDialog.Instance.SearchString) && GetOpenEditors()?.Count > 0;
        }

        private void FindMenuOnExecute(object sender, EventArgs e) {
            TextEditor textEditor = GetActiveEditor();
            if (textEditor == null) {
                return;
            }

            string textToSearch = string.Empty;

            FindDialog dialog = FindDialog.Instance;
            dialog.FindAction = FindDialog.FindDialogActionEnum.Find;
            dialog.CurrentEditor = textEditor;
            dialog.SearchString = textToSearch;
            dialog.Project = mProject;
            DialogResult result = dialog.ShowDialog();
            if (result == System.Windows.Forms.DialogResult.Cancel) {
                return;
            }
            if (!dialog.Found) {
                MessageBoxEx.Show("Search string \"" + dialog.SearchString + "\" not found.",
                    DevCpp.Utils.Constants.ApplicationName,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                mFindState = FindStateEnum.NoMatch;
            }
            else {
                mFindState = FindStateEnum.Match;
            }
        }

        private void FindMenuOnUpdate(object sender, EventArgs e) {
            FindToolStripMenuItem.Enabled = FindToolStripButton.Enabled = GetActiveEditor() != null;
        }

        private void FindInFilesMenuOnExecute(object sender, EventArgs e) {
            string textToSearch = string.Empty;

            FindDialog dialog = FindDialog.Instance;
            dialog.FindAction = FindDialog.FindDialogActionEnum.FindInFiles;
            dialog.CurrentEditor = GetActiveEditor();
            dialog.SearchString = textToSearch;
            dialog.OpenEditors = GetOpenEditors();
            dialog.Project = mProject;

            FindInFilesProgressEventHandler handler = (s, ea) => {
                this.Invoke((MethodInvoker)(() => {
                    if (ea.State == FindInFilesEventArgs.FindInFilesProgressStateEnum.Started) {
                        mFindResultsView.OnActivate();
                        TextOperationToolStripStatusLabel.Text = string.Empty;
                        mDevCppWorkspaceManager.SelectView("Find Results");
                        //BringFindInFilesResults();
                    }
                    else if (ea.State == FindInFilesEventArgs.FindInFilesProgressStateEnum.Matched) {
                        mFindResultsView.AddResults(ea.Matches);
                    }
                    else if (ea.State == FindInFilesEventArgs.FindInFilesProgressStateEnum.Finished) {
                        dialog.Close();
                        if (mFindResultsView.GetNumberOfMatches() == 0) {
                            TextOperationToolStripStatusLabel.Text = string.Format("No matches found for \"{0}\"", dialog.SearchString);
                        }
                        else {
                            TextOperationToolStripStatusLabel.Text = string.Format("Found {0} matches", mFindResultsView.GetNumberOfMatches());
                        }
                    }
                }));
            };
            dialog.FindInFilesProgress += handler;

            DialogResult result = dialog.ShowDialog();
            dialog.FindInFilesProgress -= handler;
        }

        private void FindInFilesMenuOnUpdate(object sender, EventArgs e) {
            FindInFilesToolStripMenuItem.Enabled = GetOpenEditors()?.Count > 0 || mProject != null;
        }

        private void ReplaceMenuOnExecute(object sender, EventArgs e) {
            ReplaceDialog dialog = ReplaceDialog.Instance;
            dialog.TextEditor = GetActiveEditor();
            dialog.ShowDialog();
        }

        private void ReplaceMenuOnUpdate(object sender, EventArgs e) {
            ReplaceToolStripMenuItem.Enabled = ReplaceToolStripButton.Enabled = GetActiveEditor() != null;
        }

        private void IncrementalSearchMenuOnExecute(object sender, EventArgs e) {
            TextEditor textEditor = GetActiveEditor();
            if (textEditor != null) {
                textEditor.ShowIncrementalSearch();
            }
        }

        private void IncrementalSearchMenuOnUpdate(object sender, EventArgs e) {
            IncrementalSearchToolStripMenuItem.Enabled = GetActiveEditor() != null;
        }

        private void OpenWithMenuDropDownOpeningEvent(object sender, EventArgs e) {
            object selected = mProjectView.SelectedItem;
            Unit unit = (Unit)selected;
            OpenWithToolStripContextMenuItem.DropDownItems[0].Visible = true;

            for (int j = OpenWithToolStripContextMenuItem.DropDownItems.Count - 3; j > 0; j--) {
                ToolStripItem item = OpenWithToolStripContextMenuItem.DropDownItems[j];
                if (item.GetType() == typeof(ToolStripSeparator)) {
                    break;
                }
                OpenWithToolStripContextMenuItem.DropDownItems.RemoveAt(j);
            }

            Collection<ExternalProgram> programs = ConfigurationSingleton.Instance.DevCpp.Application.ExternalPrograms;
            if (programs == null || programs.Count == 0) {
                return;
            }
            bool found = false;

            foreach (ExternalProgram program in programs) {
                string extension = Path.GetExtension(program.Extension);
                if (extension == null) {
                    continue;
                }
                if (extension.Equals(Path.GetExtension(unit.Filename))) {
                    Icon icon = null;
                    try {
                        icon = IconHelper.GetIconForFile(program.Program, IconHelper.ShellIconSize.Small);
                    }
                    catch (Exception) {
                        // just skip
                    }

                    FileVersionInfo fileInfo = FileVersionInfo.GetVersionInfo(program.Program);

                    ToolStripMenuItem menuItem = new ToolStripMenuItem() {
                        Text = fileInfo.ProductName ?? Path.GetFileNameWithoutExtension(program.Program),
                        Image = (icon?.ToBitmap()),
                        Tag = program
                    };
                    menuItem.Click += delegate (object s2, EventArgs e2) {
                        ExternalProgram p = (ExternalProgram)((ToolStripMenuItem)s2).Tag;
                        Process process = new Process();
                        ProcessStartInfo si = new ProcessStartInfo();
                        si.Arguments = unit.FullPath.Quote();
                        si.FileName = p.Program;
                        process.StartInfo = si;
                        try {
                            process.Start();
                        }
                        catch (Exception) {
                            MessageBox.Show("Could not start external program. Please, verify program name and path in configuration.", Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    };
                    OpenWithToolStripContextMenuItem.DropDownItems.Insert(1, menuItem);
                    found = true;
                }
            }
            if (found) {
                OpenWithToolStripContextMenuItem.DropDownItems[0].Visible = false;
            }
        }

        private void PrintSetupMenuOnExecute(object sender, EventArgs e) {
            // first, check for active editor, if any
            if (GetActiveEditor() == null) {
                return;
            }
            // we only print using the Classic theme for now
            TextEditor activeEditor = GetActiveEditor();
            mPrinter = new ScintillaPrinting.Printing(activeEditor.RawHandle);
            if (mPageSettings != null) {
                mPrinter.PageSettings = mPageSettings;
            }
            if (mPrinter.ShowPageSetupDialog() == DialogResult.OK) {
                mPageSettings = mPrinter.PageSettings;
            }
        }

        private void PrintSetupMenuOnUpdate(object sender, EventArgs e) {
            PrintSetupToolStripMenuItem.Enabled = GetActiveEditor() != null;
        }

        private void PrintMenuOnExecute(object sender, EventArgs e) {
            // first, check for active editor, if any
            if (GetActiveEditor() == null) {
                return;
            }
            // we only print using the Classic theme for now
            TextEditor activeEditor = GetActiveEditor();
            TextEditor editorForPrint = new TextEditor();
            editorForPrint.Unit = activeEditor.Unit;
            editorForPrint.Load(true);

            // apply configuration
            Editor.EditorUtils.ApplyConfiguration(editorForPrint, ConfigurationSingleton.Instance.DevCpp.Editor);

            // apply Classic theme
            editorForPrint.SetTheme(DefaultEditorThemes.GetTheme("Classic"));

            // set same font for document, header and footer
            Font font = new Font(ConfigurationSingleton.Instance.DevCpp.Editor.EditorFont, 10.0F); // force font size to 10.0f
            editorForPrint.SetTextFont(font);

            mPrinter = new ScintillaPrinting.Printing(editorForPrint.RawHandle);
            mPrinter.PrintDocument.DocumentName = GetActiveEditor().Unit.FullPath;
            if (mPageSettings != null) {
                mPrinter.PageSettings = mPageSettings;
            }

            mPrinter.PageSettings.Header.Font = font;
            mPrinter.PageSettings.Footer.Font = font;

            // set default color for printing
            mPrinter.PageSettings.ColorMode = ScintillaPrinting.PageSettings.PrintColorMode.ColorOnWhiteDefaultBackground;
            mPrinter.Print();
        }

        private void PrintMenuOnUpdate(object sender, EventArgs e) {
            PrintFileToolStripMenuItem.Enabled = GetActiveEditor() != null;
        }

        private void FullScreenMenuClickEvent(object sender, EventArgs e) {
            if (this.FormBorderStyle == System.Windows.Forms.FormBorderStyle.None) { // we are already full screen
                if (mBounds == Rectangle.Empty) {
                    this.WindowState = FormWindowState.Maximized;
                    this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
                }
                else {
                    this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
                    this.WindowState = FormWindowState.Normal;
                    this.Bounds = mBounds;
                }
                this.FullScreenPanel.Visible = false;
                this.MainToolStripPanel.Visible = true;
                this.MainMenuStrip.Visible = true;
            }
            else {
                // save bounds for later restoration
                mBounds = this.WindowState == FormWindowState.Maximized ? Rectangle.Empty : this.Bounds;

                this.WindowState = FormWindowState.Normal;
                this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
                this.FullScreenPanel.Visible = true;
                this.Bounds = Screen.FromHandle(this.Handle).Bounds;
            }
        }

        private void MainFormKeyDownEvent(object sender, KeyEventArgs e) {
            if (e.KeyCode == Keys.S && e.Control == true) {
                if (GetActiveEditor() != null && GetActiveEditor().IsModified()) {
                    SaveFileMenuOnExecute(sender, e);
                }
                e.SuppressKeyPress = true;
                return;
            }
            if (e.Shift == true && e.KeyCode == Keys.F12 &&
                this.FormBorderStyle == System.Windows.Forms.FormBorderStyle.None) {
                // we are full screen...
                this.MainToolStripPanel.Visible = !this.MainToolStripPanel.Visible;
            }
            else if (e.Shift == true && e.KeyCode == Keys.F11 &&
                this.FormBorderStyle == System.Windows.Forms.FormBorderStyle.None) {
                // we are full screen...
                this.MainMenuStrip.Visible = !this.MainMenuStrip.Visible;
            }
            else if (e.Shift == true && e.KeyCode == Keys.F6) {
                new VariablesForm().Show();
            }
        }

        private void SaveAsMenuOnExecute(object sender, EventArgs e) {
            TextEditor editor = GetActiveEditor();
            if (editor == null) {
                return;
            }
            DevCpp.Configuration.DevCpp config = ConfigurationSingleton.Instance.DevCpp;

            SaveFileDialogWithEncoding dialog = new SaveFileDialogWithEncoding();

            string filename = editor.Unit.Filename;
            if (editor.Unit.InProject) {
                if (!Path.HasExtension(filename)) {
                    filename = Path.ChangeExtension(filename, mProject.IsCpp ? ".cpp" : ".c");
                }
                //dialog.InitialDirectory = mProject.BaseDir;
                //dialog.AddExtension = false;
                dialog.FileName = filename;
                dialog.Filter = FilterBuilder.FilterBuilderHelper.GetAllKnownFilesFilter();
                //dialog.FilterIndex = mProject.IsCpp ? 2 : 3;
            }
            else {
                //dialog.AddExtension = true;
                dialog.FileName = filename;
                dialog.Filter = FilterBuilder.FilterBuilderHelper.GetAllFilters();
                //dialog.InitialDirectory = Environment.Environment.UserDefaultDirectory;
            }
            DialogResult result = dialog.ShowDialog();
            if (result == System.Windows.Forms.DialogResult.OK) {

                string newFilename = dialog.FileName;

                Unit unit = editor.Unit; // get current Unit
                Unit renamedUnit = null;

                if (unit.InProject) {
                    if (mProject.UnitCollection.FindByFilename(newFilename) != null) {
                        MessageBox.Show("The filename " + Path.GetFileName(newFilename) +
                            " already exists in the current project.\r\n\r\nPlease, select a different filename.",
                            DevCpp.Utils.Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    renamedUnit = Unit.UnitHelper.CreateFrom(newFilename, mProject);
                    editor.Unit = renamedUnit;
                    if (!DoSave(editor, true)) { // force write 
                        return;
                    }

                    // find index of current unit
                    int index = mProject.UnitCollection.IndexOf(unit);

                    // replace unit in collection
                    mProject.UnitCollection[index] = renamedUnit;
                }
                else {
                    if (newFilename.Equals(unit.FullPath)) {
                        MessageBox.Show("You can't save the current file to itself.\r\n\r\nPlease, select a different filename.",
                            DevCpp.Utils.Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    renamedUnit = Unit.UnitHelper.CreateFrom(newFilename);
                    editor.Unit = renamedUnit;
                    if (!DoSave(editor, true)) { // force write 
                        return;
                    }
                }

                // and update tab control and text editor internals
                KryptonPage page = GetPageFromUnit(renamedUnit);
                if (page != null) {
                    page.Text = renamedUnit.Filename;
                }
            }
        }

        private void SaveAsMenuOnUpdate(object sender, EventArgs e) {
            SaveAsMenuToolStripMenuItem.Enabled = GetActiveEditor() != null;
        }

        private TextEditor GetActiveEditor() {
            KryptonPage activePage = KryptonDockableWorkspace.ActivePage;
            if (activePage != null) {
                return (TextEditor)activePage.Tag;
            }
            return null;
        }

        private Collection<TextEditor> GetOpenEditors(bool onlyModified = false) {
            Collection<TextEditor> editors = new Collection<TextEditor>();

            KryptonWorkspaceCell[] workspaceCells = KryptonDockingManager.CellsWorkspace;
            if (workspaceCells == null || workspaceCells.Length == 0) {
                return editors;
            }

            foreach (KryptonWorkspaceCell workspaceCell in workspaceCells) {
                foreach (KryptonPage page in workspaceCell.Pages) {
                    TextEditor editor = (TextEditor)page.Tag;
                    if (editor == null) {
                        continue;
                    }
                    if (onlyModified) {
                        if (editor.IsModified()) {
                            editors.Add(editor);
                        }
                    }
                    else {
                        editors.Add(editor);
                    }
                }
            }
            return editors;
        }

        private Collection<Unit> GetUnits() {
            Collection<Unit> units = new Collection<Unit>();
            if (mProject != null) {
                foreach (Unit unit in mProject.UnitCollection) {
                    units.Add(unit);
                }
            }
            return units;
        }

        private KryptonPage GetPageFromUnit(Unit unit) {
            KryptonPage pageFound = null;
            foreach (KryptonPage page in KryptonDockableWorkspace.AllPages()) {
                TextEditor textEditor = (TextEditor)page.Tag;
                if (textEditor != null && textEditor.Unit.Equals(unit)) {
                    pageFound = page;
                    break;
                }
            }
            return pageFound;
        }

        #region Close Project
        private void CloseProjectMenuOnExecute(object sender, EventArgs e) {

            if (mProject == null) {
                return;
            }

            Collection<TextEditor> editors = GetOpenEditors();
            for (int i = editors.Count - 1; i >= 0; i--) {
                TextEditor editor = editors[i];
                if (editor.Unit != null && editor.Unit.InProject) {
                    KryptonPage page = GetPageFromUnit(editor.Unit);
                    if (page != null) {
                        KryptonPage[] pages = KryptonDockableWorkspace.AllPages();
                        if (pages == null || pages.Length == 0) {
                            return;
                        }
                        SelectPageByUniqueName(editor.Unit.FullPath);
                        if (!DoClose(page)) {
                            return; // user has cancelled the procedure
                        }
                    }
                }
            }

            // remove any invalid breakpoints before saving
            foreach (Unit unit in mProject.UnitCollection) {
                foreach (Breakpoint breakpoint in unit.Breakpoints) {
                    if (breakpoint.Line == 0) {
                        unit.Breakpoints.Remove(breakpoint);
                    }
                }
                if (unit.Breakpoints.Count == 0) {
                    mProject.UserOptions.Breakpoints.Remove(unit.Filename);
                }
                else {
                    mProject.UserOptions.Breakpoints[unit.Filename] = unit.Breakpoints.ToList();
                }
            }
            ProjectHelper.Save(mProject);

            mMessageListView.Clear();
            mCompilerOutputView.Clear();
            mFindResultsView.Clear();
            mBreakpointsView.Clear();

            // Stop autosave
            mAutoSaveTimer.Stop();

            mProjectView.Project = null;
            mProject = null;

            UpdateApplicationTitle();

            TextOperationToolStripStatusLabel.Text = "Project closed.";
        }

        private void CloseProjectMenuOnUpdate(object sender, EventArgs e) {
            CloseProjectToolStripMenuItem.Enabled = mProject == null ? false : true;
        }
        #endregion

        private void DebugMenuOnExecute(object sender, EventArgs e) {
            mNeedBuildBeforeDebug = false;

            // let's check and prepare everything
            // PreDebug() will return true if a build is required
            // in this case we will not call Debug() from here but let's the build process call it if compilation is successful
            mNeedBuildBeforeDebug = DoPreDebug();

            // let's debug the application if no build is required
            if (mNeedBuildBeforeDebug == null) {
                return;
            }
            if (mNeedBuildBeforeDebug == false) {
                DoDebug();
            }
        }

        private void DoPostDebug() {

            // clear debug markers
            foreach (Unit unit in mProject.UnitCollection) {
                unit.Markers.Clear(MarkerTypeEnum.Backtrace);
                unit.Markers.Clear(MarkerTypeEnum.ExecutionFrame);
            }

            // restore breakpoints to initial (not initialized) state
            foreach (Unit unit in mProject.UnitCollection) {
                unit.Breakpoints.Reset();
            }

            // ... and update IDE state
            UpdateApplicationTitle(IDEStateEnum.Idle);
            mIDEState = IDEStateEnum.Idle;

            // force debugger to disconnect
            mDebugSession.Disconnect();

            // restore the workspace
            mDevCppWorkspaceManager.Activate("Development");

            // restore read-only setup
            foreach (TextEditor editor in GetOpenEditors()) {
                editor.ReadOnly(false);
            }

            // save watches
            mProject.UserOptions?.Watches.Clear();
            foreach (var watch in mDebugSession.Watches) {
                mProject.UserOptions.Watches.Add(watch);
            }

            // restore everything
            Environment.Environment.RestoreApplicationPath();
        }

        private bool? DoPreDebug() {

            if (mProject == null) {
                return null;
            }

            // check project type
            if (mProject.ProjectType == ProjectTypeEnum.DLL ||
                mProject.ProjectType == ProjectTypeEnum.Lib) {
                MessageBox.Show("The project is not executable.",
                    DevCpp.Utils.Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            CompilerSet compilerSet = ConfigurationSingleton.Instance.DevCpp.Environment.GetDefaultCompilerSet();
            // check if the optimization flag and off
            if (compilerSet.CompilerSetOptions.OptimizationOptions.MaxOptimizationLevel == true) {
                MessageBox.Show("Compiler optimization is enabled (-O3). Debugging will not work properly. Disable it, rebuild, and try again.",
                    DevCpp.Utils.Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            // and check if the debug flag is on so we can continue
            if (compilerSet.CompilerSetOptions.LinkerOptions.Debugging == false) {
                MessageBox.Show("Debug information generation is not enabled (-ggdb, -g). Debugging will not work properly. Enable it, rebuild the project, and try again.",
                    DevCpp.Utils.Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            if (compilerSet.CompilerSetOptions.LinkerOptions.StripExecutable == true) {
                MessageBox.Show("Strip executable compiler parameter is enabled (-s). Debugging will not work properly. Disable it, rebuild the project, and try again.",
                    DevCpp.Utils.Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            // reset breakpoint flags
            mBreakpointInvalidDontShow = false;
            mBreakpointMovedDontShow = false;

            // check if project needs rebuild
            Collection<TextEditor> openEditors = GetOpenEditors();
            TextEditor editor = openEditors.FirstOrDefault(e => e.IsModified());
            if (mProject.IsDirty || editor != null) {
                CompileMenuOnExecute(this, null);
                return true;
            }

            return false;
        }

        private void DoDebug() {

            bool dontShowMeAgain = false;

            string executable = mProject.GetOutputFilename(); // mProject.BaseDir;

            // check if .exe exists
            if (!System.IO.File.Exists(executable)) {
                MessageBox.Show("The project is not compiled.", DevCpp.Utils.Constants.ApplicationName,
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            UpdateApplicationTitle(IDEStateEnum.Debugging);
            mIDEState = IDEStateEnum.Debugging;

            // make all files read-only
            Collection<TextEditor> openEditors = GetOpenEditors();
            foreach (TextEditor editor in openEditors) {
                editor.ReadOnly(true);
            }

            CompilerSet compilerSet = ConfigurationSingleton.Instance.DevCpp.Environment.GetDefaultCompilerSet();

            List<string> binaries = new List<string>();
            foreach (DevCpp.Build.Entities.Directory directory in
                compilerSet.CompilerSetDirectories.BinariesCollection) {
                binaries.Add(directory.Name);
            }

            Environment.Environment.SetApplicationPath(binaries.ToArray());

            // update cursor to wait until we have fully started
            TextOperationToolStripStatusLabel.Text = string.Format("Starting debugger ({0})...", compilerSet.Name);

            mDevCppWorkspaceManager.Activate("Debug", true);
            mDevCppWorkspaceManager.SelectView("Call Stack");

            mDebugSession.BackstackChanged += delegate (DebugSessionBackstackEventArgs backstack) {
                Invoke((MethodInvoker)(() => {
                    List<Frame> frames = backstack.Frames;
                    bool noSourceAvailable = false;
                    for (int j = 0; j < frames.Count; j++) {
                        if (frames[j].Fullname == null) {
                            continue;
                        }

                        Unit unit = mProject.UnitCollection.FindByFilename(frames[j].Fullname);
                        Frame frame = frames[j];
                        if (unit != null && frames[j].Level == 0) {

                            if (frame != null && !string.IsNullOrEmpty(frame.Fullname)) {
                                //unit = mProject.UnitCollection.FindByFilename(frame.Fullname);
                                if (unit != null) {
                                    DoOpenUnit(unit, frame.Line, -1, -1);
                                }
                            }

                            unit.Markers.Add(new UnitMarker() {
                                MarkerType = MarkerTypeEnum.ExecutionFrame,
                                Position = new MarkerPosition() {
                                    Line = frames[j].Line
                                }
                            });
                        }
                        else if (unit != null && frames[j].Level != 0 && noSourceAvailable) {
                            DoOpenUnit(unit, frame.Line, -1, -1);
                            unit.Markers.Add(new UnitMarker() {
                                MarkerType = MarkerTypeEnum.Backtrace,
                                Position = new MarkerPosition() {
                                    Line = frames[j].Line
                                }
                            });
                            // clean up flag
                            noSourceAvailable = false;
                        }
                        else if (frame.Level == 0) { // Unit does not belong to the project (i.e. an include file from a library)
                                                     // unit is not included in the project
                            if (System.IO.File.Exists(frame.Fullname)) { // if it exists, show it (ready only mode)
                                DoOpenUnit(frame.Fullname, frame.Line, -1, true, true);

                                Collection<TextEditor> editors = GetOpenEditors();
                                foreach (TextEditor editor in editors) {
                                    if (!editor.Unit.InProject && editor.Unit.FullPath.Equals(frames[j].Fullname) && frames[j].Level == 0) {
                                        editor.Unit.Markers.Add(new UnitMarker() {
                                            MarkerType = MarkerTypeEnum.ExecutionFrame,
                                            Position = new MarkerPosition() {
                                                Line = frames[j].Line
                                            }
                                        });
                                    }
                                }
                            }
                            else {
                                if (!dontShowMeAgain) {
                                    MessageBoxEx.Show("Source code is not available. Press Shift+F8 (step out) to end the current function call and to resume the execution.",
                                        BuildConfig.ApplicationName, "Don't show me again", ref dontShowMeAgain, MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                }
                                noSourceAvailable = true;
                            }
                        }
                    }
                }));
            };

            mDebugSession.StateChanged += delegate (DebugSessionStateChangedEventArgs state) {
                Invoke((MethodInvoker)(() => {
                    TextOperationToolStripStatusLabel.Text = "Debugger: " + state.State;

                    switch (state.State) {
                        case DebugSessionStateEnum.Exited:

                            // bring focus back
                            Win32.NativeWin32.SetForegroundWindow(this.Handle);

                            TextOperationToolStripStatusLabel.Text = string.Format("Application exited ({0})", state.ExitCode);

                            DoPostDebug();
                            break;

                        case DebugSessionStateEnum.Interrupted:

                            // bring focus back
                            Win32.NativeWin32.SetForegroundWindow(this.Handle);

                            MessageBox.Show(string.Format("Debugger session interrupted: {0}\n\nClick OK to terminate session.", state.Error), BuildConfig.ApplicationName, MessageBoxButtons.OK);
                            try {
                                mDebugSession.Stop();
                            }
                            catch (Exception e) {

                            }
                            finally {
                                mDebugSession.Disconnect();
                            }

                            TextOperationToolStripStatusLabel.Text = "Debugger session ended (prematurely)";
                            DoPostDebug();
                            break;

                        case DebugSessionStateEnum.Stopped:

                            // bring focus back
                            Win32.NativeWin32.SetForegroundWindow(this.Handle);

                            if (!string.IsNullOrEmpty(state.Error)) {
                                DialogResult retry = MessageBox.Show(string.Format("Debugger error received: {0}\nThis debugging session has been suspended.\n\nTry to continue?", state.Error), BuildConfig.ApplicationName, MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                                if (retry == DialogResult.Retry) {
                                    mDebugSession.Continue();
                                }
                                else {
                                    mDebugSession.Exit();
                                    mDebugSession.Disconnect();

                                    DoPostDebug();
                                }
                            }
                            else if (state.Signal != null) {
                                MessageBox.Show(string.Format("Signal received.\n\n{0}\n{1} @ {2}\n\nDebugger has stopped. Click OK to terminate session.", state.Signal.Name, state.Signal.Meaning, state.Signal.Frame), BuildConfig.ApplicationName, MessageBoxButtons.OK);
                                mDebugSession.Exit();
                                mDebugSession.Disconnect();

                                DoPostDebug();
                            }
                            else {
                                Frame frame = state.Frame;
                            }
                            break;

                        case DebugSessionStateEnum.Running:
                            // move focus to the debug application
                            Win32.NativeWin32.SetForegroundWindow(mDebugSession.ApplicationHandle);

                            // clear debug and breakpoint markers
                            foreach (Unit unit in mProject.UnitCollection) {
                                unit.Markers.Clear(MarkerTypeEnum.Backtrace);
                                unit.Markers.Clear(MarkerTypeEnum.ExecutionFrame);
                            }

                            // close any ephemeral units 
                            Collection<TextEditor> editors = GetOpenEditors();
                            foreach (TextEditor textEditor in editors) {
                                Unit unit = textEditor.Unit;
                                if (unit.IsEphemeral) {
                                    KryptonPage page = GetPageFromUnit(unit);
                                    textEditor.Dispose();
                                    KryptonDockingManager.RemovePage(page, true);
                                }
                            }

                            break;
                    }
                }));
            };

            mDebugSession = DebugSession.Instance;
            mDebugSession.Project = mProject;
            mDebugSession.Watches.Clear();
            foreach (var watch in mProject.UserOptions.Watches) {
                mDebugSession.Watches.Add(new Watch() {
                    Name = watch.Name
                });
            }
            try {

                mDebugSession.Connect();
            }
            catch (Exception e) {
                MessageBox.Show(string.Format("Debugger could not be started. {0}", e.Message), Constants.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                mDebugSession.Disconnect();
                DoPostDebug();
                TextOperationToolStripStatusLabel.Text = "Debugger session ended (prematurely)";
                return;
            }

            // set all breakpoints before running
            foreach (Unit unit in mProject.UnitCollection) {
                foreach (Breakpoint breakpoint in unit.Breakpoints.ToArray()) {
                    Debugger.Entities.Breakpoint bp = mDebugSession.SetBreakpoint(unit.FullPath, breakpoint.Line);

                    unit.Breakpoints.Remove(breakpoint);

                    Breakpoint newBreakpoint = new Breakpoint();

                    if (bp == null) { // breakpoint is invalid
                        newBreakpoint.Enabled = false;
                        newBreakpoint.Number = 0;
                        newBreakpoint.Line = breakpoint.Line;
                        newBreakpoint.Filename = breakpoint.Filename;
                        newBreakpoint.State = BreakpointStateEnum.Invalid;
                    }
                    else {
                        // update the breakpoints with proper information
                        newBreakpoint.Number = bp.Number;
                        newBreakpoint.Enabled = bp.Enabled;
                        newBreakpoint.Line = bp.Line; // do we have a line change?
                        newBreakpoint.Filename = bp.Filename;

                        if (bp.Line != breakpoint.Line) { // breakpoint has moved
                            newBreakpoint.State = BreakpointStateEnum.Moved;
                        }
                        else {
                            newBreakpoint.State = BreakpointStateEnum.Created;
                        }
                    }

                    // this will trigger a collection change that will update markers in the text editor,
                    // but do not add the breakpoint if another one exists in the same line
                    if (!unit.Breakpoints.Contains(newBreakpoint.Line)) {
                        unit.Breakpoints.Add(newBreakpoint);
                    }
                }
            }

            // then run the application
            mDebugSession.Run();
        }

        private void DebugMenuOnUpdate(object sender, EventArgs e) {
            DebugToolStripMenuItem.Enabled =
                (mProject != null && (GetActiveEditor()?.Unit?.InProject ?? true) == true) && mIDEState == IDEStateEnum.Idle;
        }

        private void DebugRunToCursorOnExecute(object sender, EventArgs e) {
            TextEditor textEditor = GetActiveEditor();
            mDebugSession.RunUntil(textEditor.Unit.Filename, textEditor.GetCursorPosition().Line);
        }

        private void DebugRunToCursorOnUpdate(object sender, EventArgs e) {
            RunToCursorContextMenuItem.Enabled = mDebugSession?.State == DebugSessionStateEnum.Stopped && mIDEState == IDEStateEnum.Debugging;
        }

        private void DebugStepOverOnExecute(object sender, EventArgs e) {
            mDebugSession.Next();
        }

        private void DebugStepOverOnUpdate(object sender, EventArgs e) {
            DebugStepOverToolStripMenuItem.Enabled = mDebugSession?.State == DebugSessionStateEnum.Stopped && mIDEState == IDEStateEnum.Debugging;
        }

        private void DebugStepIntoOnExecute(object sender, EventArgs e) {
            mDebugSession.StepInto();
        }

        private void DebugStepIntoOnUpdate(object sender, EventArgs e) {
            DebugStepIntoToolStripMenuItem.Enabled = mDebugSession?.State == DebugSessionStateEnum.Stopped && mIDEState == IDEStateEnum.Debugging;
        }

        private void DebugStepOutOnExecute(object sender, EventArgs e) {
            mDebugSession.StepOut();
        }

        private void DebugStepOutOnUpdate(object sender, EventArgs e) {
            DebugStepOutToolStripMenuItem.Enabled = mDebugSession?.State == DebugSessionStateEnum.Stopped && mIDEState == IDEStateEnum.Debugging;
        }

        private void DebugContinueOnExecute(object sender, EventArgs e) {
            mDebugSession.Continue();
        }

        private void DebugContinueOnUpdate(object sender, EventArgs e) {
            DebugContinueToolStripMenuItem.Enabled = mDebugSession?.State == DebugSessionStateEnum.Stopped && mIDEState == IDEStateEnum.Debugging;
        }

        private void EvaluateVariableMenuOnExecute(object sender, EventArgs e) {
            new QuickWatchDialog().ShowDialog();
        }

        private void EvaluateVariableMenuOnUpdate(object sender, EventArgs e) {
            EvaluateVariableToolStripMenuItem.Enabled = mIDEState == IDEStateEnum.Debugging;
        }

        private void ProgramResetMenuOnExecute(object sender, EventArgs e) {
            if (ProcessHelper.Instance.IsRunning) {
                ProcessHelper.Instance.Stop();
            }
        }

        private void ProgramResetMenuOnUpdate(object sender, EventArgs e) {
            if (mIDEState == IDEStateEnum.Debugging) {
                ProgramResetToolStripMenuItem.Visible = false;
            }
            else {
                ProgramResetToolStripMenuItem.Visible = true;
                ProgramResetToolStripMenuItem.Enabled = mIDEState == IDEStateEnum.Running;
            }
        }

        private void CancelBuildMenuOnExecute(object sender, EventArgs e) {
            mCompiler.Cancel();
        }

        private void CancelBuildMenuOnUpdate(object sender, EventArgs e) {
            CancelBuildToolStripMenuItem.Visible = mIDEState == IDEStateEnum.Building;
        }

        private void StopDebuggingMenuOnExecute(object sender, EventArgs e) {
            if (mDebugSession.State == DebugSessionStateEnum.Stopped) {
                mDebugSession.Exit();
            }
            else {
                mDebugSession.Stop();
            }
        }

        private void StopDebuggingMenuOnUpdate(object sender, EventArgs e) {
            StopDebuggingToolStripMenuItem.Visible = mIDEState == IDEStateEnum.Debugging;
        }

        private void LibrariesMenuOnExecute(object sender, EventArgs e) {
            if (LibrariesToolStripMenuItem.Checked) {
                mDevCppWorkspaceManager.GetCurrentWorkspace().ShowView(mLibrariesView.ViewName);
            }
            else {
                mDevCppWorkspaceManager.GetCurrentWorkspace().HideView(mLibrariesView.ViewName);
            }
        }

        private void LibrariesMenuOnUpdate(object sender, EventArgs e) {
            LibrariesToolStripMenuItem.Enabled = mIDEState == IDEStateEnum.Debugging;
        }

        private void DebugLogMenuOnExecute(object sender, EventArgs e) {
            if (DebugLogToolStripMenuItem.Checked) {
                mDevCppWorkspaceManager.GetCurrentWorkspace().ShowView(mDebugLogView.ViewName);
            }
            else {
                mDevCppWorkspaceManager.GetCurrentWorkspace().HideView(mDebugLogView.ViewName);
            }
        }

        private void DebugLogMenuOnUpdate(object sender, EventArgs e) {

        }

        private void CallStackMenuOnExecute(object sender, EventArgs e) {
            if (CallStackToolStripMenuItem.Checked) {
                mDevCppWorkspaceManager.GetCurrentWorkspace().ShowView(mCallStackView.ViewName);
            }
            else {
                mDevCppWorkspaceManager.GetCurrentWorkspace().HideView(mCallStackView.ViewName);
            }
        }

        private void CallStackMenuOnUpdate(object sender, EventArgs e) {
            CallStackToolStripMenuItem.Enabled = mIDEState == IDEStateEnum.Debugging;
        }

        private void WatchesMenuOnExecute(object sender, EventArgs e) {
            if (WatchesToolStripMenuItem.Checked) {
                mDevCppWorkspaceManager.GetCurrentWorkspace().ShowView(mWatchView.ViewName);
            }
            else {
                mDevCppWorkspaceManager.GetCurrentWorkspace().HideView(mWatchView.ViewName);
            }
        }

        private void WatchesMenuOnUpdate(object sender, EventArgs e) {
            WatchesToolStripMenuItem.Enabled = mIDEState == IDEStateEnum.Debugging;
        }

        private void CompilerLogOutputHandler(BuildMessage buildMessage) {
            this.Invoke((MethodInvoker)(() => {
                mCompilerOutputView.AppendText(buildMessage.RawMessage);
                // we just support error and warning messages for now
                if ((buildMessage.Type == BuildMessageTypeEnum.Error && buildMessage.SubType != BuildMessageSubTypeEnum.MoreUndefinedReferences) ||
                    buildMessage.Type == BuildMessageTypeEnum.Warning) {
                    mMessageListView.AppendMessage(buildMessage);
                }
            }));
        }

        private void TipOfTheDayToolStripMenuItemOnExecute(object sender, EventArgs e) {
            DevCpp.Configuration.DevCpp config = ConfigurationSingleton.Instance.DevCpp;

            TipOfDayDialog tipOfTheDayDialog = new TipOfDayDialog();
            tipOfTheDayDialog.DisplayAtStartup = config.Application.ShowTipsAtStartup;
            tipOfTheDayDialog.ShowDialog();

            config.Application.ShowTipsAtStartup = tipOfTheDayDialog.DisplayAtStartup;
            ConfigurationSingleton.Instance.DevCpp = config;
            ConfigurationSingleton.Instance.Save();
        }

        private void TipOfTheDayToolStripMenuItemOnUpdate(object sender, EventArgs e) {
            // nothing
        }

        private void HelpDevCppMenuOnExecute(object sender, EventArgs e) {
            MessageBoxEx.Show("This feature is not implemented yet.", BuildConfig.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
        }

        private void HelpDevCppMenuOnUpdate(object sender, EventArgs e) {
            // nothing
        }

        private void OpenMenuClickEvent(object sender, EventArgs e) {
            object tag = mProjectView.SelectedItem;
            if (tag == null) {
                return;
            }
            if (tag.GetType() == typeof(Unit)) {
                Unit unit = (Unit)tag;
                DoOpenUnit(unit, -1, -1, -1);
            }
        }

        private void RemoveFileContextMenuOnExecute(object sender, EventArgs e) {
            object o = mProjectView.SelectedItem;
            if (typeof(Folder) == o.GetType()) { // it's a folder
                // do nothing
            }
            else if (o.GetType() == typeof(DevProject)) {
                RemoveFromProjectMenuOnExecute(sender, e);
            }
            else if (typeof(Unit) == o.GetType()) { // it's a Unit
                Unit unit = (Unit)o;
                DialogResult result = MessageBox.Show("Are you sure you want to remove the file \"" + unit.Filename + "\" from the project?",
                    DevCpp.Utils.Constants.ApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (result == DialogResult.No) {
                    return;
                }
                bool removed = mProject.UnitCollection.Remove(unit);
                if (removed) {
                    KryptonPage page = GetPageFromUnit(unit);
                    if (page != null) {
                        KryptonDockingManager.RemovePage(page, true);
                    }
                }
                ProjectHelper.Save(mProject);
            }
        }

        private void RemoveFileContextMenuOnUpdate(object sender, EventArgs e) {
        }

        private void CommonContextMenuOpeningEvent(object sender, CancelEventArgs e) {
            object o = mProjectView.SelectedItem;
            if (o == null) {
                e.Cancel = true;
                return;
            }
            foreach (ToolStripItem item in CommonContextMenu.Items) {
                item.Visible = true;
            }
            if (typeof(Unit) == o.GetType()) {
                // section 1
                OpenToolStripContextMenuItem.Visible = true;
                OpenWithToolStripContextMenuItem.Visible = true;
                NewFileToolStripContextMenuItem.Visible = false;
                AddExistingFileToolStripContextMenuItem.Visible = false;

                // section 2
                Separator1ContextMenu.Visible = true;
                NewVirtualFolderToolStripContextMenuItem.Visible = false;

                // section 3
                Separator2ContextMenu.Visible = false;
                RenameToolStripContextMenuItem.Visible = true;
                DeleteToolStripContextMenuItem.Visible = false;
                RemoveFileToolStripContextMenuItem.Visible = true;

                // section 4
                ProjectOptionsToolStripContextMenuItem.Visible = false;
                FilePropertiesToolStripContextMenuItem.Visible = true;
            }
            else if (typeof(Folder) == o.GetType()) {
                // section 1
                OpenToolStripContextMenuItem.Visible = false;
                OpenWithToolStripContextMenuItem.Visible = false;
                NewFileToolStripContextMenuItem.Visible = true;
                AddExistingFileToolStripContextMenuItem.Visible = true;

                // section 2
                if (mProjectView.IsCategoryView) {
                    Separator1ContextMenu.Visible = false;
                    NewVirtualFolderToolStripContextMenuItem.Visible = false;
                }
                else {
                    Separator1ContextMenu.Visible = true;
                    NewVirtualFolderToolStripContextMenuItem.Visible = true;
                }

                // section 3
                if (mProjectView.IsCategoryView) {
                    Separator2ContextMenu.Visible = false;
                    RenameToolStripContextMenuItem.Visible = false;
                    DeleteToolStripContextMenuItem.Visible = false;
                }
                else {
                    Separator2ContextMenu.Visible = true;
                    RenameToolStripContextMenuItem.Visible = true;
                    DeleteToolStripContextMenuItem.Visible = true;
                }
                RemoveFileToolStripContextMenuItem.Visible = false;

                // section 4
                Separator3ContextMenu.Visible = false;
                ProjectOptionsToolStripContextMenuItem.Visible = false;
                FilePropertiesToolStripContextMenuItem.Visible = false;
            }
            else if (typeof(DevProject) == o.GetType()) {
                // section 1
                OpenToolStripContextMenuItem.Visible = false;
                OpenWithToolStripContextMenuItem.Visible = false;
                NewFileToolStripContextMenuItem.Visible = true;
                AddExistingFileToolStripContextMenuItem.Visible = true;

                // section 2
                if (mProjectView.IsCategoryView) {
                    Separator1ContextMenu.Visible = false;
                    NewVirtualFolderToolStripContextMenuItem.Visible = false;
                }
                else {
                    Separator1ContextMenu.Visible = true;
                    NewVirtualFolderToolStripContextMenuItem.Visible = true;
                }

                // section 3
                Separator2ContextMenu.Visible = false;
                RenameToolStripContextMenuItem.Visible = false;
                DeleteToolStripContextMenuItem.Visible = false;
                RemoveFileToolStripContextMenuItem.Visible = false;

                // section 4
                ProjectOptionsToolStripContextMenuItem.Visible = true;
                FilePropertiesToolStripContextMenuItem.Visible = false;
            }
        }

        private void ClearMarkers() {
            foreach (TextEditor textEditor in GetOpenEditors()) {
                if (textEditor.Unit.InProject) {
                    textEditor.ClearErrorMarkers();
                }
            }
        }

        private void ProjectViewNodeClickEvent(object sender, TreeNodeMouseClickEventArgs e) {
            if (e.Button == MouseButtons.Right) {
                return;
            }
            if (!ConfigurationSingleton.Instance.DevCpp.Application.DoubleClickToOpenFiles) {
                OpenMenuClickEvent(sender, e);
            }
        }

        private void ProjectViewNodeDoubleClickEvent(object sender, TreeNodeMouseClickEventArgs e) {
            if (ConfigurationSingleton.Instance.DevCpp.Application.DoubleClickToOpenFiles) {
                OpenMenuClickEvent(sender, e);
            }
        }

        private void ProjectViewNodeMoveEvent(object sender, TreeNodeMoveEventArgs e) {
            if (e.Unit == null) {
                return;
            }
            mProject.UnitCollection.Move(e.Unit, e.TargetFolder);
        }

        private void NewFileMenuOnExecute(object sender, EventArgs e) {
            InputDialog dialog = new InputDialog();
            dialog.Title = "New File";
            dialog.Label = "Enter the new file name:";
            dialog.DefaultText = Unit.UnitHelper.GenerateName(UnitTypeEnum.Other);
            dialog.SelectedDefaultText = true;
            dialog.AllowEmpty = false;
            DialogResult result = dialog.ShowDialog();

            if (result == System.Windows.Forms.DialogResult.OK) {
                Unit unit = Unit.UnitHelper.CreateNew(dialog.Input);
                DoOpenUnit(unit);
            }
        }

        private void NewFileMenuOnUpdate(object sender, EventArgs e) {
            // nothing
        }

        private void CheckForUpdatesToolStripMenuItemOnExecute(object sender, EventArgs e) {
            MessageBoxEx.Show("This feature is not implemented yet.", BuildConfig.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
        }

        private void CheckForUpdatesToolStripMenuItemOnUpdate(object sender, EventArgs e) {
            // nothing
        }

        private void EditorContextMenuOpeningEvent(object sender, CancelEventArgs e) {
            TextEditor editor = GetActiveEditor();

            PasteContextMenuItem.Enabled = editor?.CanPaste() ?? false;
            CopyContextMenuItem.Enabled = editor?.CanCopy() ?? false;
            CutContextMenuItem.Enabled = editor?.CanCopy() ?? false;
            RedoContextMenuItem.Enabled = editor?.CanRedo() ?? false;
            UndoContextMenuItem.Enabled = editor?.CanUndo() ?? false;
        }

        private void CommandShellToolStripMenuItemClickEvent(object sender, EventArgs e) {
            var process = new Process {
                StartInfo = new ProcessStartInfo {
                    FileName = @"cmd.exe",
                    UseShellExecute = false,
                    RedirectStandardOutput = false,
                    CreateNoWindow = false,
                    WorkingDirectory = mProject == null ? Environment.Environment.ApplicationDirectory : mProject.BaseDir
                }
            };
            process.Start();
        }

        private void ExplorerToolStripMenuItemClickEvent(object sender, EventArgs e) {
            string location = Environment.Environment.ApplicationDirectory;
            if (mProject != null && !string.IsNullOrEmpty(mProject.BaseDir)) {
                location = mProject.BaseDir;
            }
            string args = string.Format("/e, \"{0}\"", location);

            var process = new Process {
                StartInfo = new ProcessStartInfo {
                    FileName = "explorer.exe",
                    Arguments = args
                }
            };
            process.Start();
        }

        private void EditResourceFileToolStripMenuItemClickEvent(object sender, EventArgs e) {
        }

        private void GenerateMakefileOnExecute(object sender, EventArgs e) {
            CompilerSet compilerSet = ConfigurationSingleton.Instance.DevCpp.Environment.GetDefaultCompilerSet();
            new GenerateMakefileDialog(mProject, compilerSet).ShowDialog();
        }

        private void GenerateMakefileOnUpdate(object sender, EventArgs e) {
            GenerateMakefileToolStripMenuItem.Enabled = (mProject != null && mIDEState == IDEStateEnum.Idle);
        }

        private void MainFormDragEnterEvent(object sender, DragEventArgs e) {
            if (e.Data.GetDataPresent(DataFormats.FileDrop)) {
                e.Effect = DragDropEffects.Link;
            }
            else {
                e.Effect = DragDropEffects.None;
            }
        }

        private void MainFormDragDropEvent(object sender, DragEventArgs e) {
            if (e.Data.GetDataPresent(DataFormats.FileDrop)) {
                string[] files = (string[])(e.Data.GetData(DataFormats.FileDrop));
                foreach (string file in files) {
                    DoOpen(file);
                }
            }
        }

        private void ViewToolStripMenuItemDropDownOpeningEvent(object sender, EventArgs e) {
            ProjectExplorerToolStripMenuItem.Checked = mDevCppWorkspaceManager.IsViewVisible(mProjectView.ViewName);
            BuildOutputToolStripMenuItem.Checked = mDevCppWorkspaceManager.IsViewVisible(mCompilerOutputView.ViewName);
            ErrorListToolStripMenuItem.Checked = mDevCppWorkspaceManager.IsViewVisible(mMessageListView.ViewName);
            FindResultsToolStripMenuItem.Checked = mDevCppWorkspaceManager.IsViewVisible(mFindResultsView.ViewName);
            BreakpointsToolStripMenuItem.Checked = mDevCppWorkspaceManager.IsViewVisible(mBreakpointsView.ViewName);
        }

        private void DebugWindowsToolStripMenuItemDropDownOpeningEvent(object sender, EventArgs e) {
            CallStackToolStripMenuItem.Checked = mDevCppWorkspaceManager.IsViewVisible(mCallStackView.ViewName);
            WatchesToolStripMenuItem.Checked = mDevCppWorkspaceManager.IsViewVisible(mWatchView.ViewName);
            LibrariesToolStripMenuItem.Checked = mDevCppWorkspaceManager.IsViewVisible(mLibrariesView.ViewName);
            DebugLogToolStripMenuItem.Checked = mDevCppWorkspaceManager.IsViewVisible(mDebugLogView.ViewName);
        }

        private void EncodingToolStripStatusLabelClickEvent(object sender, EventArgs e) {
            EncodingMoreToolStripMenuItemClickEvent(sender, e);
        }

        private void EncodingMoreToolStripMenuItemClickEvent(object sender, EventArgs e) {
            TextEditor textEditor = GetActiveEditor();

            EncodingDialog dialog = new EncodingDialog();
            dialog.Encoding = textEditor.GetEncoding();

            if (dialog.ShowDialog() == DialogResult.OK) {
                EncodingInfo encoding = dialog.Encoding;
                textEditor.Reload(encoding);
                EncodingToolStripStatusLabel.Text = textEditor.GetEncoding().CapitalizedHeaderName;
            }
        }

        private void EncodingToolStripStatusLabelDropDownOpening(object sender, EventArgs e) {
            TextEditor textEditor = GetActiveEditor();
            EncodingInfo encodingInfo = textEditor.GetEncoding();

            List<ToolStripItem> entries = new List<ToolStripItem>();
            foreach (EncodingInfo encoding in EncodingsHelper.GetDefaultEncodings()) {
                ToolStripMenuItem item = new ToolStripMenuItem {
                    Text = encoding.HeaderName.ToUpper()
                };
                entries.Add(item);
                item.Click += delegate (object sender2, EventArgs e2) {
                    textEditor.Reload(encoding);
                    EncodingToolStripStatusLabel.Text = textEditor.GetEncoding().CapitalizedHeaderName;
                };
            }
            EncodingToolStripStatusLabel.DropDownItems.Clear();
            EncodingToolStripStatusLabel.DropDownItems.AddRange(entries.ToArray());
            EncodingToolStripStatusLabel.DropDownItems.Add(new ToolStripSeparator());

            ToolStripMenuItem moreItem = new ToolStripMenuItem {
                Text = "More..."
            };
            moreItem.Click += EncodingMoreToolStripMenuItemClickEvent;
            EncodingToolStripStatusLabel.DropDownItems.Add(moreItem);

            ToolStripMenuItem selectedItem = new ToolStripMenuItem {
                Checked = true,
                Text = encodingInfo.HeaderName.ToUpper()
            };
            EncodingToolStripStatusLabel.DropDownItems.Insert(0, selectedItem);
            EncodingToolStripStatusLabel.DropDownItems.Insert(1, new ToolStripSeparator());
        }

        private void InsertCodeSnippetMenuDropDownOpeningEvent(object sender, EventArgs e) {

            ToolStripDropDownItem m = (ToolStripDropDownItem)sender;

            // Rebuild menu entries
            m.DropDownItems.Clear();

            // populate menus with default code snippets
            Collection<CodeSnippet> snippets = DefaultCodeSnippets.GetReadOnlyCodeSnippets();
            snippets.AddRange<CodeSnippet>(ConfigurationSingleton.Instance.DevCpp.Editor.CodeSnippets?.OrderBy(s => s.Section));

            if (snippets == null || snippets.Count() == 0) {
                ToolStripItem noSnippets = new ToolStripMenuItem("No code snippets defined");
                noSnippets.Enabled = false;
                m.DropDownItems.Add(noSnippets);

                // We need to resubscribe the event handler
                m.DropDownOpening += InsertCodeSnippetMenuDropDownOpeningEvent;

                return;
            }

            Func<ToolStripItem[]> GenerateCodeSnippetsMenu = () => {

                List<ToolStripItem> entries = new List<ToolStripItem>();
                int section = snippets.First().Section;

                foreach (CodeSnippet snippet in snippets) {
                    ToolStripMenuItem mi = new ToolStripMenuItem(snippet.MenuEntry);
                    mi.Click += delegate (object sender2, EventArgs e2) {
                        InsertCodeSnippet(snippet.Code);
                    };
                    if (section != snippet.Section) {
                        entries.Add(new ToolStripSeparator());
                        section = snippet.Section;
                    }
                    entries.Add(mi);
                }
                return entries.ToArray<ToolStripItem>();
            };

            m.DropDownItems.AddRange(GenerateCodeSnippetsMenu());

            // We need to resubscribe the event handler
            m.DropDownOpening += InsertCodeSnippetMenuDropDownOpeningEvent;
        }
    }
}
