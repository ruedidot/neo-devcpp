using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace DevCpp.Utils {
    public class ProcessHelper {
        private static ProcessHelper mInstance;

        private ProcessStartInfo mProcessInfo;
        private Process mProcess;

        private Task mRunnableTask;
        private CancellationTokenSource mCancellationToken;

        public delegate void ExecutionTerminated(int errorCode);
        private event ExecutionTerminated OnExecuted;

        private ProcessHelper() {
        }

        public static ProcessHelper Instance {
            get {
                if (mInstance == null) {
                    mInstance = new ProcessHelper();
                }
                return mInstance;
            }
        }

        public void RunAsync(string filename, string workingDir, string parameters, bool isConsole, ExecutionTerminated handler) {

            string executablePath = Environment.Environment.ApplicationDirectory;
            string appRunner = filename;
            if (isConsole)
            {
                // TODO: check is AppRunner exists
                appRunner = Path.Combine(executablePath, "AppRunner.exe");
            }

            mProcess = null;
            mProcessInfo = new ProcessStartInfo();
            mProcessInfo.Arguments = filename;
            mProcessInfo.WorkingDirectory = workingDir;
            mProcessInfo.CreateNoWindow = false;
            mProcessInfo.FileName = appRunner;
            mProcessInfo.UseShellExecute = false;
            mProcessInfo.ErrorDialog = true;
            mProcessInfo.WindowStyle = ProcessWindowStyle.Normal;

            OnExecuted = handler;

            mCancellationToken = new CancellationTokenSource();
            Run();
        }

        public void Run(string filename, string workingDir, string parameters) {
            ProcessStartInfo pInfo = new ProcessStartInfo();
            pInfo.Arguments = parameters;
            pInfo.WorkingDirectory = workingDir;
            pInfo.CreateNoWindow = false;
            pInfo.FileName = filename;
            pInfo.UseShellExecute = false;
            pInfo.WindowStyle = ProcessWindowStyle.Normal;

            try {
                Process process = Process.Start(pInfo);
                process.EnableRaisingEvents = false;

                if (process == null) {
                    throw new ProcessRunnerException();
                }
            }
            catch (Exception e) {
                throw new ProcessRunnerException();
            }
        }

        private async void Run() {
            await Task.Run(() => {
                try {
                    mProcess = Process.Start(mProcessInfo);
                    mProcess.WaitForExit();

                    if (OnExecuted != null) {
                        OnExecuted(mProcess.ExitCode);
                    }
                    mProcess.Close();
                }
                catch (Exception e) {
                    // something bad happened; throw exception
                    throw new ProcessRunnerException();
                }
            }, mCancellationToken.Token);

            OnExecuted = null;
            mProcess.Refresh();
            mProcess.Close();
            mProcess.Dispose();

            Console.WriteLine(mProcess);
            /*
            try {
                await mRunnableTask;
            }
            catch (OperationCanceledException e) {
                Console.WriteLine("RunnableTask cancelled");
            }
            finally {
                mCancellationToken.Dispose();
            }
            */
        }

        public void Stop() {
            if (mCancellationToken != null) {
                mCancellationToken.Cancel();
            }
            if (mProcess != null) {
                mProcess.Kill();
            }
        }

        public bool IsRunning {
            get {
                if (mProcess == null) {
                    return false;
                }
                try {
                    return !mProcess.HasExited;
                }
                catch (Exception) {

                    return false;
                }
            }
        }
    }
}
