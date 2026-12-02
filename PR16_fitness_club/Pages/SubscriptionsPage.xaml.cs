using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace PR16_fitness_club.Pages
{
    public partial class SubscriptionsPage : Page
    {
        public ObservableCollection<Abonement> Subs { get; set; } = new ObservableCollection<Abonement>();

        public SubscriptionsPage()
        {
            InitializeComponent();
            SubsGrid.ItemsSource = Subs;

            // Демо-данные
            Subs.Add(new Abonement
            {
                Id = 1,
                Client = "Иванов И.И.",
                Type = "Месячный",
                Start = "01.02.2026",
                End = "01.03.2026",
                Price = 2500m,
                Status = "Активен"
            });
        }

        private void AddSub_Click(object sender, RoutedEventArgs e)
        {
            if (TypeBox.SelectedItem == null || StartDate.SelectedDate == null)
            { MessageBox.Show("Заполните все поля!"); return; }

            Subs.Add(new Abonement
            {
                Id = Subs.Count + 1,
                Client = "Текущий клиент",
                Type = ((ComboBoxItem)TypeBox.SelectedItem).Content.ToString(),
                Start = StartDate.SelectedDate?.ToString("dd.MM.yyyy") ?? "-",
                End = StartDate.SelectedDate?.AddMonths(1).ToString("dd.MM.yyyy") ?? "-",
                Price = decimal.TryParse(PriceBox.Text, out var p) ? p : 0,
                Status = "Активен"
            });
            MessageBox.Show("Абонемент успешно оформлен!");
        }
    }

    public class Abonement
    {
        public int Id { get; set; }
        public string Client { get; set; }
        public string Type { get; set; }
        public string Start { get; set; }
        public string End { get; set; }
        public decimal Price { get; set; }
        public string Status { get; set; }
    }
}