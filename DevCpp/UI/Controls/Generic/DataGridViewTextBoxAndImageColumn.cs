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

    //
    // Reference: https://stackoverflow.com/questions/26379696/c-sharp-datagridview-display-image-and-text-in-same-cell
    //
    public partial class DataGridViewTextBoxAndImageColumn : DataGridViewTextBoxColumn {
		private Image imageValue;
		private Size imageSize;

		public DataGridViewTextBoxAndImageColumn() {
			InitializeComponent();
            this.CellTemplate = new DataGridViewTextBoxAndImageCell();
		}

		public override object Clone() {
            DataGridViewTextBoxAndImageColumn c = base.Clone() as DataGridViewTextBoxAndImageColumn;
			c.imageValue = this.imageValue;
			c.imageSize = this.imageSize;
			return c;
		}
        public Image Image {
            get {
                return this.imageValue;
            }
            set {
                if (this.Image != value) {
                    this.imageValue = value;
                    this.imageSize = value.Size;

                    if (this.InheritedStyle != null) {
                        Padding inheritedPadding = this.InheritedStyle.Padding;
                        this.DefaultCellStyle.Padding = new Padding(imageSize.Width,
                     inheritedPadding.Top, inheritedPadding.Right,
                     inheritedPadding.Bottom);
                    }
                }
            }
        }

        private DataGridViewTextBoxAndImageCell TextAndImageCellTemplate {
            get {
                return this.CellTemplate as DataGridViewTextBoxAndImageCell;
            }
        }
        internal Size ImageSize {
            get {
                return imageSize;
            }
        }
    }


}
