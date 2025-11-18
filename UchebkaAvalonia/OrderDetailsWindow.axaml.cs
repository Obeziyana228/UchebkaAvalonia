using Avalonia.Controls;
using System.Linq;
using UchebkaAvalonia.Data;

namespace UchebkaAvalonia;

public partial class OrderDetailsWindow : Window
{
    public class OrderItemDisplay
    {
        public string ItemName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Total { get; set; }
    }

    public OrderDetailsWindow(Order order)
    {
        InitializeComponent();

        var items = App.dbContext.OrderItems
            .Where(x => x.OrderId == order.Id)
            .Select(oi => new OrderItemDisplay
            {
                ItemName = oi.Item.Name,
                Price = oi.Price,
                Quantity = oi.Quantity,
                Total = oi.Price * oi.Quantity // Вычисление на уровне запроса
            })
            .ToList();

        dgDetails.ItemsSource = items;
    }
}


