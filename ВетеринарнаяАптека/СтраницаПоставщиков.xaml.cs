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
    /// Логика взаимодействия для СтраницаПоставщиков.xaml
    /// </summary>
    public partial class СтраницаПоставщиков : Page
    {
        private ВетеринарнаяАптекаEntities _context;

        public СтраницаПоставщиков()
        {
            InitializeComponent();
            _context = new ВетеринарнаяАптекаEntities();
            LoadData();
        }

        private void LoadData()
        {
            dgSuppliers.ItemsSource = _context.Поставщики.ToList();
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
                var result = _context.Поставщики
                    .Where(x => x.Наименование.ToLower().Contains(searchText) ||
                                x.ИНН.Contains(searchText))
                    .ToList();
                dgSuppliers.ItemsSource = result;
            }
        }

        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e) => Search();
        private void Search_Click(object sender, RoutedEventArgs e) => Search();


        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var win = new ОкноДобавленияРедактированияПоставщиков(_context, null);
            win.ShowDialog();
            LoadData();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (dgSuppliers.SelectedItem is Поставщики selected)
            {
                var win = new ОкноДобавленияРедактированияПоставщиков(_context, selected);
                win.ShowDialog();
                LoadData();
            }
            else
            {
                DialogHelper.ShowError("Выберите поставщика для редактирования");
            }
        }

        private bool CanDeleteSupplier(int supplierId, out string message)
        {
            // Проверяем, есть ли поставки от этого поставщика
            bool hasDeliveries = _context.Поставки.Any(p => p.Код_поставщика == supplierId);
            if (hasDeliveries)
            {
                message = "Невозможно удалить поставщика, так как существуют поставки от этого поставщика. Сначала удалите связанные поставки.";
                return false;
            }
            message = null;
            return true;
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (dgSuppliers.SelectedItem is Поставщики selected)
            {
                if (!CanDeleteSupplier(selected.Код_поставщика, out string errorMsg))
                {
                    DialogHelper.ShowError(errorMsg);
                    return;
                }

                if (DialogHelper.ShowConfirm($"Удалить поставщика '{selected.Наименование}'?"))
                {
                    _context.Поставщики.Remove(selected);
                    _context.SaveChanges();
                    LoadData();
                    DialogHelper.ShowInfo("Поставщик удалён");
                }
            }
            else
            {
                DialogHelper.ShowError("Выберите поставщика для удаления");
            }
        }
    }
}
