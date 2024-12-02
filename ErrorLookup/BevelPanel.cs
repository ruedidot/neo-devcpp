using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

/*
 * Code from https://www.doogal.co.uk/bevel.php
 */
namespace DevCpp.Support.Controls
{
    /// <summary>Bevel border style.</summary>
    public enum BevelStyleEnum
    {
        /// <summary>Lowered border.</summary>
        Lowered,
        /// <summary>Raised border.</summary>
        Raised,
        /// <summary>No border.</summary>
        Flat
    }

    public partial class BevelPanel : Panel
    {
        private const Border3DSide DefaultShape = Border3DSide.Bottom;
        private const BevelStyleEnum DefaultStyle = BevelStyleEnum.Lowered;

        public BevelPanel()
        {
            // This call is required by the Windows.Forms Form Designer.
            InitializeComponent();

            this.SetStyle(ControlStyles.ResizeRedraw, true);
            this.SetStyle(ControlStyles.DoubleBuffer, true);

            style = DefaultStyle;
            shape = DefaultShape;
        }

        /// <summary>Paints the rule.</summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            // Create a local version of the graphics object for the Bevel.
            Graphics g = e.Graphics;
            Rectangle r = ClientRectangle;

            if (Style != BevelStyleEnum.Flat)
            {
                Border3DStyle style = Border3DStyle.SunkenOuter;
                if (Style == BevelStyleEnum.Raised)
                    style = Border3DStyle.RaisedInner;

                // Draw the Bevel.
                switch (Shape)
                {
                    case Border3DSide.All:
                        ControlPaint.DrawBorder3D(g, r.Left, r.Top, r.Width, r.Height, style);
                        break;
                    case Border3DSide.Left:
                        ControlPaint.DrawBorder3D(g, r.Left, r.Top, 2, r.Height, style);
                        break;
                    case Border3DSide.Top:
                        ControlPaint.DrawBorder3D(g, r.Left, r.Top, r.Width, 2, style);
                        break;
                    case Border3DSide.Bottom:
                        ControlPaint.DrawBorder3D(g, r.Left, r.Bottom - 2, r.Width, 2, style);
                        break;
                    case Border3DSide.Middle:
                        break;
                    case Border3DSide.Right:
                        ControlPaint.DrawBorder3D(g, r.Right - 2, r.Top, 2, r.Height, style);
                        break;
                    default:
                        Debug.Assert(false);
                        break;
                }
            }

            // Calling the base class OnPaint
            base.OnPaint(e);
        }
        private Border3DSide shape;
        /// <summary>
        /// Gets or sets the shape of the bevel.
        /// </summary>
        [DefaultValue(DefaultShape)]
        public Border3DSide Shape
        {
            get
            {
                return shape;
            }
            set
            {
                shape = value;
                Invalidate();
            }
        }

        private BevelStyleEnum style;
        /// <summary>
        /// Gets or sets the style of the bevel.
        /// </summary>
        [DefaultValue(DefaultStyle)]
        public BevelStyleEnum Style
        {
            get
            {
                return style;
            }
            set
            {
                style = value;
                Invalidate();
            }
        }
    }
}
