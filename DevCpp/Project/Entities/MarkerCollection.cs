using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace DevCpp.Project.Entities {
    internal class MarkerCollection : ObservableCollection<UnitMarker> {

		internal void Clear(MarkerTypeEnum type) {
            List<UnitMarker> toRemove = new List<UnitMarker>();

			foreach (UnitMarker marker in Items) {
				if (marker.MarkerType == type) {
                    toRemove.Add(marker);
				}
			}

            foreach (UnitMarker marker in toRemove) {
                Remove(marker);
            }

            toRemove.Clear();
        }

        internal bool Remove(int line, MarkerTypeEnum type) {
            foreach (UnitMarker marker in Items) {
                if (marker.Position.Line == line && marker.MarkerType == type) {
                    Remove(marker);
                    return true;
                }
            }
            return false;
        }

        internal bool Contains(int line, MarkerTypeEnum type) {
            foreach (UnitMarker marker in Items) {
                if (marker.Position.Line == line && marker.MarkerType == type) {
                    return true;
                }
            }
            return false;
        }

        internal UnitMarker Get(int line, MarkerTypeEnum type) {
            foreach (UnitMarker marker in Items) {
                if (marker.Position.Line == line && marker.MarkerType == type) {
                    return marker;
                }
            }
            return null;
        }

        internal UnitMarker Get(int line) {
            foreach (UnitMarker marker in Items) {
                if (marker.Position.Line == line) {
                    return marker;
                }
            }
            return null;
        }
    }
}