using DevCpp.Models.Entities;
using DevCpp.Resources.Tips;
using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Resources;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
    public partial class TipOfDayDialog : Form {
        private Collection<Tip> mTips = new Collection<Tip>();
        private bool mAtStartup;
        private int mIndex;
        private Random mRand = new Random((int)DateTime.Now.ToFileTimeUtc());

        public TipOfDayDialog() {
            InitializeComponent();

            ResourceManager rm = new ResourceManager("DevCpp.Resources.Tips.Tips", typeof(Tips).Assembly);
            ResourceSet rs = rm.GetResourceSet(CultureInfo.InvariantCulture, true, false);

            IDictionaryEnumerator id = rs.GetEnumerator();
            while (id.MoveNext()) {
                mTips.Add(new Tip { Description = id.Value.ToString() });
            }
            RandomButtonClickEvent(this, null);
        }

        public bool DisplayAtStartup {
            get {
                return mAtStartup;
            }
            set {
                mAtStartup = value;
                DisplayTipsBox.Checked = !mAtStartup;
            }
        }

        private void CloseButtonClickEvent(object sender, EventArgs e) {
            DialogResult = System.Windows.Forms.DialogResult.OK;
            mAtStartup = !DisplayTipsBox.Checked;
        }

        private void NextButtonClickEvent(object sender, EventArgs e) {
            if (++mIndex >= mTips.Count) {
                mIndex = 0;
            }
            TipLabel.Text = mTips[mIndex].Description;
        }

        private void PreviousButtonClickEvent(object sender, EventArgs e) {
            if (--mIndex < 0) {
                mIndex = mTips.Count - 1;
            }
            TipLabel.Text = mTips[mIndex].Description;
        }

        private void RandomButtonClickEvent(object sender, EventArgs e) {
            mIndex = mRand.Next(mTips.Count);
            TipLabel.Text = mTips[mIndex].Description;
        }
    }
}
