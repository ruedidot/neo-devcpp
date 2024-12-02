using DevCpp.Project.Entities;
using System;

namespace DevCpp.UI.Views.Left {
    public class TreeNodeMoveEventArgs : EventArgs {
        public TreeNodeMoveEventArgs(Unit unit, Folder targetFolder) {
            Unit = unit;
            TargetFolder = targetFolder;
        }
        
        public Unit Unit {
            get;
        }

        public Folder TargetFolder {
            get;
        }
    }
}