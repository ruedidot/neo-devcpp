using DevCpp.Models.Entities;
using System;
using System.Collections.Generic;

namespace DevCpp.UI.Dialogs.FindReplace {
    public class FindInFilesEventArgs : EventArgs {

        public enum FindInFilesProgressStateEnum {
            None,
            Started,
            Matched,
            Finished
        }

        private List<FindInFilesMatch> mMatches;
        private FindInFilesProgressStateEnum mState = FindInFilesProgressStateEnum.None;

        public FindInFilesEventArgs(FindInFilesProgressStateEnum state) {
            mState = state;
        }

        public FindInFilesEventArgs(FindInFilesProgressStateEnum state, List<FindInFilesMatch> matches) {
            mState = state;
            mMatches = matches;
        }

        public FindInFilesProgressStateEnum State {
            get {
                return mState;
            }
        }

        public List<FindInFilesMatch> Matches {
            get {
                return mMatches;
            }
        }
    }
}