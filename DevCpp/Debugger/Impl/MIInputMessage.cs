using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Debugger.Impl {
	internal class MIInputMessage : MIMessage {
		private string mOperation;
		private string[] mOptions;
		private string[] mParameters;
		private string[] mExtra;

		internal string Operation {
			get {
				return mOperation;
			}
			set {
				mOperation = value;
			}
		}

		internal string[] Options {
			get {
				return mOptions;
			}
			set {
				mOptions = value;
			}
		}

		internal string[] Parameters {
			get {
				return mParameters;
			}
			set {
				mParameters = value;
			}
		}

		internal string[] Extra {
			get {
				return mExtra;
			}
			set {
				mExtra = value;
			}
		}

		internal string GetCommand() {
			StringBuilder sb = new StringBuilder();
			IncrementToken();

			if (Token != -1) {
				sb.Append(Token);
			}
			sb.Append(mOperation);

			if (mOptions?.Length > 0) {
				sb.Append(" ").Append(string.Join(" ", mOptions));
			}
			if (mParameters?.Length > 0) {
				sb.Append(" --").Append(string.Join(" ", mParameters));
			}
			if (mExtra?.Length > 0) {
				sb.Append(" ").Append(string.Join(" ", mExtra));
			}
			return sb.ToString();
		}

		internal string ToPrettyString() {
			return null;
		}
	}
}
