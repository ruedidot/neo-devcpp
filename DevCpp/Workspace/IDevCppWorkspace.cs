using DevCpp.UI.Views;
using DevCpp.Workspace.Workspaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Workspace {

    internal interface IDevCppWorkspace {

        DevCppView[] Views { 
            get; 
        }

        void Register(DevCppView view);

        void Register(DevCppView[] views);

        void Unregister(DevCppView view);

        void ShowView(DevCppView view);

        void ShowView(string viewName);

        void HideView(DevCppView view);

        void HideView(string viewName);
    }
}
