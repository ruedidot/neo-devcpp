using System;
using System.Collections;
using System.Collections.Specialized;

namespace DevCpp.UI.Views {
    class ViewControlCollection : ICollection, INotifyCollectionChanged {
        private ArrayList _collection;
        public event NotifyCollectionChangedEventHandler CollectionChanged;

        public ViewControlCollection() {
            _collection = new ArrayList();
        }

        public ViewControl this[int index] {
            get {
                return (ViewControl)_collection[index];
            }
            set {
                _collection[index] = value;
                OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, value));
            }
        }

        public void Add(ViewControl vc) {
            _collection.Add(vc);
            OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, vc));
        }

        public int Count {
            get {
                return _collection.Count;
            }
        }

        public void Clear() {
            _collection.Clear();
        }

        public void CopyTo(Array array, int index) {
            throw new NotImplementedException();
        }

        public bool IsSynchronized {
            get {
                throw new NotImplementedException();
            }
        }

        public object SyncRoot {
            get {
                throw new NotImplementedException();
            }
        }

        public IEnumerator GetEnumerator() {
            throw new NotImplementedException();
        }

        protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs e) {
            if (CollectionChanged != null) {
                CollectionChanged(this, e);
            }
        }
    }
}
