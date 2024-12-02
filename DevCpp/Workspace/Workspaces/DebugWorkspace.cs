using DevCpp.UI.Views;
using Krypton.Docking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Workspace.Workspaces {
    internal class DebugWorkspace : DevCppWorkspaceBase {

        public DebugWorkspace(string mWorkpaceName, KryptonDockingManager kryptonDockingManager) : base(mWorkpaceName, kryptonDockingManager) {
        }
    }
}
