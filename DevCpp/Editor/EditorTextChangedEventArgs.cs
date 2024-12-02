using DevCpp.Project.Entities;
using System;

namespace DevCpp.Editor {
    public class EditorTextNotificationEventArgs : EventArgs {
        private EnumEditorEvent mEvent;
        private Unit mUnit;
        private int mIndex;

        public enum EnumEditorEvent {
            Insert,
            Overtype,
            Saved,
            Modified,
            Restored,
            Focused
        }

        public EditorTextNotificationEventArgs(EnumEditorEvent eEvent, Unit unit, int index) {
            mEvent = eEvent;
            mUnit = unit;
            mIndex = index;
        }

        public Unit Unit {
            get {
                return mUnit;
            }
        }

        public int TabIndex {
            get {
                return mIndex;
            }
        }

        public EnumEditorEvent Event {
            get {
                return mEvent;
            }
            set {
                mEvent = value;
            }
        }
    }
}
