using DevCpp.Project.Entities;
using System;

namespace DevCpp.Editor {
    public class EditorMarginClickEventArgs : EventArgs {
        private Unit mUnit;
        private int mLine;

        public EditorMarginClickEventArgs(Unit unit, int line) {
            mUnit = unit;
            mLine = line;
        }

        public Unit Unit {
            get {
                return mUnit;
            }
        }

        public int Line {
            get {
                return mLine;
            }
        }
    }
}
