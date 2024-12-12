using DevCpp.Editor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Parser {
    public class ParseMap {
        private bool mIsDirty;
        private List<ToDoItem> mToDoItems;

        public List<ToDoItem> ToDoItems {
            get {
                return mToDoItems;
            }
            set {
                mToDoItems = value;
            }
        }
    }
}
