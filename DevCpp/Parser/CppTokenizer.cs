using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Parser {
    class CppTokenizer {
        private const int MAX_TOKEN_SIZE = 32768;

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
            /*
            while (char.IsWhiteSpace(mSourceCode[mCurrent])) {
                Advance();
            }
            */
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
        }

        private void SkipDoubleQuotes() {
            do {
                mCurrent++;
                if (mSourceCode[mCurrent] == '\\') {
                    mCurrent += 2; // skip escaped quote
                }
            }
            while (mSourceCode[mCurrent] != '"' && mSourceCode[mCurrent] != '\0');
        }

        private void SkipPair(char cStart, char cEnd) {
            do {
                mCurrent++;
                if (mSourceCode[mCurrent] == '\0') {
                    break;
                }
                if (mSourceCode[mCurrent] == cStart) {
                    SkipPair(cStart, cEnd);
                }
                if (mSourceCode[mCurrent] == cEnd) {
                    break;
                }
                switch (mSourceCode[mCurrent]) {
                    case '"':
                        if (cStart != '\'') {
                            SkipDoubleQuotes();
                        }
                        break;
                    case '\'':
                        SkipSingleQuote();
                        break;
                    case '/':
                        if (mSourceCode[mCurrent + 1] == '/') {
                            SkipToEOL();
                        }
                        else if (mSourceCode[mCurrent + 1] == '*') {
                            SkipCStyleComment();
                        }
                        break;
                }
            }
            while (mSourceCode[mCurrent] != cEnd && mSourceCode[mCurrent] != '\0');
            Advance();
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
                mCurrent++;
                if (mSourceCode[mCurrent] == '(') {
                    SkipPair('(', ')');
                }
                else if (mSourceCode[mCurrent] == '"') {
                    SkipDoubleQuotes();
                }
                else if (mSourceCode[mCurrent] == '\'') {
                    SkipSingleQuote();
                }
                else if (mSourceCode[mCurrent] == '/') {
                    if (mSourceCode[mCurrent + 1] == '/') {
                        SkipToEOL();
                    }
                    else if (mSourceCode[mCurrent + 1] == '*') {
                        SkipCStyleComment();
                    }
                }
            }
            while (mSourceCode[mCurrent] != ',' && mSourceCode[mCurrent] != ';' && mSourceCode[mCurrent] != ')' &&
                mSourceCode[mCurrent] != '{' && mSourceCode[mCurrent] != '}' && mSourceCode[mCurrent] != '\0');
        }

        private void Advance(bool bPerformChecks = true) {
            mCurrent++;
            if (mSourceCode[mCurrent] != '\0' && bPerformChecks) {
                if (mSourceCode[mCurrent] == '\'' || mSourceCode[mCurrent] == '"') {
                    mCurrent++;
                    MatchChar(mSourceCode[mCurrent - 1]);
                }
                else if (mSourceCode[mCurrent] == '/') {
                    if (mSourceCode[mCurrent + 1] == '*') {
                        SkipCStyleComment();
                    }
                    else if (mSourceCode[mCurrent + 1] == '/') {
                        SkipToEOL();
                    }
                }
                else if (mSourceCode[mCurrent] == '=') {
                    SkipAssignment();
                }
                else if (mSourceCode[mCurrent] == '&' || mSourceCode[mCurrent] == '*' || mSourceCode[mCurrent] == '!' || mSourceCode[mCurrent] == '|' || mSourceCode[mCurrent] == '+' || mSourceCode[mCurrent] == '-') {
                    if (mSourceCode[mCurrent + 1] == '=') {
                        SkipAssignment();
                    }
                }
                else if (mSourceCode[mCurrent] == '\\') {
                    if (mSourceCode[mCurrent + 1] == '\r' || mSourceCode[mCurrent + 1] == '\n') {
                        SkipSplitLine();
                    }
                }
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

        private string GetWord(bool bSkipParenthesis = false, bool bSkipArray = false, bool bSkipBlock = false) {
            bool Done = false;
            int AssignPos;
            int tmp;
            char[] localOutput = new char[MAX_TOKEN_SIZE];

            SkipToNextToken();
            int offset = mCurrent;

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
            if (mCurrent - offset > MAX_TOKEN_SIZE) {
                return "";
            }
            char[] tmp = new char[mCurrent - offset];
            Array.Copy(mSourceCode, offset, tmp, 0, mCurrent - offset);

            if (mSourceCode[mCurrent] == '.' || (mSourceCode[mCurrent] == '-' && mSourceCode[mCurrent + 1] == '>')) {
                char c = mSourceCode[mCurrent];
                while (c != '(' && c != ';' && c != '{' && c != '}' && c != ')' && c != '\0' && c != '\t' && c != ' ' && c != '\r' && c != '\n') {
                    mCurrent++;
                    c = mSourceCode[mCurrent];
                }
            }
            SkipToNextToken();
            return new string(tmp);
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

        public string GetNextToken(bool bSkipParenthesis = false, bool bSkipArray = false, bool bSkipBlock = false) {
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
                            mCurrentLine = Int32.Parse(result.Substring(result.LastIndexOf(":") + 1).TrimStart()); // -1?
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
                    return GetArguments();
                }
                else if (IsWord()) {
                    CountLines();
                    return GetWord(false, bSkipArray, bSkipBlock);
                }
                else if (IsNumber()) {
                    CountLines();
                    return GetNumber();
                }
                else {
                    if (mSourceCode[mCurrent] == '\0') {
                        done = true;
                    }
                    else if (mSourceCode[mCurrent] == '/') {
                        if (mSourceCode[mCurrent + 1] == '*') {
                            SkipCStyleComment();
                        }
                        else if (mSourceCode[mCurrent + 1] == '/') {
                            SkipToEOL();
                        }
                        else {
                            Advance();
                        }
                    }
                    else if (mSourceCode[mCurrent] == '{' || mSourceCode[mCurrent] == '}' || mSourceCode[mCurrent] == ';' || mSourceCode[mCurrent] == ',' || mSourceCode[mCurrent] == ':') {
                        CountLines();
                        string token = mSourceCode[mCurrent].ToString();
                        Advance();
                        done = true;
                        return token;
                    }
                    else {
                        Advance();
                    }
                }
            }
            while (done == false);
            return "";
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
                if (s != null) {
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
            Token tokenObj = new Token();
            tokenObj.Text = token;
            tokenObj.Line = line;
            mTokens.Add(tokenObj);
        }

        private bool IsForInit() {
            return mSourceCode[mCurrent] == '(' && mLastToken.Equals("for");
        }

        private string PostProcessToken(string token) {
            token = token.Replace('\r', ' ');
            token = token.Replace('\n', ' ');
            token = token.Replace('\t', ' ');
            token = token.TrimEnd();
            token = token.TrimStart();

            if (!string.IsNullOrEmpty(token) && token.Length > 2 && token[0] == '(' && token[token.Length - 1] == ')') {
                token = string.Join(" ", token.Substring(1, token.Length - 2).Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
                token = "(" + token + ")";
            }

            //str = Simplify(str);
            return token;
        }

        public void Tokenize(string content) {
            string token = string.Empty;
            string lastToken = string.Empty;
            bool skipBlocks = false;

            mSourceCode = new char[content.Length + 1];
            Array.Copy(content.ToCharArray(), mSourceCode, content.Length);
            //mSourceCode[content.Length] = '\0';


            Reset();

            mCurrent = 0;
            mLines = 0;
            mCurrentLine = 1;

            do {
                lastToken = token;
                token = GetNextToken(true, true, skipBlocks);
                //Console.WriteLine("token=" + token);
                token = PostProcessToken(token);
                if (!token.Equals("")) {
                    mTokens.Add(new Token { Text = token, Line = mCurrentLine });
                }
            }
            while (!token.Equals(""));
            mTokens.Add(new Token { Text = "\0", Line = mCurrentLine });
        }
    }
}
