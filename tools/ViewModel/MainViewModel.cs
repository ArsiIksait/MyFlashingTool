using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Text;
using tools.Models;
using tools.Utils;

namespace tools.ViewModel
{
    enum InstallOrPushMethod
    {
        InstallAPK,
        PushFile,
        OpenProgram,
        JustDownload
    }

    public partial class MainViewModel : ObservableObject
    {
        public static MainViewModel Instance { get; private set; } = null!;
        public DriverInfo DriverInfo { get; set; } = new();
        public bool SetScrcpyScreenWindow = true;
        private bool AdbDriverConnected = false;
        private bool FastbootDriverConnected = false;
        private AdbDeviceStatus DriverStatus = AdbDeviceStatus.Offline;
        private bool _scrcpyDisposed = true;
        private bool _fastbootDisposed = true;
        private readonly ADB ADB = new();
        private readonly ADB.Shell AdbShell = null!;
        public readonly Scrcpy Scrcpy = new();
        private readonly Fastboot Fastboot = new();
        private CancellationTokenSource ScrcpyTaskCancellTokenSource = new();
        private Task ScrcpyTask = null!;


        [ObservableProperty]
        private string status = string.Empty;
        [ObservableProperty]
        private string marketName = string.Empty;
        [ObservableProperty]
        private string productModel = string.Empty;
        [ObservableProperty]
        private string designator = string.Empty;
        [ObservableProperty]
        private string androidVersion = string.Empty;
        [ObservableProperty]
        private string systemVersion = string.Empty;
        [ObservableProperty]
        private string kernelVersion = string.Empty;
        [ObservableProperty]
        private string releaseDate = string.Empty;
        [ObservableProperty]
        private string slot = string.Empty;
        [ObservableProperty]
        private string blStatus = string.Empty;

        [ObservableProperty]
        private ObservableCollection<LogInfo> logInfoItems;

        public MainViewModel()
        {
            Instance = this;
            AdbShell = new(ADB);
            UpdataDriverInfo();
            LogInfoItems = [new(DateTime.Now, LogSource.MainProgram, LogLevel.Info, "日志输出")];
            //LogInfoItems.CollectionChanged += LogInfoItems_CollectionChanged;
        }

        /*private void LogInfoItems_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems == null)
                return;

            if (e.NewItems.Count > 0)
                MainWindow.Instance.LogInfo.ScrollIntoView(e.NewItems[0]);
        }*/

        private void UpdataDriverInfo()
        {
            Status = $"连接状态: {DriverInfo.Status}";
            MarketName = $"设备名: {DriverInfo.MarketName}";
            ProductModel = $"型号: {DriverInfo.ProductModel}";
            Designator = $"代号: {DriverInfo.Designator}";
            AndroidVersion = $"安卓版本: {DriverInfo.AndroidVersion}";
            SystemVersion = $"系统版本: {DriverInfo.SystemVersion}";
            KernelVersion = $"内核版本: {DriverInfo.KernelVersion}";
            ReleaseDate = $"版本日期: {DriverInfo.ReleaseDate}";
            Slot = $"A/B槽位: {DriverInfo.Slot}";
            BlStatus = $"BL状态: {DriverInfo.BLStatus}";
        }

