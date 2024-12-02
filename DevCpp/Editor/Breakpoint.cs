using DevCpp.Project.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Editor {
	[DataContract(Namespace = "")]
	[Serializable()]

	public class Breakpoint : INotifyPropertyChanged {

        internal enum BreakpointStateEnum {
            NotInitialized,
            Created,
			Moved,
			Invalid
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged(string propertyName, object oldValue, object newValue) {
            PropertyChanged?.Invoke(this, new ExtendedPropertyChangedEventArgs(propertyName, oldValue, newValue));
        }

		public int Number {
			get {
				return mNumber;
			}
			set {
				mNumber = value;
			}
		}
        private int mNumber;

        [DataMember()]
		public int Line {
			get {
				return mLine;
			}
			set {
				if (mLine != value) {
                    var oldValue = mLine;
                    mLine = value;
                    var newValue = this;
                    NotifyPropertyChanged("Line", oldValue, newValue);
				}
			}
		}
        private int mLine;

        [DataMember()]
		public bool Enabled {
			get {
				return mEnabled;
			}
			set {
				if (mEnabled != value) {
					mEnabled = value;
					//NotifyPropertyChanged();
				}
			}
		}
        private bool mEnabled = true;

		public string Filename {
			get {
				return mFilename;
			}
			set {
				mFilename = value;
			}
		}
		private string mFilename;

        internal BreakpointStateEnum State {
            get {
                return mState;
            }
            set {
				if (mState != value) {
					var oldValue = mState;
					mState = value;
					var newValue = this;
					NotifyPropertyChanged("State", oldValue, newValue);
				}
            }
        }
        private BreakpointStateEnum mState = BreakpointStateEnum.NotInitialized;
    }
}
