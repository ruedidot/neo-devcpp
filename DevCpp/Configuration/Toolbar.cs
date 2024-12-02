using System;
using System.Runtime.Serialization;

namespace DevCpp.Configuration {
	[DataContract(Namespace = "")]
	[Serializable()]
	public class Toolbar {
		private ToolbarEnum mType;
		private bool mVisible;
		private int mTop;
		private int mLeft;

		public Toolbar() {
		}

		[DataMember()]
		public ToolbarEnum Type {
			get {
				return mType;
			}
			set {
				mType = value;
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
		public int Top {
			get {
				return mTop;
			}
			set {
				mTop = value;
			}
		}

		[DataMember()]
		public int Left {
			get {
				return mLeft;
			}
			set {
				mLeft = value;
			}
		}
	}
}
