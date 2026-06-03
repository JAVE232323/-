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
    /// Логика взаимодействия для ОкноДобавленияРедактированияПоставщиков.xaml
    /// </summary>
    public partial class ОкноДобавленияРедактированияПоставщиков : Window
    {
        private ВетеринарнаяАптекаEntities _context;
        private Поставщики _supplier;
        private bool _isEdit;

        public ОкноДобавленияРедактированияПоставщиков(ВетеринарнаяАптекаEntities context, Поставщики supplier = null)
        {
            InitializeComponent();

            _context = context;
            _supplier = supplier ?? new Поставщики();
            _isEdit = supplier != null;

            if (_isEdit)
            {
                tbTitle.Text = "Редактирование поставщика";
                btnSave.Content = "💾 Обновить";
                LoadData();
            }
        }

        private void LoadData()
        {
            tbName.Text = _supplier.Наименование;
            tbINN.Text = _supplier.ИНН;
            tbOKPO.Text = _supplier.ОКПО;
            tbPhone.Text = _supplier.Телефон;
            tbAddress.Text = _supplier.Юридический_адрес;
        }

        private bool Validate()
        {
            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                DialogHelper.ShowError("Введите наименование поставщика");
                return false;
            }
            if (string.IsNullOrWhiteSpace(tbINN.Text) || tbINN.Text.Length != 12)
            {
                DialogHelper.ShowError("Введите корректный ИНН (12 цифр)");
                return false;
            }
            return true;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate()) return;

            try
            {
                _supplier.Наименование = tbName.Text.Trim();
                _supplier.ИНН = tbINN.Text.Trim();
                _supplier.ОКПО = tbOKPO.Text.Trim();
                _supplier.Телефон = tbPhone.Text.Trim();
                _supplier.Юридический_адрес = tbAddress.Text.Trim();

                if (!_isEdit)
                {
                    int maxId = _context.Поставщики.Any() ? _context.Поставщики.Max(x => x.Код_поставщика) : 0;
                    _supplier.Код_поставщика = maxId + 1;
                    _context.Поставщики.Add(_supplier);
                }

                _context.SaveChanges();
                DialogHelper.ShowInfo(_isEdit ? "Поставщик обновлён" : "Поставщик добавлен");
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
