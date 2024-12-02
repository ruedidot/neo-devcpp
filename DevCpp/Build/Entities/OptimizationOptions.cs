using DevCpp.Build.Entities.Converters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.Serialization;

namespace DevCpp.Build.Entities {
    [DataContract(Namespace = "")]
    [Serializable()]
    public class OptimizationOptions {
        private bool mMaxOptimization = false; //O3

        [Browsable(true)]
        [DisplayName("Optimization level (-O3)")]
        [Category("Optimization")]
        [TypeConverter(typeof(BooleanTypeConverter))]
        [DataMember()]
        public bool MaxOptimizationLevel {
            get {
                return mMaxOptimization;
            }
            set {
                mMaxOptimization = value;
            }
        }

        internal string GetFlags() {
            List<string> flags = new List<string>();
            if (MaxOptimizationLevel) {
                flags.Add("-O3");
            }
            return string.Join(" ", flags);
        }
    }
}
