using BrightIdeasSoftware;
using DevCpp.Debugger.Impl;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using static DevCpp.UI.Dialogs.QuickWatchDialog;

namespace DevCpp.UI.Controls.Generic {
    public class ObjectTreeListViewTextAndButtonRenderer : ColumnButtonRenderer {

        private bool mIsString = false;
        private const string mButtonText = "View";

        private Rectangle CalculateButtonBounds(Graphics g, Rectangle r) {
            Size textSize = this.CalculateTextSize(g, mButtonText, r.Width);
            textSize.Width += 10;

            r.X = r.X + (r.Width - textSize.Width);
            r.Width = textSize.Width;

            return r;
        }

        protected override Size CalculateContentSize(Graphics g, Rectangle r) {
            return r.Size;
        }

        protected override void DrawImageAndText(Graphics g, Rectangle r) {
            TextFormatFlags textFormatFlags = TextFormatFlags.Left |
                                  TextFormatFlags.VerticalCenter |
                                  TextFormatFlags.EndEllipsis |
                                  TextFormatFlags.NoPadding |
                                  TextFormatFlags.SingleLine |
                                  TextFormatFlags.PreserveGraphicsTranslateTransform;

            string text = GetText();
            Font font = Font;
            Color foregroundColor = IsItemSelected ? GetSelectedForegroundColor() : GetForegroundColor();

            TextRenderer.DrawText(g, text, font, r, foregroundColor, textFormatFlags);

            if (!mIsString) {
                return;
            }

            textFormatFlags = TextFormatFlags.HorizontalCenter |
                                  TextFormatFlags.VerticalCenter |
                                  TextFormatFlags.EndEllipsis |
                                  TextFormatFlags.NoPadding |
                                  TextFormatFlags.SingleLine |
                                  TextFormatFlags.PreserveGraphicsTranslateTransform;

            Rectangle buttonBounds = CalculateButtonBounds(g, r);
            ButtonRenderer.DrawButton(g, buttonBounds, "View", font, textFormatFlags, false, CalculatePushButtonState());
        }

        protected override void StandardHitTest(Graphics g, OlvListViewHitTestInfo hti, Rectangle bounds, int x, int y) {
            Rectangle buttonBounds = CalculateButtonBounds(g, bounds);
            Rectangle r = ApplyCellPadding(buttonBounds);
            if (r.Contains(x, y))
                hti.HitTestLocation = HitTestLocation.Button;
        }

        protected new PushButtonState CalculatePushButtonState() {
            if (!this.ListItem.Enabled && !this.Column.EnableButtonWhenItemIsDisabled)
                return PushButtonState.Disabled;

            if (this.IsButtonHot)
                return ObjectListView.IsLeftMouseDown ? PushButtonState.Pressed : PushButtonState.Hot;

            return PushButtonState.Normal;
        }

        protected new bool IsButtonHot {
            get {
                return this.IsCellHot && this.ListView.HotCellHitLocation == HitTestLocation.Button;
            }
        }

        public override bool RenderItem(DrawListViewItemEventArgs e, Graphics g, Rectangle itemBounds, object model) {
            return base.RenderItem(e, g, itemBounds, model);
        }

        public override bool RenderSubItem(DrawListViewSubItemEventArgs e, Graphics g, Rectangle cellBounds, object model) {
            if (((WatchModel)model).Type != null && (((WatchModel)model).Type.StartsWith("char [") || ((WatchModel)model).Type.Equals("string"))) {
                mIsString = true;
            }
            else {
                mIsString = false;
            }
            return base.RenderSubItem(e, g, cellBounds, model);
        }
    }
}
