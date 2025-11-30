using System.Text;
using System.Windows;
using System.Windows.Controls;
using tools.Models;
using tools.ViewModel;
using Application = System.Windows.Application;

namespace tools
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static MainWindow Instance { get; private set; } = null!;
        public MainWindow()
        {
            Instance = this;
            InitializeComponent();
            MainViewModel mainViewModel = new();
            DataContext = mainViewModel;
            _ = mainViewModel.StartScrcpy();
            _ = mainViewModel.StartFastboot();
            Application.Current.Exit += new ExitEventHandler(MainWindow_Exit);
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        private void MainWindow_Exit(object sender, ExitEventArgs e)
        {
            MainViewModel.Instance.Scrcpy.Close();
        }

        private void ListView_DriverInfo_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.C)
            {
                var sb = new StringBuilder();
                foreach (var obj in DriverInfo.SelectedItems)
                {
                    var _obj = (TextBlock)obj;
                    sb.AppendLine(_obj.Text);
                }
                System.Windows.Clipboard.SetText(sb.ToString());
            }
        }

        private void ListView_LogInfo_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.C)
            {
                var sb = new StringBuilder();
                foreach (var obj in LogInfo.SelectedItems)
                {
                    var _obj = (LogInfo)obj;
                    sb.AppendLine(_obj.ToString());
                }
                System.Windows.Clipboard.SetText(sb.ToString());
            }
        }
    }
}