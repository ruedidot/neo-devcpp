namespace DevCpp.Debugger.Impl {
	public class LogOutputStreamMessage {
		private string mLogMessage;

        public LogOutputStreamMessage() {
        }

        public LogOutputStreamMessage(string logMessage) {
            mLogMessage = logMessage;
		}

		public string LogMessage {
			get {
				return mLogMessage;
			}
			set {
				mLogMessage = value;
			}
		}

        internal static LogOutputStreamMessage Parse(MIOutputMessage message) {
            if (message != null && message.ResultRecords.Count > 0 && !string.IsNullOrWhiteSpace(message.ResultRecords[0].Value)) {
                return new LogOutputStreamMessage() {
                    LogMessage = message.ResultRecords[0].Value.Replace("\\n", "").Replace("\\t", "    ").Replace("\\\"", "'")
                };
            }
            return new LogOutputStreamMessage();
        }
	}
}