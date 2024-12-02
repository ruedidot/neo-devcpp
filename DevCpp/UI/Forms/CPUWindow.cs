using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevCpp.Debugger.Impl;

namespace DevCpp.UI.Forms
{
    public partial class CPUWindow : Form
    {
		private Debugger.Impl.Debugger _debugger;

        public CPUWindow()
        {
            InitializeComponent();
        }

		public Debugger.Impl.Debugger Debugger
		{
			set { _debugger = value; }
		}

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
