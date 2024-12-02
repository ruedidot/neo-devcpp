using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DevCpp.UI.Controls.Generic {
	public partial class DataGridViewTextAndButtonColumn : DataGridViewColumn {

		private EventHandler<DataGridViewCellMouseEventArgs> buttonClickHandler;

        public string LabelText {
            get; set;
        }
        public string ButtonText {
            get; set;
        }

        public DataGridViewTextAndButtonColumn() : base(new DataGridViewTextAndButtonCell()) {
		}

        public override object Clone() {
            var c = (DataGridViewTextAndButtonColumn)base.Clone();
            c.LabelText = this.LabelText;
            c.ButtonText = this.ButtonText;
            return c;
        }

        public EventHandler<DataGridViewCellMouseEventArgs> ButtonClickHandler {
            get {
                return buttonClickHandler;
            }
            set {
                DataGridViewTextAndButtonCell cell = CellTemplate as DataGridViewTextAndButtonCell;
                if (cell != null) {
                    if (value != null)
                        cell.ButtonClickHandler += value;
                    else if (buttonClickHandler != null)
                        cell.ButtonClickHandler -= buttonClickHandler;
                }
                buttonClickHandler = value;
            }
        }
    }
}
