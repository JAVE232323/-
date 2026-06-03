using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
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
    /// Логика взаимодействия для СтраницаКатегорий.xaml
    /// </summary>
    public partial class СтраницаКатегорий : Page
    {
        private ВетеринарнаяАптекаEntities _context;

        public СтраницаКатегорий()
        {
            InitializeComponent();
            _context = new ВетеринарнаяАптекаEntities();
            LoadData();
        }

        private void LoadData()
        {
            dgCategories.ItemsSource = _context.Категории.ToList();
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
                var result = _context.Категории
                    .Where(x => x.Наименование_категории.ToLower().Contains(searchText))
                    .ToList();
                dgCategories.ItemsSource = result;
            }
        }

        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e) => Search();
        private void Search_Click(object sender, RoutedEventArgs e)
        {
            if (dgCategories.SelectedItem == null)
            {
                DialogHelper.ShowError("Выберите клиента для редактирования");
                return;
            }

            dynamic selected = dgCategories.SelectedItem;
            int CategoryId = selected.Код_категории;
            var Category = _context.Категории.Find(CategoryId);

            var win = new ОкноДобавленияРедактированияКатегорий(_context, Category);
            if (win.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var win = new ОкноДобавленияРедактированияКатегорий(_context, null);
            win.ShowDialog();
            LoadData();
        }

        private bool CanDeleteCategory(int categoryId, out string message)
        {
            // Проверяем, есть ли товары с этой категорией
            bool hasGoods = _context.Товары.Any(t => t.Код_категории == categoryId);
            if (hasGoods)
            {
                message = "Невозможно удалить категорию, так как существуют товары, относящиеся к этой категории. Сначала удалите или переназначьте товары.";
                return false;
            }
            message = null;
            return true;
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (dgCategories.SelectedItem is Категории selected)
            {
                if (!CanDeleteCategory(selected.Код_категории, out string errorMsg))
                {
                    DialogHelper.ShowError(errorMsg);
                    return;
                }

                if (DialogHelper.ShowConfirm($"Удалить категорию '{selected.Наименование_категории}'?"))
                {
                    _context.Категории.Remove(selected);
                    _context.SaveChanges();
                    LoadData();
                    DialogHelper.ShowInfo("Категория удалена");
                }
            }
            else
            {
                DialogHelper.ShowError("Выберите категорию для удаления");
            }
        }
    }
}