        public async Task StartScrcpy()
        {
            _scrcpyDisposed = false;
            LogInfoItems.Add(new(DateTime.Now, LogSource.ADB, LogLevel.Info, "开始监听USB手机设备，请使用USB数据线连接手机和电脑，并启用USB调试"));

            while (!_scrcpyDisposed)
            {
                var result = await ADB.Devices();

                if (result.Count > 0 && !AdbDriverConnected)
                {
                    var device = result.FirstOrDefault();

                    switch (device.AdbDeviceStatus)
                    {
                        case AdbDeviceStatus.System:
                            LogInfoItems.Add(new(DateTime.Now, LogSource.ADB, LogLevel.Info, $"设备已连接: {result.FirstOrDefault().ID}"));
                            break;
                        case AdbDeviceStatus.Sideload:
                            if (DriverStatus == AdbDeviceStatus.Sideload)
                                continue;
                            LogInfoItems.Add(new(DateTime.Now, LogSource.ADB, LogLevel.Info, $"设备已进入Sideload (如需重启到系统请使用ADB重启到系统命令: adb reboot): {result.FirstOrDefault().ID}"));
                            DriverStatus = AdbDeviceStatus.Sideload;
                            continue;
                        case AdbDeviceStatus.Unauthorized:
                            if (DriverStatus == AdbDeviceStatus.Unauthorized)
                                continue;
                            LogInfoItems.Add(new(DateTime.Now, LogSource.ADB, LogLevel.Info, $"设备未认证: {result.FirstOrDefault().ID}"));
                            DriverStatus = AdbDeviceStatus.Unauthorized;
                            continue;
                        case AdbDeviceStatus.Offline:
                            if (DriverStatus == AdbDeviceStatus.Offline)
                                continue;
                            LogInfoItems.Add(new(DateTime.Now, LogSource.ADB, LogLevel.Info, $"设备已离线: {result.FirstOrDefault().ID}"));
                            DriverStatus = AdbDeviceStatus.Offline;
                            continue;
                    }

                    DriverInfo driverInfo = new(status: "已连接ADB", marketname: await AdbShell.GetMarketName(), productModel: await AdbShell.GetProductModele(), designator: await AdbShell.GetDesignator(), androidVersion: await AdbShell.GetAndroidVersion(), systemVersion: await AdbShell.GetSystemVersion(), kernelVersion: await AdbShell.GetKernelVersion(), releaseDate: await AdbShell.GetReleaseDate(), slot: await AdbShell.GetSlot(), bLStatus: await AdbShell.GetBLStatus());
                    DriverInfo = driverInfo;
                    UpdataDriverInfo();
                    AdbDriverConnected = true;

                    if (SetScrcpyScreenWindow)
                        _ = Win32Util.SetParentAsync(Scrcpy, MainWindow.Instance);

                    LogInfoItems.Add(new(DateTime.Now, LogSource.Scrcpy, LogLevel.Info, $"正在启动投屏"));
                    //await Scrcpy.StartAsync(LogSource.Scrcpy);
                    ScrcpyTask = Scrcpy.StartAsync(LogSource.Scrcpy, cancellationToken: ScrcpyTaskCancellTokenSource.Token);
                    try
                    {
                        await ScrcpyTask;
                    }
                    catch (Exception)
                    {
                    }
                }

                if (!Scrcpy.Runing && AdbDriverConnected)
                {
                    LogInfoItems.Add(new(DateTime.Now, LogSource.Scrcpy, LogLevel.Warning, "ADB/投屏已断开"));
                    DriverInfo driverInfo = new();
                    DriverInfo = driverInfo;
                    UpdataDriverInfo();
                    AdbDriverConnected = false;
                    await Task.Delay(1000);
                }

                await Task.Delay(1000);
            }
        }

        public async Task StartFastboot()
        {
            _fastbootDisposed = false;
            LogInfoItems.Add(new(DateTime.Now, LogSource.Fastboot, LogLevel.Info, "开始监听处于Fastboot模式中的手机，请使用USB数据线连接手机和电脑"));

            while (!_fastbootDisposed)
            {
                var result = await Fastboot.Devices();

                if (result.Count > 0 && !FastbootDriverConnected)
                {
                    var device = result.FirstOrDefault();
                    DriverInfo driverInfo = new(status: "已连接Fastboot", productModel: await Fastboot.GetProductModele(), slot: await Fastboot.GetSlot(), bLStatus: await Fastboot.GetBLStatus());
                    DriverInfo = driverInfo;
                    UpdataDriverInfo();
                    LogInfoItems.Add(new(DateTime.Now, LogSource.Fastboot, LogLevel.Info, $"设备已连接: {device}"));
                    FastbootDriverConnected = true;
                }
                else if (result.Count == 0 && FastbootDriverConnected)
                {
                    LogInfoItems.Add(new(DateTime.Now, LogSource.Fastboot, LogLevel.Warning, "设备已断开"));
                    DriverInfo driverInfo = new();
                    DriverInfo = driverInfo;
                    UpdataDriverInfo();
                    FastbootDriverConnected = false;
                }

                await Task.Delay(1000);
            }
        }

        public void StopScrcpy()
        {
            Scrcpy.Close();
            LogInfoItems.Add(new(DateTime.Now, LogSource.Scrcpy, LogLevel.Info, "已停止投屏"));
            _scrcpyDisposed = true;
        }

