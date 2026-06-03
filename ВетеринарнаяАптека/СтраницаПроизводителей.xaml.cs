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
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ВетеринарнаяАптека
{
    /// <summary>
    /// Логика взаимодействия для СтраницаПроизводителей.xaml
    /// </summary>
    public partial class СтраницаПроизводителей : Page
    {
        private ВетеринарнаяАптекаEntities _context;

        public СтраницаПроизводителей()
        {
            InitializeComponent();
            _context = new ВетеринарнаяАптекаEntities();
            LoadData();
        }

        private void LoadData()
        {
            dgManufacturers.ItemsSource = _context.Производители.ToList();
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
                var result = _context.Производители
                    .Where(x => x.Наименование_производителя.ToLower().Contains(searchText))
                    .ToList();
                dgManufacturers.ItemsSource = result;
            }
        }

        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e) => Search();
        private void Search_Click(object sender, RoutedEventArgs e)
        {
            if (dgManufacturers.SelectedItem == null)
            {
                DialogHelper.ShowError("Выберите клиента для редактирования");
                return;
            }

            dynamic selected = dgManufacturers.SelectedItem;
            int manufacturerId = selected.Код_производителя;
            var Manufacturer = _context.Производители.Find(manufacturerId);

            var win = new ОкноДобавленияРедактированияПроизводителей(_context, Manufacturer);
            if (win.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var win = new ОкноДобавленияРедактированияПроизводителей(_context, null);
            win.ShowDialog();
            LoadData();
        }

        private bool CanDeleteManufacturer(int manufacturerId, out string message)
        {
            bool hasGoods = _context.Товары.Any(t => t.Код_производителя == manufacturerId);
            if (hasGoods)
            {
                message = "Невозможно удалить производителя, так как существуют товары этого производителя. Сначала удалите или переназначьте товары.";
                return false;
            }
            message = null;
            return true;
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (dgManufacturers.SelectedItem is Производители selected)
            {
                if (!CanDeleteManufacturer(selected.Код_производителя, out string errorMsg))
                {
                    DialogHelper.ShowError(errorMsg);
                    return;
                }

                if (DialogHelper.ShowConfirm($"Удалить производителя '{selected.Наименование_производителя}'?"))
                {
                    _context.Производители.Remove(selected);
                    _context.SaveChanges();
                    LoadData();
                    DialogHelper.ShowInfo("Производитель удалён");
                }
            }
            else
            {
                DialogHelper.ShowError("Выберите производителя для удаления");
            }
        }
    }
}
