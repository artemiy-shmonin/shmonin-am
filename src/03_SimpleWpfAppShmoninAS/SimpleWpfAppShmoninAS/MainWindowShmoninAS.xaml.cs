using System;
using System.Windows;
using System.Windows.Threading;

namespace SimpleWpfAppShmoninAS
{
    public partial class MainWindowShmoninAS : Window
    {
        private readonly DispatcherTimer progressTimerShmoninAS = new DispatcherTimer();

        public MainWindowShmoninAS()
        {
            InitializeComponent();
            progressTimerShmoninAS.Interval = TimeSpan.FromMilliseconds(120);
            progressTimerShmoninAS.Tick += AdvanceCheckShmoninAS;
            Closed += (sender, args) => progressTimerShmoninAS.Stop();
        }

        private void StartCheckShmoninAS(object sender, RoutedEventArgs args)
        {
            progressBarShmoninAS.Value = 0;
            buttonAShmoninAS.IsEnabled = false;
            readyShmoninAS.IsChecked = false;
            readyShmoninAS.IsEnabled = false;
            statusShmoninAS.Text = "Идёт проверка структуры файла…";
            progressTimerShmoninAS.Start();
        }

        private void AdvanceCheckShmoninAS(object sender, EventArgs args)
        {
            progressBarShmoninAS.Value += 200;
            if (progressBarShmoninAS.Value < progressBarShmoninAS.Maximum) return;
            progressTimerShmoninAS.Stop();
            statusShmoninAS.Text = "Проверка завершена";
            readyShmoninAS.IsEnabled = true;
            buttonAShmoninAS.IsEnabled = true;
        }
    }
}
