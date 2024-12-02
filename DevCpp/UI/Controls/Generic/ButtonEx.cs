using System;
using System.Drawing;
using System.Windows.Forms;

namespace DevCpp.UI.Controls.Generic {
    public partial class ButtonEx : Button {
        public enum StyledButtonExEnum {
            None,
            OK,
            Cancel,
            Close,
            Help
        }

        private StyledButtonExEnum _style = StyledButtonExEnum.None;
        private bool _enabled = true;

        public ButtonEx() : base() {
            InitializeComponent();
        }

        protected override void OnCreateControl() {
            base.OnCreateControl();
            if (!this.DesignMode) {
                DevCpp.Configuration.DevCpp config = Configuration.ConfigurationSingleton.Instance.DevCpp;
                _enabled = (config == null ? false : config.Application.DelphiButtons);
                ApplyStyle();
            }
        }

        protected override void OnTextChanged(EventArgs e) {
            base.OnTextChanged(e);
        }

        public StyledButtonExEnum DelphiStyle {
            get {
                return _style;
            }
            set {
                _style = value;
                ApplyStyle();
            }
        }

        private void ApplyStyle() {
            if (_enabled) {
                switch (_style) {
                    case StyledButtonExEnum.None:
                        Image = null;
                        TextAlign = ContentAlignment.MiddleCenter;
                        TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
                        break;
                    case StyledButtonExEnum.OK:
                        Image = Properties.Resources.check;
                        TextAlign = ContentAlignment.MiddleRight;
                        this.
                        TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
                        break;
                    case StyledButtonExEnum.Cancel:
                        Image = Properties.Resources.cancel;
                        TextAlign = ContentAlignment.MiddleRight;
                        TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
                        break;
                    case StyledButtonExEnum.Close:
                        Image = Properties.Resources.close;
                        TextAlign = ContentAlignment.MiddleRight;
                        TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
                        break;
                    case StyledButtonExEnum.Help:
                        Image = Properties.Resources.contexthelp;
                        TextAlign = ContentAlignment.MiddleRight;
                        TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
                        break;
                    default:
                        break;
                }
            }
            else {
                Image = null;
                TextAlign = ContentAlignment.MiddleCenter;
                TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            }
        }
    }
}
