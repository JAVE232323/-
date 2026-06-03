using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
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
    /// Логика взаимодействия для ОкноДобавленияРедактированияКатегорий.xaml
    /// </summary>
    public partial class ОкноДобавленияРедактированияКатегорий : Window
    {
        private ВетеринарнаяАптекаEntities _context;
        private Категории _category;
        private bool _isEdit;

        public ОкноДобавленияРедактированияКатегорий(ВетеринарнаяАптекаEntities context, Категории category = null)
        {
            InitializeComponent();
            _context = context;
            _category = category ?? new Категории();
            _isEdit = category != null;

            if (_isEdit)
            {
                tbTitle.Text = "Редактирование категории";
                btnSave.Content = "💾 Обновить";
                tbName.Text = _category.Наименование_категории;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                DialogHelper.ShowError("Введите наименование категории");
                return;
            }

            try
            {
                _category.Наименование_категории = tbName.Text.Trim();

                if (!_isEdit)
                {
                    int maxId = _context.Категории.Any() ? _context.Категории.Max(x => x.Код_категории) : 0;
                    _category.Код_категории = maxId + 1;
                    _context.Категории.Add(_category);
                }

                _context.SaveChanges();
                DialogHelper.ShowInfo(_isEdit ? "Категория обновлена" : "Категория добавлена");
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                DialogHelper.ShowError($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
