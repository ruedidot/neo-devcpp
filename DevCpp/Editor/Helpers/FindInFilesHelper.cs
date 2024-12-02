using DevCpp.Models.Entities;
using DevCpp.Project.Entities;
using DevCpp.UI.Dialogs.FindReplace;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DevCpp.UI.Dialogs.FindReplace.FindDialog;
using static DevCpp.UI.Dialogs.FindReplace.FindInFilesEventArgs;

namespace DevCpp.Editor.Helpers {
    public class FindInFilesHelper {

        public async Task<int> FindAllAsync(DevProject project, string textSearch, bool caseSensitive, bool wholeWords, IProgress<Tuple<double, string>> progress, FindInFilesProgressEventHandler handler) {

            await Task.Run<int>(() => {
                int i = 0;

                NotifyAll(FindInFilesProgressStateEnum.Started, null, handler);
                foreach (Unit unit in project.UnitCollection) {
                    TextEditor editor = new TextEditor();
                    editor.Unit = unit;
                    try {
                        editor.Load(true);
                        i++;
                        progress.Report(Tuple.Create<double, string>((i * 100 / project.UnitCollection.Count), unit.Filename));
                        List<FindInFilesMatch> matches = editor.FindAll(textSearch, caseSensitive, wholeWords, false);

                        if (matches != null && matches.Count > 0) {
                            NotifyAll(FindInFilesProgressStateEnum.Matched, matches, handler);
                        }
                    }
                    catch (Exception) {
                        editor.Dispose();
                        continue;
                    }
                    editor.Dispose();
                }
                NotifyAll(FindInFilesProgressStateEnum.Finished, null, handler);
                return 0;
            });
            return 0;
        }

        private void NotifyAll(FindInFilesProgressStateEnum state, List<FindInFilesMatch> matches, FindInFilesProgressEventHandler handler) {
            ISynchronizeInvoke synchronized = handler?.Target as ISynchronizeInvoke;

            if (synchronized == null) {
                handler?.DynamicInvoke(new object[] { 
                    this, new FindInFilesEventArgs(state, matches) 
                });
            }
            else {
                synchronized.BeginInvoke(handler, new object[] { 
                    this, new FindInFilesEventArgs(state, matches) 
                });
            }
        }
    }
}
