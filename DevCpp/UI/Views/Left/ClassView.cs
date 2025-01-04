using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevCpp.Project.Entities;
using DevCpp.Parser;
using System.Collections;
using System.IO;
using System.Runtime.Serialization;
using DevCpp.Configuration;
using DevCpp.UI.Views.Bottom;

namespace DevCpp.UI.Views.Left {
    public partial class ClassView : DevCppViewBase {
        public enum ClassViewFilterEnum {
            AllFiles,
            ProjectFiles,
            CurrentFile
        }

        private class NodeSorter : IComparer {
            public int Compare(object x, object y) {
                TreeNode node1 = (TreeNode)x;
                TreeNode node2 = (TreeNode)y;

                int result = -1;
                if (node1.ImageIndex == 0 || node2.ImageIndex == 0) {
                    result = node1.ImageIndex - node2.ImageIndex;
                }
                else {
                    result = ((Statement)node1.Tag).StatementType - ((Statement)node2.Tag).StatementType;
                }

                if (result == 0) {
                    return string.Compare(node1.Text, node2.Text);
                }

                return result;
            }
        }

        private List<Statement> mStatements;
        private bool mShowDetails = true;
        private bool mShowInheritance;

        private ClassViewFilterEnum mFilter = ClassViewFilterEnum.AllFiles;

        private Unit mSelectedUnit;
        private string mImplementation = "";
        private string mHeader = "";

        public delegate void NodeDoubleClickHandler(object sender, EventArgs e);
        public event NodeDoubleClickHandler NodeClicked;

        public delegate void NewClassClickHandler(object sender, EventArgs e);

        public event NewClassClickHandler NewClassClicked;
        public event EventHandler<UnitArgs> ViewItemClick;
        public event EventHandler<UnitArgs> ViewItemDoubleClick;

        private DevCpp.Configuration.DevCpp mConfiguration;

        private bool mSampleMode = false;

        public ClassView() : this("Sample Class View") {
            mSampleMode = true;
        }

        public ClassView(string viewName) : base(viewName) {
            InitializeComponent();
            Dock = DockStyle.Fill;
            Name = "Classes";

            ClassTreeView.TreeViewNodeSorter = new NodeSorter();
            ClassTreeView.ShowNodeToolTips = true;
            ClassTreeView.NodeMouseClick += ClassTreeViewNodeMouseClickEvent;
        }

        private void ClassTreeViewNodeMouseClickEvent(object sender, TreeNodeMouseClickEventArgs e) {
            ClassTreeView.SelectedNode = e.Node;
            Statement statement = (Statement)e.Node.Tag;

            if (e.Button == MouseButtons.Right) {
                ClassViewContextMenuStrip.Items[1].Enabled = statement.StatementType != StatementTypeEnum.Class;
                ClassViewContextMenuStrip.Show(Cursor.Position);
            }
            //else
            //{
            //    if (statement.IsDeclaration)
            //    {
            //        GoToDeclarationToolStripMenuItemClickEvent(sender, e);
            //    }
            //    else
            //    {
            //        GoToImplementationToolStripMenuItemClickEvent(sender, e);
            //    }

            //    //ViewItemClick?.Invoke(this, new UnitArgs(statement.Filename, statement.Line, -1));
            //}
        }

        public Unit SelectedUnit {
            set {
                mSelectedUnit = value;

                string extension = Unit.UnitHelper.GetMatchExtension(mSelectedUnit.FullPath, mSelectedUnit.Type);
                mImplementation = mSelectedUnit.FullPath;
                mHeader = Path.ChangeExtension(mSelectedUnit.FullPath, extension);
            }
        }

        public void ClearNodes() {
            ClassTreeView.BeginUpdate();
            ClassTreeView.Nodes.Clear();
            ClassTreeView.EndUpdate();
        }

