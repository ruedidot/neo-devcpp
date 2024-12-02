using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Threading;

namespace DevCpp.Utils {
    public class ProcessExecutor {
        private string _filename;
        private string _workingDir;
        private string _parameters;

        private Process _process;
        private StringBuilder _output;

        public delegate void ProcessOutputHandler(string message);
        public event ProcessOutputHandler ProcessOutput;

        public delegate void ProcessTerminateHandler();
        public event ProcessTerminateHandler OnTerminated;

        public ProcessExecutor() {
        }

        protected void OnProcessOutput(string message) {
            if (ProcessOutput != null) {
                ProcessOutput(message);
            }
        }

        public string Filename {
            get {
                return _filename;
            }
            set {
                _filename = value;
            }
        }

        public string WorkingDirectory {
            get {
                return _workingDir;
            }
            set {
                _workingDir = value;
            }
        }

        public string Parameters {
            get {
                return _parameters;
            }
            set {
                _parameters = value;
            }
        }

        public string OutputBuffer {
            get {
                return _output.ToString();
            }
        }

        public void Reset() {
            _process.Kill();
        }

        public int ExitCode {
            get {
                return _process.ExitCode;
            }
        }

        public void Run(int timeout = 1000000) {
            ProcessStartInfo pInfo = new ProcessStartInfo();
            pInfo.Arguments = _parameters;
            pInfo.FileName = _filename;
            pInfo.WorkingDirectory = _workingDir;
            pInfo.UseShellExecute = false;
            pInfo.CreateNoWindow = true;
            pInfo.RedirectStandardOutput = true;
            pInfo.RedirectStandardError = true;

            _process = new Process();
            _process.StartInfo = pInfo;

            //_output = new StringBuilder();
            //StringBuilder error = new StringBuilder();

            using (AutoResetEvent outputWaitHandle = new AutoResetEvent(false))
            using (AutoResetEvent errorWaitHandle = new AutoResetEvent(false)) {
                _process.OutputDataReceived += (sender, e) => {
                    if (e.Data == null) {
                        outputWaitHandle.Set();
                    }
                    else {
                        //_output.AppendLine(e.Data);
                        Console.WriteLine("o: " + e.Data);
                        OnProcessOutput(e.Data);
                    }
                };
                _process.ErrorDataReceived += (sender, e) => {
                    if (e.Data == null) {
                        errorWaitHandle.Set();
                    }
                    else {
                        //error.AppendLine(e.Data);
                        Console.WriteLine("e: " + e.Data);
                        OnProcessOutput(e.Data);
                    }
                };

                try {
                    _process.Start();
                }
                catch (Win32Exception we) {
                    Console.WriteLine(we.Message);
                    OnProcessOutput(we.Message);
                    return;
                }

                _process.BeginOutputReadLine();
                _process.BeginErrorReadLine();

                if (_process.WaitForExit(timeout) &&
                        outputWaitHandle.WaitOne() &&
                        errorWaitHandle.WaitOne()) {
                    Console.WriteLine("done");
                }
                else {
                    Console.WriteLine("timeout");
                }
            }

            Console.WriteLine("end process");

            //_worker.DoWork += DoWork;
            //_worker.RunWorkerCompleted += _worker_RunWorkerCompleted;
            //_worker.WorkerSupportsCancellation = true;

            //bool started = _process.Start();
            //_worker.RunWorkerAsync();
            //Console.WriteLine("RunAsync");
            //if (started == true)
            //{
            //    //_worker.RunWorkerAsync();
            //    //_process.BeginOutputReadLine();
            //}

            //_process.WaitForExit();
            //Console.WriteLine("Exit: " + _process.ExitCode);
        }

        //void _worker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        //{
        //    Console.WriteLine("DoWorkCompleted");
        //    if (OnTerminated != null)
        //    {
        //        OnTerminated();
        //    }
        //}

        //void DoWork(object sender, DoWorkEventArgs e)
        //{
        //    Console.WriteLine("DoWork[+]");
        //    try
        //    {
        //        _process.WaitForExit();
        //    }
        //    catch
        //    {
        //        Console.WriteLine("DoWork[C]");
        //    }
        //    Console.WriteLine("DoWork[-]");
        //    //_process = Process.Start(_pInfo);
        //    //TextReader _reader = TextReader.Synchronized(_process.StandardError);

        //    //string line = null;
        //    //while ((line = _reader.ReadLine()) != null)
        //    //{
        //    //    Console.WriteLine(line);
        //    //    OnProcessOutput(line + "\r\n");
        //    //}
        //    //_reader.Close();
        //}
    }
}
