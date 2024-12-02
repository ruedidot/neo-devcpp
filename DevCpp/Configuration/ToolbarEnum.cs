using System.ComponentModel;

namespace DevCpp.Configuration {
    public enum ToolbarEnum {
        [Description("Main")]
        Main,
        [Description("Edit")]
        Edit,
        [Description("Search")]
        Search,
        [Description("Project")]
        Project,
        [Description("Compile And Run")]
        Compile,
        [Description("Special")]
        Special,
        [Description("Options")]
        Options,
        [Description("Resource")]
        Resource
    }
}
