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

namespace pr8_Shitov_WPF
{
    /// <summary>
    /// Логика взаимодействия для TreningWindow.xaml
    /// </summary>
    public partial class TreningWindow : Window
    {
        public Trening CurrentTrening { get; private set; }
        public TreningWindow(Trening trening, bool isEditMode)
        {
            InitializeComponent();

            string title = isEditMode ? "Редактирование тренировки" : "Создание тренировки";
            this.Title = title;
            HeaderTextBlock.Text = title;

            if (!isEditMode)
            {
                trening.Date = DateTime.Today;
            }

            CurrentTrening = trening;
            DataContext = CurrentTrening;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            DateField.GetBindingExpression(DatePicker.SelectedDateProperty)?.UpdateSource();
            TypeField.GetBindingExpression(ComboBox.TextProperty)?.UpdateSource();
            DurationField.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            LoadField.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();

            if (Validation.GetHasError(DateField) ||
                Validation.GetHasError(TypeField) ||
                Validation.GetHasError(DurationField) ||
                Validation.GetHasError(LoadField))
            {
                MessageBox.Show("Пожалуйста, исправьте ошибки в заполнении полей перед сохранением.",
                                "Ошибка валидации",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            DialogResult = true;
        }
    }
}
