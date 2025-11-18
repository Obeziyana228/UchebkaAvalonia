using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using System.Linq;
using System.Collections.Generic;
using UchebkaAvalonia.Data;
using MsBox.Avalonia;

namespace UchebkaAvalonia;

public partial class BasketPage : UserControl
{
    private List<BasketItem> basket = new();

    public BasketPage()
    {
        InitializeComponent();

        basket = App.dbContext.Items
            .Select(i => new BasketItem
            {
                Item = i,
                Quantity = 0
            }).ToList();

        dgBasket.ItemsSource = basket;
    }

    private void Increment_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var btn = sender as Button;
        var bi = btn.Tag as BasketItem;

        bi.Quantity++;
        dgBasket.ItemsSource = null;
        dgBasket.ItemsSource = basket;
    }

    private void Decrement_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var btn = sender as Button;
        var bi = btn.Tag as BasketItem;

        if (bi.Quantity > 0)
            bi.Quantity--;

        dgBasket.ItemsSource = null;
        dgBasket.ItemsSource = basket;
    }

    private async void btnCheckout_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var selected = basket.Where(x => x.Quantity > 0).ToList();
        if (selected.Count == 0)
        {
            return;
        }

        var order = new Order();
        App.dbContext.Orders.Add(order);
        App.dbContext.SaveChanges();

        foreach (var b in selected)
        {
            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                ItemId = b.Item.Id,
                Quantity = b.Quantity,
                Price = b.Item.Price
            };
            App.dbContext.OrderItems.Add(orderItem);
        }

        App.dbContext.SaveChanges();

        foreach (var b in basket)
            b.Quantity = 0;

        dgBasket.ItemsSource = null;
        dgBasket.ItemsSource = basket;
    }



    public class BasketItem
    {
        public Item Item { get; set; }
        public int Quantity { get; set; }

        public string Name => Item.Name;
        public decimal Price => Item.Price;
        public decimal Total => Price * Quantity;
    }
}
