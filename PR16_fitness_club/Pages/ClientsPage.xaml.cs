using System.Collections.ObjectModel;
using System.Windows.Controls;

namespace PR16_fitness_club.Pages
{
    public partial class ClientsPage : Page
    {
        public ClientsPage()
        {
            InitializeComponent();
            var clients = new ObservableCollection<Client>
            {
                // БЫЛО: new() { ... }
                new Client { Id=1, Fio="Иванов Иван Иванович", Phone="+7 999 123-45-67", Sub="Годовой" },
                new Client { Id=2, Fio="Петрова Анна Сергеевна", Phone="+7 912 765-43-21", Sub="Месячный" }
            };
            ClientsGrid.ItemsSource = clients;
        }
    }

    public class Client
    {
        public int Id { get; set; }
        public string Fio { get; set; }
        public string Phone { get; set; }
        public string Sub { get; set; }
    }
}