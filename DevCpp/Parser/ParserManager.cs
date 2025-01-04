using DevCpp.Build;
using DevCpp.Editor;
using DevCpp.Parser.Parsers;
using DevCpp.Parser.Parsers.Impl;
using DevCpp.Project.Entities;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DevCpp.Parser {
    class ParserManager : IDisposable {

        private ConcurrentDictionary<Unit, ParseMap> mParseMapping;
        private static ParserManager mInstance;
        private object mSingleLocker = new object();
        private object mBatchLocker = new object();
        private Queue<Unit> mSingleQueue = new Queue<Unit>();
        private Queue<Unit> mBatchQueue = new Queue<Unit>();
        private Thread mSingleThread;
        private Thread mBatchThread;

        private List<IParser> mParsers; // = new List<IParser>(); //>

        public delegate void ParseProgress(object sender, ParseProgressEventArgs e);
        public event ParseProgress ParseProgressHandler;
        private CppParser mCppParser;

        private SynchronizationContext mSynchronizationContext;

        public static ParserManager Instance {
            get {
                if (mInstance == null) {
                    mInstance = new ParserManager();
                }
                return mInstance;
            }
        }

        private ParserManager() {
            mSynchronizationContext = SynchronizationContext.Current;

            // register parsers
            //RegisterParsers();
            mCppParser = new CppParser();

            mParseMapping = new ConcurrentDictionary<Unit, ParseMap>();
            (mSingleThread = new Thread(SingleRun)).Start();
            mBatchThread = new Thread(BatchRun);
            mBatchThread.IsBackground = true;
            mBatchThread.Start();
        }

        private void RegisterParsers() {
            mParsers = new List<IParser>();
            //mParsers.Add(ParserFactory.CreateParser(ParserTypeEnum.Cpp));
        }

        public void Dispose() {
            mSingleThread.Abort();
            mBatchThread.Abort();
        }

        public void Enqueue(Unit unit) {
            lock (mSingleLocker) {
                mSingleQueue.Enqueue(unit);
                Monitor.PulseAll(mSingleLocker);
            }
        }

        public void Enqueue(List<Unit> units) {
            lock (mBatchLocker) {
                foreach (Unit unit in units) {
                    mBatchQueue.Enqueue(unit);
                }
                Monitor.Pulse(mBatchLocker);
            }
        }

        private void SingleRun() {
            while (true) {
                Unit unit;
                lock (mSingleLocker) {
                    while (mSingleQueue.Count == 0) {
                        Monitor.Wait(mSingleLocker);
                    }
                    unit = mSingleQueue.Dequeue();
                }
                if (unit == null) {
                    return;
                }
                DoParseProgressEvent(ParseProgressEventArgs.ParseStageEnum.Started, unit.Filename);
                Parse(unit);
                DoParseProgressEvent(ParseProgressEventArgs.ParseStageEnum.Finished, unit.Filename);
            }
        }

        private void BatchRun() {
            //IParser toDoParser = new ToDoParser(); //new ToDoParser();
            while (true) {
                Unit unit;
                int parsed = 0;
                lock (mBatchLocker) {
                    while (mBatchQueue.Count == 0) {
                        Monitor.Wait(mBatchLocker);
                    }

                    ParseProgressEventArgs eventArgs = new ParseProgressEventArgs(ParseProgressEventArgs.ParseStageEnum.Started, 0.0F);
                    if (mSynchronizationContext != null) {
                        mSynchronizationContext.Post(_ => ParseProgressHandler?.Invoke(this, eventArgs), null);
                    }
                    else {
                        ParseProgressHandler?.Invoke(this, eventArgs);
                    }

                    int count = mBatchQueue.Count;
                    while (mBatchQueue.Count != 0) {
                        unit = mBatchQueue.Dequeue();
                        if (unit == null) {
                            return;
                        }
                        //Thread.Sleep(100);

                        string filename = unit.FullPath;
                        string text = string.Empty;
                        using (var fileStream = File.Open(filename, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)) {
                            using (var streamReader = new StreamReader(fileStream, true)) {
                                text = streamReader.ReadToEnd();
                            }
                        }
                        DoParseProgressEvent(ParseProgressEventArgs.ParseStageEnum.Parsing, unit.Filename, 100 * ((float)parsed / (float)count));
                        Parse(unit);
                        //IAST ast = toDoParser.Parse(unit, text);
                        parsed++;
                    }
                    DoParseProgressEvent(ParseProgressEventArgs.ParseStageEnum.Finished, 100.0F);
                }
            }
        }

        public List<Statement> GetStatements() {
            return mCppParser.Cache.Statements;
        
        }

        private void Parse(Unit unit) {
            string filename = unit.FullPath;
            string text = string.Empty;

            /*
            using (var fileStream = File.Open(filename, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)) {
                using (var streamReader = new StreamReader(fileStream, true)) {
                    text = streamReader.ReadToEnd();
                }
            }
            */
            mCppParser.Parse(filename);

    //        string pattern = @"(/\*|//)\s{1}TODO:?\s{1}(.|[\r\n])*?(\*/|)$";
    //        MatchCollection matches = Regex.Matches(text, pattern, RegexOptions.IgnoreCase | RegexOptions.Multiline);
    //        List<ToDoItem> items = new List<ToDoItem>();
    //        foreach (Match match in matches) {
    //            ToDoItem toDo = ParseToDo(match.Value);
    //            if (toDo == null) {
    //                continue;
				//}
    //            toDo.Filename = unit.Filename;
    //            items.Add(toDo);
    //        }
            //ParserMap parseMap = new ParserMap();
            //parseMap.ToDoItems = items;
            //mParseMapping.TryAdd(unit, parseMap);
        }

            /*
            private void ParseFile(TextEditor editor) {
                string text = editor.GetText();
            */
            //string pattern = @"(/\*|//)\s{1}TODO:?\s{1}(.|[\r\n])*?(\*/|)$";
            /*
            string pattern = @"\/\*(\s{1}TODO:?\s{1}(?:.|[\r\n])*?)*\/";
            MatchCollection matches = Regex.Matches(text, pattern, RegexOptions.IgnoreCase | RegexOptions.Multiline);
            foreach (Match match in matches) {
                ToDoItem toDo = ParseToDo(match.Value);
                toDo.Filename = editor.Unit.Filename;
                ListViewItem item = new ListViewItem(toDo.Priority.ToString());
                item.Tag = toDo;
                item.SubItems.AddRange(new string[] { toDo.Description,
                        toDo.Filename, toDo.Username });
                item.ToolTipText = editor.Unit.FullPath.ToUpper();
                ToDoList.Items.Add(item);
            }
        }
        */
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

        private void DoParseProgressEvent(ParseProgressEventArgs.ParseStageEnum stage, string filename) {
            ParseProgressEventArgs eventArgs = new ParseProgressEventArgs(stage, filename);
            ParseProgressHandler?.Invoke(this, eventArgs);
        }
 
        private void DoParseProgressEvent(ParseProgressEventArgs.ParseStageEnum stage, string filename, float progress) {
            ParseProgressEventArgs eventArgs = new ParseProgressEventArgs(stage, filename, progress);
            ParseProgressHandler?.Invoke(this, eventArgs);
        }

        private void DoParseProgressEvent(ParseProgressEventArgs.ParseStageEnum stage, float progress) {
            ParseProgressEventArgs eventArgs = new ParseProgressEventArgs(stage, progress);
            //if (mSynchronizationContext != null) {
            //    mSynchronizationContext.Post(_ => ParseProgressHandler?.Invoke(this, eventArgs), null);
            //}
            //else {
                ParseProgressHandler?.Invoke(this, eventArgs);
            //}
        }
    }
}
