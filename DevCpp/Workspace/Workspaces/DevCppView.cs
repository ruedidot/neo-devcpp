using DevCpp.UI.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Workspace.Workspaces {

    internal class DevCppView {

        internal enum DevCppViewPositionEnum {
            Left,
            Right,
            Bottom,
            Top
        }

        public DevCppViewPositionEnum Position {
            get { 
                return mDevCppViewPosition; 
            }
        }
        private DevCppViewPositionEnum mDevCppViewPosition;

        public DevCppViewBase View {
            get { 
                return mDevCppView; 
            }
        }
        private DevCppViewBase mDevCppView;

        public bool Visible {
            get {
                return mVisible;
            }
            set {
                mVisible = value;
            }
        }
        private bool mVisible;

        public bool Enabled {
            get {
                return mEnabled;
            }
        }
        private bool mEnabled;

        public DevCppView(DevCppViewBase view, DevCppViewPositionEnum position, bool visible, bool enabled) {
            mDevCppView = view;
            mDevCppViewPosition = position;
            mVisible = visible;
            mEnabled = enabled;
        }
    }
}
