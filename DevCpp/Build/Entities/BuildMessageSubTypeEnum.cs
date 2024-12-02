using System;

namespace DevCpp.Build.Entities {
    [Flags]
    public enum BuildMessageSubTypeEnum {
        UndefinedReference,
        MoreUndefinedReferences,
        MultipleDefinition,
        Other
    }
}
