using Vanara.PInvoke;

namespace tools.Utils
{
    public class Win32Util
    {
        /// <summary>
        /// 将第三方窗体嵌入到容器内
        /// </summary>
        public static async Task SetParentAsync(Scrcpy scrcpy, MainWindow mainWindow)
        {
            while (true)
            {
                await Task.Delay(500);

                if (!scrcpy.Runing)
                    continue;

                if (scrcpy.TryGetWindowHandle(out HWND hwnd))
                {
                    User32.SetParent(hwnd, mainWindow.scrcpyPanel.Child.Handle);
                    RemoveWindowTitle(hwnd);
                    ResetWindowPosAndSize(hwnd, mainWindow);
                    break;
                }
            }
        }

        /// <summary>
        /// 还原第三方窗体
        /// </summary>
        public static async Task ResetParentAsync(Scrcpy scrcpy)
        {
            while (true)
            {
                await Task.Delay(500);

                if (!scrcpy.Runing)
                    continue;

                if (scrcpy.TryGetWindowHandle(out HWND hwnd))
                {
                    User32.SetParent(hwnd, HWND.NULL);
                    ResetWindowTitle(hwnd);
                    break;
                }
            }
        }

        /// <summary>
        /// 去除窗体标题
        /// </summary>
        /// <param name="vHandle">窗口句柄</param>
        public static void RemoveWindowTitle(HWND vHandle)
        {
            var style = User32.GetWindowLong(vHandle, User32.WindowLongFlags.GWL_STYLE);
            User32.SetWindowLong(vHandle, User32.WindowLongFlags.GWL_STYLE, style & ~0x00C00000 & ~0x00040000);
        }

        /// <summary>
        /// 重置窗体标题
        /// </summary>
        /// <param name="vHandle">窗口句柄</param>
        public static void ResetWindowTitle(HWND vHandle)
        {
            var style = User32.GetWindowLong(vHandle, User32.WindowLongFlags.GWL_STYLE);
            User32.SetWindowLong(vHandle, User32.WindowLongFlags.GWL_STYLE, style | 0x00C00000 | 0x00040000);
        }

        /// <summary>
        /// 重新调整窗口位置和大小
        /// </summary>
        /// <param name="hwnd"></param>
        /// <param name="mainWindow"></param>
        public static void ResetWindowPosAndSize(HWND hwnd, MainWindow mainWindow)
        {
            if (User32.GetWindowRect(hwnd, out var rect))
            {
                User32.MoveWindow(hwnd, 0, 0, rect.Width, rect.Height - 2, true);
                //var width = mainWindow.buttonMenu.DesiredSize.Width * 2 + rect.Width;
                var height = rect.Height;

                /*if (mainWindow.Width != width)
                {
                    mainWindow.Width = width;
                }*/

                if (mainWindow.Height != height)
                {
                    mainWindow.Height = height;
                }
            }
        }
    }
}
