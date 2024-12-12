using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Parser.Parsers {

    public abstract class IMapper<T> {

        public abstract T FromJson(string value);

        public abstract string ToJson(T value);

    };

    public interface IAST {

        IMapper<T> GetMapper<T>();
    }
}
