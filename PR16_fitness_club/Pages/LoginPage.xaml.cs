using System.Windows;
using System.Windows.Controls;

namespace PR16_fitness_club.Pages
{
    public partial class LoginPage : Page
    {
        public LoginPage() => InitializeComponent();

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginBox.Text) || PassBox.Password.Length == 0)
            {
                MessageBox.Show("Введите логин и пароль!");
                return;
            }
            // Переход на главное меню
            NavigationService.Navigate(new DashboardPage(LoginBox.Text));
        }

        private void GoRegister_Click(object sender, RoutedEventArgs e)
            => NavigationService.Navigate(new RegisterPage());
    }
}