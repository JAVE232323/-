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
    /// Логика взаимодействия для СтраницаОтчетов.xaml
    /// </summary>
    public partial class СтраницаОтчетов : Page
    {
        private ВетеринарнаяАптекаEntities _context;

        public СтраницаОтчетов()
        {
            InitializeComponent();
            _context = new ВетеринарнаяАптекаEntities();
        }

        private void SalesReport_Click(object sender, RoutedEventArgs e)
        {
            var periodWindow = new ОкноВыбораПериода();
            if (periodWindow.ShowDialog() == true)
            {
                var startDate = periodWindow.StartDate;
                var endDate = periodWindow.EndDate.AddDays(1);

                var sales = _context.Продажи
                    .Include(x => x.Сотрудники)
                    .Include(x => x.Клиенты)
                    .Where(x => x.Дата_продажи >= startDate && x.Дата_продажи <= endDate)
                    .Select(x => new
                    {
                        x.Код_продажи,
                        x.Дата_продажи,
                        Сотрудник = x.Сотрудники != null ? x.Сотрудники.Фамилия + " " + x.Сотрудники.Имя : "—",
                        Клиент = x.Клиенты != null ? x.Клиенты.Фамилия + " " + x.Клиенты.Имя : "—",
                        x.Итоговая_сумма
                    })
                    .ToList();

                var reportWindow = new ОкноСтандартныхОтчетов(
                    title: $"Отчёт по продажам за {startDate:dd.MM.yyyy} - {periodWindow.EndDate:dd.MM.yyyy}",
                    headers: new[] { "№ чека", "Дата", "Сотрудник", "Клиент", "Сумма" },
                    data: sales.Select(x => new[] {
                x.Код_продажи.ToString(),
                x.Дата_продажи.ToString("dd.MM.yyyy HH:mm"),
                x.Сотрудник,
                x.Клиент,
                x.Итоговая_сумма?.ToString("N2") + " ₽"
                    }).ToList(),
                    totalSum: sales.Sum(x => x.Итоговая_сумма ?? 0)
                );
                reportWindow.ShowDialog();
            }
        }

        private void PostavkiReport_Click(object sender, RoutedEventArgs e)
        {
            var periodWindow = new ОкноВыбораПериода();
            if (periodWindow.ShowDialog() == true)
            {
                var startDate = periodWindow.StartDate;
                var endDate = periodWindow.EndDate.AddDays(1);

                var postavki = _context.Поставки
                    .Include(x => x.Поставщики)
                    .Include(x => x.Сотрудники)
                    .Where(x => x.Дата_поставки >= startDate && x.Дата_поставки <= endDate)
                    .Select(x => new
                    {
                        x.Код_поставки,
                        x.Дата_поставки,
                        Поставщик = x.Поставщики != null ? x.Поставщики.Наименование : "—",
                        Сотрудник = x.Сотрудники != null ? x.Сотрудники.Фамилия + " " + x.Сотрудники.Имя : "—",
                        Сумма = _context.Состав_поставки
                            .Where(sp => sp.Код_поставки == x.Код_поставки)
                            .Sum(sp => (decimal?)sp.Количество * sp.Закупочная_цена) ?? 0
                    })
                    .ToList();

                var reportWindow = new ОкноСтандартныхОтчетов(
                    title: $"Отчёт по поставкам за {startDate:dd.MM.yyyy} - {periodWindow.EndDate:dd.MM.yyyy}",
                    headers: new[] { "№ поставки", "Дата", "Поставщик", "Сотрудник", "Сумма" },
                    data: postavki.Select(x => new[] {
                        x.Код_поставки.ToString(),
                        x.Дата_поставки.ToString("dd.MM.yyyy"),
                        x.Поставщик,
                        x.Сотрудник,
                        x.Сумма.ToString("N2") + " ₽"
                    }).ToList(),
                    totalSum: postavki.Sum(x => x.Сумма)
                );
                reportWindow.ShowDialog();
            }
        }

        private void OstatkiReport_Click(object sender, RoutedEventArgs e)
        {
            var ostatki = _context.Состав_поставки
                .Include(x => x.Товары)
                .Include(x => x.Товары.Категории)
                .Include(x => x.Товары.Производители)
                .Where(x => x.Количество > 0)
                .ToList();

            var data = ostatki.Select(x => new[]
            {
                x.Код_товара.ToString(),
                x.Товары?.Наименование ?? "—",
                x.Товары?.Категории?.Наименование_категории ?? "—",
                x.Товары?.Производители?.Наименование_производителя ?? "—",
                x.Серия_партии ?? "—",
                x.Срок_годности.ToString("dd.MM.yyyy"),
                x.Количество.ToString(),
                (x.Количество * x.Закупочная_цена).ToString("N2") + " ₽"
            }).ToList();

            var reportWindow = new ОкноСтандартныхОтчетов(
                title: "Отчёт по остаткам товаров",
                headers: new[] { "Код", "Товар", "Категория", "Производитель", "Серия", "Срок годности", "Кол-во", "Сумма" },
                data: data,
                totalSum: null
            );
            reportWindow.ShowDialog();
        }

        private void ExpiredReport_Click(object sender, RoutedEventArgs e)
        {
            var expiryDate = DateTime.Now.Date.AddDays(30);
            var today = DateTime.Now.Date;

            var expired = _context.Состав_поставки
                .Include(x => x.Товары)
                .Include(x => x.Товары.Категории)
                .Include(x => x.Товары.Производители)
                .Where(x => x.Количество > 0 && x.Срок_годности <= expiryDate)
                .ToList();

            var data = expired.Select(x => new[]
            {
                x.Код_товара.ToString(),
                x.Товары?.Наименование ?? "—",
                x.Товары?.Категории?.Наименование_категории ?? "—",
                x.Товары?.Производители?.Наименование_производителя ?? "—",
                x.Серия_партии ?? "—",
                x.Срок_годности.ToString("dd.MM.yyyy"),
                x.Количество.ToString(),
                (x.Количество * x.Закупочная_цена).ToString("N2") + " ₽",
                x.Срок_годности < today ? "ПРОСРОЧЕН" : "ИСТЕКАЕТ"
            }).ToList();

            var totalSum = expired.Where(x => x.Срок_годности < today)
                .Sum(x => x.Количество * x.Закупочная_цена);

            var reportWindow = new ОкноСтандартныхОтчетов(
                title: "Отчёт по просроченным и истекающим товарам",
                headers: new[] { "Код", "Товар", "Категория", "Производитель", "Серия", "Срок годности", "Кол-во", "Сумма", "Статус" },
                data: data,
                totalSum: totalSum
            );
            reportWindow.ShowDialog();
        }

        private void TopProductsReport_Click(object sender, RoutedEventArgs e)
        {
            var periodWindow = new ОкноВыбораПериода();
            if (periodWindow.ShowDialog() == true)
            {
                var startDate = periodWindow.StartDate;
                var endDate = periodWindow.EndDate.AddDays(1);

                // Группируем по коду товара и наименованию (включаем наименование в ключ)
                var query = from sp in _context.Состав_продажи
                            join p in _context.Продажи on sp.Код_продажи equals p.Код_продажи
                            join t in _context.Товары on sp.Код_товара equals t.Код_товара
                            where p.Дата_продажи >= startDate && p.Дата_продажи <= endDate
                            group sp by new { sp.Код_товара, t.Наименование } into g
                            select new
                            {
                                Товар = g.Key.Наименование,
                                Количество = g.Sum(x => x.Количество),
                                Сумма = g.Sum(x => x.Количество * x.Цена_продажи)
                            };

                var topProducts = query.OrderByDescending(x => x.Количество).Take(10).ToList();

                var data = topProducts.Select((x, index) => new[]
                {
            (index + 1).ToString(),
            x.Товар,
            x.Количество.ToString(),
            x.Сумма.ToString("N2") + " ₽"
        }).ToList();

                var reportWindow = new ОкноСтандартныхОтчетов(
                    title: $"Топ-10 товаров за {startDate:dd.MM.yyyy} - {periodWindow.EndDate:dd.MM.yyyy}",
                    headers: new[] { "№", "Товар", "Продано, шт", "Сумма" },
                    data: data,
                    totalSum: topProducts.Sum(x => x.Сумма)
                );
                reportWindow.ShowDialog();
            }
        }

        private void TopClientsReport_Click(object sender, RoutedEventArgs e)
        {
            var periodWindow = new ОкноВыбораПериода();
            if (periodWindow.ShowDialog() == true)
            {
                var startDate = periodWindow.StartDate;
                var endDate = periodWindow.EndDate.AddDays(1);

                // Группируем по коду клиента и его ФИО (включаем в ключ)
                var query = from p in _context.Продажи
                            join c in _context.Клиенты on p.Код_клиента equals c.Код_клиента
                            where p.Дата_продажи >= startDate && p.Дата_продажи <= endDate
                            group p by new { c.Код_клиента, c.Фамилия, c.Имя, c.Отчество } into g
                            select new
                            {
                                Клиент = g.Key.Фамилия + " " + g.Key.Имя + (string.IsNullOrEmpty(g.Key.Отчество) ? "" : " " + g.Key.Отчество),
                                Сумма = g.Sum(x => x.Итоговая_сумма ?? 0),
                                Количество = g.Count()
                            };

                var topClients = query.OrderByDescending(x => x.Сумма).Take(10).ToList();

                var data = topClients.Select((x, index) => new[]
                {
            (index + 1).ToString(),
            x.Клиент,
            x.Сумма.ToString("N2") + " ₽",
            x.Количество.ToString()
        }).ToList();

                var reportWindow = new ОкноСтандартныхОтчетов(
                    title: $"Топ-10 клиентов за {startDate:dd.MM.yyyy} - {periodWindow.EndDate:dd.MM.yyyy}",
                    headers: new[] { "№", "Клиент", "Сумма покупок", "Кол-во покупок" },
                    data: data,
                    totalSum: topClients.Sum(x => x.Сумма)
                );
                reportWindow.ShowDialog();
            }
        }
    }
}
