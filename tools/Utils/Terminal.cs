using System.IO;
using tools.Models;

namespace tools.Utils
{
    /// <summary>
    /// 启动终端，默认启动CMD，可选启动Powershell
    /// </summary>
    /// <param name="arguments"></param>
    /// <param name="fileName">cmd.exe | powershell.exe</param>
    class Terminal(string fileName = "cmd.exe", string arguments = "") : ProgramExecute(fileName, arguments)
    {
        public async void Start()
        {
            ProcessStartInfo.WorkingDirectory = Path.Combine(Application.StartupPath, "Tool\\platform-tools");
            ProcessStartInfo.CreateNoWindow = false;
            ProcessStartInfo.RedirectStandardOutput = false;
            ProcessStartInfo.RedirectStandardError = false;
            ProcessStartInfo.StandardOutputEncoding = null;
            ProcessStartInfo.StandardErrorEncoding = null;

            _ = await StartAsync(LogSource.MainProgram);
        }
    }
}
