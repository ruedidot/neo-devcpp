using BrightIdeasSoftware;
using DevCpp.Utils;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static BrightIdeasSoftware.TreeListView;
using static DevCpp.Parser.CppPreprocessor;

namespace DevCpp.Parser {
    internal class CppPreprocessor {

        public bool ProcessSystemFiles {
            get {
                return mProcessSystemFiles;
            }
            set {
                mProcessSystemFiles = value;
            }
        }
        private bool mProcessSystemFiles = true;

        public bool ProcessLocalFiles {
            get {
                return mProcessLocalFiles;
            }
            set {
                mProcessLocalFiles = value;
            }
        }
        private bool mProcessLocalFiles = true;

        private class Define {
            public string Name {
                get; set;
            }

            public string Arguments {
                get; set;
            }
            public string Value {
                get; set;
            }

            public bool IsHardcoded {
                get; set;
            }
        }

        private class File {
            public string Filename {
                get; set;
            }

            public int Index {
                get; set;
            }

            public List<string> Buffer {
                get; set;
            }
        }

        private class FileIncludes {
            public string BaseFile {
                get {
                    return mFilename;
                }
                set {
                    mFilename = value;
                }
            }
            private string mFilename;

            public string IncludeFiles {
                get {
                    return mIncludeFiles;
                }
                set {
                    mIncludeFiles = value;
                }
            }
            private string mIncludeFiles;
        }

        private int mIndex;
        private List<string> mBuffer;
        private string mFilename;

        private List<File> mIncludes = new List<File>();
        private List<string> mScannedFiles = new List<string>();
        private List<string> mResult = new List<string>();
        private List<Define> mDefines = new List<Define>();
        private List<Define> mHardDefines = new List<Define>();
        private List<bool> mBranchResults = new List<bool>(); // true = if, false = else>
        private FileIncludes mCurrentIncludes;
        private List<FileIncludes> mIncludesList = new List<FileIncludes>();

        public List<string> CompilerIncludePaths {
            get {
                return mIncludesPaths;
            }
            set {
                mIncludesPaths = value;
            }
        }
        private List<string> mIncludesPaths = new List<string>();

        public List<string> ProjectIncludePaths {
            get {
                return mProjectIncludePaths;
            }
            set {
                mProjectIncludePaths = value;
            }
        }
        private List<string> mProjectIncludePaths = new List<string>();

        private int mPreProcIndex;

        private File GetInclude(int index) {
            return mIncludes[index];
        }

        private void OpenInclude(string filename) {
            if (mIncludes.Count > 0) {
                mIncludes[mIncludes.Count - 1].Index = mIndex;
            }

            // Add the new file to the includes of the current file
            // Only add items to the include list of the given file if the file hasn't been scanned yet
            // The above is fixed by checking for duplicates.
            // The proper way would be to do backtracking of files we have FINISHED scanned.
            // These are not the same files as the ones in fScannedFiles. We have STARTED scanning these.
            if (mCurrentIncludes != null) {
                if (!mCurrentIncludes.IncludeFiles.Contains(filename)) {
                    mCurrentIncludes.IncludeFiles += filename.Quote() + ",";
                }
            }

            var file = new File() { Filename = filename, Index = 0, Buffer = new List<string>() };

            // Don't parse stuff we have already parsed
            if (!mScannedFiles.Contains(filename)) {
                // Keep track of files we include here
                // Only create new items for files we have NOT scanned yet
                mCurrentIncludes = GetFileIncludesEntry(filename);
                if (mCurrentIncludes == null) { // do NOT create a new item for a file that's already in the list
                    mCurrentIncludes = new FileIncludes() { BaseFile = filename, IncludeFiles = "" };
                    mIncludesList.Add(mCurrentIncludes);
                }
                // Parse ONCE
                mScannedFiles.Add(filename);

                // Only load up the file if we are allowed to parse it
                bool isSystemFile = CppParserHelper.IsSystemHeader(filename, mIncludesPaths);
                if ((mProcessSystemFiles && isSystemFile) || (mProcessLocalFiles && !isSystemFile)) {
                    if (System.IO.File.Exists(filename)) {
                        StreamReader reader = System.IO.File.OpenText(filename);

                        string line = string.Empty;
                        while ((line = reader.ReadLine()) != null) {
                            file.Buffer.Add(line);
                        }
                        reader.Close();
                    }
                }
            }
            mIncludes.Add(file);

            mIndex = file.Index;
            mBuffer = file.Buffer;
            mFilename = file.Filename;

            // Trim all lines
            for (int i = 0; i < mBuffer.Count; i++) {
                mBuffer[i] = mBuffer[i].Trim();
            }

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

                // Close current buffer
                mIncludes.RemoveAt(mIncludes.Count - 1);

                if (mIncludes.Count > 0) {

                    // Continue where we left off
                    mIndex = GetInclude(mIncludes.Count - 1).Index;
                    mFilename = GetInclude(mIncludes.Count - 1).Filename;
                    mBuffer = GetInclude(mIncludes.Count - 1).Buffer;
                    // Point to previous buffer and start past the include we walked into

                    // Start augmenting previous include list again
                    mCurrentIncludes = GetFileIncludesEntry(mFilename);

                    // Update result file (we've left the previous file)
                    mResult.Add("#include " + GetInclude(mIncludes.Count - 1).Filename + ":" + (GetInclude(mIncludes.Count - 1).Index + 1));
                }
            }
        }

