using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using System.Linq;
using System.Threading.Tasks;
using UchebkaAvalonia.Data;

namespace UchebkaAvalonia;

public partial class UsersPage : UserControl
{
    public UsersPage()
    {
        InitializeComponent();
        Refresh();
    }

    private void Refresh()
    {
        var users = App.dbContext.Users.ToList();
        dgUsers.ItemsSource = users;
    }

    private async void btnEditUser_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var user = (sender as Button).Tag as User;

        if (user != null)
        {
            var editUser = new AddAndEditUser(user);
            var parent = this.VisualRoot as Window;
            await editUser.ShowDialog(parent);

            Refresh();
        }
    }

    private async void addUser_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var addUser = new AddAndEditUser();
        var parent = this.VisualRoot as Window;
        await addUser.ShowDialog(parent);

        Refresh();
    }

    private void btnDeleteUser_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var user = (sender as Button).Tag as User;

        if (user != null)
        {
            App.dbContext.Remove(user);
            App.dbContext.SaveChanges();
            Refresh();
        }
    }
}