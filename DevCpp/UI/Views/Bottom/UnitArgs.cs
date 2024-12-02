using DevCpp.Project.Entities;
using System;

namespace DevCpp.UI.Views.Bottom {
    public class UnitArgs : EventArgs {

        public UnitArgs(string filename, int line, int column, int position, MarkerTypeEnum marker) {
            Filename = filename;
            Line = line;
            Column = column;
            Position = position;
            Marker = marker;
        }

        public string Filename {
            get;
        }

        public int Line {
            get;
        }

        public int Column {
            get;
        }

        public int Position {
            get;
		}

        public MarkerTypeEnum Marker {
            get;
        }
    }
}
