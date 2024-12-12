using DevCpp.Editor;
using DevCpp.Parser.Parsers.Impl;
using DevCpp.Project.Entities;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DevCpp.Parser.Parsers {

    public class ToDoParser {

        private bool mIsParsing = false;

        public ToDoParser() {
            Debug.WriteLine("ToDoParser");
        }

        public IAST Parse(Unit unit, string input) {
            string pattern = @"(/\*|//)\s{1}TODO:?\s{1}(.|[\r\n])*?(\*/|)$";
            MatchCollection matches = Regex.Matches(input, pattern, RegexOptions.IgnoreCase | RegexOptions.Multiline);
            List<ToDoItem> items = new List<ToDoItem>();
            foreach (Match match in matches) {
                ToDoItem toDo = ParseToDo(match.Value);
                if (toDo == null) {
                    continue;
                }
                toDo.Filename = unit.Filename;
                items.Add(toDo);
            }
            //ParserMap parseMap = new ParserMap();
            //parseMap.ToDoItems = items;
            //mParseMapping.TryAdd(unit, parseMap);

            var map = new ToDoMap();
            IMapper<ToDoMap> mapper = map.GetMapper<ToDoMap>();
            //mapper.
            return null;
        }

        private ToDoItem ParseToDo(string sentence) {
            ToDoItem todo = new ToDoItem();

            Match match = Regex.Match(sentence, @"(/\*|//)\s+TODO:?\s(\((.*)#([0-9]+)#\))?:?\s?(.+?)(\*/)?$", RegexOptions.Multiline);

            try {
                if (match.Success) {
                    if (match.Groups[3].Success) {
                        todo.Username = match.Groups[3].Value.Trim();
                        todo.Priority = Int32.Parse(match.Groups[4].Value.Trim());
                    }
                    todo.Description = match.Groups[5].Value.Trim();
                }
                else {
                    return null;
                }
            }
            catch {
                return null;
            }
            return todo;
        }
    }
}
