using System;
using System.ComponentModel;

namespace DevCpp.Build.Entities.Converters {
    class BooleanTypeConverter : BooleanConverter {
        public override object ConvertTo(ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, Type destinationType) {
            return (bool)value ? "Yes" : "No";
        }

        public override object ConvertFrom(ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value) {
            return (string)value == "Yes";
        }
    }
}
