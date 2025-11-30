using tools.Models;
using static Vanara.PInvoke.Kernel32;

namespace tools.Utils
{
    public enum AdbDeviceStatus
    {
        System,
        Sideload,
        Unauthorized,
        Offline
    }

    class ADB(string arguments = "", string fileName = "Tool/platform-tools/adb.exe") : ProgramExecute(fileName, arguments, true)
    {
        /// <summary>
        /// 获取设备列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<(string ID, AdbDeviceStatus AdbDeviceStatus)>> Devices()
        {
            EnableLog = false;
            ProcessStartInfo.Arguments = "devices";
            var list = new List<(string ID, AdbDeviceStatus AdbDeviceStatus)>();
            var (_, Output, _) = await StartAsync(LogSource.ADB);

            foreach (var device in Output)
            {
                if (string.IsNullOrWhiteSpace(device))
                    continue;
                if (device.Contains("* daemon", StringComparison.CurrentCultureIgnoreCase))
                    continue;
                if (device.Contains("List of devices attached", StringComparison.CurrentCultureIgnoreCase))
                    continue;

                var deviceId = device.Replace("device", string.Empty).Replace("sideload", string.Empty).Replace("unauthorized", string.Empty).Replace("offline", string.Empty).Replace(" ", string.Empty);
                AdbDeviceStatus status = AdbDeviceStatus.System;

                if (device.Contains("sideload", StringComparison.CurrentCultureIgnoreCase))
                    status = AdbDeviceStatus.Sideload;
                if (device.Contains("unauthorized", StringComparison.CurrentCultureIgnoreCase))
                    status = AdbDeviceStatus.Unauthorized;
                if (device.Contains("offline", StringComparison.CurrentCultureIgnoreCase))
                    status = AdbDeviceStatus.Offline;

                list.Add((deviceId, status));
            }

            return list;
        }

        /// <summary>
        /// ADB重启到 [系统(默认) | bootloader | recovery | sideload | sideload-auto-reboot | edl]
        /// reboot the device; defaults to booting system image but
        /// supports bootloader and recovery too.sideload reboots
        /// into recovery and automatically starts sideload mode,
        /// sideload-auto-reboot is the same but reboots after sideloading.
        /// </summary>
        /// <param name="arguments">[bootloader | recovery | sideload | sideload-auto-reboot | edl]</param>
        public async Task Reboot(string arguments = "")
        {
            EnableLog = true;
            ProcessStartInfo.Arguments = $"reboot{(string.IsNullOrWhiteSpace(arguments) ? string.Empty : $" {arguments}")}";
            _ = await StartAsync(LogSource.ADB);
        }

        /// <summary>
        /// Push本地文件到Android设备
        /// </summary>
        /// <param name="localFile">PC端文件存放路径</param>
        /// <param name="drivcePath">Android设备存放路径</param>
        /// <returns></returns>
        public async Task Push(string localFile, string drivcePath)
        {
            EnableLog = true;
            ProcessStartInfo.Arguments = $"push {localFile} {drivcePath}";
            _ = await StartAsync(LogSource.ADB);
        }

        /// <summary>
        /// 从本地安装APK
        /// </summary>
        /// <param name="localApkFile">本地APK文件</param>
        /// <param name="overlay">是否覆盖安装</param>
        /// <returns></returns>
        public async Task Install(string localApkFile, bool overlay = false)
        {
            EnableLog = true;
            ProcessStartInfo.Arguments = $"install{(overlay ? " -r" : string.Empty)} {localApkFile}";
            _ = await StartAsync(LogSource.ADB);
        }

        /// <summary>
        /// 执行ADB Shell
        /// </summary>
        public class Shell(ADB ADB)
        {
            /// <summary>
            /// 获取设备名
            /// </summary>
            /// <returns>设备名</returns>
            public async Task<string> GetMarketName()
            {
                ADB.EnableLog = false;
                ADB.ProcessStartInfo.Arguments = "shell getprop ro.product.marketname";
                var (_, Output, _) = await ADB.StartAsync(LogSource.ADB);
                return Output.FirstOrDefault() ?? string.Empty;
            }

            /// <summary>
            /// 获取型号
            /// </summary>
            /// <returns>型号</returns>
            public async Task<string> GetProductModele()
            {
                ADB.EnableLog = false;
                ADB.ProcessStartInfo.Arguments = "shell getprop ro.product.model";
                var (_, Output, _) = await ADB.StartAsync(LogSource.ADB);
                return Output.FirstOrDefault() ?? string.Empty;
            }

