using DevCpp.Debugger.Impl;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xaml.Schema;

namespace DevCpp.Debugger.Entities {

    internal enum BreakpointTypeEnum {
        Breakpoint,
    }

    internal class Location {

        internal string Filename {
            get {
                return mFilename;
            }
            private set {
                mFilename = value;
            }
        }
        private string mFilename;

        internal int Line {
            get {
                return mLine;
            }
            private set {
                mLine = value;
            }
        }
        private int mLine;

        internal static Location Parse(string location) {
            if (string.IsNullOrEmpty(location)) {
                return null;
            }
            string[] tokens = location.Split(new char[] { ':' });
            if (tokens.Length < 2) {
                return null;
            }
            return new Location() {
                Filename = tokens[0],
                Line = Int32.Parse(tokens[1])
            };
        }
    }

    public class Breakpoint {

        private BreakpointTypeEnum mType;

        internal int Number {
            get {
                return mNumber;
            }
            set {
                mNumber = value;
            }
        }
        private int mNumber;

        internal int Line {
            get {
                return mLine;
            }
            set {
                mLine = value;
            }
        }
        private int mLine;

        internal bool Enabled {
            get {
                return mEnabled;
            }
            set {
                mEnabled = value;
            }
        }
        private bool mEnabled = true;

        internal string Filename {
            get {
                return mFilename;
            }
            set {
                mFilename = value;
            }
        }
        private string mFilename;

        internal string Fullname {
            get {
                return mFullname;
            }
            set {
                mFullname = value;
            }
        }
        private string mFullname;

        internal string Function {
            get {
                return mFunction;
            }
            set {
                mFunction = value;
            }
        }
        private string mFunction;

        internal string Address {
            get {
                return mAddress;
            }
            set {
                mAddress = value;
            }
        }
        private string mAddress;

        internal int Times {
            get {
                return mTimes;
            }
            set {
                mTimes = value;
            }
        }
        private int mTimes;

        internal Location OriginalLocation {
            get {
                return mLocation;
            }
            set {
                mLocation = value;
            }
        }
        private Location mLocation;

        internal static Breakpoint Parse(MIOutputMessage message) {
            if (message.ResultRecords.Count == 0 || !message.ResultRecords[0].Variable.Equals("bkpt")) {
                return null;
            }

            var breakpoint = new Breakpoint();
            var propertyMap = new Dictionary<string, Action<string>> {
                ["number"] = value => breakpoint.Number = Int32.Parse(value),
                ["fullname"] = value => breakpoint.Fullname = value,
                ["file"] = value => breakpoint.Filename = value,
                ["func"] = value => breakpoint.Function = value,
                ["enabled"] = value => breakpoint.Enabled = value.Equals("y"),
                ["addr"] = value => breakpoint.Address = value,
                ["line"] = value => breakpoint.Line = Int32.Parse(value),
                ["times"] = value => breakpoint.Times = Int32.Parse(value),
                ["original-location"] = value => breakpoint.OriginalLocation = Location.Parse(value)
            };

            message.ResultRecords[0].Results
                .Where(result => propertyMap.ContainsKey(result.Variable))
                .ToList()
                .ForEach(result => propertyMap[result.Variable](result.Value));

            return breakpoint;
        }
    }
}
