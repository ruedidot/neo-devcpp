using DevCpp.Resources.Templates.Build;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Parser {
    class CppTokenizer {
        private static readonly HashSet<char> operatorsSet = new HashSet<char> {
            '+', '-', '/', '*', '[', ']', '=', '%', '!', '&', '|', '>', '<', '^', '!'
        };

        public struct Token {
            public string Text;
            public int Line;
        }

        private char[] mSourceCode;
        private int mCurrent;
        private int mLines;
        private int mCurrentLine;
        private List<Token> mTokens;
        private string mLastToken;

        public CppTokenizer() {
            mTokens = new List<Token>();
        }

        public List<Token> Tokens {
            get {
                return mTokens;
            }
        }

        public void Reset() {
            mTokens.Clear();
        }

        public void OpenFile(string filename) {
            if (File.Exists(filename)) {
                StreamReader reader = File.OpenText(filename);
                string content = reader.ReadToEnd();
                mSourceCode = new char[content.Length + 1];
                Array.Copy(content.ToCharArray(), mSourceCode, content.Length);
                mSourceCode[content.Length] = '\0';
                reader.Close();
            }
        }

        private void SkipToNextToken() {
            while (mSourceCode[mCurrent] == ' ' || mSourceCode[mCurrent] == '\t' || mSourceCode[mCurrent] == '\r' || mSourceCode[mCurrent] == '\n') {
                Advance();
            }
        }

        private void CountLines() {
            while (mLines < mCurrent) {
                if (mSourceCode[mLines] == '\n') {
                    mCurrentLine++;
                }
                mLines++;
            }
        }

        private void MatchChar(char c) {
            while (mSourceCode[mCurrent] != c && mSourceCode[mCurrent] != '\0') {
                mCurrent++;
            }
            mCurrent++;
        }

        private void SkipCStyleComment() {
            do {
                mCurrent++;
            }
            while (!((mSourceCode[mCurrent] == '\0') || (mSourceCode[mCurrent] == '*' && mSourceCode[mCurrent + 1] == '/')));
            if (mSourceCode[mCurrent] != '\0') {
                mCurrent += 2; //skip '*/'
            }
        }

        private void SkipSingleQuote() {
            do {
                mCurrent++;
                if (mSourceCode[mCurrent] == '\\') {
                    mCurrent += 2; // skip escaped quote
                }
            }
            while (mSourceCode[mCurrent] != '\'' && mSourceCode[mCurrent] != '\0');
            mCurrent++;
        }

        private void SkipDoubleQuotes() {
            do {
                mCurrent++;
                if (mSourceCode[mCurrent] == '\\') {
                    mCurrent += 2; // skip escaped quote
                }
            }
            while (mSourceCode[mCurrent] != '"' && mSourceCode[mCurrent] != '\0');
            mCurrent++;
        }

        private void SkipPair(char cStart, char cEnd, char[] escapeChars = null) {
            mCurrent++;

            while (mSourceCode[mCurrent] != '\0') {
                if (mSourceCode[mCurrent] == cStart) {
                    SkipPair(cStart, cEnd, escapeChars);
                }
                else if (mSourceCode[mCurrent] == cEnd) {
                    mCurrent++; // Skip over end
                    break;
                }
                else if (mSourceCode[mCurrent] == '"') {
                    if (cStart != '\'') {
                        SkipDoubleQuotes(); // don't do it inside String!
                    }
                    else {
                        mCurrent++;
                    }
                }
                else if (mSourceCode[mCurrent] == '\'') {
                    SkipSingleQuote();
                }
                else if (mSourceCode[mCurrent] == '/') {
                    if (mSourceCode[mCurrent + 1] == '/') {
                        SkipToEOL();
                    }
                    else if (mSourceCode[mCurrent + 1] == '*') {
                        SkipCStyleComment(); // Skips over */
                    }
                    else {  
                        mCurrent++;
                    }
                }
                else if (escapeChars != null && escapeChars.Contains(mSourceCode[mCurrent])) {
                    return;
                }
                else {
                    mCurrent++;
                }
            }
        }

        private void SkipToEOL() {

            while (!(mSourceCode[mCurrent] == '\r' || mSourceCode[mCurrent] == '\n') && (mSourceCode[mCurrent] != '\0')) {
                if ((mSourceCode[mCurrent] == '/') && (mSourceCode[mCurrent + 1] == '*')) {
                    SkipCStyleComment();
                }
                else {
                    mCurrent++;
                }
            }

            bool SplitLine = (mSourceCode[mCurrent - 1] == '\\') && (mSourceCode[mCurrent] == '\r' || mSourceCode[mCurrent] == '\n');
            while (mSourceCode[mCurrent] == '\r' || mSourceCode[mCurrent] == '\n') {
                mCurrent++;
            }

            if (SplitLine) {
                SkipToEOL(); //recurse        
            }
        }

        private void SkipSplitLine() {
            mCurrent++;
            while (mSourceCode[mCurrent] == '\r' || mSourceCode[mCurrent] == '\r') {
                mCurrent++;
            }
        }

        private void SkipAssignment() {
            do {
                switch (mSourceCode[mCurrent]) {
                    case '(':
                        SkipPair('(', ')');
                        break;
                    case '"':
                        SkipDoubleQuotes();
                        break;
                    case '\'':
                        SkipSingleQuote();
                        break;
                    case '{':
                        SkipPair('{', '}'); // support struct initializers
                        break;
                    case '/':
                        if (mSourceCode[mCurrent + 1] == '/') {
                            SkipToEOL();
                        }
                        else if (mSourceCode[mCurrent + 1] == '*') {
                            SkipCStyleComment();
                        }
                        else {
                            mCurrent++;
                        }
                        break;
                    default:
                        mCurrent++;
                        break;
                }
            }
            while (mSourceCode[mCurrent] != ',' && mSourceCode[mCurrent] != ';' && mSourceCode[mCurrent] != ')' && mSourceCode[mCurrent] != '}' && mSourceCode[mCurrent] != '\0');
        }

        private void Advance() {
            switch (mSourceCode[mCurrent]) {
                case '\'':
                    SkipSingleQuote();
                    break;
                case '"':
                    SkipDoubleQuotes();
                    break;
                case '/':
                    switch (mSourceCode[mCurrent + 1]) {
                        case '*':
                            SkipCStyleComment();
                            break;
                        case '/':
                            SkipToEOL();
                            break;
                        case '=':
                            SkipAssignment();
                            break;
                        default:
                            mCurrent++;
                            break;
                    }
                    break;
                case '=':
                    SkipAssignment();
                    break;
                case '&':
                case '*':
                case '!':
                case '|':
                case '+':
                case '-':
                case '~':
                    if (mSourceCode[mCurrent + 1] == '=') {
                        SkipAssignment();
                    }
                    else {
                        mCurrent++;
                    }
                    break;
                case '\\':
                    if (mSourceCode[mCurrent + 1] == '\r' || mSourceCode[mCurrent + 1] == '\n') {
                        SkipSplitLine();
                    }
                    else {
                        mCurrent++;
                    }
                    break;
                default:
                    mCurrent++;
                    break;
            }
        }

        private string GetNumber() {
            int offset = mCurrent;

            char c = mSourceCode[mCurrent];
            if (Char.IsDigit(c)) {
                c = Char.ToLower(mSourceCode[mCurrent]);
                while (Char.IsDigit(c) || c == 'a' || c == 'b' || c == 'c' || c == 'd' || c == 'e' || c == 'f') {
                    Advance();
                    c = Char.ToLower(mSourceCode[mCurrent]);
                }
            }

            char[] tmp = new char[mCurrent - offset];
            if (offset != mCurrent) {
                Array.Copy(mSourceCode, offset, tmp, 0, mCurrent - offset);
                if (mSourceCode[mCurrent] == '.') {
                    Array.Resize(ref tmp, tmp.Length + 1);
                    Array.Copy(mSourceCode, mCurrent, tmp, tmp.Length - 1, 1);
                }
                return new string(tmp);//
            }
            return "";
        }

        private void SkipTemplateArgs() {
            int start = mCurrent;
            if (mSourceCode[mCurrent] != '<') {
                return;
            }
            SkipPair('<', '>', new char[] { '{', '}', ';' });

            // if we failed, return to where we came from
            if (mSourceCode[mCurrent - 1] != '>') {
                mCurrent = start;
            }
        }

        private string GetWord(bool skipParenthesis = false, bool skipArray = false, bool skipBlock = false) {
            //char[] result = new char[MAX_TOKEN_SIZE];
            string result = string.Empty;

            // Skip spaces
            SkipToNextToken();

            // Get next word...
            int offset = mCurrent;

            bool CurrentWordEquals(string text) {
                if (mCurrent - offset == text.Length && mSourceCode.Skip(offset).Take(mCurrent - offset).ToString().Equals(text)) {
                    return true;
                }
                return false;
            };

            // Copy the word ahead of us
            while (Char.IsLetterOrDigit(mSourceCode[mCurrent]) || mSourceCode[mCurrent] == '_' || mSourceCode[mCurrent] == '*' || mSourceCode[mCurrent] == '&' || mSourceCode[mCurrent] == '~') {
                mCurrent++;
            }

            // Append the operator characters and argument list to the operator word
            if (CurrentWordEquals("operator")) {
                // Spaces between 'operator' and the operator itself are allowed
                while (char.IsWhiteSpace(mSourceCode[mCurrent])) {
                    mCurrent++;
                }
                // Find end of operator
                while (operatorsSet.Contains(mSourceCode[mCurrent])) {
                    mCurrent++;
                }
            }

            // We found a word...
            if (offset != mCurrent) {
                char[] tmp = new char[mCurrent - offset];
                Array.Copy(mSourceCode, offset, tmp, 0, mCurrent - offset);
                result += new string(tmp);

                // Skip whitespace
                SkipToNextToken();

                int tmp2;
                // Skip template contents, but keep template variable types
                if (mSourceCode[mCurrent] == '<') {
                    offset = mCurrent;
                    SkipTemplateArgs();
                }
                else if (skipArray && mSourceCode[mCurrent] == '[') {
                    do {
                        offset = mCurrent;
                        tmp2 = 1;

                        do {
                            do {
                                mCurrent++;
                                if (mSourceCode[mCurrent] == '[') {
                                    tmp2++;
                                }
                            }
                            while (mSourceCode[mCurrent] != ']' && mSourceCode[mCurrent] != '\0' && mSourceCode[mCurrent] != '\r' && mSourceCode[mCurrent] != '\n');
                            tmp2--;
                        }
                        while (tmp2 > 0);
                        mCurrent++;
                        Array.Resize(ref tmp, tmp.Length + (mCurrent - offset));
                        Array.Copy(mSourceCode, offset, tmp, tmp.Length - (mCurrent - offset), mCurrent - offset);
                        //Array.Copy(mSourceCode, offset, tmp, tmp.Length, mCurrent - offset);
                        // CatString(Result, Offset, pCurrent - Offset);
                        result = new string(tmp);
                        SkipToNextToken();
                        
                    } while (mSourceCode[mCurrent] == '['); // maybe multi-dimension array
                }
                else if (skipBlock && mSourceCode[mCurrent] == '{') {
                    SkipPair('{', '}');
                    SkipToNextToken();
                }

                // Keep parent/child operators
                if (mSourceCode[mCurrent] == '.') {
                    // CatString(Result, pCurrent, 1);
                    // OldLength:= Length(Dest);
                    // SetLength(Dest, Length(Dest) + Count);
                    // StrLCopy(@Dest[OldLength + 1], Source, Count);

                    result += ".";
                    mCurrent++;
                }
                else if (mSourceCode[mCurrent] == '-' && mSourceCode[mCurrent + 1] == '>') {
                    // CatString(Result, pCurrent, 2);
                    result += "->";
                    mCurrent += 2;
                }
                else if (mSourceCode[mCurrent] == ':' && mSourceCode[mCurrent + 1] == ':') {
                    // CatString(Result, pCurrent, 2);
                    result += "::";
                    mCurrent += 2;

                    // Append next token to this one
                    string s = GetWord(skipParenthesis, skipArray, skipBlock);
                    result += s;
                    // CatString(Result, PChar(S), Length(S));
                }
            }
            else {
                return "";
            }
            return result;
            
            /*
            bool Done = false;
            int AssignPos;
            char[] localOutput = new char[MAX_TOKEN_SIZE];

            try {
                do {
                    while (Char.IsLetterOrDigit(mSourceCode[mCurrent]) || mSourceCode[mCurrent] == '_' || mSourceCode[mCurrent] == '*' || mSourceCode[mCurrent] == '&' || mSourceCode[mCurrent] == '~') {
                        Advance();
                    }

                    if (mCurrent - offset >= 8 && mSourceCode.Skip(offset).Take(mCurrent - offset).ToString().Equals("operator")) {
                        if (mSourceCode[mCurrent] == '+' || mSourceCode[mCurrent] == '-' || mSourceCode[mCurrent] == '/' || mSourceCode[mCurrent] == '*' || mSourceCode[mCurrent] == '[') {
                            mCurrent++;
                            if (mSourceCode[mCurrent] == '(') {
                                SkipPair('(', ')');
                            }
                        }
                        Advance();
                        Done = false;
                    }
                    else {
                        Done = true;
                    }
                }
                while (!Done);
            }
            catch (IndexOutOfRangeException ioore) {
                Console.WriteLine(ioore);
            }

            int backup = mCurrent;
            while (Char.IsWhiteSpace(mSourceCode[backup]) || mSourceCode[backup] == '\t') {
                backup++;
            }

            if ((mSourceCode[backup] == '<' && mSourceCode[backup + 1] == '<') || (mSourceCode[backup] == '>' && mSourceCode[backup + 1] == '>')) {
                // skip to ;
                do {
                    backup++;
                    if (mSourceCode[backup] == '"') {
                        mCurrent = backup;
                        SkipDoubleQuotes();
                        backup = mCurrent;
                    }
                }
                while (mSourceCode[backup] != ';' && mSourceCode[backup] != '\0');
                mCurrent = backup;
            }
            else if (mSourceCode[mCurrent] == '<') // check for <...> values (templates, lists, etc)
            {
                backup = mCurrent;
                do {
                    backup++;
                    if (mSourceCode[backup] == '<') // recursive template<>
                    {
                        mCurrent = backup;
                        SkipPair('<', '>');
                        backup = mCurrent; // update current
                    }
                }
                while (mSourceCode[backup] != '>' && mSourceCode[backup] != ';' && mSourceCode[backup] != '{' && mSourceCode[backup] != '}' && mSourceCode[backup] != '(' && mSourceCode[backup] != ')' && mSourceCode[backup] != '.' && mSourceCode[backup] != '\0');
                if (mSourceCode[backup] == '>') // got it!
                {
                    mCurrent = backup + 1;
                }
            }

            if (offset != mCurrent) {
                Array.Copy(mSourceCode, offset, localOutput, 0, mCurrent - offset);
                Array.Resize(ref localOutput, mCurrent - offset);
                // check for operator functions (look above too)
                // we separate the args from the func name (only for operators - for other funcs it's done automatically)
                AssignPos = localOutput.ToString().IndexOf('(');
                if (AssignPos != -1 && mCurrent - offset >= 8 && "operator".Equals(new string(mSourceCode).Substring(offset, 8))) {
                    AssignPos = '\0';
                    //pCurrent = offset + (AssignPos - localOutput);
                    bSkipArray = false;
                }
                // if it contains assignment, remove it
                else {
                    AssignPos = localOutput.ToString().IndexOf('=');
                    if (AssignPos != -1) {
                        AssignPos = '\0';
                    }

                    // we want it
                    SkipToNextToken();
                    if (bSkipArray && mSourceCode[mCurrent] == '[') {
                        do {
                            offset = mCurrent;
                            tmp = 1;
                            do {
                                do {
                                    mCurrent++;
                                    if (mSourceCode[mCurrent] == '[') {
                                        tmp++;
                                    }
                                }
                                while (mSourceCode[mCurrent] != '\0' && mSourceCode[mCurrent] != ']' && mSourceCode[mCurrent] != '\r' && mSourceCode[mCurrent] != '\n');
                                tmp--;
                            }
                            while (tmp != 0);
                            mCurrent++;
                            // SkipPair('[', ']');

                            Array.Resize(ref localOutput, localOutput.Length + (mCurrent - offset));
                            Array.Copy(mSourceCode, offset, localOutput, localOutput.Length - (mCurrent - offset), mCurrent - offset);
                            //StrLCat(StrEnd(localOutput), offset, pCurrent - offset);
                            SkipToNextToken();
                        }
                        while (mSourceCode[mCurrent] == '['); // maybe multi-dimension array
                    }
                    else if (bSkipBlock && mSourceCode[mCurrent] == '{') {
                        SkipPair('{', '}');
                        SkipToNextToken();
                    }

                    if (mSourceCode[mCurrent] == '.') // keep '.' for class-members
                    {
                        Array.Resize(ref localOutput, localOutput.Length + 1);
                        Array.Copy(mSourceCode, mCurrent, localOutput, localOutput.Length - 1, 1);
                        //StrLCat(StrEnd(localOutput), pCurrent, 1);
                    }
                    else if (mSourceCode[mCurrent] == '-' && mSourceCode[mCurrent + 1] == '>') // keep '->' for members
                    {
                        Array.Resize(ref localOutput, localOutput.Length + 2);
                        Array.Copy(mSourceCode, mCurrent, localOutput, localOutput.Length - 2, 2);
                        //StrLCat(StrEnd(localOutput), pCurrent, 2);
                        mCurrent += 2;
                    }
                    else if (mSourceCode[mCurrent] == ':' && mSourceCode[mCurrent + 1] == ':') // keep '::'
                    {
                        Array.Resize(ref localOutput, localOutput.Length + 2);
                        Array.Copy(mSourceCode, mCurrent, localOutput, localOutput.Length - 2, 2);
                        mCurrent += 2; // there are 2 ':'!
                        string pChar = GetWord(bSkipParenthesis, bSkipArray, bSkipBlock);

                        Array.Resize(ref localOutput, localOutput.Length + pChar.Length);
                        Array.Copy(pChar.ToCharArray(), 0, localOutput, localOutput.Length - pChar.Length, pChar.Length);
                    }
                    return new string(localOutput);
                }
            }
            else {
                return "";
            }
            return "";
            */
        }

        private string GetPreprocessor() {
            int offset = mCurrent;
            SkipToEOL();
            char[] tmp = new char[mCurrent - offset];
            Array.Copy(mSourceCode, offset, tmp, 0, mCurrent - offset);
            return new string(tmp);
        }

        private string GetArguments() {
            int offset = mCurrent;
            SkipPair('(', ')');

            char[] tmp = new char[mCurrent - offset];
            Array.Copy(mSourceCode, offset, tmp, 0, mCurrent - offset);
            string result = SimplifyArgs(new string(tmp));

            if (mSourceCode[mCurrent] == '.' || (mSourceCode[mCurrent] == '-' && mSourceCode[mCurrent + 1] == '>')) { // skip '.' and '->
                char c = mSourceCode[mCurrent];
                while (c != '(' && c != ';' && c != '{' && c != '}' && c != ')' && c != '\0' && c != '\t' && c != ' ' && c != '\r' && c != '\n') {
                    mCurrent++;
                    c = mSourceCode[mCurrent];
                }
            }
            SkipToNextToken();
            return result;
        }

        private string SimplifyArgs(string arguments) {

            void FormatSpacesAround(int index, int insertCount) {
                int head;
                int insertIndex = index + 1;

                // Remove all before
                if (index > 0) {
                    head = index;
                    while (head > 0 && char.IsWhiteSpace(arguments[head])) {
                        head--;
                    }
                    if (head - 1 > 0 && (head + 1 < arguments.Length && char.IsWhiteSpace(arguments[head + 1]))) {
                        arguments = arguments.Remove(head, index - head);
                        // update insert index due to removal
                        insertIndex -= index - head;
                    }
                }

                // Remove all after
                if (index + 1 < arguments.Length) {
                    head = index + 1;
                    while (head < arguments.Length && char.IsWhiteSpace(arguments[head])) {
                        head++;
                    }
                    if (head - 1 < arguments.Length && char.IsWhiteSpace(arguments[head - 1])) {
                        arguments = arguments.Remove(index + 1, head - index - 1);
                    }
                }

                // Insert at starting position
                if (insertCount > 0) {
                    arguments = arguments.Insert(insertIndex, new string(' ', insertCount));
                }
            }

            // Format so that string that comes out is formatted as (int a, int b, int c)
            if (arguments.Length == 0) {
                return arguments;
            }

            // Remove at starting brace
            FormatSpacesAround(0, 0);

            int searchStart = 1;
            while (true) {
                int commaPos = arguments.IndexOf(",", searchStart);
                if (commaPos == -1) {
                    break;
                }
                else {
                    FormatSpacesAround(commaPos, 1);
                    searchStart = commaPos + 1;
                }
            }

            // Remove at ending brace
            FormatSpacesAround(arguments.Length -1, 0);
            return arguments;
        }

        private bool IsWord() {
            char c = mSourceCode[mCurrent];
            return Char.IsLetter(c) || c == '_' || c == '*' || c == '&' || c == '~';
        }

        private bool IsNumber() {
            char c = mSourceCode[mCurrent];
            return Char.IsDigit(c);
        }

        private bool IsPreprocessor() {
            return mSourceCode[mCurrent] == '#';
        }

        private bool IsArguments() {
            return mSourceCode[mCurrent] == '(';
        }

        public string GetNextToken(bool skipParenthesis = false, bool skipArray = false, bool skipBlock = false) {
            bool done = false;
            string result = "";
            do {
                SkipToNextToken();
                if (mSourceCode[mCurrent] == '\0') {
                    break;
                }
                if (IsPreprocessor()) {
                    CountLines();
                    result = GetPreprocessor(); // don't count preprocessor lines
                    if (result.StartsWith("#include")) {
                        if (result.LastIndexOf(":") >= 0) {
                            mCurrentLine = Int32.Parse(result.Substring(result.LastIndexOf(":") + 1).TrimStart()) - 1;
                        }
                    }
                    done = !string.IsNullOrEmpty(result);
                }
                else if (IsForInit()) {
                    CountLines();
                    result = GetForInit();
                    done = !string.IsNullOrEmpty(result);
                }
                else if (IsArguments()) {
                    CountLines();
                    result = GetArguments();
                    done = !string.IsNullOrEmpty(result);
                }
                else if (IsWord()) {
                    CountLines();
                    result = GetWord(false, skipArray, skipBlock);
                    done = !string.IsNullOrEmpty(result);
                }
                else if (IsNumber()) {
                    CountLines();
                    result = GetNumber();
                    done = !string.IsNullOrEmpty(result);
                }
                else {
                    if (mSourceCode[mCurrent] == '\0') {
                        done = true;
                    }
                    switch (mSourceCode[mCurrent]) {
                        case '/':
                            switch (mSourceCode[mCurrent + 1]) {
                                case '*':
                                    SkipCStyleComment();
                                    break;
                                case '/':
                                    SkipToEOL();
                                    break;
                                default:
                                    Advance();
                                    break;
                            }
                            break;
                        case '{':
                        case '}':
                        case ';':
                        case ',':
                        case ':': // Just return the brace or the ';'
                            CountLines();
                            result = mSourceCode[mCurrent].ToString();
                            Advance();
                            done = true;
                            break;
                        case '>': // Keep stream operators
                            if (mSourceCode[mCurrent + 1] == '>') {
                                CountLines();
                                result = ">>";
                                Advance();
                                done = true;
                            }
                            else {
                                Advance();
                            }
                            break;
                        case '<':
                            if (mSourceCode[mCurrent + 1] == '<') {
                                CountLines();
                                result = "<<";
                                Advance();
                                done = true;
                            }
                            else {
                                Advance();
                            }
                            break;
                        default:
                            Advance();
                            break;
                    }
                }
            }
            while (done == false);
            return result;
        }

        private string GetForInit() {
            int startOffset = mCurrent;

            // Step into the init statement
            mCurrent++;

            string s;
            // Process until ; or end of file
            do {
                s = GetNextToken(true, true, false);
                Simplify(ref s);
                if (!string.IsNullOrWhiteSpace(s)) {
                    AddToken(s, mCurrentLine);
                }
            }
            while (!string.IsNullOrWhiteSpace(s) && !s.Equals(";"));

            // Skip to end of for loop
            mCurrent = startOffset;
            SkipPair('(', ')');
            return "";
        }

        private void Simplify(ref string output) {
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

            // Remove C++ style comments
            while (true) {
                int delimPosFrom = output.IndexOf("//");
                if (delimPosFrom != -1) {
                    int delimPosTo = output.IndexOf("\n", delimPosFrom);
                    if (delimPosTo != -1)
                        output = output.Remove(delimPosFrom, delimPosTo - delimPosFrom + 2);
                    else
                        break; // invalid syntax. ignore
                }
                else
                    break;
            }

            // Remove newlines in concatenated expressions
            output = output.Replace("\r", "").Replace("\n", "").Replace("\\\r", "").Replace("\\\n", "");
            output = output.Trim(); // removes spaces between # and the first word
        }

        private void AddToken(string token, int line) {
            mTokens.Add(new Token() { Text = token, Line = line });
        }

        private bool IsForInit() {
            return mSourceCode[mCurrent] == '(' && mLastToken.Equals("for");
        }

        private string Simplify(string token) {
            // Remove C-style comments
            while (true) {
                int delimPosFrom = token.IndexOf("/*");
                if (delimPosFrom != -1) {
                    int delimPosTo = token.IndexOf("*/", delimPosFrom);
                    if (delimPosTo != -1)
                        token = token.Remove(delimPosFrom, delimPosTo - delimPosFrom + 2);
                    else
                        break; // invalid syntax. ignore
                }
                else
                    break;
            }

            // Remove C++ style comments
            while (true) {
                int delimPosFrom = token.IndexOf("//");
                if (delimPosFrom != -1) {
                    int delimPosTo = token.IndexOf("\n", delimPosFrom);
                    if (delimPosTo != -1)
                        token = token.Remove(delimPosFrom, delimPosTo - delimPosFrom + 1);
                    else
                        break; // invalid syntax. ignore
                }
                else
                    break;
            }

            token = token.Replace('\r', ' ');
            token = token.Replace('\n', ' ');
            token = token.Replace('\t', ' ');
            token = token.TrimEnd();
            token = token.TrimStart();

            return token;
        }

        public void Tokenize(string content) {
            string token = string.Empty;
            mLastToken = string.Empty;
            bool skipBlocks = false;

            mSourceCode = new char[content.Length + 1];
            Array.Copy(content.ToCharArray(), mSourceCode, content.Length);
            //mSourceCode[content.Length] = '\0';


            Reset();

            mCurrent = 0;
            mLines = 0;
            mCurrentLine = 0;

            do {
                mLastToken = token;
                token = GetNextToken(true, true, skipBlocks);
                //Debug.WriteLine("token=" + token);
                token = Simplify(token);
                if (!string.IsNullOrWhiteSpace(token)) {
                    mTokens.Add(new Token { Text = token, Line = mCurrentLine });
                }
            }
            while (!string.IsNullOrWhiteSpace(token));
            mTokens.Add(new Token { Text = "\0", Line = mCurrentLine });
        }
    }
}
