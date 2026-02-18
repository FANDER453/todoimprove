using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace todoimprove
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

        public MainWindow()
        {
            InitializeComponent();
            IntPtr hwnd = new WindowInteropHelper(this).EnsureHandle();
            int trueValue = 1;
            DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref trueValue, sizeof(int));
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("asd");
        }

        private void AllTaskTextBlock(object sender, MouseButtonEventArgs e)
        {
            MainFrame.Navigate(new AllTaskPage());
        }
        private void TodayTextBlock(object sender, MouseButtonEventArgs e)
        {
            MainFrame.Navigate(new TodayPage());
        }
        private void OnWeekTextBlock(object sender, MouseButtonEventArgs e)
        {
            MainFrame.Navigate(new OnWeekPage());
        }
        private void CompletedTextBlock(object sender, MouseButtonEventArgs e)
        {
            MainFrame?.Navigate(new CompletedPage());
        }
    }
}