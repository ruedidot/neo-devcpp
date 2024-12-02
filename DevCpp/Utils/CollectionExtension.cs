using DevCpp.Debugger.Entities;
using DevCpp.Debugger.Impl;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Utils {
    internal static class CollectionExtension {

        internal static IEnumerable<WatchModel> Flatten(List<WatchModel> collection) {
            foreach (WatchModel watchModel in collection) {
                if (watchModel.Children != null) {
                    foreach (WatchModel childWatchModel in Flatten(watchModel.Children))
                        yield return childWatchModel;
                }
                else
                    yield return watchModel;
            }
        }

        /*
        internal static IEnumerable<WatchModel> Flatten(this BindingList<WatchModel> watchModelCollection) {
            return watchModelCollection.SelectMany(wm => wm.Flatten());
        }

        internal static IEnumerable<WatchModel> Flatten(this WatchModel watchModel) {
            yield return watchModel;

            if (watchModel.Children == null) {
                yield return null;
            }
            foreach (var child in watchModel.Children) {
                foreach (var descendant in child.Flatten()) {
                    yield return descendant;
                }
            }
        }
        */
        internal static WatchModel FindVariable(this BindingList<WatchModel> watchModelDataCollection, string variableName) {
            foreach (var watchModel in watchModelDataCollection) {
                var variable = watchModel.FindVariable(variableName);
                if (variable != null) {
                    return variable;
                }
            }

            return null;
        }

        internal static WatchModel FindVariable(this WatchModel variable, string variableName) {
            if (variable.Key == variableName) {
                return variable;
            }

            if (variable.Children == null) {
                return null;
            }

            foreach (var child in variable.Children) {
                var result = child.FindVariable(variableName);
                if (result != null) {
                    return result;
                }
            }

            return null;
        }
    }
}
