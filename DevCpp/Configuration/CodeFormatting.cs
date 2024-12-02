using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace DevCpp.Configuration {
    [DataContract(Namespace = "")]
    [Serializable()]
    public class CodeFormatting : INotifyPropertyChanged {
        private BracketStyleEnum mBracketStyle;
        private IndentStyleEnum mIndentStyle;
        private Indentation mIndentation;
        private bool mEnableMaxLineLength;
        private int mMaxLineLength;

        [field: NonSerialized()]
        public event PropertyChangedEventHandler PropertyChanged;

		[DataMember()]
        public BracketStyleEnum BracketStyle {
            get {
                return mBracketStyle;
            }
            set {
                mBracketStyle = value;
            }
        }

        [DataMember()]
        public IndentStyleEnum IndentStyle {
            get {
                return mIndentStyle;
            }
            set {
                mIndentStyle = value;
            }
        }

        [DataMember()]
        public Indentation Indentation {
            get {
                return mIndentation;
            }
            set {
                mIndentation = value;
                NotifyPropertyChanged();
            }
        }

        [DataMember()]
        public bool EnableMaxLineLength {
            get {
                return mEnableMaxLineLength;
            }
            set {
                mEnableMaxLineLength = value;
            }
        }

        [DataMember()]
        public int MaxLineLength {
            get {
                return mMaxLineLength;
            }
            set {
                mMaxLineLength = value;
            }
        }

        protected virtual void NotifyPropertyChanged([CallerMemberName] string propertyName = null) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        [OnDeserializing()]
        private void OnDeserializing(StreamingContext context) {
            if (Indentation == null) {
                mIndentation = new Indentation();
            }
        }

        [OnDeserialized()]
        private void OnDeserialized(StreamingContext context) {
            if (MaxLineLength < 50 || MaxLineLength > 200) {
                MaxLineLength = 80;
            }
        }
    }
}
