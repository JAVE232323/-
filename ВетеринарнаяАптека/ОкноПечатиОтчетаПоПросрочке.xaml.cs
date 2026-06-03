using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ВетеринарнаяАптека
{
    /// <summary>
    /// Логика взаимодействия для ОкноПечатиОтчетаПоПросрочке.xaml
    /// </summary>
    public partial class ОкноПечатиОтчетаПоПросрочке : Window
    {
        private List<СтраницаПросроченныхТоваров.ExpiredItem> _items;
        private string _filter;
        public ОкноПечатиОтчетаПоПросрочке(List<СтраницаПросроченныхТоваров.ExpiredItem> items, string filter)
        {
            InitializeComponent();
            _items = items;
            _filter = filter;
            GenerateReport();
        }

        private string GetFilterText()
        {
            switch (_filter)
            {
                case "expired": return "Просроченные товары (срок истек)";
                case "expiring30": return "Товары с истекающим сроком годности (менее 30 дней)";
                case "expiring90": return "Товары с истекающим сроком годности (менее 90 дней)";
                default: return "Все товары с истекшим и истекающим сроком годности";
            }
        }

        private void GenerateReport()
        {
            spReport.Children.Clear();

            // Шапка отчёта
            AddTextBlock("ВЕТЕРИНАРНАЯ АПТЕКА", 18, FontWeights.Bold, TextAlignment.Center);
            AddTextBlock("Лицензия № Л041-01137-77/00345678", 10, FontWeights.Normal, TextAlignment.Center);
            AddTextBlock("г. Москва, ул. Ветеринарная, д. 10", 10, FontWeights.Normal, TextAlignment.Center);
            AddTextBlock("Тел: +7 (495) 123-45-67", 10, FontWeights.Normal, TextAlignment.Center);
            AddSeparator();

            AddTextBlock("ОТЧЁТ ПО ПРОСРОЧЕННЫМ ТОВАРАМ", 14, FontWeights.Bold, TextAlignment.Center);
            AddTextBlock(GetFilterText(), 11, FontWeights.Normal, TextAlignment.Center);
            AddTextBlock($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm:ss}", 10, FontWeights.Normal, TextAlignment.Center);
            AddTextBlock($"Сформировал: {ТекущийПользователь.Фамилия} {ТекущийПользователь.Имя}", 10, FontWeights.Normal, TextAlignment.Center);
            AddSeparator();

            // Статистика
            var expired = _items.Where(x => x.IsExpired).ToList();
            var expiring30 = _items.Where(x => !x.IsExpired && x.IsExpiringSoon).ToList();
            var expiring90 = _items.Where(x => !x.IsExpired &&
                x.Срок_годности >= DateTime.Now.Date &&
                x.Срок_годности <= DateTime.Now.Date.AddDays(90)).ToList();

            var statsGrid = new Grid { Margin = new Thickness(0, 10, 0, 10) };
            statsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            statsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(20) });
            statsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            statsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(20) });
            statsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            AddStatCell(statsGrid, 0, $"📊 Просрочено: {expired.Sum(x => x.Количество)} ед. на сумму {expired.Sum(x => x.TotalSum):N2} ₽");
            AddStatCell(statsGrid, 2, $"⚠️ Истекает (30 дн): {expiring30.Sum(x => x.Количество)} ед. на сумму {expiring30.Sum(x => x.TotalSum):N2} ₽");
            AddStatCell(statsGrid, 4, $"⚠️ Истекает (90 дн): {expiring90.Sum(x => x.Количество)} ед. на сумму {expiring90.Sum(x => x.TotalSum):N2} ₽");

            spReport.Children.Add(statsGrid);
            AddSeparator();

            // Таблица товаров
            var headerGrid = new Grid { Margin = new Thickness(0, 10, 0, 5) };
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(80) });
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(200) });
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(120) });
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(80) });
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });

            string[] headers = { "Код", "Наименование", "Категория", "Серия", "Срок годности", "Кол-во", "Сумма" };
            for (int i = 0; i < headers.Length; i++)
            {
                AddHeaderCell(headerGrid, i, headers[i]);
            }
            spReport.Children.Add(headerGrid);

            // Данные
            foreach (var item in _items)
            {
                var rowGrid = new Grid { Margin = new Thickness(0, 2, 0, 2) };
                for (int i = 0; i < headers.Length; i++)
                    rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = headerGrid.ColumnDefinitions[i].Width });

                AddTextCell(rowGrid, 0, item.Код_товара.ToString());
                AddTextCell(rowGrid, 1, item.Наименование_товара);
                AddTextCell(rowGrid, 2, item.Категория);
                AddTextCell(rowGrid, 3, item.Серия_партии);

                var dateCell = new TextBlock { Text = item.Срок_годности.ToString("dd.MM.yyyy") };
                if (item.IsExpired) dateCell.Foreground = Brushes.Red;
                else if (item.IsExpiringSoon) dateCell.Foreground = Brushes.Orange;
                Grid.SetColumn(dateCell, 4);
                rowGrid.Children.Add(dateCell);

                AddTextCell(rowGrid, 5, item.Количество.ToString());
                AddTextCell(rowGrid, 6, item.TotalSum.ToString("N2"));

                spReport.Children.Add(rowGrid);
            }

            AddSeparator();

            // Итог
            var totalGrid = new Grid { Margin = new Thickness(0, 10, 0, 5) };
            totalGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(580) });
            totalGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });

            var totalLabel = new TextBlock { Text = "ИТОГОВАЯ СУММА ПРОСРОЧЕННЫХ ТОВАРОВ:", FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Right };
            Grid.SetColumn(totalLabel, 0);
            totalGrid.Children.Add(totalLabel);

            var totalValue = new TextBlock { Text = $"{expired.Sum(x => x.TotalSum):N2} ₽", FontWeight = FontWeights.Bold, Foreground = Brushes.Red, TextAlignment = TextAlignment.Right };
            Grid.SetColumn(totalValue, 1);
            totalGrid.Children.Add(totalValue);

            spReport.Children.Add(totalGrid);
            AddSeparator();

            AddTextBlock("Подпись руководителя: ___________________", 10, FontWeights.Normal);
            AddTextBlock("М.П.", 10, FontWeights.Normal, TextAlignment.Right, new Thickness(0, 20, 0, 0));
        }

        private void AddStatCell(Grid grid, int column, string text)
        {
            var border = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(248, 249, 250)),
                BorderBrush = Brushes.LightGray,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(5),
                Padding = new Thickness(10, 5, 10, 5)
            };
            var textBlock = new TextBlock { Text = text, FontSize = 11 };
            border.Child = textBlock;
            Grid.SetColumn(border, column);
            grid.Children.Add(border);
        }

        private void AddHeaderCell(Grid grid, int column, string text)
        {
            var textBlock = new TextBlock
            {
                Text = text,
                FontWeight = FontWeights.Bold,
                FontSize = 11,
                Background = new SolidColorBrush(Color.FromRgb(52, 73, 94)),
                Foreground = Brushes.White,
                Padding = new Thickness(5),
                TextAlignment = TextAlignment.Center
            };
            Grid.SetColumn(textBlock, column);
            grid.Children.Add(textBlock);
        }

        private void AddTextCell(Grid grid, int column, string text)
        {
            var textBlock = new TextBlock
            {
                Text = text,
                FontSize = 10,
                TextWrapping = TextWrapping.Wrap
            };
            Grid.SetColumn(textBlock, column);
            grid.Children.Add(textBlock);
        }

        private void AddTextBlock(string text, int fontSize, FontWeight fontWeight,
                                  TextAlignment alignment = TextAlignment.Left,
                                  Thickness? margin = null)
        {
            var tb = new TextBlock
            {
                Text = text,
                FontSize = fontSize,
                FontWeight = fontWeight,
                TextAlignment = alignment,
                Margin = margin ?? new Thickness(0, 2, 0, 2)
            };
            spReport.Children.Add(tb);
        }

        private void AddSeparator()
        {
            spReport.Children.Add(new Border
            {
                BorderBrush = Brushes.Black,
                BorderThickness = new Thickness(0, 1, 0, 0),
                Margin = new Thickness(0, 10, 0, 10)
            });
        }

        private void Print_Click(object sender, RoutedEventArgs e)
        {
            PrintDialog printDialog = new PrintDialog();
            if (printDialog.ShowDialog() == true)
            {
                var fixedDoc = new FixedDocument();
                var pageContent = new PageContent();
                var fixedPage = new FixedPage();

                // Создаём контейнер для печати
                var printablePanel = new StackPanel();
                foreach (var child in spReport.Children)
                {
                    printablePanel.Children.Add(CloneElement(child as UIElement));
                }

                fixedPage.Children.Add(printablePanel);
                ((IAddChild)pageContent).AddChild(fixedPage);
                fixedDoc.Pages.Add(pageContent);
                printDialog.PrintDocument(fixedDoc.DocumentPaginator, "Отчёт по просроченным товарам");
            }
        }

        private UIElement CloneElement(UIElement original)
        {
            if (original is TextBlock tb)
            {
                return new TextBlock
                {
                    Text = tb.Text,
                    FontSize = tb.FontSize,
                    FontWeight = tb.FontWeight,
                    TextAlignment = tb.TextAlignment,
                    Margin = tb.Margin,
                    Foreground = tb.Foreground
                };
            }
            else if (original is Grid grid)
            {
                var newGrid = new Grid();
                foreach (var column in grid.ColumnDefinitions)
                    newGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = column.Width });
                foreach (var child in grid.Children)
                {
                    var cloned = CloneElement(child as UIElement);
                    if (cloned != null)
                    {
                        newGrid.Children.Add(cloned);
                        Grid.SetColumn(cloned, Grid.GetColumn(child as UIElement));
                    }
                }
                return newGrid;
            }
            else if (original is Border border)
            {
                return new Border
                {
                    BorderBrush = border.BorderBrush,
                    BorderThickness = border.BorderThickness,
                    Margin = border.Margin,
                    Padding = border.Padding,
                    Background = border.Background,
                    CornerRadius = border.CornerRadius,
                    Child = border.Child != null ? CloneElement(border.Child as UIElement) : null
                };
            }
            else if (original is StackPanel panel)
            {
                var newPanel = new StackPanel { Margin = panel.Margin, Orientation = panel.Orientation };
                foreach (var child in panel.Children)
                    newPanel.Children.Add(CloneElement(child as UIElement));
                return newPanel;
            }
            return original;
        }

        private void SavePdf_Click(object sender, RoutedEventArgs e)
        {
            DialogHelper.ShowInfo("Функция сохранения PDF будет добавлена с использованием сторонней библиотеки (PdfSharp или iTextSharp)");
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
