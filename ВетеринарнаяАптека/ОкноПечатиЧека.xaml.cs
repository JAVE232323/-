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
    /// Логика взаимодействия для ОкноПечатиЧека.xaml
    /// </summary>
    public partial class ОкноПечатиЧека : Window
    {
        private string _clientName;
        private string _employeeName;
        private decimal _total;
        private List<ОкноОформленияПродажи.SaleItem> _saleItems;
        private List<СтраницаОформленияПродаж.CartItem> _cartItems;

        public ОкноПечатиЧека(string clientName, string employeeName, List<ОкноОформленияПродажи.SaleItem> items, decimal total)
        {
            InitializeComponent();
            _clientName = clientName;
            _employeeName = employeeName;
            _saleItems = items;
            _total = total;
            GenerateReceipt();
        }

        public ОкноПечатиЧека(string clientName, string employeeName, List<СтраницаОформленияПродаж.CartItem> items, decimal total)
        {
            InitializeComponent();
            _clientName = clientName;
            _employeeName = employeeName;
            _cartItems = items;
            _total = total;
            GenerateReceipt();
        }

        private void GenerateReceipt()
        {
            spReceipt.Children.Clear();

            // Заголовок и общая информация (как в вашем коде)
            AddTextBlock("ВЕТЕРИНАРНАЯ АПТЕКА", 18, FontWeights.Bold, TextAlignment.Center);
            AddTextBlock("Лицензия № Л041-01137-77/00345678", 10, FontWeights.Normal, TextAlignment.Center);
            AddTextBlock("г. Рязань, ул. Высоковольтная, д. 11", 10, FontWeights.Normal, TextAlignment.Center);
            AddTextBlock("Тел: +7 (495) 123-45-67", 10, FontWeights.Normal, TextAlignment.Center);
            AddSeparator();

            AddTextBlock($"Чек №: {DateTime.Now.Ticks % 100000}", 12, FontWeights.Bold);
            AddTextBlock($"Дата: {DateTime.Now:dd.MM.yyyy HH:mm:ss}", 12, FontWeights.Normal);
            AddTextBlock($"Кассир: {_employeeName}", 12, FontWeights.Normal);
            AddTextBlock($"Клиент: {_clientName}", 12, FontWeights.Normal);
            AddSeparator();

            // Шапка таблицы
            var headerGrid = new Grid { Margin = new Thickness(0, 5, 0, 5) };
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(60) });
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(80) });
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(80) });

            headerGrid.Children.Add(new TextBlock { Text = "Товар", FontWeight = FontWeights.Bold });
            Grid.SetColumn(headerGrid.Children[0], 0);
            headerGrid.Children.Add(new TextBlock { Text = "Кол-во", FontWeight = FontWeights.Bold });
            Grid.SetColumn(headerGrid.Children[1], 1);
            headerGrid.Children.Add(new TextBlock { Text = "Цена", FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Right });
            Grid.SetColumn(headerGrid.Children[2], 2);
            headerGrid.Children.Add(new TextBlock { Text = "Сумма", FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Right });
            Grid.SetColumn(headerGrid.Children[3], 3);
            spReceipt.Children.Add(headerGrid);

            // Вывод товаров
            if (_saleItems != null && _saleItems.Any())
            {
                foreach (var item in _saleItems)
                    AddItemRow(item.Товар.Наименование, item.Количество, item.Цена_продажи, item.Sum);
            }
            else if (_cartItems != null && _cartItems.Any())
            {
                foreach (var item in _cartItems)
                    AddItemRow(item.Товар.Наименование, item.Количество, item.Цена_продажи, item.Sum);
            }

            AddSeparator();

            // Итог
            var totalGrid = new Grid { Margin = new Thickness(0, 5, 0, 5) };
            totalGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(290) });
            totalGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(80) });
            totalGrid.Children.Add(new TextBlock { Text = "ИТОГО:", FontWeight = FontWeights.Bold, FontSize = 14 });
            Grid.SetColumn(totalGrid.Children[0], 0);
            totalGrid.Children.Add(new TextBlock { Text = _total.ToString("N2") + " ₽", FontWeight = FontWeights.Bold, FontSize = 14, TextAlignment = TextAlignment.Right });
            Grid.SetColumn(totalGrid.Children[1], 1);
            spReceipt.Children.Add(totalGrid);

            AddSeparator();
            AddTextBlock("Спасибо за покупку!", 12, FontWeights.Bold, TextAlignment.Center);
            AddTextBlock("Желаем здоровья Вашим питомцам!", 10, FontWeights.Normal, TextAlignment.Center);
        }

        private void AddItemRow(string name, int qty, decimal price, decimal sum)
        {
            var grid = new Grid { Margin = new Thickness(0, 2, 0, 2) };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(60) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(80) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(80) });

            grid.Children.Add(new TextBlock { Text = name });
            Grid.SetColumn(grid.Children[0], 0);
            grid.Children.Add(new TextBlock { Text = qty.ToString() });
            Grid.SetColumn(grid.Children[1], 1);
            grid.Children.Add(new TextBlock { Text = price.ToString("N2"), TextAlignment = TextAlignment.Right });
            Grid.SetColumn(grid.Children[2], 2);
            grid.Children.Add(new TextBlock { Text = sum.ToString("N2"), TextAlignment = TextAlignment.Right });
            Grid.SetColumn(grid.Children[3], 3);

            spReceipt.Children.Add(grid);
        }

        private void AddTextBlock(string text, int fontSize, FontWeight fontWeight, TextAlignment alignment = TextAlignment.Left)
        {
            spReceipt.Children.Add(new TextBlock
            {
                Text = text,
                FontSize = fontSize,
                FontWeight = fontWeight,
                TextAlignment = alignment,
                Margin = new Thickness(0, 2, 0, 2)
            });
        }

        private void AddSeparator()
        {
            spReceipt.Children.Add(new Border
            {
                BorderBrush = Brushes.Black,
                BorderThickness = new Thickness(0, 1, 0, 0),
                Margin = new Thickness(0, 5, 0, 5)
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

                // Копируем содержимое в FixedPage
                var printableContent = new StackPanel();
                foreach (var child in spReceipt.Children)
                {
                    var cloned = CloneElement(child as UIElement);
                    printableContent.Children.Add(cloned);
                }

                fixedPage.Children.Add(printableContent);
                ((IAddChild)pageContent).AddChild(fixedPage);
                fixedDoc.Pages.Add(pageContent);
                printDialog.PrintDocument(fixedDoc.DocumentPaginator, "Чек продажи");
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
                    Margin = tb.Margin
                };
            }
            else if (original is Grid grid)
            {
                var newGrid = new Grid();
                foreach (var child in grid.Children)
                {
                    newGrid.Children.Add(CloneElement(child as UIElement));
                }
                return newGrid;
            }
            else if (original is Border border)
            {
                return new Border
                {
                    BorderBrush = border.BorderBrush,
                    BorderThickness = border.BorderThickness,
                    Margin = border.Margin
                };
            }
            return original;
        }

        private void SavePdf_Click(object sender, RoutedEventArgs e)
        {
            DialogHelper.ShowInfo("Функция сохранения PDF будет добавлена с использованием сторонней библиотеки (iTextSharp или PdfSharp)");
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