        /// <summary>
        /// 下载并安装APK，Push文件，运行程序
        /// </summary>
        /// <param name="method">InstallAPK | OpenProgram | PushFile</param>
        /// <param name="folder">本地文件夹路径</param>
        /// <param name="fileName">文件名</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private async Task InstallOrPush(InstallOrPushMethod method, string url, string folder, string fileName)
        {
            var filePath = Path.Combine(Application.StartupPath, Path.Combine(folder, fileName));
            
            if (!File.Exists(filePath))
            {
                LogInfoItems.Add(new(DateTime.Now, LogSource.MainProgram, LogLevel.Info, $"正在下载{fileName}"));

                if (!await FileDownload.DownloadAsync(url, folder, fileName))
                {
                    LogInfoItems.Add(new(DateTime.Now, LogSource.MainProgram, LogLevel.Error, $"下载{fileName}失败!"));
                    return;
                }
            }

            switch (method)
            {
                case InstallOrPushMethod.InstallAPK:
                    LogInfoItems.Add(new(DateTime.Now, LogSource.MainProgram, LogLevel.Info, $"正在安装{fileName}"));
                    await ADB.Install(filePath);
                    LogInfoItems.Add(new(DateTime.Now, LogSource.MainProgram, LogLevel.Info, "安装完成，请检查是否安装成功"));
                    break;
                case InstallOrPushMethod.PushFile:
                    LogInfoItems.Add(new(DateTime.Now, LogSource.MainProgram, LogLevel.Info, $"正在推送文件{filePath}到手机/storage/emulated/0/Download/{fileName}"));
                    await ADB.Push(filePath, $"/storage/emulated/0/Download/{fileName}");
                    LogInfoItems.Add(new(DateTime.Now, LogSource.MainProgram, LogLevel.Info, "推送完成，请检查是否推送成功"));
                    break;
                case InstallOrPushMethod.OpenProgram:
                    try
                    {
                        var startInfo = new ProcessStartInfo()
                        {
                            FileName = "cmd.exe",
                            Arguments = $"/c start {filePath}",
                            CreateNoWindow = true
                        };

                        Process.Start(startInfo);
                        LogInfoItems.Add(new(DateTime.Now, LogSource.MainProgram, LogLevel.Info, $"下载完成，已自动打开{fileName}"));
                    }
                    catch (Exception ex)
                    {
                        LogInfoItems.Add(new(DateTime.Now, LogSource.MainProgram, LogLevel.Error, $"尝试打开{fileName}时出现错误: {ex}"));
                    }
                    break;
                case InstallOrPushMethod.JustDownload:
                    LogInfoItems.Add(new(DateTime.Now, LogSource.MainProgram, LogLevel.Info, $"{fileName} 下载完成"));
                    break;
            }
        }

        [RelayCommand]
        void ClearnLog()
        {
            LogInfoItems.Clear();
        }

        [RelayCommand]
        async Task ADBReboot(string arge)
        {
            LogInfoItems.Add(new(DateTime.Now, LogSource.ADB, LogLevel.Info, $"正在将设备重启到: {(string.IsNullOrEmpty(arge) ? "系统" : arge)}"));
            await ADB.Reboot(arge);
        }

        [RelayCommand]
        async Task FastbootReboot(string arge)
        {
            LogInfoItems.Add(new(DateTime.Now, LogSource.Fastboot, LogLevel.Info, $"正在将设备重启到: {(string.IsNullOrEmpty(arge) ? "系统" : arge)}"));
            await Fastboot.Reboot(arge);
        }

        [RelayCommand]
        void StartTerminal(string arge)
        {
            new Terminal(fileName: arge).Start();
        }

        [RelayCommand]
        async Task FastbootFlash(string arge)
        {
            string type = arge.Split('|')[0];
            string restart = arge.Split('|')[1];

            OpenFileDialog openFileDialog = new()
            {
                InitialDirectory = Application.StartupPath,
                Multiselect = false
            };

            if (type == "boot")
            {
                openFileDialog.Title = "选择boot.img";
                openFileDialog.Filter = "所有安卓系统镜像文件|*.img|安卓系统镜像文件|boot.img";
            }
            else if (type == "init_boot")
            {
                openFileDialog.Title = "选择init_boot.img";
                openFileDialog.Filter = "所有安卓系统镜像文件|*.img|安卓系统镜像文件|init_boot.img";
            }

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (Path.GetExtension(openFileDialog.FileName) != ".img")
                    return;

                LogInfoItems.Add(new(DateTime.Now, LogSource.MainProgram, LogLevel.Info, $"正在尝试刷入: {openFileDialog.FileName}"));

                await Fastboot.Flash(type, openFileDialog.FileName);

                if (restart == "true")
                {
                    LogInfoItems.Add(new(DateTime.Now, LogSource.MainProgram, LogLevel.Info, $"刷入完成，正在重启手机"));
                    await Fastboot.Reboot();
                }
            }
        }

        [RelayCommand]
        async Task FastbootFlashing(string arge)
        {
            await Fastboot.Flashing(arge);
        }

