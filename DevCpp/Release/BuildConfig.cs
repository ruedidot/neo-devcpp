 
 
 
 
 
 

using System.Reflection;
using System.Collections.Generic;

[assembly: AssemblyVersion("4.0.5448.15734")]
[assembly: AssemblyFileVersion("4.0.5448.15734")]

namespace DevCpp.Release {
	public class BuildConfig {

		public static class Version {
			public static int Major {
				get {
					return 4;
				} 
			}

			public static int Minor {
				get {
					return 0;
				}
			}

			public static int BuildNumber {
				get {
					return 5448;
				}		
			}
		
			public static int RevisionNumber {
				get {
					return 15734;
				}
			}

			public static string VersionAsString() {
				return "4.0.5448.15734";
			}
		}

		public static class Compiler {
			public static string Name {
				get {
					return "GCC-5.1.0-TDM-1";
				}
			}

			public static string Platform {
				get {
					return "32";
				}
			}

			public static string[] Components {
				get {
					List<string> components = new List<string>();
                    components.Add("gcc-5.1.0-tdm-1-core");
                    components.Add("binutils-2.24-1-mingw32-bin");
                    components.Add("mingwrt-3.20-2-mingw32-dev");
                    components.Add("mingwrt-3.20-2-mingw32-dll");
                    components.Add("w32api-3.17-2-mingw32-dev");
					return components.ToArray();;
				}
			}
		}

		public class Library { 
			public string Name {
				get; set;
			}

			public string Version {
				get; set;
			}
		}

		public static Library[] Libraries {
			get {
				List<Library> libraries = new List<Library>();
                libraries.Add(new Library() { Name = "AutoCompleteMenu-ScintillaNET", Version = "1.6.2" });
                libraries.Add(new Library() { Name = "CommandLineParser", Version = "2.8.0" });
                libraries.Add(new Library() { Name = "jacobslusser.ScintillaNET", Version = "3.6.3" });
                libraries.Add(new Library() { Name = "Krypton.Docking", Version = "6.2111.312" });
                libraries.Add(new Library() { Name = "Krypton.Navigator", Version = "6.2111.312" });
                libraries.Add(new Library() { Name = "Krypton.Ribbon", Version = "6.2111.312" });
                libraries.Add(new Library() { Name = "Krypton.Toolkit", Version = "6.2111.312" });
                libraries.Add(new Library() { Name = "Krypton.Workspace", Version = "6.2111.312" });
                libraries.Add(new Library() { Name = "Microsoft.Bcl.AsyncInterfaces", Version = "6.0.0" });
                libraries.Add(new Library() { Name = "Microsoft.NETCore.Platforms", Version = "1.1.0" });
                libraries.Add(new Library() { Name = "Microsoft.WindowsAPICodePack-Core", Version = "1.1.0.0" });
                libraries.Add(new Library() { Name = "Microsoft.WindowsAPICodePack-Shell", Version = "1.1.0.0" });
                libraries.Add(new Library() { Name = "Newtonsoft.Json", Version = "13.0.3" });
                libraries.Add(new Library() { Name = "NuGet.Common", Version = "6.12.1" });
                libraries.Add(new Library() { Name = "NuGet.Configuration", Version = "6.12.1" });
                libraries.Add(new Library() { Name = "NuGet.Frameworks", Version = "6.12.1" });
                libraries.Add(new Library() { Name = "NuGet.Packaging", Version = "6.1.0" });
                libraries.Add(new Library() { Name = "NuGet.Packaging.Core", Version = "6.1.0" });
                libraries.Add(new Library() { Name = "NuGet.Versioning", Version = "6.1.0" });
                libraries.Add(new Library() { Name = "ObjectListView.Official", Version = "2.9.1" });
                libraries.Add(new Library() { Name = "ScintillaNetPrinting", Version = "1.0.1" });
                libraries.Add(new Library() { Name = "Sentry", Version = "4.13.0" });
                libraries.Add(new Library() { Name = "StackTraceParser.Source", Version = "1.3.1" });
                libraries.Add(new Library() { Name = "System.Buffers", Version = "4.5.1" });
                libraries.Add(new Library() { Name = "System.Collections.Immutable", Version = "5.0.0" });
                libraries.Add(new Library() { Name = "System.Memory", Version = "4.5.5" });
                libraries.Add(new Library() { Name = "System.Numerics.Vectors", Version = "4.5.0" });
                libraries.Add(new Library() { Name = "System.Reflection.Metadata", Version = "5.0.0" });
                libraries.Add(new Library() { Name = "System.Runtime.CompilerServices.Unsafe", Version = "6.0.0" });
                libraries.Add(new Library() { Name = "System.Runtime.InteropServices.RuntimeInformation", Version = "4.3.0" });
                libraries.Add(new Library() { Name = "System.Text.Encodings.Web", Version = "6.0.0" });
                libraries.Add(new Library() { Name = "System.Text.Json", Version = "6.0.10" });
                libraries.Add(new Library() { Name = "System.Threading.Tasks.Extensions", Version = "4.5.4" });
                libraries.Add(new Library() { Name = "System.ValueTuple", Version = "4.5.0" });
                libraries.Add(new Library() { Name = "UTF.Unknown", Version = "2.5.0" });
				return libraries.ToArray();
			}
		}

		public static string BuildMode {
			get {
#if DEBUG
				return "DEBUG";
#else
				return "RELEASE";
#endif
			}
		}

		public static string OSArchitecture {
			get {
				return System.Runtime.InteropServices.RuntimeInformation.OSArchitecture.ToString();
			}
		}

		public static string ApplicationName {
			get {
				return "Neo Dev-C++";
			}
		}

		public static string ApplicationHomeUrl {
			get {
				return "https://github.com/ruedidot/neo-devcpp/";
			}
		}
	}
}

