using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity.Infrastructure;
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
    /// Логика взаимодействия для ОкноДобавленияПоставок.xaml
    /// </summary>
    public partial class ОкноДобавленияПоставок : Window
    {
        private ВетеринарнаяАптекаEntities _context;
        private ObservableCollection<PostavkaItem> _items;

        public class PostavkaItem
        {
            public Товары Товар { get; set; }
            public int Количество { get; set; }
            public decimal Закупочная_цена { get; set; }
            public string Серия_партии { get; set; }
            public DateTime Срок_годности { get; set; }
            public decimal Sum => Количество * Закупочная_цена;
        }

        public ОкноДобавленияПоставок(ВетеринарнаяАптекаEntities context)
        {
            InitializeComponent();
            _context = context;
            _items = new ObservableCollection<PostavkaItem>();
            dgItems.ItemsSource = _items;
            LoadSuppliers();
            dpDate.SelectedDate = DateTime.Now;
            UpdateTotal();
        }

        private void LoadSuppliers()
        {
            cbSupplier.ItemsSource = _context.Поставщики.ToList();
        }

        private void UpdateTotal()
        {
            decimal total = _items.Sum(x => x.Sum);
            tbTotal.Text = total.ToString("N2") + " ₽";
        }

        private void AddTovar_Click(object sender, RoutedEventArgs e)
        {
            var selectWindow = new ОкноВыбораТовара(_context);
            if (selectWindow.ShowDialog() == true)
            {
                var existing = _items.FirstOrDefault(x => x.Товар.Код_товара == selectWindow.SelectedTovar.Код_товара);
                if (existing != null)
                {
                    DialogHelper.ShowError("Этот товар уже добавлен. Отредактируйте количество.");
                    return;
                }

                _items.Add(new PostavkaItem
                {
                    Товар = selectWindow.SelectedTovar,
                    Количество = 1,
                    Закупочная_цена = 0,
                    Серия_партии = "SX000",
                    Срок_годности = DateTime.Now.AddYears(2)
                });
                UpdateTotal();
            }
        }

        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.Tag as PostavkaItem;
            if (item != null)
            {
                _items.Remove(item);
                UpdateTotal();
            }
        }

        private bool Validate()
        {
            if (cbSupplier.SelectedValue == null)
            {
                DialogHelper.ShowError("Выберите поставщика");
                return false;
            }
            if (!dpDate.SelectedDate.HasValue)
            {
                DialogHelper.ShowError("Выберите дату поставки");
                return false;
            }
            if (_items.Count == 0)
            {
                DialogHelper.ShowError("Добавьте товары в поставку");
                return false;
            }
            foreach (var item in _items)
            {
                if (item.Количество <= 0)
                {
                    DialogHelper.ShowError($"Некорректное количество для товара '{item.Товар.Наименование}'");
                    return false;
                }
                if (item.Закупочная_цена <= 0)
                {
                    DialogHelper.ShowError($"Некорректная цена для товара '{item.Товар.Наименование}'");
                    return false;
                }
                if (string.IsNullOrWhiteSpace(item.Серия_партии))
                {
                    DialogHelper.ShowError($"Введите серию для товара '{item.Товар.Наименование}'");
                    return false;
                }
                if (item.Срок_годности <= DateTime.Now)
                {
                    DialogHelper.ShowError($"Срок годности просрочен для товара '{item.Товар.Наименование}'");
                    return false;
                }
            }
            return true;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate()) return;

            if (cbSupplier.SelectedValue == null)
            {
                DialogHelper.ShowError("Выберите поставщика.");
                return;
            }
            // Проверка даты поставки
            if (!dpDate.SelectedDate.HasValue)
            {
                DialogHelper.ShowError("Выберите дату поставки.");
                return;
            }
            if (!ValidationHelper.IsValidDate(dpDate.SelectedDate.Value, "Дата поставки", out string dateError))
            {
                DialogHelper.ShowError(dateError);
                return;
            }
            // Проверка наличия товаров
            if (_items.Count == 0)
            {
                DialogHelper.ShowError("Добавьте хотя бы один товар.");
                return;
            }

            foreach (var item in _items)
            {
                if (!ValidationHelper.IsPositiveInt(item.Количество, "Количество", out string error))
                {
                    DialogHelper.ShowError($"Товар '{item.Товар.Наименование}': {error}");
                    return;
                }
                if (!ValidationHelper.IsPositiveDecimal(item.Закупочная_цена, "Закупочная цена", out error))
                {
                    DialogHelper.ShowError($"Товар '{item.Товар.Наименование}': {error}");
                    return;
                }
                if (!ValidationHelper.IsNotEmpty(item.Серия_партии, "Серия партии", out error))
                {
                    DialogHelper.ShowError($"Товар '{item.Товар.Наименование}': {error}");
                    return;
                }
                if (!ValidationHelper.IsExpiryDateValid(item.Срок_годности, out error))
                {
                    DialogHelper.ShowError($"Товар '{item.Товар.Наименование}': {error}");
                    return;
                }
            }

            try
            {
                // Получаем максимальный код поставки
                int newPostavkaId = _context.Поставки.Any()
                    ? _context.Поставки.Max(x => x.Код_поставки) + 1
                    : 1;

                // Создаём поставку
                var postavka = new Поставки
                {
                    Код_поставки = newPostavkaId,
                    Код_поставщика = (int)cbSupplier.SelectedValue,
                    Код_сотрудника = ТекущийПользователь.Код_сотрудника,
                    Дата_поставки = dpDate.SelectedDate.Value
                };
                _context.Поставки.Add(postavka);

                // Сохраняем поставку, чтобы получить возможность добавить состав
                _context.SaveChanges();

                // Добавляем состав поставки
                foreach (var item in _items)
                {
                    var postavkaItem = new Состав_поставки
                    {
                        Код_поставки = newPostavkaId,
                        Код_товара = item.Товар.Код_товара,
                        Количество = item.Количество,
                        Закупочная_цена = item.Закупочная_цена,
                        Серия_партии = item.Серия_партии,
                        Срок_годности = item.Срок_годности
                    };
                    _context.Состав_поставки.Add(postavkaItem);
                }

                // Сохраняем состав поставки
                _context.SaveChanges();

                DialogHelper.ShowInfo($"Поставка №{newPostavkaId} оформлена");
                DialogResult = true;
                Close();
            }
            catch (DbUpdateException ex)
            {
                var innerException = ex.InnerException?.Message ?? ex.Message;
                DialogHelper.ShowError($"Ошибка сохранения в БД: {innerException}");
            }
            catch (Exception ex)
            {
                DialogHelper.ShowError($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
