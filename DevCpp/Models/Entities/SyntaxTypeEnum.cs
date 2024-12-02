using System.ComponentModel;

namespace DevCpp.Models.Entities {
    public enum SyntaxTypeEnum {
        [Description("Comment")]
        Comment,
        [Description("Identifier")]
        Identifier,
        [Description("Reserved Word")]
        ReservedWord,
        [Description("Number")]
        Number,
        [Description("Space")]
        Space,
        [Description("String")]
        String,
        [Description("Symbol")]
        Symbol,
        [Description("Preprocessor")]
        Preprocessor,
        [Description("Character")]
        Character,
        [Description("Selected Text")]
        SelectedText,
        [Description("ErrorLine")]
        ErrorLine,
        [Description("Breakpoint")]
        Breakpoint,
        [Description("Execution Line")]
        ExecutionLine,
        [Description("Backtrace")]
        Backtrace,
    }
}
