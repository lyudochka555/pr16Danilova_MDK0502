using System.Windows;
using PR16_fitness_club.Pages;

namespace PR16_fitness_club
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // При запуске открываем страницу входа
            MainFrame.Navigate(new LoginPage());
        }
    }
}