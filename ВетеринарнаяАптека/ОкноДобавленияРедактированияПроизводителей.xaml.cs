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
using System.Windows.Shapes;

namespace ВетеринарнаяАптека
{
    /// <summary>
    /// Логика взаимодействия для ОкноДобавленияРедактированияПроизводителей.xaml
    /// </summary>
    public partial class ОкноДобавленияРедактированияПроизводителей : Window
    {
        private ВетеринарнаяАптекаEntities _context;
        private Производители _manufacturer;
        private bool _isEdit;

        public ОкноДобавленияРедактированияПроизводителей(ВетеринарнаяАптекаEntities context, Производители manufacturer = null)
        {
            InitializeComponent();
            _context = context;
            _manufacturer = manufacturer ?? new Производители();
            _isEdit = manufacturer != null;

            if (_isEdit)
            {
                tbTitle.Text = "Редактирование производителя";
                btnSave.Content = "💾 Обновить";
                tbName.Text = _manufacturer.Наименование_производителя;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                DialogHelper.ShowError("Введите наименование производителя");
                return;
            }

            if (!ValidationHelper.IsNotEmpty(tbName.Text, "Наименование производителя", out string error))
            {
                DialogHelper.ShowError(error);
                return;
            }

            try
            {
                _manufacturer.Наименование_производителя = tbName.Text.Trim();

                if (!_isEdit)
                {
                    int maxId = _context.Производители.Any() ? _context.Производители.Max(x => x.Код_производителя) : 0;
                    _manufacturer.Код_производителя = maxId + 1;
                    _context.Производители.Add(_manufacturer);
                }

                _context.SaveChanges();
                DialogHelper.ShowInfo(_isEdit ? "Производитель обновлён" : "Производитель добавлен");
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
