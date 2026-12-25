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
using TimeLord_Патрушева.Pages;

namespace TimeLord_Патрушева
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public enum pages
        {
            stopwatch,//секундомер
            timer // таймер
        }

        

        public void OpenPages(pages page)
        {
            if (page == pages.stopwatch)
                Frame.Navigate(new Pages.Stopwatch());
            if (page == pages.timer)
                Frame.Navigate(new Pages.Timer());
        }

        private void Stopwatch_Click(object sender, RoutedEventArgs e)
        {

            OpenPages(pages.stopwatch);
        }

        private void Timer_Click(object sender, RoutedEventArgs e)
        {
            OpenPages(pages.timer);
        }
    }

}
