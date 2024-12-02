using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace DevCpp.Commands {
    class MenuActionManager {
        private class Action {
            public EventHandler OnExecute {
                get; set;
            }
            public EventHandler OnUpdate {
                get; set;
            }
        }

        private static MenuActionManager mInstance;
        private Dictionary<Object, Action> mActions = new Dictionary<Object, Action>();

        public static MenuActionManager Instance {
            get {
                if (mInstance == null) {
                    mInstance = new MenuActionManager();
                }
                return mInstance;
            }
        }

        private MenuActionManager() {
            Application.Idle += ApplicationIdleEvent;
        }

        void ApplicationIdleEvent(object sender, EventArgs e) {
            foreach (object o in mActions.Keys) {
                Action action = mActions[o];
                if (action != null && action.OnUpdate != null) {
                    action.OnUpdate(this, new EventArgs());
                }
            }
        }

        /*
		public void Bind(ToolStripItem control, MenuShortcut shortcut, EventHandler execute, EventHandler update)
		{
			control.Click += OnExecuteControlEvent;
			if (control.GetType() == typeof(ToolStripMenuItem))
			{
				ToolStripMenuItem item = (ToolStripMenuItem)control;
				item.ShortcutKeys = shortcut.Shortcut;
			}
			_actions.Add(control,
				new Action() { OnExecute = execute, OnUpdate = update }
				);
		}
        */

        public void Bind(ToolStripItem control, EventHandler execute, EventHandler update) {
            control.Click += OnExecuteControlEvent;
            mActions.Add(control,
                new Action() { OnExecute = execute, OnUpdate = update }
                );
        }

        public void Bind(ToolStripItem control, ICommand command, object parameter = null) {
            //control.Click += OnExecuteControlEvent;
            //_actions.Add(control, new Action() { Command = command, Parameter = parameter });
        }

        public void Unbind(ToolStripItem control) {
            if (mActions.ContainsKey(control)) {
                mActions.Remove(control);
            }
        }

        private void OnExecuteControlEvent(object sender, EventArgs e) {
            if (mActions.ContainsKey(sender)) {
                if (mActions[sender].OnExecute != null) {
                    mActions[sender].OnExecute(this, new EventArgs());
                }
            }
        }

        public void Invoke(ICommand command, object parameter = null) {
            command.Execute(parameter);
        }

        public void Invoke(object sender) {
            if (mActions.ContainsKey(sender)) {
                //if (_commands[sender] is IDynamicCommand)
                //{
                //    ((IDynamicCommand)_commands[sender]).Execute(sender);
                //}
                //else
                //{
                Action holder = mActions[sender];
                //ICommand command = holder.Command;
                //Object parameter = holder.Parameter;
                //command.Execute(parameter);
                //((ICommand)_commands[sender]).Execute(parameter);
                //}
            }
        }
    }
}
