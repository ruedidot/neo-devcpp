using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Runtime.Serialization;

namespace DevCpp.Project.Entities {
    [CollectionDataContract(Namespace = "")]
    [Serializable()]
    public class FolderCollection : ObservableCollection<Folder> {

        public new bool Contains(Folder folder) {
            bool found = false;
            foreach (Folder f in Items) {
                if (f.Name.ToUpper().Equals(folder.Name.ToUpper())) {
                    found = true;
                    break;
                }
            }
            return found;
        }

        public bool Contains(string name) {
            bool found = false;
            foreach (Folder f in Items) {
                if (f.Name.ToUpper().Equals(name.ToUpper())) {
                    found = true;
                    break;
                }
            }
            return found;
        }

        public Folder[] FindByFolder(string folderName, bool recursive) {
            List<Folder> folders = new List<Folder>();
            foreach (Folder folder in Items) {
                if (recursive) {
                    if (folder.Name.ToUpper().StartsWith(folderName.ToUpper())) {
                        folders.Add(folder);
                    }
                }
                else {
                    if (folder.Name.ToUpper().Equals(folderName.ToUpper())) {
                        folders.Add(folder);
                    }
                }
            }
            return folders.ToArray();
        }

        private class FolderComparer : IComparer<Folder> {
            public static readonly FolderComparer Default = new FolderComparer();

            public int Compare(Folder x, Folder y) {
                return string.Compare(x.Name, y.Name);
            }
        }

        public void Replace(Folder oldFolder, Folder newFolder) {
            if (this.Contains(oldFolder)) {
                int index = this.Items.IndexOf(oldFolder);
                if (index != -1) {
                    List<Folder> oldFolders = new List<Folder>();
                    oldFolders.Add(oldFolder);
                    List<Folder> newFolders = new List<Folder>();
                    newFolders.Add(newFolder);

                    Folder[] folders = FindByFolder(oldFolder.Name, true);
                    foreach (Folder childFolder in folders) {
                        int indexChild = this.IndexOf(childFolder);
                        if (indexChild != -1) {
                            string oldName = childFolder.Name;
                            string newName = oldName.Replace(oldFolder.Name, newFolder.Name);
                            Folder newChildFolder = new Folder(newName);
                            this.Items[indexChild] = newChildFolder;
                            oldFolders.Add(childFolder);
                            newFolders.Add(newChildFolder);
                        }
                    }
                    OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, newFolders, oldFolders));
                    //this.Items[index] = newFolder;
                }
            }
        }

        protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e) {
            base.OnCollectionChanged(e);

            // let's keep the folders sorted
            if (e.Action == NotifyCollectionChangedAction.Remove || e.Action == NotifyCollectionChangedAction.Reset) {
                return;
            }

            var query = this.Select((item, index) => (Item: item, Index: index)).OrderBy(tuple => tuple.Item, FolderComparer.Default);
            var map = query.Select((tuple, index) => (OldIndex: tuple.Index, NewIndex: index)).Where(o => o.OldIndex != o.NewIndex);

            using (var enumerator = map.GetEnumerator()) {
                if (enumerator.MoveNext()) {
                    Move(enumerator.Current.OldIndex, enumerator.Current.NewIndex);
                }
            }
        }
    }
}
