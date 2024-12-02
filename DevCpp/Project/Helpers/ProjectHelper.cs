using DevCpp.Build.Entities;
using DevCpp.Editor;
using DevCpp.Project.Entities;
using DevCpp.Project.User;
using DevCpp.Support.Templates;
using DevCpp.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Xml;

namespace DevCpp.Project.Helpers {
	public static class ProjectHelper {

        private static bool HasWritePermission(string directory) {
            if (directory == null) {
                return false;
            }

            DirectoryInfo directoryInfo = new DirectoryInfo(directory);
            // Get the collection of authorization rules that apply to the directory.
            AuthorizationRuleCollection acl = directoryInfo.GetAccessControl().GetAccessRules(true, true, typeof(SecurityIdentifier));

            bool allow = false;
            bool inheritedAllow = false;
            bool inheritedDeny = false;

            WindowsIdentity currentUser = WindowsIdentity.GetCurrent();
            WindowsPrincipal principal = new WindowsPrincipal(currentUser);

            for (int i = 0; i < acl.Count; i++) {
                var currentRule = (FileSystemAccessRule)acl[i];
                // If the current rule applies to the current user.
                if (currentUser.User.Equals(currentRule.IdentityReference) || principal.IsInRole((SecurityIdentifier)currentRule.IdentityReference)) {

                    if (currentRule.AccessControlType.Equals(AccessControlType.Deny)) {
                        if ((currentRule.FileSystemRights & FileSystemRights.Write) == FileSystemRights.Write) {
                            if (currentRule.IsInherited) {
                                inheritedDeny = true;
                            }
                            else { // Non inherited "deny" takes overall precedence.
                                return false;
                            }
                        }
                    }
                    else if (currentRule.AccessControlType.Equals(AccessControlType.Allow)) {
                        if ((currentRule.FileSystemRights & FileSystemRights.Write) == FileSystemRights.Write) {
                            if (currentRule.IsInherited) {
                                inheritedAllow = true;
                            }
                            else {
                                allow = true;
                            }
                        }
                    }
                }
            }

            if (allow) { // Non inherited "allow" takes precedence over inherited rules.
                return true;
            }
            return inheritedAllow && !inheritedDeny;
        }

        public static void Save(DevProject project) {
            // check for directory write permissions... otherwise throw exception
            if (!HasWritePermission(project.BaseDir)) {
                throw new UnauthorizedAccessException();
            }

            DataContractSerializer serializer = new DataContractSerializer(typeof(DevProject));
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.Indent = true;

            string projectFilename = Path.Combine(project.BaseDir, project.FileName);
            XmlWriter writer = XmlWriter.Create(projectFilename, settings);
            serializer.WriteObject(writer, project);
            writer.Close();

            // save user options (hidden file)
            string userOptionsFilename = Path.ChangeExtension(projectFilename, ".udev");

            // make it visible before we can write to it, if file exists
            FileInfo fileInfo = new FileInfo(userOptionsFilename);
            bool newFile = true;
            if (fileInfo.Exists) {
                fileInfo.Attributes &= ~FileAttributes.Hidden;
                newFile = false;
            }

            serializer = new DataContractSerializer(typeof(UserOptions));
                        
            writer = XmlWriter.Create(userOptionsFilename, settings);
            serializer.WriteObject(writer, project.UserOptions);
            writer.Close();

            // make it hidden again
            fileInfo.Refresh();
            if (newFile) {
                fileInfo.Attributes = FileAttributes.Normal | FileAttributes.Hidden;
            }
            else {
                fileInfo.Attributes |= FileAttributes.Hidden;
            }

        }

