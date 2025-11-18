using Avalonia.Controls;
using System.Linq;
using UchebkaAvalonia.Data;

namespace UchebkaAvalonia;

public partial class OrdersPage : UserControl
{
    public OrdersPage()
    {
        InitializeComponent();
        Refresh();
    }

    private void Refresh()
    {
        dgOrders.ItemsSource = App.dbContext.Orders.ToList();
    }

    private async void btnDetails_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var order = (sender as Button)?.Tag as Order;
        if (order == null) return;

        var win = new OrderDetailsWindow(order);
        var parent = this.VisualRoot as Window;
        await win.ShowDialog(parent!);
    }
}
