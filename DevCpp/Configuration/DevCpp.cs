using System;
using System.Runtime.Serialization;

namespace DevCpp.Configuration {
    [DataContract(Name = "DevCpp", Namespace = "")]
    [Serializable()]
    public class DevCpp {
        private Application mApplication = new Application();
        private Environment mEnvironment = new Environment();
        private Editor mEditor = new Editor();

        private bool mNew = false;

        public bool IsNew {
            get {
                return mNew;
            }
            set {
                mNew = value;
            }
        }

        [DataMember()]
        public Environment Environment {
            get {
                return mEnvironment;
            }
            private set {
                mEnvironment = value;
            }
        }

        [DataMember()]
        public Application Application {
            get {
                return mApplication;
            }
            set {
                mApplication = value;
            }
        }

        [DataMember()]
        public Editor Editor {
            get {
                return mEditor;
            }
            set {
                mEditor = value;
            }
        }

        [OnDeserializing]
        private void OnDeserializing(StreamingContext context) {
            mApplication = new Application();
        }
    }
}
