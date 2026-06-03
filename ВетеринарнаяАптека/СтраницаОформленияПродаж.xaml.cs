using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Логика взаимодействия для СтраницаОформленияПродаж.xaml
    /// </summary>
    public partial class СтраницаОформленияПродаж : Page
    {
        private ВетеринарнаяАптекаEntities _context;
        private ObservableCollection<CartItem> _cart;
        private List<Товары> _allTovary;

        public class CartItem
        {
            public Товары Товар { get; set; }
            public Категории Категоря { get; set; }
            public int Количество { get; set; }
            public decimal Цена_продажи { get; set; }
            public decimal Sum => Количество * Цена_продажи;
        }

        public СтраницаОформленияПродаж()
        {
            InitializeComponent();
            _context = new ВетеринарнаяАптекаEntities();
            _cart = new ObservableCollection<CartItem>();
            dgCart.ItemsSource = _cart;

            LoadData();
            SetCurrentUser();
            UpdateCartInfo();
        }

        private void LoadData()
        {
            // Загрузка клиентов
            var clients = _context.Клиенты.ToList();
            clients.Insert(0, new Клиенты { Код_клиента = 0, Фамилия = "-- Выберите клиента --", Имя = "" });
            cbClient.ItemsSource = clients;
            cbClient.SelectedValue = 0;

            // Загрузка товаров с актуальными остатками
            var postavki = _context.Состав_поставки
                .Where(x => x.Количество > 0 && x.Срок_годности > DateTime.Now)
                .GroupBy(x => x.Код_товара)
                .Select(g => new { Код_товара = g.Key, Остаток = g.Sum(x => x.Количество) })
                .ToDictionary(x => x.Код_товара, x => x.Остаток);

            // Загрузка всех товаров
            _allTovary = _context.Товары
                .Include(x => x.Категории)
                .Include(x => x.Производители)
                .ToList();

            // Для каждого товара заполняем остаток и розничную цену
            foreach (var tovar in _allTovary)
            {
                tovar.Ostatok = postavki.ContainsKey(tovar.Код_товара) ? postavki[tovar.Код_товара] : 0;

                if (tovar.Ostatok > 0)
                {
                    var postavka = _context.Состав_поставки
                        .Where(x => x.Код_товара == tovar.Код_товара && x.Количество > 0 && x.Срок_годности > DateTime.Now)
                        .OrderBy(x => x.Срок_годности)
                        .FirstOrDefault();

                    tovar.RetailPrice = postavka != null ? postavka.Закупочная_цена * 1.3m : 0;
                }
                else
                {
                    tovar.RetailPrice = 0;
                }
            }

            // Отображаем только товары с ненулевым остатком
            dgTovary.ItemsSource = _allTovary.Where(x => x.Ostatok > 0).ToList();
        }

        private void SetCurrentUser()
        {
            tbEmployee.Text = $"{ТекущийПользователь.Фамилия} {ТекущийПользователь.Имя} {ТекущийПользователь.Отчество}".Trim();
            tbDate.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
        }

        private void Search()
        {
            string searchText = tbSearch.Text.Trim().ToLower();
            var source = _allTovary.Where(x => x.Ostatok > 0);
            if (!string.IsNullOrEmpty(searchText))
                source = source.Where(x => x.Наименование.ToLower().Contains(searchText));
            dgTovary.ItemsSource = source.ToList();
        }

        private void AddToCart(Товары tovar)
        {
            var existing = _cart.FirstOrDefault(x => x.Товар.Код_товара == tovar.Код_товара);
            int newQty = existing != null ? existing.Количество + 1 : 1;

            if (newQty > tovar.Ostatok)
            {
                DialogHelper.ShowError($"Недостаточно товара. Доступно: {tovar.Ostatok}");
                return;
            }

            if (existing != null)
                existing.Количество++;
            else
                _cart.Add(new CartItem { Товар = tovar, Количество = 1, Цена_продажи = tovar.RetailPrice });

            dgCart.Items.Refresh();
            UpdateCartInfo();
        }

        private void RemoveFromCart(CartItem item)
        {
            _cart.Remove(item);
            UpdateCartInfo();
        }

        private void UpdateCartInfo()
        {
            decimal total = _cart.Sum(x => x.Sum);
            tbTotal.Text = total.ToString("N2") + " ₽";
            tbItemsCount.Text = _cart.Count.ToString();
            tbStatus.Text = _cart.Any() ? $"{_cart.Count} позиций на сумму {total:N2} ₽" : "Корзина пуста";
        }

        private void ClearCart()
        {
            if (DialogHelper.ShowConfirm("Очистить всю корзину?"))
            {
                _cart.Clear();
                UpdateCartInfo();
            }
        }

        private bool Validate()
        {
            if (cbClient.SelectedValue == null || (int)cbClient.SelectedValue == 0)
            {
                DialogHelper.ShowError("Выберите клиента");
                return false;
            }
            if (!_cart.Any())
            {
                DialogHelper.ShowError("Добавьте товары в корзину");
                return false;
            }
            return true;
        }

        // Проверка остатков перед сохранением (с учётом всех позиций корзины)
        private bool CheckStockBeforeSaving()
        {
            foreach (var item in _cart)
            {
                int available = _context.Состав_поставки
                    .Where(x => x.Код_товара == item.Товар.Код_товара
                                && x.Количество > 0
                                && x.Срок_годности > DateTime.Now)
                    .Sum(x => (int?)x.Количество) ?? 0;

                if (available < item.Количество)
                {
                    DialogHelper.ShowError($"Недостаточное количество товара '{item.Товар.Наименование}' на складе. Доступно: {available} шт.");
                    return false;
                }
            }
            return true;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate()) return;
            if (!CheckStockBeforeSaving()) return;

            try
            {
                int newSaleId = _context.Продажи.Any() ? _context.Продажи.Max(x => x.Код_продажи) + 1 : 1;

                var sale = new Продажи
                {
                    Код_продажи = newSaleId,
                    Код_клиента = (int)cbClient.SelectedValue,
                    Код_сотрудника = ТекущийПользователь.Код_сотрудника,
                    Дата_продажи = DateTime.Now,
                    Итоговая_сумма = _cart.Sum(x => x.Sum)
                };
                _context.Продажи.Add(sale);

                foreach (var item in _cart)
                {
                    // Состав продажи
                    _context.Состав_продажи.Add(new Состав_продажи
                    {
                        Код_продажи = newSaleId,
                        Код_товара = item.Товар.Код_товара,
                        Количество = item.Количество,
                        Цена_продажи = item.Цена_продажи
                    });

                    // Списание остатков (FIFO)
                    int remaining = item.Количество;
                    var batches = _context.Состав_поставки
                        .Where(x => x.Код_товара == item.Товар.Код_товара
                                    && x.Количество > 0
                                    && x.Срок_годности > DateTime.Now)
                        .OrderBy(x => x.Срок_годности)
                        .ToList();

                    foreach (var batch in batches)
                    {
                        if (remaining <= 0) break;
                        int writeOff = Math.Min(remaining, batch.Количество);
                        batch.Количество -= writeOff;
                        remaining -= writeOff;
                    }

                    // Если после списания остаток не обнулился – ошибка (но мы уже проверили, что хватает)
                    if (remaining > 0)
                        throw new Exception($"Не удалось списать товар '{item.Товар.Наименование}'. Остаток {remaining} шт.");
                }

                _context.SaveChanges();

                if (DialogHelper.ShowConfirm($"Продажа №{newSaleId} оформлена на сумму {_cart.Sum(x => x.Sum):N2} ₽\nРаспечатать чек?"))
                    PrintReceipt(newSaleId);

                _cart.Clear();
                UpdateCartInfo();
                NavigationService?.Navigate(new Страница_продаж());
            }
            catch (Exception ex)
            {
                DialogHelper.ShowError($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void PrintReceipt(int saleId)
        {
            var sale = _context.Продажи
                .Include(x => x.Клиенты)
                .Include(x => x.Сотрудники)
                .FirstOrDefault(x => x.Код_продажи == saleId);

            var items = _context.Состав_продажи
                .Include(x => x.Товары)
                .Where(x => x.Код_продажи == saleId)
                .ToList();

            var receiptItems = items.Select(x => new CartItem
            {
                Товар = x.Товары,
                Количество = x.Количество,
                Цена_продажи = x.Цена_продажи
            }).ToList();

            var receiptWindow = new ОкноПечатиЧека(
                clientName: sale?.Клиенты?.FullName ?? "Аноним",
                employeeName: sale?.Сотрудники?.FullName ?? "",
                items: receiptItems,
                total: sale?.Итоговая_сумма ?? 0
            );
            receiptWindow.ShowDialog();
        }

        // Обработчики событий
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (_cart.Any() && DialogHelper.ShowConfirm("Корзина не пуста. Вернуться без сохранения?"))
                NavigationService?.GoBack();
            else if (!_cart.Any())
                NavigationService?.GoBack();
        }

        private void CbClient_SelectionChanged(object sender, SelectionChangedEventArgs e) { }
        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e) => Search();
        private void Search_Click(object sender, RoutedEventArgs e) => Search();

        private void NewClient_Click(object sender, RoutedEventArgs e)
        {
            var addClientWindow = new ОкноДобавленияРедактированияКлиентов(_context, null);
            addClientWindow.ShowDialog();
            LoadData();
        }

        private void DgTovary_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (dgTovary.SelectedItem is Товары selected)
                AddToCart(selected);
        }

        private void RemoveFromCart_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is CartItem item)
                RemoveFromCart(item);
        }

        private void ClearCart_Click(object sender, RoutedEventArgs e) => ClearCart();
    }
}

