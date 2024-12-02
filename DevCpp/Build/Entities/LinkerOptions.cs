using DevCpp.Build.Entities.Converters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.Serialization;

namespace DevCpp.Build.Entities {
    [DataContract(Namespace = "")]
    [Serializable()]
    public class LinkerOptions {
        private bool mLinkObjc;
        private bool mDebugging;
        private bool mNoStdLib;
        private bool mNoConsoleWindow;
        private bool mStripExecutable;

        [BrowsableAttribute(true)]
        [Category("Linker")]
        [DisplayName("Link an Objective C/C++ program (-lobjc)")]
        [TypeConverter(typeof(BooleanTypeConverter))]
        [DataMember()]
        public bool LinkObjectiveC {
            get {
                return mLinkObjc;
            }
            set {
                mLinkObjc = value;
            }
        }

        [BrowsableAttribute(true)]
        [Category("Linker")]
        [DisplayName("Generate debugging information (-g3)")]
        [TypeConverter(typeof(BooleanTypeConverter))]
        [DataMember()]
        public bool Debugging {
            get {
                return mDebugging;
            }
            set {
                mDebugging = value;
            }
        }

        [BrowsableAttribute(true)]
        [Category("Linker")]
        [DisplayName("Do not use standard system libraries (-nostdlib)")]
        [TypeConverter(typeof(BooleanTypeConverter))]
        [DataMember()]
        public bool NoStandardLibraries {
            get {
                return mNoStdLib;
            }
            set {
                mNoStdLib = value;
            }
        }

        [BrowsableAttribute(true)]
        [Category("Linker")]
        [DisplayName("Create GUI application (-mwindow)")]
        [TypeConverter(typeof(BooleanTypeConverter))]
        [DataMember()]
        public bool NoConsoleWindow {
            get {
                return mNoConsoleWindow;
            }
            set {
                mNoConsoleWindow = value;
            }
        }

        [BrowsableAttribute(true)]
        [Category("Linker")]
        [DisplayName("Strip executable (-s)")]
        [TypeConverter(typeof(BooleanTypeConverter))]
        [DataMember()]
        public bool StripExecutable {
            get {
                return mStripExecutable;
            }
            set {
                mStripExecutable = value;
            }
        }

        public string GetFlags() {
            List<string> flags = new List<string>();
            if (StripExecutable) {
                flags.Add("-s");
            }
            if (NoConsoleWindow) {
                flags.Add("-mwindows");
            }
            if (NoStandardLibraries) {
                flags.Add("-nostdlib");
            }
            if (Debugging) {
                flags.Add("-g3");
            }
            if (LinkObjectiveC) {
                flags.Add("-lobjc");
            }
            return string.Join(" ", flags);
        }
    }
}
