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
    /// Логика взаимодействия для СтраницаПоставок.xaml
    /// </summary>
    public partial class СтраницаПоставок : Page
    {
        private ВетеринарнаяАптекаEntities _context;

        // Класс для отображения поставки с суммой
        public class PostavkaDisplay
        {
            public int Код_поставки { get; set; }
            public DateTime Дата_поставки { get; set; }
            public string Поставщик { get; set; }
            public string Сотрудник { get; set; }
            public decimal TotalSum { get; set; }  
        }

        // Класс для отображения товара в поставке с суммой
        public class PostavkaItemDisplay
        {
            public string Наименование { get; set; }
            public int Количество { get; set; }
            public decimal Закупочная_цена { get; set; }
            public string Серия_партии { get; set; }
            public DateTime Срок_годности { get; set; }
            public decimal Сумма { get; set; } 
        }

        public СтраницаПоставок()
        {
            InitializeComponent();
            _context = new ВетеринарнаяАптекаEntities();
            LoadData();
        }

        private void LoadData()
        {
            var postavki = _context.Поставки
                .Include(x => x.Поставщики)
                .Include(x => x.Сотрудники)
                .OrderByDescending(x => x.Дата_поставки)
                .ToList();

            // Преобразуем в отображаемые объекты с вычисленной суммой
            var displayList = postavki.Select(x => new PostavkaDisplay
            {
                Код_поставки = x.Код_поставки,
                Дата_поставки = x.Дата_поставки,
                Поставщик = x.Поставщики?.Наименование ?? "",
                Сотрудник = x.Сотрудники != null
                    ? $"{x.Сотрудники.Фамилия} {x.Сотрудники.Имя}"
                    : "",
                TotalSum = _context.Состав_поставки
                    .Where(sp => sp.Код_поставки == x.Код_поставки)
                    .Sum(sp => (decimal?)sp.Количество * sp.Закупочная_цена) ?? 0
            }).ToList();

            dgPostavki.ItemsSource = displayList;
        }

        private void LoadItems(int postavkaId)
        {
            var items = _context.Состав_поставки
                 .Include(x => x.Товары)
                 .Where(x => x.Код_поставки == postavkaId)
                 .ToList();

            var displayItems = items.Select(x => new PostavkaItemDisplay
            {
                Наименование = x.Товары?.Наименование ?? "",
                Количество = x.Количество,
                Закупочная_цена = x.Закупочная_цена,
                Серия_партии = x.Серия_партии,
                Срок_годности = x.Срок_годности,
                Сумма = x.Количество * x.Закупочная_цена
            }).ToList();

            dgPostavkaItems.ItemsSource = displayItems;
        }

        private void Filter_Click(object sender, RoutedEventArgs e)
        {
            var start = dpStart.SelectedDate;
            var end = dpEnd.SelectedDate;

            var query = _context.Поставки
                .Include(x => x.Поставщики)
                .Include(x => x.Сотрудники)
                .AsQueryable();

            // Вычисляем даты заранее
            if (start.HasValue)
            {
                DateTime startDate = start.Value;
                query = query.Where(x => x.Дата_поставки >= startDate);
            }

            if (end.HasValue)
            {
                DateTime endDate = end.Value.AddDays(1);
                query = query.Where(x => x.Дата_поставки <= endDate);
            }

            var filteredList = query
                .OrderByDescending(x => x.Дата_поставки)
                .ToList()
                .Select(x => new PostavkaDisplay
                {
                    Код_поставки = x.Код_поставки,
                    Дата_поставки = x.Дата_поставки,
                    Поставщик = x.Поставщики?.Наименование ?? "",
                    Сотрудник = x.Сотрудники != null
                        ? $"{x.Сотрудники.Фамилия} {x.Сотрудники.Имя}"
                        : "",
                    TotalSum = _context.Состав_поставки
                        .Where(sp => sp.Код_поставки == x.Код_поставки)
                        .Sum(sp => (decimal?)sp.Количество * sp.Закупочная_цена) ?? 0
                })
                .ToList();

            dgPostavki.ItemsSource = filteredList;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var win = new ОкноДобавленияПоставок(_context);
            bool? result = win.ShowDialog();
            if (result == true)
            {
                LoadData();
                dgPostavkaItems.ItemsSource = null;
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            dpStart.SelectedDate = null;
            dpEnd.SelectedDate = null;
            LoadData();
            dgPostavkaItems.ItemsSource = null;
        }

        private void DgPostavki_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgPostavki.SelectedItem is PostavkaDisplay selected)
            {
                LoadItems(selected.Код_поставки);
            }
        }
    }
}