        private void RefreshNodes() {
            //CppParser parser = new CppParser();
            //parser.Parse(mUnit.FullPath, true);

            mStatements = new List<Statement>();// ParserManager.Instance.Cache.Statements;

            ClassTreeView.SuspendLayout();
            ClassTreeView.Sorted = false;
            ClassTreeView.BeginUpdate();

            ClassTreeView.Nodes.Clear();
            ClassTreeView.ImageList = ImageList;
            ClassTreeView.ItemHeight = 18;

            AddMembers(null, -1, null);

            ClassTreeView.Sorted = true;
            //ClassTreeView.Sort();

            ClassTreeView.EndUpdate();
            ClassTreeView.ResumeLayout();
        }

        //TODO : move to cache manager
        private int FindStatementById(int id) {
            int result = -1;
            foreach (Statement statement in mStatements) {
                if (statement.Id == id) {
                    return id;
                }
            }
            return result;
        }

        private List<Statement> AddFromStatement(Statement statement) {
            List<Statement> result = new List<Statement>();
            if (statement.InheritsFrom == null) {
                return result;
            }
            foreach (Statement st in statement.InheritsFrom) {
                foreach (Statement inheritance in st.InheritsFrom) {
                    result.Add(inheritance);
                }
            }
            return result;
        }

