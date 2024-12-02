using System;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;

namespace DevCpp.Models.Entities {
    [CollectionDataContract(Namespace = "")]
    [Serializable()]
    public class SyntaxTypeCollection : Collection<SyntaxType> {
        public SyntaxTypeCollection()
            : base() {
            foreach (SyntaxTypeEnum t in Enum.GetValues(typeof(SyntaxTypeEnum))) {
                this.Add(new SyntaxType(t));
            }
        }

        public static Array GetDefaultSyntaxTypes() {
            return Enum.GetNames(typeof(SyntaxTypeEnum));
        }

        public new void Add(SyntaxType item) {
            foreach (SyntaxType st in this) {
                if (st.Type == item.Type) {
                    st.Background = item.Background;
                    st.Foreground = item.Foreground;
                    st.IsBold = item.IsBold;
                    st.IsItalic = item.IsItalic;
                    st.IsUnderline = item.IsUnderline;
                    st.IsMarker = item.IsMarker;
                    return;
                }
            }
            base.Add(item);
        }
    }
}
