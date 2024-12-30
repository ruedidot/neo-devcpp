using DevCpp.Project.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace DevCpp.Parser
{
    [DataContract(Namespace="")]
    [Serializable()]
    public class CppParserCache
    {
        private List<Statement> mStatements;

        [DataMember()]
        public List<Statement> Statements
        {
            get { return mStatements; }
            set { mStatements = value; }
        }

        public Collection<Statement> ClassCollection
        {
            get
            {
                Collection<Statement> classes = new Collection<Statement>();
                foreach (Statement statement in mStatements)
                {
                    if (statement.StatementType == StatementTypeEnum.Class)
                    {
                        classes.Add(statement);
                    }
                }
                return classes;
            }
        }

        /*
        public Collection<Statement> GetAllFunctionsFromUnit(Unit unit)
        {
            Collection<Statement> statements = new Collection<Statement>();
            foreach (Statement statement in mStatements)
            {
                if (statement.Filename.Equals(unit.FullPath, StringComparison.InvariantCultureIgnoreCase) || statement.mDeclImplFileName.Equals(unit.FullPath, StringComparison.InvariantCultureIgnoreCase))
                {
                    if (statement.StatementType == StatementTypeEnum.Function || statement.StatementType == StatementTypeEnum.Constructor || statement.StatementType == StatementTypeEnum.Destructor)
                    {
                        statements.Add(statement);
                    }
                }
            }
            return statements;
        }
        */
    }
}
