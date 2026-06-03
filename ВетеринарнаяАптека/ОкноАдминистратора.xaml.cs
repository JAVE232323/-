using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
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
    /// Логика взаимодействия для ОкноАдминистратора.xaml
    /// </summary>
    public partial class ОкноАдминистратора : Window
    {
        private ВетеринарнаяАптекаEntities _context;

        public ОкноАдминистратора()
        {
            InitializeComponent();
            _context = new ВетеринарнаяАптекаEntities();
            tbUser.Text = $"{ТекущийПользователь.Фамилия} {ТекущийПользователь.Имя} ({ТекущийПользователь.Должность})";

            var timer = new System.Windows.Threading.DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += (s, e) => tbDateTime.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            timer.Start();

            // По умолчанию открываем страницу оформления продажи
            MainFrame.Navigate(new СтраницаОформленияПродаж());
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

        private void btnTovary_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new СтраницаТовары());
        private void BtnPostavki_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new СтраницаПоставок());
        private void BtnClients_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new СтраницаКлиентов());        
        private void BtnNewSale_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new СтраницаОформленияПродаж());
        private void BtnSales_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new Страница_продаж());
        private void BtnOstatki_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new СтраницаОстатковТоваров());
        private void BtnProshli_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new СтраницаПросроченныхТоваров());
        private void BtnEmployees_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new СтраницаСорудников());
        private void btnCategories_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new СтраницаКатегорий());
        private void btnManufacturers_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new СтраницаПроизводителей());
        private void btnSuppliers_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new СтраницаПоставщиков());
        private void btnReports_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new СтраницаОтчетов());

    }
}
