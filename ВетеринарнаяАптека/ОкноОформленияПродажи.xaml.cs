using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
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
    /// Логика взаимодействия для ОкноОформленияПродажи.xaml
    /// </summary>
    public partial class ОкноОформленияПродажи : Window
    {
        private ВетеринарнаяАптекаEntities _context;
        private ObservableCollection<SaleItem> _saleItems;
        private Продажи _currentSale;

        public class SaleItem
        {
            public Товары Товар { get; set; }
            public int Количество { get; set; }
            public decimal Цена_продажи { get; set; }
            public decimal Sum => Количество * Цена_продажи;
        }
        public ОкноОформленияПродажи(ВетеринарнаяАптекаEntities context, Продажи sale = null)
        {
            InitializeComponent();

            _context = context;
            _saleItems = new ObservableCollection<SaleItem>();
            dgSaleItems.ItemsSource = _saleItems;
            _currentSale = sale ?? new Продажи();

            LoadClients();
            tbEmployee.Text = $"{ТекущийПользователь.Фамилия} {ТекущийПользователь.Имя}";
            UpdateTotal();
        }

        private void LoadClients()
        {
            var clients = _context.Клиенты.ToList();
            cbClient.ItemsSource = clients;
            cbClient.SelectedValuePath = "Код_клиента";
            cbClient.DisplayMemberPath = "FullName";

            // Создаем свойство FullName в частичном классе Клиенты
        }

        private void AddTovar_Click(object sender, RoutedEventArgs e)
        {
            var selectTovarWindow = new ОкноВыбораТовара(_context);
            if (selectTovarWindow.ShowDialog() == true)
            {
                var selectedTovar = selectTovarWindow.SelectedTovar;
                var existing = _saleItems.FirstOrDefault(x => x.Товар.Код_товара == selectedTovar.Код_товара);

                if (existing != null)
                {
                    existing.Количество++;
                }
                else
                {
                    // Получаем розничную цену из первой годной партии (закупочная + наценка)
                    var ostatok = _context.Состав_поставки
                        .Where(x => x.Код_товара == selectedTovar.Код_товара && x.Срок_годности > DateTime.Now)
                        .OrderBy(x => x.Срок_годности)
                        .FirstOrDefault();

                    decimal retailPrice = ostatok?.Закупочная_цена * 1.3m ?? 100;

                    _saleItems.Add(new SaleItem
                    {
                        Товар = selectedTovar,
                        Количество = 1,
                        Цена_продажи = retailPrice
                    });
                }
                dgSaleItems.Items.Refresh();
                UpdateTotal();
            }
        }

        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.Tag as SaleItem;
            if (item != null)
            {
                _saleItems.Remove(item);
                UpdateTotal();
            }
        }

        private void UpdateTotal()
        {
            decimal total = _saleItems.Sum(x => x.Sum);
            tbTotal.Text = total.ToString("N2") + " ₽";
        }

        private void NewClient_Click(object sender, RoutedEventArgs e)
        {
            var addClientWindow = new ОкноДобавленияРедактированияКлиентов(_context, null);
            addClientWindow.ShowDialog();
            LoadClients();
        }

        private int GetProductStock(int productId)
        {
            return _context.Состав_поставки
                .Where(sp => sp.Код_товара == productId
                             && sp.Количество > 0
                             && sp.Срок_годности > DateTime.Now.Date)
                .Sum(sp => (int?)sp.Количество) ?? 0;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // 1. Проверка выбора клиента
            if (cbClient.SelectedItem == null)
            {
                DialogHelper.ShowError("Выберите клиента");
                return;
            }

            // 2. Проверка наличия товаров в чеке
            if (_saleItems.Count == 0)
            {
                DialogHelper.ShowError("Добавьте товары в продажу");
                return;
            }

            // 3. Проверка остатков (каждой позиции)
            foreach (var item in _saleItems)
            {
                int stock = GetProductStock(item.Товар.Код_товара);
                MessageBox.Show($"{stock}");
                if (stock < item.Количество)
                {
                    DialogHelper.ShowError($"Недостаточное количество товара '{item.Товар.Наименование}' на складе. Доступно: {stock} шт.");
                    return;
                }
            }

            try
            {
                // 4. Создание продажи
                var sale = new Продажи
                {
                    Код_клиента = (int)cbClient.SelectedValue,
                    Код_сотрудника = ТекущийПользователь.Код_сотрудника,
                    Дата_продажи = DateTime.Now,
                    Итоговая_сумма = _saleItems.Sum(x => x.Sum)
                };
                _context.Продажи.Add(sale);
                _context.SaveChanges();   // чтобы получить sale.Код_продажи

                // 5. Добавление строк в Состав_продажи и списание остатков
                foreach (var item in _saleItems)
                {
                    // Запись в Состав_продажи
                    var saleItem = new Состав_продажи
                    {
                        Код_продажи = sale.Код_продажи,
                        Код_товара = item.Товар.Код_товара,
                        Количество = item.Количество,
                        Цена_продажи = item.Цена_продажи
                    };
                    _context.Состав_продажи.Add(saleItem);

                    // Списание остатков (упрощённо – списываем из первой попавшейся партии)
                    // В реальном проекте нужно реализовать FIFO списание по партиям
                    var postavkaItem = _context.Состав_поставки
                        .FirstOrDefault(x => x.Код_товара == item.Товар.Код_товара
                                             && x.Количество > 0
                                             && x.Срок_годности > DateTime.Now.Date);
                    if (postavkaItem != null)
                    {
                        postavkaItem.Количество -= item.Количество;
                    }
                }

                _context.SaveChanges();
                DialogHelper.ShowInfo($"Продажа №{sale.Код_продажи} оформлена");

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                DialogHelper.ShowError($"Ошибка при сохранении: {ex.Message}");
            }
        }

        private void Print_Click(object sender, RoutedEventArgs e)
        {
            if (_saleItems.Count == 0)
            {
                DialogHelper.ShowError("Нет товаров для печати");
                return;
            }

            var receiptWindow = new ОкноПечатиЧека(
                clientName: (cbClient.SelectedItem as Клиенты)?.FullName ?? "Гость",
                employeeName: tbEmployee.Text,
                items: _saleItems.ToList(),
                total: _saleItems.Sum(x => x.Sum)
            );
            receiptWindow.ShowDialog();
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

            var receiptWindow = new ОкноПечатиЧека(
                clientName: sale?.Клиенты?.FullName ?? "Гость",
                employeeName: $"{sale?.Сотрудники?.Фамилия} {sale?.Сотрудники?.Имя}",
                items: items.Select(x => new SaleItem
                {
                    Товар = x.Товары,
                    Количество = x.Количество,
                    Цена_продажи = x.Цена_продажи
                }).ToList(),
                total: sale?.Итоговая_сумма ?? 0
            );
            receiptWindow.ShowDialog();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
