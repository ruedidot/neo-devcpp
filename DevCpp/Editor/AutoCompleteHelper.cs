using DevCpp.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DevCpp.Editor {
    public static class AutoCompleteHelper {

        public static List<string> GetCodeCompletionList(string userDefinedWords, bool includeDefault) {
            List<string> collection = new List<string>();

            if (!string.IsNullOrEmpty(userDefinedWords)) {
                string[] words = userDefinedWords.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var word in words) {
                    collection.Add(word);
                }
            }

            if (includeDefault) {
                collection.AddRange(DefaultCodeCompletionCollection.GetDefaultCodeCompletionCollection());
            }
            return collection.OrderBy(w => w).ToList<string>();
        }

        public static string ConvertFromListToString(List<string> collection) {
            if (collection == null || collection.Count <= 0) {
                return string.Empty;
            }

            StringBuilder sb = new StringBuilder();
            foreach (string word in collection) {
                sb.AppendFormat("{0} ", word);
            }
            return sb.ToString();
        }

        public static List<string> ConvertFromStringToList(string words) {
            List<string> collection = new List<string>();

            string[] tokens = words.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var word in tokens) {
                collection.Add(word);
            }
            return collection;
        }
    }
}
