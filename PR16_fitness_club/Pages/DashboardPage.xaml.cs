using System.Windows;
using System.Windows.Controls;

namespace PR16_fitness_club.Pages
{
    public partial class DashboardPage : Page
    {
        public DashboardPage(string user)
        {
            InitializeComponent();
            UserLabel.Text = "Пользователь: " + user;
        }

        // Обратите внимание на параметры (object sender, RoutedEventArgs e) 
        private void GoSubs(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new SubscriptionsPage());
        }

        private void GoTrainings(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new TrainingsPage());
        }

        private void GoClients(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ClientsPage());
        }

        private void GoInventory(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new InventoryPage());
        }

        private void GoReports(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ReportsPage());
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }
    }
}


