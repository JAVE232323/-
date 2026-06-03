using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net.NetworkInformation;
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
    /// <summary>
    /// Логика взаимодействия для СтраницаОстатковТоваров.xaml
    /// </summary>
    public partial class СтраницаОстатковТоваров : Page
    {
        private ВетеринарнаяАптекаEntities _context;
        private List<OstatokItem> _ostatki;
        private bool _isPharmacistMode;

        public class OstatokItem
        {
            public int Код_товара { get; set; }
            public string Наименование_товара { get; set; }
            public string Категория { get; set; }
            public string Производитель { get; set; }
            public int TotalOstatok { get; set; }
            public string TotalOstatok_Формат => TotalOstatok.ToString();
        }

        public class OstatokDetail
        {
            public string Серия_партии { get; set; }
            public DateTime Срок_годности { get; set; }
            public int Количество { get; set; }
            public decimal Закупочная_цена { get; set; }
            public decimal RetailPrice { get; set; }
            public string Status { get; set; }
            public string Срок_годности_Формат => Срок_годности.ToString("dd.MM.yyyy");
            public string Закупочная_цена_Формат => Закупочная_цена.ToString("N2") + " ₽";
            public string RetailPrice_Формат => RetailPrice.ToString("N2") + " ₽";

            public bool IsExpired => Срок_годности.Date < DateTime.Now.Date;
            public bool IsExpiringSoon => Срок_годности.Date >= DateTime.Now.Date &&
                                          Срок_годности.Date <= DateTime.Now.Date.AddDays(30);
        }

        public СтраницаОстатковТоваров(bool isPharmacistMode = false)
        {
            InitializeComponent();
            _context = new ВетеринарнаяАптекаEntities();
            _isPharmacistMode = isPharmacistMode;

            Loaded += OstatkiPage_Loaded;
        }

        private void OstatkiPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCategories();
            LoadData();
        }

        private void LoadCategories()
        {
            try
            {
                var categories = _context.Категории
                    .OrderBy(c => c.Наименование_категории)
                    .ToList();
                categories.Insert(0, new Категории { Код_категории = 0, Наименование_категории = "-- Все категории --" });
                cbCategory.ItemsSource = categories;
                cbCategory.SelectedValue = 0;
            }
            catch (Exception ex)
            {
                DialogHelper.ShowError($"Ошибка загрузки категорий: {ex.Message}");
            }
        }

        private void LoadData()
        {
            try
            {
                var query = from sp in _context.Состав_поставки
                            join t in _context.Товары on sp.Код_товара equals t.Код_товара
                            join c in _context.Категории on t.Код_категории equals c.Код_категории
                            join m in _context.Производители on t.Код_производителя equals m.Код_производителя
                            where sp.Количество > 0
                            select new
                            {
                                t.Код_товара,
                                t.Наименование,
                                c.Код_категории,
                                c.Наименование_категории,
                                m.Наименование_производителя,
                                sp.Количество
                            };

                var grouped = query
                    .GroupBy(x => new { x.Код_товара, x.Наименование, x.Код_категории, x.Наименование_категории, x.Наименование_производителя })
                    .Select(g => new OstatokItem
                    {
                        Код_товара = g.Key.Код_товара,
                        Наименование_товара = g.Key.Наименование,
                        Категория = g.Key.Наименование_категории,
                        Производитель = g.Key.Наименование_производителя,
                        TotalOstatok = g.Sum(x => x.Количество)
                    })
                    .OrderBy(x => x.Наименование_товара)
                    .ToList();

                _ostatki = grouped;
                ApplyFilter();

                tbStatus.Text = $"Загружено {_ostatki.Count} товаров";
            }
            catch (Exception ex)
            {
                DialogHelper.ShowError($"Ошибка загрузки данных: {ex.Message}");
                _ostatki = new List<OstatokItem>();
            }
        }

        private void ApplyFilter()
        {
            if (_ostatki == null) return;

            var filtered = _ostatki.AsEnumerable();

            // Фильтр по категории
            if (cbCategory.SelectedValue != null)
            {
                int categoryId = Convert.ToInt32(cbCategory.SelectedValue);
                if (categoryId > 0)
                {
                    filtered = filtered.Where(x =>
                    {
                        var cat = _context.Категории.FirstOrDefault(c => c.Наименование_категории == x.Категория);
                        return cat != null && cat.Код_категории == categoryId;
                    });
                }
            }

            // Поиск по наименованию товара
            if (tbSearch != null && !string.IsNullOrEmpty(tbSearch.Text))
            {
                string searchText = tbSearch.Text.Trim().ToLower();
                filtered = filtered.Where(x => x.Наименование_товара.ToLower().Contains(searchText));
            }

            var result = filtered.OrderBy(x => x.Наименование_товара).ToList();
            dgOstatki.ItemsSource = result;

            if (tbStatus != null)
                tbStatus.Text = $"Отображается {result.Count} из {_ostatki.Count} товаров";
        }

        private void LoadDetails(int tovarId)
        {
            try
            {
                DateTime today = DateTime.Now.Date;
                DateTime expiry30Days = today.AddDays(30);

                var details = _context.Состав_поставки
                    .Where(x => x.Код_товара == tovarId && x.Количество > 0)
                    .Select(x => new OstatokDetail
                    {
                        Серия_партии = x.Серия_партии ?? "—",
                        Срок_годности = x.Срок_годности,
                        Количество = x.Количество,
                        Закупочная_цена = x.Закупочная_цена,
                        RetailPrice = x.Закупочная_цена * 1.3m,
                        Status = x.Срок_годности < today ? "ПРОСРОЧЕН" :
                                 x.Срок_годности <= expiry30Days ? "Истекает скоро" : "Годен"
                    })
                    .OrderBy(x => x.Срок_годности)
                    .ToList();

                dgOstatkiDetails.ItemsSource = details;

                // Обновляем статус в строке с информацией
                var expiredCount = details.Count(x => x.IsExpired);
                var expiringCount = details.Count(x => !x.IsExpired && x.IsExpiringSoon);

                if (expiredCount > 0 || expiringCount > 0)
                {
                    var warnings = new List<string>();
                    if (expiredCount > 0) warnings.Add($"{expiredCount} просроченных");
                    if (expiringCount > 0) warnings.Add($"{expiringCount} истекающих");
                    tbStatus.Text = $"Внимание: {string.Join(", ", warnings)} партий!";
                }
            }
            catch (Exception ex)
            {
                DialogHelper.ShowError($"Ошибка загрузки деталей: {ex.Message}");
            }
        }

        private void CbCategory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbCategory != null && dgOstatki != null)
                ApplyFilter();
        }

        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (tbSearch != null && dgOstatki != null)
                ApplyFilter();
        }

        private void Search_Click(object sender, RoutedEventArgs e) => ApplyFilter();

        private void DgOstatki_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgOstatki.SelectedItem is OstatokItem selected)
            {
                LoadDetails(selected.Код_товара);
            }
            else
            {
                dgOstatkiDetails.ItemsSource = null;
            }
        }

        private void PrintReport_Click(object sender, RoutedEventArgs e)
        {
            //var items = dgOstatki.ItemsSource as List<OstatokItem>;
            //if (items == null || !items.Any())
            //{
            //    DialogHelper.ShowError("Нет данных для печати");
            //    return;
            //}

            //try
            //{
            //    var reportWindow = new OstatkiReportWindow(items);
            //    reportWindow.ShowDialog();
            //}
            //catch (Exception ex)
            //{
            //    DialogHelper.ShowError($"Ошибка открытия отчета: {ex.Message}");
            //}
        }

        private void Export_Click(object sender, RoutedEventArgs e)
        {
            var items = dgOstatki.ItemsSource as List<OstatokItem>;
            if (items == null || !items.Any())
            {
                DialogHelper.ShowError("Нет данных для экспорта");
                return;
            }

            var saveDialog = new SaveFileDialog
            {
                Filter = "CSV файлы (*.csv)|*.csv",
                DefaultExt = ".csv",
                FileName = $"Остатки_товаров_{DateTime.Now:yyyyMMdd_HHmmss}"
            };

            if (saveDialog.ShowDialog() == true)
            {
                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("Код товара;Наименование;Категория;Производитель;Общий остаток");

                    foreach (var item in items)
                    {
                        sb.AppendLine($"{item.Код_товара};{item.Наименование_товара};{item.Категория};{item.Производитель};{item.TotalOstatok}");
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
