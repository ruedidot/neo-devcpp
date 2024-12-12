/*
    This file is part of Neo Dev-C++
    Copyright (c) 2021 Luis Hachich
    
    Neo Dev-C++ is free software; you can redistribute it and/or modify
    it under the terms of the GNU General Public License as published by
    the Free Software Foundation; either version 2 of the License, or
    (at your option) any later version.

    Neo Dev-C++ is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with Dev-C++; if not, write to the Free Software
    Foundation, Inc., 59 Temple Place, Suite 330, Boston, MA  02111-1307  USA
*/

using System;

namespace DevCpp.Parser {
    public class ParseProgressEventArgs : EventArgs {

        public enum ParseStageEnum {
            Started,
            Parsing,
            Finished,
        }

        private string mFilename;
        private float mProgress;
        private ParseStageEnum mParseStage;
        private int mParseResult = -1;
        private bool mIsBatch = false;

        public ParseProgressEventArgs(ParseStageEnum stage, string filename) {
            mFilename = filename;
            mParseStage = stage;
        }

        public ParseProgressEventArgs(ParseStageEnum stage, float progress) {
            mFilename = string.Empty;
            mParseStage = stage;
            mProgress = progress;
            mIsBatch = true;
        }

        public ParseProgressEventArgs(ParseStageEnum stage, string filename, float progress) {
            mFilename = filename;
            mParseStage = stage;
            mProgress = progress;
            mIsBatch = true;
        }

        public string Filename {
            get {
                return mFilename;
            }
        }

        public float Progress {
            get {
                return mProgress;
            }
        }

        public bool IsBatch {
            get {
                return mIsBatch;
            }
        }

        public ParseStageEnum Stage {
            get {
                return mParseStage;
            }
        }

        public int ParseResult {
            get {
                return mParseResult;
            }
        }
    }
}
