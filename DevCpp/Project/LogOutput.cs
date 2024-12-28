using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Project {

    [DataContract(Namespace = "")]
    [Serializable()]
    public class LogOutput : INotifyPropertyChanged {

        public event PropertyChangedEventHandler PropertyChanged;

        [DataMember()]
        public bool Enabled {
            get {
                return mEnabled;
            }
            set {
                mEnabled = value;
            }
        }
        private bool mEnabled;

        [DataMember()]
        public string LogDirectory {
            get {
                return mLogDirectory;
            }
            set {
                mLogDirectory = value;
                RaisePropertyChanged(nameof(LogDirectory));
            }
        }
        private string mLogDirectory;

        private void RaisePropertyChanged(string propertyName) {
            var handler = PropertyChanged;
            if (handler != null) {
                handler(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
