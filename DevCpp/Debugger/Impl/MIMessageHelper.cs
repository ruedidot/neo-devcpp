using DevCpp.Debugger.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Debugger.Impl {
	internal class MIMessageHelper {
		internal static Frame GetCurrentFrame(MIOutputMessage message) {
			MIResult frame = message.ResultRecords.FirstOrDefault(f => f.Variable.Equals("frame"));
			return Frame.Parse(frame);
		}

		internal static bool HasReturnValue(MIOutputMessage message) {
			return message.ResultRecords.FirstOrDefault(r => r.Variable.Equals("gdb-result-var")) == null ? false : true;
		}

		internal static List<Frame> GetStackFrames(MIOutputMessage message) {
			List<Frame> frames = new List<Frame>();
			MIResult stack = message.ResultRecords.First(v => v.Variable.Equals("stack"));
			foreach (MIResult frame in stack.Results) {
				frames.Add(Frame.Parse(frame));
			}
			return frames;
		}

		internal static int GetExitCode(MIOutputMessage message) { // exit codes are expressed in octal (gdb standard)
			MIResult result = message.ResultRecords.FirstOrDefault(r => r.Variable.Equals("exit-code"));
			if (result != null) {
				return Int32.Parse(result.Value);
			}
			return 0;
		}

		internal static List<Variable> GetLocals(MIOutputMessage message) {
			List<Variable> variables = new List<Variable>();

			MIResult results = message.ResultRecords.FirstOrDefault(v => v.Variable == "variables");
			foreach (MIResult result in results.Results) {
				Variable variable = new Variable();
				foreach (MIResult r in result.Results) {
					if (r.Variable.Equals("name")) {
						variable.DisplayName = r.Value;
					}
					if (r.Variable.Equals("type")) {
						variable.Type = r.Value;
					}
				}
				variables.Add(variable);
			}
			return variables;
		}

		internal static List<Register> GetRegisters(MIOutputMessage message) {
			List<Register> registers = new List<Register>();

			MIResult results = message.ResultRecords.First(v => v.Variable.Equals("register-values"));
			foreach (MIResult result in results.Results) {
				string number = result.Results[0].Value;
				string value = result.Results[1].Value;

				registers.Add(new Register() { Name = Enum.GetName(typeof(RegisterEnum), Int32.Parse(number)), Value = value });
			}
			return registers;
		}
	}
}
