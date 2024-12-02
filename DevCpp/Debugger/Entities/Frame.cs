using DevCpp.Debugger.Impl;
using System;
using System.Collections.Generic;
using System.Deployment.Application;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Debugger.Entities {

    public class Frame {

        public Frame() {
        }

        public string Address {
            get {
                return mAddress;
            }
            set {
                mAddress = value;
            }
        }
        private string mAddress;

        public string File {
            get {
                return mFile;
            }
            set {
                mFile = value;
            }
        }
        private string mFile;

        public string Fullname {
            get {
                return mFullname;
            }
            set {
                mFullname = value;
            }
        }
        private string mFullname;

        public int Line {
            get {
                return mLine;
            }
            set {
                mLine = value;
            }
        }
        private int mLine;

        public int Level {
            get {
                return mLevel;
            }
            set {
                mLevel = value;
            }
        }
        private int mLevel;

        public string Function {
            get { 
                return mFunction; 
            }
            set { 
                mFunction = value; 
            }
        }
        private string mFunction;

        public string FunctionAsString {
            get => string.Format("{0} {1}:{2}", mAddress, mFunction, mLine);
        }

        public static Frame Parse(MIResult results) {
            if (results == null) {
                return null;
            }

            var frame = new Frame();
            var propertyMap = new Dictionary<string, Action<string>> {
                ["file"] = value => frame.File = value,
                ["fullname"] = value => frame.Fullname = value,
                ["func"] = value => frame.Function = value,
                ["line"] = value => frame.Line = Int32.Parse(value),
                ["level"] = value => frame.Level = Int32.Parse(value),
                ["addr"] = value => frame.Address = value
            };

            results.Results
                .Where(result => propertyMap.ContainsKey(result.Variable))
                .ToList()
                .ForEach(result => propertyMap[result.Variable](result.Value));

            return frame;
        }

        public override string ToString() {
            return FunctionAsString;
        }
    }
}
