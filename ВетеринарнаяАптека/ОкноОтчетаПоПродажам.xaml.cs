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
    /// Логика взаимодействия для ОкноОтчетаПоПродажам.xaml
    /// </summary>
    public partial class ОкноОтчетаПоПродажам : Window
    {
        private List<Страница_продаж.SaleItemDisplay> _sales;
        private string _dateStart;
        private string _dateEnd;

        public ОкноОтчетаПоПродажам(List<Страница_продаж.SaleItemDisplay> sales, string dateStart, string dateEnd)
        {
            InitializeComponent();
            _sales = sales;
            _dateStart = dateStart;
            _dateEnd = dateEnd;
            GenerateReport();
        }

        private void GenerateReport()
        {
            spReport.Children.Clear();

            // Заголовок
            AddTextBlock("ВЕТЕРИНАРНАЯ АПТЕКА", 18, FontWeights.Bold, TextAlignment.Center);
            AddTextBlock("Лицензия № Л041-01137-77/00345678", 10, FontWeights.Normal, TextAlignment.Center);
            AddTextBlock("г. Москва, ул. Ветеринарная, д. 10", 10, FontWeights.Normal, TextAlignment.Center);
            AddTextBlock("Тел: +7 (495) 123-45-67", 10, FontWeights.Normal, TextAlignment.Center);
            AddSeparator();

            AddTextBlock("ОТЧЁТ ПО ПРОДАЖАМ", 14, FontWeights.Bold, TextAlignment.Center);
            AddTextBlock($"Период: {_dateStart} - {_dateEnd}", 11, FontWeights.Normal, TextAlignment.Center);
            AddTextBlock($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm:ss}", 10, FontWeights.Normal, TextAlignment.Center);
            AddTextBlock($"Сформировал: {ТекущийПользователь.Фамилия} {ТекущийПользователь.Имя}", 10, FontWeights.Normal, TextAlignment.Center);
            AddSeparator();

            // Статистика
            decimal totalSum = _sales.Sum(x => x.Итоговая_сумма);
            int totalCount = _sales.Count;
            decimal averageCheck = totalCount > 0 ? totalSum / totalCount : 0;

            var statsGrid = new Grid { Margin = new Thickness(0, 10, 0, 10) };
            statsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            statsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(30) });
            statsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            statsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(30) });
            statsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            AddStatCell(statsGrid, 0, $"💰 Общая выручка: {totalSum:N2} ₽");
            AddStatCell(statsGrid, 2, $"📊 Количество чеков: {totalCount}");
            AddStatCell(statsGrid, 4, $"📈 Средний чек: {averageCheck:N2} ₽");

            spReport.Children.Add(statsGrid);
            AddSeparator();

            // Таблица продаж
            var headerGrid = new Grid { Margin = new Thickness(0, 10, 0, 5) };
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(80) });
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });

            string[] headers = { "№ чека", "Дата", "Сотрудник", "Клиент", "Сумма" };
            for (int i = 0; i < headers.Length; i++)
            {
                var headerBlock = new TextBlock
                {
                    Text = headers[i],
                    FontWeight = FontWeights.Bold,
                    FontSize = 11,
                    Background = new SolidColorBrush(Color.FromRgb(52, 73, 94)),
                    Foreground = Brushes.White,
                    Padding = new Thickness(5),
                    TextAlignment = TextAlignment.Center
                };
                Grid.SetColumn(headerBlock, i);
                headerGrid.Children.Add(headerBlock);
            }
            spReport.Children.Add(headerGrid);

            // Данные
            foreach (var sale in _sales)
            {
                var rowGrid = new Grid { Margin = new Thickness(0, 2, 0, 2) };
                for (int i = 0; i < headers.Length; i++)
                    rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = headerGrid.ColumnDefinitions[i].Width });

                AddTextCell(rowGrid, 0, sale.Код_продажи.ToString(), TextAlignment.Center);
                AddTextCell(rowGrid, 1, sale.Дата_продажи.ToString("dd.MM.yyyy HH:mm"), TextAlignment.Center);
                AddTextCell(rowGrid, 2, sale.Сотрудник);
                AddTextCell(rowGrid, 3, sale.Клиент);
                AddTextCell(rowGrid, 4, sale.Итоговая_сумма.ToString("N2") + " ₽", TextAlignment.Right);

                spReport.Children.Add(rowGrid);
            }

            AddSeparator();

            // Итог
            var totalGrid = new Grid { Margin = new Thickness(0, 10, 0, 5) };
            totalGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(480) });
            totalGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });

            var totalLabel = new TextBlock
            {
                Text = "ИТОГО ПО ОТЧЁТУ:",
                FontWeight = FontWeights.Bold,
                TextAlignment = TextAlignment.Right
            };
            Grid.SetColumn(totalLabel, 0);
            totalGrid.Children.Add(totalLabel);

            var totalValue = new TextBlock
            {
                Text = $"{totalSum:N2} ₽",
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.Green,
                TextAlignment = TextAlignment.Right
            };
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
                Background = new SolidColorBrush(Color.FromRgb(232, 240, 254)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(52, 152, 219)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(5),
                Padding = new Thickness(10, 5, 10, 5)
            };
            var textBlock = new TextBlock { Text = text, FontSize = 11 };
            border.Child = textBlock;
            Grid.SetColumn(border, column);
            grid.Children.Add(border);
        }

        private void AddTextCell(Grid grid, int column, string text, TextAlignment alignment = TextAlignment.Left)
        {
            var textBlock = new TextBlock
            {
                Text = text,
                FontSize = 10,
                TextAlignment = alignment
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

                var printablePanel = new StackPanel();
                foreach (var child in spReport.Children)
                {
                    printablePanel.Children.Add(CloneElement(child as UIElement));
                }

                fixedPage.Children.Add(printablePanel);
                ((IAddChild)pageContent).AddChild(fixedPage);
                fixedDoc.Pages.Add(pageContent);
                printDialog.PrintDocument(fixedDoc.DocumentPaginator, "Отчёт по продажам");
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

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
