using DevCpp.Editor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Project.User {

	[DataContract(Namespace = "")]
	[KnownType(typeof(BookmarksDictionary))]
	[KnownType(typeof(BreakpointsDictionary))]
    [KnownType(typeof(WatchesCollection))]
	[Serializable()]
	public class UserOptions {
		private BookmarksDictionary mBookmarks = new BookmarksDictionary();
		private BreakpointsDictionary mBreakpoints = new BreakpointsDictionary();
		private WatchesCollection mWatches = new WatchesCollection();


		[DataMember()]
		public BookmarksDictionary Bookmarks {
			get {
				return mBookmarks;
			}
			set {
				mBookmarks = value;
			}
		}

		[DataMember()]
		public BreakpointsDictionary Breakpoints {
			get {
				return mBreakpoints;
			}
			set {
				mBreakpoints = value;
			}
		}

        [DataMember()]
        internal WatchesCollection Watches {
            get {
                return mWatches;
            }
			set {
                mWatches = value;
            }
        }

		[OnDeserializing()]
		private void OnDeserializing(StreamingContext context) {
			if (mBookmarks == null) {
				mBookmarks = new BookmarksDictionary();
			}
			if (mBreakpoints == null) {
				mBreakpoints = new BreakpointsDictionary();
			}
			if (mWatches == null) {
                mWatches = new WatchesCollection();
            }
		}

		[OnDeserialized()]
		private void OnDeserialized(StreamingContext context) {
			if (mBookmarks == null) {
				mBookmarks = new BookmarksDictionary();
			}
			if (mBreakpoints == null) {
				mBreakpoints = new BreakpointsDictionary();
			}
            if (mWatches == null) {
                mWatches = new WatchesCollection();
            }
		}
	}
}
