using System.Collections.Concurrent;
using tools.Models;

namespace tools.Utils
{
    class Fastboot(string arguments = "", string fileName = "Tool/platform-tools/fastboot.exe") : ProgramExecute(fileName, arguments, true)
    {
        /// <summary>
        /// 获取设备列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<string>> Devices()
        {
            EnableLog = false;
            ProcessStartInfo.Arguments = "devices";
            var list = new List<string>();
            var (_, Output, _) = await StartAsync(LogSource.Fastboot);

            foreach (var device in Output)
            {
                if (string.IsNullOrWhiteSpace(device))
                    continue;

                var deviceId = device.Replace("fastboot", string.Empty).Replace(" ", string.Empty);

                list.Add(deviceId);
            }

            return list;
        }

        /// <summary>
        /// Fastboot重启到 [系统(默认) | bootloader | fastboot(fastboota 用户空间的fastboot)]
        /// Reboot device.
        /// </summary>
        /// <param name="arguments">[bootloader | fastboot]</param>
        public async Task Reboot(string arguments = "")
        {
            EnableLog = true;
            ProcessStartInfo.Arguments = $"reboot{(string.IsNullOrWhiteSpace(arguments) ? string.Empty : $" {arguments}")}";
            _ = await StartAsync(LogSource.Fastboot);
        }

        /// <summary>
        /// 刷入boot
        /// </summary>
        /// <param name="type">boot | init_boot</param>
        /// <param name="path">boot/init_boot.img文件位置</param>
        /// <returns></returns>
        public async Task Flash(string type = "boot", string path = "boot.img")
        {
            EnableLog = true;
            ProcessStartInfo.Arguments = $"flash {type} {path}";
            _ = await StartAsync(LogSource.Fastboot);
        }

        /// <summary>
        /// BL加密/解锁/查询状态
        /// locking/unlocking:
        /// flashing lock|unlock Lock/unlock partitions for flashing
        /// flashing lock_critical|unlock_critical
        /// Lock/unlock 'critical' bootloader partitions.
        /// flashing get_unlock_ability
        /// ///Check whether unlocking is allowed (1) or not(0).
        /// </summary>
        /// <param name="arguments"></param>
        /// <returns></returns>
        public async Task Flashing(string arguments = "")
        {
            EnableLog = true;
            ProcessStartInfo.Arguments = $"flashing {arguments}";
            _ = await StartAsync(LogSource.Fastboot);
        }

        /// <summary>
        /// 获取型号
        /// </summary>
        /// <returns>型号</returns>
        public async Task<string> GetProductModele()
        {
            EnableLog = false;
            ProcessStartInfo.Arguments = "getvar product";
            var (_, _, Error) = await StartAsync(LogSource.Fastboot);
            return Error.FirstOrDefault()?.Replace("product:", string.Empty)?.Replace(" ", string.Empty) ?? string.Empty;
        }

        /// <summary>
        /// 获取A/B 槽位
        /// </summary>
        /// <returns>A/B 槽位</returns>
        public async Task<string> GetSlot()
        {
            EnableLog = false;
            ProcessStartInfo.Arguments = "getvar current-slot";
            var (_, _, Error) = await StartAsync(LogSource.Fastboot);
            var slot = Error.FirstOrDefault()?.Replace("current-slot:", string.Empty)?.Replace(" ", string.Empty);
            if (string.IsNullOrEmpty(slot))
                return string.Empty;

            if (slot.Equals("a", StringComparison.CurrentCultureIgnoreCase))
            {
                return "A槽位";
            }

            if (slot.Equals("b", StringComparison.CurrentCultureIgnoreCase))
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
            EnableLog = false;
            ProcessStartInfo.Arguments = "getvar unlocked";
            var (_, _, Error) = await StartAsync(LogSource.Fastboot);
            var blStatus = Error.FirstOrDefault()?.Replace("unlocked:", string.Empty)?.Replace(" ", string.Empty);
            if (string.IsNullOrEmpty(blStatus))
                return string.Empty;

            if (blStatus.Equals("no", StringComparison.CurrentCultureIgnoreCase))
            {
                return "已锁定";
            }

            if (blStatus.Equals("yes", StringComparison.CurrentCultureIgnoreCase))
            {
                return "已解锁";
            }

            return blStatus;
        }
    }
}
