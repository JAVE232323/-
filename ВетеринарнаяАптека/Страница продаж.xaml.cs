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
    /// Логика взаимодействия для Страница_продаж.xaml
    /// </summary>
    public partial class Страница_продаж : Page
    {
        private ВетеринарнаяАптекаEntities _context;
        private bool _isPharmacistMode;

        public class SaleItemDisplay
        {
            public int Код_продажи { get; set; }
            public DateTime Дата_продажи { get; set; }
            public string Сотрудник { get; set; }
            public string Клиент { get; set; }
            public decimal Итоговая_сумма { get; set; }
        }

        public Страница_продаж(bool isPharmacistMode = false)
        {
            InitializeComponent();
            _context = new ВетеринарнаяАптекаEntities();

            _isPharmacistMode = isPharmacistMode;

            // В режиме фармацевта скрываем колонку удаления
            if (_isPharmacistMode)
            {
                var deleteColumn = dgSales.Columns.FirstOrDefault(c => c.Header.ToString() == "Действия");
                if (deleteColumn != null)
                    deleteColumn.Visibility = Visibility.Collapsed;
            }

            LoadFilters();
            LoadData();
        }

        private void LoadFilters()
        {
            // Загрузка сотрудников
            var employees = _context.Сотрудники.ToList();
            var employeesList = employees.Select(e => new
            {
                e.Код_сотрудника,
                FullName = $"{e.Фамилия} {e.Имя} {(string.IsNullOrEmpty(e.Отчество) ? "" : e.Отчество)}"
            }).ToList();

            employeesList.Insert(0, new { Код_сотрудника = 0, FullName = "-- Все --" });
            cbEmployee.ItemsSource = employeesList;
            cbEmployee.SelectedValue = 0;

            // Загрузка клиентов
            var clients = _context.Клиенты.ToList();
            var clientsList = clients.Select(c => new
            {
                c.Код_клиента,
                FullName = $"{c.Фамилия} {c.Имя} {(string.IsNullOrEmpty(c.Отчество) ? "" : c.Отчество)}"
            }).ToList();

            clientsList.Insert(0, new { Код_клиента = 0, FullName = "-- Все --" });
            cbClient.ItemsSource = clientsList;
            cbClient.SelectedValue = 0;

            // Установка периода по умолчанию (текущий месяц)
            dpStart.SelectedDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dpEnd.SelectedDate = DateTime.Now;
        }

        private void LoadData()
        {
            var query = _context.Продажи
                .Include(x => x.Сотрудники)
                .Include(x => x.Клиенты)
                .AsQueryable();

            // Фильтр по дате - вычисляем значения заранее
            if (dpStart.SelectedDate.HasValue)
            {
                DateTime startDate = dpStart.SelectedDate.Value;
                query = query.Where(x => x.Дата_продажи >= startDate);
            }

            if (dpEnd.SelectedDate.HasValue)
            {
                // Вычисляем конечную дату ДО того, как передать её в запрос
                DateTime endDate = dpEnd.SelectedDate.Value.AddDays(1);
                query = query.Where(x => x.Дата_продажи <= endDate);
            }

            // Фильтр по сотруднику
            if (cbEmployee.SelectedValue != null && (int)cbEmployee.SelectedValue > 0)
                query = query.Where(x => x.Код_сотрудника == (int)cbEmployee.SelectedValue);

            // Фильтр по клиенту
            if (cbClient.SelectedValue != null && (int)cbClient.SelectedValue > 0)
                query = query.Where(x => x.Код_клиента == (int)cbClient.SelectedValue);

            // Получаем данные из БД
            var salesData = query
                .OrderByDescending(x => x.Дата_продажи)
                .Select(x => new
                {
                    x.Код_продажи,
                    x.Дата_продажи,
                    СотрудникФамилия = x.Сотрудники != null ? x.Сотрудники.Фамилия : "",
                    СотрудникИмя = x.Сотрудники != null ? x.Сотрудники.Имя : "",
                    КлиентФамилия = x.Клиенты != null ? x.Клиенты.Фамилия : "",
                    КлиентИмя = x.Клиенты != null ? x.Клиенты.Имя : "",
                    x.Итоговая_сумма
                })
                .ToList();

            var sales = salesData.Select(x => new SaleItemDisplay
            {
                Код_продажи = x.Код_продажи,
                Дата_продажи = x.Дата_продажи,
                Сотрудник = string.IsNullOrEmpty(x.СотрудникФамилия)
                    ? ""
                    : $"{x.СотрудникФамилия} {x.СотрудникИмя}",
                Клиент = string.IsNullOrEmpty(x.КлиентФамилия)
                    ? "Аноним"
                    : $"{x.КлиентФамилия} {x.КлиентИмя}",
                Итоговая_сумма = x.Итоговая_сумма ?? 0
            }).ToList();

            dgSales.ItemsSource = sales;
            UpdateStatistics(sales);
        }

        private void UpdateStatistics(List<SaleItemDisplay> sales)
        {
            decimal totalSum = sales.Sum(x => x.Итоговая_сумма);
            int totalCount = sales.Count;
            decimal averageCheck = totalCount > 0 ? totalSum / totalCount : 0;

            tbTotalSum.Text = totalSum.ToString("N2") + " ₽";
            tbTotalCount.Text = totalCount.ToString();
            tbAverageCheck.Text = averageCheck.ToString("N2") + " ₽";
        }

        private void LoadSaleItems(int saleId)
        {
            var items = _context.Состав_продажи
                .Include(x => x.Товары)
                .Where(x => x.Код_продажи == saleId)
                .Select(x => new
                {
                    x.Товары.Наименование,
                    x.Количество,
                    x.Цена_продажи,
                    Sum = x.Количество * x.Цена_продажи
                })
                .ToList();

            dgSaleItems.ItemsSource = items;
        }

        private void Filter_Changed(object sender, EventArgs e) => LoadData();

        private void Search_Click(object sender, RoutedEventArgs e) => LoadData();

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            dpStart.SelectedDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dpEnd.SelectedDate = DateTime.Now;
            cbEmployee.SelectedValue = 0;
            cbClient.SelectedValue = 0;
            LoadData();
        }

        private void DgSales_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgSales.SelectedItem is SaleItemDisplay selected)
            {
                LoadSaleItems(selected.Код_продажи);
            }
        }

        private void DeleteSale_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var sale = button?.Tag as SaleItemDisplay;

            if (sale == null) return;

            // Проверка прав (только администратор может удалять продажи)
            if (!ТекущийПользователь.IsAdmin)
            {
                DialogHelper.ShowError("Только администратор может удалять продажи");
                return;
            }

            if (DialogHelper.ShowConfirm($"Удалить продажу №{sale.Код_продажи} на сумму {sale.Итоговая_сумма:N2} ₽?\nВнимание! Возврат товаров на склад не производится автоматически."))
            {
                try
                {
                    // Удаляем состав продажи
                    var saleItems = _context.Состав_продажи.Where(x => x.Код_продажи == sale.Код_продажи);
                    _context.Состав_продажи.RemoveRange(saleItems);

                    // Удаляем саму продажу
                    var saleEntity = _context.Продажи.Find(sale.Код_продажи);
                    if (saleEntity != null)
                        _context.Продажи.Remove(saleEntity);

                    _context.SaveChanges();
                    DialogHelper.ShowInfo($"Продажа №{sale.Код_продажи} удалена");
                    LoadData();

                    // Очищаем детали
                    dgSaleItems.ItemsSource = null;
                }
                catch (Exception ex)
                {
                    DialogHelper.ShowError($"Ошибка удаления: {ex.Message}");
                }
            }
        }

        private void ReprintReceipt_Click(object sender, RoutedEventArgs e)
        {
            if (dgSales.SelectedItem is SaleItemDisplay selected)
            {
                var sale = _context.Продажи
                    .Include(x => x.Клиенты)
                    .Include(x => x.Сотрудники)
                    .FirstOrDefault(x => x.Код_продажи == selected.Код_продажи);

                var items = _context.Состав_продажи
                    .Include(x => x.Товары)
                    .Where(x => x.Код_продажи == selected.Код_продажи)
                    .ToList();

                var receiptItems = items.Select(x => new ОкноОформленияПродажи.SaleItem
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
            else
            {
                DialogHelper.ShowError("Выберите продажу для печати чека");
            }
        }

        private void PrintReport_Click(object sender, RoutedEventArgs e)
        {
            var sales = dgSales.ItemsSource as List<SaleItemDisplay>;
            if (sales == null || !sales.Any())
            {
                DialogHelper.ShowError("Нет данных для формирования отчёта");
                return;
            }

            var reportWindow = new ОкноОтчетаПоПродажам(sales,
                dpStart.SelectedDate?.ToString("dd.MM.yyyy") ?? "все",
                dpEnd.SelectedDate?.ToString("dd.MM.yyyy") ?? "все");
            reportWindow.ShowDialog();
        }
    }
}
