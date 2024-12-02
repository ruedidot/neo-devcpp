using DevCpp.Editor;
using System.Collections.Generic;
using System.Linq;

namespace DevCpp.Configuration {
    public static class DefaultCodeCompletionCollection {
        private static List<string> mCodeCompletionCollection = new List<string>();

        private static string mWords = "asm auto bool break case catch cdecl char class const const_cast continue default delete do double dynamic_cast else enum explicit extern false " +
                "float for friend goto if inline int interface long mutable namespace new operator pascal private protected public register reinterpret_cast return short signed sizeof" +
                "static static_cast struct switch template this throw true try typedef typeid typename union unsigned using virtual void volatile wchar_t while";

        static DefaultCodeCompletionCollection() {
            mCodeCompletionCollection = AutoCompleteHelper.ConvertFromStringToList(mWords);
        }

        public static string GetDefaultCodeCompletionWords() {
            return mWords;
        }

        public static List<string> GetDefaultCodeCompletionCollection() {
            return mCodeCompletionCollection.OrderBy(w => w).ToList<string>();
        }
    }
}
