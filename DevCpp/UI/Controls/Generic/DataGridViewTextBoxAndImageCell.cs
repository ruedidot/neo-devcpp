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
	public partial class DataGridViewTextBoxAndImageCell : DataGridViewTextBoxCell {
        private Image imageValue;
        private Size imageSize;

        public DataGridViewTextBoxAndImageCell() {
			InitializeComponent();
		}

        public override object Clone() {
            DataGridViewTextBoxAndImageCell c = base.Clone() as DataGridViewTextBoxAndImageCell;
            c.imageValue = this.imageValue;
            c.imageSize = this.imageSize;
            return c;
        }

        public Image Image {
            get {
                if (this.OwningColumn == null ||
            this.OwningTextAndImageColumn == null) {

                    return imageValue;
                }
                else if (this.imageValue != null) {
                    return this.imageValue;
                }
                else {
                    return this.OwningTextAndImageColumn.Image;
                }
            }
            set {
                if (this.imageValue != value) {
                    this.imageValue = value;
                    this.imageSize = value.Size;

                    Padding inheritedPadding = this.InheritedStyle.Padding;
                    this.Style.Padding = new Padding(imageSize.Width,
                    inheritedPadding.Top, inheritedPadding.Right,
                    inheritedPadding.Bottom);
                }
            }
        }
        protected override void Paint(Graphics graphics, Rectangle clipBounds,
Rectangle cellBounds, int rowIndex, DataGridViewElementStates cellState,
object value, object formattedValue, string errorText,
DataGridViewCellStyle cellStyle,
DataGridViewAdvancedBorderStyle advancedBorderStyle,
DataGridViewPaintParts paintParts) {
            // Paint the base content
            base.Paint(graphics, clipBounds, cellBounds, rowIndex, cellState,
               value, formattedValue, errorText, cellStyle,
               advancedBorderStyle, paintParts);

            if (this.Image != null) {
                // Draw the image clipped to the cell.
                System.Drawing.Drawing2D.GraphicsContainer container =
                graphics.BeginContainer();

                graphics.SetClip(cellBounds);

                //change the alligment
                Rectangle rec = cellBounds;
                rec.Width = cellBounds.Width;
                rec.Height = cellBounds.Height;
                rec.X = cellBounds.X; //altern. can center on half bounds
                rec.Y = cellBounds.Y + (cellBounds.Height / 2) - (this.Image.Height / 2);

                graphics.DrawImageUnscaled(this.Image, rec);

                graphics.EndContainer(container);
            }
        }

        private DataGridViewTextBoxAndImageColumn OwningTextAndImageColumn {
            get {
                return this.OwningColumn as DataGridViewTextBoxAndImageColumn;
            }
        }

    }
}
