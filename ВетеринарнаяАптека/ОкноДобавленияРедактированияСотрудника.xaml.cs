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
    /// Логика взаимодействия для ОкноДобавленияРедактированияСотрудника.xaml
    /// </summary>
    public partial class ОкноДобавленияРедактированияСотрудника : Window
    {
        private ВетеринарнаяАптекаEntities _context;
        private Сотрудники _employee;
        private bool _isEdit;

        public ОкноДобавленияРедактированияСотрудника(ВетеринарнаяАптекаEntities context, Сотрудники employee = null)
        {
            InitializeComponent();
            _context = context;
            _employee = employee ?? new Сотрудники();
            _isEdit = employee != null;

            if (_isEdit)
            {
                tbTitle.Text = "Редактирование сотрудника";
                btnSave.Content = "💾 Обновить";
            }

            LoadComboBoxes();
            LoadData();
        }

        private void LoadComboBoxes()
        {
            cbPosition.ItemsSource = _context.Должности.ToList();
        }

        private void LoadData()
        {
            if (_isEdit)
            {
                tbLastName.Text = _employee.Фамилия;
                tbFirstName.Text = _employee.Имя;
                tbMiddleName.Text = _employee.Отчество;
                cbPosition.SelectedValue = _employee.Код_должности;
                tbPhone.Text = _employee.Телефон;
                tbLogin.Text = _employee.Логин;                
            }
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
            if (cbPosition.SelectedValue == null)
            {
                DialogHelper.ShowError("Выберите должность");
                return false;
            }
            if (string.IsNullOrWhiteSpace(tbLogin.Text))
            {
                DialogHelper.ShowError("Введите логин");
                return false;
            }
            if (!_isEdit && string.IsNullOrWhiteSpace(pbPassword.Password))
            {
                DialogHelper.ShowError("Введите пароль");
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
            if (cbPosition.SelectedValue == null)
            {
                DialogHelper.ShowError("Выберите должность.");
                return;
            }
            if (!ValidationHelper.IsNotEmpty(tbLogin.Text, "Логин", out error))
            {
                DialogHelper.ShowError(error);
                return;
            }
            // При добавлении нового сотрудника пароль обязателен
            if (_employee == null && !ValidationHelper.IsNotEmpty(pbPassword.Password, "Пароль", out error))
            {
                DialogHelper.ShowError(error);
                return;
            }
            // Телефон (необязательный, но если заполнен – проверить)
            if (!ValidationHelper.IsPhoneValid(tbPhone.Text, out error))
            {
                DialogHelper.ShowError(error);
                return;
            }

            try
            {
                _employee.Фамилия = tbLastName.Text.Trim();
                _employee.Имя = tbFirstName.Text.Trim();
                _employee.Отчество = tbMiddleName.Text.Trim();
                _employee.Код_должности = (int)cbPosition.SelectedValue;
                _employee.Телефон = tbPhone.Text.Trim();
                _employee.Логин = tbLogin.Text.Trim();

                if (!_isEdit)
                {
                    int maxId = _context.Сотрудники.Any() ? _context.Сотрудники.Max(x => x.Код_сотрудника) : 0;
                    _employee.Код_сотрудника = maxId + 1;
                    _employee.Пароль = pbPassword.Password; // В реальном проекте хэшируйте!
                    _context.Сотрудники.Add(_employee);
                }
                else if (!string.IsNullOrWhiteSpace(pbPassword.Password))
                {
                    _employee.Пароль = pbPassword.Password;
                }

                _context.SaveChanges();
                DialogHelper.ShowInfo(_isEdit ? "Сотрудник обновлён" : "Сотрудник добавлен");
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
