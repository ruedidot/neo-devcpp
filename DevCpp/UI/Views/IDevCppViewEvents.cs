using DevCpp.UI.Views.Bottom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.UI.Views {
    internal interface IDevCppViewEvents : IDevCppView {       

        event EventHandler<UnitArgs> ViewItemDoubleClick;
        event EventHandler<UnitArgs> ViewItemClick;
    }
}
