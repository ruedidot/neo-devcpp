using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

/*
 * Code from https://docs.microsoft.com/en-us/dotnet/desktop/winforms/controls/how-to-display-option-buttons-in-a-menustrip-windows-forms?view=netframeworkdesktop-4.8
 */
namespace DevCpp.UI.Controls.Generic {
    public partial class ToolStripRadioButtonMenuItem : ToolStripMenuItem {
        public ToolStripRadioButtonMenuItem() : base() {
            InitializeComponent();
            CheckOnClick = true;
        }

        public ToolStripRadioButtonMenuItem(string text) : base(text, null, (EventHandler)null) {
            InitializeComponent();
            CheckOnClick = true;
        }

        public ToolStripRadioButtonMenuItem(Image image)
            : base(null, image, (EventHandler)null) {
            InitializeComponent();
            CheckOnClick = true;
        }

        public ToolStripRadioButtonMenuItem(string text, Image image)
            : base(text, image, (EventHandler)null) {
            InitializeComponent();
            CheckOnClick = true;
        }

        public ToolStripRadioButtonMenuItem(string text, Image image,
            EventHandler onClick)
            : base(text, image, onClick) {
            InitializeComponent();
            CheckOnClick = true;
        }

        public ToolStripRadioButtonMenuItem(string text, Image image,
            EventHandler onClick, string name)
            : base(text, image, onClick, name) {
            InitializeComponent();
            CheckOnClick = true;
        }

        public ToolStripRadioButtonMenuItem(string text, Image image,
            params ToolStripItem[] dropDownItems)
            : base(text, image, dropDownItems) {
            InitializeComponent();
            CheckOnClick = true;
        }

        public ToolStripRadioButtonMenuItem(string text, Image image,
            EventHandler onClick, Keys shortcutKeys)
            : base(text, image, onClick) {
            InitializeComponent();
            CheckOnClick = true;
            this.ShortcutKeys = shortcutKeys;
        }
        public ToolStripRadioButtonMenuItem(IContainer container) {
            container.Add(this);
            InitializeComponent();
        }

        protected override void OnCheckedChanged(EventArgs e) {
            base.OnCheckedChanged(e);

            if (!Checked || this.Parent == null) {
                return;
            }

            foreach (ToolStripItem item in Parent.Items) {
                ToolStripRadioButtonMenuItem radioItem = item as ToolStripRadioButtonMenuItem;
                if (radioItem != null && radioItem != this && radioItem.Checked) {
                    radioItem.Checked = false;
                    return;
                }
            }
        }

        protected override void OnClick(EventArgs e) {
            if (Checked) {
                return;
            }
            base.OnClick(e);
        }

        protected override void OnPaint(PaintEventArgs e) {
            if (Image != null) {
                base.OnPaint(e);
                return;
            }
            else {
                CheckState currentState = this.CheckState;
                this.CheckState = CheckState.Unchecked;
                base.OnPaint(e);
                this.CheckState = currentState;
            }

            // Determine the correct state of the RadioButton.
            RadioButtonState buttonState = RadioButtonState.UncheckedNormal;
            if (Enabled) {
                if (mouseDownState) {
                    if (Checked)
                        buttonState = RadioButtonState.CheckedPressed;
                    else
                        buttonState = RadioButtonState.UncheckedPressed;
                }
                else if (mouseHoverState) {
                    if (Checked)
                        buttonState = RadioButtonState.CheckedHot;
                    else
                        buttonState = RadioButtonState.UncheckedHot;
                }
                else {
                    if (Checked)
                        buttonState = RadioButtonState.CheckedNormal;
                }
            }
            else {
                if (Checked)
                    buttonState = RadioButtonState.CheckedDisabled;
                else
                    buttonState = RadioButtonState.UncheckedDisabled;
            }

            Int32 offset = (ContentRectangle.Height - RadioButtonRenderer.GetGlyphSize(e.Graphics, buttonState).Height) / 2;
            Point imageLocation = new Point(ContentRectangle.Location.X + 4, ContentRectangle.Location.Y + offset);

            RadioButtonRenderer.DrawRadioButton(e.Graphics, imageLocation, buttonState);
        }

        private bool mouseHoverState = false;

        protected override void OnMouseEnter(EventArgs e) {
            mouseHoverState = true;
            Invalidate();

            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e) {
            mouseHoverState = false;
            base.OnMouseLeave(e);
        }

        private bool mouseDownState = false;

        protected override void OnMouseDown(MouseEventArgs e) {
            mouseDownState = true;

            // Force the item to repaint with the new RadioButton state.
            Invalidate();

            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e) {
            mouseDownState = false;
            base.OnMouseUp(e);
        }
    }
}
