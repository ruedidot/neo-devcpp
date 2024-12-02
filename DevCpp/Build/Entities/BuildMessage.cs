using System;
using System.Text;
using System.Text.RegularExpressions;

namespace DevCpp.Build.Entities {
    public class BuildMessage {
        private BuildMessage() {
        }

        public BuildMessageTypeEnum Type {
            get; set;
        }

        public string Message {
            get; set;
        }

        public string Filename {
            get; set;
        }

        public int Line {
            get; set;
        }

        public int Column {
            get; set;
        }

        public int Position {
            get; set;
		}

        public string Symbol {
            get; set;
        }

        public BuildMessageSubTypeEnum SubType {
            get; set;
        }

        public string RawMessage {
            get; set;
        }

        public override string ToString() {
            return new StringBuilder().AppendFormat("{0}\t{1}\t{2}\t{3}", Type, Line, Filename, Message).ToString();
        }

        public static BuildMessage ParseRaw(string stdout) {
            BuildMessage buildMessage = new BuildMessage();
            buildMessage.Type = BuildMessageTypeEnum.Other;
            buildMessage.RawMessage = stdout;

            return buildMessage;
        }

        public static BuildMessage ParseWindres(string stdout) {
            BuildMessage buildMessage = new BuildMessage();

            string simpleRegex = @"(windres\.exe):\s(.+):(\d+):\s(\w+\s*\w*)";
            string deepRegex = @"(.+):(\d+):(\d+):\s(\w+\s*\w*):\s(.*)";

            MatchCollection matches = Regex.Matches(stdout, simpleRegex, RegexOptions.Multiline | RegexOptions.IgnoreCase);

            if (matches.Count > 0) {
                buildMessage.Filename = matches[0].Groups[2].Value;
                buildMessage.Line = Int32.Parse(matches[0].Groups[3].Value);
                buildMessage.Column = 0;
                buildMessage.Position = -1;
                buildMessage.Type = BuildMessageTypeEnum.Error;
                buildMessage.Message = matches[0].Groups[4].Value;
                buildMessage.RawMessage = matches[0].Groups[0].Value;
#if DEBUG
                Console.WriteLine(buildMessage);
#endif
            }
            else {
                matches = Regex.Matches(stdout, deepRegex, RegexOptions.Multiline | RegexOptions.IgnoreCase);
                if (matches.Count > 0) {
                    buildMessage.Filename = matches[0].Groups[1].Value;
                    buildMessage.Line = Int32.Parse(matches[0].Groups[2].Value);
                    buildMessage.Column = Int32.Parse(matches[0].Groups[3].Value);
                    buildMessage.Position = -1;
                    buildMessage.Type = BuildMessageTypeEnum.Error;
                    buildMessage.Type = GetType(matches[0].Groups[4].Value);
                    buildMessage.Message = matches[0].Groups[5].Value;
                    buildMessage.RawMessage = matches[0].Groups[0].Value;
#if DEBUG
                    Console.WriteLine(buildMessage);
#endif
                }
                else {
                    buildMessage.Type = BuildMessageTypeEnum.Other;
                    buildMessage.Message = stdout;
                    buildMessage.RawMessage = stdout;
                }
            }

            return buildMessage;
        }

        /* 
         * Code adapted from https://github.com/particle-iot/gcc-output-parser
         */
        public static BuildMessage ParseLinker(string stdout) {
            BuildMessage buildMessage = new BuildMessage();

            string linkerRegex = @"(.*):(\d+):\s(.*)\s(to|of)\s`(.*)'";
            MatchCollection matches = Regex.Matches(stdout, linkerRegex, RegexOptions.Multiline | RegexOptions.IgnoreCase);

            if (matches.Count > 0) {
                // linker outputs full path + filename; let's extract only relevant part (relative path to project basedir)
                string fullPath = matches[0].Groups[1].Value;
                int lastIndex = fullPath.IndexOf(@"/");
                if (lastIndex > 0) {
                    buildMessage.Filename = fullPath.Substring(lastIndex + 1);
                }
                else {
                    buildMessage.Filename = fullPath;
                }
                buildMessage.Line = Int32.Parse(matches[0].Groups[2].Value);
                buildMessage.Column = 0;
                buildMessage.Position = -1;
                buildMessage.Type = BuildMessageTypeEnum.Error;
                buildMessage.SubType = GetSubType(matches[0].Groups[3].Value);
                buildMessage.Symbol = matches[0].Groups[5].Value;
                buildMessage.Message = string.Concat(matches[0].Groups[3].Value, " ", matches[0].Groups[4].Value, " ", matches[0].Groups[5].Value);
                buildMessage.RawMessage = matches[0].Groups[0].Value;
#if DEBUG
                Console.WriteLine(buildMessage);
#endif
            }
            else {
                buildMessage.Type = BuildMessageTypeEnum.Other;
                buildMessage.Message = stdout;
                buildMessage.RawMessage = stdout;
            }

            return buildMessage;
        }

        /* 
         * Code adapted from https://github.com/particle-iot/gcc-output-parser
         */
        public static BuildMessage ParseGcc(string stdout) {
            BuildMessage buildMessage = new BuildMessage();

            string simpleRegex = @"([^:^\n]+):(\d+):(\d+):\s(\w+\s*\w*):\s(.+)";
            MatchCollection matches = Regex.Matches(stdout, simpleRegex, RegexOptions.Multiline | RegexOptions.IgnoreCase);

            if (matches.Count > 0) {
                buildMessage.Filename = matches[0].Groups[1].Value;
                buildMessage.Line = Int32.Parse(matches[0].Groups[2].Value);
                buildMessage.Column = Int32.Parse(matches[0].Groups[3].Value);
                buildMessage.Position = -1;
                buildMessage.Type = GetType(matches[0].Groups[4].Value);
                buildMessage.Message = matches[0].Groups[5].Value;
                buildMessage.RawMessage = matches[0].Groups[0].Value;
#if DEBUG
                Console.WriteLine(buildMessage);
                ;
#endif
            }
            else {
                buildMessage.Type = BuildMessageTypeEnum.Other;
                buildMessage.Message = stdout;
                buildMessage.RawMessage = stdout;
            }

            return buildMessage;
        }

        private static BuildMessageTypeEnum GetType(string message) {
            if (message.Equals("error") || message.Equals("fatal error")) {
                return BuildMessageTypeEnum.Error;
            }
            else if (message.Equals("warning")) {
                return BuildMessageTypeEnum.Warning;
            }
            else if (message.Equals("info")) {
                return BuildMessageTypeEnum.Information;
            }
            else if (message.Equals("note")) {
                return BuildMessageTypeEnum.Note;
            }
            return BuildMessageTypeEnum.Other;
        }

        private static BuildMessageSubTypeEnum GetSubType(string message) {
            if (message.Equals("undefined reference")) {
                return BuildMessageSubTypeEnum.UndefinedReference;
            }
            else if (message.Equals("more undefined references")) {
                return BuildMessageSubTypeEnum.MoreUndefinedReferences;
            }
            else if (message.Equals("multiple definition")) {
                return BuildMessageSubTypeEnum.MultipleDefinition;
            }
            return BuildMessageSubTypeEnum.Other;
        }
    }
}
