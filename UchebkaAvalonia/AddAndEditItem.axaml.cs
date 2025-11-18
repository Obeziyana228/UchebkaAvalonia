using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using System;
using UchebkaAvalonia.Data;

namespace UchebkaAvalonia;

public partial class AddAndEditItem : Window
{
    Item currentItem = new Item();

    public AddAndEditItem()
    {
        InitializeComponent();
    }

    public AddAndEditItem(Item item)
    {
        InitializeComponent();
        this.currentItem = item;
        DataContext = this.currentItem;
    }

    private void btnClose_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }

    private void btnSave_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        currentItem.Name = nameItem.Text!;
        currentItem.Price = Convert.ToDecimal(priceItem.Text);

        App.dbContext.Add(currentItem);
        App.dbContext.SaveChanges();
        Close();
    }
}