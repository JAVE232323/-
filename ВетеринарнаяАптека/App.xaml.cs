using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity.Core;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace ВетеринарнаяАптека
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Проверка подключения к БД перед загрузкой главного окна
            if (!CheckDatabaseConnection())
            {
                // Если подключение не удалось, завершаем приложение
                Shutdown();
                return;
            }

            // Если подключение успешно – запускаем главное окно
            var mainWindow = new MainWindow(); // укажите ваше главное окно
            mainWindow.Show();
        }

        private bool CheckDatabaseConnection()
        {
            try
            {
                using (var context = new ВетеринарнаяАптекаEntities())
                {
                    // Выполняем простой запрос для проверки соединения
                    context.Database.ExecuteSqlCommand("SELECT 1");
                }
                return true;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    $"Не удалось подключиться к базе данных.\n\n" +
                    $"Ошибка: {ex.Message}\n\n" +
                    "Пожалуйста, проверьте:\n" +
                    "• Доступность сервера SQL Server\n" +
                    "• Правильность строки подключения в App.config\n" +
                    "• Наличие сети (если сервер удалённый)\n\n" +
                    "Приложение будет закрыто.",
                    "Ошибка подключения",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return false;
            }
            catch (EntityException ex)
            {
                MessageBox.Show(
                    $"Ошибка Entity Framework: {ex.Message}\n\n" +
                    "Проверьте строку подключения в конфигурационном файле.",
                    "Ошибка подключения",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Неизвестная ошибка при подключении к БД: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return false;
            }
        }
    }
}
