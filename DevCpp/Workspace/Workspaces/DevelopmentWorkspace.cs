using Krypton.Docking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Workspace.Workspaces {

    internal class DevelopmentWorkspace : DevCppWorkspaceBase {

        public DevelopmentWorkspace(string mWorkpaceName, KryptonDockingManager kryptonDockingManager) : base(mWorkpaceName, kryptonDockingManager) {
        }
    }
}
