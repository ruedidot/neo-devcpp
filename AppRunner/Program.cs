using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AppRunner {
	class Program {
		static void Main(string[] args) {

			// check arguments 
			if (args.Length == 0) {
				Console.WriteLine("Usage: AppRunner.exe <filename> <arguments>");
				Environment.Exit(1);
			}

			string filename = args[0];
			string arguments = string.Empty;

			if (args.Length > 1) {
				StringBuilder sb = new StringBuilder();
				for (int i = 1; i < args.Length; i++) {
					sb.Append(args[i].Quote()).Append(" ");
				}
				arguments = sb.ToString();
			}

			Console.Title = filename;

			ProcessStartInfo info = new ProcessStartInfo();
			info.FileName = filename.Quote();
			info.UseShellExecute = false;
			info.Arguments = arguments;
			Process process = Process.Start(info);
			process.WaitForExit();

            Console.WriteLine("");
            Console.WriteLine("---");
			Console.WriteLine(string.Format("Process ({0}) exited with code {1}.", process.Id, process.ExitCode));
			Console.Write("Press any key to close this window.");
			Console.ReadKey();

			Environment.Exit(process.ExitCode);
		}
	}

	internal static class Util {
		public static string Quote(this String str) {
			if (str == null) {
				return str;
			}
			return string.Concat(@"""", str, @"""");
		}
	}
}
