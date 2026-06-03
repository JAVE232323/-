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
    /// Логика взаимодействия для ОкноСтандартныхОтчетов.xaml
    /// </summary>
    public partial class ОкноСтандартныхОтчетов : Window
    {
        private string _title;
        private string[] _headers;
        private List<string[]> _data;
        private decimal? _totalSum;

        public ОкноСтандартныхОтчетов(string title, string[] headers, List<string[]> data, decimal? totalSum = null)
        {
            InitializeComponent();
            _title = title;
            _headers = headers;
            _data = data;
            _totalSum = totalSum;

            Loaded += ReportWindow_Loaded;
        }

        private void ReportWindow_Loaded(object sender, RoutedEventArgs e)
        {
            GenerateReport();
        }

        private void GenerateReport()
        {
            try
            {
                // Размер страницы для корректного расчёта ширины колонок (А4, книжная)
                double pageWidth = 793.7; // 21 см в WPF-единицах (1/96 дюйма)

                var document = new FlowDocument
                {
                    FontFamily = new FontFamily("Segoe UI"),
                    FontSize = 11,
                    PagePadding = new Thickness(40),
                    PageWidth = pageWidth,
                    PageHeight = 1122.5
                };

                // Заголовок (как был, без изменений)
                var headerPanel = new StackPanel();
                headerPanel.Margin = new Thickness(0, 0, 0, 20);
                headerPanel.Children.Add(new TextBlock { Text = _title, FontSize = 22, FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Center, Foreground = Brushes.DarkSlateBlue });
                headerPanel.Children.Add(new TextBlock { Text = DateTime.Now.ToString("dd MMMM yyyy, HH:mm"), FontSize = 10, TextAlignment = TextAlignment.Center, Foreground = Brushes.Gray });
                document.Blocks.Add(new BlockUIContainer(headerPanel));

                // Таблица
                var table = new Table();
                table.BorderBrush = Brushes.SteelBlue;
                table.BorderThickness = new Thickness(1);
                table.CellSpacing = 0;

                // Рассчитываем ширину колонок (фиксированная, чтобы не схлопывалась)
                double availableWidth = pageWidth - 80; // минус поля (40+40)
                double[] columnWidths = new double[_headers.Length];
                if (_totalSum.HasValue && _headers.Length > 0)
                {
                    // Последняя колонка (сумма) шире, остальные равномерно
                    double sumColumnWidth = 120;
                    double otherWidth = (availableWidth - sumColumnWidth) / (_headers.Length - 1);
                    for (int i = 0; i < _headers.Length; i++)
                    {
                        columnWidths[i] = (i == _headers.Length - 1) ? sumColumnWidth : otherWidth;
                    }
                }
                else
                {
                    double colWidth = availableWidth / _headers.Length;
                    for (int i = 0; i < _headers.Length; i++) columnWidths[i] = colWidth;
                }

                for (int i = 0; i < _headers.Length; i++)
                {
                    table.Columns.Add(new TableColumn { Width = new GridLength(columnWidths[i]) });
                }

                // Заголовки
                var headerRow = new TableRow { Background = Brushes.DarkSlateBlue };
                foreach (var header in _headers)
                {
                    var cell = new TableCell(new Paragraph(new Run(header)))
                    {
                        FontWeight = FontWeights.Bold,
                        Foreground = Brushes.White,
                        TextAlignment = TextAlignment.Center,
                        Padding = new Thickness(6),
                        BorderBrush = Brushes.SteelBlue,
                        BorderThickness = new Thickness(0, 0, 1, 1)
                    };
                    headerRow.Cells.Add(cell);
                }
                var headerGroup = new TableRowGroup();
                headerGroup.Rows.Add(headerRow);
                table.RowGroups.Add(headerGroup);

                // Данные
                var dataGroup = new TableRowGroup();
                for (int i = 0; i < _data.Count; i++)
                {
                    var row = new TableRow();
                    for (int j = 0; j < _headers.Length; j++)
                    {
                        string value = (j < _data[i].Length) ? _data[i][j] : "—";
                        var cell = new TableCell(new Paragraph(new Run(value)))
                        {
                            Padding = new Thickness(5),
                            BorderBrush = Brushes.LightSteelBlue,
                            BorderThickness = new Thickness(0, 0, 1, 1),
                            Background = (i % 2 == 0) ? Brushes.White : Brushes.AliceBlue
                        };
                        // Выравнивание числовых колонок
                        bool isNumeric = _headers[j].IndexOf("Сумма", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                         _headers[j].IndexOf("Цена", StringComparison.OrdinalIgnoreCase) >= 0;
                        cell.TextAlignment = isNumeric ? TextAlignment.Right : TextAlignment.Left;
                        row.Cells.Add(cell);
                    }
                    dataGroup.Rows.Add(row);
                }
                table.RowGroups.Add(dataGroup);
                document.Blocks.Add(table);

                // Итоги (как ранее)
                if (_totalSum.HasValue)
                {
                    var totalBorder = new Border
                    {
                        Background = Brushes.LightGoldenrodYellow,
                        CornerRadius = new CornerRadius(6),
                        Margin = new Thickness(0, 15, 0, 0),
                        Padding = new Thickness(12, 8, 12, 8),
                        BorderBrush = Brushes.DarkGoldenrod,
                        BorderThickness = new Thickness(1)
                    };
                    var totalStack = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
                    totalStack.Children.Add(new TextBlock { Text = "ИТОГО: ", FontWeight = FontWeights.Bold, FontSize = 14 });
                    totalStack.Children.Add(new TextBlock { Text = $"{_totalSum.Value:N2} ₽", FontWeight = FontWeights.Bold, FontSize = 14, Foreground = Brushes.DarkRed });
                    totalBorder.Child = totalStack;
                    document.Blocks.Add(new BlockUIContainer(totalBorder));
                }

                // Футер
                var footer = new Paragraph();
                footer.Inlines.Add(new Run($"Сформировано: {DateTime.Now:dd.MM.yyyy}"));
                footer.Inlines.Add(new LineBreak());
                footer.Inlines.Add(new Run($"Всего записей: {_data.Count}"));
                footer.TextAlignment = TextAlignment.Center;
                footer.FontSize = 9;
                footer.Foreground = Brushes.Gray;
                footer.Margin = new Thickness(0, 25, 0, 5);
                document.Blocks.Add(footer);

                reportViewer.Document = document;
                Title = _title;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void Print_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var printDialog = new PrintDialog();
                if (printDialog.ShowDialog() == true)
                {
                    var document = reportViewer.Document;
                    if (document != null)
                    {
                        document.PageHeight = printDialog.PrintableAreaHeight;
                        document.PageWidth = printDialog.PrintableAreaWidth;
                        printDialog.PrintDocument(((IDocumentPaginatorSource)document).DocumentPaginator, _title);
                        MessageBox.Show("Документ отправлен на печать", "Информация",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка печати: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        

    }
}
