using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Debugger.Impl
{
	public class GdbCommand
	{
		public static class GdbCommands
		{
			public const string NewConsole = "set new-console {0}";
			public const string File = "file {0}";
			public const string Start = "start";
			public const string Run = "run";
			public const string Next = "next";
			public const string Continue = "continue";
		}

		private string _command;
		
		public GdbCommand(string command)
		{
			_command = command;
		}

		public string Command
		{
			get { return _command; }
		}

	}
}
