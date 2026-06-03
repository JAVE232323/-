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
    /// Логика взаимодействия для ОкноДобавленияРедактированияКлиентов.xaml
    /// </summary>
    public partial class ОкноДобавленияРедактированияКлиентов : Window
    {
        private ВетеринарнаяАптекаEntities _context;
        private Клиенты _client;
        private bool _isEdit;

        public ОкноДобавленияРедактированияКлиентов(ВетеринарнаяАптекаEntities context, Клиенты client = null)
        {
            InitializeComponent();
            _context = context;
            _client = client ?? new Клиенты();
            _isEdit = client != null;

            if (_isEdit)
            {
                tbTitle.Text = "Редактирование клиента";
                btnSave.Content = "💾 Обновить";
                LoadData();
            }
        }
        private void LoadData()
        {
            tbLastName.Text = _client.Фамилия;
            tbFirstName.Text = _client.Имя;
            tbMiddleName.Text = _client.Отчество;
            tbPhone.Text = _client.Телефон;
        }

        private bool Validate()
        {
            if (string.IsNullOrWhiteSpace(tbLastName.Text))
            {
                DialogHelper.ShowError("Введите фамилию");
                return false;
            }
            if (string.IsNullOrWhiteSpace(tbFirstName.Text))
            {
                DialogHelper.ShowError("Введите имя");
                return false;
            }
            return true;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate()) return;

            if (!ValidationHelper.IsNotEmpty(tbLastName.Text, "Фамилия", out string error))
            {
                DialogHelper.ShowError(error);
                return;
            }
            if (!ValidationHelper.IsNotEmpty(tbFirstName.Text, "Имя", out error))
            {
                DialogHelper.ShowError(error);
                return;
            }
            if (!ValidationHelper.IsPhoneValid(tbPhone.Text, out error))
            {
                DialogHelper.ShowError(error);
                return;
            }

            try
            {
                _client.Фамилия = tbLastName.Text.Trim();
                _client.Имя = tbFirstName.Text.Trim();
                _client.Отчество = tbMiddleName.Text.Trim();
                _client.Телефон = tbPhone.Text.Trim();

                if (!_isEdit)
                {
                    int maxId = _context.Клиенты.Any() ? _context.Клиенты.Max(x => x.Код_клиента) : 0;
                    _client.Код_клиента = maxId + 1;
                    _context.Клиенты.Add(_client);
                }

                _context.SaveChanges();
                DialogHelper.ShowInfo(_isEdit ? "Клиент обновлён" : "Клиент добавлен");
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
