using DevCpp.Debugger.Entities;
using System;
using System.Collections.Generic;
using System.Data.Odbc;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DevCpp.Debugger.Impl {
	public enum OutputRecordResultClassEnum {
		NotSet,
		Done,
		Running,
		Connected,
		Error,
		Exit
	}

	public enum OutputTypeEnum {
		OutOfBand,
		ResultRecord
	}

	public enum AsyncRecordTypeEnum {
		/* Async record types */
		NotSet,
		Exec,
		Status,
		Notify,
	}

	public enum StreamRecordTypeEnum {
		/* Stream record types. */
		NotSet,
		Console,
		Target,
		Log
	}

	public enum OutOfBandRecordTypeEnum {
		/* Out of band subtypes. */
		NotSet,
		Async,
		Stream
	}

	public enum AsyncClassEnum {
		NotSet,
		Stopped,
		Running, //?
		Download,
		Library,
		Unknown
	}

	public enum MIResultTypeEnum {
		Const,
		Tuple,
		List
	}

	internal class MIOutOfBandRecord {
		 
	}

	public class MIResult {
		private string mVariable;
		private string mValue;
		private MIResultTypeEnum mType;
		private List<MIResult> mResults = new List<MIResult>();

		public string Variable {
			get => mVariable;
			set => mVariable = value;
		}

		public string Value {
			get => mValue;
			set => mValue = value;
		}

		public MIResultTypeEnum Type {
			get => mType;
			set => mType = value;
		}

		public List<MIResult> Results {
			get => mResults;
			set => mResults = value;
		}
	}

	internal class MIOutputMessage {
		public OutputTypeEnum mOutputType;
		private OutOfBandRecordTypeEnum mOutOfBandRecord;
		private StreamRecordTypeEnum mStreamRecord;
		private AsyncRecordTypeEnum mAsyncRecord;
		private AsyncClassEnum mAsyncClass;
		private OutputRecordResultClassEnum mResultClass;
		
		private string mRawMessage;

		private List<MIResult> mResults = new List<MIResult>();
		private int mToken = -1;
		private static int j = 0;

		internal OutputTypeEnum OutputType {
			get {
				return mOutputType;
			}
			private set {
				mOutputType = value;
			}
		}

		internal AsyncClassEnum AsyncClass {
			get {
				return mAsyncClass;
			}
			private set {
				mAsyncClass = value;
			}
		}

		internal StreamRecordTypeEnum StreamRecord {
			get {
				return mStreamRecord;
			}
			private set {
				mStreamRecord = value;
			}
		}

		internal AsyncRecordTypeEnum AsyncRecord {
			get {
				return mAsyncRecord;
			}
			private set {
				mAsyncRecord = value;
			}
		}

		internal OutputRecordResultClassEnum ResultClass {
			get {
				return mResultClass;
			}
			private set {
				mResultClass = value;
			}
		}

		internal OutOfBandRecordTypeEnum OutOfBandRecord {
			get {
				return mOutOfBandRecord;
			}
			private set {
				mOutOfBandRecord = value;
			}
		}

		internal int Token {
			get {
				return mToken;
			}
			private set {
				mToken = value;
			}
		}

		internal bool HasToken {
			get {
				return mToken == -1 ? false : true;
			}
		}

		internal List<MIResult> ResultRecords {
			get {
				return mResults;
			}
		}

		internal string RawMessage {
			get {
				return mRawMessage;	
			}
			set {
				mRawMessage = value;
			}
		}

		internal static MIOutputMessage Parse(string line) {
			MIOutputMessage message = new MIOutputMessage {
				RawMessage = line
			};

			j = 0;
			if (string.IsNullOrWhiteSpace(line)) {
				return null;
			}

			if (Char.IsDigit(line[0])) { // found a token
				int i = 1;
				for (; i < line.Length; i++) {
					if (!Char.IsDigit(line[i])) {
						break;
					}
				}
				message.Token = Int32.Parse(line.Substring(0, i));
				line = line.Substring(i);
			}

			char identifier = line[0];
			switch (identifier) {
				// result-record
				case '^':
					ParseResultRecord(message, line.Substring(1));
					break;

				// log-stream-output
				case '&':
					LogStream(message, line.Substring(1));
					break;

				// exec-async-output
				case '*':
					ParseExecAsync(message, line.Substring(1));
					break;

				// status-async-output
				case '+':
					ParseStatusAsync(message, line);
					break;

				// console-stream-output
				case '~':
					ConsoleStream(message, line.Substring(1));
					break;

				// notify-async-output
				case '=':
					ParseNotifyAsync(message, line.Substring(1));
					break;

				// target-stream-output
				case '@':
					TargetStream(message, line.Substring(1));
					break;

			}
			return message;
		}

		private static void LogStream(MIOutputMessage message, string line) {
			message.OutOfBandRecord = OutOfBandRecordTypeEnum.Stream;
			message.StreamRecord = StreamRecordTypeEnum.Log;
			Console(message, line);
		}

		private static void ConsoleStream(MIOutputMessage message, string line) {
			message.OutOfBandRecord = OutOfBandRecordTypeEnum.Stream;
			message.StreamRecord = StreamRecordTypeEnum.Console;
			Console(message, line);
		}

		private static void TargetStream(MIOutputMessage message, string line) {
			message.OutOfBandRecord = OutOfBandRecordTypeEnum.Stream;
			message.StreamRecord = StreamRecordTypeEnum.Target;
			Console(message, line);
		}

		private static void Console(MIOutputMessage message, string line) {
			message.OutputType = OutputTypeEnum.OutOfBand;
			MIResult result = new MIResult();

			// get complete string and return
			GetCString(result, line);
			message.ResultRecords.Add(result);
		}

		private static void ParseResultRecord(MIOutputMessage message, string line) {
			message.OutputType = OutputTypeEnum.ResultRecord;

			string s = string.Empty;
			if (line.StartsWith("done")) {
				message.ResultClass = OutputRecordResultClassEnum.Done;
				s = line.Substring(4);
			}
			else if (line.StartsWith("running")) {
				message.ResultClass = OutputRecordResultClassEnum.Running;
				s = line.Substring(7);
			}
			else if (line.StartsWith("connected")) {
				message.ResultClass = OutputRecordResultClassEnum.Connected;
				s = line.Substring(9);
			}
			else if (line.StartsWith("error")) {
				message.ResultClass = OutputRecordResultClassEnum.Error;
				s = line.Substring(5);
			}
			else if (line.StartsWith("exit")) {
				message.ResultClass = OutputRecordResultClassEnum.Exit;
				s = line.Substring(4);
			}
			else {
				return;
			}
			if (string.IsNullOrWhiteSpace(s)) {
				return;
			}
			ParseResultsAlone(message, s);
		}

		private static void ParseStatusAsync(MIOutputMessage message, string line) {
			message.AsyncRecord = AsyncRecordTypeEnum.Status;
			ParseAsyncOutput(message, line);
		}

		private static void ParseExecAsync(MIOutputMessage message, string line) {
			message.AsyncRecord = AsyncRecordTypeEnum.Exec;
			ParseAsyncOutput(message, line);
		}

		private static void ParseNotifyAsync(MIOutputMessage message, string line) {
			message.AsyncRecord = AsyncRecordTypeEnum.Notify;
			ParseAsyncOutput(message, line);
		}

		private static void ParseAsyncOutput(MIOutputMessage message, string line) {
			message.OutputType = OutputTypeEnum.OutOfBand;
			message.OutOfBandRecord = OutOfBandRecordTypeEnum.Async;

			try { // parse async-class
				/* async-class. */
				if (line.StartsWith("stopped")) {
					message.AsyncClass = AsyncClassEnum.Stopped;
					ParseResultsAlone(message, line.Substring(7));
				}
				else if (line.StartsWith("download")) {
					message.AsyncClass = AsyncClassEnum.Download;
					ParseResultsAlone(message, line.Substring(8));
				}
				else if (line.StartsWith("running")) {
					message.AsyncClass = AsyncClassEnum.Running;
					ParseResultsAlone(message, line.Substring(7));
				}
				else if (line.StartsWith("thread-group-added")) {
					ParseResultsAlone(message, line.Substring(18));
				}
				else if (line.StartsWith("cmd-param-changed")) {
					ParseResultsAlone(message, line.Substring(17));
				}
				else if (line.StartsWith("breakpoint-created")) {
					ParseResultsAlone(message, line.Substring(18));
				}
				else if (line.StartsWith("library-loaded")) {
					message.AsyncClass = AsyncClassEnum.Library;
					ParseResultsAlone(message, line.Substring(14));
				}
			}
            catch (IndexOutOfRangeException ioore) {
				// error
				return;
			}
		}

		private static void ParseResultsAlone(MIOutputMessage message, string line) {
			j = 0;
			do {
				if (j >= line.Length) {
					break;
				}
				if (line[j] != ',') {
					break;
				}
				j++;
				MIResult result = GetResult(line);
				if (result == null) {
					break;
				}
				message.ResultRecords.Add(result);
			} while (true);

			if (line[0] != ',') {
				// error
			}
		}

		private static MIResult GetResult(string line) {
			MIResult result = new MIResult();
			string var = GetVarName(line);
			if (var == null) {
				return null;
			}
			result.Variable = var;
			j++;
			GetValue(result, line);
			return result;
		}

		private static void GetCString(MIResult result, string line) {
			if (line[j] != '"') {
				return;
			}
			j++;
			int i = j;
			result.Type = MIResultTypeEnum.Const;
			string val = "";
			for (; j < line.Length; j++) {
				if (line[j] == '\\') { // it's a escape char, jump it
					j++;
					continue;
				}
				if (line[j] == '"') {
					val = line.Substring(i, j - i);
					j++;
					break;
				}
			}
			result.Value = val.Replace(@"\\", @"\");
		}

		private static void GetList(MIResult result, string line) {
			if (line[j] != '[') {
				return;
			}
			result.Type = MIResultTypeEnum.List;
			j++;
			if (line[j] == ']') // special case for empty tuple
			{
				j++;
				return;
			}
			if (IsVarNameChar(line[j])) {
				GetListOfResults(result, line, ']');
			}
			else {
				GetListOfValues(result, line, ']');
			}
		}

		private static void GetListOfValues(MIResult result, string line, char endOfList) {
			do {
				MIResult r = new MIResult();
				GetValue(r, line);
				result.Results.Add(r);
				if (line[j] == endOfList) {
					j++;
					break;
				}
				if (line[j] != ',') {
					break;
				}
				j++;
			}
			while (true);
		}

		private static void GetTuple(MIResult result, string line) {
			if (line[j] != '{') {
				return;
			}
			result.Type = MIResultTypeEnum.Tuple;
			j++;

			if (line[j] == '}') // special case for empty tuple
			{
				j++;
				return;
			}
			GetListOfResults(result, line, '}');
		}

		private static void GetListOfResults(MIResult result, string line, char endOfList) {
			do {
				MIResult r = GetResult(line);
				result.Results.Add(r);
				if (line[j] == endOfList) {
					j++;
					break;
				}
				if (line[j] != ',') {
					break;
				}
				j++;
			}
			while (true);
		}

		private static void GetValue(MIResult result, string line) {
			if (line[j] == '"') {
				GetCString(result, line);
			}
			else if (line[j] == '{') {
				GetTuple(result, line);
			}
			else if (line[j] == '[') {
				GetList(result, line);
			}
		}

		private static string GetVarName(string line) {
			int i = j;
			for (; j < line.Length; j++) {
				if (!IsVarNameChar(line[j])) {
					break;
				}
			}
			if (line[j] != '=') {
				// error
			}
			return line.Substring(i, j - i);
		}

		private static bool IsVarNameChar(char c) {
			return Char.IsLetterOrDigit(c) || c == '-' || c == '_';
		}
	}
}
