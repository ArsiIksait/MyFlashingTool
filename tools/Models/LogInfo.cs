namespace tools.Models
{
    public class LogInfo
    {
        public static int Id { get; set; }
        public DateTime DateTime { get; set; }
        public LogSource LogSource { get; set; }
        public LogLevel LogLevel { get; set; }
        public string Message { get; set; }

        public LogInfo(DateTime dataTime, LogSource logSource, LogLevel logLevel, string message)
        {
            Id++;
            DateTime = dataTime;
            LogSource = logSource;
            LogLevel = logLevel;
            Message = message;
        }

        public override string ToString()
        {
            /*return $"[{DateTime:yyyy-MM-dd HH:mm:ss}] [{Enum.GetName(typeof(LogSource), LogSource)}] [{Enum.GetName(typeof(LogLevel), LogLevel)}]: {Message}";*/
            return $"[{DateTime:yyyy-MM-dd HH:mm:ss}]: {Message}";
        }
    }

    public enum LogSource
    {
        MainProgram,
        ADB,
        Fastboot,
        Scrcpy
    }

    public enum LogLevel
    {
        Info,
        Warning,
        Error
    }
}
