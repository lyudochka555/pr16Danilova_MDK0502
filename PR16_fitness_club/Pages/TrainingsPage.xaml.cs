using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace PR16_fitness_club.Pages
{
    public partial class TrainingsPage : Page
    {
        public ObservableCollection<Training> Trainings { get; set; } = new ObservableCollection<Training>();

        public TrainingsPage()
        {
            InitializeComponent();
            TrainGrid.ItemsSource = Trainings;

            Trainings.Add(new Training { Id = 1, Trainer = "Кобелева А.", Date = "10.02.2026", Time = "18:00", Type = "Йога", Seats = "10/15" });
            Trainings.Add(new Training { Id = 2, Trainer = "Данилова Л.", Date = "10.02.2026", Time = "19:30", Type = "Кроссфит", Seats = "5/12" });
        }

        private void Book_Click(object sender, RoutedEventArgs e)
        {
            if (TrainGrid.SelectedItem is Training selected)
            {
                MessageBox.Show($"Вы успешно записаны на {selected.Type} к тренеру {selected.Trainer}!");
            }
            else
            {
                MessageBox.Show("Выберите тренировку в списке!");
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Данные обновлены.");
        }
    }

    public class Training
    {
        public int Id { get; set; }
        public string Trainer { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string Type { get; set; }
        public string Seats { get; set; }
    }
}