        private void AddMembers(TreeNode node, int index, Statement parentStatement, TreeNode parentNode = null) {
            /*
            bool inherited = false;
            TreeNode startNode;
            TreeNode statementNode;
            TreeNode currentNode;

            Statement statement;
            Statement parentStatement = null;

            void AddStatementNode(TreeNode n) {
                Statement st = n.Tag as Statement;
                TreeNode newNode = new TreeNode() {
                    Text = st.Command,
                    Tag = statement,
                    ToolTipText = statement.Definition
                };
                SetNodeImages(newNode, statement);
                if (st.StatementType == StatementTypeEnum.Class) {
                    AddMembers(newNode, n);
                }
            }

            if (!mShowInheritance && parentNode != null) {
                startNode = parentNode.NextNode;
            }
            else {
                if (ClassTreeView.Nodes.Count == 0) {
                    startNode = node;
                }
                else {
                    startNode = ClassTreeView.Nodes[0];
                }
                
            }

            // create folders that have this branch as parent
            if (parentNode != null) {
                parentStatement = (Statement)parentNode.Tag;
            }
            else {
                parentStatement = null;
            }

            List<Statement> inheritanceList = new List<Statement>();

            // allow inheritance propagation
            if (mShowInheritance && parentStatement != null && parentStatement.StatementType == StatementTypeEnum.Class) {
                // Add first level inheritance
                inheritanceList = AddFromStatement(parentStatement);

                // then process inheritance of inherited items
                foreach (Statement st in inheritanceList) {
                    st.InheritsFrom.AddRange(AddFromStatement(st));
                }
            }

            // Walk all the statements
            inherited = false;
            statementNode = startNode;
            */
            bool inherited = false;
            int from = (!mShowInheritance && index >= 0) ? index : 0;
            List<string> inheritanceList = new List<string>();

            // allow inheritance propagation
            if ((mShowInheritance && index != -1) && mStatements[index].StatementType == StatementTypeEnum.Class) {
                // follow the inheritance tree all the way up.
                // this code does not work for C++ polymorphic classes
                int tmp = index;
                int tmpI = tmp;
                string tmpS = "";

                /*
                while (tmp != -1) {
                    tmpS = mStatements[tmpI].InheritsFrom;
                    bool result = Int32.TryParse(tmpS, out tmp);
                    tmpI = FindStatementById(tmp);
                    if (!result) {
                        tmp = -1;
                    }
                    if (inheritanceList.IndexOf(tmpS) > -1) {
                        tmp = -1;
                    }
                    if (tmp != -1) {
                        inheritanceList.Add(tmpS);
                    }
                }
                */
            }
            else {
                inheritanceList.Clear();
            }
            for (int i = from; i < mStatements.Count; i++) {
                Statement statement = mStatements[i];
                if (!statement.Visible) {
                    continue;
                }
                if (parentStatement != null && statement.Parent != null && (statement.Parent.Id != parentStatement.Id)) {
                    inherited = mShowInheritance && inheritanceList.IndexOf(statement.Parent.Id.ToString()) > -1;
                    if (!inherited) {
                        continue;
                    }
                }
                StringBuilder sb = new StringBuilder();
                if (mShowDetails) {
                    sb.Append(statement.Command);
                    sb.Append(statement.Arguments);
                    if (!string.IsNullOrEmpty(statement.Type)) {
                        sb.Append(": ").Append(statement.Type);
                    }
                    else {
                        if (statement.StatementType == StatementTypeEnum.Constructor || statement.StatementType == StatementTypeEnum.Destructor) {
                            sb.Append(": ").Append(statement.StatementType);
                        }
                    }
                }
                else {
                    sb.Append(statement.Command);
                }
                TreeNode newNode = new TreeNode() {
                    Text = sb.ToString(),
                    Tag = statement,
                };
                if (node == null) {
                    ClassTreeView.Nodes.Add(newNode);
                }
                else {
                    node.Nodes.Add(newNode);
                }
                SetNodeImages(newNode, statement);
                if (statement.StatementType == StatementTypeEnum.Class && i != index) {
                    AddMembers(newNode, i, statement);
                }
            }
            /*
                while (statementNode != null) {
                statement = (Statement) statementNode.Tag;
                currentNode = statementNode; // remember current node
                statementNode = statementNode.NextNode; // step to next node up here BEFORE calls to continue

                // Do not print statements marked invisible for the class browser
                if (!statement.Visible || statement.mTemporary) {
                    continue;
                }

                // Prevent infinite parent/child loops
                if (statement.Id == parentStatement.Id) {
                    continue;
                }

                // Stop the current recurse when we run out of children
                if (statement.Parent.Id != parentStatement.Id) {
                    inherited = mShowInheritance && inheritanceList.Contains(statement.Parent);
                    if (!inherited) {
                        continue;
                    }
                }

                // Only do inheritance checking when absolutely needed
                switch (mFilter) {
                    case ClassViewFilterEnum.AllFiles:
                        AddStatementNode(currentNode);
                        break;
                }
            */
            /*
            if ((mFilter == ClassViewFilterEnum.AllFiles) ||
                ((mFilter == ClassViewFilterEnum.ProjectFiles) && (statement.mInProject || inherited)) ||
                ((mFilter == ClassViewFilterEnum.CurrentFile) && ((statement.Filename.Equals(mHeader, StringComparison.InvariantCultureIgnoreCase) ||
                (statement.Filename.Equals(mImplementation, StringComparison.InvariantCultureIgnoreCase) || inherited))))) {
                StringBuilder sb = new StringBuilder();
                if (mShowDetails) {
                    sb.Append(statement.Command);
                    sb.Append(statement.mMethodArgs);
                    if (!string.IsNullOrEmpty(statement.Type)) {
                        sb.Append(": ").Append(statement.Type);
                    }
                    else {
                        if (statement.StatementType == StatementTypeEnum.Constructor || statement.StatementType == StatementTypeEnum.Destructor) {
                            sb.Append(": ").Append(statement.StatementType);
                        }
                    }
                }
                else {
                    sb.Append(statement.Command);
                }
                TreeNode newNode = new TreeNode() {
                    Text = sb.ToString(),
                    Tag = statement,
                    ToolTipText = statement.Definition
                };
                if (node == null) {
                    ClassTreeView.Nodes.Add(newNode);
                }
                else {
                    node.Nodes.Add(newNode);
                }
                SetNodeImages(newNode, statement);
                if (statement.StatementType == StatementTypeEnum.Class) {
                    AddMembers(newNode, statement);
                }
            }
            */
        }

