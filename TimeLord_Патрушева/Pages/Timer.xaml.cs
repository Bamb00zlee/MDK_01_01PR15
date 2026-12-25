using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace TimeLord_Патрушева.Pages
{
    /// <summary>
    /// Логика взаимодействия для Timer.xaml
    /// </summary>
    public partial class Timer : Page
    {
        public DispatcherTimer dispatcherTimer = new DispatcherTimer(); // объявляем таймер
        public int remaining_seconds = 0; // оставшееся время в секундах
        public bool start_timer = false; // переменная старта

        public Timer()
        {
            InitializeComponent();
            dispatcherTimer.Tick += TimerTick; // присваиваем функцию для выполнения
            dispatcherTimer.Interval = new TimeSpan(0, 0, 1); // устанавливаем время для выполнения
        }

        private void StartTimer_Click(object sender, RoutedEventArgs e)
        {
            if (!start_timer)
            {
                // Разбираем строку "00:01:00" на части
                string[] parts = ForTime.Text.Split(':');

                if (parts.Length != 3)
                {
                    MessageBox.Show("Введите время в формате ЧЧ:ММ:СС");
                    return;
                }

                int hours = int.Parse(parts[0]);
                int minutes = int.Parse(parts[1]);
                int seconds = int.Parse(parts[2]);

                remaining_seconds = hours * 3600 + minutes * 60 + seconds;

                if (remaining_seconds <= 0)
                {
                    MessageBox.Show("Введите время больше нуля");
                    return;
                }

                start_timer = true;
                dispatcherTimer.Start();
            }
        }

        private void TimerTick(object sender, EventArgs e)
        {
            remaining_seconds--;

            if (remaining_seconds <= 0)
            {
                dispatcherTimer.Stop();
                start_timer = false;
                ForTime.Text = "00:00:00";
                MessageBox.Show("Время вышло!");
                return;
            }

            TimeSpan remaining = TimeSpan.FromSeconds(remaining_seconds);
            ForTime.Text = remaining.ToString(@"hh\:mm\:ss");
        }
    }
}
