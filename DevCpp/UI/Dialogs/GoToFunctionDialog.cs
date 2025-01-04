using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevCpp.Parser;
using DevCpp.Project.Entities;

namespace DevCpp.UI.Dialogs {
    public partial class GoToFunctionDialog : Form {
        private Collection<Statement> mFunctions;
        private List<Statement> mStatements = new List<Statement>();
        private BindingSource mBs = new BindingSource();
        private int mLine = -1;
        private Unit mUnit;

        public GoToFunctionDialog() {
            InitializeComponent();
            mStatements = ParserManager.Instance.GetStatements();

            FunctionDataGridView.AutoGenerateColumns = false;
            FunctionColumn.DataPropertyName = "Command";
            TypeColumn.DataPropertyName = "Type";
            ScopeColumn.DefaultCellStyle.NullValue = null;
            LineColumn.DataPropertyName = "Line";
            ScopeColumnHidden.DataPropertyName = "ClassScope";

            FunctionDataGridView.CellFormatting += delegate (object sender, DataGridViewCellFormattingEventArgs e) {
                if (FunctionDataGridView.Columns[e.ColumnIndex].Name.Equals("ScopeColumn")) {
                    string o = FunctionDataGridView[0, e.RowIndex].Value.ToString();
                    StatementClassScopeTypeEnum scope = (StatementClassScopeTypeEnum)Enum.Parse(typeof(StatementClassScopeTypeEnum), o);
                    switch (scope) {
                        case StatementClassScopeTypeEnum.Private:
                            e.Value = ImageList.Images[4];
                            break;
                        case StatementClassScopeTypeEnum.Protected:
                            e.Value = ImageList.Images[5];
                            break;
                        case StatementClassScopeTypeEnum.Public:
                            e.Value = ImageList.Images[6];
                            break;
                        case StatementClassScopeTypeEnum.Published:
                            e.Value = ImageList.Images[6];
                            break;
                        default:
                            e.Value = null;
                            break;
                    }
                }
            };
            DialogResult = DialogResult.No;
        }

        private void CloseButtonClickEvent(object sender, EventArgs e) {
            Close();
        }

        public Unit Unit {
            set {
                mUnit = value;
            }
        }

        public int Line {
            get {
                return mLine;
            }
        }

        private void GoToFunctionDialogShownEvent(object sender, EventArgs e) {
            UpdateFunctionList(mStatements);
            SearchText.Focus();
        }

        private void UpdateFunctionList(List<Statement> statements) {
            FunctionDataGridView.Rows.Clear();

            mBs.DataSource = new BindingList<Statement>(statements)
                .Where(s => (s.IsDefinition == true && s.DefinitionFileName.Equals(mUnit.FullPath, StringComparison.InvariantCultureIgnoreCase)) || (s.IsDefinition == true && s.Filename.Equals(mUnit.FullPath, StringComparison.InvariantCultureIgnoreCase)))
                .Where(w => w.StatementType == StatementTypeEnum.Function || w.StatementType == StatementTypeEnum.Constructor || w.StatementType == StatementTypeEnum.Destructor)
                .OrderBy(o => o.Line).ToList()
                .Select(l => { 
                    if (l.IsDefinition == false) {
                        l.Line = l.Line; 
                    } 
                    else {
                        l.Line = l.DefinitionLine; 
                    }
                    if (l.Parent != null) {
                        l.Command = l.Parent.Command + "::" + l.Command;
                    }
                    return l;
                }).ToList();
            FunctionDataGridView.DataSource = mBs;
            //mBs.Sort = "Declaration ASC";
        }

        private void SearchTextKeyPressEvent(object sender, KeyPressEventArgs e) {
            if (e.KeyChar == (char)13) {
                if (FunctionDataGridView.SelectedRows.Count > 0) {
                    mLine = ((Statement)FunctionDataGridView.SelectedRows[0].DataBoundItem).Line;
                    DialogResult = DialogResult.OK;
                    e.Handled = true;
                    Close();
                }
            }
            e.Handled = false;
        }

        private void SearchTextKeyDownEvent(object sender, KeyEventArgs e) {
            if (e.KeyCode == Keys.Up) {
                FunctionDataGridView.Focus();
                SendKeys.SendWait("{UP}");
                SearchText.Focus();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Down) {
                FunctionDataGridView.Focus();
                SendKeys.SendWait("{DOWN}");
                SearchText.Focus();
                e.Handled = true;
            }
        }

        private void FunctionDataGridViewMouseDoubleClickEvent(object sender, MouseEventArgs e) {
            if (FunctionDataGridView.SelectedRows.Count > 0) {
                mLine = ((Statement)FunctionDataGridView.SelectedRows[0].DataBoundItem).Line;
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void SearchTextTextChangedEvent(object sender, EventArgs e) {
            /*
            var filter = mBs.DataSource = new BindingList<Statement>(mFunctions.ToList())
                         //.Where(s => s._IsDeclaration == true && s._DeclImplFileName.Equals(mUnit.FullPath, StringComparison.InvariantCultureIgnoreCase)
                         // || !s._IsDeclaration && s._filename.Equals(mUnit.FullPath, StringComparison.InvariantCultureIgnoreCase))
                         //.Where(w => w.Kind == StatementKindEnum.Function)
                         .Where(f => f.Declaration.ToUpper().Contains(SearchText.Text.ToUpper()))
                         .OrderBy(o => o.Line).ToList()
                         .Select(l => { if (l.IsDeclaration == false) { l.mLine = l.Line; return l; } else { l.mLine = l._DeclImplLine; return l; } }).ToList();

            FunctionDataGridView.DataSource = filter;
            */
            //mBs.Filter = string.Format("Declaration LIKE '{0}%'", SearchText.Text);
            //mBs.ResetBindings(true);
        }

        private void FunctionDataGridViewMouseClickEvent(object sender, MouseEventArgs e) {
            SearchText.Focus();
        }
    }
}
