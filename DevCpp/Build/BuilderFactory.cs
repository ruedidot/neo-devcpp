using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Build {
    public static class BuilderFactory {
        public static IBuilder GetBuilder(string builderType) {
            switch (builderType.ToLower()) {
                case "compiler":
                    return new Compiler();
                case "custom":
                    return new CustomBuilder();
                default:
                    throw new ArgumentException($"Unknown builder type: {builderType}");
            }
        }
    }
}
