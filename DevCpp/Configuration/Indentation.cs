using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Configuration {
	[DataContract(Namespace = "")]
	[Serializable()]
	public class Indentation : INotifyPropertyChanged {
		private bool mClasses;

		[DataMember()]
		public bool Classes {
			get {
				return mClasses;
			}
			set {
				mClasses = value;
				NotifyPropertyChanged();
			}
		}

		[DataMember()]
		public bool Switches {
			get; set;
		}

		[DataMember()]
		public bool Cases {
			get; set;
		}

		[DataMember()]
		public bool Namespaces {
			get; set;
		}

		[DataMember()]
		public bool Modifiers {
			get; set;
		}

		[DataMember()]
		public bool Preprocessor {
			get; set;
		}

		[field: NonSerialized()]
		public event PropertyChangedEventHandler PropertyChanged;

		protected virtual void NotifyPropertyChanged([CallerMemberName] string propertyName = null) {
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
