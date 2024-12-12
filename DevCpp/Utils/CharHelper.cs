using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Utils {
    public static class CharHelper {
        public static bool ContainsChar(char character, List<char> charList) {
            return charList.Contains(character);
        }
    }
}
