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
    /// Логика взаимодействия для ОкноВыбораПериода.xaml
    /// </summary>
    public partial class ОкноВыбораПериода : Window
    {
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }

        public ОкноВыбораПериода()
        {
            InitializeComponent();
            dpStart.SelectedDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dpEnd.SelectedDate = DateTime.Now;
        }

        private void Generate_Click(object sender, RoutedEventArgs e)
        {
            if (!dpStart.SelectedDate.HasValue || !dpEnd.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите даты", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!dpStart.SelectedDate.HasValue)
            {
                DialogHelper.ShowError("Выберите дату начала.");
                return;
            }
            if (!dpEnd.SelectedDate.HasValue)
            {
                DialogHelper.ShowError("Выберите дату окончания.");
                return;
            }
            if (dpStart.SelectedDate.Value > dpEnd.SelectedDate.Value)
            {
                DialogHelper.ShowError("Дата начала не может быть позже даты окончания.");
                return;
            }

            StartDate = dpStart.SelectedDate.Value;
            EndDate = dpEnd.SelectedDate.Value;
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
