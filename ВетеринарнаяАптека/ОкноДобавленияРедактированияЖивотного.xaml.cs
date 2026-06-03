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
    /// Логика взаимодействия для ОкноДобавленияРедактированияЖивотного.xaml
    /// </summary>
    public partial class ОкноДобавленияРедактированияЖивотного : Window
    {
        private ВетеринарнаяАптекаEntities _context;
        private Животные _animal;
        private int _clientId;
        private bool _isEdit;

        public ОкноДобавленияРедактированияЖивотного(ВетеринарнаяАптекаEntities context, Животные animal = null, int clientId = 0)
        {
            InitializeComponent();
            _context = context;
            _animal = animal ?? new Животные();
            _clientId = clientId;
            _isEdit = animal != null;

            if (_isEdit)
            {
                tbTitle.Text = "Редактирование животного";
                btnSave.Content = "💾 Обновить";
            }

            LoadComboBoxes();
            LoadData();
        }

        private void LoadComboBoxes()
        {
            cbAnimalType.ItemsSource = _context.Виды_животных.ToList();
            cbBreed.ItemsSource = _context.Породы.ToList();
        }

        private void LoadData()
        {
            if (_isEdit)
            {
                tbName.Text = _animal.Кличка;
                cbAnimalType.SelectedValue = _animal.Код_вида_животного;
                cbBreed.SelectedValue = _animal.Код_породы;
                dpBirthDate.SelectedDate = _animal.Дата_рождения;
                tbVetPassport.Text = _animal.Ветеринарный_паспорт;
            }
        }

        private bool Validate()
        {
            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                DialogHelper.ShowError("Введите кличку животного");
                return false;
            }
            if (cbAnimalType.SelectedValue == null)
            {
                DialogHelper.ShowError("Выберите вид животного");
                return false;
            }
            return true;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate()) return;

            if (!ValidationHelper.IsNotEmpty(tbName.Text, "Кличка", out string error))
            {
                DialogHelper.ShowError(error);
                return;
            }           
            if (dpBirthDate.SelectedDate.HasValue)
            {
                if (!ValidationHelper.IsValidDate(dpBirthDate.SelectedDate.Value, "Дата рождения", out error, allowFuture: false))
                {
                    DialogHelper.ShowError(error);
                    return;
                }
            }

            try
            {
                _animal.Кличка = tbName.Text.Trim();
                _animal.Код_вида_животного = (int)cbAnimalType.SelectedValue;
                _animal.Код_породы = cbBreed.SelectedValue as int?;
                _animal.Дата_рождения = dpBirthDate.SelectedDate;
                _animal.Ветеринарный_паспорт = tbVetPassport.Text.Trim();

                if (!_isEdit)
                {
                    _animal.Код_клиента = _clientId;
                    int maxId = _context.Животные.Any() ? _context.Животные.Max(x => x.Код_животного) : 0;
                    _animal.Код_животного = maxId + 1;
                    _context.Животные.Add(_animal);
                }

                _context.SaveChanges();
                DialogHelper.ShowInfo(_isEdit ? "Животное обновлено" : "Животное добавлено");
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