        private void SetNodeImages(TreeNode node, Statement statement) {
            bool bInherited = false;// mShowInheritance && node.Parent != null && (((Statement) node.Parent.Tag).Id != ((Statement) node.Tag).ParentId);
            switch (statement.StatementType) {
                case StatementTypeEnum.Class:
                    node.ImageIndex = 0;
                    break;
                case StatementTypeEnum.Variable:
                case StatementTypeEnum.Enum:
                    switch (statement.ClassScope) {
                        case StatementClassScopeTypeEnum.Private:
                            node.ImageIndex = 9;
                            break;
                        case StatementClassScopeTypeEnum.Protected:
                            if (!bInherited) {
                                node.ImageIndex = 10;
                            }
                            else {
                                node.ImageIndex = 8;
                            }
                            break;
                        case StatementClassScopeTypeEnum.Public:
                            if (!bInherited) {
                                node.ImageIndex = 11;
                            }
                            else {
                                node.ImageIndex = 7;
                            }
                            break;
                        case StatementClassScopeTypeEnum.Published:
                            if (!bInherited) {
                                node.ImageIndex = 11;
                            }
                            else {
                                node.ImageIndex = 7;
                            }
                            break;
                        default:
                            node.ImageIndex = 11;
                            break;
                    }
                    break;
                case StatementTypeEnum.Function:
                case StatementTypeEnum.Constructor:
                case StatementTypeEnum.Destructor:
                    switch (statement.ClassScope) {
                        case StatementClassScopeTypeEnum.Private:
                            node.ImageIndex = 4;
                            break;
                        case StatementClassScopeTypeEnum.Protected:
                            if (!bInherited) {
                                node.ImageIndex = 5;
                            }
                            else {
                                node.ImageIndex = 3;
                            }
                            break;
                        case StatementClassScopeTypeEnum.Public:
                            if (!bInherited) {
                                node.ImageIndex = 6;
                            }
                            else {
                                node.ImageIndex = 2;
                            }
                            break;
                        case StatementClassScopeTypeEnum.Published:
                            if (!bInherited) {
                                node.ImageIndex = 6;
                            }
                            else {
                                node.ImageIndex = 2;
                            }
                            break;
                        default:
                            node.ImageIndex = 6;
                            break;
                    }
                    break;
            }
            node.SelectedImageIndex = node.ImageIndex;
        }

        private void NewClassToolStripMenuItemClickEvent(object sender, EventArgs e) {
            NewClassClicked?.Invoke(sender, e);
        }

        private void ShowInheritedMembersToolStripMenuItemClickEvent(object sender, EventArgs e) {
            mShowInheritance = !mShowInheritance;
            ShowInheritedMembersToolStripMenuItem.Checked = mShowInheritance;
            RefreshNodes();
            ApplyConfiguration();
        }

        private void DetailedViewToolStripMenuItemClickEvent(object sender, EventArgs e) {
            mShowDetails = !mShowDetails;
            ShowDetailsToolStripMenuItem.Checked = mShowDetails;
            RefreshNodes();
            ApplyConfiguration();
        }

        private void AllFilesToolStripMenuItemClickEvent(object sender, EventArgs e) {
            mFilter = ClassViewFilterEnum.AllFiles;
            //AllProjectFilesToolStripMenuItem.Checked = false;
            //OnlyCurrentFileToolStripMenuItem.Checked = false;
            RefreshNodes();
            ApplyConfiguration();
        }

        private void AllProjectFilesToolStripMenuItemClickEvent(object sender, EventArgs e) {
            mFilter = ClassViewFilterEnum.ProjectFiles;
            //AllFilesToolStripMenuItem.Checked = false;
            //OnlyCurrentFileToolStripMenuItem.Checked = false;
            RefreshNodes();
            ApplyConfiguration();
        }

        private void OnlyCurrentFileToolStripMenuItemClickEvent(object sender, EventArgs e) {
            mFilter = ClassViewFilterEnum.CurrentFile;
            //AllFilesToolStripMenuItem.Checked = false;
            //AllProjectFilesToolStripMenuItem.Checked = false;
            RefreshNodes();
            ApplyConfiguration();
        }

