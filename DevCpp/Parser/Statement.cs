using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Parser {

    public class Statement {

        public int Id {
            get {
                return mId;
            }
            set {
                mId = value;
            }
        }
        private int mId;

        public Statement Parent {
            get {
                return mParent;
            }
            set {
                mParent = value;
            }
        }
        private Statement mParent;

        public string Filename {
            get {
                return mFilename;
            }
            set {
                mFilename = value;
            }
        }
        private string mFilename;

        public StatementScopeTypeEnum Scope {
            get {
                return mScope;
            }
            set {
                mScope = value;
            }
        }
        private StatementScopeTypeEnum mScope;

        public StatementClassScopeTypeEnum ClassScope {
            get {
                return mClassScope;
            }
            set {
                mClassScope = value;
            }
        }
        private StatementClassScopeTypeEnum mClassScope;

        public bool Visible {
            get {
                return mVisible;
            }
            set {
                mVisible = value;
            }
        }
        private bool mVisible;

        public bool IsDefinition {
            get {
                return mIsDefinition;
            }
            set {
                mIsDefinition = value;
            }
        }
        private bool mIsDefinition;

        public int DefinitionLine {
            get {
                return mDefinitionLine;
            }
            set {
                mDefinitionLine = value;
            }
        }
        private int mDefinitionLine;

        public string DefinitionFileName {
            get {
                return mDefinitionFileName;
            }
            set {
                mDefinitionFileName = value;
            }
        }
        private string mDefinitionFileName;

        public List<Statement> InheritsFrom {
            get {
                return mInheritsFrom;
            }
            set {
                mInheritsFrom = value;
            }
        }
        private List<Statement> mInheritsFrom;

        public string Command {
            get {
                return mCommand;
            }
            set {
                mCommand = value;
            }
        }
        private string mCommand;

        public string Type {
            get {
                return mType;
            }
            set {
                mType = value;
            }
        }
        private string mType;

        public int Line {
            get {
                return mLine;
            }
            set {
                mLine = value;
            }
        }
        private int mLine;
       
        public string Arguments {
            get {
                return mArguments;
            }
            set {
                mArguments = value;
            }
        }
        private string mArguments;

        public StatementTypeEnum StatementType {
            get {
                return mStatementType;
            }
            set {
                mStatementType = value;
            }
        }
        private StatementTypeEnum mStatementType;

        public bool InProject {
            get {
                return mInProject;
            }
            set {
                mInProject = value;
            }
        }
        public bool mInProject;

        public bool IsTemporary {
            get {
                return mIsTemporary;
            }
            set {
                mIsTemporary = value;
            }
        }
        public bool mIsTemporary;

        public bool IsSystemHeader {
            get {
                return mIsSystemHeader;
            }
            set {
                mIsSystemHeader = value;
            }
        }
        private bool mIsSystemHeader;

    }
}
