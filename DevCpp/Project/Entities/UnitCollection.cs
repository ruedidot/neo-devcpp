using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.IO;
using System.Runtime.Serialization;

namespace DevCpp.Project.Entities {

    [CollectionDataContract(Namespace = "")]
    [Serializable()]
    public class UnitCollection : ObservableCollection<Unit> {

        public delegate void BreakpointCollectionChangedEventHandler(object sender, NotifyCollectionChangedEventArgs e);
        public event BreakpointCollectionChangedEventHandler BreakpointCollectionChanged;

        public new void Add(Unit unit) {
            unit.Breakpoints.CollectionChanged += delegate(object sender, NotifyCollectionChangedEventArgs e) {
                if (BreakpointCollectionChanged != null) {
                    BreakpointCollectionChanged(unit, e);
                }
            };
            Items.Add(unit);
            OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, unit));
        }

		public new bool Contains(Unit unit) {
            bool found = false;
            foreach (Unit u in Items) {
                if (u.FullPath.Equals(unit.FullPath)) {
                    found = true;
                    break;
                }
            }
            return found;
        }

        public Unit FindByFilename(string filename) {
            if (string.IsNullOrWhiteSpace(filename)) {
                return null;
            }
            string normalized = filename.Replace("/", @"\");
            // convert to full path (this is to avoid relative paths)
            string fullpath = Path.GetFullPath(normalized);
            foreach (Unit unit in Items) {
                if (unit.FullPath.Equals(fullpath, StringComparison.InvariantCultureIgnoreCase)) {
                    return unit;
                }
            }
            return null;
        }

        public Unit[] FindByFolder(string folderName, bool recursive) {
            List<Unit> units = new List<Unit>();
            foreach (Unit unit in Items) {
                if (unit.Folder == null) {
                    continue;
                }
                if (recursive) {
                    if (unit.Folder.Name.ToUpper().StartsWith(folderName.ToUpper())) {
                        units.Add(unit);
                    }
                }
                else {
                    if (unit.Folder.Name.ToUpper().Equals(folderName.ToUpper())) {
                        units.Add(unit);
                    }
                }
            }
            return units.ToArray();
        }

        public Unit FindByName(string name) {
            foreach (Unit unit in Items) {
                if (unit.Filename.Equals(name, StringComparison.InvariantCultureIgnoreCase)) {
                    return unit;
                }
            }
            return null;
        }

        public bool RemoveByName(string name) {
            bool removed = false;
            foreach (Unit u in Items) {
                if (u.FullPath.Equals(name)) {
                    removed = Remove(u);
                    break;
                }
            }
            return removed;
        }

        public new int IndexOf(Unit unit) {
            int index = -1;
            foreach (Unit u in Items) {
                if (u.FullPath.Equals(unit.FullPath)) {
                    index = base.IndexOf(u);
                    break;
                }
            }
            return index;
        }

        public bool Move(Unit unit, Folder folder) {
            int index = IndexOf(unit);
            if (index == -1) {
                return false;
            }

            List<Unit> oldUnits = new List<Unit>();
            oldUnits.Add(unit);

            Unit newUnit = Utils.Util.DeepClone(unit);
            newUnit.Folder = folder;
            List<Unit> newUnits = new List<Unit>();
            newUnits.Add(newUnit);

            OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, newUnits, oldUnits));
            Items[index] = newUnit;
            return true;
        }

        public int CountByAction(UnitActionEnum action) {
            int count = 0;
            foreach (Unit unit in Items) {
                if (action == UnitActionEnum.Compile && unit.DoCompile) {
                    count++;
                    continue;
                }
                else if (action == UnitActionEnum.Link && unit.DoLink) {
                    count++;
                    continue;
                }
            }
            return count;
        }

        public int CountByType(UnitTypeEnum type) {
            string[] filter = new string[] { };
            int count = 0;
            switch (type) {
                case UnitTypeEnum.CSource:
                    filter = new string[] { ".c", ".cc" };
                    break;
                case UnitTypeEnum.CppSource:
                    filter = new string[] { ".cpp", ".cxx", ".c++" };
                    break;
                case UnitTypeEnum.Header:
                    filter = new string[] { ".h", ".rh", ".hpp", ".hh", ".hxx" };
                    break;
                case UnitTypeEnum.Resource:
                    filter = new string[] { ".rc", ".res" };
                    break;
                case UnitTypeEnum.Other: // do the opposite way in this case
                    filter = new string[] { ".c", ".cc", ".cpp", ".cxx", ".c++", ".h", ".hpp", ".hh", ".rh", ".hxx", ".rc", ".res" };
                    break;
                default:
                    filter = new string[] { "" };
                    break;
            }
            foreach (Unit unit in this) {
                string filename = unit.Filename;
                bool match = false;
                foreach (string extension in filter) {
                    if (filename.EndsWith(extension)) {
                        match = true;
                        break;
                    }
                }
                if (match == true && type != UnitTypeEnum.Other) {
                    count++;
                }
                else if (match == false && type == UnitTypeEnum.Other) {
                    count++;
                }
            }
            return count;
        }
    }
}
