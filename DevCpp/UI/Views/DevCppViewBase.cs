using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DevCpp.UI.Views {
    public class DevCppViewBase : UserControl, IDevCppView {

        public string ViewName { 
            get { 
                return mViewName; 
            } 
        }
        private string mViewName = string.Empty;

        private DevCppViewBase() { 
            // empty constructor
        }

        protected DevCppViewBase(string viewName) : base() {
            mViewName = viewName;
        }

        public virtual void Clear() {
        }

        public virtual void OnActivate() {
        }

        public virtual void OnDeactivate() {
        }
    }
}
