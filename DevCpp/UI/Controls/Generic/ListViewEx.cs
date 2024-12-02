using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace DevCpp.UI.Controls.Generic {
    public partial class ListViewEx : ListView {
        private int sortIndex = 0;

        public ListViewEx() {
            InitializeComponent();
            OwnerDraw = true;
            DrawColumnHeader += ExListViewDrawColumnHeader;
            DrawItem += ExListViewDrawItem;
            DrawSubItem += ExListViewDrawSubItem;
        }

        private void ExListViewDrawSubItem(object sender, DrawListViewSubItemEventArgs e) {
            e.DrawDefault = true;
        }

        private void ExListViewDrawItem(object sender, DrawListViewItemEventArgs e) {
            e.DrawDefault = true;
        }

        private void ExListViewDrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e) {
            var state = e.State == ListViewItemStates.Selected ?
                VisualStyleElement.Header.Item.Hot : VisualStyleElement.Header.Item.Normal;
            var sortOrder = Sorting == SortOrder.Ascending ?
                VisualStyleElement.Header.SortArrow.SortedUp :
                VisualStyleElement.Header.SortArrow.SortedDown;
            var itemRenderer = new VisualStyleRenderer(state);
            var sortRenderer = new VisualStyleRenderer(sortOrder);
            var r = e.Bounds;
            r.X += 3;
            r.Y += 3;
            //r.Height = r.Height + 10;
            itemRenderer.DrawBackground(e.Graphics, r);
            r.Inflate(-2, 10);
            var flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine;
            itemRenderer.DrawText(e.Graphics, r, e.Header.Text, false, flags);
            var d = SystemInformation.VerticalScrollBarWidth;
            if (e.ColumnIndex == sortIndex) //Sorted Column
                sortRenderer.DrawBackground(e.Graphics,
                    new Rectangle(r.Right - d, r.Top, d, r.Height));
        }
    }
}
