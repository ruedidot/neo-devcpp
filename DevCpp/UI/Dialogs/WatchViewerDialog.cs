using DevCpp.Debugger.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
	public partial class WatchViewerDialog : Form {
		public WatchViewerDialog() {
			InitializeComponent();
		}

		public Watch Watch {
			set {
				WatchNameTextBox.Text = value.Name;
				WatchValueTextBox.Text = value.VariableValue;
			}
		}
	}
}
