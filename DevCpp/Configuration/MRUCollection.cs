using System;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;

namespace DevCpp.Configuration {
    [CollectionDataContract(Namespace = "", ItemName = "Entry")]
    [Serializable()]
    public class MRUCollection : Collection<string> {
        private int mLimit = 10;

        public void SetLimit(int limit) {
            mLimit = limit;
        }

        public void AddFirst(string filename) {
            int index = this.IndexOf(filename);
            if (index != -1) {
                this.RemoveAt(index);
            }
            this.Insert(0, filename);
            Trim();
        }

        public new void Add(string filename) {
            int index = this.IndexOf(filename);
            if (index != -1) {
                return;
            }
            Items.Add(filename);
            Trim();
        }

        private void Trim() {
            while (this.Count > mLimit) {
                this.RemoveAt(this.Count - 1);
            }
        }
    }
}
