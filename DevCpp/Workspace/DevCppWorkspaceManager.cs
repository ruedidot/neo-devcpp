using DevCpp.UI.Views.Left;
using DevCpp.UI.Views;
using Krypton.Docking;
using Krypton.Navigator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevCpp.Workspace.Workspaces;

namespace DevCpp.Workspace {
    internal class DevCppWorkspaceManager {

        private KryptonDockingManager mDockingManager;
        private readonly List<DevCppWorkspaceBase> mWorkspaces = new List<DevCppWorkspaceBase>(); // IDevCppWorkspace

        public DevCppWorkspaceBase GetCurrentWorkspace() { 
            return mCurrentWorkspace; 
        }
        private DevCppWorkspaceBase mCurrentWorkspace;

        public DevCppWorkspaceManager(KryptonDockingManager dockingManager) {
            mDockingManager = dockingManager;
        }

        public void Register(DevCppWorkspaceBase workspace) {
            mWorkspaces.Add(workspace);
        }

        public void Unregister(DevCppWorkspaceBase workspace) {
            mWorkspaces.Remove(workspace);
        }

        public void Init(DevCppWorkspaceBase workspace) {

            if (mCurrentWorkspace != null) {
                throw new ArgumentException("Workspace already initialized");
            }

            if (workspace == null || mWorkspaces.Count == 0) {
                throw new ArgumentException("Workspace not found");
            }

            DevCppWorkspaceBase workspaceRef = mWorkspaces.Find(ws => ws.Name == workspace.Name);
            if (workspaceRef != null) {

                List<KryptonPage> leftPages = new List<KryptonPage>();
                List<KryptonPage> bottomPages = new List<KryptonPage>();

                foreach (DevCppView view in workspaceRef.Views) {

                    if (view.Position == DevCppView.DevCppViewPositionEnum.Left) {
                        leftPages.Add(NewWorkspacePage(view.View));
                    }
                    else if (view.Position == DevCppView.DevCppViewPositionEnum.Bottom) {
                        bottomPages.Add(NewWorkspacePage(view.View));
                    }
                }

                mDockingManager.AddDockspace("Control", DockingEdge.Left, leftPages.ToArray());
                mDockingManager.AddDockspace("Control", DockingEdge.Bottom, bottomPages.ToArray());

                // only show views that are visible
                foreach (DevCppView view in workspaceRef.Views) {
                    if (view.Visible == false) {
                        mDockingManager.HidePage(view.View.ViewName);
                    }
                }
            }
            else {
                throw new ArgumentException("Workspace not found");
            }
            mCurrentWorkspace = workspace;
        }

        private KryptonPage NewWorkspacePage(DevCppViewBase view, bool visible = true) {
            KryptonPage page = new KryptonPage();
            page.Text = view.ViewName; // title;
            page.UniqueName = view.ViewName; //title;
            page.TextTitle = view.ViewName; //title;
            page.KryptonContextMenu = null;
            page.ContextMenu = null;
            page.ClearFlags(KryptonPageFlags.DockingAllowFloating | KryptonPageFlags.DockingAllowDropDown
                | KryptonPageFlags.DockingAllowWorkspace);
            page.Controls.Add(view);
            page.LastVisibleSet = visible;

            return page;
        }

        internal void Activate(string workspaceName, bool reset = false) {
            if (string.IsNullOrEmpty(workspaceName) || mWorkspaces.Count == 0) {
                throw new ArgumentException("Workspace not found");
            }

            DevCppWorkspaceBase workspaceRef = mWorkspaces.Find(ws => ws.Name == workspaceName);
            if (workspaceRef != null) {

                // hide views that are not enabled for this workspace, keep others as they are
                foreach (DevCppView view in workspaceRef.Views) {
                    if (view.Enabled == false) {
                        mDockingManager.HidePage(view.View.ViewName);

                        // for the ones we are going to hide, let's call Deactivate() on them
                        view.View.OnDeactivate();
                        continue;
                    }
                    else if (view.Visible == true) {
                        mDockingManager.ShowPage(view.View.ViewName);
                    }

                    // for the ones we are enabled (hidden or not) and we are going to call Activate() on them
                    view.View.OnActivate();
                }
            }
            else {
                throw new ArgumentException("Workspace not found");
            }
            mCurrentWorkspace = workspaceRef;
        }

        internal void SelectView(string viewName) {
            KryptonPage page = mDockingManager.PageForUniqueName(viewName);

            if (page == null) {
                return;
            }
            KryptonDockingEdgeAutoHidden dockingAutoHidden = mDockingManager.FindDockingEdgeAutoHidden(viewName);

            KryptonPageCollection pages = new KryptonPageCollection();
            dockingAutoHidden.DockingManager.PropogatePageList(DockingPropogatePageList.AutoHidden, pages);

            if (mDockingManager.IsPageShowing(page) && !pages.Contains(page)) {
                mDockingManager.DockingCellForPage(page.UniqueName).SelectedPage = page;
            }
            else {
                if (mDockingManager.IsPageShowing(page) && pages.Contains(page)) {
                    if (page is KryptonAutoHiddenProxyPage) {
                        dockingAutoHidden.SlidePageOut(pages[page.UniqueName], true);
                    }
                    else {
                        mDockingManager.SwitchDockedCellToAutoHiddenGroupRequest(page.UniqueName);
                        // reload pages
                        pages.Clear();
                        dockingAutoHidden.DockingManager.PropogatePageList(DockingPropogatePageList.AutoHidden, pages);
                        dockingAutoHidden.SlidePageOut(pages[page.UniqueName], true);
                    }
                }
                else {
                    mDockingManager.ShowPage(page);
                    mDockingManager.SwitchAutoHiddenGroupToDockedCellRequest(page.UniqueName);
                }
            }

            // update view in case of page showing
            DevCppView view = mCurrentWorkspace.Views.FirstOrDefault(v => v.View.ViewName == viewName);
            if (view != null) {
                view.Visible = true;
            }
            SelectPageByUniqueName(page.UniqueName);
        }

        private void SelectPageByUniqueName(string uniqueName) {
            KryptonPage page = mDockingManager.PageForUniqueName(uniqueName);
            if (page == null) {
                return;
            }
            foreach (var workspaceCell in mDockingManager.Cells) {
                foreach (var workspacePage in workspaceCell.Pages) {
                    if (page.UniqueName.Equals(workspacePage.UniqueName)) {
                        workspaceCell.SelectedPage = page;
                        workspaceCell.Focus();
                        workspacePage.Select();
                        return;
                    }
                }
            }
        }

        public bool IsViewVisible(string viewName) {
            KryptonPage page = mDockingManager.PageForUniqueName(viewName);
            if (page == null) {
                return false;
            }
            return mDockingManager.IsPageShowing(page);
        }
    }
}
