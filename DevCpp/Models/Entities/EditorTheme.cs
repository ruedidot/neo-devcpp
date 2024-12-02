using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace DevCpp.Models.Entities {
    [DataContract(Namespace = "")]
    [Serializable()]
    public class EditorTheme : INotifyPropertyChanged {
        private string mName;
        private bool mDefault;
        private bool mIsCustomized = false;
        private SyntaxTypeCollection mTypes = new SyntaxTypeCollection();

        public EditorTheme(string name) : this(name, false) {
            this.mName = name;
        }

        public EditorTheme(string name, bool isDefault) {
            this.mName = name;
            this.mDefault = isDefault;
        }

        [DataMember()]
        public string Name {
            get {
                return mName;
            }
            set {
                mName = value;
            }
        }

        public bool IsDefault {
            get {
                return mDefault;
            }
            set {
                mDefault = value;
            }
        }

        [DataMember(Name = "SyntaxTypes")]
        public SyntaxTypeCollection SyntaxTypeCollection {
            get {
                return mTypes;
            }
            set {
                mTypes = value;
                NotifyPropertyChanged();
            }
        }

        public bool IsCustomized {
            get {
                return mIsCustomized;
            }
            set {
                mIsCustomized = value;
                NotifyPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged([CallerMemberName] string propertyName = "") {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public override bool Equals(object obj) {
            if (obj == null || GetType() != obj.GetType()) {
                return false;
            }
            EditorTheme theme = (EditorTheme)obj;
            return theme.Name.Equals(mName);
        }
    }
}
