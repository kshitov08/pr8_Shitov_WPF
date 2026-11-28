using System.Collections.ObjectModel;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pr8_Shitov_WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private const string Catalog = "Trenings";

        public ObservableCollection<Trening> Trenings { get; set; } = new();
        public MainWindow()
        {
            InitializeComponent();
            Directory.CreateDirectory(Catalog);
            LoadAllTrenings();
            this.Title = "Тренировочный дневник";
            TrainingListBox.ItemsSource = Trenings;
            UpdateStatus();
        }
        private string GetFilePath(int id) => System.IO.Path.Combine(Catalog, $"{id}.json");

        private int GenerateNewId()
        {
            int id = 1;
            while (File.Exists(GetFilePath(id)))
                id++;
            return id;
        }

        private void SaveTreningToFile(Trening trening)
        {
            try
            {
                if (trening.Id == 0)
                    trening.Id = GenerateNewId();

                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(trening, options);
                File.WriteAllText(GetFilePath(trening.Id), json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadAllTrenings()
        {
            Trenings.Clear();
            foreach (string file in Directory.GetFiles(Catalog, "*.json"))
            {
                try
                {
                    string json = File.ReadAllText(file);
                    var loaded = JsonSerializer.Deserialize<Trening>(json);
                    if (loaded != null)
                        Trenings.Add(loaded);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка чтения файла {file}: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var newTrening = new Trening();
            var window = new TreningWindow(newTrening, isEditMode: false)
            {
                Owner = this
            };

            if (window.ShowDialog() == true)
            {
                SaveTreningToFile(newTrening);
                Trenings.Add(newTrening);
                UpdateStatus();
            }
        }
        private void UpdateStatus()
        {
            StatusTextBlock.Text = $"Записано тренировок: {Trenings.Count}";
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (TrainingListBox.SelectedItem is not Trening selectedTrening)
            {
                MessageBox.Show("Сначала выберите тренировку из списка.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var tempTrening = new Trening
            {
                Id = selectedTrening.Id,
                Type = selectedTrening.Type,
                Load = selectedTrening.Load,
                Description = selectedTrening.Description,
                Date = selectedTrening.Date,
                Duration = selectedTrening.Duration
            };

            var window = new TreningWindow(tempTrening, isEditMode: true)
            {
                Owner = this
            };

            if (window.ShowDialog() == true)
            {
                selectedTrening.Type = tempTrening.Type;
                selectedTrening.Load = tempTrening.Load;
                selectedTrening.Description = tempTrening.Description;
                selectedTrening.Date = tempTrening.Date;
                selectedTrening.Duration = tempTrening.Duration;

                SaveTreningToFile(selectedTrening);
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            if (TrainingListBox.SelectedItem is not Trening selectedTrening)
            {
                MessageBox.Show("Выберите тренировку для удаления.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show("Вы уверены, что хотите удалить выбранную тренировку?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    string path = GetFilePath(selectedTrening.Id);
                    if (File.Exists(path))
                        File.Delete(path);

                    Trenings.Remove(selectedTrening);
                    UpdateStatus();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении файла: " + ex.Message, "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}