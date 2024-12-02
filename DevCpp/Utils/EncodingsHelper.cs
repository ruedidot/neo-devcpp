using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Utils {
	internal class EncodingsHelper {
		static Dictionary<string, int[]> mCodePages = new Dictionary<string, int[]>() {
			{
				"_", //no group (main group)
				new int[] {
					20127,  // US-ASCII (7-bit)
					65001,	// UTF-8
					1200,	// UTF-16 LE
					1201,	// UTF-16 BE
				}
			},
			{
				"DOS",
				new int[] {
					437		// OEM 437 (DOC)
				}
			},
			{ 
				"Arabic", 
				new int[] { 
					28596,	// ISO 8859-6 Arabic
					1256	// ANSI Arabic (Windows)
				} 
			},
			{
				"Cyrillic",
				new int[] {
					28595,	// ISO 8859-5
					855,	// OEM 855 (primarily Russian)
					866,	// OEM 866 (DOS)
					1251,	// ANSI Cyrillic (Windows)
				}
			},
			{
				"Nordic",
				new int[] {
					865		// OEM Nordic (DOC)
				}
			},
			{
				"Western European",
				new int[] {
					1252,		// ANSI Latin 1; Western European (Windows)
				}
			},
			{
				"Chinese",
				new int[] {
					936,
					950,
					51936,
					50227,
					54936,
				}
			},
			{
				"Korean",
				new int[] {
					949,
					51949,
				}
			},
			{
				"Japanese",
				new int[] {
					50220,
					50221,
					50222,
					51932
				}
			}
		};

		private static List<EncodingInfo> mEncodings;

		static EncodingsHelper() {
			mEncodings = new List<EncodingInfo>();

			// check whether the defined code pages are available
			foreach (string entry in mCodePages.Keys) {
				foreach (int code in mCodePages[entry]) {
					Encoding encoding = Encoding.GetEncoding(code);
					if (encoding != null) {
						mEncodings.Add(new EncodingInfo() {
							Group = entry,
							CodePage = code,
							HeaderName = encoding.HeaderName,
							BodyName = encoding.BodyName,
							EncodingName = encoding.EncodingName,
						});
					}
				}
			}
		}

		internal static EncodingInfo GetEncoding(string encodingName) {
			return mEncodings.FirstOrDefault(e => e.HeaderName == encodingName);
		}

		internal static EncodingInfo[] GetEncodings() {
			return mEncodings.ToArray();
		}

		internal static EncodingInfo[] GetDefaultEncodings() {
			List<EncodingInfo> defaultEncodings = mEncodings.Where(e => e.Group.Equals("_")).ToList();
			return defaultEncodings.ToArray();
		}
	}
}
