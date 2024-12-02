using System;

namespace DevCpp.Build {
    public class BuildProgressEventArgs : EventArgs {

        public enum BuildStageEnum {
            Started,
            Cleaning,
            Resourcing,
            Compiling,
            Linking,
            Finished,
            Cancelled,
            Undefined
        }

        private string mFilename;
        private float mProgress;
        private BuildStageEnum mBuildStage;
        private int mBuildResult = -1;

        public BuildProgressEventArgs(BuildStageEnum stage, float progress) {
            mFilename = string.Empty;
            mProgress = progress;
            mBuildStage = stage;
        }

        public BuildProgressEventArgs(BuildStageEnum stage, float progress, int result) {
            mFilename = string.Empty;
            mProgress = progress;
            mBuildStage = stage;
            mBuildResult = result;
        }

        public BuildProgressEventArgs(string filename, float progress, BuildStageEnum stage) {
            mFilename = filename;
            mProgress = progress;
            mBuildStage = stage;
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

        public BuildStageEnum Stage {
            get {
                return mBuildStage;
            }
        }

        public int BuildResult {
            get {
                return mBuildResult;
            }
        }
    }
}
