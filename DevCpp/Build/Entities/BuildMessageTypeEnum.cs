using System;

namespace DevCpp.Build.Entities {
    [Flags]
    public enum BuildMessageTypeEnum {
        Error,
        Warning,
        Information,
        Note,
        Other
    }
}
