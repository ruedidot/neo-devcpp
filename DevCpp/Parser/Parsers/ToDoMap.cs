using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Parser.Parsers {

    public class ToDoMap : IAST {

        class ToDoItem : IMapper<ToDoItem> {

            public string Description { get; set; }
            public string Username { get; set; }
            public int Priority { get; set; }
            public string Filename { get; set; }

            public override ToDoItem FromJson(string value) {
                throw new NotImplementedException();
            }

            public void IMapper<T>() {
                throw new NotImplementedException();
            }

            public override string ToJson(ToDoItem value) {
                throw new NotImplementedException();
            }
        }

        public IMapper<ToDoItem> GetMapper<ToDoItem>() {
            return null;
        }
    }
}
