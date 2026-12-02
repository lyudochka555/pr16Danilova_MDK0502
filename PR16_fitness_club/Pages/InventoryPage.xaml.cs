using System.Collections.ObjectModel;
using System.Windows.Controls;

namespace PR16_fitness_club.Pages
{
    public partial class InventoryPage : Page
    {
        public InventoryPage()
        {
            InitializeComponent();
            var inventory = new ObservableCollection<InventoryItem>
            {
                // БЫЛО: new() { ... }
                new InventoryItem { Id=1, Name="Гантели 5 кг", Count=10, State="Хорошее" },
                new InventoryItem { Id=2, Name="Коврики для йоги", Count=15, State="Отличное" },
                new InventoryItem { Id=3, Name="Скакалки", Count=8, State="Требует замены" }
            };
            InvGrid.ItemsSource = inventory;
        }
    }

    public class InventoryItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Count { get; set; }
        public string State { get; set; }
    }
}