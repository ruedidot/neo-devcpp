using System;
using System.ComponentModel;
using System.Runtime.Serialization;

namespace DevCpp.Build.Entities {
    [DataContract(Namespace = "")]
    [Serializable()]
    public class CompilerSetPrograms : INotifyPropertyChanged {
        private string mGcc = "gcc.exe";
        private string mGpp = "g++.exe";
        private string mMake = "mingw32-make.exe";
        private string mGdb = "gdb32.exe";
        private string mWindres = "windres.exe";
        private string mDllwrap = "dllwrap.exe";
        private string mGprof = "gprof.exe";
        private string mArchive = "ar.exe";

        [field: NonSerialized()]
        public event PropertyChangedEventHandler PropertyChanged;

        [DataMember()]
        public string Gcc {
            get {
                return mGcc;
            }
            set {
                mGcc = value;
                RaisePropertyChanged("Gcc");
            }
        }

        [DataMember()]
        public string Gpp {
            get {
                return mGpp;
            }
            set {
                mGpp = value;
                RaisePropertyChanged("Gpp");
            }
        }

        [DataMember()]
        public string Make {
            get {
                return mMake;
            }
            set {
                mMake = value;
                RaisePropertyChanged("Make");
            }
        }

        [DataMember()]
        public string Gdb {
            get {
                return mGdb;
            }
            set {
                mGdb = value;
                RaisePropertyChanged("Gdb");
            }
        }

        [DataMember()]
        public string Windres {
            get {
                return mWindres;
            }
            set {
                mWindres = value;
                RaisePropertyChanged("Windres");
            }
        }

        [DataMember()]
        public string DllWrap {
            get {
                return mDllwrap;
            }
            set {
                mDllwrap = value;
                RaisePropertyChanged("DllWrap");
            }
        }

        [DataMember()]
        public string Gprof {
            get {
                return mGprof;
            }
            set {
                mGprof = value;
                RaisePropertyChanged("Gprof");
            }
        }

        [DataMember()]
        public string Archive {
            get {
                return mArchive;
            }
            internal set {
                mArchive = value;
                RaisePropertyChanged("Archive");
            }
        }

        private void RaisePropertyChanged(string propertyName) {
            var handler = PropertyChanged;
            if (handler != null) {
                handler(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
