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
    /// Логика взаимодействия для СтраницаТовары.xaml
    /// </summary>
    public partial class СтраницаТовары : Page
    {
        private ВетеринарнаяАптекаEntities _context;

        public СтраницаТовары()
        {
            InitializeComponent();
            _context = new ВетеринарнаяАптекаEntities();
            LoadData();
        }

        private void LoadData()
        {
            var data = _context.Товары
                .Include(x => x.Категории)
               .Include(x => x.Производители)               
               .ToList();

            dgTovary.ItemsSource = data;
        }

        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e) => Search();

        private void Search_Click(object sender, RoutedEventArgs e) => Search();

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
                    .Where(x => x.Наименование.ToLower().Contains(searchText) ||
                                (x.Категории.Наименование_категории.ToLower().Contains(searchText)))
                    .ToList();
                dgTovary.ItemsSource = result;
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var win = new ОкноДобавлениРедактированиеТовара(_context, null);
            win.ShowDialog();
            LoadData();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (dgTovary.SelectedItem is Товары selected)
            {
                var win = new ОкноДобавлениРедактированиеТовара(_context, selected);
                win.ShowDialog();
                LoadData();
            }
            else
            {
                DialogHelper.ShowError("Выберите товар для редактирования");
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (dgTovary.SelectedItem is Товары selected)
            {
                if (DialogHelper.ShowConfirm($"Удалить товар '{selected.Наименование}'?"))
                {
                    _context.Товары.Remove(selected);
                    _context.SaveChanges();
                    LoadData();
                    DialogHelper.ShowInfo("Товар удалён");
                }
            }
            else
            {
                DialogHelper.ShowError("Выберите товар для удаления");
            }
        }
    }
}
