using DevCpp.Debugger;
using DevCpp.Debugger.Entities;
using DevCpp.Debugger.Impl;
using DevCpp.UI.Controls.Generic;
using DevCpp.UI.Dialogs;
using DevCpp.UI.Dialogs.Generics;
using DevCpp.UI.Views.Bottom;
using DevCpp.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static DevCpp.Debugger.DebugSession;

namespace DevCpp.UI.Views
{

    public partial class WatchView : DevCppViewBase {

        private BindingSource mBindingSource;
        private BindingList<WatchModel> mWatchesModelCollection = new BindingList<WatchModel>();
        private ObjectTreeListViewTextAndButtonRenderer mButtonRenderer = new ObjectTreeListViewTextAndButtonRenderer(); //renderer

        private static readonly Random mRandom = new Random();

        public event EventHandler<UnitArgs> ViewItemDoubleClick;
        public event EventHandler<UnitArgs> ViewItemClick;

        private DebugSessionStateChanged mStateChangedHandler;
        private DebugSessionWatchesChanged mWatchesChangedHandler;

        public WatchView(string viewName) : base(viewName) {

            InitializeComponent();
            Name = "Watches";
            Dock = DockStyle.Fill;

            WatchesDataTreeListView.AutoGenerateColumns = false;
            mBindingSource = new BindingSource();
            mBindingSource.DataSource = mWatchesModelCollection;

            WatchesDataTreeListView.DataSource = mBindingSource;

            WatchesDataTreeListView.CanExpandGetter += delegate (object o) {
                WatchModel watchModel = (WatchModel)o;
                return watchModel.HasChildren && WatchesDataTreeListView.IsDisabled(watchModel) == false;
            };

            WatchesDataTreeListView.ChildrenGetter += delegate (object o) {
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
                                Id = GetRandomId(),
                                Parent = watchModel,
                                DisplayName = variable.Expression,
                                WatchModelValue = watchModelValue, //variable.Value,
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

            WatchesDataTreeListView.FormatCell += delegate (object sender, BrightIdeasSoftware.FormatCellEventArgs e) {
                if (e.ColumnIndex == this.ValueColumn.Index) {
                    WatchModel watchModel = (WatchModel)e.Model;
                    if (watchModel.WatchModelValue == null) {
                        e.SubItem.Text = "Invalid variable or variable not in scope";
                    }
                    else {
                        e.SubItem.Text = GetWatchValue(watchModel); //watchModel.Value;
                        if (watchModel.HasChanged) {
                            e.SubItem.ForeColor = Color.Red;
                        }
                    }

                }
            };

            WatchesDataTreeListView.GetColumn(1).Renderer = mButtonRenderer;
            WatchesDataTreeListView.GetColumn(1).IsButton = true;

            WatchesDataTreeListView.ButtonClick += delegate (object sender, BrightIdeasSoftware.CellClickEventArgs e) {
                WatchModel watchModel = (WatchModel)e.Model;
                new WatchVisualizerDialog(watchModel.DisplayName, watchModel.WatchModelValue.Value).ShowDialog();
            };

            WatchesDataTreeListView.RowHeight = 21;
            WatchesDataTreeListView.TreeColumnRenderer.IsShowLines = true;
            WatchesDataTreeListView.AutoSizeColumns();
            WatchesDataTreeListView.RootKeyValue = null;

#if !DEBUG
            if (WatchesDataTreeListView.Columns.Count > 3) {
                WatchesDataTreeListView.GetColumn(3).IsVisible = false;
                WatchesDataTreeListView.GetColumn(4).IsVisible = false;
            }
#endif
            WatchesDataTreeListView.RebuildColumns();
        }

        private int GetRandomId() {
            return mRandom.Next(900000, 999999);
        }

        private void AddWatchToolStripMenuItemClickEvent(object sender, EventArgs e) {
            InputDialog dialog = new InputDialog() {
                Title = "Add Watch",
                Text = "Type the variable name to watch",
                AllowEmpty = false,
                CheckInvalidFilenameChars = false,
            };
            if (dialog.ShowDialog() == DialogResult.OK) {
                string variableName = dialog.Input;
                DebugSession.Instance.Watches.Add(new Watch() { Name = variableName });
            }
        }

        private void DeleteWatchToolStripMenuItemClickEvent(object sender, EventArgs e) {
            WatchModel watchModel = (WatchModel)mBindingSource.Current;
            Watch watchToRemove = DebugSession.Instance.Watches.FirstOrDefault(w => w.Id == watchModel.Id);
            if (watchToRemove != null) {
                DebugSession.Instance.Watches.Remove(watchToRemove);
            }
        }

        private void ContextMenuStripOpeningEvent(object sender, CancelEventArgs e) {
            if (DebugSession.Instance.State != DebugSession.DebugSessionStateEnum.Stopped) {
                e.Cancel = true;
                return;
            }
            WatchModel watchModel = (WatchModel)WatchesDataTreeListView.SelectedObject;
            if (watchModel != null && watchModel.Parent == null) {
                DeleteWatchToolStripMenuItem.Enabled = true;
            }
            else {
                DeleteWatchToolStripMenuItem.Enabled = false;
            }
        }

        private void ShowHexadecimalValuesToolStripMenuItemClickEvent(object sender, EventArgs e) {
            WatchesDataTreeListView.Invalidate();
        }

        private void CopyToolStripMenuItemClickEvent(object sender, EventArgs e) {
            WatchModel watchModel = (WatchModel)WatchesDataTreeListView.SelectedObject;
            Clipboard.SetText(string.Join("\t", new string[] { watchModel.DisplayName, watchModel.WatchModelValue.Value, watchModel.Type }));
        }

        private void CopyValueToolStripMenuItemClickEvent(object sender, EventArgs e) {
            WatchModel watchModel = (WatchModel)WatchesDataTreeListView.SelectedObject;
            Clipboard.SetText(watchModel.WatchModelValue.Value);
        }

        private void ShowLinesToolStripMenuItemClickEvent(object sender, EventArgs e) {
            WatchesDataTreeListView.TreeColumnRenderer.IsShowLines = ShowLinesToolStripMenuItem.Checked;
        }

        private string GetWatchValue(WatchModel watchModel) {
            if (ShowHexadecimalValuesToolStripMenuItem.Checked) {
                return watchModel.WatchModelValue.AsHexadecimal;
            }
            return watchModel.WatchModelValue.Value;
        }

        public override void OnActivate() {
            base.OnActivate();

            mStateChangedHandler = delegate (DebugSessionStateChangedEventArgs ea) {
                if (ea.State == DebugSessionStateEnum.Stopped) {
                    Invoke((MethodInvoker)(() => {
                        List<WatchModel> watchModels = CollectionExtension.Flatten(mWatchesModelCollection.ToList()).ToList();
                        if (watchModels != null) {
                            foreach (WatchModel watchModel in watchModels) {
                                watchModel.HasChanged = false;
                            }
                        }
                        WatchesDataTreeListView.EnableObjects(mWatchesModelCollection.ToList());
                        WatchesDataTreeListView.Refresh();
                    }));
                }
                else if (ea.State == DebugSessionStateEnum.Running) {
                    Invoke((MethodInvoker)(() => {
                        List<WatchModel> watchModels = CollectionExtension.Flatten(mWatchesModelCollection.ToList()).ToList();
                        if (watchModels != null) {
                            foreach (WatchModel watchModel in watchModels) {
                                watchModel.HasChanged = false;
                            }
                        }
                        WatchesDataTreeListView.DisableObjects(mWatchesModelCollection.ToList());
                    }));
                }
            };

            DebugSession.Instance.StateChanged += mStateChangedHandler;

            mWatchesChangedHandler = delegate (DebugSessionWatchesEventArgs e) { 
                if (e.Action == DebugSessionWatchesEventArgs.ActionEnum.Added) {

                    IWatchModelValue watchModelValue = WatchModelValueHelper.CreateWatchModelValue(e.Watch.VariableValue, e.Watch.Variable?.Type);

                    WatchModel watchModel = new WatchModel() {
                        Id = e.Watch.Id,
                        Parent = null,
                        DisplayName = e.Watch.Name,
                        WatchModelValue = watchModelValue,
                        Type = e.Watch.Variable?.DisplayHint ?? e.Watch.Variable?.Type, // e.Watch.Variable == null ? null : e.Watch.Variable.Type,
                        HasChildren = e.Watch.Variable == null ? false : e.Watch.Variable.GetNumberOfChildren() > 0 ? true : false,
                        Key = e.Watch.Variable == null ? null : e.Watch.Variable.Name
                    };
                    if (watchModel.HasChildren) {
                        watchModel.Children = new List<WatchModel>();

                        foreach (Variable variable in e.Watch.Variable.Children) {

                            watchModelValue = WatchModelValueHelper.CreateWatchModelValue(variable.Value, variable.Type);

                            WatchModel childWatchModel = new WatchModel() {
                                Id = GetRandomId(),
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
                    mWatchesModelCollection.Add(watchModel);
                }
                else if (e.Action == DebugSessionWatchesEventArgs.ActionEnum.Removed) {
                    WatchModel watchModel = mWatchesModelCollection.FirstOrDefault(wm => wm.Id == e.Watch.Id); //mWatchesCollection.FindVariable(e.Watch.Name);
                    if (watchModel != null) {
                        mWatchesModelCollection.Remove(watchModel);
                    }
                }
                else if (e.Action == DebugSessionWatchesEventArgs.ActionEnum.Modified) {
                    if (e.Variable == null) {
                        return;
                    }
                    WatchModel watchModel = mWatchesModelCollection.FindVariable(e.Variable.Name);

                    if (watchModel != null) {

                        IWatchModelValue watchModelValue = WatchModelValueHelper.CreateWatchModelValue(e.Variable.Value, e.Variable.Type);

                        watchModel.WatchModelValue = watchModelValue; //e.Variable.Value;
                        // if Value is null, we need to delete all children as they are not valid anymore
                        if (watchModel.WatchModelValue == null) {
                            watchModel.Children = new List<WatchModel>();
                            watchModel.HasChildren = false;
                            watchModel.Type = null;
                        }
                        watchModel.HasChanged = true;
                        WatchesDataTreeListView.RefreshObject(watchModel);
                    }
                    else {
                        // we may have a new initialized watch
                        WatchModel newWatchModel = mWatchesModelCollection.FirstOrDefault(w => w.DisplayName == e.Watch.Name);

                        IWatchModelValue watchModelValue = WatchModelValueHelper.CreateWatchModelValue(e.Watch.VariableValue, e.Variable.Type);

                        newWatchModel.WatchModelValue = watchModelValue; // e.Variable.Value;
                        newWatchModel.Type = e.Variable.DisplayHint ?? e.Variable.Type;
                        newWatchModel.HasChildren = e.Watch.Variable == null ? false : e.Watch.Variable.GetNumberOfChildren() > 0 ? true : false;
                        newWatchModel.Key = e.Watch.Variable == null ? null : e.Watch.Variable.Name;

                        if (newWatchModel.HasChildren) {
                            newWatchModel.Children = new List<WatchModel>();
                            foreach (Variable variable in e.Watch.Variable.Children) {

                                watchModelValue = WatchModelValueHelper.CreateWatchModelValue(variable.Value, variable.Type);

                                WatchModel childNewWatchModel = new WatchModel() {
                                    Id = GetRandomId(),
                                    Parent = newWatchModel,
                                    DisplayName = variable.Expression,
                                    WatchModelValue = watchModelValue, // variable.Value,
                                    Type = variable.DisplayHint ?? variable.Type,
                                    HasChildren = variable.GetNumberOfChildren() > 0 ? true : false,
                                    Key = variable.Name
                                };

                                newWatchModel.Children.Add(childNewWatchModel);
                            }
                        }
                        WatchesDataTreeListView.RefreshObject(newWatchModel);
                    }
                }
                else if (e.Action == DebugSessionWatchesEventArgs.ActionEnum.Reset) {
                    mWatchesModelCollection.Clear();
                }
            };

            DebugSession.Instance.WatchesChanged += mWatchesChangedHandler;
        }

        public override void OnDeactivate() {
            base.OnDeactivate();

            DebugSession.Instance.StateChanged -= mStateChangedHandler;
            DebugSession.Instance.WatchesChanged -= mWatchesChangedHandler;
        }
    }
}
