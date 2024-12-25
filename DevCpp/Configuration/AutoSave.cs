using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Configuration {

	[DataContract(Namespace = "")]
	[Serializable()]
	public class AutoSave {

		[DataMember()]
		public bool Enabled {
			get {
				return mEnable;
			}
			set {
				mEnable = value;
			}
		}
		private bool mEnable;

        [DataMember()]
        public int Interval {
			get {
				return mInterval;
			}
			set {
				mInterval = value;
			}
		}
		private int mInterval;

		[DataMember()]
		public AutoSaveModeEnum Mode {
			get {
				return mAutoSaveMode;
			}
			set {
				mAutoSaveMode = value;
			}
		}
		private AutoSaveModeEnum mAutoSaveMode;

		[DataMember()]
		public AutoSaveFormatEnum Format {
			get {
				return mAutoSaveFormat;
			}
			set {
				mAutoSaveFormat = value;
			}
		}
		private AutoSaveFormatEnum mAutoSaveFormat;
	}
}
