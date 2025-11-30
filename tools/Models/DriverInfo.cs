namespace tools.Models
{
    /// <summary>
    /// 设备信息
    /// </summary>
    /// <param name="status">连接状态</param>
    /// <param name="marketname">设备名</param>
    /// <param name="productModel">型号</param>
    /// <param name="designator">代号</param>
    /// <param name="androidVersion">安卓SDK版本</param>
    /// <param name="systemVersion">系统编译版本</param>
    /// <param name="kernelVersion">内核版本</param>
    /// <param name="releaseDate">版本日期</param>
    /// <param name="slot">A/B 槽位</param>
    /// <param name="bLStatus">BL解锁状态</param>
    public class DriverInfo(string? status = null, string? marketname = null, string? productModel = null, string? designator = null, string? androidVersion = null, string? systemVersion = null, string? kernelVersion = null, string? releaseDate = null, string? slot = null, string? bLStatus = null)
    {
        /// <summary>
        /// 连接状态
        /// </summary>
        public string Status { get; set; } = $"{status ?? "未连接"}";
        /// <summary>
        /// 设备名
        /// </summary>
        public string MarketName { get; set; } = $"{marketname ?? "---"}";
        /// <summary>
        /// 型号
        /// </summary>
        public string ProductModel { get; set; } = $"{productModel ?? "---"}";
        /// <summary>
        /// 代号
        /// </summary>
        public string Designator { get; set; } = $"{designator ?? "---"}";
        /// <summary>
        /// 安卓SDK版本
        /// </summary>
        public string AndroidVersion { get; set; } = $"{androidVersion ?? "---"}";
        /// <summary>
        /// 系统编译版本
        /// </summary>
        public string SystemVersion { get; set; } = $"{systemVersion ?? "---"}";
        /// <summary>
        /// 内核版本
        /// </summary>
        public string KernelVersion { get; set; } = $"{kernelVersion ?? "---"}";
        /// <summary>
        /// 版本日期
        /// </summary>
        public string ReleaseDate { get; set; } = $"{releaseDate ?? "---"}";
        /// <summary>
        /// A/B 槽位
        /// </summary>
        public string Slot { get; set; } = $"{slot ?? "---"}";
        /// <summary>
        /// BL解锁状态
        /// </summary>
        public string BLStatus { get; set; } = $"{bLStatus ?? "---"}";
    }
}
