using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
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
using Microsoft.Win32;

namespace ВетеринарнаяАптека
{
    public partial class СтраницаПросроченныхТоваров : Page
    {
        private ВетеринарнаяАптекаEntities _context;
        private List<ExpiredItem> _expiredItems;
        private string _currentFilter = "all";
        private bool _isPharmacistMode;

        public class ExpiredItem
        {
            public int Код_товара { get; set; }
            public string Наименование_товара { get; set; }
            public string Категория { get; set; }
            public string Производитель { get; set; }
            public string Серия_партии { get; set; }
            public DateTime Срок_годности { get; set; }
            public int Количество { get; set; }
            public decimal Закупочная_цена { get; set; }
            public decimal TotalSum => Количество * Закупочная_цена;
            public bool IsExpired => Срок_годности < DateTime.Now.Date;
            public bool IsExpiringSoon => Срок_годности >= DateTime.Now.Date && Срок_годности <= DateTime.Now.Date.AddDays(30);
            public string Status
            {
                get
                {
                    if (IsExpired) return "ПРОСРОЧЕН";
                    if (IsExpiringSoon) return $"Истекает через {(Срок_годности - DateTime.Now.Date).Days} дн.";
                    return "Годен";
                }
            }
        }

        public СтраницаПросроченныхТоваров(bool isPharmacistMode = false)
        {
            InitializeComponent();
            _context = new ВетеринарнаяАптекаEntities();

            _isPharmacistMode = isPharmacistMode;

            // В режиме фармацевта скрываем кнопку списания
            if (_isPharmacistMode)
            {
                btnWriteOff.Visibility = Visibility.Collapsed;
            }

            Loaded += ProshliTovaryPage_Loaded;
        }

        private void ProshliTovaryPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                DateTime expiryDate = DateTime.Now.Date.AddDays(90);

                var query = from sp in _context.Состав_поставки
                            join t in _context.Товары on sp.Код_товара equals t.Код_товара
                            join c in _context.Категории on t.Код_категории equals c.Код_категории
                            join m in _context.Производители on t.Код_производителя equals m.Код_производителя
                            where sp.Количество > 0 && sp.Срок_годности <= expiryDate
                            select new ExpiredItem
                            {
                                Код_товара = t.Код_товара,
                                Наименование_товара = t.Наименование,
                                Категория = c.Наименование_категории,
                                Производитель = m.Наименование_производителя,
                                Серия_партии = sp.Серия_партии,
                                Срок_годности = sp.Срок_годности,
                                Количество = sp.Количество,
                                Закупочная_цена = sp.Закупочная_цена
                            };

                _expiredItems = query.ToList();

