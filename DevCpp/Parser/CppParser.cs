using DevCpp.Utils;
using ScintillaNET;
using Sentry;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using Extensions = DevCpp.Utils.Extensions;

namespace DevCpp.Parser {
    class CppParser {

        // Define a set of C++ keywords
        private static readonly HashSet<string> keywords = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
            "break", "case", "catch",
            "const",
            "continue", "default", "delete", "do", "else",
            "export", "extern", "for", "friend", "if",
            "new",

            "return", "static",
            "switch", "throw", "try",
            "using", "virtual", "while"
        };

        private static readonly HashSet<string> scopeKeywords = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
            "public", "published", "protected", "private", "__public", "__published", "__protected", "__private"
        };

        private static readonly HashSet<char> variableDelimiters = new HashSet<char>() {
            ',', ';', ':', '{', '}', '!', '/', '+', '-'
        };

        private static readonly Dictionary<string, StatementClassScopeTypeEnum> scopeMap = new Dictionary<string, StatementClassScopeTypeEnum>(StringComparer.OrdinalIgnoreCase) {
            { "public", StatementClassScopeTypeEnum.Public },
            { "__public", StatementClassScopeTypeEnum.Public },
            { "published", StatementClassScopeTypeEnum.Published },
            { "__published", StatementClassScopeTypeEnum.Published },
            { "private", StatementClassScopeTypeEnum.Private },
            { "__private", StatementClassScopeTypeEnum.Private },
            { "protected", StatementClassScopeTypeEnum.Protected },
            { "__protected", StatementClassScopeTypeEnum.Protected }
        };

        public delegate void Parsing(string filename, int progress);
        public event Parsing ParsingEvent;

        private List<OutStandingTypedefStruct> mOutstandingTypedefs = new List<OutStandingTypedefStruct>();
        private CppTokenizer mTokenizer = new CppTokenizer();

        private int mIndex;
        private int mBaseIndex;
        private int mLevel;
        private int mInClass;
        private int mNextId;
        private bool mIsHeader;
        private int mLastId;
        bool mVisible;
        private string mCurrentFile = string.Empty;

        private List<int> mSkipList = new List<int>();
        private List<List<Statement>> mCurrentClass = new List<List<Statement>>();
        private List<Statement> mPendingDeclarations = new List<Statement>();
        private List<int> mCurrentClassLevel = new List<int>();
        List<string> fScannedFiles = new List<string>();
        List<string> fFilesToScan = new List<string>();
        List<string> mIncludePaths = new List<string>();
        List<string> fProjectIncludePaths = new List<string>();
        private List<Statement> mStatements = new List<Statement>();
        private List<Include> mIncludes = new List<Include>();

        private string fProjectDir;
        private StatementClassScopeTypeEnum mClassScope;
        private StatementTypeEnum fLastStatementKind;

        struct OutStandingTypedefStruct {
            public string _WaitForTypeDef;
            public int _ExistingId;
        }

        public CppParserCache Cache {
            get {
                return new CppParserCache() { Statements = mStatements };
            }
        }

        private int CheckForOutstandingTypedef(string value) {
            int i = 0;
            int result = -1;
            while (i < mOutstandingTypedefs.Count) {
                if (mOutstandingTypedefs[i]._WaitForTypeDef == value) {
                    result = mOutstandingTypedefs[i]._ExistingId;
                    // delete it too!
                    mOutstandingTypedefs.RemoveAt(i);
                    break;
                }
                i++;
            }
            return result;
        }

        private bool CheckForScopeDeclaration(int index) {
            if (index >= mTokenizer.Tokens.Count - 1)
                return false;

            var scopeDeclKeywords = new[]
            {
                "public", "published", "protected", "private",
                "__public", "__published", "__protected", "__private"
            };

            return scopeDeclKeywords.Contains(mTokenizer.Tokens[index].Text);
        }

        private void SetInheritance(int index, Statement classStatement) {
            List<string> classes = new List<string>();

            // Assemble a list of statements in text form we inherit from
            do {
                if (!CheckForScopeDeclaration(index)) {
                    if (mTokenizer.Tokens[index].Text[0] != ',' && mTokenizer.Tokens[index].Text[0] != ':' && mTokenizer.Tokens[index].Text[0] != '(') {
                        classes.Add(mTokenizer.Tokens[index].Text);
                    }
                }
                index++;
            }
            while (mTokenizer.Tokens[index].Text[0] != '{' && mTokenizer.Tokens[index].Text[0] != ';' && mTokenizer.Tokens[index].Text[0] != '\0');

            // Clear it. Assume it is assigned
            classStatement.InheritsFrom.Clear();

            // Get their Statements
            foreach (string clazz in classes) {
                // Find the corresponding Statements
                Statement statement = mStatements.FirstOrDefault(s => s.Command == clazz && s.StatementType == StatementTypeEnum.Class);
                if (statement != null) {
                    classStatement.InheritsFrom.Add(statement);
                }
            }
        }

        private void SetClassLevel(Statement statement = null) {
            if (statement == null) {
                mClassScope = StatementClassScopeTypeEnum.None;
            }
            else if (statement.StatementType == StatementTypeEnum.Class) {
                mClassScope = StatementClassScopeTypeEnum.Private;
            }
            else {
                mClassScope = StatementClassScopeTypeEnum.Public;
            }
        }

        private void SetMultiClassLevel(List<Statement> statements) {
            Statement statement = null;

            // Add list to list
            List<Statement> cloneList = new List<Statement>(statements);
            mCurrentClass.Add(cloneList);

            // Check scope of first one
            if (statements.Count > 0) {
                statement = statements[0];
            }
            else {
                statement = null;
            }

            // Set new scope
            if (statement == null) {
                mClassScope = StatementClassScopeTypeEnum.None;
            }
            else if (statement.StatementType == StatementTypeEnum.Class) {
                mClassScope = StatementClassScopeTypeEnum.Private;
            }
            else {
                mClassScope = StatementClassScopeTypeEnum.Public;
            }
        }

        private void RemoveClassLevel() {
            if (mCurrentClass.Count == 0) {
                return;
            }

            mCurrentClass.RemoveAt(mCurrentClass.Count - 1);

            List<Statement> currentLevel = GetCurrentClassLevel();
            if (currentLevel == null) {
                mClassScope = StatementClassScopeTypeEnum.None;
            }
            else {
                Statement currentClass = GetLastCurrentClass();
                if (currentClass == null && currentClass.StatementType == StatementTypeEnum.Class) {
                    mClassScope = StatementClassScopeTypeEnum.Private;
                }
                else {
                    mClassScope = StatementClassScopeTypeEnum.Public;
                }
            }
        }


        /*
        private void SetCurrentClass(int id) {
            if (mCurrentClass.Count > 0) {
                if (mCurrentClass[mCurrentClass.Count - 1] != id) {
                    mCurrentClass.Add(id);
                    mCurrentClassLevel.Add(mLevel);
                    mClassScope = StatementClassScopeTypeEnum.Public;
                }
            }
            else {
                mCurrentClass.Add(id);
                mCurrentClassLevel.Add(mLevel);
                mClassScope = StatementClassScopeTypeEnum.Public;
            }
        }
        */

        private int SkipBraces(int startAt) {
            int i;
            if (mTokenizer.Tokens[startAt].Text[0].Equals('{')) {
                i = 1;
                do {
                    startAt++;
                    if (mTokenizer.Tokens[startAt].Text[0].Equals('{')) {
                        i++;
                    }
                    else if (mTokenizer.Tokens[startAt].Text[0].Equals('}')) {
                        i--;
                    }
                    else if (mTokenizer.Tokens[startAt].Text[0].Equals('\0')) {
                        i = 0; // exit immediately
                    }
                }
                while (i != 0);
            }
            return startAt;
        }

        private int CheckIfCommandExists(string value, StatementTypeEnum kind, bool useParent = false, int parentId = -1) {
            string headerFile = "", sourceFile = "";
            int result = -1;
            HashSet<StatementTypeEnum> search = new HashSet<StatementTypeEnum>();

            // if it is function, include the other types too
            if (kind == StatementTypeEnum.Function || kind == StatementTypeEnum.Constructor || kind == StatementTypeEnum.Destructor) {
                search.Add(StatementTypeEnum.Function);
                search.Add(StatementTypeEnum.Constructor);
                search.Add(StatementTypeEnum.Destructor);
            }
            else {
                search.Add(kind); // add to set
            }
            GetSourcePair(mCurrentFile, ref sourceFile, ref headerFile);

            // we do a backward search, because most possible is to be found near the end ;) - if it exists :(
            for (int i = mStatements.Count - 1; i >= mBaseIndex; i--) {
                if (search.Contains(mStatements[i].StatementType) && mStatements[i].Command.Equals(value) &&
                    ((!useParent) || (useParent && (mStatements[i].ParentId == parentId))) && ((mStatements[i].Filename.Equals(sourceFile)) || // only if it belongs to the same file-pair
                   (mStatements[i].Filename.Equals(headerFile)))) {
                    result = i;
                    break;
                }
            }
            return result;
        }

        private Statement FindIncompleteClass(string className) {
            Statement result = mPendingDeclarations.FirstOrDefault(s => s.Command == className);
            if (result == null) {
                return null;
            }
            return result;
        }

        private Statement FindPendingDeclaration(string command, string args, StatementTypeEnum statementType, Statement parent) {
            Statement result = mPendingDeclarations.FirstOrDefault(s => s.Command == command && s.StatementType == statementType &&
            s.Arguments == args && s.Parent == parent);
            if (result == null) {
                return null;
            }
            mPendingDeclarations.Remove(result);
            return result;
        }

        private Statement AddChildStatements(List<Statement> parents, string filename, string type, string command, string args, int line, StatementTypeEnum statementType, StatementScopeTypeEnum scopeType, StatementClassScopeTypeEnum classScopeType, bool visible, bool findDeclaration, bool isDefinition) {
            if (parents != null) {
                foreach (Statement parent in parents) {
                    return AddStatement(parent, filename, type, command, args, line, statementType, scopeType, classScopeType, visible, findDeclaration, isDefinition);
                }
            }
            return AddStatement(null, filename, type, command, args, line, statementType, scopeType, classScopeType, visible, findDeclaration, isDefinition);
        }

        private Statement AddStatement(Statement parent, string filename, string type, string command, string args, int line,
            StatementTypeEnum statementType, StatementScopeTypeEnum scopeType, StatementClassScopeTypeEnum classScopeType, bool visible, bool findDeclaration, bool isDefinition, List<Statement> inheritances = null) {

            StatementTypeEnum newStatementType = statementType;

            // move '*', '&' to type rather than cmd (it's in the way for code-completion)
            while (command.Length > 0 && (command[0] == '*' || command[0] == '&')) {
                type = type + command[0];
                command = command.Substring(1, command.Length - 1);
            }

            if (statementType == StatementTypeEnum.Function || statementType == StatementTypeEnum.Variable) {
                if (command.IndexOf("::") > 0) {
                    type = type.Substring(0, command.IndexOf("::") + 1);
                }
            }

            Statement declaration = null;
            // Find a declaration/definition pair
            if (findDeclaration && isDefinition) {
                declaration = FindPendingDeclaration(command, args, statementType, parent);
            }

            // We already have a statement with the same identifier...
            if (declaration != null) {
                declaration.DefinitionLine = line;
                declaration.DefinitionFileName = filename;
                declaration.IsDefinition = true;

                return declaration;
            }

            // No duplicates found. Proceed as usual
            Statement statement = new Statement() {
                Parent = parent,
                Type = type,
                Command = command,
                Arguments = args,
                StatementType = newStatementType,
                Scope = scopeType,
                ClassScope = classScopeType,
                InheritsFrom = inheritances,
                Filename = filename,
                IsDefinition = isDefinition,
                Line = line,
                DefinitionLine = line,
                DefinitionFileName = filename,
                Visible = visible,
                mTemporary = false, // fLaterScanning,
                mInProject = true
            };
            mStatements.Add(statement);

            if (!isDefinition) { // add declarations to separate list to speed up searches for them
                mPendingDeclarations.Add(statement);
            }

            return statement;
        }

        private int GetCurrentClass() {
            if (mCurrentClass.Count > 0) {
                return mCurrentClass[mCurrentClass.Count - 1];
            }
            return -1;
        }

        private List<Statement> GetCurrentClassLevel() {
            if (mCurrentClassLevel.Count == 0) {
                return null;
            }
            return mCurrentClass[mCurrentClass.Count - 1];
        }

        private Statement GetLastCurrentClass() {
            if (mCurrentClass.Count == 0) {
                return null;
            }

            // Get current classes at same level
            List<Statement> currentClassLevel = mCurrentClass[mCurrentClass.Count - 1];

            // Pick last one
            if (currentClassLevel.Count > 0) {
                return currentClassLevel[currentClassLevel.Count - 1];
            }
            return null;
        }

        private Statement IsInCurrentClassLevel(string command) {
            List<Statement> currentClassLevel = GetCurrentClassLevel();
            if (currentClassLevel != null) {
                foreach (Statement statement in currentClassLevel) {
                    if (statement != null && statement.Command == command) {
                        return statement;
                    }
                }
            }
            return null;
        }

        private void RemoveCurrentClassLevel() {
            if (mCurrentClassLevel.Count > 0) {
                if (mCurrentClassLevel[mCurrentClassLevel.Count - 1] == mLevel) {
                    mCurrentClass.RemoveAt(mCurrentClass.Count - 1);
                    mCurrentClassLevel.RemoveAt(mCurrentClassLevel.Count - 1);
                    if (mCurrentClassLevel.Count == 0) {
                        mClassScope = StatementClassScopeTypeEnum.None;
                    }
                    else {
                        mClassScope = StatementClassScopeTypeEnum.Public;
                    }
                }
            }
            else {
                // should we throw an exception here?
            }
        }

        private void ClearOutstandingTypedefs() {
            mOutstandingTypedefs.Clear();
        }

        private bool IsPreprocessor() {
            return mTokenizer.Tokens[mIndex].Text[0].Equals('#');
        }

        private bool IsMember() {
            return mTokenizer.Tokens[mIndex].Text[mTokenizer.Tokens[mIndex].Text.Length - 1].Equals('.');
        }

        private bool IsKeyword() {
            string token = mTokenizer.Tokens[mIndex].Text;
            return keywords.Contains(token);
        }

        private bool IsVariable() {
            if (mIndex < mTokenizer.Tokens.Count - 1) {
                for (int i = 0; i <= 1; i++) // check the current and the next token
                {
                    if (IsKeyword() || variableDelimiters.Contains(mTokenizer.Tokens[mIndex + i].Text[0]) || (mTokenizer.Tokens[mIndex + i].Text[mTokenizer.Tokens[mIndex + i].Text.Length - 1] == '.') ||
                            mTokenizer.Tokens[mIndex + i].Text.Length > 1 && ((mTokenizer.Tokens[mIndex + i].Text[(mTokenizer.Tokens[mIndex + i].Text.Length - 1) - 1] == '-') &&
                            (mTokenizer.Tokens[mIndex + i].Text[mTokenizer.Tokens[mIndex + i].Text.Length - 1] == '>'))) {
                        return false;
                    }
                }
            }
            int j = mIndex;
            while (j < mTokenizer.Tokens.Count - 1) {
                if (mTokenizer.Tokens[j].Text[0] == '{' || mTokenizer.Tokens[j].Text[0] == '}' || mTokenizer.Tokens[j].Text[0] == '(' || IsKeyword()) {
                    return false;
                }
                else if (mTokenizer.Tokens[j].Text[0] == ',' || mTokenizer.Tokens[j].Text[0] == ';') {
                    break;
                }
                j++;
            }
            return true;
        }

        private bool IsScope() {
            return (mIndex < mTokenizer.Tokens.Count - 1) &&
                    mTokenizer.Tokens[mIndex + 1].Text.Equals(":") &&
                    scopeKeywords.Contains(mTokenizer.Tokens[mIndex].Text);
        }

        private bool IsEnum() {
            return mTokenizer.Tokens[mIndex].Text.Equals("enum");
        }

        private bool IsTypedef() {
            return mTokenizer.Tokens[mIndex].Text.Equals("typedef");
        }

        private bool IsTypedefStruct() {
            // we assume that typedef is the current index, so we check the next
            // should call CheckForTypedef first!!!
            var typeKeywords = new[] { "struct", "class", "union" };
            return mIndex < mTokenizer.Tokens.Count - 1 &&
                   typeKeywords.Contains(mTokenizer.Tokens[mIndex + 1].Text);
        }

        private bool IsTypedefEnum() {
            // we assume that typedef is the current index, so we check the next
            // should call CheckForTypedef first!!!
            return mIndex < mTokenizer.Tokens.Count - 1 &&
                   mTokenizer.Tokens[mIndex + 1].Text.Equals("enum");
        }

        private bool IsTemplate() {
            return mTokenizer.Tokens[mIndex].Text.Equals("template") || mTokenizer.Tokens[mIndex].Text.StartsWith("template<");// || fTokenizer.Tokens[fIndex].Text.Substring(0, 9).Equals("template<");
        }

        private bool IsUnion() {
            return mTokenizer.Tokens[mIndex].Text.Equals("union");
        }

        private bool IsMethod() {
            string S = "", S1 = "", S2 = "", S3 = "";
            bool isValid;
            bool isDeclaration;
            int i;
            bool typeOk = false;
            bool othersOk = false;
            int currentClass = GetCurrentClass();

            isValid = true;
            i = mIndex;

            while (mIndex < mTokenizer.Tokens.Count && !(mTokenizer.Tokens[mIndex].Text[0].Equals(';') ||
                mTokenizer.Tokens[mIndex].Text[0].Equals(':') || mTokenizer.Tokens[mIndex].Text[0].Equals('{') ||
                mTokenizer.Tokens[mIndex].Text[0].Equals('}') || mTokenizer.Tokens[mIndex].Text[0].Equals('\0'))) {
                if (!mTokenizer.Tokens[mIndex].Text[0].Equals('#')) {
                    S = S + mTokenizer.Tokens[mIndex].Text + " ";
                }

                if (!typeOk && (mTokenizer.Tokens[mIndex + 1].Text[0] != '(') && ((mIndex < mTokenizer.Tokens.Count - 2) && mTokenizer.Tokens[mIndex + 2].Text[0] != '(')) // type
                {
                    S1 = S1 + mTokenizer.Tokens[mIndex].Text + " ";
                }
                else if (!typeOk && (mTokenizer.Tokens[mIndex + 1].Text[0] != '(') && ((mIndex < mTokenizer.Tokens.Count - 2) && mTokenizer.Tokens[mIndex + 2].Text[0] == '(')) // type
                {
                    S1 = S1 + mTokenizer.Tokens[mIndex].Text + " ";
                }
                else if (!othersOk && (mTokenizer.Tokens[mIndex + 1].Text[0] == '(') && ((mIndex < mTokenizer.Tokens.Count - 2) && mTokenizer.Tokens[mIndex + 2].Text[0] != '(')) // command
                {
                    S2 = mTokenizer.Tokens[mIndex].Text;
                    S3 = mTokenizer.Tokens[mIndex + 1].Text;
                    typeOk = true;
                }
                mIndex++;
            }

            isDeclaration = false;
            if (mTokenizer.Tokens[mIndex].Text[0].Equals(';') || mTokenizer.Tokens[mIndex].Text[0].Equals('}')) {
                isDeclaration = true;
                if (!mIsHeader && currentClass == -1) {
                    isValid = false;
                }
            }
            else {
                if (mTokenizer.Tokens[mIndex].Text[0] == ':') {
                    while (mIndex < mTokenizer.Tokens.Count && !(mTokenizer.Tokens[mIndex].Text[0].Equals(';') || mTokenizer.Tokens[mIndex].Text[0].Equals('{') ||
                        mTokenizer.Tokens[mIndex].Text[0].Equals('}') || mTokenizer.Tokens[mIndex].Text[0].Equals('\0'))) {
                        mIndex++;
                    }
                    if (mTokenizer.Tokens[mIndex].Text[0] == ';' || mTokenizer.Tokens[mIndex].Text[0] == '}') {
                        isDeclaration = true;
                        if (!mIsHeader && currentClass == -1) {
                            isValid = false;
                        }
                    }
                }
            }

            if (!typeOk) {
                S1 = "";
            }
            if (isValid) {
                mLastId = AddStatement(-1, currentClass, mCurrentFile, S, S1.Trim(), S2.Trim(), S3.Trim(), mTokenizer.Tokens[mIndex - 1].Line, StatementKindEnum.Function, GetScope(), mClassScope, true, false, isDeclaration);
            }

            // don't parse the function's block now... It will be parsed when user presses ctrl+space inside it ;)
            if (mTokenizer.Tokens[mIndex].Text[0].Equals('{')) {
                mIndex = SkipBraces(mIndex) + 1; // add 1 so that '}' is not visible to parser
            }

            if (i == mIndex) // if not moved ahead, something is wrong but don't get stuck ;)
            {
                if (mIndex < mTokenizer.Tokens.Count) {
                    if (!mTokenizer.Tokens[mIndex].Text[0].Equals('{') && !mTokenizer.Tokens[mIndex].Text[0].Equals('}') && !mTokenizer.Tokens[mIndex].Text[0].Equals('\0')) {
                        mIndex++;
                    }
                }
            }



            int i = mIndex;

            name = string.Empty;
            type = string.Empty;
            args = string.Empty;

            bool typeOk = false;
            bool nameOk = false;
            bool argsOk = false;

            // Gather data for the string parts
            while (i < mTokenizer.Tokens.Count && !CharHelper.ContainsChar(mTokenizer.Tokens[mIndex].Text[0], new List<char> { '{', '}', ';', ',', '\0' })) {

                // Skip some compiler extensions BEFORE our function type
                if (!typeOk && (mTokenizer.Tokens[mIndex].Text.StartsWith("__mingw") || mTokenizer.Tokens[i].Text.Equals("__attribute__"))) {
                    // TODO: this should be fixed by performing macro expansion
                    if (mIndex + 1 < mTokenizer.Tokens.Count && mTokenizer.Tokens[mIndex + 1].Text[0] == '(') {
                        mIndex++; // skip keyword. argument list is skipped at end of loop body
                    }
                }
                else if (mIndex + 1 < mTokenizer.Tokens.Count && mTokenizer.Tokens[mIndex + 1].Text[0] == '(') { // If the first brace is ahead, we've found the function name. Stop adding to type
                    // and start of a function
                    name = mTokenizer.Tokens[mIndex].Text;
                    args = mTokenizer.Tokens[mIndex + 1].Text;
                    typeOk = string.IsNullOrWhiteSpace(type);
                    nameOk = string.IsNullOrWhiteSpace(name);
                    argsOk = string.IsNullOrWhiteSpace(args);

                    // Allow constructor/destructor too
                    if (!typeOk) {
                        // Check for constructor/destructor outside class body
                        if (name.IndexOf("::") != -1) {
                            typeOk = true;
                            type = name.Substring(0, name.IndexOf("::") - 1);
                        }
                    }

                    // Are we inside a class body?
                    if (!typeOk) {
                        List<Statement> currentClassLevel = GetCurrentClassLevel();
                        if (currentClassLevel != null) {
                            type = mTokenizer.Tokens[mIndex].Text;
                            if (type[0] == '~') {
                                type = type.Substring(1);
                            }
                            typeOk = IsInCurrentClassLevel(type) == null ? false : true;
                        }
                    }
                    break;
                }
                else {
                    type = type + mTokenizer.Tokens[mIndex].Text + " ";
                    typeOk = string.IsNullOrWhiteSpace(type);
                }
                mIndex++;
            }

            mIndex = i;

            if (typeOk && nameOk && argsOk) {

                return true;
            }
            return false;
        }

        private bool IsStruct() {
            var typeKeywords = new[] { "struct", "class", "union" };
            bool result = mIndex < mTokenizer.Tokens.Count - 1 &&
                   typeKeywords.Contains(mTokenizer.Tokens[mIndex + 1].Text);
            int i = 0;
            if (result) {
                if (mTokenizer.Tokens[mIndex + 2].Text[0] != ';') { // not: class something;
                    i = mIndex;
                    // the check for ']' was added because of this example:
                    // struct option long_options[] = {
                    //		{"debug", 1, 0, 'D'},
                    //		{"info", 0, 0, 'i'},
                    //    ...
                    //  };
                    var delimiterChars = new[] { ';', ':', '{', '}', ',', ')', ']' };
                    while (i < mTokenizer.Tokens.Count &&
                           !delimiterChars.Contains(mTokenizer.Tokens[i].Text.Last())) {
                        i++;
                    }
                    if (mTokenizer.Tokens[i].Text[0] != '{' && mTokenizer.Tokens[i].Text[0] != ':') {
                        result = false;
                    }
                }
            }
            return result;
        }

        private void CheckForSkipStatement() {
            int index = mSkipList.IndexOf(mIndex);
            if (index >= 0) // skip to next ';'
            {
                do {
                    mIndex++;
                    if (mIndex >= mTokenizer.Tokens.Count) {
                        break;
                    }
                }
                while (mTokenizer.Tokens[mIndex].Text[0] != ';' && mTokenizer.Tokens[mIndex].Text[0] != '\0');
                mIndex++; //skip ';'
                mSkipList.Remove(index);
            }
        }

        private void HandlePreprocessor() {
            int index = 0;
            string filename = "";
            string fullFilename = "";
            int openBracketPosition;
            string command = "";
            string args = "";
            bool global = false;

            string[] sl = mTokenizer.Tokens[mIndex].Text.Split(new char[] { ' ' });
            if (sl.Length > 0) {
                // INCLUDES
                if (sl[0].Equals("#include")) {
                    index = 1;
                }
                else if (sl.Length > 1 && sl[0].StartsWith("#") && sl[1].Equals("include")) {
                    index = 2;
                }
                else {
                    index = -1;
                }

                if (index != -1) {
                    filename = sl[index].Replace("<", "");
                    filename = filename.Replace(">", "");
                    filename = filename.Replace("\"", "");

                    fullFilename = GetFullFilename(filename);
                    mIncludes[mIncludes.Count - 1].Includes.Add(fullFilename);
                    global = IsGlobalFile(fullFilename);

                    //if ((fParseGlobalHeaders and IsGlobal) || (fParseLocalHeaders && !IsGlobal)) 
                    //{
                    //    AddFileToScan(FullFName);
                    //}
                }
                else {
                    if (sl[0].Equals("#define")) {
                        index = 1;
                    }
                    else {
                        if (sl.Length > 1 && sl[0].StartsWith("#") && sl[1].Equals("define")) {
                            index = 2;
                        }
                        else {
                            index = -1;

                        }
                    }
                }

                string fullText = "";
                if (index != -1 && sl.Length > index + 1) {
                    fullText = sl[index];
                    openBracketPosition = fullText.IndexOf('(');

                    int i = 0;
                    // Is it a #define with arguments, like 'foo(a, b)' ?
                    if (openBracketPosition > 0) {
                        i = index + 1;

                        // Because of the call to ExtractStrings, a few lines
                        // above, the define could be seperated into several
                        // strings. This would result into:
                        // 1) foo(a,
                        // 2) b)
                        // Because this is kinda wrong, we have to loop through
                        // the List and merge our FullText again in order to get
                        // this: foo(a, b)
                        while (fullText.IndexOf(')') == 0) {
                            fullText = fullText + sl[i];
                            i++;
                        }

                        // Copy '(a, b)' out of 'foo(a, b)'
                        args = fullText.Substring(openBracketPosition, fullText.Length - 1 - openBracketPosition + 1);

                        // Copy 'foo' out of 'foo(a, b)'
                        command = fullText.Substring(1, openBracketPosition - 1);
                    }
                    else {
                        // In case the #define has no arguments, the Command is just
                        // the same as the define name!
                        command = fullText;

                        // and we don't have an argument
                        args = "";
                    }

                    AddStatement(-1,
                       GetCurrentClass(),
                       mCurrentFile,
                       fullText,
                       "",
                       command,
                       args,
                       mTokenizer.Tokens[mIndex].Line,
                       StatementTypeEnum.Preprocessor,
                       GetScope(),
                       mClassScope,
                       false,
                       true);
                }
            }
            mIndex++;
        }

        private void HandleStructs(bool isTypedef = false) {

            // Check if were dealing with a struct or union
            string prefix = mTokenizer.Tokens[mIndex].Text;
            bool isStruct = prefix.Equals("struct") || prefix.Equals("union");
            mIndex++; //skip struct/class/union

            // Do not modifiy index initially
            int i = mIndex;

            // Skip until the struct body starts
            while (i < mTokenizer.Tokens.Count && mTokenizer.Tokens[i].Text[0] != ';' && mTokenizer.Tokens[i].Text[0] != '{') {
                i++;
            }

            // forward class/struct decl *or* typedef, e.g. typedef struct some_struct synonym1, synonym2;
            if (i < mTokenizer.Tokens.Count && mTokenizer.Tokens[i].Text[0] == ';') {
                if (isTypedef) {
                    string oldType = mTokenizer.Tokens[mIndex].Text;
                    do {
                        // Add definition statement for the synonym
                        if (mIndex + 1 < mTokenizer.Tokens.Count && (mTokenizer.Tokens[mIndex + 1].Text[0] == ',' || mTokenizer.Tokens[mIndex + 1].Text[0] == ';')) {
                            string newType = mTokenizer.Tokens[mIndex].Text;
                            AddStatement(
                                GetLastCurrentClass(),
                                mCurrentFile,
                                oldType,
                                newType,
                                "",
                                mTokenizer.Tokens[mIndex].Line,
                                StatementTypeEnum.Class,
                                GetScope(),
                                mClassScope,
                                false,
                                false,
                                true,
                                null
                            );
                        }
                        mIndex++;
                    }
                    while (mIndex < mTokenizer.Tokens.Count && mTokenizer.Tokens[mIndex].Text[0] != ';');
                }
                else {
                    i++; // step over ;
                    mIndex = i;
                }
            }
            else { // normal class/struct decl
                Statement firstSynonym = null, lastStatement = null;

                // Add class/struct name BEFORE opening brace
                if (mTokenizer.Tokens[mIndex].Text[0] != '{') {
                    do {
                        if (mIndex + 1 < mTokenizer.Tokens.Count && (mTokenizer.Tokens[mIndex].Text[0] != ',' ||
                            mTokenizer.Tokens[mIndex].Text[0] != ';' || mTokenizer.Tokens[mIndex].Text[0] != '{' ||
                            mTokenizer.Tokens[mIndex].Text[0] != ':')) {
                            string command = mTokenizer.Tokens[mIndex].Text;
                            if (!string.IsNullOrEmpty(command)) {
                                firstSynonym = AddStatement(
                                    GetLastCurrentClass(),
                                    mCurrentFile,
                                    prefix,
                                    command,
                                    "",
                                    mTokenizer.Tokens[mIndex].Line,
                                    StatementTypeEnum.Class,
                                    GetScope(),
                                    mClassScope,
                                    true,
                                    false,
                                    true,
                                    new List<Statement>()
                                );
                            }
                        }
                        mIndex++;
                    }
                    while (mIndex < mTokenizer.Tokens.Count && mTokenizer.Tokens[mIndex].Text[0] != ':' && mTokenizer.Tokens[mIndex].Text[0] != '{' && mTokenizer.Tokens[mIndex].Text[0] != ';');
                }

                // Walk to opening brace if we encountered inheritance statements
                if (mIndex < mTokenizer.Tokens.Count && mTokenizer.Tokens[mIndex].Text[0] == ':') {
                    if (firstSynonym != null) {
                        SetInheritance(mIndex, firstSynonym); // set the _InheritsFromClasses value
                    }
                    while (mIndex < mTokenizer.Tokens.Count && mTokenizer.Tokens[mIndex].Text[0] != '{') { // skip decl after ':'
                        mIndex++;
                    }
                }

                // Check for struct synonyms after close brace
                if (isStruct) {
                    // Walk to closing brace
                    i = SkipBraces(mIndex);

                    // When encountering names again after struct body scanning, skip it
                    if (i + 1 < mTokenizer.Tokens.Count && mTokenizer.Tokens[i + 1].Text[0] != ';') {
                        mSkipList.Add(i + 1); // add first name to skip statement so that we can skip it until the next ;
                    }

                    // Add class/struct synonyms after close brace
                    if (i + 1 < mTokenizer.Tokens.Count) {
                        string command = "";
                        List<Statement> newClassLevel = new List<Statement>();

                        if (firstSynonym != null) {
                            newClassLevel.Add(firstSynonym);
                        }
                        do {
                            i++;
                            if (mTokenizer.Tokens[i].Text[0] != '{' && mTokenizer.Tokens[i].Text[0] != ',' && mTokenizer.Tokens[i].Text[0] != ';') {
                                if (mTokenizer.Tokens[i].Text[0] == '_' && mTokenizer.Tokens[i].Text[mTokenizer.Tokens[i].Text.Length - 1] == '_') {
                                    // skip possible gcc attributes
                                    // start and end with 2 underscores (i.e. __attribute__)
                                    // so, to avoid slow checks of strings, we just check the first and last letter of the token
                                    // if both are underscores, we split
                                    break;
                                }
                                else {
                                    if (mTokenizer.Tokens[i].Text[mTokenizer.Tokens[i].Text.Length - 1] == ']') { // cut-off array brackets
                                        command = command + mTokenizer.Tokens[i].Text.Substring(0, mTokenizer.Tokens[i].Text.IndexOf('[') - 1) + " ";
                                    }
                                    else if (mTokenizer.Tokens[i].Text[0] == '*' || mTokenizer.Tokens[i].Text[0] == '&') {
                                        command = command + mTokenizer.Tokens[i].Text;
                                    }
                                    else {
                                        command = command + mTokenizer.Tokens[i].Text + " ";
                                    }
                                }
                            }
                            else {
                                List<Statement> sharedInheritance = null;
                                command = command.TrimEnd();
                                if (!string.IsNullOrEmpty(command)) {
                                    if (firstSynonym != null) {
                                        sharedInheritance = new List<Statement>();
                                        sharedInheritance = firstSynonym.InheritsFrom;
                                    }
                                    else {
                                        sharedInheritance = null;
                                        lastStatement = AddStatement(
                                            GetLastCurrentClass(),
                                            mCurrentFile,
                                            prefix,
                                            command,
                                            "",
                                            mTokenizer.Tokens[i].Line,
                                            StatementTypeEnum.Class,
                                            GetScope(),
                                            mClassScope,
                                            true,
                                            false,
                                            true,
                                            sharedInheritance);
                                        newClassLevel.Add(lastStatement);
                                        command = "";
                                    }
                                }
                            }
                        }
                        while (i < mTokenizer.Tokens.Count && mTokenizer.Tokens[i].Text[0] != '{' && mTokenizer.Tokens[i].Text[0] != ';');

                        // Set current class level
                        SetMultiClassLevel(newClassLevel);
                    }
                    // Nothing worth mentioning after closing brace
                    // Proceed to set first synonym as current class
                    else if (firstSynonym != null) {
                        SetClassLevel(firstSynonym);
                    }
                }
                // Classes do not have synonyms after the brace
                // Proceed to set first synonym as current class
                else {
                    SetClassLevel(firstSynonym);
                }

                // Step over {
                if (mIndex < mTokenizer.Tokens.Count && mTokenizer.Tokens[mIndex].Text[0] == '{') {
                    mIndex++;
                }
            }
        }

        private void HandleScope() {
            if (scopeMap.TryGetValue(mTokenizer.Tokens[mIndex].Text, out var scope)) {
                mClassScope = scope;
            }
            else {
                mClassScope = StatementClassScopeTypeEnum.None;
            }
            mIndex += 2; // the scope is followed by a ':'
        }

        private void HandleMethod(string type, string name, string args) {

            bool isValid = true;
            bool isDeclaration = false;
            int i = mIndex;

            // Skip over argument list
            while (mTokenizer.Tokens[mIndex].Text[0] != '{' && mTokenizer.Tokens[mIndex].Text[0].Equals('}') && mTokenizer.Tokens[mIndex].Text[0] != ':' && mTokenizer.Tokens[mIndex].Text[0].Equals(';') && mTokenizer.Tokens[mIndex].Text[0] != '\0') {
                mIndex++;
            }

            // Check if this is a prototype
            Statement functionClass = GetLastCurrentClass();
            if (mIndex < mTokenizer.Tokens.Count && mTokenizer.Tokens[mIndex].Text[0] == ';' || mTokenizer.Tokens[mIndex].Text[0] == '}') {
                isDeclaration = true;
                if (!mIsHeader && functionClass == null) {
                    isValid = false;
                }
            }
            else {
                // Find the function body start after the inherited constructor
                if (mTokenizer.Tokens[mIndex].Text[0] == ':') {
                    while (mIndex < mTokenizer.Tokens.Count && !(mTokenizer.Tokens[mIndex].Text[0].Equals(';') || mTokenizer.Tokens[mIndex].Text[0].Equals('{') ||
                        mTokenizer.Tokens[mIndex].Text[0].Equals('}') || mTokenizer.Tokens[mIndex].Text[0].Equals('\0'))) {
                        mIndex++;
                    }

                    // Still a prototype
                    if (mTokenizer.Tokens[mIndex].Text[0] == ';' || mTokenizer.Tokens[mIndex].Text[0] == '}') {
                        isDeclaration = true;
                        if (!mIsHeader && functionClass == null) {
                            isValid = false;
                        }
                    }
                }
            }

            if (isValid) {

                string scopelessName;
                string parentClassName;

                // Use the class the function belongs to as the parent ID if the function is declared outside of the class body
                if (name.IndexOf("::") != -1) {
                    scopelessName = name.Substring(name.IndexOf("::") + 2);
                    parentClassName = name.Substring(0, name.IndexOf("::") - 1);
                    functionClass = FindIncompleteClass(parentClassName);
                }
                else {
                    scopelessName = name;
                }

                StatementTypeEnum functionType;
                // Determine function type
                if (scopelessName.Equals(type)) {
                    functionType = StatementTypeEnum.Constructor;
                }
                else if (scopelessName.Equals("~" + type)) {
                    functionType = StatementTypeEnum.Destructor;
                }
                else {
                    functionType = StatementTypeEnum.Function;
                }

                // For function definitions, the parent class is given. Only use that as a parent
                if (!isDeclaration) {
                    AddStatement(functionClass, mCurrentFile, type, scopelessName, args, mTokenizer.Tokens[mIndex - 1].Line, functionType, GetScope(), mClassScope, true, !isDeclaration, !isDeclaration, null);
                }
                else {
                    AddChildStatements(GetCurrentClassLevel(), mCurrentFile, type, scopelessName, args, mTokenizer.Tokens[mIndex - 1].Line, functionType, GetScope(), mClassScope, true, !isDeclaration, !isDeclaration);
                }
            }

            // don't parse the function's block now... It will be parsed when user presses ctrl+space inside it ;)
            if (mTokenizer.Tokens[mIndex].Text[0].Equals('{')) {
                mIndex = SkipBraces(mIndex) + 1; // add 1 so that '}' is not visible to parser
            }

            if (i == mIndex) // if not moved ahead, something is wrong but don't get stuck ;)
            {
                if (mIndex < mTokenizer.Tokens.Count) {
                    if (!mTokenizer.Tokens[mIndex].Text[0].Equals('{') && !mTokenizer.Tokens[mIndex].Text[0].Equals('}') && !mTokenizer.Tokens[mIndex].Text[0].Equals('\0')) {
                        mIndex++;
                    }
                }
            }
        }

        private void HandleEnum() {
            int i = 0;
            string args = "";
            string command = "";
            string lastType = "enum ";

            string enumName = string.Empty;

            mIndex++; //skip 'enum'

            if (mTokenizer.Tokens[mIndex].Text[0] == '{') // enum {...} NAME
            {
                i = SkipBraces(mIndex);
                do {
                    i++;
                }
                while (i < mTokenizer.Tokens.Count && mTokenizer.Tokens[i].Text[0] != '}' && mTokenizer.Tokens[i].Text[0] != '\0');

                if (i >= mTokenizer.Tokens.Count) {
                    return;
                }
                if (mTokenizer.Tokens[i].Text[0] == '}') {
                    if (mTokenizer.Tokens[i + 1].Text[0] != ';') {
                        lastType = lastType + mTokenizer.Tokens[i + 1].Text + " ";
                    }
                }
            }
            else // enum NAME {...};
            {
                while (CharHelper.ContainsChar(mTokenizer.Tokens[mIndex].Text[0], new List<char> { '{', ';', '\0' })) {
                    enumName = enumName + mTokenizer.Tokens[mIndex].Text + " ";
                    mIndex++;

                }
                enumName = enumName.Trim();

                // An opening brace must be present after NAME
                if (mIndex >= mTokenizer.Tokens.Count || mTokenizer.Tokens[mIndex].Text[0] != '{') {
                    return;
                }
            }

            if (!string.IsNullOrWhiteSpace(enumName)) {
                AddStatement(
                GetLastCurrentClass(),
                mCurrentFile,
                "enum",
                enumName,
                args,
                mTokenizer.Tokens[mIndex].Line,
                StatementTypeEnum.Typedef, // should be enum??
                GetScope(),
                mClassScope,
                false,
                false,
                true,
                null);
            }

            // Skip opening brace
            mIndex++;

            // Call every member "enum NAME ITEMNAME"
            lastType = "enum " + enumName.Trim();
            do {
                if (mTokenizer.Tokens[mIndex].Text[0] != ',' && mTokenizer.Tokens[mIndex].Text[0] != ';') {
                    if (mTokenizer.Tokens[mIndex].Text[mTokenizer.Tokens[mIndex].Text.Length - 1] == ']') //array; break args
                    {
                        command = mTokenizer.Tokens[mIndex].Text.Substring(0, mTokenizer.Tokens[mIndex].Text.IndexOf('[') - 1);
                        args = mTokenizer.Tokens[mIndex].Text.Substring(mTokenizer.Tokens[mIndex].Text.IndexOf('['), mTokenizer.Tokens[mIndex].Text.Length - 1 - mTokenizer.Tokens[mIndex].Text.IndexOf('[') + 1);
                    }
                    else {
                        command = mTokenizer.Tokens[mIndex].Text;
                        args = "";
                    }
                    AddStatement(
                    GetLastCurrentClass(),
                    mCurrentFile,
                    lastType,
                    command,
                    args,
                    mTokenizer.Tokens[mIndex].Line,
                    StatementTypeEnum.Enum,
                    GetScope(),
                    mClassScope,
                    false,
                    false,
                    true);
                }
                mIndex++;
                if (mIndex >= mTokenizer.Tokens.Count) {
                    return;
                }
            }
            while (mTokenizer.Tokens.Count < mIndex && CharHelper.ContainsChar(mTokenizer.Tokens[mIndex].Text[0], new List<char> { '{', '}', ';' }));

            // Step over closing brace
            if (mTokenizer.Tokens[mIndex].Text[0] == '}') {
                mIndex++;
            }
        }

        private void HandleTemplate() {
            // goto '{' or ';'
            while (mIndex < mTokenizer.Tokens.Count && mTokenizer.Tokens[mIndex].Text[mTokenizer.Tokens[mIndex].Text.Length - 1] != '>' &&
                mTokenizer.Tokens[mIndex].Text[mTokenizer.Tokens[mIndex].Text.Length - 1] != '{' &&
                mTokenizer.Tokens[mIndex].Text[mTokenizer.Tokens[mIndex].Text.Length - 1] != ';') {
                mIndex++;
            }

            if (mTokenizer.Tokens[mIndex].Text[0] == '{') {
                mIndex++;

                // we just skip over the template ;)
                while (mIndex < mTokenizer.Tokens.Count && mTokenizer.Tokens[mIndex].Text[0] != '}') {
                    if (mTokenizer.Tokens[mIndex].Text[0] == '{') //recurse
                    {
                        HandleTemplate();
                    }
                    mIndex++;
                }
            }
            else {
                mIndex++; // probably on "class" keyword
            }

        }
        private void HandleUnion() {
            // goto '{' or ';'
            while (mIndex < mTokenizer.Tokens.Count && mTokenizer.Tokens[mIndex].Text[mTokenizer.Tokens[mIndex].Text.Length - 1] != '{' &&
                mTokenizer.Tokens[mIndex].Text[mTokenizer.Tokens[mIndex].Text.Length - 1] != '}' && mTokenizer.Tokens[mIndex].Text[mTokenizer.Tokens[mIndex].Text.Length - 1] != ':') {
                mIndex++;
            }
        }

        private void HandleOtherTypedefs() {
            // just skip them...
            while (mIndex < mTokenizer.Tokens.Count && (mTokenizer.Tokens[mIndex].Text[0] != ';' && mTokenizer.Tokens[mIndex].Text[0] != '\0')) {
                mIndex++;
            }
        }

        private void HandleMember() {
            do {
                mIndex++;
            }
            while (mIndex < mTokenizer.Tokens.Count && (!mTokenizer.Tokens[mIndex].Text[0].Equals(';') && !mTokenizer.Tokens[mIndex].Text[0].Equals('}')));
            mIndex++;
        }

        private void HandleKeyword() {
            if (mTokenizer.Tokens[mIndex].Text.Equals("static") ||
                mTokenizer.Tokens[mIndex].Text.Equals("STATIC") ||
                mTokenizer.Tokens[mIndex].Text.Equals("const") ||
                mTokenizer.Tokens[mIndex].Text.Equals("CONST") ||
                mTokenizer.Tokens[mIndex].Text.Equals("extern") ||
                mTokenizer.Tokens[mIndex].Text.Equals("virtual") ||
                mTokenizer.Tokens[mIndex].Text.Equals("else") ||
                mTokenizer.Tokens[mIndex].Text.Equals("break") ||
                mTokenizer.Tokens[mIndex].Text.Equals("new") ||
                mTokenizer.Tokens[mIndex].Text.Equals("try") ||
                mTokenizer.Tokens[mIndex].Text.Equals("do")) {
                mIndex++; //skip it
            }
            else if (mTokenizer.Tokens[mIndex].Text.Equals("if") ||
                        mTokenizer.Tokens[mIndex].Text.Equals("switch") ||
                        mTokenizer.Tokens[mIndex].Text.Equals("while") ||
                        mTokenizer.Tokens[mIndex].Text.Equals("for")) //skip to ')'
            {
                do {
                    mIndex++;
                }
                while (mIndex >= mTokenizer.Tokens.Count || (mTokenizer.Tokens[mIndex].Text[mTokenizer.Tokens[mIndex].Text.Length - 1] == '\0' ||
                    mTokenizer.Tokens[mIndex].Text[mTokenizer.Tokens[mIndex].Text.Length - 1].Equals(")")));

                mIndex++;
            }
            else if (mTokenizer.Tokens[mIndex].Text.Equals("case") ||
                        mTokenizer.Tokens[mIndex].Text.Equals("default")) //skip to ':'
            {
                do {
                    mIndex++;
                }
                while (mIndex < mTokenizer.Tokens.Count && mTokenizer.Tokens[mIndex].Text[mTokenizer.Tokens[mIndex].Text.Length - 1] != '\0' &&
                        mTokenizer.Tokens[mIndex].Text[mTokenizer.Tokens[mIndex].Text.Length - 1] != ':' &&
                        mTokenizer.Tokens[mIndex].Text[mTokenizer.Tokens[mIndex].Text.Length - 1] != '}');
                if (mIndex >= mTokenizer.Tokens.Count) {
                    return;
                }
                if (mTokenizer.Tokens[mIndex].Text[0].Equals(':')) {
                    mIndex++;
                }
            }
            else if (mTokenizer.Tokens[mIndex].Text.Equals("return") || //skip to ';'
                mTokenizer.Tokens[mIndex].Text.Equals("delete") ||
                mTokenizer.Tokens[mIndex].Text.Equals("throw") ||
                mTokenizer.Tokens[mIndex].Text.Equals("using") ||
                mTokenizer.Tokens[mIndex].Text.Equals("friend")) {
                do {
                    mIndex++;
                }
                while (mIndex < mTokenizer.Tokens.Count && (!mTokenizer.Tokens[mIndex].Text[0].Equals('\0') && !mTokenizer.Tokens[mIndex].Text[0].Equals(';') && !mTokenizer.Tokens[mIndex].Text[0].Equals('}')));
                if (mIndex >= mTokenizer.Tokens.Count) {
                    return;
                }
                if (mTokenizer.Tokens[mIndex].Text.Equals(';')) {
                    mIndex++;
                }
            }
            else if (mTokenizer.Tokens[mIndex].Text.Equals("catch")) //skip to '{'
            {
                do {
                    mIndex++;
                }
                while (mIndex < mTokenizer.Tokens.Count && mTokenizer.Tokens[mIndex].Text[0] != '\0' && mTokenizer.Tokens[mIndex].Text[0] != '{' && mTokenizer.Tokens[mIndex].Text[0] != '}');
            }
        }

        private void HandleVar() {
            string lastType = "";
            string args;
            string command;

            do {
                if ((mIndex < mTokenizer.Tokens.Count - 1) && (mTokenizer.Tokens[mIndex + 1].Text[0] == ',' || mTokenizer.Tokens[mIndex + 1].Text[0] == ';' ||
                    mTokenizer.Tokens[mIndex + 1].Text[0] == ':' || mTokenizer.Tokens[mIndex + 1].Text[0] == '}')) {
                    break;
                }
                if (!mTokenizer.Tokens[mIndex].Text.Equals("struct") && !mTokenizer.Tokens[mIndex].Text.Equals("class")) {
                    lastType = (lastType + " " + mTokenizer.Tokens[mIndex].Text).Trim();
                }
                mIndex++;
            }
            while (mIndex != mTokenizer.Tokens.Count);

            if (mIndex == mTokenizer.Tokens.Count) {
                return;
            }

            do {
                // skip bit identifiers,
                // e.g.:
                // handle
                // unsigned short bAppReturnCode:8,reserved:6,fBusy:1,fAck:1
                // as
                // unsigned short bAppReturnCode,reserved,fBusy,fAck
                if (mTokenizer.Tokens[mIndex].Text[0] == ':') {
                    do {
                        mIndex++;
                    }
                    while (mIndex < mTokenizer.Tokens.Count && (mTokenizer.Tokens[mIndex + 1].Text[0] != ',' && mTokenizer.Tokens[mIndex + 1].Text[0] != ';' &&
                        mTokenizer.Tokens[mIndex + 1].Text[0] != '{' && mTokenizer.Tokens[mIndex + 1].Text[0] != '}'));
                }
                if (mIndex == mTokenizer.Tokens.Count) {
                    return;
                }

                if (mTokenizer.Tokens[mIndex].Text[0] != ',' && mTokenizer.Tokens[mIndex].Text[0] != ';') {
                    if (mTokenizer.Tokens[mIndex].Text[mTokenizer.Tokens[mIndex].Text.Length - 1] == ']') //array; break args
                    {
                        command = mTokenizer.Tokens[mIndex].Text.Substring(0, mTokenizer.Tokens[mIndex].Text.IndexOf('['));
                        args = mTokenizer.Tokens[mIndex].Text.Substring(mTokenizer.Tokens[mIndex].Text.IndexOf('['), mTokenizer.Tokens[mIndex].Text.Length - 1 - mTokenizer.Tokens[mIndex].Text.IndexOf('[') + 1);
                    }
                    else {
                        command = mTokenizer.Tokens[mIndex].Text;
                        args = "";
                    }
                    AddChildStatements(
                            GetCurrentClassLevel(),
                            mCurrentFile,
                            lastType,
                            command,
                            args,
                            mTokenizer.Tokens[mIndex].Line,
                            StatementTypeEnum.Variable,
                            GetScope(),
                            mClassScope,
                            true,
                            false,
                            true);
                }
                if (mTokenizer.Tokens[mIndex].Text[0] != ';' && mTokenizer.Tokens[mIndex].Text[0] != '{' && mTokenizer.Tokens[mIndex].Text[0] != '}') {
                    mIndex++;
                }
            }
            while (mIndex < mTokenizer.Tokens.Count && (mTokenizer.Tokens[mIndex].Text[0] != ';' && mTokenizer.Tokens[mIndex].Text[0] != '{' && mTokenizer.Tokens[mIndex].Text[0] != '}'));

            if (mIndex >= mTokenizer.Tokens.Count) {
                return;
            }
            if (mTokenizer.Tokens[mIndex].Text[0] != '{' && mTokenizer.Tokens[mIndex].Text[0] != '}') {
                mIndex++;
            }
        }

        private StatementScopeTypeEnum GetScope() {
            //if (fLaterScanning)
            //{
            //    return StatementScopeEnum.ssLocal;
            //}
            // Don't blindly trust levels. Namespaces and externs can have levels too
            Statement currentClass = GetLastCurrentClass();

            // Invalid class or namespace/extern
            if (currentClass == null) {
                return StatementScopeTypeEnum.Global;
            }
            else { // We are inside a class body
                if (currentClass != null) {
                    return StatementScopeTypeEnum.ClassLocal;
                }
                else {
                    // Everything else
                    return StatementScopeTypeEnum.Local;
                }
            }
        }

        private bool HandleStatement() {
            string name, type, args;

            if (mTokenizer.Tokens[mIndex].Text[0].Equals('{')) {
                mLevel += 2;
                mIndex++;
                if (mInClass > 0) {
                    mInClass++;
                }
            }
            else if (mTokenizer.Tokens[mIndex].Text[0].Equals('}')) {
                mLevel -= 2;
                mIndex++;
                if (mInClass > 0) {
                    mInClass--;
                }
                RemoveCurrentClass();
            }
            else if (IsPreprocessor()) {
                HandlePreprocessor();
            }
            else (IsMember()) {
                HandleMember();
            }
            else if (IsKeyword()) {
                HandleKeyword();
            }
            else if (IsScope()) {
                HandleScope();
            }
            else if (IsEnum()) {
                HandleEnum();
            }
            else if (IsTypedef()) {
                if (IsTypedefStruct()) {
                    mIndex++; //skip typedef
                    HandleStructs(true);
                }
                else {
                    HandleOtherTypedefs();
                }
            }
            else if (IsTemplate()) {
                HandleTemplate();
            }
            else if (IsUnion()) {
                HandleUnion();
            }
            else if (IsStruct()) {
                HandleStructs(false);
            }
            else if (IsMethod()) {
                HandleMethod();
            }
            else if (IsVariable()) {
                HandleVar();
            }
            else {
                mIndex++;
            }

            CheckForSkipStatement();

            return mIndex < mTokenizer.Tokens.Count;
        }

        public void ParseList() {
            bool bVisible = false;
            int progress = 1;
            foreach (string file in fFilesToScan) {
                if (ParsingEvent != null) {
                    ParsingEvent(file, progress);
                    progress++;
                }
                //Thread.Sleep(200);
                bVisible = !IsGlobalFile(file);
                Parse(file, bVisible, true, false);
            }
            ParsingEvent(null, progress);
        }

        public void Parse(string filename, bool visible, bool manualUpdate = false, bool processInh = true) {
            //if (!Configuration.ConfigurationSingleton.Instance.DevCpp.Editor.UseClassBrowsing) {
            //    return;
            //}

            if (!Extensions.HasSourceExtension(filename)) // parse and support only known C/C++ files
            {
                return;
            }

            ClearOutstandingTypedefs();

            mTokenizer.Reset();
            mTokenizer.OpenFile(filename);

            try {
                mTokenizer.Tokenize("");
            }
            catch (Exception e) {
                Console.WriteLine(e);
            }

            mCurrentFile = filename;
            //fIsProjectFile:= fProjectFiles.IndexOf(fCurrentFile) <> -1;
            mIndex = 0;
            mLevel = 0;
            mLastId = -1;
            mIncludes.Add(new Include() { Base = mCurrentFile, Includes = new List<string>() });
            mIsHeader = IsHeaderFile(filename);
            mCurrentClass.Clear();
            mCurrentClassLevel.Clear();
            mSkipList.Clear();
            fLastStatementKind = StatementTypeEnum.Unknown;
            mVisible = visible;

            try {
                bool handled = false;
                do {
                    handled = HandleStatement();
                }
                while (handled);

                PostProcessInheritance();
            }
            catch (Exception e) {
                Console.WriteLine("Exception: " + e.StackTrace);
            }
            //fScannedFiles.Add(FileName);
            //Console.WriteLine(mStatements.Count);
            //Console.WriteLine(mIncludes.Count);
            //Console.WriteLine("Done.");
        }

        private void PostProcessInheritance() {
            List<string> classes = new List<string>();
            string ids = string.Empty;
            int counter = 0;
            Statement s = null;
            for (int i = mBaseIndex; i < mStatements.Count; i++) {
                s = mStatements[i];
                if (s.StatementType == StatementTypeEnum.Class) {
                    if (!string.IsNullOrEmpty(s.mInheritsFromClasses)) {
                        classes.Add(s.mInheritsFromClasses);
                        ids = string.Empty;
                        counter = 0;

                        for (int j = 0; j < mStatements.Count; j++) {
                            for (int k = 0; k < classes.Count; k++) {
                                if (mStatements[j].StatementType == StatementTypeEnum.Class) {
                                    if (classes[k].Equals(mStatements[j].mScopelessCommand)) {
                                        ids = ids + mStatements[j].Id + ",";
                                        counter++;
                                        if (counter == classes.Count) {
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                        if (counter == classes.Count) {
                            mStatements[i].mInheritsFromClasses = string.Empty;
                            if (!string.IsNullOrEmpty(ids)) {
                                ids = ids.Substring(0, ids.Length - 1);
                            }
                            mStatements[i].InheritsFrom = ids;
                        }
                    }
                }
            }
        }

        private bool IsSourceFile(string filename) {
            string extension = Path.GetExtension(filename).ToLower();
            return (extension.Equals(".cpp") || extension.Equals(".c") || extension.Equals(".cc"));
        }

        private bool IsHeaderFile(string filename) {
            string extension = Path.GetExtension(filename).ToLower();
            return (extension.Equals(".hpp") || extension.Equals(".h") || extension.Equals(".hh") || extension.Equals(""));
        }

        private bool IsGlobalFile(string filename) {
            for (int i = 0; i <= mIncludePaths.Count - 1; i++) {
                if (mIncludePaths[i].StartsWith(filename)) {
                    return true;
                }
            }
            return false;
        }

        private void GetSourcePair(string Filename, ref string CFile, ref string HFile) {
            if (IsSourceFile(Filename)) {
                CFile = Filename;
            }
            else if (IsHeaderFile(Filename)) {
                HFile = Filename;
            }
            else {
                CFile = Filename;
                HFile = "";
            }
        }

        private string GetFullFilename(string filename) {
            string path = "";
            if (File.Exists(mCurrentFile)) {
                path = Path.GetFullPath(mCurrentFile);
            }
            if (File.Exists(Path.Combine(path, filename))) // same dir with file
            {
                return Path.Combine(path, filename);
            }
            else if (fProjectDir != null && File.Exists(Path.Combine(fProjectDir, filename))) //search in project dir
            {
                return Path.Combine(fProjectDir, filename);
            }
            else //search in included dirs
            {
                for (int i = 0; i <= mIncludePaths.Count - 1; i++) {
                    if (File.Exists(Path.Combine(mIncludePaths[i], filename))) {
                        return Path.Combine(mIncludePaths[i], filename);
                    }
                }
                for (int j = 0; j <= fProjectIncludePaths.Count - 1; j++) {
                    if (File.Exists(Path.Combine(fProjectIncludePaths[j], filename))) {
                        return Path.Combine(fProjectIncludePaths[j], filename);
                    }
                }
            }
            return filename;
        }
    }
}
