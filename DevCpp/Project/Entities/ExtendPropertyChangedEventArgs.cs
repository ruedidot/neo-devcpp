using System.ComponentModel;

namespace DevCpp.Project.Entities {
	internal class ExtendPropertyChangedEventArgs<T> : PropertyChangedEventArgs {
		public ExtendPropertyChangedEventArgs(T newValue, T oldValue, string propertyName) : base(propertyName) {
		}
	}
}