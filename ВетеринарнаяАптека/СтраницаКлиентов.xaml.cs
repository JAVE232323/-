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
    /// Логика взаимодействия для СтраницаКлиентов.xaml
    /// </summary>
    public partial class СтраницаКлиентов : Page
    {
        private ВетеринарнаяАптекаEntities _context;
        private Клиенты _selectedClient;
        private bool _isPharmacistMode;

        //Класс для отображения клиентов 
        public class ClientDisplay
        {
            public int Код_клиента { get; set; }
            public string Фамилия { get; set; }
            public string Имя { get; set; }
            public string Отчество { get; set; }
            public string Телефон { get; set; }
            public int AnimalsCount { get; set; }
            public string FullName => $"{Фамилия} {Имя} {(string.IsNullOrEmpty(Отчество) ? "" : Отчество)}".Trim();
            public string ShortName => $"{Фамилия} {Имя?[0]}." + (string.IsNullOrEmpty(Отчество) ? "" : $"{Отчество?[0]}.");
        }

        public class AnimalDisplay
        {
            public int Код_животного { get; set; }
            public string Кличка { get; set; }
            public string Вид_животного { get; set; }
            public string Порода { get; set; }
            public DateTime? Дата_рождения { get; set; }
            public string Ветеринарный_паспорт { get; set; }
            public string Возраст
            {
                get
                {
                    if (!Дата_рождения.HasValue) return "Не указан";
                    var age = DateTime.Now.Year - Дата_рождения.Value.Year;
                    if (DateTime.Now.DayOfYear < Дата_рождения.Value.DayOfYear) age--;
                    return $"{age} {(age % 10 == 1 && age % 100 != 11 ? "год" : (age % 10 >= 2 && age % 10 <= 4 && (age % 100 < 10 || age % 100 >= 20) ? "года" : "лет"))}";
                }
            }
            public string Дата_рождения_Формат => Дата_рождения?.ToString("dd.MM.yyyy") ?? "—";
        }

        public СтраницаКлиентов(bool isPharmacistMode = false)
        {
            InitializeComponent();
            _context = new ВетеринарнаяАптекаEntities();

            _isPharmacistMode = isPharmacistMode;

            if (_isPharmacistMode)
            {
                btnEdit.Visibility = Visibility.Collapsed;
                btnDelete.Visibility = Visibility.Collapsed;
            }

            LoadData();
        }
        private void LoadData()
        {
            var clients = _context.Клиенты
                .Select(c => new ClientDisplay
                {
                    Код_клиента = c.Код_клиента,
                    Фамилия = c.Фамилия,
                    Имя = c.Имя,
                    Отчество = c.Отчество,
                    Телефон = c.Телефон,
                    AnimalsCount = _context.Животные.Count(a => a.Код_клиента == c.Код_клиента)
                })
                .OrderBy(c => c.Фамилия)
                .ToList();

            dgClients.ItemsSource = clients;
        }

        private void LoadAnimals(int clientId)
        {
            var animals = _context.Животные
                .Include(x => x.Виды_животных)
                .Include(x => x.Породы)
                .Where(x => x.Код_клиента == clientId)
                .Select(a => new AnimalDisplay
                {
                    Код_животного = a.Код_животного,
                    Кличка = a.Кличка,
                    Вид_животного = a.Виды_животных != null ? a.Виды_животных.Наименование_вида : "—",
                    Порода = a.Породы != null ? a.Породы.Наименование_породы : "—",
                    Дата_рождения = a.Дата_рождения,
                    Ветеринарный_паспорт = a.Ветеринарный_паспорт ?? "—"
                })
                .OrderBy(a => a.Кличка)
                .ToList();

            dgAnimals.ItemsSource = animals;

            if (tbNoAnimals != null)
                tbNoAnimals.Visibility = animals.Any() ? Visibility.Collapsed : Visibility.Visible;
        }

        private void Search()
        {
            string searchText = tbSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(searchText))
            {
                LoadData();
            }
            else
            {
                var result = _context.Клиенты
                    .Where(x => x.Фамилия.ToLower().Contains(searchText) ||
                                x.Имя.ToLower().Contains(searchText) ||
                                x.Телефон.Contains(searchText))
                    .Select(c => new
                    {
                        c.Код_клиента,
                        c.Фамилия,
                        c.Имя,
                        c.Отчество,
                        c.Телефон,
                        AnimalsCount = _context.Животные.Count(a => a.Код_клиента == c.Код_клиента)
                    })
                    .ToList();

                dgClients.ItemsSource = result;
            }
        }

        private void ClearSelection()
        {
            _selectedClient = null;
            dgAnimals.ItemsSource = null;
            tbNoAnimals.Visibility = Visibility.Collapsed;
        }

        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e) => Search();
        private void Search_Click(object sender, RoutedEventArgs e) => Search();

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var win = new ОкноДобавленияРедактированияКлиентов(_context, null);
            if (win.ShowDialog() == true)
            {
                LoadData();
                ClearSelection();
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (_isPharmacistMode)
            {
                DialogHelper.ShowError("Редактирование клиентов недоступно в режиме фармацевта");
                return;
            }

            if (dgClients.SelectedItem == null)
            {
                DialogHelper.ShowError("Выберите клиента для редактирования");
                return;
            }

            dynamic selected = dgClients.SelectedItem;
            int clientId = selected.Код_клиента;
            var client = _context.Клиенты.Find(clientId);

            var win = new ОкноДобавленияРедактированияКлиентов(_context, client);
            if (win.ShowDialog() == true)
            {
                LoadData();
                LoadAnimals(clientId);
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (_isPharmacistMode)
            {
                DialogHelper.ShowError("Удаление клиентов недоступно в режиме фармацевта");
                return;
            }

            if (dgClients.SelectedItem == null)
            {
                DialogHelper.ShowError("Выберите клиента для удаления");
                return;
            }

            var selected = dgClients.SelectedItem as ClientDisplay;
            if (selected == null) return;

            int clientId = selected.Код_клиента;
            var client = _context.Клиенты.Find(clientId);

            int animalsCount = _context.Животные.Count(a => a.Код_клиента == clientId);
            string message = animalsCount > 0
                ? $"У клиента {client.Фамилия} {client.Имя} есть {animalsCount} животных. Удалить клиента и всех его животных?"
                : $"Удалить клиента {client.Фамилия} {client.Имя}?";

            if (DialogHelper.ShowConfirm(message))
            {
                try
                {
                    var animals = _context.Животные.Where(a => a.Код_клиента == clientId);
                    _context.Животные.RemoveRange(animals);
                    _context.Клиенты.Remove(client);
                    _context.SaveChanges();

                    DialogHelper.ShowInfo("Клиент удалён");
                    LoadData();
                    ClearSelection();
                }
                catch (Exception ex)
                {
                    DialogHelper.ShowError($"Ошибка удаления: {ex.Message}");
                }
            }
        }

        private void DgClients_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgClients.SelectedItem is ClientDisplay selected)
            {
                int clientId = selected.Код_клиента;
                _selectedClient = _context.Клиенты.Find(clientId);
                LoadAnimals(clientId);
            }
            else
            {
                ClearSelection();
            }
        }

        private void AddAnimal_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedClient == null)
            {
                DialogHelper.ShowError("Выберите клиента");
                return;
            }

            var win = new ОкноДобавленияРедактированияЖивотного(_context, null, _selectedClient.Код_клиента);
            if (win.ShowDialog() == true)
            {
                LoadAnimals(_selectedClient.Код_клиента);
                LoadData();
            }
        }

        private void EditAnimal_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var animal = button?.Tag as AnimalDisplay;
            if (animal == null) return;

            var animalToEdit = _context.Животные.Find(animal.Код_животного);
            if (animalToEdit == null) return;

            var win = new ОкноДобавленияРедактированияЖивотного(_context, animalToEdit, _selectedClient?.Код_клиента ?? 0);
            if (win.ShowDialog() == true)
            {
                if (_selectedClient != null)
                    LoadAnimals(_selectedClient.Код_клиента);
            }
        }

        private void DeleteAnimal_Click(object sender, RoutedEventArgs e)
        {
            if (_isPharmacistMode)
            {
                DialogHelper.ShowError("Удаление животных недоступно в режиме фармацевта");
                return;
            }

            var button = sender as Button;
            var animal = button?.Tag as AnimalDisplay;
            if (animal == null) return;

            var animalToDelete = _context.Животные.Find(animal.Код_животного);
            if (animalToDelete == null) return;

            if (DialogHelper.ShowConfirm($"Удалить животное '{animal.Кличка}'?"))
            {
                try
                {
                    _context.Животные.Remove(animalToDelete);
                    _context.SaveChanges();
                    if (_selectedClient != null)
                        LoadAnimals(_selectedClient.Код_клиента);
                    LoadData();
                    DialogHelper.ShowInfo("Животное удалено");
                }
                catch (Exception ex)
                {
                    DialogHelper.ShowError($"Ошибка удаления: {ex.Message}");
                }
            }
        }
    }
}