        [RelayCommand]
        void OpenDirectory(string name)
        {
            var dirName = name.Split('|');

            foreach (var dir in dirName)
            {
                string dirPath = Path.Combine("Tool", dir);
                if (!Directory.Exists(dirPath))
                    Directory.CreateDirectory(dirPath);

                Process.Start("explorer.exe", dirPath);
            }
        }

        [RelayCommand]
        async Task InstallAPK(string arge)
        {
            string url = arge.Split('|')[0];
            string folder = arge.Split('|')[1];
            string fileName = arge.Split('|')[2];
            await InstallOrPush(InstallOrPushMethod.InstallAPK, url, folder, fileName);
        }

        [RelayCommand]
        async Task PushFile(string arge)
        {
            string url = arge.Split('|')[0];
            string folder = arge.Split('|')[1];
            string fileName = arge.Split('|')[2];
            await InstallOrPush(InstallOrPushMethod.PushFile, url, folder, fileName);
        }

        [RelayCommand]
        async Task InstallDrive(string arge)
        {
            string url = arge.Split('|')[0];
            string folder = arge.Split('|')[1];
            string fileName = arge.Split('|')[2];
            await InstallOrPush(InstallOrPushMethod.OpenProgram, url, folder, fileName);
        }

        [RelayCommand]
        async Task DownloadTool(string arge)
        {
            var arges = arge.Split('|');
            string url = arges[0];
            string folder = arges[1];
            string fileName = arges[2];
            string unzip = arges[3];
            string openFile = string.Empty;

            if (arges.Length == 5)
            {
                openFile = arges[4];
            }


            await InstallOrPush(InstallOrPushMethod.JustDownload, url, folder, fileName);

            if (unzip == "true")
            {
                var zipFile = Path.Combine(folder, fileName);
                ZipFile.ExtractToDirectory(zipFile, folder, Encoding.GetEncoding("GBK"), true);
            }

            if (!string.IsNullOrEmpty(openFile))
            {
                try
                {
                    var startInfo = new ProcessStartInfo()
                    {
                        FileName = $"cmd.exe",
                        Arguments = $"/c start {openFile}",
                        CreateNoWindow = true
                    };

                    Process.Start(startInfo);
                }
                catch (Exception ex)
                {
                    LogInfoItems.Add(new(DateTime.Now, LogSource.MainProgram, LogLevel.Error, $"尝试打开{fileName}时出现错误: {ex}"));
                }
            }
        }

        [RelayCommand]
        async Task SetScreenWindow(string arge)
        {
            /*var startInfo = new ProcessStartInfo()
            {
                FileName = "cmd.exe",
                Arguments = "/c taskkill /t /f /im scrcpy.exe",
                CreateNoWindow = true
            };*/

            if (arge == "true")
            {
                SetScrcpyScreenWindow = true;
                /*Scrcpy.Close();
                ScrcpyTaskCancellTokenSource.Cancel();
                Process.Start(startInfo);
                Scrcpy.Runing = false;*/
                await Win32Util.SetParentAsync(Scrcpy, MainWindow.Instance);
                MainWindow.Instance.sdpButton.Content = "投屏脱离程序";
                MainWindow.Instance.sdpButton.CommandParameter = "false";
            }
            else if (arge == "false")
            {
                SetScrcpyScreenWindow = false;
                /*Scrcpy.Close();
                ScrcpyTaskCancellTokenSource.Cancel();
                Process.Start(startInfo);
                Scrcpy.Runing = false;*/
                await Win32Util.ResetParentAsync(Scrcpy);
                MainWindow.Instance.sdpButton.Content = "投屏嵌入程序";
                MainWindow.Instance.sdpButton.CommandParameter = "true";
            }
        }

        [RelayCommand]
        void StopAdb()
        {
            var startInfo = new ProcessStartInfo()
            {
                FileName = "cmd.exe",
                Arguments = "/c taskkill /t /f /im adb.exe",
                CreateNoWindow = true
            };

            Process.Start(startInfo);
            LogInfoItems.Add(new(DateTime.Now, LogSource.MainProgram, LogLevel.Info, "已结束ADB进程"));
            LogInfoItems.Add(new(DateTime.Now, LogSource.Scrcpy, LogLevel.Warning, "ADB/投屏已断开"));
            DriverInfo driverInfo = new();
            DriverInfo = driverInfo;
            UpdataDriverInfo();
            AdbDriverConnected = false;
        }

        [RelayCommand]
        void OpenDevmgmt()
        {
            var startInfo = new ProcessStartInfo()
            {
                FileName = "cmd.exe",
                Arguments = "/c start devmgmt.msc",
                CreateNoWindow = true
            };

            Process.Start(startInfo);
        }
    }
}
