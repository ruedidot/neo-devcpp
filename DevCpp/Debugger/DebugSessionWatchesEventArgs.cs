using DevCpp.Debugger.Entities;
using System;
using System.Collections.Generic;

namespace DevCpp.Debugger {
	public class DebugSessionWatchesEventArgs : EventArgs {

		public enum ActionEnum {
			Added,
			Removed,
			Modified,
            Reset
        }

		private ActionEnum mAction;
		private Watch mWatch;
		private Variable mVariable;

        public DebugSessionWatchesEventArgs(ActionEnum action) {
            if (action != ActionEnum.Reset) {
                throw new ArgumentException("Action must be ActionEnum.Reset");
            }

            mAction = action;
            mWatch = null;
            mVariable = null;
        }

        public DebugSessionWatchesEventArgs(ActionEnum action, Watch watch) {
			mAction = action;
			mWatch = watch;
			mVariable = null;
		}

        public DebugSessionWatchesEventArgs(ActionEnum action, Watch watch, Variable variable) {
			if (action != ActionEnum.Modified) {
                throw new ArgumentException("Action must be ActionEnum.Modified");
            }
            mAction = action;
            mWatch = watch;
            mVariable = variable;
        }

        public ActionEnum Action {
			get {
				return mAction;
			}
		}

		public Watch Watch {
			get {
				return mWatch;
			}
		}

		internal Variable Variable {
            get {
                return mVariable;
            }
        }
	}
}