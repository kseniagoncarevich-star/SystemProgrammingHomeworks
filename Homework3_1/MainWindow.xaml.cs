using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Homework3_1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Process childProcess;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            // Путь к второму приложению
            string appPath = @"C:\Users\Admin\Desktop\ДЗ. Сетевое программирование\SystemProgrammingHomeworks\Homework3_2\bin\Debug\net10.0-windows\Homework3_2";

            // Запуск второго приложения
            childProcess = Process.Start(appPath);
        }

        private void KillButton_Click(object sender, RoutedEventArgs e)
        {
            if (childProcess != null && !childProcess.HasExited)
            {
                childProcess.Kill();
                MessageBox.Show("Процесс завершен");
            }
        }
    }
}