                tbStatus.Text = $"Загружено {_expiredItems.Count} позиций";
                ApplyFilter();
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                DialogHelper.ShowError($"Ошибка загрузки данных: {ex.Message}");
                _expiredItems = new List<ExpiredItem>();
            }
        }

        private void ApplyFilter()
        {
            if (_expiredItems == null) return;

            IEnumerable<ExpiredItem> filtered = _expiredItems;

            switch (_currentFilter)
            {
                case "expired":
                    filtered = _expiredItems.Where(x => x.IsExpired);
                    break;
                case "expiring30":
                    filtered = _expiredItems.Where(x => !x.IsExpired && x.IsExpiringSoon);
                    break;
                case "expiring90":
                    filtered = _expiredItems.Where(x => !x.IsExpired &&
                        x.Срок_годности.Date >= DateTime.Now.Date &&
                        x.Срок_годности.Date <= DateTime.Now.Date.AddDays(90));
                    break;
                default:
                    filtered = _expiredItems;
                    break;
            }

            // Поиск по наименованию товара
            if (tbSearch != null && !string.IsNullOrEmpty(tbSearch.Text))
            {
                string searchText = tbSearch.Text.Trim().ToLower();
                filtered = filtered.Where(x => x.Наименование_товара.ToLower().Contains(searchText));
            }

            var result = filtered.OrderBy(x => x.Срок_годности).ToList();
            dgExpired.ItemsSource = result;

            tbStatus.Text = $"Отображается {result.Count} из {_expiredItems.Count} позиций";
            UpdateStatistics(filtered);
        }

        private void UpdateStatistics(IEnumerable<ExpiredItem> filtered = null)
        {
            if (tbExpiredCount == null) return;

            var source = filtered ?? _expiredItems;
            if (source == null) return;

            var expired = source.Where(x => x.IsExpired).ToList();
            var expiring30 = source.Where(x => !x.IsExpired && x.IsExpiringSoon).ToList();

            tbExpiredCount.Text = expired.Sum(x => x.Количество).ToString();
            tbExpiredSum.Text = expired.Sum(x => x.TotalSum).ToString("N2") + " ₽";
            tbExpiringCount.Text = expiring30.Sum(x => x.Количество).ToString();
        }

        private void CbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbFilter == null || cbFilter.SelectedItem == null) return;

            if (cbFilter.SelectedItem is ComboBoxItem item)
            {
                switch (item.Content.ToString())
                {
                    case "Просроченные (срок истек)":
                        _currentFilter = "expired";
                        break;
                    case "Истекает в течение 30 дней":
                        _currentFilter = "expiring30";
                        break;
                    case "Истекает в течение 90 дней":
                        _currentFilter = "expiring90";
                        break;
                    default:
                        _currentFilter = "all";
                        break;
                }
                ApplyFilter();
            }
        }

        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (tbSearch != null && dgExpired != null)
                ApplyFilter();
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            if (tbSearch != null && dgExpired != null)
                ApplyFilter();
        }

        private void PrintReport_Click(object sender, RoutedEventArgs e)
        {
            var items = dgExpired.ItemsSource as List<ExpiredItem>;
            if (items == null || !items.Any())
            {
                DialogHelper.ShowError("Нет данных для печати");
                return;
            }

            try
            {
                var reportWindow = new ОкноПечатиОтчетаПоПросрочке(items, _currentFilter);
                reportWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                DialogHelper.ShowError($"Ошибка открытия отчета: {ex.Message}");
            }
        }

        private void WriteOff_Click(object sender, RoutedEventArgs e)
        {
            if (_isPharmacistMode)
            {
                DialogHelper.ShowError("Списание товаров недоступно в режиме фармацевта");
                return;
            }

            if (_expiredItems == null) return;

            var expiredOnly = _expiredItems.Where(x => x.IsExpired).ToList();
            if (!expiredOnly.Any())
            {
                DialogHelper.ShowInfo("Нет просроченных товаров для списания");
                return;
            }

            var totalCount = expiredOnly.Sum(x => x.Количество);
            var totalSum = expiredOnly.Sum(x => x.TotalSum);

            if (DialogHelper.ShowConfirm($"Будет списано {totalCount} единиц товаров на сумму {totalSum:N2} ₽. Продолжить?"))
            {
                try
                {
                    foreach (var item in expiredOnly)
                    {
                        var postavkaItem = _context.Состав_поставки
                            .FirstOrDefault(x => x.Код_товара == item.Код_товара &&
                                                x.Серия_партии == item.Серия_партии);
                        if (postavkaItem != null)
                        {
                            postavkaItem.Количество = 0;
                        }
                    }
                    _context.SaveChanges();
                    DialogHelper.ShowInfo("Просроченные товары списаны");
                    LoadData();
                }
                catch (Exception ex)
                {
                    DialogHelper.ShowError($"Ошибка при списании: {ex.Message}");
                }
            }
        }

        private void Export_Click(object sender, RoutedEventArgs e)
        {
            var items = dgExpired.ItemsSource as List<ExpiredItem>;
            if (items == null || !items.Any())
            {
                DialogHelper.ShowError("Нет данных для экспорта");
                return;
            }

            var saveDialog = new SaveFileDialog
            {
                Filter = "CSV файлы (*.csv)|*.csv|Excel файлы (*.xlsx)|*.xlsx",
                DefaultExt = ".csv",
                FileName = $"Просроченные_товары_{DateTime.Now:yyyyMMdd_HHmmss}"
            };

            if (saveDialog.ShowDialog() == true)
            {
                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("Код товара;Наименование;Категория;Производитель;Серия;Срок годности;Количество;Закупочная цена;Сумма;Статус");

                    foreach (var item in items)
                    {
                        sb.AppendLine($"{item.Код_товара};{item.Наименование_товара};{item.Категория};{item.Производитель};{item.Серия_партии};{item.Срок_годности:dd.MM.yyyy};{item.Количество};{item.Закупочная_цена:N2};{item.TotalSum:N2};{item.Status}");
                    }

                    System.IO.File.WriteAllText(saveDialog.FileName, sb.ToString(), Encoding.UTF8);
                    DialogHelper.ShowInfo($"Экспорт завершён: {saveDialog.FileName}");
                }
                catch (Exception ex)
                {
                    DialogHelper.ShowError($"Ошибка экспорта: {ex.Message}");
                }
            }
        }
    }
}
