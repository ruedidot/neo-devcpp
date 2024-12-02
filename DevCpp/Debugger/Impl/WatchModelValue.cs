using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DevCpp.Debugger.Impl {

    public abstract class WatchModelValue {

        public abstract string Value { get; set; }

        public abstract string AsHexadecimal { get; }
    }

    public class WatchModelGenericValue : WatchModelValue {
        public override string Value { get; set; }

        public override string AsHexadecimal {
            get {
                return Value;
            }
        }
    }

    public class WatchModelIntValue : WatchModelValue {
        public override string Value { get; set; }

        public override string AsHexadecimal {
            get {
                int value = Int32.Parse(Value);
                return string.Format("0x{0:X}", value.ToString("x8"));
            }
        }
    }

    public class WatchModelCharValue : WatchModelValue {
        public override string Value { get; set; }

        public override string AsHexadecimal {
            get {
                Match match = Regex.Match(Value, @"\d+");
                int c = Int32.Parse(match.Value);
                string hex = string.Format("0x{0:X}", c.ToString("x"));
                return Value.Replace(match.Value, hex);
            }
        }
    }

    public abstract class WatchModelCharArrayValueBase : WatchModelValue {
        public abstract List<WatchModel> Children { get; set; }

        public override string Value { get; set; }

        public override string AsHexadecimal {
            get {
                return Value;
            }
        }
    }

    public class WatchModelCharArrayValue : WatchModelCharArrayValueBase {

        public override string Value {
            get {
                string str = String.Empty;
                Regex regex = new Regex(@"'(.)'");
                foreach (var child in Children) {
                    Match match = regex.Match(child.WatchModelValue.Value);
                    if (match.Success) {
                        char c = match.Groups[1].Value[0];
                        str += c;
                    }
                    else {
                        break;
                    }
                }
                return str;
            }

        }

        public override string AsHexadecimal {
            get {
                return Value;
            }
        }

        public override List<WatchModel> Children { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    }

    public class WatchModelStringValue : WatchModelValue {
        public override string Value { get; set; }

        public override string AsHexadecimal {
            get {
                return Value;
            }
        }
    }

    public static class WatchModelValueHelper {

        static public IWatchModelValue CreateWatchModelValue(string value, string type, WatchModelValue children = null) {
            if (type == null && value != null) {
                return new EmptyWatchModelValue();
            }
            if (type == null || value == null) {
                return null;
            }
            if (type.Equals("char")) {
                return new CharWatchModelValue() { Value = value };
            }
            else if (type.Equals("int") || type.Equals("const int")) {
                return new IntWatchModelValue() { Value = value };
            }
            else if (type.Equals("short") || type.Equals("const short")) {
                return new ShortWatchModelValue() { Value = value };
            }
            else if (type.Equals("std::__cxx11::string")) {
                return new StringWatchModelValue() { Value = value };
            }
            else {
                return new BaseWatchModelValue() { Value = value };
            }
        }
    }
}