using System;
using System.Collections.ObjectModel;

namespace DevCpp.Models.Entities {
    public class TipCollection : Collection<Tip> {
        private Random rand = new Random((int)DateTime.Now.ToFileTimeUtc());

        public Tip GetRandomTip() {
            int index = rand.Next(this.Count);
            return this[index];
        }
    }
}
