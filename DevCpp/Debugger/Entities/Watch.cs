using DevCpp.Editor;
using DevCpp.Project.User;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text;

namespace DevCpp.Debugger.Entities {

    enum WatchStateEnum {
        Invalid = 0,
        NotInitialized = 1,
        Created = 2,
        Updated = 3,
    }

    [DataContract(Namespace = "")]
    [Serializable()]

    public class Watch : INotifyPropertyChanged {

        private static int mSeed = 1;
        private int mId;
        private string mName;
        private string mFrame;
        private WatchStateEnum mState = WatchStateEnum.NotInitialized;
        private Variable mVariable;

        public event PropertyChangedEventHandler PropertyChanged;

        public Watch() {
            this.mId = mSeed++;
        }

        private void NotifyPropertyChanged([CallerMemberName] string propertyName = null) {
            if (PropertyChanged != null) {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        public int Id {
            get {
                return mId;
            }
        }

        [DataMember()]
        public string Name {
            get {
                return mName;
            }
            set {
                mName = value;
            }
        }

        [IgnoreDataMember]
        internal string Frame {
            get {
                return mFrame;
            }
            set {
                mFrame = value;
            }
        }

        [IgnoreDataMember]
        internal WatchStateEnum State {
            get {
                return mState;
            }
            set {
                mState = value;
            }
        }

        [IgnoreDataMember]
        public Variable Variable {
            get {
                return mVariable;
            }
            set {
                mVariable = value;
                if (mVariable != null) {
                    //mVariable.PropertyChanged += VariablePropertyChanged;
                    NotifyPropertyChanged();
                }
            }
        }

        [IgnoreDataMember]
        public string VariableValue {
            get {
                if (mVariable == null) {
                    return null;
                }
                return mVariable.Value;
            }
        }

        [IgnoreDataMember]
        public string VariableType {
            get {
                if (mVariable == null) {
                    return null;
                }
                return mVariable.Type;
            }
        }

        void VariablePropertyChanged(object sender, PropertyChangedEventArgs e) {
            NotifyPropertyChanged();
        }

        public override bool Equals(object obj) {
            return obj is Watch watch &&
                   Id == watch.Id;
        }

        public override int GetHashCode() {
            return 539060726 + EqualityComparer<string>.Default.GetHashCode(Name);
        }

        [OnDeserialized()]
        private void OnDeserialized(StreamingContext context) {
            mState = WatchStateEnum.NotInitialized;
        }
    }
}
