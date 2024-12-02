using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Project.Entities {
    public class ExtendedNotifyCollectionChangedEventArgs : EventArgs {

        private ExtendedNotifyCollectionChangedActionEnum mAction;

        private IList mNewItems;

        private IList mOldItems;

        private int _newStartingIndex = -1;

        private int _oldStartingIndex = -1;

        public ExtendedNotifyCollectionChangedActionEnum Action {
            get {
                return mAction;
            }
        }

        public IList NewItems {
            get {
                return mNewItems;
            }
        }

        public IList OldItems {
            get {
                return mOldItems;
            }
        }

        public ExtendedNotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action) {
        }

        public ExtendedNotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, object changedItem) {
        }
    }
}
