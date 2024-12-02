using DevCpp.Debugger.Impl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Debugger.Entities {
	public class VariableUpdate : INotifyPropertyChanged {

		private string mName;
		private string mType;
		private string mValue;
		private string mExpression;
		private bool mIsDynamic;
		private string mDisplayHint;
		private int mNumberChildren = 0;
		private bool mInScope = false;
		private bool mTypeChanged = false;
		private bool mHasMore = false;

		public event PropertyChangedEventHandler PropertyChanged;

		private void NotifyPropertyChanged(String info) {
			if (PropertyChanged != null) {
				PropertyChanged(this, new PropertyChangedEventArgs(info));
			}
		}

		public string Key {
			get {
				return mName;
			}
			set {
				mName = value;
			}
		}

        public string RootName {
			get {
				if (string.IsNullOrWhiteSpace(mName)) {
					return string.Empty;
				}
				return mName.Split(new char[] { '.' })[0];
			}
        }

        public string Name {
			get {
				int i = mName.LastIndexOf(".");
				if (i == -1) {
					return CanonicalName;
				}
				return mName.Substring(i + 1);
			}
			set {
				mName = value;
			}
		}

		public string CanonicalName {
			get {
				int index = mName.IndexOf(':');
				if (index != -1) {
					return mName.Substring(index + 1);
				}
				return mName;
			}
		}

		public string Type {
			get {
				return mType;
			}
			set {
				mType = value;
			}
		}

		public string Value {
			get {
				return mValue;
			}
			set {
				mValue = value;
				NotifyPropertyChanged("Value");
			}
		}

		public string Expression {
			get {
				return (Char.IsDigit(mExpression[0]) ? string.Format("[{0}]", mExpression) : mExpression);
			}
			set {
				mExpression = value;
			}
		}

		internal string DisplayHint {
			get {
				return mDisplayHint;
			}
			set {
				mDisplayHint = value;
			}
		}

		public bool IsDynamic {
			get {
				return mIsDynamic;
			}
			set {
				mIsDynamic = value;
			}
		}

		internal bool InScope
		{
			get
			{
				return mInScope;
			}
			set
			{
				mInScope = value;
			}
		}

		internal bool TypeChanged
		{
			get
			{
				return mTypeChanged;
			}
			set
			{
				mTypeChanged = value;
			}
		}

		public bool HasMore {
			get {
				return mHasMore;
			}
			set {
				mHasMore = value;
			}
		}

		public int GetNumberOfChildren() {
			return mIsDynamic ? (mHasMore ? 1 : 0) : mNumberChildren;
		}

		internal static List<VariableUpdate> Parse(MIOutputMessage message) {
			if (message.ResultClass == OutputRecordResultClassEnum.Error) {
				return null;
			}
			return Parse(message.ResultRecords);
		}

		internal static List<VariableUpdate> Parse(List<MIResult> results) {
			List<VariableUpdate> updates = new List<VariableUpdate>();
			MIResult result = results.FirstOrDefault(c => c.Variable == "changelist");
			if (result == null || results.Count == 0) {
				return updates;
			}
			foreach (MIResult variable in result.Results) {
				VariableUpdate update = VariableUpdate.Parse(variable);
				updates.Add(update);
			}
			return updates;
		}

		private static VariableUpdate Parse(MIResult results) {
			VariableUpdate variable = new VariableUpdate();

			foreach (MIResult result in results.Results) {
				if (result.Variable.Equals("ndeleted")) { // from -var-delete
					return variable; // empty
				}
				if (result.Variable.Equals("name")) {
					variable.Key = result.Value;
				}
				if (result.Variable.Equals("type")) {
					variable.Type = result.Value;
				}
				if (result.Variable.Equals("value")) {
					variable.Value = result.Value;
				}
				if (result.Variable.Equals("numchild")) {
					variable.mNumberChildren = Int32.Parse(result.Value);
				}
				if (result.Variable.Equals("displayhint")) {
					variable.DisplayHint = result.Value;
				}
				if (result.Variable.Equals("has_more")) {
					variable.HasMore = result.Value.Equals("1") ? true : false;
				}
				if (result.Variable.Equals("exp")) {
					variable.Expression = result.Value;
				}
				if (result.Variable.Equals("dynamic")) {
					variable.IsDynamic = result.Value.Equals("1") ? true : false;
				}
				if (result.Variable.Equals("in_scope"))
				{
					variable.InScope = result.Value.Equals("true") ? true : false; 
				}
				if (result.Variable.Equals("type_changed"))
				{
					variable.TypeChanged = result.Value.Equals("true") ? true : false;
				}
			}
			return variable;
		}

		public static void GetObjectFromGdbVarName(string variableName) {

			string topLevelName = GetRootName(variableName);
			string[] childNames = GetChildNames(variableName);

		
		}

		public static string GetRootName(string variableName) {
			if (string.IsNullOrWhiteSpace(variableName)) {
				return string.Empty;
			}
			return variableName.Split(new char[] { '.' })[0];
		}

		public static string[] GetChildNames(string variableName) {
			if (string.IsNullOrWhiteSpace(variableName)) {
				return new string[] { };
			}
			string[] tokens = variableName.Split(new char[] { '.' });
			if (tokens.Length == 1) {
				return tokens;
			}
			return new ArraySegment<string>(tokens, 1, tokens.Length - 1).ToArray();
		}
	}
}
