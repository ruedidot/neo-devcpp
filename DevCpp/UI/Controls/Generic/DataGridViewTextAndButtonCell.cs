using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DevCpp.UI.Controls.Generic {
	public partial class DataGridViewTextAndButtonCell : DataGridViewButtonCell {
		public DataGridViewTextAndButtonCell() {
			InitializeComponent();
		}

		private Rectangle clickRectangleValue = new Rectangle();
		private string buttonPosion = "Middle";

		public EventHandler<DataGridViewCellMouseEventArgs> ButtonClickHandler {
			get; set;
		}

		public Rectangle ClickRectangle {
			get {
				Rectangle newRect = new Rectangle();
				switch (buttonPosion) {
					case "Bottom":
						newRect = new Rectangle(clickRectangleValue.X + clickRectangleValue.Width - 20, clickRectangleValue.Y + (clickRectangleValue.Height - 20), 20, 20);
						break;
					case "Middle":
						newRect = new Rectangle(clickRectangleValue.X + clickRectangleValue.Width - 20, clickRectangleValue.Y + ((clickRectangleValue.Height - 20) / 2), 20, 20);
						break;
					case "Top":
						newRect = new Rectangle(clickRectangleValue.X + clickRectangleValue.Width - 20, clickRectangleValue.Y, 20, 20);
						break;
				}


				return newRect;
			}
		}

		public override object Clone() {
			DataGridViewTextAndButtonCell cell = base.Clone() as DataGridViewTextAndButtonCell;
			if (cell != null) {
				cell.ButtonClickHandler = ButtonClickHandler;
			}
			return cell;
		}

		protected override void Paint(Graphics graphics, Rectangle clipBounds,
		Rectangle cellBounds, int rowIndex,
		DataGridViewElementStates elementState,
		object value, object formattedValue, string errorText,
		DataGridViewCellStyle cellStyle,
		DataGridViewAdvancedBorderStyle advancedBorderStyle,
		DataGridViewPaintParts paintParts) {
			var g = this.DataGridView;
			var c = (DataGridViewTextAndButtonColumn)this.OwningColumn;
			base.Paint(graphics, clipBounds, cellBounds, rowIndex, elementState,
				value, formattedValue, errorText, cellStyle, advancedBorderStyle,
				DataGridViewPaintParts.All &
				~DataGridViewPaintParts.ContentBackground & ~DataGridViewPaintParts.ContentForeground);
			var r1 = g.GetCellDisplayRectangle(c.Index, rowIndex, false);

			TextFormatFlags horizontal = TextFormatFlags.HorizontalCenter;
			TextFormatFlags vertical = TextFormatFlags.VerticalCenter;

			switch (cellStyle.Alignment) {
				case DataGridViewContentAlignment.BottomCenter:
					horizontal = TextFormatFlags.HorizontalCenter;
					vertical = TextFormatFlags.Bottom;
					break;
				case DataGridViewContentAlignment.BottomLeft:
					horizontal = TextFormatFlags.Left;
					vertical = TextFormatFlags.Bottom;
					break;
				case DataGridViewContentAlignment.BottomRight:
					horizontal = TextFormatFlags.Right;
					vertical = TextFormatFlags.Bottom;
					break;
				case DataGridViewContentAlignment.MiddleCenter:
					horizontal = TextFormatFlags.HorizontalCenter;
					vertical = TextFormatFlags.VerticalCenter;
					break;
				case DataGridViewContentAlignment.MiddleLeft:
					horizontal = TextFormatFlags.Left;
					vertical = TextFormatFlags.VerticalCenter;
					break;
				case DataGridViewContentAlignment.MiddleRight:
					horizontal = TextFormatFlags.Right;
					vertical = TextFormatFlags.VerticalCenter;
					break;
				case DataGridViewContentAlignment.TopCenter:
					horizontal = TextFormatFlags.HorizontalCenter;
					vertical = TextFormatFlags.Top;
					break;
				case DataGridViewContentAlignment.TopLeft:
					horizontal = TextFormatFlags.Left;
					vertical = TextFormatFlags.Top;
					break;
				case DataGridViewContentAlignment.TopRight:
					horizontal = TextFormatFlags.Right;
					vertical = TextFormatFlags.Top;
					break;
			}

			if (value != null) {
				//forecolor = Color.Blue;
				TextRenderer.DrawText(graphics, value.ToString(), cellStyle.Font,
					r1, g.Rows[rowIndex].Cells[c.Index].Selected ? cellStyle.SelectionForeColor : cellStyle.ForeColor,
					horizontal | vertical | TextFormatFlags.TextBoxControl | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);

				clickRectangleValue = cellBounds;
				Rectangle newRect = new Rectangle(cellBounds.X + 1,
					cellBounds.Y + 1, cellBounds.Width - 4,
					cellBounds.Height - 4);
				DataGridViewCellStyle style = cellStyle;
				style.Alignment = DataGridViewContentAlignment.MiddleCenter;

				base.Paint(graphics, clipBounds, ClickRectangle, rowIndex, elementState,
				value, c.ButtonText, errorText, style, advancedBorderStyle,
				DataGridViewPaintParts.All);
			}
		}

		protected override Rectangle GetContentBounds(Graphics graphics,
		DataGridViewCellStyle cellStyle, int rowIndex) {

			var r = base.GetContentBounds(graphics, cellStyle, rowIndex);
			switch (cellStyle.Alignment) {
				case DataGridViewContentAlignment.BottomCenter:
					buttonPosion = "Bottom";
					break;
				case DataGridViewContentAlignment.BottomLeft:
					buttonPosion = "Bottom";
					break;
				case DataGridViewContentAlignment.BottomRight:
					buttonPosion = "Bottom";
					break;
				case DataGridViewContentAlignment.MiddleCenter:
					buttonPosion = "Middle";
					break;
				case DataGridViewContentAlignment.MiddleLeft:
					buttonPosion = "Middle";
					break;
				case DataGridViewContentAlignment.MiddleRight:
					buttonPosion = "Middle";
					break;
				case DataGridViewContentAlignment.TopCenter:
					buttonPosion = "Top";
					break;
				case DataGridViewContentAlignment.TopLeft:
					buttonPosion = "Top";
					break;
				case DataGridViewContentAlignment.TopRight:
					buttonPosion = "Top";
					break;
			}
			clickRectangleValue = r;

			return new Rectangle(ClickRectangle.X, ClickRectangle.Y, ClickRectangle.Width, ClickRectangle.Height);
		}

		protected override void OnMouseClick(DataGridViewCellMouseEventArgs e) {
			int x = e.X;
			int y = e.Y;

			Point cursorPosition = this.DataGridView.PointToClient(Cursor.Position);

			var g = this.DataGridView;
			var r1 = GetContentBounds(e.RowIndex);
			var r2 = g.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
			r1.X = r1.X + r2.X;
			r1.Y = r1.Y + r2.Y;
			if (r1.Contains(cursorPosition)) {
				if (ButtonClickHandler != null) {
					this.ButtonClickHandler.Invoke(this, e);
				}
			}
		}
	}
}
