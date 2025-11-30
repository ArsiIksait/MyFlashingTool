using System.Diagnostics;
using System.Text;
using tools.Models;
using tools.ViewModel;
using Vanara.PInvoke;

namespace tools.Utils
{
    public class ProgramExecute
    {
        /*/// <summary>
        /// 上一次执行命令返回的日志
        /// </summary>
        public List<LogInfo> LastLog = [];
        /// <summary>
        /// 历史执行命令返回的日志
        /// </summary>
        public List<LogInfo> LogResults = [];*/
        /// <summary>
        /// 当前程序是否运行
        /// </summary>
        public bool Runing = false;
        public bool EnableLog = false;
        /// <summary>
        /// 程序进程
        /// </summary>
        protected Process Process { get; set; } = new();
        /// <summary>
        /// 程序启动参数信息
        /// </summary>
        protected ProcessStartInfo ProcessStartInfo { get; set; }
        protected AutoResetEvent OutputWaitHandle = new(false);
        protected AutoResetEvent ErrorWaitHandle = new(false);

        public ProgramExecute(string fileName, string arguments, bool enableLog = false)
        {
            ProcessStartInfo = new()
            {
                FileName = fileName,
                Arguments = arguments,
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };

            EnableLog = enableLog;
        }

        /// <summary>
        /// 尝试获取窗口句柄
        /// </summary>
        /// <param name="WindowHandle"></param>
        /// <returns></returns>
        public bool TryGetWindowHandle(out HWND WindowHandle)
        {
            try
            {
                WindowHandle = Runing ? (HWND)Process.MainWindowHandle : HWND.NULL;
            }
            catch (Exception)
            {
                WindowHandle = HWND.NULL;
            }

            return !WindowHandle.IsNull;
        }

        public async Task<(bool Successful, List<string> Output, List<string> Error)> StartAsync(LogSource logSource, int timeout = 100000, CancellationToken cancellationToken = default)
        {
            var _output = new List<string>();
            var _error = new List<string>();

            Process = new()
            {
                StartInfo = ProcessStartInfo,
            };

            if (ProcessStartInfo.RedirectStandardOutput)
            {
                Process.OutputDataReceived += (s, e) =>
                {
                    if (string.IsNullOrEmpty(e.Data))
                    {
                        OutputWaitHandle?.Set();
                    }
                    else
                    {
                        _output.Add(e.Data);
                        //LogResults.Add(new(DateTime.Now, logSource, LogLevel.Info, e.Data));
                        if (EnableLog)
                        {
                            MainWindow.Instance.Dispatcher.Invoke(() =>
                            {
                                MainViewModel.Instance.LogInfoItems.Add(new(DateTime.Now, logSource, LogLevel.Info, e.Data));
                            });
                        }
                    }
                };
            }

            if (ProcessStartInfo.RedirectStandardError)
            {
                Process.ErrorDataReceived += (s, e) =>
                {
                    if (string.IsNullOrEmpty(e.Data))
                    {
                        ErrorWaitHandle?.Set();
                    }
                    else
                    {
                        _error.Add(e.Data);
                        //LogResults.Add(new(DateTime.Now, logSource, LogLevel.Error, e.Data));
                        if (EnableLog)
                        {
                            MainWindow.Instance.Dispatcher.Invoke(() =>
                            {
                                MainViewModel.Instance.LogInfoItems.Add(new(DateTime.Now, logSource, LogLevel.Error, e.Data));
                            });
                        }
                    }
                };
            }

            Runing = true;
            Process.Start();
            if (ProcessStartInfo.RedirectStandardOutput)
                Process.BeginOutputReadLine();
            if (ProcessStartInfo.RedirectStandardError)
                Process.BeginErrorReadLine();
            await Process.WaitForExitAsync(cancellationToken);
            if (ProcessStartInfo.RedirectStandardOutput)
                OutputWaitHandle.WaitOne(timeout);
            if (ProcessStartInfo.RedirectStandardError)
                ErrorWaitHandle.WaitOne(timeout);

            Runing = false;

            return _error.Count == 0 ? ((bool Successful, List<string> Output, List<string> Error))(true, _output, _error) : ((bool Successful, List<string> Output, List<string> Error))(false, _output, _error);
        }

        public void Close()
        {
            try
            {
                Runing = false;
                Process.Kill();
                OutputWaitHandle.Dispose();
                ErrorWaitHandle.Dispose();
                OutputWaitHandle = new(false);
                ErrorWaitHandle = new(false);
            }
            catch (Exception ex)
            {
                MainViewModel.Instance.LogInfoItems.Add(new(DateTime.Now, LogSource.MainProgram, LogLevel.Error, $"试图关闭{ProcessStartInfo.FileName}失败！启动参数: {ProcessStartInfo.Arguments}, 错误详情: {ex}"));
            }
        }
    }
}
