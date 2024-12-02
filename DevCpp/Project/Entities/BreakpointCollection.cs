using DevCpp.Editor;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace DevCpp.Project.Entities {
    internal class BreakpointCollection : ObservableCollection<Breakpoint> {

        public new void Add(Breakpoint breakpoint) {
            breakpoint.PropertyChanged += delegate(object sender, PropertyChangedEventArgs e) {

                var args = e as ExtendedPropertyChangedEventArgs;
                if (args.PropertyName == nameof(Breakpoint.Line)) {

                    var oldItem = args.OldValue;
                    var newItem = args.NewValue;

                    // the breakpoint state has changed (invalid, created, moved)
                    OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, newItem, oldItem));
                }
            };
            Items.Add(breakpoint);
            OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, breakpoint));
        }

        public void Reset() {
            foreach (Breakpoint breakpoint in Items) {
                breakpoint.State = Breakpoint.BreakpointStateEnum.NotInitialized;
                // make them all enabled again (this will be changed in the future)
                breakpoint.Enabled = true;
            }
            OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
        }

        public bool Contains(int line) {
            foreach (Breakpoint breakpoint in Items) {
                if (breakpoint.Line == line) {
                    return true;
                }
            }
            return false;
        }

        public Breakpoint Get(int line) {
            foreach (Breakpoint breakpoint in Items) {
                if (breakpoint.Line == line) {
                    return breakpoint;
                }
            }
            return null;
        }

        public bool Remove(int line) {
            foreach (Breakpoint breakpoint in Items) {
                if (breakpoint.Line == line) {
                    Remove(breakpoint);
                    return true;
                }
            }
            return false;
        }
    }
}