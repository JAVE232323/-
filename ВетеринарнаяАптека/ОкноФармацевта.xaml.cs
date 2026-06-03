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
using System.Windows.Shapes;

namespace ВетеринарнаяАптека
{
    /// <summary>
    /// Логика взаимодействия для ОкноФармацевта.xaml
    /// </summary>
    public partial class ОкноФармацевта : Window
    {
        public ОкноФармацевта()
        {
            InitializeComponent();
            tbUser.Text = $"{ТекущийПользователь.Фамилия} {ТекущийПользователь.Имя} ({ТекущийПользователь.Должность})";

            tbUser.Text = $"{ТекущийПользователь.Фамилия} {ТекущийПользователь.Имя}";

            // Таймер для отображения времени
            var timer = new System.Windows.Threading.DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += (s, e) => tbDateTime.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            timer.Start();

            // По умолчанию открываем страницу оформления продажи
            MainFrame.Navigate(new СтраницаОформленияПродаж());
        }

        private void BtnSale_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new СтраницаОформленияПродаж());
        }

        private void BtnSalesHistory_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Страница_продаж(isPharmacistMode: true));
        }

        private void BtnTovary_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new СтраницаТовары());
        }

        private void BtnClients_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new СтраницаКлиентов(isPharmacistMode: true));
        }

        private void BtnOstatki_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new СтраницаОстатковТоваров());
        }

        private void BtnProshli_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new СтраницаПросроченныхТоваров());
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            if (DialogHelper.ShowConfirm("Вы уверены, что хотите выйти?"))
            {
                var mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            if (DialogHelper.ShowConfirm("Вы уверены, что хотите выйти?"))
            {
                var mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
        }
    }
}
