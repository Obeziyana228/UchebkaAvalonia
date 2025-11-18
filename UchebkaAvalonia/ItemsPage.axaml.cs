using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using MsBox.Avalonia;
using Npgsql;
using System;
using System.Linq;
using UchebkaAvalonia.Data;

namespace UchebkaAvalonia;

public partial class ItemsPage : UserControl
{
    public ItemsPage()
    {
        InitializeComponent();
        var items = App.dbContext.Items.ToList();
        dgItems.ItemsSource = items;
    }

    public void Refresh()
    {
        var items = App.dbContext.Items.ToList();
        dgItems.ItemsSource = items;
    }


    private async void btnEditItems_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var item = (sender as Button).Tag as Item;

        if (item != null)
        {
            var editItem = new AddAndEditItem(item);
            var parent = this.VisualRoot as Window;
            await editItem.ShowDialog(parent);

            Refresh();
        }
    }

    private async void btnDeleteItems_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var item = (sender as Button)?.Tag as Item;
        if (item == null) return;

        try
        {
            App.dbContext.Items.Remove(item);
            await App.dbContext.SaveChangesAsync();
            Refresh();
        }
        catch (PostgresException ex) when (ex.SqlState == "23503")
        {
            var messageBox = MessageBoxManager
                .GetMessageBoxStandard("Невозможно удалить",
                                       "Нельзя удалить товар: он уже есть в существующих заказах.");

            await messageBox.ShowAsync();
        }
        catch (Exception)
        {
            var messageBox = MessageBoxManager
                .GetMessageBoxStandard("Ошибка",
                                       "Нельзя удалить товар: он уже есть в существующих заказах.");

            await messageBox.ShowAsync(); 
        }
    }

    private async void addItem_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var addUser = new AddAndEditItem();
        var parent = this.VisualRoot as Window;
        await addUser.ShowDialog(parent);

        Refresh();
    }
}