        public static DevProject Load(string filename) {
            // check for directory write permissions... otherwise throw exception
            if (!HasWritePermission(Path.GetDirectoryName(filename))) {
                throw new UnauthorizedAccessException();
            }

            DevProjectResolver resolver = new DevProjectResolver();
            DataContractSerializer serializer = new DataContractSerializer(typeof(DevProject), null, int.MaxValue, false, true, null, resolver);

            XmlReader reader = XmlReader.Create(filename);
            DevProject project = (DevProject)serializer.ReadObject(XmlDictionaryReader.CreateDictionaryReader(reader), false, resolver);

            // sets the project's basedir
            project.BaseDir = Path.GetDirectoryName(filename);

            // check for invalid and/or missing folders; fix them if needed
            List<string> missingFolders = new List<string>();
            foreach (Folder folder in project.FolderCollection) {
                string[] paths = folder.Name.Split(new string[] { @"\" }, StringSplitOptions.RemoveEmptyEntries);
                string path = string.Empty;
                ;
                for (int i = 0; i < paths.Length; i++) {
                    if (i != 0) {
                        path += @"\" + paths[i];
                    }
                    else {
                        path = paths[i];
                    }
                    if (!project.FolderCollection.Contains(path)) {
                        if (!missingFolders.Contains(path)) {
                            missingFolders.Add(path);
                        }
                    }
                }
            }

            // add the missing folders
            foreach (string folderName in missingFolders) {
                project.FolderCollection.Add(new Folder(folderName));
            }

            reader.Close();

            // check if the user project configuration is available
            string userOptionsFilename = Path.ChangeExtension(filename, ".udev");
            if (System.IO.File.Exists(userOptionsFilename)) {

                try {
                    // load the user project configuration
                    serializer = new DataContractSerializer(typeof(UserOptions));

                    reader = XmlReader.Create(userOptionsFilename);
                    UserOptions userProjectConfiguration = (UserOptions)serializer.ReadObject(reader, true);
                    if (userProjectConfiguration == null) {
                        userProjectConfiguration = new UserOptions();
					}

                    //add this confiuration to the DevProject object for future use
                    project.UserOptions = userProjectConfiguration ?? new UserOptions();
                }
                catch {
                    // if we are here,then just ignore the exception, don't load the file and reset everything
                    project.UserOptions = new UserOptions();
                }
            }
            else {
                project.UserOptions = new UserOptions();
            }
            reader.Close();

            // set up any user bookmarks
            // set the project's basedir to all units
            foreach (Unit unit in project.UnitCollection) {
                unit.BaseFolder = project.BaseDir;
                if (project.UserOptions != null && project.UserOptions.Bookmarks.ContainsKey(unit.Filename)) {
                    List<Bookmark> bookmarks = project.UserOptions.Bookmarks[unit.Filename];
                    foreach (Bookmark bookmark in bookmarks) {
                        unit.Bookmarks.Add(bookmark);
                    }
                }

                if (project.UserOptions.Breakpoints.ContainsKey(unit.Filename)) { // do we have a set of breakpoints for this filename?
                    List<Breakpoint> breakpoints = project.UserOptions.Breakpoints[unit.Filename];
                    foreach (Breakpoint breakpoint in breakpoints) { // we only add valid breakpoints (line numbers != 0)
                        if (breakpoint.Line > 0) {
                            breakpoint.Enabled = true;
                            unit.Breakpoints.Add(breakpoint);
                        }
                    }
                }
            }

            return project;
        }

        internal static string ChangeProjectOutputExtension(string output, ProjectTypeEnum projectType) {
            if (string.IsNullOrWhiteSpace(output)) {
                return output;
            }
            switch (projectType) {
                case ProjectTypeEnum.GUI:
                case ProjectTypeEnum.Console:
                    output = Path.ChangeExtension(output, ".exe");
                    break;
                case ProjectTypeEnum.DLL:
                    output = Path.ChangeExtension(output, ".dll");
                    break;
                case ProjectTypeEnum.Lib:
                    output = Path.ChangeExtension(output, ".lib");
                    break;
                default:
                    break;
            }
            return output;
        }

        internal static DevProject Materialize(Template template, string projectName, string baseDir) {
            DevProject project = new DevProject();
            project.ProjectName = projectName;
            project.BaseDir = baseDir;
            project.FileName = Path.ChangeExtension(projectName, Constants.ProjectExtension);
            project.CCompilerParameters = template.CCompilerParameters;
            project.CppCompilerParameters = template.CppCompilerParameters;
            project.LinkerParameters = template.LinkerParameters;
            project.IsCpp = template.IsCpp;

            // map project type
            ProjectTypeEnum type = ProjectTypeEnum.Console;
            if (Enum.TryParse(template.ProjectType, out type)) {
                project.ProjectType = type;
            }
            else {
                project.ProjectType = ProjectTypeEnum.Console;
            }
            project.Output = ChangeProjectOutputExtension(projectName, type);

            // first create project directory/folder
            if (!System.IO.Directory.Exists(project.BaseDir)) {
                System.IO.Directory.CreateDirectory(project.BaseDir);
            }

            project.UnitCollection = new UnitCollection();
            if (template.Files != null && template.Files.Count > 0) {
                foreach (KeyValuePair<string, byte[]> entry in template.Files) {
                    string filename = Path.Combine(project.BaseDir, entry.Key);
                    System.IO.File.WriteAllBytes(filename, entry.Value);
                    project.UnitCollection.Add(Unit.UnitHelper.CreateFrom(filename, project.BaseDir));
                }
            }

            project.ProjectDirectories = new ProjectDirectories();
            project.FolderCollection = new FolderCollection();
            project.ExecuteParameters = new ProgramParameters();
            project.Compiler = CompilerSetEnum.TDMGCC32_5_1_0;

            // initialize user options
            project.UserOptions = new UserOptions();

            Save(project);

            // set the project's basedir to all units
            foreach (Unit unit in project.UnitCollection) {
                unit.BaseFolder = project.BaseDir;
            }

            return project;
        }
    }
}