            /// <summary>
            /// 获取代号
            /// </summary>
            /// <returns>代号</returns>
            public async Task<string> GetDesignator()
            {
                ADB.EnableLog = false;
                ADB.ProcessStartInfo.Arguments = "shell getprop ro.product.name";
                var (_, Output, _) = await ADB.StartAsync(LogSource.ADB);
                return Output.FirstOrDefault() ?? string.Empty;
            }

            /// <summary>
            /// 获取安卓SDK版本
            /// </summary>
            /// <returns>安卓SDK版本</returns>
            public async Task<string> GetAndroidVersion()
            {
                ADB.EnableLog = false;
                ADB.ProcessStartInfo.Arguments = "shell getprop ro.build.version.release";
                var (_, androidVersion, _) = await ADB.StartAsync(LogSource.ADB);
                ADB.ProcessStartInfo.Arguments = "shell getprop ro.build.version.min_supported_target_sdk";
                var (_, min_supported_target_sdk, _) = await ADB.StartAsync(LogSource.ADB);
                ADB.ProcessStartInfo.Arguments = "shell getprop ro.build.version.sdk";
                var (_, max_supported_target_sdk, _) = await ADB.StartAsync(LogSource.ADB);
                return $"Android {androidVersion.FirstOrDefault() ?? "Unknow Version"} SDK ({min_supported_target_sdk.FirstOrDefault()} - {max_supported_target_sdk.FirstOrDefault()})";
            }

            /// <summary>
            /// 获取系统编译版本
            /// </summary>
            /// <returns>系统编译版本</returns>
            public async Task<string> GetSystemVersion()
            {
                ADB.EnableLog = false;
                ADB.ProcessStartInfo.Arguments = "shell getprop ro.build.version.incremental";
                var (_, Output, _) = await ADB.StartAsync(LogSource.ADB);
                return Output.FirstOrDefault() ?? string.Empty;
            }

            /// <summary>
            /// 获取内核版本
            /// </summary>
            /// <returns>内核版本</returns>
            public async Task<string> GetKernelVersion()
            {
                ADB.EnableLog = false;
                ADB.ProcessStartInfo.Arguments = "shell uname -r";
                var (_, Output, _) = await ADB.StartAsync(LogSource.ADB);
                return Output.FirstOrDefault() ?? string.Empty;
            }

            /// <summary>
            /// 获取版本日期
            /// </summary>
            /// <returns>版本日期</returns>
            public async Task<string> GetReleaseDate()
            {
                ADB.EnableLog = false;
                ADB.ProcessStartInfo.Arguments = "shell getprop ro.build.version.security_patch";
                var (_, Output, _) = await ADB.StartAsync(LogSource.ADB);
                return Output.FirstOrDefault() ?? string.Empty;
            }

            /// <summary>
            /// 获取A/B 槽位
            /// </summary>
            /// <returns>A/B 槽位</returns>
            public async Task<string> GetSlot()
            {
                ADB.EnableLog = false;
                ADB.ProcessStartInfo.Arguments = "shell getprop ro.boot.slot_suffix";
                var (_, Output, _) = await ADB.StartAsync(LogSource.ADB);
                var slot = Output.FirstOrDefault();
                if (string.IsNullOrEmpty(slot))
                    return string.Empty;

                if (slot.Equals("_a", StringComparison.CurrentCultureIgnoreCase))
                {
                    return "A槽位";
                }

                if (slot.Equals("_b", StringComparison.CurrentCultureIgnoreCase))
                {
                    return "B槽位";
                }

                return slot;
            }
            /// <summary>
            /// 获取BL解锁状态
            /// </summary>
            /// <returns>BL解锁状态</returns>
            public async Task<string> GetBLStatus()
            {
                ADB.EnableLog = false;
                ADB.ProcessStartInfo.Arguments = "shell getprop ro.secureboot.lockstate";
                var (_, Output, _) = await ADB.StartAsync(LogSource.ADB);
                var blStatus = Output.FirstOrDefault();
                if (string.IsNullOrEmpty(blStatus))
                    return string.Empty;

                if (blStatus.Equals("locked", StringComparison.CurrentCultureIgnoreCase))
                {
                    return "已锁定";
                }

                if (blStatus.Equals("unlocked", StringComparison.CurrentCultureIgnoreCase))
                {
                    return "已解锁";
                }

                return blStatus;
            }
        }
    }
}
