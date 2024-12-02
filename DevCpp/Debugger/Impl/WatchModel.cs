using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DevCpp.Debugger.Impl {
    public class WatchModel : INotifyPropertyChanged {

        private string mValue;
        private IWatchModelValue mWatchModelValue;

        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged(String info) {
            if (PropertyChanged != null) {
                PropertyChanged(this, new PropertyChangedEventArgs(info));
            }
        }

        public int Id { get; set; }

        public List<WatchModel> Children { get; set; }

        public string DisplayName { get; set; }

        public IWatchModelValue WatchModelValue {
            get {
                return mWatchModelValue;
            }
            set {
                mWatchModelValue = value;
                NotifyPropertyChanged("WatchModelValue");
            }
        }

        public string Type { get; set; }

        public bool HasChildren { get; set; }

        public WatchModel Parent { get; set; }

        public string ParentName { get; set; }

        public string Key { get; set; }

        public bool HasChanged { get; internal set; }
    }
}
