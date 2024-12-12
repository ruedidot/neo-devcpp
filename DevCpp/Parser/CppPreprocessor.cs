using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Parser {
    internal class CppPreprocessor {

        private class Define {
            public string Name { get; set; }

            public string Arguments { get; set; }
            public string Value { get; set; }

            public bool IsHardcoded { get; set; }
        }

        private class Include {
            public string Filename { get; set; }

            public int Index { get; set; }

            public string Buffer { get; set; }
        }

        private int index;
        private string mBuffer;
        private List<Include> mIncludes = new List<Include>();
        private List<string> mScannedFiles = new List<string>();

        private void OpenInclude(string filename) {
            if (mIncludes.Count > 0) {

            }

            var includeFile = new Include() { Filename = filename, Index = 0, Buffer = "" };

            mScannedFiles.Add(filename);
            mIncludes.Add(includeFile);

            string includeLine = "#include " + filename + ":1";
        }

        private string ExpandMacros(string line) {
            return line; //  Too slow at the moment, so disabling.
        }

        private void SkipToEndOfPreprocessor() {
            // Skip until last char of line is NOT \ anymore
            while (index < mBuffer.Length && mBuffer[index].EndsWith("\\")) {
                index++;
            }
        }

        private void SkipToPreprocessor() {
            // Increment until a line begins with a #
            while (index < mBuffer.Count && !mBuffer[index].TrimStart().StartsWith("#")) {
                if (GetCurrentBranch()) // if not skipping, expand current macros
                    result.Add(ExpandMacros(mBuffer[index]));
                else // If skipping due to a failed branch, clear line
                    result.Add("");
                index++;
            }
        }

        private string GetNextPreprocessor() {
            string result = "";

            SkipToPreprocessor(); // skip until # at start of line
            int preProcFrom = index;
            if (preProcFrom >= mBuffer.Count) // we've gone past the final #preprocessor line. Yay
                return result;

            SkipToEndOfPreprocessor();
            int preProcTo = index;

            // Calculate index to insert defines in in result file
            preProcIndex = result.Count; // no need for offset in C#

            // Assemble whole line, including newlines
            for (int i = preProcFrom; i <= preProcTo; i++) {
                result += mBuffer[i] + Environment.NewLine;
                this.result.Add(""); // defines resolve into empty files, except #define and #include
            }

            // Step over
            index++;
            return result;
        }

        private void HandlePreprocessor(string value) {
            if (value.StartsWith("define"))
                HandleDefine(value);
            else if (value.StartsWith("undef"))
                HandleUndefine(value);
            else if (value.StartsWith("if") || value.StartsWith("else") || value.StartsWith("elif") || value.StartsWith("endif"))
                HandleBranch(value);
            else if (value.StartsWith("include"))
                HandleInclude(value);
        }

        private void HandleUndefine(string line) {
            // Remove undef
            string name = line.Substring("undef".Length).TrimStart();

            // Remove from soft list only
            int index = defines.FindIndex(d => d.Name == name);
            if (index != -1) {
                PDefine define = defines[index];
                if (!define.HardCoded) // memory belongs to hardcoded list
                    define = null;
                defines.RemoveAt(index);
            }
        }

        public class PDefine {
            public string Name {
                get; set;
            }
            public bool HardCoded {
                get; set;
            }
        }

        private void HandleBranch(string line) {
            if (line.StartsWith("ifdef")) {
                if (!GetCurrentBranch()) // we are already inside an if that is NOT being taken
                    SetCurrentBranch(false); // so don't take this one either
                else {
                    string name = line.Substring("ifdef".Length).TrimStart();
                    SetCurrentBranch(GetDefine(name) != null);
                }
            }
            else if (line.StartsWith("ifndef")) {
                if (!GetCurrentBranch()) // we are already inside an if that is NOT being taken
                    SetCurrentBranch(false); // so don't take this one either
                else {
                    string name = line.Substring("ifndef".Length).TrimStart();
                    SetCurrentBranch(GetDefine(name) == null);
                }
            }
            else if (line.StartsWith("if")) {
                if (!GetCurrentBranch()) // we are already inside an if that is NOT being taken
                    SetCurrentBranch(false); // so don't take this one either
                else {
                    string ifLine = line.Substring("if".Length).TrimStart(); // remove if
                    SetCurrentBranch(EvaluateIf(ifLine));
                }
            }
            else if (line.StartsWith("else")) {
                // if a branch that is not at our level is false, ignore (that means we're skipping)
                for (int i = 0; i < branchResults.Count - 1; i++)
                    if (branchResults[i] == 0) // ignore it too
                        return;

                // otherwise, process it
                bool oldResult = GetCurrentBranch(); // take either if or else
                RemoveCurrentBranch();
                SetCurrentBranch(!oldResult);
            }
            else if (line.StartsWith("elif")) {
                // if a branch that is not at our level is false, ignore
                for (int i = 0; i < branchResults.Count - 1; i++)
                    if (branchResults[i] == 0) // ignore it too
                        return;

                bool oldResult = GetCurrentBranch(); // take either if or else
                RemoveCurrentBranch();
                if (oldResult) // don't take this one, previous if has been taken
                    SetCurrentBranch(false);
                else // previous ifs failed. try this one
                {
                    string ifLine = line.Substring("elif".Length).TrimStart(); // remove elif
                    SetCurrentBranch(EvaluateIf(ifLine));
                }
            }
            else if (line.StartsWith("endif"))
                RemoveCurrentBranch();
        }

        private bool EvaluateIf(string line) {
            line = ExpandDefines(line); // replace FOO by numerical value of FOO
            line = EvaluateDefines(line); // replace all defined() by 1 or 0
            return int.TryParse(EvaluateExpression(line), out int result) && result > 0; // perform the remaining int arithmetic
        }

        private string EvaluateDefines(string line) {
            while (true) {
                int i = line.IndexOf("defined");
                if (i > -1) {
                    // Check for boolean inverter
                    bool invertResult = (i > 0) && (line[i - 1] == '!');

                    // Find expression enclosed in () or after space
                    int tail = i + "defined".Length; // find (

                    // Skip spaces after defined keyword
                    while (tail < line.Length && char.IsWhiteSpace(line[tail]))
                        tail++;

                    // If we find an opening brace, find its closing brace
                    int head = tail;
                    if (head < line.Length && line[head] == '(') {
                        if (!SkipBraces(line, ref head)) {
                            return "";
                        }
                        string s = line.Substring(tail + 1, head - tail - 1);
                        // If we find an identifier, walk until it ends
                    }
                    else {
                        while (head < line.Length && char.IsLetterOrDigit(line[head])) // find end of identifier
                            head++;
                        string s = line.Substring(tail, head - tail);

                        // Delete expression from string
                        tail = i;
                        if (invertResult)
                            tail--;
                        line = line.Remove(tail, head - tail + 1);

                        // Evaluate and replace expression by 1 or 0 (true or false)
                        bool defineResult = GetDefine(s) != null;
                        if ((defineResult && !invertResult) || (!defineResult && invertResult))
                            line = line.Insert(tail, "1");
                        else
                            line = line.Insert(tail, "0");
                    }
                }
                else
                    break;
            }
            return line;
        }

        public static string RemoveSuffixes(string input) {
            if (string.IsNullOrEmpty(input))
                return input;

            if (!char.IsDigit(input[0]))
                return input; // don't process names

            int i = input.Length - 1;
            while (i >= 0 && char.IsLetter(input[i]))
                i--;

            return input.Substring(0, i + 1);
        }

        private bool SkipBraces(string line, ref int index) {
            int count = 0;
            while (index < line.Length) {
                if (line[index] == '(')
                    count++;
                else if (line[index] == ')')
                    count--;
                if (count == 0)
                    return true;
                index++;
            }
            return false;
        }

        public static void Simplify(ref string output) {
            // Remove #
            output = output.Substring(1);

            // Remove newlines in concatenated expressions
            output = output.Replace("\r", "").Replace("\n", "");

            // Remove C-style comments
            while (true) {
                int delimPosFrom = output.IndexOf("/*");
                if (delimPosFrom != -1) {
                    int delimPosTo = output.IndexOf("*/", delimPosFrom);
                    if (delimPosTo != -1)
                        output = output.Remove(delimPosFrom, delimPosTo - delimPosFrom + 2);
                    else
                        break; // invalid syntax. ignore
                }
                else
                    break;
            }

            // Don't remove multiple spaces. This can ruin defines which explicity use multiple spaces in their values
            output = output.Trim(); // removes spaces between # and the first word
        }

        private void PreprocessBuffer() {
            string token;

            while (mIncludes.Count > 0) {
                do {
                    token = GetNextPreprocessor();
                    if (token.StartsWith("#")) {
                        Simplify(ref token);
                        if (string.IsNullOrWhiteSpace(token)) {
                            HandlePreprocessor(token);
                        }
                    }
                }
                while (!string.IsNullOrWhiteSpace(token));
                CloseInclude();
            }
        }
    }
}
