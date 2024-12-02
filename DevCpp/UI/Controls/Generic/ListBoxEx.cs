using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DevCpp.UI.Controls.Generic
{
    //
    // flickerfree listbox based on http://yacsharpblog.blogspot.com.br/2008/07/listbox-flicker.html
    //
    public partial class ListBoxEx : ListBox
    {
        public ListBoxEx()
        {
            InitializeComponent();
            this.SetStyle(
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint,
                true);
            this.DrawMode = DrawMode.OwnerDrawFixed;
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (this.Items.Count > 0)
            {
                string text;
                e.DrawBackground();

                if (this.DataSource != null && this.DataManager != null)
                {
                    System.Collections.IList list = this.DataManager.List;

                    PropertyDescriptorCollection propList = this.DataManager.GetItemProperties();
                    PropertyDescriptor prop = propList.Find(this.DisplayMember, false);

                    try
                    {
                        text = prop.GetValue(this.DataManager.List[e.Index]).ToString();
                        e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                        e.Graphics.DrawString(text, e.Font, new SolidBrush(e.ForeColor), new PointF(e.Bounds.X, e.Bounds.Y), new StringFormat(StringFormatFlags.NoClip));
                    }
                    catch (ArgumentOutOfRangeException aoobe)
                    {
                        // just skip
                    }
                }
                else
                {
                    text = this.Items[e.Index].ToString();
                    e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                    e.Graphics.DrawString(text, e.Font, new SolidBrush(e.ForeColor), new PointF(e.Bounds.X, e.Bounds.Y),
                                            new StringFormat(StringFormatFlags.NoClip));
                }
            }
            base.OnDrawItem(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Region iRegion = new Region(e.ClipRectangle);
            e.Graphics.FillRegion(new SolidBrush(this.BackColor), iRegion);

            SizeF extent = e.Graphics.MeasureString("String", this.Font);
            this.ItemHeight = (int)extent.Height;

            if (this.Items.Count > 0)
            {
                for (int i = 0; i < this.Items.Count; ++i)
                {
                    System.Drawing.Rectangle irect = this.GetItemRectangle(i);
                    if (e.ClipRectangle.IntersectsWith(irect))
                    {
                        if ((this.SelectionMode == SelectionMode.One && this.SelectedIndex == i)
                        || (this.SelectionMode == SelectionMode.MultiSimple && this.SelectedIndices.Contains(i))
                        || (this.SelectionMode == SelectionMode.MultiExtended && this.SelectedIndices.Contains(i)))
                        {
                            OnDrawItem(new DrawItemEventArgs(e.Graphics, this.Font,
                                irect, i,
                                DrawItemState.Selected, this.ForeColor,
                                this.BackColor));
                        }
                        else
                        {
                            OnDrawItem(new DrawItemEventArgs(e.Graphics, this.Font,
                                irect, i,
                                DrawItemState.Default, this.ForeColor,
                                this.BackColor));
                        }
                        iRegion.Complement(irect);
                    }
                }
            }
            base.OnPaint(e);
        }
    }
}
