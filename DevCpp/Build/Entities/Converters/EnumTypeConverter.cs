using System;
using System.ComponentModel;
using System.Reflection;

namespace DevCpp.Build.Entities.Converters {
    class EnumTypeConverter : EnumConverter {
        private Type mType;

        public EnumTypeConverter(Type type) : base(type) {
            mType = type;
        }

        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) {
            return destinationType == typeof(string);
        }

        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) {
            return sourceType == typeof(string);
        }

        public override object ConvertTo(ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, Type destinationType) {
            FieldInfo fi = mType.GetField(Enum.GetName(mType, value));
            DescriptionAttribute da = (DescriptionAttribute)Attribute.GetCustomAttribute(fi, typeof(DescriptionAttribute));

            if (da != null) {
                return da.Description;
            }
            else {
                return value.ToString();
            }
        }

        public override object ConvertFrom(ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value) {
            foreach (FieldInfo fi in mType.GetFields()) {
                DescriptionAttribute da = (DescriptionAttribute)Attribute.GetCustomAttribute(fi, typeof(DescriptionAttribute));

                if ((da != null) && ((string)value == da.Description)) {
                    return Enum.Parse(mType, fi.Name);
                }
            }
            return Enum.Parse(mType, (string)value);
        }
    }
}
