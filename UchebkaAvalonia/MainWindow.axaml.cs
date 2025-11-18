using Avalonia.Controls;
using System.Linq;

namespace UchebkaAvalonia
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var items = App.dbContext.Items.ToList();
        }

        private void btnItems_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            mainControl.Content = new ItemsPage();
        }

        private void btnUsers_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            mainControl.Content = new UsersPage();
        }

        private void btnOrders_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            mainControl.Content = new OrdersPage();
        }

        private void btnBasket_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            mainControl.Content = new BasketPage();
        }
    }
}