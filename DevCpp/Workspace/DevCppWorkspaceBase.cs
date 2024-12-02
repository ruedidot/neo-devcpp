using DevCpp.UI.Views;
using DevCpp.Workspace.Workspaces;
using Krypton.Docking;
using Krypton.Navigator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Workspace {
    internal class DevCppWorkspaceBase : IDevCppWorkspace {

        private KryptonDockingManager mDockingManager;

        public string Name {
            get { 
                return mWorkpaceName; 
            }
        }
        private string mWorkpaceName;

        public DevCppWorkspaceBase(string mWorkpaceName, KryptonDockingManager mDockingManager) {
            this.mWorkpaceName = mWorkpaceName;
            this.mDockingManager = mDockingManager;
        }

        public DevCppView[] Views {
            get { 
                return mDevCppViews.ToArray(); 
            }
        }
        private List<DevCppView> mDevCppViews = new List<DevCppView>();

        public void HideView(DevCppView view) {
            if (view == null) {
                return;
            }
            KryptonPage page = mDockingManager.PageForUniqueName(view.View.ViewName);
            if (page != null) {
                mDockingManager.HidePage(page);
                view.Visible = false;
            }
        }

        public void Register(DevCppView view) {
            mDevCppViews.Add(view);
        }

        public void Register(DevCppView[] views) {
            mDevCppViews.AddRange(views);
        }

        public void ShowView(DevCppView view) {
            if (view == null) {
                return;
            }
            KryptonPage page = mDockingManager.PageForUniqueName(view.View.ViewName);
            if (page != null) {
                mDockingManager.ShowPage(page);
                view.Visible = true;
            }
        }

        public void ShowView(string viewName) {
            DevCppView view = mDevCppViews.Find(v => v.View.ViewName == viewName);
            if (view != null) {
                ShowView(view);
            }
        }

        public void HideView(string viewName) {
            DevCppView view = mDevCppViews.Find(v => v.View.ViewName == viewName);
            if (view != null) {
                HideView(view);
            }
        }

        public void Unregister(DevCppView view) {
            throw new NotImplementedException();
        }
    }
}
