using DevCpp.Debugger.Impl;
using MS.WindowsAPICodePack.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Debugger.Entities {
	public class Library {

		public string Id {
			get; set;
		}

		public string TargetName {
			get; set;
		}

		public string HostName {
			get; set;
		}

		public bool SymbolsLoaded {
			get; set;
		}

		public string ThreadId {
			get; set;
		}

		public Library() {
		
		}

		internal static Library Parse(MIOutputMessage message) {
            if (message == null) {
                return null;
            }

            Library library = new Library();
            var propertyMap = new Dictionary<string, Action<string>> {
                ["id"] = value => library.Id = value,
                ["id"] = value => library.TargetName = value,
                ["host-name"] = value => library.HostName = value,
                ["symbols-loaded"] = value => library.SymbolsLoaded = value.Equals("1"),
                ["thread-id"] = value => library.ThreadId = value
            };

            message.ResultRecords
                .Where(result => propertyMap.ContainsKey(result.Variable))
                .ToList()
                .ForEach(result => propertyMap[result.Variable](result.Value));

			/*
            Library library = new Library();
			foreach (MIResult result in message.ResultRecords) {
				if (result.Variable.Equals("id")) {
					library.Id = result.Value;
				}
				if (result.Variable.Equals("target-name")) {
					library.TargetName = result.Value;
				}
				if (result.Variable.Equals("host-name")) {
					library.HostName = result.Value;
				}
				if (result.Variable.Equals("symbols-loaded")) {
					library.SymbolsLoaded = result.Value.Equals("1") ? true : false;
				}
				if (result.Variable.Equals("thread-id")) {
					library.ThreadId = result.Value;
				}
			}
			*/
			return library;
		}
	}
}
