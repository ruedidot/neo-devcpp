using DevCpp.Debugger.Impl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Debugger.Entities {
	public class Variable : INotifyPropertyChanged {

		private string mName;
		private string mDisplayName;
		private string mType;
		private string mValue;
		private string mExpression;
		private bool mIsDynamic;
		private string mDisplayHint;
		private int mNumberChildren = 0;
		private bool mHasMore = false;
		private bool mIsDeleted = false;
		private List<Variable> mChildren;

		public event PropertyChangedEventHandler PropertyChanged;

		private void NotifyPropertyChanged(String info) {
			if (PropertyChanged != null) {
				PropertyChanged(this, new PropertyChangedEventArgs(info));
			}
		}

		public Variable() {
			mChildren = new List<Variable>();
		}

		public string Name {
			get {
				return mName;
			}
			set {
				mName = value;
			}
		}

		public string DisplayName {
			get {
				if (mDisplayName == null)
				{
					return mName; // hack for now
				}
				return mDisplayName;
			}
			set {
				mDisplayName = value;
			}
		}

		/*
		public string CanonicalName {
			get {
				int index = mName.IndexOf(':');
				if (index != -1) {
					return mName.Substring(index + 1);
				}
				return mName;
			}
		}
		*/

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

		public List<Variable> Children {
			get {
				return mChildren;
			}
		}

		internal bool IsDeleted {
			get {
				return mIsDeleted;
			}
			private set {
				mIsDeleted = value;
			}
		}

		internal static Variable Parse(MIOutputMessage message) {
			if (message.ResultClass == OutputRecordResultClassEnum.Error) {
				return null;
			}
			return Parse(message.ResultRecords);
		}

		private static Variable Parse(List<MIResult> results) {
			Variable variable = new Variable();

			foreach (MIResult result in results) {
				if (result.Variable.Equals("ndeleted")) { // from -var-delete
					variable.IsDeleted = result.Value.Equals("1") ? true : false;
					return variable;
				}
				if (result.Variable.Equals("name")) {
					variable.Name = result.Value;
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
			}
			return variable;
		}

		internal static List<Variable> ParseChildren(MIOutputMessage message) {
			return ParseChildren(message.ResultRecords);
		}

		private static List<Variable> ParseChildren(List<MIResult> results) {
			List<Variable> children = new List<Variable>();
			if (results[0].Variable.Equals("numchild")) {
				MIResult result = results.FirstOrDefault(c => c.Variable == "children");
				if (result != null) {
					foreach (MIResult child in result.Results) {
						Variable variable = Parse(child.Results);

						//if (variable.Expression.Equals("public")) {
						//	var a = ParseChildren(child.Results);
						//}
						//else {
							children.Add(variable);
						//}
					}
				}
			}
			return children;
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

		public static string[] GetChildNames(string variableName) 
		{
			if (string.IsNullOrWhiteSpace(variableName)) {
				return new string[] { };
			}
			string[] tokens = variableName.Split(new char[] { '.' });
			if (tokens.Length == 1) {
                return new string[] { };
            }
			return new ArraySegment<string>(tokens, 1, tokens.Length - 1).ToArray();
		}
	}
}
