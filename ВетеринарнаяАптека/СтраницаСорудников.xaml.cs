using System;
using System.Collections.Generic;
using System.Data.Entity;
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
    /// Логика взаимодействия для СтраницаСорудников.xaml
    /// </summary>
    public partial class СтраницаСорудников : Page
    {
        private ВетеринарнаяАптекаEntities _context;

        public class EmployeeDisplay
        {
            public int Код_сотрудника { get; set; }
            public string Фамилия { get; set; }
            public string Имя { get; set; }
            public string Отчество { get; set; }
            public string Должность { get; set; }
            public string Телефон { get; set; }
            public string Логин { get; set; }
            public string FullName => $"{Фамилия} {Имя} {(string.IsNullOrEmpty(Отчество) ? "" : Отчество)}".Trim();
            public string ShortName => $"{Фамилия} {Имя?[0]}." + (string.IsNullOrEmpty(Отчество) ? "" : $"{Отчество?[0]}.");
        }
        public СтраницаСорудников()
        {
            InitializeComponent();
            _context = new ВетеринарнаяАптекаEntities();
            LoadData();
        }

        private void LoadData()
        {
            var employees = _context.Сотрудники
                .Include(x => x.Должности)
                .Select(e => new EmployeeDisplay
                {
                    Код_сотрудника = e.Код_сотрудника,
                    Фамилия = e.Фамилия,
                    Имя = e.Имя,
                    Отчество = e.Отчество,
                    Должность = e.Должности != null ? e.Должности.Наименование_должности : "—",
                    Телефон = e.Телефон ?? "—",
                    Логин = e.Логин
                })
                .OrderBy(e => e.Фамилия)
                .ToList();

            dgEmployees.ItemsSource = employees;
        }

        private void Search()
        {
            if (tbSearch == null) return;

            string searchText = tbSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(searchText))
            {
                LoadData();
            }
            else
            {
                var result = _context.Сотрудники
                    .Include(x => x.Должности)
                    .Where(x => x.Фамилия.ToLower().Contains(searchText) ||
                                x.Имя.ToLower().Contains(searchText) ||
                                x.Логин.ToLower().Contains(searchText))
                    .Select(e => new EmployeeDisplay
                    {
                        Код_сотрудника = e.Код_сотрудника,
                        Фамилия = e.Фамилия,
                        Имя = e.Имя,
                        Отчество = e.Отчество,
                        Должность = e.Должности != null ? e.Должности.Наименование_должности : "—",
                        Телефон = e.Телефон ?? "—",
                        Логин = e.Логин
                    })
                    .OrderBy(e => e.Фамилия)
                    .ToList();

                dgEmployees.ItemsSource = result;
            }
        }

        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e) => Search();
        private void Search_Click(object sender, RoutedEventArgs e) => Search();

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var win = new ОкноДобавленияРедактированияСотрудника(_context, null);
            win.ShowDialog();
            LoadData();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            // Исправлено: проверяем EmployeeDisplay, а не Сотрудники
            if (dgEmployees.SelectedItem is EmployeeDisplay selected)
            {
                // Находим оригинального сотрудника в базе данных
                var employee = _context.Сотрудники.Find(selected.Код_сотрудника);
                if (employee == null)
                {
                    DialogHelper.ShowError("Сотрудник не найден");
                    return;
                }

                var win = new ОкноДобавленияРедактированияСотрудника(_context, employee);
                if (win.ShowDialog() == true)
                {
                    LoadData();
                }
            }
            else
            {
                DialogHelper.ShowError("Выберите сотрудника для редактирования");
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            // Исправлено: проверяем EmployeeDisplay, а не Сотрудники
            if (dgEmployees.SelectedItem is EmployeeDisplay selected)
            {
                if (selected.Код_сотрудника == ТекущийПользователь.Код_сотрудника)
                {
                    DialogHelper.ShowError("Нельзя удалить самого себя");
                    return;
                }

                if (DialogHelper.ShowConfirm($"Удалить сотрудника {selected.FullName}?"))
                {
                    try
                    {
                        var employee = _context.Сотрудники.Find(selected.Код_сотрудника);
                        if (employee == null)
                        {
                            DialogHelper.ShowError("Сотрудник не найден");
                            return;
                        }

                        _context.Сотрудники.Remove(employee);
                        _context.SaveChanges();
                        LoadData();
                        DialogHelper.ShowInfo("Сотрудник удалён");
                    }
                    catch (Exception ex)
                    {
                        DialogHelper.ShowError($"Ошибка удаления: {ex.Message}");
                    }
                }
            }
            else
            {
                DialogHelper.ShowError("Выберите сотрудника для удаления");
            }
        }
    }
}
