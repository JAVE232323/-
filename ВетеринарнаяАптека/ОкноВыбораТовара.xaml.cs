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
using System.Windows.Shapes;

namespace ВетеринарнаяАптека
{
    /// <summary>
    /// Логика взаимодействия для ОкноВыбораТовара.xaml
    /// </summary>
    public partial class ОкноВыбораТовара : Window
    {
        private ВетеринарнаяАптекаEntities _context;
        public Товары SelectedTovar { get; private set; }

        public ОкноВыбораТовара(ВетеринарнаяАптекаEntities context)
        {
            InitializeComponent();
            _context = context;
            LoadData();
        }
        private void LoadData()
        {
            dgTovary.ItemsSource = _context.Товары
                .Include(x => x.Категории)
                .Include(x => x.Производители)
                .ToList();
        }

        private void Search()
        {
            string searchText = tbSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(searchText))
            {
                LoadData();
            }
            else
            {
                var result = _context.Товары
                    .Include(x => x.Категории)
                    .Include(x => x.Производители)
                    .Where(x => x.Наименование.ToLower().Contains(searchText))
                    .ToList();
                dgTovary.ItemsSource = result;
            }
        }

        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e) => Search();
        private void Search_Click(object sender, RoutedEventArgs e) => Search();

        private void DgTovary_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (dgTovary.SelectedItem is Товары selected)
            {
                SelectedTovar = selected;
                DialogResult = true;
                Close();
            }
        }

        private void Select_Click(object sender, RoutedEventArgs e)
        {
            if (dgTovary.SelectedItem is Товары selected)
            {
                SelectedTovar = selected;
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Выберите товар", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
