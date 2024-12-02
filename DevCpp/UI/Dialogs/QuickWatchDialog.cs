using BrightIdeasSoftware;
using DevCpp.Debugger;
using DevCpp.Debugger.Entities;
using DevCpp.Debugger.Impl;
using DevCpp.Release;
using DevCpp.UI.Controls.Generic;
using DevCpp.UI.Dialogs.Generics;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DevCpp.UI.Dialogs {
    public partial class QuickWatchDialog : Form {

        private Variable mVariable;
        private BindingList<WatchModel> mWatchModelList;
        private int mWatchId = 1;
        private ObjectTreeListViewTextAndButtonRenderer mButtonRenderer = new ObjectTreeListViewTextAndButtonRenderer(); //renderer

        public QuickWatchDialog() {
            InitializeComponent();

            EvaluationDataTreeListView.AutoGenerateColumns = false;

            EvaluationDataTreeListView.CanExpandGetter += delegate (object o) {
                return ((WatchModel)o).HasChildren;
            };

            EvaluationDataTreeListView.ChildrenGetter += delegate (object o) {
                WatchModel watchModel = (WatchModel)o;
                List<WatchModel> children = new List<WatchModel>();

                if (watchModel != null && watchModel.Parent != null) {

                    if (watchModel.Children != null) {
                        return watchModel.Children;
                    }
                    Variable evaluation = DebugSession.Instance.EvaluateExpression(watchModel.Key, true);

                    if (evaluation.Children != null) {
                        watchModel.Children = new List<WatchModel>();
                        foreach (Variable variable in evaluation.Children) {

                            IWatchModelValue watchModelValue = WatchModelValueHelper.CreateWatchModelValue(variable.Value, variable.Type);

                            WatchModel childWatchModel = new WatchModel() {
                                Id = mWatchId++,
                                Parent = watchModel,
                                DisplayName = variable.Expression,
                                WatchModelValue = watchModelValue,
                                Type = variable.DisplayHint ?? variable.Type,
                                HasChildren = variable.GetNumberOfChildren() > 0 ? true : false,
                                Key = variable.Name
                            };
                            watchModel.Children.Add(childWatchModel);
                        }
                        return watchModel.Children;
                    }
                }
                return watchModel.Children;
            };

            EvaluationDataTreeListView.GetColumn(1).Renderer = mButtonRenderer;
            EvaluationDataTreeListView.GetColumn(1).IsButton = true;

            EvaluationDataTreeListView.ButtonClick += delegate (object sender, BrightIdeasSoftware.CellClickEventArgs e) {
                WatchModel watchModel = (WatchModel)e.Model;
                new WatchVisualizerDialog(watchModel.DisplayName, watchModel.WatchModelValue.Value).ShowDialog();
            };

            EvaluationDataTreeListView.RowHeight = 21;
            EvaluationDataTreeListView.TreeColumnRenderer.IsShowLines = true;
            EvaluationDataTreeListView.AutoSizeColumns();
            EvaluationDataTreeListView.RootKeyValue = null;

#if !DEBUG
            if (EvaluationDataTreeListView.Columns.Count > 3) {
                EvaluationDataTreeListView.GetColumn(3).IsVisible = false;
                EvaluationDataTreeListView.GetColumn(4).IsVisible = false;
            }
#endif
            EvaluationDataTreeListView.RebuildColumns();
        }

        private void CloseButtonClickEvent(object sender, EventArgs e) {
            // Clean up evaluated variables, if any
            foreach (WatchModel watchData in mWatchModelList) {
                DebugSession.Instance.CleanUpEvaluation(watchData.Key);
            }
            Close();
        }

        private void EvaluateButtonClickEvent(object sender, EventArgs e) {
            if (mWatchModelList != null) {
                DebugSession.Instance.CleanUpEvaluation(mWatchModelList[0].Key);
            }
            mVariable = DebugSession.Instance.EvaluateExpression(VariableTextBox.Text.Trim());
            if (mVariable == null) {
                MessageBoxEx.Show("Impossible to evaluate. Invalid variable or expression.", BuildConfig.ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }

            mWatchModelList = new BindingList<WatchModel>();
            
            IWatchModelValue watchModelValue = WatchModelValueHelper.CreateWatchModelValue(mVariable.Value, mVariable.Type);

            WatchModel watchModel = new WatchModel() {
                Id = mWatchId,
                Parent = null,
                DisplayName = mVariable.DisplayName,
                WatchModelValue = watchModelValue,
                Type = mVariable.DisplayHint ?? mVariable.Type,
                HasChildren = mVariable.GetNumberOfChildren() > 0 ? true : false,
                Key = mVariable.Name
            };

            if (watchModel.HasChildren) {
                watchModel.Children = new List<WatchModel>();

                foreach (Variable variable in mVariable.Children) {

                    watchModelValue = WatchModelValueHelper.CreateWatchModelValue(variable.Value, variable.Type);

                    WatchModel childWatchModel = new WatchModel() {
                        Id = mWatchId++,
                        Parent = watchModel,
                        DisplayName = variable.Expression,
                        WatchModelValue = watchModelValue, //variable.Value,
                        Type = variable.DisplayHint ?? variable.Type,
                        HasChildren = variable.GetNumberOfChildren() > 0 ? true : false,
                        Key = variable.Name
                    };

                    watchModel.Children.Add(childWatchModel);
                }
            }
            mWatchModelList.Add(watchModel);

            EvaluationDataTreeListView.DataSource = mWatchModelList;
#if !DEBUG
            if (EvaluationDataTreeListView.Columns.Count > 3) {
                EvaluationDataTreeListView.GetColumn(3).IsVisible = false;
                EvaluationDataTreeListView.GetColumn(4).IsVisible = false;
            }
#endif
            EvaluationDataTreeListView.RebuildColumns();
        }

        private void VariableTextBoxTextChangedEvent(object sender, EventArgs e) {
            if (VariableTextBox.TextLength > 0) {
                EvaluateButton.Enabled = true;
            }
            else {
                EvaluateButton.Enabled = false;
            }
        }

        private void QuickWatchDialogShownEvent(object sender, EventArgs e) {
            VariableTextBox.Focus();
        }

        private void AddWatchToolStripMenuItemClickEvent(object sender, EventArgs e) {
            object o = EvaluationDataTreeListView.SelectedItem.RowObject;
            DebugSession.Instance.Watches.Add(new Watch() { Name = ((Variable)o).DisplayName });
        }

        private void EvaluationDataTreeListView_SelectedIndexChanged(object sender, EventArgs e) {

        }
    }
}
