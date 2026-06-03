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
    /// Логика взаимодействия для ОкноДобавлениРедактированиеТовара.xaml
    /// </summary>
    public partial class ОкноДобавлениРедактированиеТовара : Window
    {
        private ВетеринарнаяАптекаEntities _context;
        private Товары _tovar;
        private bool _isEdit;

        public ОкноДобавлениРедактированиеТовара(ВетеринарнаяАптекаEntities context, Товары tovar = null)
        {
            InitializeComponent();
            _context = context;
            _tovar = tovar ?? new Товары();
            _isEdit = tovar != null;

            if (_isEdit)
            {
                tbTitle.Text = "Редактирование товара";
                btnSave.Content = "💾 Обновить";
            }

            LoadComboBoxes();
            LoadData();
        }

        private void LoadComboBoxes()
        {
            cbCategory.ItemsSource = _context.Категории.ToList();
            cbManufacturer.ItemsSource = _context.Производители.ToList();
            cbUnit.ItemsSource = _context.Единицы_измерения.ToList();
        }

        private void LoadData()
        {
            if (_isEdit)
            {
                tbName.Text = _tovar.Наименование;
                cbCategory.SelectedValue = _tovar.Код_категории;
                cbManufacturer.SelectedValue = _tovar.Код_производителя;
                tbSubstance.Text = _tovar.Действующее_вещество;
                tbDosage.Text = _tovar.Дозировка;
                tbForm.Text = _tovar.Форма_выпуска;
                cbUnit.SelectedValue = _tovar.Код_ед_измерения;
                chkRecipe.IsChecked = _tovar.Рецептурный;
                tbStorage.Text = _tovar.Условия_хранения;
            }
        }

        private bool Validate()
        {
            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                DialogHelper.ShowError("Введите наименование товара");
                return false;
            }
            if (cbCategory.SelectedValue == null)
            {
                DialogHelper.ShowError("Выберите категорию");
                return false;
            }
            if (cbManufacturer.SelectedValue == null)
            {
                DialogHelper.ShowError("Выберите производителя");
                return false;
            }
            if (string.IsNullOrWhiteSpace(tbForm.Text))
            {
                DialogHelper.ShowError("Введите форму выпуска");
                return false;
            }
            if (cbUnit.SelectedValue == null)
            {
                DialogHelper.ShowError("Выберите единицу измерения");
                return false;
            }
            return true;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate()) return;

            if (!ValidationHelper.IsNotEmpty(tbName.Text, "Наименование", out string error))
            {
                DialogHelper.ShowError(error);
                return;
            }
            if (cbCategory.SelectedValue == null)
            {
                DialogHelper.ShowError("Выберите категорию.");
                return;
            }
            if (cbManufacturer.SelectedValue == null)
            {
                DialogHelper.ShowError("Выберите производителя.");
                return;
            }
            if (!ValidationHelper.IsNotEmpty(tbForm.Text, "Форма выпуска", out error))
            {
                DialogHelper.ShowError(error);
                return;
            }
            if (cbUnit.SelectedValue == null)
            {
                DialogHelper.ShowError("Выберите единицу измерения.");
                return;
            }

            try
            {
                _tovar.Наименование = tbName.Text.Trim();
                _tovar.Код_категории = (int)cbCategory.SelectedValue;
                _tovar.Код_производителя = (int)cbManufacturer.SelectedValue;
                _tovar.Действующее_вещество = tbSubstance.Text.Trim();
                _tovar.Дозировка = tbDosage.Text.Trim();
                _tovar.Форма_выпуска = tbForm.Text.Trim();
                _tovar.Код_ед_измерения = (int)cbUnit.SelectedValue;
                _tovar.Рецептурный = chkRecipe.IsChecked ?? false;
                _tovar.Условия_хранения = tbStorage.Text.Trim();

                if (!_isEdit)
                {
                    // Получаем максимальный код для identity
                    var maxId = _context.Товары.Max(x => (int?)x.Код_товара) ?? 0;
                    _tovar.Код_товара = maxId + 1;
                    _context.Товары.Add(_tovar);
                }

                _context.SaveChanges();
                DialogHelper.ShowInfo(_isEdit ? "Товар обновлён" : "Товар добавлен");
                DialogResult = true;
                Close();
            }
            catch (System.Exception ex)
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
