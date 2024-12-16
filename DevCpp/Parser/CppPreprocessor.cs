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

        private int mIndex;
        private string mBuffer;
        private List<Include> mIncludes = new List<Include>();
        private List<string> mScannedFiles = new List<string>();
        private List<string> mResult = new List<string>();
        private List<Define> mDefines = new List<Define>();
        private List<Define> mHardDefines = new List<Define>();
        private List<bool> mBranchResults = new List<bool>(); // true = if, false = else>

        private int mPreProcIndex;

        private void OpenInclude(string filename) {
            if (mIncludes.Count > 0) {

            }

            var includeFile = new Include() { Filename = filename, Index = 0, Buffer = "" };

            mScannedFiles.Add(filename);
            mIncludes.Add(includeFile);

            string includeLine = "#include " + filename + ":1";
            if (mIncludes.Count > 1) {
                mResult[mPreProcIndex] = includeLine;
            }
            else {
                mResult.Add(includeLine);
            }
        }

        private void CloseInclude() {
            if (mIncludes.Count > 0) {

                if (mIncludes.Count > 0) {

                    mIndex = GetInclude(mIncludes.Count - 1).Index;
                }
            }
        }

        
        private string ExpandMacros(string line) {
            return line; //  Too slow at the moment, so disabling.
        }

        private void SkipToEndOfPreprocessor() {
            // Skip until last char of line is NOT \ anymore
            while (mIndex < mBuffer.Length && mBuffer[mIndex].EndsWith("\\")) {
                mIndex++;
            }
        }

        private void SkipToPreprocessor() {
            // Increment until a line begins with a #
            while (mIndex < mBuffer.Count && !mBuffer[mIndex].TrimStart().StartsWith("#")) {
                if (GetCurrentBranch()) // if not skipping, expand current macros
                    result.Add(ExpandMacros(mBuffer[mIndex]));
                else // If skipping due to a failed branch, clear line
                    result.Add("");
                mIndex++;
            }
        }

        private string GetNextPreprocessor() {
            int preProcFrom, preProcTo;
            string result = "";

            SkipToPreprocessor(); // skip until # at start of line
            preProcFrom = mIndex;
            if (preProcFrom >= mBuffer.Count) // we've gone past the final #preprocessor line. Yay
                return result;

            SkipToEndOfPreprocessor();
            preProcTo = mIndex;

            // Calculate index to insert defines in in result file
            mPreProcIndex = (mResult.Count - 1) + 1; // no need for offset in C#

            // Assemble whole line, including newlines
            for (int i = preProcFrom; i <= preProcTo; i++) {
                result += mBuffer[i] + "\r\n"; //Environment.NewLine;
                mResult.Add(""); // defines resolve into empty files, except #define and #include
            }

            // Step over
            mIndex++;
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
                for (int i = 0; i < mBranchResults.Count - 1; i++)
                    if (mBranchResults[i]) // ignore it too
                        return;

                // otherwise, process it
                bool oldResult = GetCurrentBranch(); // take either if or else
                RemoveCurrentBranch();
                SetCurrentBranch(!oldResult);
            }
            else if (line.StartsWith("elif")) {
                // if a branch that is not at our level is false, ignore
                for (int i = 0; i < mBranchResults.Count - 1; i++)
                    if (mBranchResults[i] == false) // ignore it too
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

        private Define GetDefine(string name) {
            return mDefines.Find(d => d.Name == name);
        }

        private Define GetDefineParts() {
        
        }

        private void AddDefineByParts(string name, string args, string value, bool hardCoded) {
            Define define = new Define();
            define.Name = name;
            define.Arguments = args;
            define.Value = value;
            define.IsHardcoded = hardCoded;
            if (hardCoded) {
                mHardDefines.Add(define);
            }
            else {
                mDefines.Add(define);
            }
        }

        private void AddDefineByLine(string line, bool hardCoded) {
            int index = line.IndexOf("define");
            AddDefineByParts(line, "", "", hardCoded);
            string name = line.Substring(0, index);
            string value = line.Substring(index + 1);
            AddDefineByParts(name, args, value, hardCoded);
        }

        private bool GetCurrentBranch() {
            if (mBranchResults.Count == 0)
                return true;
            else
                return mBranchResults[mBranchResults.Count - 1];
        }

        private void SetCurrentBranch(bool result) {
            mBranchResults.Add(result);
        }

        private void RemoveCurrentBranch() {
            mBranchResults.RemoveAt(mBranchResults.Count - 1);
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
