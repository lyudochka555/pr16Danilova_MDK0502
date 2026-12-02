using System.Windows;
using System.Windows.Controls;

namespace PR16_fitness_club.Pages
{
    public partial class RegisterPage : Page
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        private void Reg_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FioBox.Text) || string.IsNullOrWhiteSpace(LoginBox.Text))
            {
                MessageBox.Show("Заполните обязательные поля!");
                return;
            }
            MessageBox.Show("Регистрация успешна! Войдите в систему.");
            NavigationService.Navigate(new LoginPage());
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }
    }
}