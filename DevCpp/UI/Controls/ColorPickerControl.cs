using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DevCpp.UI.Controls {
    [System.ComponentModel.DefaultBindingProperty("Color")]
    public partial class ColorPickerControl : UserControl, INotifyPropertyChanged {
        private Color _color;

        public event PropertyChangedEventHandler PropertyChanged;

        public delegate void ColorChangeHandler(object sender, EventArgs e);
        public event ColorChangeHandler OnColorChanged;

        public ColorPickerControl() {
            InitializeComponent();
            ColorPanel.BackColor = System.Drawing.Color.Black;
        }

        private void ColorPickerButtonClickEvent(object sender, EventArgs e) {
            ColorDialog dialog = new ColorDialog();
            dialog.Color = _color;
            DialogResult result = dialog.ShowDialog();
            if (result == DialogResult.OK) {
                _color = dialog.Color;
                ColorPanel.BackColor = dialog.Color;
                NotifyColorChanged();
                PropertyChanged(this, new PropertyChangedEventArgs("Color"));
            }
        }

        private void NotifyColorChanged() {
            if (OnColorChanged != null) {
                OnColorChanged(this, new EventArgs());
            }
        }

        [Bindable(true)]
        public string Color {
            get {
                return ColorTranslator.ToHtml(_color);
            }
            set {
                string c = value;
                Color color = System.Drawing.Color.Black;
                if (!string.IsNullOrWhiteSpace(c)) {
                    color = System.Drawing.ColorTranslator.FromHtml(value);
                }
                if (color != null) {
                    _color = color;
                    ColorPanel.BackColor = _color;
                    //if (PropertyChanged != null)
                    //{
                    //    PropertyChanged(this, new PropertyChangedEventArgs("Color"));
                    //}
                }
            }
        }
    }
}