        private void ApplyConfiguration() {
            if (mConfiguration == null) {
                return;
            }
            //mConfiguration.Editor.ClassBrowsing.ShowInheritedMembers = mShowInheritance;
            //mConfiguration.Editor.ClassBrowsing.ShowDetails = mShowDetails;
            //mConfiguration.Editor.ClassBrowsing.Filter = mFilter;

            // apply changes to config file;
            ConfigurationSingleton.Instance.DevCpp = mConfiguration;
            ConfigurationSingleton.Instance.Save();
        }

        private void ClassViewContextMenuStripOpeningEvent(object sender, CancelEventArgs e) {
            mConfiguration = DevCpp.Configuration.ConfigurationSingleton.Instance.DevCpp;
        }

        private void ClassViewLoadEvent(object sender, EventArgs e) {
            if (!DesignMode) {
                //mShowDetails = DevCpp.Configuration.ConfigurationSingleton.Instance.DevCpp.Editor.ClassBrowsing.ShowDetails;
                //mShowInheritance = DevCpp.Configuration.ConfigurationSingleton.Instance.DevCpp.Editor.ClassBrowsing.ShowInheritedMembers;
                //mFilter = DevCpp.Configuration.ConfigurationSingleton.Instance.DevCpp.Editor.ClassBrowsing.Filter;

                ShowDetailsToolStripMenuItem.Checked = mShowDetails;
                ShowInheritedMembersToolStripMenuItem.Checked = mShowInheritance;

                if (mFilter == ClassViewFilterEnum.AllFiles) {

                }
            }


            if (mSampleMode) {
                BuildSample();
                return;
            }

            AllFilesToolStripMenuItemClickEvent(this, null);

            /*
            ParserManager.Instance.ParsingEvent += delegate
            {
                Invoke(new MethodInvoker(delegate ()
                {
                    RefreshNodes();
                })
            );
            };
            */
        }

        private void BuildSample() {
            mStatements = new List<Statement>();
            mStatements.Add(new Statement() {
                Id = 1,
                Command = "Dog",
                Arguments = "()",
                IsDefinition = true,
                StatementType = StatementTypeEnum.Class,
                Type = "class",
                ClassScope = StatementClassScopeTypeEnum.Public,
                Scope = StatementScopeTypeEnum.Global,
                Visible = true,
            });
            mStatements.Add(new Statement() {
                Id = 2,
                Parent = mStatements[0],
                Command = "bark",
                Arguments = "()",
                Type = "void",
                ClassScope = StatementClassScopeTypeEnum.None,
                StatementType = StatementTypeEnum.Function,
                Scope = StatementScopeTypeEnum.ClassLocal,
                Visible = true,
            });

            ClassTreeView.SuspendLayout();
            ClassTreeView.Sorted = false;
            ClassTreeView.BeginUpdate();

            ClassTreeView.Nodes.Clear();
            ClassTreeView.ImageList = ImageList;
            ClassTreeView.ItemHeight = 18;

            AddMembers(null, -1, null);

            ClassTreeView.Sorted = true;
            //ClassTreeView.Sort();

            ClassTreeView.EndUpdate();
            ClassTreeView.ResumeLayout();
        }

        private void GoToImplementationToolStripMenuItemClickEvent(object sender, EventArgs e) {
            /*
            TreeNode node = ClassTreeView.SelectedNode;
            Statement statement = (Statement) node.Tag;
            ViewItemClick?.Invoke(this, new UnitArgs(statement.Filename, statement.Line, -1));
            */
        }

        private void GoToDeclarationToolStripMenuItemClickEvent(object sender, EventArgs e) {
            /*
            TreeNode node = ClassTreeView.SelectedNode;
            Statement statement = (Statement) node.Tag;
            ViewItemClick?.Invoke(this, new UnitArgs(statement._DeclImplFileName, statement._DeclImplLine, -1));
            */
        }

        private void ClassTreeView_AfterSelect(object sender, TreeViewEventArgs e) {
            /*
            TreeNode node = ClassTreeView.SelectedNode;
            Statement statement = (Statement)node.Tag;
            ViewItemClick?.Invoke(this, new UnitArgs(statement.Filename, statement.Line, -1));
            */
        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e) {

        }
    }
}
