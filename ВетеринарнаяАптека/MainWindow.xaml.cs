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

namespace ВетеринарнаяАптека
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ВетеринарнаяАптекаEntities _context;

        public MainWindow()
        {
            InitializeComponent();
            _context = new ВетеринарнаяАптекаEntities();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = tbLogin.Text.Trim();
            string password = pbPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                tbStatus.Text = "Заполните логин и пароль!";
                return;
            }

            string hashedPassword = HashHelper.HashPassword(password);

            var user = _context.Сотрудники
                .FirstOrDefault(x => x.Логин == login && x.Пароль == password); // В реальном проекте используйте hashedPassword

            if (user == null)
            {
                tbStatus.Text = "Неверный логин или пароль!";
                return;
            }

            // Сохраняем информацию о текущем пользователе
            ТекущийПользователь.Код_сотрудника = user.Код_сотрудника;
            ТекущийПользователь.Фамилия = user.Фамилия;
            ТекущийПользователь.Имя = user.Имя;
            ТекущийПользователь.Отчество = user.Отчество;
            ТекущийПользователь.Логин = user.Логин;
            ТекущийПользователь.IsAdmin = user.Код_должности == 4 || user.Код_должности == 7; // Администратор или зав. аптекой

            // Определяем должность
            var dolgnost = _context.Должности.FirstOrDefault(d => d.Код_должности == user.Код_должности);
            ТекущийПользователь.Должность = dolgnost?.Наименование_должности ?? "Сотрудник";

            // Открываем главное окно в зависимости от роли
            if (ТекущийПользователь.IsAdmin)
            {
                var adminWindow = new ОкноАдминистратора();
                adminWindow.Show();
            }
            else
            {
                var pharmacistWindow = new ОкноФармацевта();
                pharmacistWindow.Show();
            }

            this.Close();
        }
    }
}