        private FileIncludes GetFileIncludesEntry(string filename) {

            foreach (FileIncludes includes in mIncludesList) {
                if (includes.BaseFile.Equals(filename)) {
                    return includes;
                }
            }
            return null;
        }

        private string ExpandMacros(string line) {
            return line; //  Too slow at the moment, so disabling.
        }

        private void SkipToEndOfPreprocessor() {
            // Skip until last char of line is NOT \ anymore
            while (mIndex < mBuffer.Count && mBuffer[mIndex].EndsWith("\\")) {
                mIndex++;
            }
        }

        private void SkipToPreprocessor() {
            // Increment until a line begins with a #
            while (mIndex < mBuffer.Count && !mBuffer[mIndex].TrimStart().StartsWith("#")) {
                if (GetCurrentBranch()) // if not skipping, expand current macros
                    mResult.Add(ExpandMacros(mBuffer[mIndex]));
                else // If skipping due to a failed branch, clear line
                    mResult.Add("");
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

            // Calculate index to insert defines in result file
            mPreProcIndex = (mResult.Count - 1) + 1; // offset by one for #include rootfile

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

        private void HandleInclude(string line) {
            if (!GetCurrentBranch()) { // we're skipping due to a branch failure
                return;
            }

            // Get full header file name
            string filename = CppParserHelper.GetHeaderFilename(GetInclude(mIncludes.Count - 1).Filename, line, mIncludesPaths, mProjectIncludePaths);

            // And open a new entry
            OpenInclude(filename);
        }

        private void HandleDefine(string line) {
            if (GetCurrentBranch()) {
                AddDefineByLine(line, false);
                mResult[mPreProcIndex] = "#" + line;
            }
        }

        private void HandleUndefine(string line) {
            // Remove undef
            string name = line.Substring("undef".Length).TrimStart();

            // Remove from soft list only
            int index = mDefines.FindIndex(d => d.Name == name);
            if (index != -1) {
                Define define = mDefines[index];
                if (!define.IsHardcoded) // memory belongs to hardcoded list
                    define = null;
                mDefines.RemoveAt(index);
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
                    string name = line.Substring("ifndef".Length + 1).TrimStart();
                    SetCurrentBranch(GetDefine(name) == null);
                }
            }
            else if (line.StartsWith("if")) {
                if (!GetCurrentBranch()) // we are already inside an if that is NOT being taken
                    SetCurrentBranch(false); // so don't take this one either
                else {
                    string ifLine = line.Substring("if".Length + 1).TrimStart(); // remove if
                    SetCurrentBranch(EvaluateIf(ifLine));
                }
            }
            else if (line.StartsWith("else")) {
                // if a branch that is not at our level is false, ignore (that means we're skipping)
                for (int i = 0; i < mBranchResults.Count - 1; i++)
                    if (!mBranchResults[i]) // ignore it too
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

        public void GetDefineParts(string input, out string name, out string args, out string value) {
            string s = input.TrimStart();

            name = string.Empty;
            args = string.Empty;
            value = string.Empty;

            // Rules:
            // When the character before the first opening brace is nonblank, a function is defined.
            // After that point, switch from name to args
            // The value starts after the first blank character outside of the outermost () pair
            int i = 0; // i = 1;
            int level = 0;
            bool isFunction = false;
            int argStart = 0;

            while (i < s.Length) {
                // When we find the first opening brace, check if this is a function define
                if (s[i] == '(') {
                    level++;
                    if (level == 1 && !isFunction) { // found a function define!
                        name = s.Substring(0, i - 1);
                        argStart = i;
                        isFunction = true;
                    }
                }
                else if (s[i] == ')') {
                    level--;
                }
                else if (s[i] == ' ' && level == 0) {
                    break; // found the end of our idenfifier
                }
                i++;
            }

            if (isFunction) {
                // Name has already been found
                args = s.Substring(argStart, i - argStart);
            }
            else {
                name = s.Substring(0, i).TrimEnd();
                args = "";
            }
            value = s.Substring(i).TrimStart(); //value = s.Substring(i + 1).TrimStart();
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
            // Remove define
            string s = line.Substring("define".Length).TrimStart();

            // Get parts from generalized function
            GetDefineParts(s, out string name, out string args, out string value);

            // Add to the list
            AddDefineByParts(name, args, value, hardCoded);
        }

        private bool GetCurrentBranch() {
            if (mBranchResults.Count > 0) {
                return mBranchResults[mBranchResults.Count - 1];
            }
            return true;
        }

        private void SetCurrentBranch(bool result) {
            mBranchResults.Add(result);
        }

        private void RemoveCurrentBranch() {
            mBranchResults.RemoveAt(mBranchResults.Count - 1);
        }

        private string ExpandDefines(string line) {
            string name = "";
            string args = "";
            string insertValue = "";
            Define define;
            int dummy = -1;

            int searchPos = 1;
            int tail = 0;
            int head = 0;

            int nameStart = 0;
            int nameEnd = 0;

            while (searchPos < line.Length) {
                // We have found an identifier. It is not a number suffix. Try to expand it
                // if (Line[SearchPos] in MacroIdentChars) and((SearchPos = 1) or not(Line[SearchPos - 1] in DigitChars)) then begin
                if ((char.IsLetter(line[searchPos]) && (searchPos == 1 || !char.IsDigit(line[searchPos - 1])))) {
                    tail = searchPos;
                    head = searchPos;

                    // Get identifier name (numbers are allowed, but not at the start
                    while (head < line.Length && (char.IsLetter(line[head]) || char.IsDigit(line[head]))) {
                        head++;
                    }
                    name = line.Substring(tail, head - tail);
                    nameStart = tail;
                    nameEnd = head;

                    // Skip over contents of these built-in functions
                    if (name.Equals("define")) {
                        head = searchPos + name.Length;
                        while (head <= line.Length && (line[head] == ' ' || line[head] == '\t')) {
                            head++; // skip spaces
                        }

                        // Skip over its arguments
                        if (SkipBraces(line, ref head)) {
                            searchPos = head;
                        }
                        else {
                            line = ""; // broken line
                            break;
                        }
                    }
                    else if (name.Equals("and") || name.Equals("or")) { // We have found a logical operator. Skip over it
                        searchPos = head; // Skip logical operators
                    }
                    else { // We have found a regular define. Replace it by its value

                        // Does it exist in the database?
                        define = GetDefine(name);
                        if (define == null) {
                            insertValue = "0";
                        }
                        else {
                            while (head <= line.Length && (line[head] == ' ' || line[head] == '\t')) {
                                head++; // skip spaces
                            }
                            // It is a function. Expand arguments
                            if (head <= line.Length && line[head] == '(') {
                                tail = head;
                                if (SkipBraces(line, ref head)) {
                                    args = line.Substring(tail, head - tail + 1);
                                    insertValue = ExpandFunction(define, args);
                                    nameEnd = head + 1;
                                }
                                else {
                                    line = ""; // broken line
                                }
                            }
                            else { // Replace regular define
                                if (!string.IsNullOrWhiteSpace(define.Value)) {
                                    insertValue = define.Value;
                                }
                                else {
                                    insertValue = "0";
                                }
                            }
                        }
                        // Insert found value at place
                        line = line.Remove(nameStart, nameEnd - nameStart);
                        line = line.Insert(searchPos, insertValue);
                    }
                }
                else {
                    searchPos++;
                }
            }
            return line;
        }

        private string ExpandFunction(Define functionDefine, string args) {
            // Replace function by this string
            string result = functionDefine.Value;

            // Replace names by values...
            List<string> argNames = new List<string>();
            List<string> argValues = new List<string>();

            argNames = functionDefine.Arguments.Split(new char[] { ',', '(', ')' }, StringSplitOptions.RemoveEmptyEntries).ToList();
            argValues = args.Split(new char[] { ',', '(', ')' }, StringSplitOptions.RemoveEmptyEntries).ToList();

            // If the argument count matches up, replace names by values
            if (argNames.Count == argValues.Count) {
                for (int i = 0; i < argNames.Count; i++) {
                    result = result.Replace(argNames[i].Trim(), argValues[i].Trim());
                }
            }
            return result;
        }

        private static readonly HashSet<string> operators = new HashSet<string>() {
            "*", "/", "+", "-", "<", "<=", ">", ">=", "==", "!=", "&", "^", "|", "&&", "||", "and", "or"
        };

        private static readonly HashSet<char> operatorChars = new HashSet<char>() {
            '+', '-', '/', '*', '[', ']', '=', '%', '!', '&', '|', '>', '<', '^', '!'
        };

        private static readonly HashSet<char> identChars = new HashSet<char>() {
            '_', '*', '&', '~'
        };

        private string GetNextOperator(string line, out int offSet) {
            int pastOperatorEnd = 0;
            foreach (string op in operators) {
                offSet = line.IndexOf(op);

                // Is this operator present in the line?
                if (offSet > 0) {
                    // Aren't we misinterpreting && for & (for example)?
                    pastOperatorEnd = offSet + op.Length;
                    if (pastOperatorEnd <= line.Length && !operatorChars.Contains(line[pastOperatorEnd])) {
                        return op;
                    }
                }
            }
            offSet = 0;
            return "";
        }

        private string EvaluateExpression(string line) {
            int head = 0;
            int tail = 0;
            string resultLine = "";

            // Find the first closing brace (this should leave us at the innermost brace pair)
            while (true) {
                head = line.IndexOf(')');
                if (head > 0) {
                    tail = head;
                    if (SkipBraces(line, ref tail, -1)) { // find the corresponding opening brace
                        resultLine = EvaluateExpression(line.Substring(tail + 1, head - tail - 1)); // evaluate this (without braces)
                        line = line.Remove(tail, head - tail + 1); // Remove the old part AND braces
                        line = line.Insert(tail, resultLine); // and replace by result
                    }
                    else {
                        return "";
                    }
                }
                else {
                    break;
                }
            }

            string operatorToken;
            int operatorPos = 0;
            string leftOp = "";
            string rightOp = "";
            int equatStart = 0;
            int equatEnd = 0;

            Int64 leftOpValue = 0;
            Int64 rightOpValue = 0;
            Int64 resultValue = 0;

            // Then evaluate braceless part
            while (true) {
                operatorToken = GetNextOperator(line, out operatorPos);
                if (operatorPos > 0) {
                    // Get left operand
                    tail = operatorPos - 1;

                    while (tail >= 0 && (line[tail] == ' ' || line[tail] == '\t')) {
                        tail--; // skip spaces
                    }
                    head = tail;
                    while (head >= 0 && (char.IsLetter(line[head]) || char.IsDigit(line[head]) || identChars.Contains(line[head]))) {
                        head--; // step over identifier 
                    }
                    leftOp = line.Substring(head + 1, tail - head);
                    equatStart = head + 1; // marks begin of equation

                    // Get right operand
                    tail = operatorPos + operatorToken.Length + 1;
                    while (tail < line.Length && (line[tail] == ' ' || line[tail] == '\t')) {
                        tail++; // skip spaces  
                    }
                    head = tail;
                    while (head < line.Length && (char.IsLetter(line[head]) || char.IsDigit(line[head]) || identChars.Contains(line[head]))) {
                        head++; // step over identifier
                    }
                    rightOp = line.Substring(tail, head - tail);
                    equatEnd = head; // marks begin of equation

                    // Evaluate after removing length suffixes...
                    if (!Int64.TryParse(RemoveSuffixes(leftOp), out leftOpValue)) {
                        leftOpValue = 0;
                    }
                    if (!Int64.TryParse(RemoveSuffixes(rightOp), out rightOpValue)) {
                        rightOpValue = 0;
                    }

                    if (operatorToken == "*") {
                        resultValue = leftOpValue * rightOpValue;
                    }
                    else if (operatorToken == "/") {
                        resultValue = leftOpValue / rightOpValue; // int division
                    }
                    else if (operatorToken == "+") {
                        resultValue = leftOpValue + rightOpValue;
                    }
                    else if (operatorToken == "-") {
                        resultValue = leftOpValue - rightOpValue;
                    }
                    else if (operatorToken == "<") {
                        resultValue = leftOpValue < rightOpValue ? 1 : 0;
                    }
                    else if (operatorToken == "<=") {
                        resultValue = leftOpValue <= rightOpValue ? 1 : 0;
                    }
                    else if (operatorToken == ">") {
                        resultValue = leftOpValue > rightOpValue ? 1 : 0;
                    }
                    else if (operatorToken == ">=") {
                        resultValue = leftOpValue >= rightOpValue ? 1 : 0;
                    }
                    else if (operatorToken == "==") {
                        resultValue = leftOpValue == rightOpValue ? 1 : 0;
                    }
                    else if (operatorToken == "!=") {
                        resultValue = leftOpValue != rightOpValue ? 1 : 0;
                    }
                    else if (operatorToken == "&") { // bitwise and
                        resultValue = leftOpValue > 0 && rightOpValue > 0 ? 1 : 0;
                    }
                    else if (operatorToken == "|") { // bitwise or
                        resultValue = leftOpValue > 0 || rightOpValue > 0 ? 1 : 0;
                    }
                    else if (operatorToken == "^") { // bitwise xor
                        resultValue = leftOpValue > 0 != rightOpValue > 0 ? 1 : 0;
                    }
                    else if (operatorToken == "&&" || operatorToken == "and") { // logical and
                        resultValue = leftOpValue > 0 && rightOpValue > 0 ? 1 : 0;
                    }
                    else if (operatorToken == "||" || operatorToken == "or") { // logical or
                        resultValue = leftOpValue > 0 || rightOpValue > 0 ? 1 : 0;
                    }
                    else {
                        resultValue = 0;
                    }

                    // And replace by result in string form
                    line = line.Remove(equatStart, equatEnd - equatStart);
                    line = line.Insert(equatStart, resultValue.ToString());
                }
                else {
                    break;
                }
            }
            return line;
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

        private bool SkipBraces(string line, ref int index, int step = 1) {
            int level = 0;
            while (index > 0 && index <= line.Length) {
                if (line[index] == '(') {
                    level++;
                    if (level == 0) {
                        return true;
                    }
                }
                else if (line[index] == ')') {
                    level--;
                    if (level == 0) {
                        return true;
                    }
                }
                index += step;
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
                        if (!string.IsNullOrWhiteSpace(token)) {
                            HandlePreprocessor(token);
                        }
                    }
                }
                while (!string.IsNullOrWhiteSpace(token));
                CloseInclude();
            }
        }

        public void PreprocessFile(string filename) {
            Reset();
            OpenInclude(filename);
            PreprocessBuffer();
        }

        public void Reset() {
            mIncludes.Clear();
            mResult.Clear();
            mCurrentIncludes = null;
            mBranchResults.Clear();
            ResetDefines();
        }

        private void ResetDefines() {
            // Assign hard list to soft list
            foreach (Define define in mDefines.ToList()) {
                if (!define.IsHardcoded) {
                    mDefines.Remove(define);
                }
            }
            // Assign does clear too
            mDefines.AddRange(mHardDefines); // then assign
        }

        public string GetResult() {
            return string.Join("\r\n", mResult.ToArray());
        }
    }
}
