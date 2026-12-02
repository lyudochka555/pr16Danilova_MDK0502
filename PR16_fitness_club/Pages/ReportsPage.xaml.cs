using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace PR16_fitness_club.Pages
{
    public partial class ReportsPage : Page
    {
        public ReportsPage()
        {
            InitializeComponent();
            ReportsGrid.ItemsSource = new ObservableCollection<ReportRow>
            {
                new ReportRow { Id=1, Period="Февраль 2026", Type="Продажа абонементов", Sum=125000, Author="Бухгалтер" },
                new ReportRow { Id=2, Period="Февраль 2026", Type="Оплата тренеров", Sum=45000, Author="Бухгалтер" }
            };
        }

        private void BuildReport_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Отчёт успешно сформирован!");
        }
    }

    public class ReportRow
    {
        public int Id { get; set; }
        public string Period { get; set; }
        public string Type { get; set; }
        public decimal Sum { get; set; }
        public string Author { get; set; }
    }
}