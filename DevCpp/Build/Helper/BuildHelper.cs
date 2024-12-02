using DevCpp.Build.Entities;
using DevCpp.Project.Entities;
using DevCpp.Utils;
using System;
using System.IO;

namespace DevCpp.Build.Helper {
    public class BuildHelper {
        public static void CreateMakefile(DevProject project, CompilerSet compilerSet, string parameters) {
            if (project == null || compilerSet == null) {
                throw new Exception();
            }

            try {
                Resources.Templates.Build.Makefile mft = new Resources.Templates.Build.Makefile();
                mft.Project = project;
                mft.Compiler = compilerSet;
                mft.UserParameters = parameters;
                string resourceTransform = mft.TransformText();

                string output = Path.Combine(project.BaseDir, Constants.Makefile);
                System.IO.File.WriteAllText(output, resourceTransform);
            }
            catch (Exception e) {
                throw e;
            }
        }

        public static string CreatePrivateResource(DevProject project) {
            try {
                Resources.Templates.Build.Resource rft = new Resources.Templates.Build.Resource();
                rft.Project = project;
                string resourceTransform = rft.TransformText();

                string output = Path.Combine(project.BaseDir, Constants.PrivateResourceFilename);
                System.IO.File.WriteAllText(output, resourceTransform);
                return output;
            }
            catch (Exception e) {
                throw e;
            }
            return null;
        }

    }
}
