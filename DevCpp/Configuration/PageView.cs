using System;
using System.Runtime.Serialization;

namespace DevCpp.Configuration {
	[DataContract(Namespace = "")]
	[Serializable()]
	public class PageView {
		private string mUniqueName = "";
		private bool mVisible = true;
		private bool mHidden = false;

		[DataMember()]
		public string UniqueName {
			get {
				return mUniqueName;
			}
			set {
				mUniqueName = value;
			}
		}

		[DataMember()]
		public bool Visible {
			get {
				return mVisible;
			}
			set {
				mVisible = value;
			}
		}

		[DataMember()]
		public bool Hidden {
			get {
				return mHidden;
			}
			set {
				mHidden = value;
			}
		}
	}
}
