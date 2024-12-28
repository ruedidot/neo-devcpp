using DevCpp.Editor;
using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Breakpoint = DevCpp.Editor.Breakpoint;

namespace DevCpp.Project.Entities {
    [DataContract(Namespace = "")]
    [Serializable()]
#pragma warning disable CS0659 // Type overrides Object.Equals(object o) but does not override Object.GetHashCode()
	public class Unit : INotifyPropertyChanged {
#pragma warning restore CS0659 // Type overrides Object.Equals(object o) but does not override Object.GetHashCode()

		private string mBaseFolder;
        private string mFilename;
        private Folder mFolder;
        private bool mIsCpp;
        private bool mIsResource;
        private string mRelativePath;
        private bool mDoCompile = true;
        private bool mDoLink = true;
        private bool mReadOnly = false;
        private bool mEphemeral = false;
        private bool mIsInProject = false;

        public event PropertyChangedEventHandler PropertyChanged;

        public Unit() {
            mBreakpoints.CollectionChanged += BreakpointsCollectionChangedEvent;
        }

		private void BreakpointsCollectionChangedEvent(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) {
            if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Add) {
                foreach (Breakpoint breakpoint in e.NewItems) {

                    MarkerTypeEnum markerType = MarkerTypeEnum.None;
                    switch (breakpoint.State) {
                        case Breakpoint.BreakpointStateEnum.Created:
                            markerType = MarkerTypeEnum.BreakpointSet;
                            break;
                        case Breakpoint.BreakpointStateEnum.Moved:
                            markerType = MarkerTypeEnum.BreakpointSet;
                            break;
                        case Breakpoint.BreakpointStateEnum.NotInitialized:
                            markerType = MarkerTypeEnum.Breakpoint;
                            break;
                        case Breakpoint.BreakpointStateEnum.Invalid:
                            markerType = MarkerTypeEnum.InvalidBreakpoint;
                            break;
                    }

                    Markers.Add(new UnitMarker() {
                        MarkerType = markerType,
                        Position = new MarkerPosition() {
                            Line = breakpoint.Line
                        }
                    });
                }
            }
            else if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Reset) {
                foreach (UnitMarker marker in Markers.ToArray()) {
                    int line = marker.Position.Line;
                    if (marker.MarkerType == MarkerTypeEnum.BreakpointSet || marker.MarkerType == MarkerTypeEnum.InvalidBreakpoint) {
                        Markers.Remove(marker);
                    }
                    Markers.Add(new UnitMarker() {
                        MarkerType = MarkerTypeEnum.Breakpoint,
                        Position = new MarkerPosition() {
                            Line = line
                        }
                    });
                }
            }
            else if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Remove) {
                foreach (Breakpoint breakpoint in e.OldItems) {
                    switch (breakpoint.State) {
                        case Breakpoint.BreakpointStateEnum.Invalid:
                            Markers.Remove(breakpoint.Line, MarkerTypeEnum.InvalidBreakpoint);
                            break;
                        case Breakpoint.BreakpointStateEnum.Created:
                            Markers.Remove(breakpoint.Line, MarkerTypeEnum.BreakpointSet);
                            break;
                        case Breakpoint.BreakpointStateEnum.Moved:
                            Markers.Remove(breakpoint.Line, MarkerTypeEnum.BreakpointSet);
                            break;
                        case Breakpoint.BreakpointStateEnum.NotInitialized:
                            Markers.Remove(breakpoint.Line, MarkerTypeEnum.Breakpoint);
                            break;
                    }
                }
            }
            else if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Replace) {
                Breakpoint breakpoint = e.NewItems[0] as Breakpoint;
                
                foreach (int oldLine in e.OldItems) {
                    UnitMarker marker = Markers.Get(oldLine);
                    marker.Position.Line = breakpoint.Line;
                }
            }
		}

		private void NotifyPropertyChanged([CallerMemberName] String propertyName = "") {
            if (PropertyChanged != null) {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        //properties set up extenally
        private BookmarkCollection mBookmarks = new BookmarkCollection();
        private BreakpointCollection mBreakpoints = new BreakpointCollection();

        /// <summary>
        /// Unit's filename
        /// </summary>
        /// <example>
        /// Untitled1.cpp or main.c (does not include file path)
        /// </example>
        [DataMember()]
        public string Filename {
            get {
                return mFilename;
            }
            set {
                mFilename = value;
            }
        }

        /// <summary>
        /// Base folder of Unit. It's the project base folder in the case of a Unit belonging to a project
        /// or the fullpath of a standalone file
        /// </summary>
        /// <example>
        /// C:\DevCpp\Examples\Calculator
        /// </example>
        public string BaseFolder {
            get {
                return mBaseFolder;
            }
            set {
                mBaseFolder = value;
            }
        }

        /// <summary>
        /// Virtual folder of Unit. A virtual folder is always inside the project base directory
        /// </summary>
        /// <example>
        /// Includes
        /// </example>
        [DataMember(EmitDefaultValue = false)]
        public Folder Folder {
            get {
                return mFolder;
            }
            set {
                mFolder = value;
            }
        }

        /// <summary>
        /// Unit's relative path relative to the base folder. Null in the case of a standalone file
        /// </summary>
        /// <example>
        /// ..\..\Includes
        /// </example>
        [DataMember(EmitDefaultValue = false)]
        public string RelativePath {
            get {
                return mRelativePath == null ? string.Empty : mRelativePath;
            }
            set {
                mRelativePath = value;
            }
        }

        [DataMember()]
        public bool IsCpp {
            get {
                return mIsCpp;
            }
            set {
                mIsCpp = value;
            }
        }

        [DataMember()]
        public bool IsResource {
            get {
                return mIsResource;
            }
            set {
                mIsResource = value;
            }
        }

        [DataMember()]
        public bool DoCompile {
            get {
                return mDoCompile;
            }
            set {
                mDoCompile = value;
            }
        }

        [DataMember()]
        public bool DoLink {
            get {
                return mDoLink;
            }
            set {
                mDoLink = value;
            }
        }

        public BookmarkCollection Bookmarks {
            get {
                return mBookmarks;
            }   
            set {
                mBookmarks = value;
            }
        }

        public bool IsNew {
            get {
                if (InProject) {
                    return mRelativePath == null ? true : false;
                }
                else {
                    return BaseFolder == null ? true : false;
                }
            }
        }

        public bool InProject {
            get {
                return mIsInProject;
            }
            set {
                mIsInProject = value;
            }
        }

        /// <summary>
        /// Unit's full path
        /// </summary>
        /// <example>
        /// C:\DevCpp\Examples\Calculator\Calculator.cpp
        /// </example>
        public string FullPath {
            get {
                if (IsNew) {
                    return Path.Combine(BaseFolder == null ? string.Empty : BaseFolder, Filename);
                }
                return Path.GetFullPath(Path.Combine(BaseFolder, RelativePath, Filename));
            }
        }

        public bool IsReadOnly {
            get {
                return mReadOnly;
            }
            set {
                mReadOnly = value;
            }
        }

        public bool IsEphemeral {
            get {
                return mEphemeral;
            }
            set {
                mEphemeral = value;
            }
        }

        public UnitTypeEnum Type {
            get {
                UnitTypeEnum type;
                string extension = Path.GetExtension(Filename).ToLowerInvariant();
                switch (extension) {
                    case ".cpp":
                    case ".cxx":
                    case ".c++":
                        type = UnitTypeEnum.CppSource;
                        break;
                    case ".c":
                    case ".cc":
                        type = UnitTypeEnum.CSource;
                        break;
                    case ".h":
                    case ".hpp":
                    case ".hh":
                    case ".rh":
                    case ".hxx":
                        type = UnitTypeEnum.Header;
                        break;
                    case ".rc":
                        type = UnitTypeEnum.Resource;
                        break;
                    default:
                        type = UnitTypeEnum.Other;
                        break;
                }
                return type;
            }
        }

        public override bool Equals(object obj) {
            if (obj == null || GetType() != obj.GetType()) {
                return false;
            }
            Unit unit = (Unit)obj;
            return FullPath.Equals(unit.FullPath);

        }

        [OnDeserialized]
        public void OnDeserialized(StreamingContext context) {
            mIsInProject = true; // if we have been deserialized then we belong to a project
            mBookmarks = new BookmarkCollection();
            mBreakpoints = new BreakpointCollection();
            mBreakpoints.CollectionChanged += BreakpointsCollectionChangedEvent;
        }

        private MarkerCollection mMarkerCollection;

        internal MarkerCollection Markers {
            get {
                if (mMarkerCollection == null) {
                    mMarkerCollection = new MarkerCollection();
                }
                return mMarkerCollection;
            }
        }

        internal BreakpointCollection Breakpoints {
            get {
                if (mBreakpoints == null) {
                    mBreakpoints = new BreakpointCollection();
                }
                return mBreakpoints;
            }
        }

        public static class UnitHelper {
            private static int _untitled = 1;

            public static string GenerateName(UnitTypeEnum type) {
                string filename = "Untitled" + _untitled++;
                switch (type) {
                    case UnitTypeEnum.CppSource:
                        filename += ".cpp";
                        break;
                    case UnitTypeEnum.CSource:
                        filename += ".c";
                        break;
                    case UnitTypeEnum.Header:
                        filename += ".h";
                        break;
                    case UnitTypeEnum.Resource:
                        filename += ".rc";
                        break;
                    case UnitTypeEnum.Other:
                        filename += ".txt";
                        break;
                }
                return filename;
            }

            public static string GetMatchExtension(string filename, UnitTypeEnum type) {
                string[] sources = new string[] { ".c", ".cc", ".cpp", ".cxx", ".c++" };
                string[] headers = new string[] { ".h", ".rh", ".hpp", ".hh", ".hxx" };

                string match = null;
                string extension = Path.GetExtension(filename);
                if (type == UnitTypeEnum.CppSource || type == UnitTypeEnum.CSource) {
                    for (int i = 0; i < sources.Length; i++) {
                        if (extension.Equals(sources[i], StringComparison.InvariantCultureIgnoreCase)) {
                            match = headers[i];
                            return match;
                        }
                    }
                }
                else if (type == UnitTypeEnum.Header) {
                    for (int i = 0; i < headers.Length; i++) {
                        if (extension.Equals(headers[i], StringComparison.InvariantCultureIgnoreCase)) {
                            match = sources[i];
                            return match;
                        }
                    }
                }
                return match;
            }

            public static Unit CreateNew(string filename) // standalone file
            {
                Unit unit = new Unit();
                unit.Filename = filename;
                unit.InProject = false;
                return unit;
            }

            public static void Rename(Unit unit, string newFilename) {
                string fromFilename = unit.FullPath;
                string toFilename = Path.Combine(unit.BaseFolder, newFilename);
                File.Move(fromFilename, toFilename);
            }

            public static Unit CreateNew(string filename, DevProject project, string folder = null, string defaultCode = "") {
                // first create logical file on disk
                StreamWriter writer = File.CreateText(filename);
                if (!string.IsNullOrWhiteSpace(defaultCode)) {
                    writer.Write(defaultCode);
                }
                writer.AutoFlush = true;
                writer.Close();

                // then create a Unit from file
                Unit unit = new Unit();
                unit.Filename = Path.GetFileName(filename);
                unit.RelativePath = Utils.Util.GetPathRelativeTo(project.BaseDir, Path.GetDirectoryName(filename));
                unit.InProject = true;
                unit.BaseFolder = project.BaseDir;
                unit.Folder = folder == null ? null : new Folder(folder);
                unit.IsCpp = false;

                string extension = Path.GetExtension(filename).ToLowerInvariant();
                switch (extension) {
                    case ".cpp":
                    case ".cxx":
                    case ".c++":
                        unit.IsCpp = true;
                        goto case ".c";
                    case ".c":
                    case ".cc":
                        unit.DoCompile = true;
                        unit.DoLink = true;
                        unit.IsResource = false;
                        break;
                    case ".h":
                    case ".hpp":
                        unit.DoCompile = false;
                        unit.DoLink = false;
                        unit.IsResource = false;
                        break;
                    case ".rc":
                        unit.DoCompile = true;
                        unit.DoLink = true;
                        unit.IsResource = true;
                        break;
                    default:
                        unit.DoCompile = false;
                        unit.DoLink = false;
                        unit.IsResource = false;
                        break;
                }
                return unit;
            }

            public static Unit CreateFrom(string filename, bool readOnly = false, bool ephemeral = false) {
                Unit unit = new Unit();
                unit.Filename = Path.GetFileName(filename);
                unit.BaseFolder = Path.GetDirectoryName(filename);
                unit.InProject = false;
                unit.IsReadOnly = readOnly;
                unit.IsEphemeral = ephemeral;
                return unit;
            }

            public static Unit CreateFrom(string filename, string baseDir, string folder = null) {
                Unit unit = new Unit();
                unit.Filename = Path.GetFileName(filename);
                unit.RelativePath = Utils.Util.GetPathRelativeTo(baseDir, Path.GetDirectoryName(filename));
                unit.BaseFolder = baseDir;
                unit.InProject = true;
                unit.IsCpp = false;
                unit.Folder = folder == null ? null : new Folder(folder);

                string extension = Path.GetExtension(filename).ToLowerInvariant();
                switch (extension) {
                    case ".cpp":
                    case ".cxx":
                    case ".c++":
                        unit.IsCpp = true;
                        goto case ".c";
                    case ".c":
                    case ".cc":
                        unit.DoCompile = true;
                        unit.DoLink = true;
                        unit.IsResource = false;
                        break;
                    case ".h":
                    case ".hpp":
                        unit.DoCompile = false;
                        unit.DoLink = false;
                        unit.IsResource = false;
                        break;
                    case ".rc":
                        unit.DoCompile = true;
                        unit.DoLink = true;
                        unit.IsResource = true;
                        break;
                    default:
                        unit.DoCompile = false;
                        unit.DoLink = false;
                        unit.IsResource = false;
                        break;
                }
                return unit;
            }

            public static Unit CreateFrom(string filename, DevProject project, string folder = null) {
                Unit unit = new Unit();
                unit.Filename = Path.GetFileName(filename);
                unit.RelativePath = Utils.Util.GetPathRelativeTo(project.BaseDir, Path.GetDirectoryName(filename));
                unit.BaseFolder = project.BaseDir;
                unit.InProject = true;
                unit.IsCpp = false;
                unit.Folder = folder == null ? null : new Folder(folder);

                string extension = Path.GetExtension(filename).ToLowerInvariant();
                switch (extension) {
                    case ".cpp":
                    case ".cxx":
                    case ".c++":
                        unit.IsCpp = true;
                        goto case ".c";
                    case ".c":
                    case ".cc":
                        unit.DoCompile = true;
                        unit.DoLink = true;
                        unit.IsResource = false;
                        break;
                    case ".h":
                    case ".hpp":
                        unit.DoCompile = false;
                        unit.DoLink = false;
                        unit.IsResource = false;
                        break;
                    case ".rc":
                        unit.DoCompile = true;
                        unit.DoLink = true;
                        unit.IsResource = true;
                        break;
                    default:
                        unit.DoCompile = false;
                        unit.DoLink = false;
                        unit.IsResource = false;
                        break;
                }
                return unit;
            }
        }
    }
}
