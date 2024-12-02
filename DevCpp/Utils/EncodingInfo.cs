using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Utils {
	public class EncodingInfo {
		public string Group {
			get; set;
		}

		public string EncodingName {
			get; set;
		}

		public int CodePage {
			get; set;
		}

		public string HeaderName {
			get; set;
		}

		public string CapitalizedHeaderName {
			get {
				if (HeaderName.StartsWith("windows")) {
					return Utils.StringExtensions.Capitalize(HeaderName);
				}
				return HeaderName.ToUpper();
			}
		}

		public string BodyName {
			get; set;
		}

		public string EncodingDisplay {
			get {
				if (Group.Equals("_")) {
					return string.Format("{0} - {1}", FormatEncodingName(HeaderName), EncodingName);
				}
				else {
					return string.Format("{0} - {1} {2}", Group, FormatEncodingName(HeaderName), EncodingName);
				}
			}
		}

		private static string FormatEncodingName(string encodingName) {
			if (encodingName.StartsWith("windows")) {
				return Utils.StringExtensions.Capitalize(encodingName);
			}
			return encodingName.ToUpper();
		}
	}
}
