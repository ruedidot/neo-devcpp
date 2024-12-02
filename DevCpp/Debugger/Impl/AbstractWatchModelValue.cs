using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DevCpp.Debugger.Impl {

    public interface IWatchModelValue {

        string Value { get; set; }

        string AsHexadecimal { get; }
    }

    public abstract class AbstractWatchModelValue : IWatchModelValue {

        public abstract string Value { get; set; }
        private string mValue;

        public abstract string AsHexadecimal { get; }
    }

    public class BaseWatchModelValue : AbstractWatchModelValue {

        public override string Value {
            get {
                return mValue;
            }
            set {
                mValue = value;
            }
        }
        private string mValue;

        public override string AsHexadecimal {
            get {
                return mValue;
            }
        }
    }

    public class IntWatchModelValue : BaseWatchModelValue {

        public override string AsHexadecimal {
            get {
                try {
                    int value = Int32.Parse(Value);
                    return string.Format("0x{0:X}", value.ToString("x8"));
                }
                catch (Exception) {
                    return Value;
                }
            }
        }
    }

    public class ShortWatchModelValue : BaseWatchModelValue {

        public override string AsHexadecimal {
            get {
                try {
                    int value = Int32.Parse(Value);
                    return string.Format("0x{0:X}", value.ToString("x4"));
                }
                catch (Exception) {
                    return Value;
                }
            }
        }
    }

    public class CharWatchModelValue : BaseWatchModelValue {

        public override string AsHexadecimal {
            get {
                try {
                    Match match = Regex.Match(Value, @"\d+");
                    int c = Int32.Parse(match.Value);
                    string hex = string.Format("0x{0:X}", c.ToString("x"));
                    return Value.Replace(match.Value, hex);
                }
                catch (Exception) {
                    return Value;
                }
            }
        }
    }

    public class StringWatchModelValue : BaseWatchModelValue {

        public override string Value {
            get {
                if (string.IsNullOrEmpty(base.Value)) {
                    return string.Empty;
                }
                if (base.Value.StartsWith("\\\"") && base.Value.EndsWith("\\\"")) {
                    return base.Value.Substring(2, base.Value.Length - 4);
                }
                return base.Value;
            }
        }
    }

    // Used for private and public variable entries coming from GDB
    public class EmptyWatchModelValue : BaseWatchModelValue {

        public override string Value {
            get {
                return string.Empty;
            }
        }
    }
}
